using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SP.Core
{
    // Un panel denso (CONFIGURACIONES) en un celular: se agranda hasta que sus filas alcanzan para el dedo, sin salirse a lo ancho, y lo
    // que no entra a lo alto se recorre arrastrando (los deslizadores siguen tomando el arrastre horizontal). En computadora no hace nada.
    public class PanelConZoomTactil : MonoBehaviour, IDragHandler
    {
        public const float ZoomMaximo = 1.45f, Margen = 8f;
        RectTransform rt;
        Vector3 escala;
        float altoBase, corrido;
        bool activo;

        public static void Poner(GameObject panel)
        {
            if (panel == null || panel.GetComponent<PanelConZoomTactil>() != null) return;
            panel.AddComponent<PanelConZoomTactil>();
        }

        void OnEnable() { corrido = 0f; LateUpdate(); }   // arranca por arriba (corrido = cuanto se bajo desde ahi)

        // Publico para pruebas y capturas.
        public void LateUpdate()
        {
            if (rt == null) { rt = transform as RectTransform; if (rt == null) return; escala = rt.localScale; }
            var lienzo = GetComponentInParent<Canvas>();
            if (lienzo == null) return;
            lienzo = lienzo.rootCanvas;
            if (!EscalaDeUi.Tactil)
            {
                if (!activo) return;
                activo = false; rt.localScale = escala; rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, altoBase);
                return;
            }
            if (!activo) { activo = true; altoBase = rt.anchoredPosition.y; }
            var px = EscalaDeUi.Pixeles(lienzo);
            var s = EscalaDeUi.ZonaSegura(px.x, px.y);
            float k = Mathf.Max(0.01f, lienzo.scaleFactor);
            float ancho = s.width / k - 2f * Margen, alto = s.height / k - 2f * Margen;
            // Lo que de verdad ocupa: hay filas que sobresalen del rectangulo del panel.
            var b = RectTransformUtility.CalculateRelativeRectTransformBounds(rt);
            float w = Mathf.Max(rt.rect.width, 2f * Mathf.Max(Mathf.Abs(b.min.x), Mathf.Abs(b.max.x)));
            float zoom = Mathf.Clamp(ancho / Mathf.Max(1f, w), Mathf.Min(1f, ancho / Mathf.Max(1f, w)), ZoomMaximo);
            rt.localScale = escala * zoom;
            float sobra = Mathf.Max(0f, rt.rect.height * zoom - alto) * 0.5f;
            corrido = Mathf.Max(0f, corrido);
            float y = altoBase - sobra + Mathf.Min(corrido, 2f * sobra);
            rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, y);
        }

        public void OnDrag(PointerEventData e)
        {
            if (!activo) return;
            var lienzo = GetComponentInParent<Canvas>().rootCanvas;
            corrido += e.delta.y / Mathf.Max(0.01f, lienzo.scaleFactor);
        }
    }
}
