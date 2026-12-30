using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using SP.Actors;
using SP.Core;
using SP.Operacion;
using SP.Vehicles;

namespace SP.Presentation
{
    // Fase Coherencia P3.9 (7.F-1): limpieza en juego de Tutorial, Nivel 1 y Nivel 2 (las escenas no se regeneran).
    // Es conservador: solo toca props de ambientacion (P_Env_ / P_Esc_) chicos, sin logica propia y sin ObstacleMarker
    // (la cobertura y lo destructible son jugabilidad). "Apagar" = renderers y colliders deshabilitados; no destruye nada.
    // Se apaga con -sinlimpieza. No corre sin dispositivo grafico (suite sin graficos).
    public sealed class AjustesDeNivelCoherencia : MonoBehaviour
    {
        public const float HuecoMaximo = 0.15f, TamanoMaximoDeProp = 3.5f, AnchoDeRuta = 3.4f, AltoDeRuta = 2.2f;
        static readonly string[] PrefijosDeProp = { "P_Env_", "P_Esc_" };
        static readonly string[] NoSonProps = { "Edificio", "Casa", "Muro", "Piso", "Suelo", "Arbol" };
        static readonly string[] ElevadosPorDiseno = { "Toldo", "Techo", "Cornisa", "Parapeto", "Ventan", "Balcon", "Barand", "Letrero", "Cartel", "Rotulo", "Farol", "Luz", "Pasarela", "Arco", "Dintel", "Antena", "Baliza", "Guirnalda", "Bombilla", "Neon", "Copa", "Cabeza", "Reloj", "Escalera", "Chimenea", "Aire", "Flor", "Remate", "Led", "Pilastra", "Marco", "Placa", "Lampara", "Cielo", "Horizonte", "Fus", "Lluvia", "Niebla", "Humo" };
        static readonly string[] MarcasDeJuego = { "Marcador", "Anillo", "Circulo", "Zona", "Baliza", "Objetivo" };

        public sealed class Informe
        {
            public int Bajados, Flotantes, Duplicados, DentroDeEdificios, SobreLaRuta, Materiales;
            public int Total => Bajados + Flotantes + Duplicados + DentroDeEdificios + SobreLaRuta + Materiales;
            public override string ToString() => $"bajados={Bajados} flotantes apagados={Flotantes} duplicados={Duplicados} dentro de edificios={DentroDeEdificios} sobre la ruta={SobreLaRuta} materiales={Materiales}";
        }

        public static bool EsEscenaDeLimpieza(string nombre) =>
            nombre == "SC_Gameplay" || nombre == "SC_Tutorial" || (nombre != null && nombre.StartsWith("SC_Operacion", StringComparison.Ordinal));

        static readonly Dictionary<Material, Material> corregidos = new Dictionary<Material, Material>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { corregidos.Clear(); }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Crear()
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return;
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-sinlimpieza") >= 0) return;
            var go = new GameObject("AjustesDeNivelCoherencia") { hideFlags = HideFlags.HideAndDontSave };
            DontDestroyOnLoad(go);
            go.AddComponent<AjustesDeNivelCoherencia>();
        }

        readonly HashSet<Scene> hechas = new HashSet<Scene>();
        readonly List<Scene> pendientes = new List<Scene>();
        float proximo = 1.5f;
        OperacionDirector rutaHecha;

