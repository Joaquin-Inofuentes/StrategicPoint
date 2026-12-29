using UnityEngine;
using UnityEngine.SceneManagement;
using SP.Mision;
using SP.Niveles;
using SP.Operacion;
using SP.Player;

namespace SP.Presentation
{
    // Fase Coherencia P3.11 (7.F-3): lenguaje de luz (ambar = objetivo) y nombres de zona. Una baliza ambar sigue al
    // objetivo actual de Nivel 1, Nivel 2 y los niveles nuevos (sin collider: no estorba a nadie).
    public sealed class SenaleticaDeNivel : MonoBehaviour
    {
        public static readonly Color Ambar = new Color(1f, 0.69f, 0.18f);
        public const float DistanciaMaxima = 15f, DesvioLateral = 1.8f, RadioDeZona = 25f;
        // Mismo orden que OperacionDirector.anclasDeZona (N1 ya anuncia sus bloques con AnuncioDeZonas).
        // Claves enteras (no "ZONA · " + nombre): asi la suite ve que cada entrada de LocTextos se usa.
        public static readonly string[] ZonasDeOperacion =
            { "ZONA · CUARTEL", "ZONA · MURALLA", "ZONA · CENTRO DE DATOS", "ZONA · PATIO DEL TANQUE", "ZONA · PLAZA", "ZONA · HELIPUERTO" };

        static Material material;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { material = null; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Crear()
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return;
            var go = new GameObject("SenaleticaDeNivel") { hideFlags = HideFlags.HideAndDontSave };
            DontDestroyOnLoad(go);
            go.AddComponent<SenaleticaDeNivel>();
        }

        GameObject baliza;
        int zonasDichas;
        OperacionDirector operacion;
        float proximo;

        // Punto del objetivo actual del nivel que este cargado.
        public static bool Objetivo(out Vector3 punto)
        {
            punto = default;
            var m = MisionDirector.Instancia;
            if (m != null)
            {
                if (m.Fase == FaseDeMision.Victoria || m.Fase == FaseDeMision.Derrota) return false;
                punto = m.PuntoObjetivoActual(); return punto != Vector3.zero;
            }
            var o = OperacionDirector.Instancia;
            if (o != null)
            {
                if (o.Fase == FaseOperacion.Victoria || o.Fase == FaseOperacion.Derrota) return false;
                if (o.ObjetivoDelAnillo(out var t, out _, out _)) { punto = t.position; return true; }
                if (o.GuiaPermitida(out punto)) return true;
                var destino = o.Fase == FaseOperacion.Extraer && o.heli != null ? o.heli : o.plaza;
                if (destino == null) return false;
                punto = destino.position; return true;
            }
            var g = GuiaDeNivel.Actual;
            if (g != null && !g.Terminado) { punto = g.PuntoObjetivo(); return true; }
            return false;
        }

        // Posicion de la baliza: al costado del objetivo (para no taparlo), siempre a menos de DistanciaMaxima.
        public static Vector3 PosicionDeBaliza(Vector3 objetivo) => objetivo + new Vector3(DesvioLateral, 0f, 0f);

        public static GameObject CrearBaliza()
        {
            var raiz = new GameObject("BalizaAmbar");
            if (material == null)
            {
                material = SafeMaterial.Create(Ambar);
                if (material.HasProperty("_EmissionColor")) { material.EnableKeyword("_EMISSION"); material.SetColor("_EmissionColor", Ambar * 2.5f); }
            }
            var poste = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            var col = poste.GetComponent<Collider>(); col.enabled = false;
            if (Application.isPlaying) SP.Core.Decorado.SinColision(col); else DestroyImmediate(col);
            poste.transform.SetParent(raiz.transform, false);
            poste.transform.localPosition = new Vector3(0f, 0.9f, 0f);
            poste.transform.localScale = new Vector3(0.12f, 0.9f, 0.12f);
            poste.GetComponent<Renderer>().sharedMaterial = material;
            var luz = new GameObject("LuzAmbar").AddComponent<Light>();
            luz.transform.SetParent(raiz.transform, false);
            luz.transform.localPosition = new Vector3(0f, 2.2f, 0f);
            luz.type = LightType.Point; luz.color = Ambar; luz.range = 9f; luz.intensity = 2.2f; luz.shadows = LightShadows.None;
            return raiz;
        }

        void Update()
        {
            if (Time.unscaledTime < proximo) return;
            proximo = Time.unscaledTime + 0.25f;
            if (!Objetivo(out var p))
            {
                if (baliza != null) baliza.SetActive(false);
            }
            else
            {
                if (baliza == null) baliza = CrearBaliza();
                baliza.SetActive(true);
                baliza.transform.position = PosicionDeBaliza(p);
            }
            AnunciarZona();
        }

        void AnunciarZona()
        {
            var o = OperacionDirector.Instancia;
            if (o == null || o.anclasDeZona == null || !SceneManager.GetActiveScene().name.StartsWith("SC_Operacion", System.StringComparison.Ordinal)) return;
            if (o != operacion) { operacion = o; zonasDichas = 0; }
            var drv = PlayerInputDriver.Activo;
            if (drv == null || !drv.enabled || drv.Brain == null || drv.Brain.Current == null || CinematicaDeOperacion.IntroActiva) return;
            var yo = drv.CurrentSeat.HasValue && drv.Vehicle != null ? drv.Vehicle.transform.position : drv.Brain.Current.transform.position;
            for (int i = 0; i < o.anclasDeZona.Length && i < ZonasDeOperacion.Length; i++)
            {
                var a = o.anclasDeZona[i];
                if (a == null || (zonasDichas & (1 << i)) != 0) continue;
                var d = a.position - yo; d.y = 0f;
                if (d.sqrMagnitude > RadioDeZona * RadioDeZona) continue;
                zonasDichas |= 1 << i;
                Feedback.Accion(SfxKind.Select, SP.Core.Loc.T(ZonasDeOperacion[i]), null, Feedback.Info, aviso: true, pulso: false, volumen: 0.4f);
                return;
            }
        }
    }
}
