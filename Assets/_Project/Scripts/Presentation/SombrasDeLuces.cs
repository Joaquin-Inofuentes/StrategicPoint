using System.Collections.Generic;
using UnityEngine;
using SP.Core;

namespace SP.Presentation
{
    // Bug #138 ("la luz no es real, no deberia pasar obstaculos"): las luces puntuales (farolas, luces de los edificios) proyectan sombra, asi la luz no
    // atraviesa paredes. Como el atlas de sombras de URP no alcanza para las ~60 luces del nivel (cada una usa 6 mapas), solo las 8 mas cercanas a la camara
    // la proyectan; las demas quedan sin sombra (estan lejos y no se nota). Los reflectores (spot) proyectan siempre: son 4 y cuestan 1 mapa cada uno.
    public class SombrasDeLuces : MonoBehaviour
    {
        // Bug #358/#357/#361/#365 (2026-11-06): con 8 puntuales eran 48 mapas de sombra (+4 reflectores) y no cabian en el atlas de 4096: URP avisaba
        // en CADA fotograma ("Reduced additional punctual light shadows resolution...") con stack trace; esa inundacion de la consola congelaba el
        // Editor ~2,4 s y las sombras costaban mucho de GPU. Con 2 puntuales son 12 mapas + 4 de reflectores = 16 (4x4 de 1024): entra justo.
        public const int MaximoDePuntuales = 2;
        // Bug #361 ("baja la intensidad de las luces, estan muy fuertes"): las luces de la escena se bajan una sola vez al descubrirlas.
        // Coherencia de la ciudad (2026-11-06): plaza 5,9 / farolas 4,6 / mansion 7,2 contra callejones 0,9: lo que pasa de TopeParejo se comprime al 30 %.
        public const float TopeParejo = 3f, TopeParejoReflector = 4f;
        // R2 (auditoria de rendimiento): el objeto ahora sobrevive al menu, o sea que esto rige tambien en la build. Con x0,65 la
        // build quedaba mas oscura que la que se jugaba (el usuario pidio lo contrario): solo se comprime lo que pasa del tope.
        public const float FactorDeIntensidadPuntual = 1f, FactorDeIntensidadReflector = 1f;
        readonly HashSet<Light> atenuadas = new HashSet<Light>();
        public static int LucesAtenuadas { get; private set; }
        readonly List<Light> puntuales = new List<Light>(80);
        float proximo, proximaBusqueda;
        readonly List<Light> solesCaidos = new List<Light>(4);
        static Vector3 desde;   // para ordenar por cercania sin crear un comparador por vuelta
        static readonly System.Comparison<Light> PorCercania = (a, b) => (a.transform.position - desde).sqrMagnitude.CompareTo((b.transform.position - desde).sqrMagnitude);
        static SombrasDeLuces instancia;   // lo crea solo Crear(): con la referencia alcanza, sin barrer la escena

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { instancia = null; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Crear()
        {
            if (instancia != null) return;
            var go = new GameObject("SombrasDeLuces") { hideFlags = HideFlags.HideInHierarchy };
            DontDestroyOnLoad(go);   // nace en el menu: sin esto moria al cargar el nivel
            instancia = go.AddComponent<SombrasDeLuces>();
        }

        // La atenuacion de una luz local (una sola vez por luz). La usan tambien las fotos de luz para verse como el juego.
        public static void Atenuar(Light l)
        {
            bool puntual = l.type == LightType.Point;
            float i = l.intensity * (puntual ? FactorDeIntensidadPuntual : FactorDeIntensidadReflector), tope = puntual ? TopeParejo : TopeParejoReflector;
            l.intensity = i > tope ? tope + (i - tope) * 0.3f : i;
        }

        // Opciones de ILUMINACION y BRILLO (menu de Configuraciones, AjustesDeJuego.Graficos): se aplican a las luces DIRECCIONALES (el sol) y al
        // ambiente, partiendo siempre de los valores que traia la escena. Iluminacion BAJA apaga todas las sombras; ALTA suaviza la del sol.
        readonly Dictionary<Light, (float intensidad, LightShadows sombra)> sol = new Dictionary<Light, (float, LightShadows)>();
        float ambienteBase = -1f; int versionAplicada = -1;
        Color colorBase;
        public static int SolesGestionados => instancia != null ? instancia.sol.Count : 0;

        void AplicarGraficos()
        {
            versionAplicada = SP.UI.AjustesDeJuego.VersionGrafica;
            float b = SP.UI.AjustesDeJuego.Brillo; var nivel = SP.UI.AjustesDeJuego.Iluminacion;
            foreach (var kv in sol)
            {
                var l = kv.Key; if (l == null) continue;
                l.intensity = kv.Value.intensidad * b;
                var s = kv.Value.sombra;
                l.shadows = nivel == SP.UI.AjustesDeJuego.NivelDeIluminacion.Baja ? LightShadows.None
                          : nivel == SP.UI.AjustesDeJuego.NivelDeIluminacion.Alta && s != LightShadows.None ? LightShadows.Soft : s;
            }
            if (ambienteBase < 0f) { ambienteBase = RenderSettings.ambientIntensity; colorBase = RenderSettings.ambientLight; }
            RenderSettings.ambientIntensity = ambienteBase * b;
            // Con ambiente plano (todas las escenas de noche) la intensidad no hace nada: el BRILLO va sobre el color.
            if (RenderSettings.ambientMode == UnityEngine.Rendering.AmbientMode.Flat) RenderSettings.ambientLight = colorBase * b;
        }

        readonly HashSet<Component> sinSondas = new HashSet<Component>();
        void SacarSondasALosNuevos()
        {
            var actores = SP.Core.ActorRegistry.All;
            for (int i = 0; i < actores.Count; i++)
                if (actores[i] != null && sinSondas.Add(actores[i])) LuzLegible.SacarSondas(actores[i].gameObject);
            var vehiculos = SP.Vehicles.Vehicle.Todos;
            for (int i = 0; i < vehiculos.Count; i++)
                if (vehiculos[i] != null && sinSondas.Add(vehiculos[i])) LuzLegible.SacarSondas(vehiculos[i].gameObject);
        }

        // Auditoria A01: URP dibuja 32 luces adicionales y los niveles vestidos encienden 49 faroles (58 luces en el N4). Quedan los
        // mas cercanos a lo que mira la camara; el resto del presupuesto es para reflectores, linternas, antorchas y fogonazos.
        public const int TopeDeFaroles = 18;
        readonly List<Light> faroles = new List<Light>(64);
        static readonly System.Comparison<Light> PorCercaniaEnElPiso = (a, b) => EnElPiso(a).CompareTo(EnElPiso(b));
        static float EnElPiso(Light l) { var d = l.transform.position - desde; d.y = 0f; return d.sqrMagnitude; }

        public static bool EsFarol(Light l) => l.type == LightType.Point && l.name == "Luz" && l.transform.parent != null && l.transform.parent.name.StartsWith("Luz_");

        // Solo se encienden o apagan los faroles del vestidor: ninguno cuenta para el juego (ni vision enemiga ni Luminaria).
        public static void LimitarFaroles(List<Light> lista, Vector3 foco, int tope)
        {
            lista.RemoveAll(l => l == null);
            desde = foco;
            lista.Sort(PorCercaniaEnElPiso);
            for (int i = 0; i < lista.Count; i++)
                if (lista[i].enabled != i < tope) lista[i].enabled = i < tope;
        }

        // Donde la camara corta el piso (vista tactica); mirando al horizonte, unos metros por delante.
        public static Vector3 FocoDe(Transform cam)
        {
            var f = cam.forward;
            float d = f.y < -0.1f ? Mathf.Min(-cam.position.y / f.y, 60f) : 15f;
            return cam.position + f * Mathf.Max(0f, d);
        }

        // Cada escena trae su propio ambiente: se vuelve a tomar como base.
        void OnEnable() { UnityEngine.SceneManagement.SceneManager.sceneLoaded += AlCargar; }
        void OnDisable() { UnityEngine.SceneManagement.SceneManager.sceneLoaded -= AlCargar; }
        void AlCargar(UnityEngine.SceneManagement.Scene e, UnityEngine.SceneManagement.LoadSceneMode m)
        {
            // Una escena aditiva no trae ambiente propio: volver a tomar la base acumularia el brillo.
            if (m == UnityEngine.SceneManagement.LoadSceneMode.Single)
            {
                ambienteBase = -1f;
                sol.Clear(); puntuales.Clear(); faroles.Clear(); atenuadas.Clear(); sinSondas.Clear();
                proximo = proximaBusqueda = 0f;   // las luces nuevas se ven ya, no a los 4 s
            }
            versionAplicada = -1;
        }

        void Update()
        {
            if (Time.unscaledTime < proximo) return;
            proximo = Time.unscaledTime + 0.4f;
            if (versionAplicada != SP.UI.AjustesDeJuego.VersionGrafica) AplicarGraficos();
            if (LuzLegible.SinSondas) SacarSondasALosNuevos();
            if (Time.unscaledTime >= proximaBusqueda)
            {
                proximaBusqueda = Time.unscaledTime + 4f;
                puntuales.Clear();
                faroles.Clear();
                // los soles de una escena descargada quedan como claves nulas: se podan para que el diccionario no crezca
                solesCaidos.Clear();
                foreach (var kv in sol) if (kv.Key == null) solesCaidos.Add(kv.Key);
                for (int i = 0; i < solesCaidos.Count; i++) sol.Remove(solesCaidos[i]);
                foreach (var l in FindObjectsByType<Light>(FindObjectsInactive.Exclude))
                {
                    if (l == null) continue;
                    SP.Operacion.PresupuestoDeLuces.Anotar(l);   // tope de 32 luces en OpenGL/movil (A01 p. 10)
                    if (EsFarol(l)) faroles.Add(l);
                    if (l.type == LightType.Point) puntuales.Add(l);
                    if (l.type == LightType.Directional && !sol.ContainsKey(l) && l.gameObject.scene.IsValid()) { sol[l] = (l.intensity, l.shadows); versionAplicada = -1; }
                    if ((l.type == LightType.Point || l.type == LightType.Spot) && atenuadas.Add(l) && l.gameObject.scene.IsValid() && l.GetComponentInParent<SP.Actors.Soldier>() == null)
                    { Atenuar(l); LucesAtenuadas++; }
                }
            }
            var cam = CamaraPrincipal.Actual;
            if (cam == null) return;
            var p = cam.transform.position;
            LimitarFaroles(faroles, FocoDe(cam.transform), TopeDeFaroles);
            puntuales.RemoveAll(l => l == null);
            desde = p;
            puntuales.Sort(PorCercania);
            for (int i = 0; i < puntuales.Count; i++)
            {
                var l = puntuales[i];
                int tope = SP.UI.AjustesDeJuego.Iluminacion == SP.UI.AjustesDeJuego.NivelDeIluminacion.Baja || SP.UI.AjustesDeJuego.CalidadActual == 0 ? 0 : MaximoDePuntuales;
                bool si = i < tope && (l.transform.position - p).sqrMagnitude < (l.range + 40f) * (l.range + 40f);
                var quiero = si ? LightShadows.Hard : LightShadows.None;
                if (l.shadows != quiero) l.shadows = quiero;
            }
        }
    }
}
