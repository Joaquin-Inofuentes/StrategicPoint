using UnityEngine;
using UnityEngine.UI;

namespace SP.Core
{
    // En un celular parado (alto > ancho) el juego no entra: aviso claro de girar el telefono, por encima de todo.
    public class AvisoDeGiro : MonoBehaviour
    {
        public const string Nombre = "SP_AvisoDeGiro";
        public static AvisoDeGiro Instancia { get; private set; }
        public Canvas Lienzo { get; private set; }
        public bool Visible => Lienzo != null && Lienzo.enabled;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Crear()
        {
            if (Instancia != null) return;
            var go = new GameObject(Nombre, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            DontDestroyOnLoad(go);
            Instancia = go.AddComponent<AvisoDeGiro>();
            Instancia.Armar();
        }

        void Armar()
        {
            Lienzo = GetComponent<Canvas>();
            Lienzo.renderMode = RenderMode.ScreenSpaceOverlay;
            Lienzo.sortingOrder = 32000;
            EscalaDeUi.Aplicar(GetComponent<CanvasScaler>(), new Vector2(540f, 960f));
            var fondo = new GameObject("Fondo", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            fondo.transform.SetParent(transform, false);
            fondo.color = new Color(0.02f, 0.03f, 0.05f, 1f);
            var f = fondo.rectTransform; f.anchorMin = Vector2.zero; f.anchorMax = Vector2.one; f.offsetMin = f.offsetMax = Vector2.zero;
            var t = new GameObject("Texto", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            t.transform.SetParent(fondo.transform, false);
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.text = "Girá el teléfono\n\nEl juego se usa acostado.";
            t.fontSize = 40; t.alignment = TextAnchor.MiddleCenter; t.color = Color.white; t.raycastTarget = false;
            var r = t.rectTransform; r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = new Vector2(30f, 0f); r.offsetMax = new Vector2(-30f, 0f);
            Lienzo.enabled = false;
        }

        void Update() => Refrescar();

        public void Refrescar()
        {
            if (Lienzo == null) return;
            var px = EscalaDeUi.Pixeles(Lienzo);
            bool ver = EscalaDeUi.Tactil && px.y > px.x;
            if (Lienzo.enabled != ver) Lienzo.enabled = ver;
        }
    }
}
