using UnityEngine;
using UnityEngine.UI;

namespace SP.Rts
{
    // El borde del cuadro de seleccion: cuatro tiras en las orillas. El relleno queda suave y se ve lo que se elige.
    public static class BordeDeRecuadro
    {
        public static void Poner(RectTransform recuadro, Color color, float grosor)
        {
            for (int i = 0; i < 4; i++)
            {
                var t = (RectTransform)new GameObject("Borde", typeof(RectTransform), typeof(Image)).transform;
                t.SetParent(recuadro, false);
                bool horizontal = i < 2; float lado = i % 2;
                t.anchorMin = horizontal ? new Vector2(0f, lado) : new Vector2(lado, 0f);
                t.anchorMax = horizontal ? new Vector2(1f, lado) : new Vector2(lado, 1f);
                t.pivot = new Vector2(horizontal ? 0.5f : lado, horizontal ? lado : 0.5f);
                t.anchoredPosition = Vector2.zero;
                t.sizeDelta = horizontal ? new Vector2(0f, grosor) : new Vector2(grosor, 0f);
                var img = t.GetComponent<Image>(); img.color = color; img.raycastTarget = false;
            }
        }
    }
}