        void Update()
        {
            if (Time.unscaledTime < proximo) return;
            proximo = Time.unscaledTime + 2f;
            hechas.RemoveWhere(s => !s.isLoaded);
            pendientes.Clear();
            bool enNivel = false;
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                var s = SceneManager.GetSceneAt(i);
                if (!s.isLoaded || !EsEscenaDeLimpieza(s.name)) continue;
                enNivel = true;
                if (!hechas.Contains(s)) pendientes.Add(s);
            }
            if (!enNivel) return;
            if (pendientes.Count > 0)
            {
                var raices = new List<GameObject>();
                var tmp = new List<GameObject>();
                foreach (var s in pendientes) { hechas.Add(s); tmp.Clear(); s.GetRootGameObjects(tmp); raices.AddRange(tmp); }
                if (SceneManager.GetActiveScene().name == "SC_Gameplay" || SceneManager.GetActiveScene().name == "SC_Tutorial")
                    LimpiezaDeDuplicados.Limpiar(out _);   // en SC_Operacion ya corre sola al cargar cada sector
                var informe = Aplicar(raices);
                if (informe.Total > 0) GameLog.Line("Limpieza de nivel: " + informe);
            }
            var d = OperacionDirector.Instancia;
            if (d != null && d != rutaHecha && d.rutaDelTanque != null && d.rutaDelTanque.Length >= 2)
            {
                rutaHecha = d;
                var puntos = new List<Vector3>();
                foreach (var r in d.rutaDelTanque) if (r != null) puntos.Add(r.position);
                var raices = new List<GameObject>(); var tmp = new List<GameObject>();
                foreach (var s in hechas) { tmp.Clear(); s.GetRootGameObjects(tmp); raices.AddRange(tmp); }
                int n = DespejarRuta(raices, puntos);
                if (n > 0) GameLog.Line($"Limpieza de nivel: {n} props apagados sobre la ruta del tanque");
            }
        }

        // ---------------------------------------------------------------- aplicacion
        public static Informe Aplicar(IList<GameObject> raices)
        {
            var informe = new Informe();
            Physics.SyncTransforms();
            var todos = new List<MeshRenderer>();
            foreach (var r in raices) if (r != null) todos.AddRange(r.GetComponentsInChildren<MeshRenderer>(false));
            var props = Props(todos);
            ApagarDuplicados(props, informe);
            ApagarDentroDeEdificios(props, informe);
            Apoyar(props, todos, informe);
            CorregirPaleta(todos, informe);
            Physics.SyncTransforms();
            return informe;
        }

        static bool Empieza(string n, string[] prefijos) { foreach (var p in prefijos) if (n.StartsWith(p, StringComparison.Ordinal)) return true; return false; }
        static bool Contiene(string n, string[] trozos) { foreach (var p in trozos) if (n.IndexOf(p, StringComparison.Ordinal) >= 0) return true; return false; }

        // Raiz del prop (el antecesor mas cercano con prefijo de ambientacion) o null si no es un prop que se pueda tocar.
        public static Transform RaizDeProp(Transform t)
        {
            Transform raiz = null;
            for (var q = t; q != null; q = q.parent) if (Empieza(q.name, PrefijosDeProp)) { raiz = q; break; }
            if (raiz == null || Contiene(raiz.name, NoSonProps)) return null;
            for (var q = t; q != null; q = q.parent) if (Contiene(q.name, ElevadosPorDiseno)) return null;
            if (raiz.GetComponentInParent<ObstacleMarker>() != null || raiz.GetComponentInParent<Soldier>() != null || raiz.GetComponentInParent<Vehicle>() != null) return null;
            if (raiz.GetComponentInParent<Rigidbody>() != null || raiz.GetComponentInParent<Animator>() != null) return null;
            if (raiz.GetComponentInChildren<MonoBehaviour>(true) != null) return null;   // tiene logica propia: lo maneja otro sistema
            return raiz;
        }

        sealed class Prop { public Transform raiz; public Bounds caja; public bool loteado, apagado; }

        static List<Prop> Props(List<MeshRenderer> todos)
        {
            var mapa = new Dictionary<Transform, Prop>();
            var lista = new List<Prop>();
            foreach (var mr in todos)
            {
                if (mr == null || !mr.enabled) continue;
                var raiz = RaizDeProp(mr.transform);
                if (raiz == null) continue;
                if (!mapa.TryGetValue(raiz, out var p)) { p = new Prop { raiz = raiz, caja = mr.bounds }; mapa[raiz] = p; lista.Add(p); }
                else p.caja.Encapsulate(mr.bounds);
                if (mr.isPartOfStaticBatch) p.loteado = true;
            }
            lista.RemoveAll(p => Mathf.Max(p.caja.size.x, Mathf.Max(p.caja.size.y, p.caja.size.z)) > TamanoMaximoDeProp);
            return lista;
        }

        static void Apagar(Transform raiz)
        {
            foreach (var r in raiz.GetComponentsInChildren<Renderer>(true)) r.enabled = false;
            foreach (var c in raiz.GetComponentsInChildren<Collider>(true)) c.enabled = false;
        }

        static void ApagarDuplicados(List<Prop> props, Informe informe)
        {
            var vistos = new Dictionary<string, List<Prop>>();
            foreach (var p in props)
            {
                string n = p.raiz.name; int i = n.IndexOf(" (", StringComparison.Ordinal); if (i > 0) n = n.Substring(0, i);
                if (!vistos.TryGetValue(n, out var l)) vistos[n] = l = new List<Prop>();
                bool copia = false;
                foreach (var o in l)
                    if ((o.caja.center - p.caja.center).sqrMagnitude < 0.15f * 0.15f && (o.caja.size - p.caja.size).sqrMagnitude < 0.01f) { copia = true; break; }
                if (copia) { Apagar(p.raiz); p.apagado = true; informe.Duplicados++; }
                else l.Add(p);
            }
        }

        static bool EsEdificio(Transform t)
        {
            for (var q = t; q != null; q = q.parent)
                if (q.name.StartsWith("Edificio", StringComparison.Ordinal) || q.name.StartsWith("Casa", StringComparison.Ordinal) || q.name.StartsWith("P_Op_Ciudad_Edificio", StringComparison.Ordinal) || q.name.StartsWith("P_Esc_Edificio", StringComparison.Ordinal) || q.name.StartsWith("P_Esc_Casa", StringComparison.Ordinal)) return true;
            return false;
        }

        // Props SIN collider con 40 % o mas de su caja dentro de un edificio (mismo criterio que la auditoria R13, categoria E).
        static void ApagarDentroDeEdificios(List<Prop> props, Informe informe)
        {
            var buf = new Collider[64];
            foreach (var p in props)
            {
                if (p.apagado || p.raiz.GetComponentInChildren<Collider>() != null) continue;
                var b = p.caja; float vol = b.size.x * b.size.y * b.size.z;
                if (vol < 0.01f || b.size.y < 0.05f) continue;
                int n = Physics.OverlapBoxNonAlloc(b.center, b.extents, buf, Quaternion.identity, ~0, QueryTriggerInteraction.Ignore);
                for (int i = 0; i < n; i++)
                {
                    if (!EsEdificio(buf[i].transform)) continue;
                    var cb = buf[i].bounds; var min = Vector3.Max(b.min, cb.min); var max = Vector3.Min(b.max, cb.max);
                    if (max.x <= min.x || max.y <= min.y || max.z <= min.z) continue;
                    if ((max.x - min.x) * (max.y - min.y) * (max.z - min.z) / vol < 0.4f) continue;
                    Apagar(p.raiz); p.apagado = true; informe.DentroDeEdificios++; break;
                }
            }
        }

        // Flotantes: sin nada que lo sostenga o lo toque. Con piso debajo se baja; sin piso (o loteado, que no se puede mover) se apaga.
        static void Apoyar(List<Prop> props, List<MeshRenderer> todos, Informe informe)
        {
            var buf = new Collider[32];
            var golpes = new RaycastHit[16];
            // De abajo hacia arriba: en una pila, el de abajo se corrige antes que el que se apoya en el.
            props.Sort((a, c) => a.caja.min.y.CompareTo(c.caja.min.y));
            foreach (var p in props)
            {
                if (p.apagado) continue;
                var b = p.caja;
                bool toca = false;
                int n = Physics.OverlapBoxNonAlloc(b.center, b.extents + Vector3.one * HuecoMaximo, buf, Quaternion.identity, ~0, QueryTriggerInteraction.Ignore);
                for (int i = 0; i < n && !toca; i++) toca = !buf[i].transform.IsChildOf(p.raiz);
                if (toca) continue;
                float hueco = float.MaxValue;
                for (int k = 0; k < 5; k++)
                {
                    var o = new Vector3(b.center.x, b.min.y + 0.05f, b.center.z);
                    if (k > 0) { o.x += (k <= 2 ? 0.8f : -0.8f) * b.extents.x; o.z += (k % 2 == 0 ? 0.8f : -0.8f) * b.extents.z; }
                    int h = Physics.RaycastNonAlloc(o, Vector3.down, golpes, 6f, ~0, QueryTriggerInteraction.Ignore);
                    for (int i = 0; i < h; i++)
                        if (!golpes[i].collider.transform.IsChildOf(p.raiz)) hueco = Mathf.Min(hueco, b.min.y - golpes[i].point.y);
                }
                if (hueco <= HuecoMaximo) continue;
                // Apoyos sin collider (una caja sobre otra caja decorativa).
                foreach (var mr in todos)
                {
                    if (mr == null || !mr.enabled || mr.transform.IsChildOf(p.raiz)) continue;
                    var s = mr.bounds;
                    if (s.max.x < b.min.x || s.min.x > b.max.x || s.max.z < b.min.z || s.min.z > b.max.z || s.min.y > b.min.y) continue;
                    float g = b.min.y - s.max.y;
                    if (g < hueco) hueco = Mathf.Max(g, 0f);
                }
                if (hueco <= HuecoMaximo) continue;
                if (hueco > 5.9f || p.loteado) { Apagar(p.raiz); p.apagado = true; informe.Flotantes++; }
                else { p.raiz.position += Vector3.down * hueco; p.caja.center += Vector3.down * hueco; informe.Bajados++; Physics.SyncTransforms(); }
            }
        }

        // ---------------------------------------------------------------- ruta de vehiculos
        public static bool SobreLaRuta(Bounds b, IList<Vector3> ruta)
        {
            for (int i = 0; i + 1 < ruta.Count; i++)
            {
                Vector3 a = ruta[i], c = ruta[i + 1];
                float dx = c.x - a.x, dz = c.z - a.z, l2 = dx * dx + dz * dz;
                if (l2 < 0.01f) continue;
                float t = Mathf.Clamp01(((b.center.x - a.x) * dx + (b.center.z - a.z) * dz) / l2);
                float px = a.x + dx * t - b.center.x, pz = a.z + dz * t - b.center.z;
                float piso = Mathf.Lerp(a.y, c.y, t);
                if (px * px + pz * pz < AnchoDeRuta * AnchoDeRuta * 0.25f && b.max.y > piso + 0.15f && b.min.y < piso + AltoDeRuta) return true;
            }
            return false;
        }

        public static int DespejarRuta(IList<GameObject> raices, IList<Vector3> ruta)
        {
            var todos = new List<MeshRenderer>();
            foreach (var r in raices) if (r != null) todos.AddRange(r.GetComponentsInChildren<MeshRenderer>(false));
            int n = 0;
            foreach (var p in Props(todos))
                if (p.caja.size.y >= 0.15f && SobreLaRuta(p.caja, ruta)) { Apagar(p.raiz); n++; }
            return n;
        }

        // ---------------------------------------------------------------- paleta (D2)
        // Fuera de paleta: verdes lima y violetas/magentas neon, y todo material con nombre de nieve.
        public static bool FueraDePaleta(Color c)
        {
            Color.RGBToHSV(c, out float h, out float s, out float v);
            return s > 0.85f && v > 0.85f && ((h > 0.22f && h < 0.42f) || (h > 0.70f && h < 0.93f));
        }

        // Mismo valor, apagado hacia el ambar/gris de la noche tactica.
        public static Color Corregido(Color c)
        {
            Color.RGBToHSV(c, out _, out _, out float v);
            var r = Color.HSVToRGB(0.11f, 0.25f, v * 0.55f); r.a = c.a; return r;
        }

        static bool EsNieve(string n) => n.IndexOf("nieve", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("nevad", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("snow", StringComparison.OrdinalIgnoreCase) >= 0;

        public static string PropiedadDeColor(Material m) => m.HasProperty("_BaseColor") ? "_BaseColor" : m.HasProperty("_Color") ? "_Color" : null;

        static void CorregirPaleta(List<MeshRenderer> todos, Informe informe)
        {
            foreach (var mr in todos)
            {
                if (mr == null || !mr.enabled) continue;
                var m = mr.sharedMaterial;
                if (m == null) continue;
                var prop = PropiedadDeColor(m);
                if (prop == null || !(EsNieve(m.name) || FueraDePaleta(m.GetColor(prop)))) continue;
                if (mr.GetComponentInParent<Soldier>() != null || mr.GetComponentInParent<Vehicle>() != null) continue;
                bool marca = false;
                for (var q = mr.transform; q != null && !marca; q = q.parent) marca = Contiene(q.name, MarcasDeJuego);
                if (marca) continue;   // las marcas de juego (circulo verde del tutorial, anillos) son informacion, no decorado
                if (!corregidos.TryGetValue(m, out var nuevo) || nuevo == null)
                {
                    nuevo = new Material(m) { name = m.name + "_Coherente" };
                    nuevo.SetColor(prop, Corregido(m.GetColor(prop)));
                    if (nuevo.HasProperty("_EmissionColor")) nuevo.SetColor("_EmissionColor", Color.black);
                    corregidos[m] = nuevo;
                }
                mr.sharedMaterial = nuevo;
                informe.Materiales++;
            }
        }
    }
}
