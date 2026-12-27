using UnityEngine;
using UnityEngine.UI;
using SP.UI;

namespace SP.Historia
{
    // Piezas de interfaz comunes a las escenas, la radio y el diario.
    public static class UiDeHistoria
    {
        public static Canvas Lienzo(string nombre, int orden, Vector2 referencia)
        {
            var go = new GameObject(nombre, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var c = go.GetComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = orden;
            var e = go.GetComponent<CanvasScaler>(); e.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; e.referenceResolution = referencia;
            UiKit.EscaladoSeguro(e);
            return c;
        }

        static RectTransform Nodo(Transform padre, string nombre, System.Type componente)
        {
            var go = new GameObject(nombre, typeof(RectTransform), componente);
            go.transform.SetParent(padre, false);
            return (RectTransform)go.transform;
        }

        // Rectangulo por anclas (0..1 del padre) mas margenes en unidades del lienzo.
        public static RectTransform Anclar(RectTransform r, float x0, float y0, float x1, float y1, float margen = 0f)
        {
            r.anchorMin = new Vector2(x0, y0); r.anchorMax = new Vector2(x1, y1);
            r.offsetMin = new Vector2(margen, margen); r.offsetMax = new Vector2(-margen, -margen);
            return r;
        }

        public static Image Caja(Transform padre, string nombre, Color color, bool toca = false)
        {
            var im = Nodo(padre, nombre, typeof(Image)).GetComponent<Image>();
            im.color = color; im.raycastTarget = toca;
            return im;
        }

        public static RawImage Figura(Transform padre, string nombre, Texture textura)
        {
            var r = Nodo(padre, nombre, typeof(RawImage)).GetComponent<RawImage>();
            r.texture = textura; r.raycastTarget = false;
            return r;
        }

        public static Text Texto(Transform padre, string nombre, string texto, int tam, Color color, TextAnchor alinear = TextAnchor.MiddleLeft, FontStyle estilo = FontStyle.Normal)
        {
            var t = Nodo(padre, nombre, typeof(Text)).GetComponent<Text>();
            // Las fuentes del juego desde el principio. El cuerpo del texto va en la de lectura aunque sea grande: si no, el gestor de
            // fuentes le pone la de titulos (cambia toda letra de 26 o mas) y el dialogo se lee peor y ocupa mas.
            t.font = SP.Presentation.FuentesBelicas.Para(estilo == FontStyle.Bold ? tam : 0);
            t.text = texto; t.fontSize = tam; t.color = color; t.alignment = alinear; t.fontStyle = estilo; t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Truncate;
            t.resizeTextForBestFit = true; t.resizeTextMinSize = 10; t.resizeTextMaxSize = tam;
            return t;
        }

        public static Button Boton(Transform padre, string nombre, string texto, int tam, Color color, System.Action alTocar)
        {
            var im = Caja(padre, nombre, color, true);
            UiKit.Redondear(im);
            var b = im.gameObject.AddComponent<Button>();
            var t = Texto(im.transform, "Texto", texto, tam, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
            Anclar(t.rectTransform, 0f, 0f, 1f, 1f, 4f);
            if (alTocar != null) b.onClick.AddListener(() => alTocar());
            if (Application.isPlaying) ButtonSfx.Attach(b);
            return b;
        }

        // Segundos reales de este cuadro (no dependen de la camara lenta ni del modo dios). Grabando cuadro a cuadro manda el video.
        public static float Paso => Mathf.Min(Time.captureFramerate > 0 ? Time.captureDeltaTime : Time.unscaledDeltaTime, 0.1f);

        public static void Quitar(Object o)
        {
            if (o == null) return;
            if (Application.isPlaying) Object.Destroy(o); else Object.DestroyImmediate(o);
        }
    }
}
