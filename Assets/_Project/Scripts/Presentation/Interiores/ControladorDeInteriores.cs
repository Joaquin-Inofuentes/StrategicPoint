using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.CameraSystem;
using SP.Player;
using SP.Vehicles;

namespace SP.Presentation
{
    // INTERIORES (controlador): un solo vigilante para todos los modos (campana, Operacion, Sal Negra, olas, Horda, Dominio, bandera, RTS...).
    // Pedido: "si el jugador esta dentro de una casa o lugar, ocultar el techo (y lo que tape la camara)". Cada 0,1 s mira al soldado que maneja el
    // jugador y a la camara y decide que techos no se dibujan:
    //   1. Techos REGISTRADOS (TechoOcultable): por zona o por vista alta. Sirve para los que no tienen collider (las casas de Sal Negra).
    //   2. Techos DETECTADOS: toda pieza que esta ENTERA por encima del cuerpo del soldado (losa, chapa, boveda, alero, piso de arriba, red, puente),
    //      que lo cubre o corta la linea camara-soldado, con la camara mirandola de arriba. Se encuentran de dos maneras: por el INDICE de la escena
    //      (piezas chatas, tengan o no collider: la mayoria de los techos del juego son decorado sin choque) y por un rayo de fisica (lo que aparecio
    //      despues de armar el indice). Con cada techo se va lo que tiene apoyado encima (planta de arriba, tanques, antenas).
    //      Las paredes del lado de la camara las sigue aclarando TransparenciaDeOclusores (nacen en el piso: no son techo).
    // Todo se devuelve al salir, al morir, al quedarse sin soldado y al cambiar de escena. No se tocan colliders. Sin basura por cuadro; la unica
    // busqueda global es UNA por carga de escena (el indice), cuando aparece el soldado que maneja el jugador.
    public sealed class ControladorDeInteriores : MonoBehaviour
    {
        public static ControladorDeInteriores Instancia { get; private set; }
        public static readonly Interiores Logica = new Interiores();
        float proximo;
        static bool indicePendiente;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { Instancia = null; Logica.Vaciar(); }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Crear()
        {
            if (Instancia != null) return;
            // Para las capturas de "antes": el mismo ejecutable con el sistema apagado.
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-sininteriores") >= 0) return;
            var go = new GameObject("ControladorDeInteriores") { hideFlags = HideFlags.HideInHierarchy };
            DontDestroyOnLoad(go);
            Instancia = go.AddComponent<ControladorDeInteriores>();
            // El entorno sonoro pregunta aca por los techos que su rayo no ve (chapas sin colisionador): una sola idea de "bajo techo".
            SP.Sonido.EntornoSonoro.TechoExterno = Logica.HayTechoSobre;
            UnityEngine.SceneManagement.SceneManager.sceneLoaded += (s, m) => { Logica.Vaciar(); indicePendiente = true; };
            UnityEngine.SceneManagement.SceneManager.sceneUnloaded += s => { Logica.Vaciar(); indicePendiente = true; };
            indicePendiente = true;
        }

        // El unico barrido de piezas de la escena para destapar la vista: lo usan el indice de techos (una vez por escena) y el recorte de plantas
        // de la mansion (una vez, cuando hace falta). Antes la mansion tenia su propia busqueda global; ahora hay un solo lugar.
        public static MeshRenderer[] PiezasDeLaEscena() => FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude);

        void OnDestroy() { if (Instancia == this) { Instancia = null; Logica.Vaciar(); } }

