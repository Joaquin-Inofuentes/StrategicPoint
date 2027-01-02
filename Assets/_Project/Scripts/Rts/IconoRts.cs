using UnityEngine;
using UnityEngine.UI;
using SP.UI.Inicio;

namespace SP.Rts
{
    // Un icono cuadrado dibujado por codigo. El dibujo ocupa el centro (20..80 x 0..60) de una lamina de 100 x 60.
    public sealed class IconoRts : MaskableGraphic
    {
        string clave = "";

        public string Clave => clave;

        public static IconoRts Crear(Transform padre, float lado, Vector2 pos, Vector2? ancla = null)
        {
            var go = new GameObject("Icono", typeof(RectTransform), typeof(CanvasRenderer));
            go.transform.SetParent(padre, false);
            var i = go.AddComponent<IconoRts>();
            i.raycastTarget = false;
            var r = i.rectTransform;
            r.anchorMin = r.anchorMax = ancla ?? new Vector2(0.5f, 0.5f);
            r.pivot = new Vector2(0.5f, 0.5f);
            r.anchoredPosition = pos;
            i.Lado(lado);
            return i;
        }

        public void Lado(float lado) => rectTransform.sizeDelta = new Vector2(lado * Lapiz.Ancho / Lapiz.Alto, lado);

        public void Poner(string nueva)
        {
            if (nueva == clave) return;
            clave = nueva ?? "";
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            if (clave.Length > 0) DibujoDeIconosRts.Pintar(clave, new Lapiz(vh, rectTransform.rect, false));
        }
    }
}
