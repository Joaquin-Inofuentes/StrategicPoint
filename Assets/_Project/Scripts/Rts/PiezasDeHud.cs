using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SP.Rts
{
    // Los ladrillos del HUD del RTS: nodo, panel y texto.
    public static class PiezasDeHud
    {
        public static RectTransform Nodo(Transform padre, string nombre, Vector2 min, Vector2 max, Vector2 pos, Vector2 tam)
        {
            var rt = (RectTransform)new GameObject(nombre, typeof(RectTransform)).transform;
            rt.SetParent(padre, false);
            rt.anchorMin = min; rt.anchorMax = max; rt.anchoredPosition = pos; rt.sizeDelta = tam;
            return rt;
        }

        public static RectTransform Panel(Transform padre, string nombre, Vector2 ancla, Vector2 pos, Vector2 tam, float alfa)
        {
            var rt = Nodo(padre, nombre, ancla, ancla, pos, tam);
            rt.gameObject.AddComponent<Image>().color = new Color(0.07f, 0.09f, 0.12f, alfa);
            rt.gameObject.AddComponent<Outline>().effectColor = new Color(0.45f, 0.55f, 0.65f, 0.6f);
            return rt;
        }

        public static Text Texto(Transform padre, string contenido, int tam, TextAnchor ancla)
        {
            var rt = Nodo(padre, "Texto", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            var t = rt.gameObject.AddComponent<Text>();
            t.font = SP.Presentation.FuentesBelicas.Para(0); t.fontSize = tam; t.alignment = ancla; t.color = Color.white; t.text = contenido; t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow;
            t.gameObject.AddComponent<Shadow>().effectColor = new Color(0f, 0f, 0f, 0.9f);
            return t;
        }
    }

    // Lo que dice un boton al pasarle el raton por encima.
    public sealed class AlPasar : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        public System.Action<bool> Cambio;
        public void OnPointerEnter(PointerEventData e) => Cambio?.Invoke(true);
        public void OnPointerExit(PointerEventData e) => Cambio?.Invoke(false);
        void OnDisable() => Cambio?.Invoke(false);
    }
}