        void LateUpdate()
        {
            if (Time.unscaledTime < proximo) return;
            proximo = Time.unscaledTime + ReglasDeInteriores.PeriodoDeSondeo;
            var drv = PlayerInputDriver.Activo;
            var yo = drv != null && drv.Brain != null ? drv.Brain.Current : null;
            bool hay = yo != null && yo.gameObject.activeInHierarchy && yo.Health != null && yo.Health.IsAlive;
            // El indice se arma una vez por escena, cuando ya hay un soldado que manejar (los niveles que se construyen al entrar ya estan armados).
            if (indicePendiente && hay)
            {
                indicePendiente = false; avisos = 0;
                Logica.Indexar(PiezasDeLaEscena());
                SP.Sonido.EntornoSonoro.Olvidar();   // lo que recordaba de cada lugar era de antes de conocer los techos de esta escena
                Debug.Log($"[Interiores] {UnityEngine.SceneManagement.SceneManager.GetActiveScene().name}: {Logica.Indexadas} piezas en el indice, {TechoOcultable.Todos.Count} techos registrados");
            }
            var cam = SP.Core.CamaraPrincipal.Actual;
            var rig = CameraRig.Instance;
            bool rts = rig != null && rig.Mode == ControlMode.Rts;
            // El origen del soldado esta a 0,8 m del piso (lo mismo que descuenta CameraRig para saber en que planta esta): las reglas miden desde los pies.
            Logica.Sondear(hay ? yo.transform.position - Vector3.up * ReglasDeInteriores.AlturaDelPivote : Vector3.zero, hay, cam != null ? cam.transform.position : Vector3.zero, cam != null, rts, Time.unscaledTime);
            // Rastro para las partidas de prueba: las primeras veces que se destapa algo en cada escena (no mas: el registro no se llena).
            int ahora = OcultacionDeRenders.Ocultos;
            if (ahora > 0 && ocultosAntes == 0 && avisos < 8 && hay)
            {
                avisos++;
                Debug.Log($"[Interiores] t={Time.timeSinceLevelLoad:0.0} bajo techo en {yo.transform.position}: {ahora} piezas sin dibujar ({Logica.Detectados} techos detectados)");
            }
            ocultosAntes = ahora;
        }
        int ocultosAntes, avisos;
    }

    // La logica, separada del MonoBehaviour para poder probarla sin entrar en Play (las pruebas de coherencia la llaman con posiciones a mano).
    public sealed class Interiores
    {
        sealed class Pieza
        {
            public Renderer r; public bool valida, chata, oculta; public Bounds b; public Vector3 donde; public float vista;
            public readonly List<Pieza> encima = new List<Pieza>(4); public int pedidos;   // pedidos: cuantas ocultas la arrastran (+1 si ella misma lo esta)
        }

        public const float Celda = 8f, LadoMinimo = 2f, LadoMaximo = 60f, LadoMaximoDeLoDeEncima = 30f;
        public const int VerticesMaximos = 3000;
        public const float AnchoDeTapaFija = 4f;

        readonly Dictionary<long, List<Pieza>> celdas = new Dictionary<long, List<Pieza>>();
        readonly Dictionary<Renderer, Pieza> porRender = new Dictionary<Renderer, Pieza>();
        readonly Dictionary<Collider, Pieza> porCollider = new Dictionary<Collider, Pieza>();
        readonly List<Pieza> ocultas = new List<Pieza>();
        readonly RaycastHit[] hits = new RaycastHit[48];
        static readonly List<MeshRenderer> tmp = new List<MeshRenderer>(8);

        public int Detectados => ocultas.Count;
        public int Indexadas => porRender.Count;
        // Altura de la cubierta fija que habia sobre el soldado en el ultimo sondeo (infinito si no habia): por encima de ella no se oculta nada.
        public float TapaFija { get; private set; } = float.PositiveInfinity;

        static long Clave(int x, int z) => ((long)x << 32) ^ (uint)z;
        static int C(float v) => Mathf.FloorToInt(v / Celda);

        // Hay techo sobre este punto? Para quien necesita saber "bajo techo" sin ocultar nada (el entorno sonoro): los techos registrados
        // (con su zona) y las piezas chatas del indice. Muchas chapas no tienen colisionador y un rayo no las ve. No pide memoria.
        public const float AlturaDeTechoSobre = 12f;
        public bool HayTechoSobre(Vector3 p)
        {
            var techos = TechoOcultable.Todos;
            for (int i = 0; i < techos.Count; i++)
            {
                var t = techos[i];
                if (t != null && t.ConZona && ReglasDeInteriores.BajoTecho(t.Zona, p, true)) return true;
            }
            int cx = C(p.x), cz = C(p.z), alcance = Mathf.CeilToInt(LadoMaximo * 0.5f / Celda);
            for (int dx = -alcance; dx <= alcance; dx++)
                for (int dz = -alcance; dz <= alcance; dz++)
                {
                    if (!celdas.TryGetValue(Clave(cx + dx, cz + dz), out var l)) continue;
                    for (int i = 0; i < l.Count; i++)
                    {
                        var q = l[i];
                        if (!q.valida || !q.chata) continue;
                        var b = q.b;
                        if (p.x < b.min.x || p.x > b.max.x || p.z < b.min.z || p.z > b.max.z) continue;
                        if (b.min.y > p.y + 1.2f && b.min.y < p.y + AlturaDeTechoSobre) return true;
                    }
                }
            return false;
        }

        // Devuelve todo y olvida las tablas (cambio de escena).
        public void Vaciar()
        {
            for (int i = 0; i < TechoOcultable.Todos.Count; i++) if (TechoOcultable.Todos[i] != null) TechoOcultable.Todos[i].Aplicar(false);
            OcultacionDeRenders.Soltar(OcultacionDeRenders.PorTechoRegistrado | OcultacionDeRenders.PorTechoDetectado);
            ocultas.Clear(); porCollider.Clear(); porRender.Clear(); celdas.Clear();
        }

        // Se puede dejar de dibujar para destapar la vista? Nada que se mueva, ni soldados, vehiculos o techos con registro propio.
        static bool EsEscenario(Renderer r)
        {
            if (r == null || !r.enabled) return false;
            var t = r.transform;
            if (t.GetComponentInParent<Soldier>() != null || t.GetComponentInParent<Vehicle>() != null || t.GetComponentInParent<Rigidbody>() != null) return false;
            if (t.GetComponentInParent<Animator>() != null || t.GetComponentInParent<SP.Operacion.HelicopteroEnemigo>() != null) return false;
            if (t.GetComponentInParent<TechoOcultable>() != null) return false;   // lo decide su registro
            return true;
        }

        // Chata = mas ancha que alta y opaca: puede ser techo. Lo demas solo se oculta si esta apoyado sobre un techo oculto.
        static bool EsChata(Renderer r, Bounds b)
        {
            var s = b.size;
            if (s.x < LadoMinimo || s.z < LadoMinimo || s.x > LadoMaximo || s.z > LadoMaximo || s.y > 0.6f * Mathf.Min(s.x, s.z)) return false;
            var m = r.sharedMaterial;
            return m != null && m.renderQueue < 2500;   // la niebla, el agua, los vidrios y los haces de luz no son techo
        }

        // Una vez por carga de escena. Las mallas combinadas (decorado de una celda entera, paisaje) no entran: su caja no dice donde tapan.
        public void Indexar(MeshRenderer[] todos)
        {
            Vaciar();
            for (int i = 0; i < todos.Length; i++)
            {
                var r = todos[i];
                if (r == null || r.name.StartsWith("Atrezzo_", System.StringComparison.Ordinal) || !EsEscenario(r)) continue;
                var b = r.bounds;
                if (b.size.x > LadoMaximo || b.size.z > LadoMaximo) continue;
                if (!r.TryGetComponent<MeshFilter>(out var f) || f.sharedMesh == null || f.sharedMesh.vertexCount > VerticesMaximos) continue;
                var p = new Pieza { r = r, valida = true, b = b, donde = r.transform.position, chata = EsChata(r, b), vista = float.NegativeInfinity };
                porRender[r] = p;
                long k = Clave(C(b.center.x), C(b.center.z));
                if (!celdas.TryGetValue(k, out var l)) celdas[k] = l = new List<Pieza>(8);
                l.Add(p);
            }
        }

        public void Sondear(Vector3 pies, bool hayNadie, Vector3 camara, bool hayCamara, bool vistaTactica, float ahora)
        {
            TapaFija = float.PositiveInfinity;
            bool pegada = !hayCamara || (camara - (pies + Vector3.up * 0.9f)).sqrMagnitude < ReglasDeInteriores.CamaraPegada * ReglasDeInteriores.CamaraPegada;

            var techos = TechoOcultable.Todos;
            for (int i = techos.Count - 1; i >= 0; i--)
            {
                var t = techos[i];
                if (t == null) { techos.RemoveAt(i); continue; }
                bool o = t.ConZona
                    ? ReglasDeInteriores.OcultarRegistrado(t.Zona, pies, hayNadie && hayCamara, camara, pegada, t.Oculto)
                    : ReglasDeInteriores.OcultarPorVistaAlta(vistaTactica, hayCamara, camara.y);
                t.Aplicar(o);
            }

            if (hayNadie && !pegada)
            {
                var meta = pies + Vector3.up * 1.6f; var d = meta - camara; float dist = d.magnitude;
                var linea = new Ray(camara, dist > 0.01f ? d / dist : Vector3.down);
                // 1. Fisica hacia arriba. Primero: hay sobre la cabeza una cubierta ANCHA que no se puede quitar (un puente o un edificio de una sola
                //    malla, que "nace en el piso")? Entonces no se oculta nada de lo que este por encima de ella: desaparecerian las barricadas del
                //    puente y el puente seguiria tapando. Una pared o un dintel (angostos) no cuentan: no frenan el techo de la habitacion.
                int n = Physics.RaycastNonAlloc(pies + Vector3.up * 1.2f, Vector3.up, hits, ReglasDeInteriores.AlcanceHaciaArriba, ~0, QueryTriggerInteraction.Ignore);
                float tapaFija = float.PositiveInfinity;
                for (int i = 0; i < n; i++)
                {
                    var p = De(hits[i].collider);
                    if (p == null || !p.valida || p.r == null || !p.r.enabled || OcultacionDeRenders.EstaOculto(p.r)) continue;
                    var b = p.r.bounds;
                    if (ReglasDeInteriores.EsTechoDetectado(b.min.y, pies.y, camara.y)) continue;
                    if (b.size.x >= AnchoDeTapaFija && b.size.z >= AnchoDeTapaFija && hits[i].point.y < tapaFija) tapaFija = hits[i].point.y;
                }
                float tope = Mathf.Min(pies.y + ReglasDeInteriores.AlcanceHaciaArriba, tapaFija - 0.3f);
                TapaFija = tapaFija;
                for (int i = 0; i < n; i++)
                {
                    var p = De(hits[i].collider);
                    if (p == null || !p.valida || p.r == null || !p.r.enabled) continue;
                    float min = p.r.bounds.min.y;
                    if (min < tope && ReglasDeInteriores.EsTechoDetectado(min, pies.y, camara.y)) Ver(p, pies, camara, ahora, tope);
                }
                // 2. Indice: piezas chatas alrededor del soldado (las celdas que puede alcanzar una pieza de LadoMaximo), con o sin collider.
                int alcance = Mathf.CeilToInt(LadoMaximo * 0.5f / Celda), cx = C(pies.x), cz = C(pies.z);
                for (int x = cx - alcance; x <= cx + alcance; x++)
                    for (int z = cz - alcance; z <= cz + alcance; z++)
                    {
                        if (!celdas.TryGetValue(Clave(x, z), out var l)) continue;
                        for (int i = 0; i < l.Count; i++)
                        {
                            var p = l[i];
                            if (!p.chata || p.b.min.y >= tope || !ReglasDeInteriores.EsTechoDetectado(p.b.min.y, pies.y, camara.y)) continue;
                            if (ReglasDeInteriores.Cubre(p.b, pies, p.oculta) || (dist > 1f && p.b.IntersectRay(linea, out float e) && e < dist - 0.6f)) Ver(p, pies, camara, ahora, tope);
                        }
                    }
                // 3. Fisica en la linea camara-soldado (lo que no esta en el indice).
                if (dist > 1f)
                {
                    n = Physics.SphereCastNonAlloc(camara, 0.08f, linea.direction, hits, dist - 0.6f, ~0, QueryTriggerInteraction.Ignore);
                    for (int i = 0; i < n; i++)
                    {
                        var p = De(hits[i].collider);
                        if (p == null || !p.valida || p.r == null || !p.r.enabled) continue;
                        float min = p.r.bounds.min.y;
                        if (min < tope && ReglasDeInteriores.EsTechoDetectado(min, pies.y, camara.y)) Ver(p, pies, camara, ahora, tope);
                    }
                }
            }

            for (int i = ocultas.Count - 1; i >= 0; i--)
            {
                var p = ocultas[i];
                // Algo de lo que tenia encima se movio (no era parte del edificio): vuelve a verse y no se lo toca mas.
                for (int k = p.encima.Count - 1; k >= 0; k--)
                {
                    var q = p.encima[k];
                    if (q.r == null || (q.r.transform.position - q.donde).sqrMagnitude <= 0.0004f) continue;
                    q.valida = false; q.chata = false; Pedir(q, false); p.encima.RemoveAt(k);
                }
                if (p.r != null && p.valida && ahora - p.vista <= ReglasDeInteriores.Retencion) continue;
                ocultas.RemoveAt(i);
                Mostrar(p);
            }
        }

        Pieza De(Collider c)
        {
            if (c == null) return null;
            if (!porCollider.TryGetValue(c, out var p)) porCollider[c] = p = Clasificar(c);
            return p;
        }

        void Ver(Pieza p, Vector3 pies, Vector3 camara, float ahora, float tope)
        {
            if (p.r == null || !p.r.enabled) return;
            // Un techo no se mueve: lo que cambio de lugar desde que se lo anoto (un helicoptero, una plataforma, una carga colgada) no lo es.
            if ((p.r.transform.position - p.donde).sqrMagnitude > 0.0004f) { p.valida = false; p.chata = false; return; }
            p.vista = ahora;
            if (p.oculta) return;
            p.oculta = true; ocultas.Add(p);
            Pedir(p, true);
            // Lo que esta apoyado encima: piezas del indice con el centro sobre este techo, que nacen de su cara de abajo para arriba y la camara mira de arriba.
            p.encima.Clear();
            var b = p.b;
            for (int x = C(b.min.x - 0.5f); x <= C(b.max.x + 0.5f); x++)
                for (int z = C(b.min.z - 0.5f); z <= C(b.max.z + 0.5f); z++)
                {
                    if (!celdas.TryGetValue(Clave(x, z), out var l)) continue;
                    for (int i = 0; i < l.Count; i++)
                    {
                        var q = l[i];
                        if (q == p || !q.valida || q.r == null) continue;
                        var c = q.b.center;
                        if (c.x < b.min.x - 0.5f || c.x > b.max.x + 0.5f || c.z < b.min.z - 0.5f || c.z > b.max.z + 0.5f) continue;
                        if (q.b.min.y < b.min.y - 0.3f || q.b.size.x > LadoMaximoDeLoDeEncima || q.b.size.z > LadoMaximoDeLoDeEncima) continue;
                        if (q.b.min.y >= tope || !ReglasDeInteriores.EsTechoDetectado(q.b.min.y, pies.y, camara.y)) continue;
                        p.encima.Add(q); Pedir(q, true);
                    }
                }
        }

        void Mostrar(Pieza p)
        {
            p.oculta = false;
            Pedir(p, false);
            for (int k = 0; k < p.encima.Count; k++) Pedir(p.encima[k], false);
            p.encima.Clear();
        }

        // Una pieza puede estar pedida por si misma y por varios techos que la tienen encima: vuelve cuando no la pide nadie.
        static void Pedir(Pieza p, bool ocultar)
        {
            if (ocultar) { if (p.pedidos++ == 0) OcultacionDeRenders.Pedir(p.r, OcultacionDeRenders.PorTechoDetectado, true); }
            else if (p.pedidos > 0 && --p.pedidos == 0) OcultacionDeRenders.Pedir(p.r, OcultacionDeRenders.PorTechoDetectado, false);
        }

        Pieza Clasificar(Collider c)
        {
            var nada = new Pieza();
            if (c is TerrainCollider || c is CharacterController || c is WheelCollider) return nada;
            var r = c.GetComponent<MeshRenderer>();
            if (r == null) r = c.GetComponentInParent<MeshRenderer>();
            if (r == null) { c.GetComponentsInChildren(false, tmp); if (tmp.Count == 1) r = tmp[0]; tmp.Clear(); }
            if (r == null) return nada;
            if (porRender.TryGetValue(r, out var p)) return p;
            var b = r.bounds;
            if (!EsEscenario(r) || b.size.x > 400f || b.size.z > 400f) return nada;
            p = new Pieza { r = r, valida = true, b = b, donde = r.transform.position, vista = float.NegativeInfinity };
            porRender[r] = p;
            return p;
        }
    }
}
