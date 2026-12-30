using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SP.Presentation
{
    // PM2: los subtitulos de sonido ya no pasan por la cola de avisos del HUD: tienen su propia banda abajo, con hasta tres renglones y un
    // tamano elegible (CHICO / MEDIO / GRANDE en Configuraciones, guardado en PlayerPrefs). Asi el tamano afecta a los subtitulos reales.
    // Instancia unica autoconstruida (mismo patron que InteractHintView). El canvas va por encima de la pausa para que la vista previa
    // del selector de tamano se vea dentro de Configuraciones.
    public class SubtitulosView : MonoBehaviour
    {
        public const int TamanoBase = 22, MaximoDeRenglones = 3;
        public const float Segundos = 2.6f;

        static SubtitulosView instancia;
        struct Renglon { public string texto; public float vence; }
        readonly List<Renglon> renglones = new List<Renglon>();
        Canvas canvas; Text texto; Image fondo; CanvasGroup grupo;

        public static string TextoActual => instancia != null && instancia.texto != null ? instancia.texto.text : "";
        public static int TamanoDeFuenteActual => instancia != null && instancia.texto != null ? instancia.texto.fontSize : 0;
        public static int RenglonesVivos => instancia != null ? instancia.renglones.Count : 0;

        public static int TamanoDeFuente => Mathf.RoundToInt(TamanoBase * Subtitulos.Escala);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { instancia = null; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Crear() { if (Application.isPlaying) Asegurar(); }

        public static SubtitulosView Asegurar()
        {
            if (instancia != null) return instancia;
            if (!Application.isPlaying) return null;
            var go = new GameObject("SubtitulosView");
            DontDestroyOnLoad(go);
            instancia = go.AddComponent<SubtitulosView>();
            return instancia;
        }

        void Awake()
        {
            if (instancia != null && instancia != this) { Destroy(gameObject); return; }
            instancia = this;
            Construir();
            Subtitulos.TamanoCambio += AplicarTamano;
        }

        void OnDestroy() { Subtitulos.TamanoCambio -= AplicarTamano; if (instancia == this) instancia = null; }

        void Construir()
        {
            var go = new GameObject("SubtitulosCanvas", typeof(Canvas), typeof(CanvasScaler));
            go.transform.SetParent(transform, false);
            canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 920;
            var cs = go.GetComponent<CanvasScaler>();
            cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            cs.referenceResolution = new Vector2(1280f, 720f);
            SP.UI.UiKit.EscaladoSeguro(cs);

            var caja = new GameObject("Caja", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            caja.transform.SetParent(go.transform, false);
            fondo = caja.GetComponent<Image>(); fondo.color = new Color(0f, 0f, 0f, 0.6f); fondo.raycastTarget = false;
            grupo = caja.GetComponent<CanvasGroup>(); grupo.alpha = 0f; grupo.blocksRaycasts = false; grupo.interactable = false;
            var rc = (RectTransform)caja.transform;
            rc.anchorMin = rc.anchorMax = new Vector2(0.5f, 0f); rc.pivot = new Vector2(0.5f, 0f);
            rc.anchoredPosition = new Vector2(0f, 190f);

            var t = new GameObject("Texto", typeof(RectTransform), typeof(Text));
            t.transform.SetParent(caja.transform, false);
            texto = t.GetComponent<Text>();
            texto.font = FuentesBelicas.Para(0);
            texto.fontStyle = FontStyle.Bold; texto.alignment = TextAnchor.MiddleCenter; texto.raycastTarget = false;
            texto.color = new Color(1f, 0.95f, 0.75f);
            texto.horizontalOverflow = HorizontalWrapMode.Overflow; texto.verticalOverflow = VerticalWrapMode.Overflow;
            var rt = texto.rectTransform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = new Vector2(16f, 6f); rt.offsetMax = new Vector2(-16f, -6f);
            AplicarTamano();
        }

        void AplicarTamano()
        {
            if (texto == null) return;
            texto.fontSize = TamanoDeFuente;
            Redibujar();
        }

        public static void Mostrar(string linea, float segundos = Segundos)
        {
            if (string.IsNullOrEmpty(linea)) return;
            var v = Asegurar();
            if (v == null) return;
            float vence = Time.unscaledTime + segundos;
            for (int i = 0; i < v.renglones.Count; i++)
                if (v.renglones[i].texto == linea) { v.renglones[i] = new Renglon { texto = linea, vence = vence }; v.Redibujar(); return; }
            v.renglones.Add(new Renglon { texto = linea, vence = vence });
            while (v.renglones.Count > MaximoDeRenglones) v.renglones.RemoveAt(0);
            v.Redibujar();
        }

        // Linea de ejemplo para el selector de tamano de Configuraciones.
        public static void VistaPrevia() => Mostrar("[DISPARO] DERECHA >> 12 m", 3.2f);

        public static void Limpiar() { if (instancia != null) { instancia.renglones.Clear(); instancia.Redibujar(); } }

        void Redibujar()
        {
            if (texto == null) return;
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < renglones.Count; i++) { if (i > 0) sb.Append('\n'); sb.Append(renglones[i].texto); }
            texto.text = sb.ToString();
            if (renglones.Count == 0) { grupo.alpha = 0f; return; }
            float ancho = texto.preferredWidth + 40f, alto = texto.preferredHeight + 14f;
            ((RectTransform)fondo.transform).sizeDelta = new Vector2(Mathf.Max(120f, ancho), Mathf.Max(30f, alto));
        }

        void Update()
        {
            if (renglones.Count == 0) return;
            float ahora = Time.unscaledTime;
            bool cambio = false;
            for (int i = renglones.Count - 1; i >= 0; i--) if (ahora > renglones[i].vence) { renglones.RemoveAt(i); cambio = true; }
            if (cambio) Redibujar();
            if (renglones.Count == 0) { grupo.alpha = 0f; return; }
            float resto = renglones[renglones.Count - 1].vence - ahora;
            grupo.alpha = Mathf.Clamp01(Mathf.Min(1f, resto * 3f)) * (Subtitulos.Activos ? 1f : 0.85f);
        }
    }
}
