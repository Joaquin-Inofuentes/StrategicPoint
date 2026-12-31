using System.Collections.Generic;
using System.Linq;
using SP.Mil.Geo.Controlador;
using SP.Mil.Geo.Modelo;
using SP.Mil.Piezas.Modelo;
using SP.Mil.Piezas.Vista;
using SP.Vfx;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace SP.Mil.Juego
{
    // Viste los niveles reales con geometria y piezas de los catalogos Mil al cargarlos. Todo lo puesto es SOLO VISTA:
    // sin colisionadores (ni balas, ni vision, ni NavMesh se enteran; las partidas dan lo mismo), fuera del NavMesh con
    // margen segun la altura, apoyado en el piso y sin encimarse a lo que ya esta.
    public static class VestidoDeNivel
    {
        public sealed class Receta
        {
            public string Escena;
            public string[] Biomas, Piezas;   // biomas de la geometria; familias de piezas (mobiliario)
            public int Geometrias, Mobiliario, Semilla;
        }

        public const string Raiz = "SP_DecoradoMil";
        public const float AltoMaximo = 7f, Lejania = 28f;
        // Nada que parezca cobertura sin serlo: lo que pasa de AltoDeCobertura va lejos de donde se pelea (el decorado no
        // tiene colisionadores, las balas lo atraviesan).
        public const float AltoDeCobertura = 0.8f, MargenDeCobertura = 6f;
        // Tope por nivel de lo que se agrega al dibujo (no se pudo medir en GPU).
        public const int MaxObjetos = 260;
        public const long MaxTriangulos = 450000;
        // Detalle de piso: lo bajo (pasto, piedras, escombro achicado) puede ir sobre lo caminable porque no tapa ni parece cobertura.
        public const float AltoDeDetalle = 0.45f, AnchoDeDetalle = 2.6f;
        public const int Detalles = 70;
        // Mecanismos que se mueven cuando alguien se acerca (van aparte: no se unen en el lote estatico).
        public const int Mecanismos = 10;
        public const string RaizDeMecanismos = "Mecanismos";
        static readonly string[] ConMovimiento = { "puertas_corredizas", "puertas_blindadas", "generadores", "radares_objetivo", "camiones_cisterna_y_grua", "bombas_y_compresores" };
        static readonly string[] DetalleVerde = { "pasto_alto", "flores_cantero", "arbusto", "roca_suelta" };
        static readonly string[] DetalleDuro = { "pila_escombros", "losa_caida", "roca_suelta" };
        public const int CapaSinRayos = 2;   // Ignore Raycast

        static readonly string[] Militar = { "cajas_municion", "cajas_armas", "barriles", "sacos_y_parapetos", "generadores", "carpas_y_refugios", "vehiculos_abandonados" };
        static readonly string[] Urbano = { "vehiculos_abandonados", "postes_y_carteles", "barriles", "maquinas_expendedoras", "generadores", "chatarra_y_piezas", "autos_civiles" };
        static readonly string[] Campo = { "barriles", "carros_y_remolques", "tractores_y_maquinas", "cajones_fragiles", "carpas_y_refugios", "fogatas_y_estufas" };
        static readonly string[] Industria = { "tanques_de_gas", "bombas_y_compresores", "transformadores", "generadores", "barriles", "chatarra_y_piezas", "paneles_electricos" };
        static readonly string[] Costa = { "botes", "barriles", "cajones_fragiles", "carros_y_remolques", "faroles_y_bengalas", "chatarra_y_piezas" };

        static Receta R(string escena, int semilla, int geometrias, int mobiliario, string[] piezas, params string[] biomas) =>
            new Receta { Escena = escena, Semilla = semilla, Geometrias = geometrias, Mobiliario = mobiliario, Piezas = piezas, Biomas = biomas };

        public static readonly Receta[] Recetas =
        {
            R("SC_Gameplay", 101, 90, 40, Militar, "militar", "natural"),
            R("SC_Operacion", 202, 90, 40, Militar, "militar", "rural", "natural"),
            R("SC_Nivel3", 303, 100, 45, Militar, "militar", "ruina", "natural"),
            R("SC_Nivel4", 404, 100, 45, Urbano, "urbano", "ruina"),
            R("SC_Nivel5", 505, 100, 45, Industria, "industrial", "ruina", "militar"),
            R("SC_Dominio", 606, 100, 45, Campo, "rural", "natural", "militar"),
            R("SC_DominioBruma", 707, 90, 40, Urbano, "ruina", "natural", "rural"),
            R("SC_Bandera_Rio", 808, 70, 30, Campo, "natural", "rural"),
            R("SC_Bandera_Cantera", 909, 70, 30, Industria, "industrial", "natural"),
            R("SC_ZombiOlas_Estacion", 111, 70, 35, Urbano, "urbano", "ruina"),
            R("SC_ZombiOlas_Playa", 222, 70, 35, Costa, "puerto", "natural"),
            R("SC_ZombiOlas_Represa", 333, 70, 35, Industria, "industrial", "ruina"),
        };

        public static Receta De(string escena) => Recetas.FirstOrDefault(r => r.Escena == escena);

        // Lo ultimo vestido, para las pruebas y la medicion.
        public static int Puestos { get; private set; }
        // Por que se descartaron candidatos (sin piso, sobre lo caminable, encimado) y sobre que malla se trabajo.
        public static readonly int[] Descartes = new int[4];
        public static Bounds ZonaCaminable { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => Puestos = 0;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Enganchar()
        {
            SceneManager.sceneLoaded -= AlCargar;
            SceneManager.sceneLoaded += AlCargar;
        }

        static void AlCargar(Scene escena, LoadSceneMode modo)
        {
            if (ContenidoMil.Decorado && De(escena.name) != null) new GameObject("SP_VestidorMil").AddComponent<VestidorDiferido>().Escena = escena;
        }

        // Desde la opcion de CONTENIDO: pone o saca el vestido de la escena abierta.
        public static void Aplicar(bool si)
        {
            var escena = SceneManager.GetActiveScene();
            var raiz = RaizDe(escena);
            if (!si && raiz != null) SP.Ambiente.KitDeAmbiente.Borrar(raiz);
            else if (si && raiz == null) Vestir(escena);
        }

        public static GameObject RaizDe(Scene escena) => escena.IsValid() ? escena.GetRootGameObjects().FirstOrDefault(g => g.name == Raiz) : null;

        public static GameObject Vestir(Scene escena) => Vestir(escena, De(escena.name));

        public static GameObject Vestir(Scene escena, Receta receta)
        {
            GameObject raiz = null;
            foreach (var paso in PorPartes(escena, receta)) raiz = paso;
            return raiz;
        }

        // El mismo vestido, cortado despues de cada objeto: en juego se arma de a poco para no trabar el arranque del nivel.
        // Cada paso devuelve la raiz (null si no hay donde vestir); el resultado no depende de como se repartan los pasos.
        public static IEnumerable<GameObject> PorPartes(Scene escena, Receta receta)
        {
            Puestos = 0;
            Triangulos = 0;
            if (receta == null) yield break;
            var malla = NavMesh.CalculateTriangulation();
            if (malla.vertices.Length == 0) yield break;

            System.Array.Clear(Descartes, 0, Descartes.Length);
            var zona = new Bounds(malla.vertices[0], Vector3.zero);
            foreach (var v in malla.vertices) zona.Encapsulate(v);
            ZonaCaminable = zona;

            aguas.Clear();
            pisos.Clear();
            foreach (var g in escena.GetRootGameObjects())
                foreach (var r in g.GetComponentsInChildren<Renderer>())
                {
                    if (EsAgua(r.name) || (r.sharedMaterial != null && EsAgua(r.sharedMaterial.name))) aguas.Add(r.bounds);
                    else if (r.bounds.size.y < 1.5f && r.bounds.size.x >= 30f && r.bounds.size.z >= 30f) pisos.Add(r.bounds);
                }

            caminable = new CaminableMil(malla);
            var raiz = new GameObject(Raiz);
            SceneManager.MoveGameObjectToScene(raiz, escena);
            using (var pasos = Poblar(receta, zona, raiz).GetEnumerator())
                while (raiz != null)   // si se cambio de escena o se apago la opcion, se deja
                {
                    // La partida no tiene que notar el vestido: se le devuelve su azar despues de cada paso.
                    var estado = Random.state;
                    bool sigue = pasos.MoveNext();
                    Random.state = estado;
                    if (!sigue) break;
                    yield return raiz;
                }
            if (raiz == null) yield break;
            if (Application.isPlaying)
            {
                var quietos = new List<GameObject>();
                foreach (Transform t in raiz.transform)
                    if (t.name != RaizDeMecanismos)
                        foreach (var f in t.GetComponentsInChildren<MeshFilter>()) quietos.Add(f.gameObject);
                StaticBatchingUtility.Combine(quietos.ToArray(), raiz);
            }
            Debug.Log($"[MilJuego] decorado de {escena.name}: {Puestos} objetos, {Triangulos} triangulos");
            yield return raiz;
        }

        static IEnumerable<bool> Poblar(Receta receta, Bounds zona, GameObject raiz)
        {
            Physics.SyncTransforms();
            var azar = new System.Random(receta.Semilla);
            var ocupado = new List<(Vector2 centro, float radio)>();
            var geo = receta.Biomas.SelectMany(b => CatalogoGeo.Actual.Todos.Where(f => f.Bioma == b && !CatalogoGeo.Actual.EsVariante(f.Id) && f.Alto <= AltoMaximo)).ToList();
            var piezas = receta.Piezas.SelectMany(f => CatalogoDePiezas.Actual.Familia(f)).ToList();
            var moviles = ConMovimiento.SelectMany(f => CatalogoDePiezas.Actual.Familia(f)).ToList();
            var detalle = (receta.Biomas.Contains("natural") || receta.Biomas.Contains("rural") ? DetalleVerde : DetalleDuro)
                .SelectMany(f => CatalogoGeo.Actual.Familia(f)).Where(f => !CatalogoGeo.Actual.EsVariante(f.Id)).ToList();
            if (geo.Count > 0)
                foreach (var x in Repartir(zona, azar, receta.Geometrias, ocupado, p =>
                {
                    var f = geo[azar.Next(geo.Count)];
                    return FabricaGeo.Actual.Crear(f.Id, p, Quaternion.Euler(0f, azar.Next(360), 0f), raiz.transform);
                })) yield return x;
            if (moviles.Count > 0 && raiz != null)
            {
                var grupo = new GameObject(RaizDeMecanismos);
                grupo.transform.SetParent(raiz.transform, false);
                foreach (var x in Repartir(zona, azar, Mecanismos, ocupado, p =>
                {
                    var go = Pieza(moviles[azar.Next(moviles.Count)].Id, p, azar, grupo.transform);
                    go.AddComponent<MecanismoDeVista>();
                    return go;
                })) yield return x;
            }
            if (piezas.Count > 0 && raiz != null)
                foreach (var x in Repartir(zona, azar, receta.Mobiliario, ocupado, p => Pieza(piezas[azar.Next(piezas.Count)].Id, p, azar, raiz.transform))) yield return x;
            if (detalle.Count > 0 && raiz != null)
                foreach (var x in Sembrar(zona, azar, detalle, raiz.transform, ocupado)) yield return x;
        }

        static GameObject Pieza(string id, Vector3 p, System.Random azar, Transform padre)
        {
            var go = new GameObject(id);
            go.transform.SetParent(padre, false);
            go.transform.SetPositionAndRotation(p, Quaternion.Euler(0f, azar.Next(360), 0f));
            go.AddComponent<VistaPiezaMil>().Configurar(id);
            return go;
        }

        // Lo puesto, una entrada por objeto (los mecanismos cuelgan de su propio grupo).
        public static IEnumerable<Transform> Objetos(GameObject raiz)
        {
            foreach (Transform t in raiz.transform)
                if (t.name != RaizDeMecanismos) yield return t;
                else
                    foreach (Transform m in t) yield return m;
        }

        // Varios pisos de afuera de las arenas son solo una malla grande y plana, sin colisionador.
        static readonly List<Bounds> pisos = new List<Bounds>();
        static bool SueloVisual(float x, float z, out Vector3 suelo)
        {
            suelo = default;
            foreach (var b in pisos)
                if (x >= b.min.x && x <= b.max.x && z >= b.min.z && z <= b.max.z)
                {
                    var p = new Vector3(x, b.max.y, z);
                    if (!NavMesh.SamplePosition(p, out var cerca, Lejania, NavMesh.AllAreas) || Mathf.Abs(p.y - cerca.position.y) > 1.5f || SobreAgua(p)) continue;
                    suelo = p;
                    return true;
                }
            return false;
        }

        static IEnumerable<bool> Sembrar(Bounds zona, System.Random azar, List<FichaGeo> fichas, Transform raiz, List<(Vector2 centro, float radio)> ocupado)
        {
            int puestos = 0, armados = 0;
            float x0 = zona.min.x - 4f, ancho = zona.size.x + 8f, z0 = zona.min.z - 4f, fondo = zona.size.z + 8f;
            for (int intento = 0; intento < Detalles * 60 && puestos < Detalles && armados < Detalles * 4; intento++)
            {
                float x = x0 + (float)azar.NextDouble() * ancho, z = z0 + (float)azar.NextDouble() * fondo;
                if (!Suelo(x, z, zona, out var suelo)) continue;
                if (raiz == null) yield break;
                var f = fichas[azar.Next(fichas.Count)];
                var go = FabricaGeo.Actual.Crear(f.Id, suelo, Quaternion.Euler(0f, azar.Next(360), 0f), raiz);
                if (go == null) continue;
                armados++;
                float escala = Mathf.Min(1f, AltoDeDetalle * 0.9f / Mathf.Max(0.05f, f.Alto), AnchoDeDetalle / Mathf.Max(0.05f, Mathf.Max(f.Ancho, f.Fondo)));
                go.transform.localScale = Vector3.one * escala;
                SoloVista(go);
                if (!Caja(go, out var b) || b.size.y > AltoDeDetalle || !Libre(b, suelo.y, ocupado, out var huella) || !Cabe(go)) SP.Ambiente.KitDeAmbiente.Borrar(go);
                else
                {
                    ocupado.Add(huella);
                    puestos++;
                    Puestos++;
                    Triangulos += TriangulosDe(go);
                }
                yield return true;
            }
        }

        // Ni encimado a otra cosa del vestido ni adentro de una pared o cobertura que ya esta.
        static bool Libre(Bounds b, float piso, List<(Vector2 centro, float radio)> ocupado, out (Vector2 centro, float radio) huella)
        {
            huella = (Plano(b.center), Mathf.Max(b.extents.x, b.extents.z) + 0.4f);
            foreach (var o in ocupado)
                if ((o.centro - huella.centro).sqrMagnitude < (o.radio + huella.radio) * (o.radio + huella.radio)) return false;
            var centro = new Vector3(b.center.x, b.center.y + 0.15f, b.center.z);
            foreach (var c in Physics.OverlapBox(centro, b.extents * 0.95f, Quaternion.identity, ~(1 << CapaSinRayos), QueryTriggerInteraction.Ignore))
                if (!(c is TerrainCollider) && c.bounds.max.y > piso + 0.15f) return false;
            return true;
        }

        // Candidatos al azar sobre la zona caminable agrandada: casi todo lo de adentro se descarta barato y queda el borde,
        // los huecos entre edificios y las orillas.
        static IEnumerable<bool> Repartir(Bounds zona, System.Random azar, int cuantos, List<(Vector2 centro, float radio)> ocupado, System.Func<Vector3, GameObject> crear)
        {
            int puestos = 0, armados = 0;
            float x0 = zona.min.x - Lejania, ancho = zona.size.x + 2f * Lejania, z0 = zona.min.z - Lejania, fondo = zona.size.z + 2f * Lejania;
            for (int intento = 0; intento < cuantos * 150 && puestos < cuantos && armados < cuantos * 5; intento++)
            {
                float x = x0 + (float)azar.NextDouble() * ancho, z = z0 + (float)azar.NextDouble() * fondo;
                // Descarte barato antes de armar nada.
                if (!Suelo(x, z, zona, out var suelo)) { Descartes[0]++; continue; }
                if (CercaDelNavMesh(suelo, 1f) || ocupado.Any(o => (o.centro - Plano(suelo)).sqrMagnitude < o.radio * o.radio)) { Descartes[1]++; continue; }
                var go = crear(suelo);
                if (go == null) continue;
                armados++;
                SoloVista(go);
                if (!Entra(go, ocupado, out var huella) || !Cabe(go)) { Descartes[2]++; SP.Ambiente.KitDeAmbiente.Borrar(go); }
                else
                {
                    ocupado.Add(huella);
                    puestos++;
                    Puestos++;
                    Triangulos += TriangulosDe(go);
                }
                yield return true;
            }
        }

        static Vector2 Plano(Vector3 p) => new Vector2(p.x, p.z);

        // Piso de verdad: lo primero hacia abajo, casi horizontal, a la altura de lo caminable cercano (no un techo) y que no sea agua.
        static bool Suelo(float x, float z, Bounds zona, out Vector3 suelo)
        {
            suelo = default;
            if (!Physics.Raycast(new Vector3(x, zona.max.y + 60f, z), Vector3.down, out var h, zona.size.y + 120f, ~(1 << CapaSinRayos), QueryTriggerInteraction.Ignore)) return SueloVisual(x, z, out suelo);
            if (h.normal.y < 0.85f || !NavMesh.SamplePosition(h.point, out var cerca, Lejania, NavMesh.AllAreas)) return false;
            if (Mathf.Abs(h.point.y - cerca.position.y) > 2f || EsAgua(h.collider.name) || SobreAgua(h.point)) return false;
            suelo = h.point;
            return true;
        }

        // SP.Vfx.Vfx.SuperficieDe no sirve aca: mira tambien los padres, y en "Bandera_Rio" todo el nivel daria agua.
        static bool EsAgua(string nombre)
        {
            var n = nombre.ToLowerInvariant();
            return n.Contains("agua") || n.Contains("water");
        }

        // El agua suele ser solo una malla sin colisionador sobre el lecho: nada se apoya debajo de ella.
        static readonly List<Bounds> aguas = new List<Bounds>();
        static bool SobreAgua(Vector3 p)
        {
            foreach (var a in aguas)
                if (p.x >= a.min.x && p.x <= a.max.x && p.z >= a.min.z && p.z <= a.max.z && p.y <= a.max.y + 0.05f) return true;
            return false;
        }

        // Hay NavMesh a menos de 'margen' en el plano?
        public static bool CercaDelNavMesh(Vector3 p, float margen) =>
            NavMesh.SamplePosition(p, out var h, margen + 1.5f, NavMesh.AllAreas) && (Plano(h.position) - Plano(p)).sqrMagnitude < margen * margen;

        // Cuanto mas alto, mas lejos de lo caminable.
        public static float Margen(float alto) => alto <= AltoDeDetalle ? 0f : alto <= AltoDeCobertura ? 1.5f : MargenDeCobertura;

        static CaminableMil caminable;
        public static long Triangulos { get; private set; }

        // Triangulos del nivel de detalle cercano.
        public static long TriangulosDe(GameObject go)
        {
            long n = 0;
            foreach (var f in go.GetComponentsInChildren<MeshFilter>(true))
                if (f.sharedMesh != null && (f.name == "LOD0" || !f.name.StartsWith("LOD")))
                    for (int i = 0; i < f.sharedMesh.subMeshCount; i++) n += f.sharedMesh.GetIndexCount(i) / 3;
            return n;
        }

        static bool Cabe(GameObject go) => Puestos < MaxObjetos && Triangulos + TriangulosDe(go) <= MaxTriangulos;

        static bool Entra(GameObject go, List<(Vector2 centro, float radio)> ocupado, out (Vector2 centro, float radio) huella)
        {
            huella = default;
            if (!Caja(go, out var b) || b.size.y > AltoMaximo) return false;
            float y = go.transform.position.y, margen = Margen(b.max.y - y);
            if (margen > 0f && caminable.Cerca(Plano(b.min), Plano(b.max), margen)) return false;
            return Libre(b, y, ocupado, out huella);
        }

        public static bool Caja(GameObject go, out Bounds b)
        {
            b = default;
            bool hay = false;
            foreach (var r in go.GetComponentsInChildren<Renderer>())
            {
                if (!hay) { b = r.bounds; hay = true; }
                else b.Encapsulate(r.bounds);
            }
            return hay;
        }

        static void SoloVista(GameObject go)
        {
            foreach (var c in go.GetComponentsInChildren<Collider>(true))
            {
                c.enabled = false;
                SP.Ambiente.KitDeAmbiente.Borrar(c);
            }
            foreach (var t in go.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = CapaSinRayos;
            if (Caja(go, out var b) && b.size.y < 1f)
                foreach (var r in go.GetComponentsInChildren<Renderer>(true)) r.shadowCastingMode = ShadowCastingMode.Off;
        }
    }

    // Varios modos arman el nivel (y hornean su NavMesh) en sus Start: se viste unos cuadros despues, cuando ya hay por donde
    // caminar, y de a poco (unos milisegundos por cuadro).
    public sealed class VestidorDiferido : MonoBehaviour
    {
        public const float MsPorCuadro = 4f;
        public Scene Escena;
        int cuadros;
        IEnumerator<GameObject> pasos;
        GameObject raiz;
        readonly System.Diagnostics.Stopwatch reloj = new System.Diagnostics.Stopwatch();

        void OnEnable() => SP.Core.TrabajoDeArranque.Empezar();
        void OnDisable() => SP.Core.TrabajoDeArranque.Terminar();

        void Update()
        {
            if (++cuadros < 3) return;
            if (!Escena.isLoaded || !ContenidoMil.Decorado) { if (raiz != null) SP.Ambiente.KitDeAmbiente.Borrar(raiz); Destroy(gameObject); return; }
            if (pasos == null)
            {
                if (VestidoDeNivel.RaizDe(Escena) != null) { Destroy(gameObject); return; }
                pasos = VestidoDeNivel.PorPartes(Escena, VestidoDeNivel.De(Escena.name)).GetEnumerator();
            }
            reloj.Restart();
            do
            {
                if (pasos.MoveNext()) { raiz = pasos.Current; continue; }
                // Sin NavMesh todavia: se vuelve a intentar en el cuadro siguiente.
                pasos = null;
                if (raiz != null || cuadros > 600) Destroy(gameObject);
                return;
            }
            while (reloj.Elapsed.TotalMilliseconds < SP.Core.TrabajoDeArranque.Presupuesto(MsPorCuadro));
        }
    }
}
