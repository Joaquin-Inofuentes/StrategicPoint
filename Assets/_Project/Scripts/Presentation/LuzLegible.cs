using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace SP.Presentation
{
    // Pedido del usuario ("que se vea menos oscuro"): los niveles son de noche, pero personajes, muros y suelo tienen que
    // distinguirse. Se aplica al cargar cada escena de juego, encima de lo que traiga guardado: asi vale igual para el
    // tutorial y los niveles 1 y 2 (escenas trabajadas a mano) que para los generados. Son minimos, no factores: aplicarlo
    // dos veces da lo mismo y una escena que ya es mas clara queda como esta.
    public static class LuzLegible
    {
        // Luz pareja: azulada para que siga siendo de noche.
        public static readonly Color Ambiente = new Color(0.55f, 0.60f, 0.72f);
        public const float LunaMinima = 1.25f;
        public const float ElevacionDeLaLuna = 52f;     // mas alta que la del cielo: a 21 grados el suelo casi no recibia luz
        public const float FuerzaDeSombra = 0.55f;      // sombras azuladas, no negras
        public static readonly Color Niebla = new Color(0.20f, 0.25f, 0.38f);
        public const float InicioDeNiebla = 70f, FinDeNiebla = 280f;
        public const string PrefijoDeSuelo = "M_Vestido_Suelo_";
        public static readonly Color AclaradoDelSuelo = new Color(1.45f, 1.45f, 1.5f);   // los suelos generados son casi negros

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => SceneManager.sceneLoaded -= AlCargar;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Enganchar() => SceneManager.sceneLoaded += AlCargar;

        static void AlCargar(Scene escena, LoadSceneMode modo)
        {
            if (EsDeJuego(SceneManager.GetActiveScene().name)) Aplicar(escena);
        }

        // La escena tiene luz horneada: lo que aparece en partida tambien tiene que ignorar las sondas.
        public static bool SinSondas { get; private set; }

        public static void SacarSondas(GameObject unidad)
        {
            foreach (var r in unidad.GetComponentsInChildren<Renderer>(true)) r.lightProbeUsage = LightProbeUsage.Off;
        }

        public static bool EsDeJuego(string escena)
            => escena != "SC_MainMenu" && escena != "SC_Loading" && escena != "SC_TestLevel" && escena.StartsWith("SC_") && !SP.Zombis.ModoZombi.EsEscena(escena) && !SP.Moba.JuegoMoba.EsEscena(escena) && escena != SP.Galerias.VisorDeGaleria.Escena;

        // Ambiente y niebla de la escena activa, y las luces direccionales de la escena recien cargada.
        public static void Aplicar(Scene escena)
        {
            var a = RenderSettings.ambientLight;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(Mathf.Max(a.r, Ambiente.r), Mathf.Max(a.g, Ambiente.g), Mathf.Max(a.b, Ambiente.b));
            // En las escenas con luz horneada la sonda ambiente sale del horneado y no sigue a ambientLight: se pone a mano.
            var sonda = new SphericalHarmonicsL2();
            sonda.AddAmbientLight(RenderSettings.ambientLight.linear);
            RenderSettings.ambientProbe = sonda;
            if (RenderSettings.fog)
            {
                var n = RenderSettings.fogColor;
                RenderSettings.fogColor = new Color(Mathf.Max(n.r, Niebla.r), Mathf.Max(n.g, Niebla.g), Mathf.Max(n.b, Niebla.b));
                if (RenderSettings.fogMode == FogMode.Linear)
                {
                    RenderSettings.fogStartDistance = Mathf.Max(RenderSettings.fogStartDistance, InicioDeNiebla);
                    RenderSettings.fogEndDistance = Mathf.Max(RenderSettings.fogEndDistance, FinDeNiebla);
                }
            }
            if (!escena.isLoaded) return;
            // Escenas horneadas de noche (tutorial y nivel 1): las sondas dejan soldados y cajas en negro. Sin ellas los objetos
            // moviles toman la luz ambiente de arriba. En el tutorial ademas los lightmaps dejaban muros y bloques negros.
            SinSondas = LightmapSettings.lightmaps.Length > 0;
            bool sinLightmaps = SinSondas && SceneManager.GetActiveScene().name == "SC_Tutorial";
            if (SinSondas)
                foreach (var raiz in escena.GetRootGameObjects())
                    foreach (var r in raiz.GetComponentsInChildren<Renderer>(true))
                    {
                        r.lightProbeUsage = LightProbeUsage.Off;
                        if (sinLightmaps) r.lightmapIndex = -1;
                    }
            foreach (var raiz in escena.GetRootGameObjects())
                foreach (var r in raiz.GetComponentsInChildren<MeshRenderer>(true))
                {
                    var mat = r.sharedMaterial;
                    if (mat == null || !mat.name.StartsWith(PrefijoDeSuelo)) continue;
                    var bloque = new MaterialPropertyBlock();
                    r.GetPropertyBlock(bloque);
                    bloque.SetColor("_BaseColor", AclaradoDelSuelo);
                    r.SetPropertyBlock(bloque);
                }
            foreach (var raiz in escena.GetRootGameObjects())
                foreach (var luz in raiz.GetComponentsInChildren<Light>(true))
                {
                    // La luna es la direccional con sombra; los rellenos sin sombra quedan como estan.
                    if (luz.type != LightType.Directional || luz.shadows == LightShadows.None) continue;
                    luz.intensity = Mathf.Max(luz.intensity, LunaMinima);
                    luz.shadowStrength = Mathf.Min(luz.shadowStrength, FuerzaDeSombra);
                    var giro = luz.transform.eulerAngles;
                    if (Mathf.DeltaAngle(0f, giro.x) < ElevacionDeLaLuna)
                        luz.transform.rotation = Quaternion.Euler(ElevacionDeLaLuna, giro.y, giro.z);
                }
        }
    }
}
