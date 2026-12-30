using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using SP.Core;
using SP.Operacion;
using SP.Player;

namespace SP.UI
{
    // Fase Coherencia P3.11 (7.F-3): briefing de a lo sumo 3 lineas al empezar cada nivel, que hila la campana.
    // Espera a que termine la intro (el driver esta apagado mientras tanto) y se desvanece solo.
    public sealed class BriefingDeNivel : MonoBehaviour
    {
        public const float Segundos = 9f, Fundido = 0.8f;
        public const float AnchoEnElTutorial = 420f, CentroEnElTutorial = 0.18f;

        // Mayusculas sin tilde (R13). Las traducciones estan en LocTextos.
        public static string[] LineasDe(string escena)
        {
            var mision = SP.Campana.MisionActiva.Actual;
            if (mision != null && mision.Mapa == escena)
                return new[] { mision.Titulo, "ACTO " + mision.Campana.Acto.Numero + " · " + mision.Campana.Titulo, mision.Objetivos[0].Texto };
            if (SP.Horda.HordaActiva.Mapa == escena)
                return new[] { "SUPERVIVENCIA POR OLAS", "AGUANTÁ CON TU ESCUADRA TODO LO QUE PUEDAS.", "ENTRE OLA Y OLA, [Ñ] PARA RECLUTAR." };
            switch (escena)
            {
                case "SC_Tutorial": return new[] { "ENTRENAMIENTO", "APRENDÉ A MOVERTE, MANDAR Y USAR EL TANQUE.", "ESTA NOCHE SALE EL PRIMER OPERATIVO." };
                case "SC_Gameplay": return new[] { "NIVEL 1 · RESCATE EN LA ALDEA", "EL ENEMIGO RETIENE A UN CIVIL.", "TOMÁ EL CENTRO, SACALO Y VOLVÉ AL HELICOPTERO." };
                case "SC_Operacion": return new[] { "NIVEL 2 · ASALTO AL CUARTEL", "EL CIVIL REVELO DONDE ESTA EL MANDO ENEMIGO.", "ENTRÁ, ROBÁ LOS DATOS Y ESCAPÁ CON ELLOS." };
                case "SC_Nivel3": return new[] { "NIVEL 3 · PUENTE CORTADO", "LOS DATOS MARCAN EL PUENTE COMO SU RUTA DE REFUERZO.", "TOMALO ANTES DE QUE LO VUELEN." };
                case "SC_Nivel4": return new[] { "NIVEL 4 · REFINERIA EN LLAMAS", "LA REFINERIA ABASTECE A SUS BLINDADOS.", "SABOTEALA." };
                case "SC_Nivel5": return new[] { "NIVEL 5 · LA ANTENA", "SIN ANTENA EL ENEMIGO QUEDA SORDO.", "TOMALA Y RESISTÍ." };
                case "SC_Dominio": return new[] { "DOMINIO · BATALLA POR EL CRUCE", "TOMÁ Y SOSTENÉ LAS BANDERAS.", "LLEGÁ A LA META DE PUNTOS. [Ñ] COMPRÁ REFUERZOS." };
                case "SC_Bandera_Rio": return new[] { "BANDERA · PASO DEL RIO", "ROBA SU BANDERA Y TRAELA A TU BASE.", "LA TUYA TIENE QUE ESTAR EN CASA. [Ñ] COMPRAR." };
                case "SC_Bandera_Cantera": return new[] { "BANDERA · LA CANTERA", "ROBA SU BANDERA Y TRAELA A TU BASE.", "LA TUYA TIENE QUE ESTAR EN CASA. [Ñ] COMPRAR." };
                case "SC_DominioBruma": return new[] { "DOMINIO · CIUDADELA BRUMA", "TOMÁ Y SOSTENÉ LAS BANDERAS.", "LLEGÁ A LA META DE PUNTOS. [Ñ] COMPRÁ REFUERZOS." };
                default: return null;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Crear()
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return;
            var go = new GameObject("BriefingDeNivel") { hideFlags = HideFlags.HideAndDontSave };
            DontDestroyOnLoad(go);
            go.AddComponent<BriefingDeNivel>();
        }

        string escena = "";
        int carga = -1;
        string[] lineas;
        CanvasGroup grupo;
        GameObject panel;
        float visible = -1f;

        void Update()
        {
            var activa = SceneManager.GetActiveScene();
            if (activa.handle.GetHashCode() != carga || activa.name != escena)
            {
                carga = activa.handle.GetHashCode(); escena = activa.name;
                lineas = LineasDe(escena);
                Quitar();
            }
            if (lineas == null) return;
            if (panel == null)
            {
                var drv = PlayerInputDriver.Activo;
                if (drv == null || !drv.enabled || CinematicaDeOperacion.IntroActiva) return;
                panel = Armar(lineas, out grupo);
                visible = 0f;
                return;
            }
            visible += Time.unscaledDeltaTime;
            grupo.alpha = Mathf.Clamp01(Mathf.Min(visible, Segundos - visible) / Fundido);
            if (visible >= Segundos) { Quitar(); lineas = null; }
        }

        void Quitar()
        {
            if (panel != null) Destroy(panel);
            panel = null;
        }

        public static GameObject Armar(string[] lineas, out CanvasGroup grupo)
        {
            var raiz = new GameObject("PanelDeBriefing", typeof(Canvas), typeof(CanvasScaler), typeof(CanvasGroup));
            var cv = raiz.GetComponent<Canvas>(); cv.renderMode = RenderMode.ScreenSpaceOverlay; cv.sortingOrder = 40;
            var sc = raiz.GetComponent<CanvasScaler>(); sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; sc.referenceResolution = new Vector2(1280f, 720f); UiKit.EscaladoSeguro(sc);
            grupo = raiz.GetComponent<CanvasGroup>(); grupo.alpha = 0f; grupo.blocksRaycasts = false; grupo.interactable = false;
            var fondo = new GameObject("Fondo", typeof(RectTransform), typeof(Image));
            var rf = (RectTransform)fondo.transform; rf.SetParent(raiz.transform, false);
            // En el tutorial el panel de pasos ocupa la derecha (desde ~0,4 del ancho en 960x540): el briefing va angosto y a la izquierda.
            bool entrenamiento = lineas[0] == "ENTRENAMIENTO";
            float ancho = entrenamiento ? AnchoEnElTutorial : 660f;
            rf.anchorMin = rf.anchorMax = new Vector2(entrenamiento ? CentroEnElTutorial : 0.5f, 0.66f); rf.sizeDelta = new Vector2(ancho, 136f);
            var im = fondo.GetComponent<Image>(); im.color = new Color(0.03f, 0.04f, 0.06f, 0.78f); im.raycastTarget = false;
            var fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            for (int i = 0; i < lineas.Length; i++)
            {
                var go = new GameObject("Linea" + i, typeof(RectTransform), typeof(Text));
                var r = (RectTransform)go.transform; r.SetParent(rf, false);
                r.anchorMin = r.anchorMax = new Vector2(0.5f, 1f); r.sizeDelta = new Vector2(ancho - 20f, 36f); r.anchoredPosition = new Vector2(0f, -28f - i * 40f);
                var t = go.GetComponent<Text>(); t.font = fuente; t.text = Loc.T(lineas[i]); t.alignment = TextAnchor.MiddleCenter; t.raycastTarget = false;
                t.fontSize = i == 0 ? 30 : 23; t.fontStyle = i == 0 ? FontStyle.Bold : FontStyle.Normal;
                t.color = i == 0 ? SP.Presentation.SenaleticaDeNivel.Ambar : Color.white;
                t.resizeTextForBestFit = true; t.resizeTextMinSize = 11; t.resizeTextMaxSize = t.fontSize;
            }
            return raiz;
        }
    }
}
