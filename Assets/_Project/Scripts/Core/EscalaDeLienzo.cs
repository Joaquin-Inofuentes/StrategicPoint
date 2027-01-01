using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SP.Core
{
    // Reglas de celular de UN lienzo (las pone EscalaDeUi.Aplicar). En computadora no toca nada.
    //  - zona segura: los hijos del lienzo se anclan dentro del area util; los fondos a pantalla completa siguen de borde a borde;
    //  - letra: ningun texto queda por debajo del minimo legible;
    //  - dedo: el area tocable de cada boton llega al minimo sin cambiar su dibujo (raycastPadding).
    [DisallowMultipleComponent]
    public class EscalaDeLienzo : MonoBehaviour
    {
        const float Cada = 0.25f;
        Canvas lienzo;
        float proxima;
        readonly List<Text> textos = new List<Text>();
        readonly List<Selectable> botones = new List<Selectable>();
        // Anclas originales y las escritas: si otro codigo las cambia, la nueva pasa a ser la original.
        readonly Dictionary<RectTransform, (Vector2 min, Vector2 max, Vector2 puestoMin, Vector2 puestoMax)> anclas =
            new Dictionary<RectTransform, (Vector2, Vector2, Vector2, Vector2)>();

        void OnEnable() { proxima = 0f; Canvas.willRenderCanvases += Revisar; }
        void OnDisable() { Canvas.willRenderCanvases -= Revisar; }

        void Revisar()
        {
            if (!EscalaDeUi.Tactil || Time.unscaledTime < proxima) return;
            proxima = Time.unscaledTime + Cada;
            Aplicar();
        }

        // Publico para pruebas y capturas: aplica ya.
        public void Aplicar()
        {
            if (lienzo == null) lienzo = GetComponent<Canvas>();
            if (lienzo == null || !lienzo.isRootCanvas || lienzo.renderMode == RenderMode.WorldSpace) return;
            var px = EscalaDeUi.Pixeles(lienzo);
            var s = EscalaDeUi.ZonaSegura(px.x, px.y);
            var segura = Rect.MinMaxRect(s.xMin / px.x, s.yMin / px.y, s.xMax / px.x, s.yMax / px.y);
            foreach (Transform hijo in transform)
                if (hijo is RectTransform rt) Encajar(rt, segura);
            Letra();
            Dedo();
        }

        void Encajar(RectTransform rt, Rect segura)
        {
            bool llena = rt.anchorMin == Vector2.zero && rt.anchorMax == Vector2.one;
            // Un fondo (imagen a pantalla completa) no se encoge: se encajan sus hijos.
            if (llena && rt.TryGetComponent<Graphic>(out _))
            {
                foreach (Transform h in rt) if (h is RectTransform r) Encajar(r, segura);
                return;
            }
            if (!anclas.TryGetValue(rt, out var a) || a.puestoMin != rt.anchorMin || a.puestoMax != rt.anchorMax)
                a = (rt.anchorMin, rt.anchorMax, rt.anchorMin, rt.anchorMax);
            a.puestoMin = segura.min + Vector2.Scale(a.min, segura.size);
            a.puestoMax = segura.min + Vector2.Scale(a.max, segura.size);
            if (rt.anchorMin != a.puestoMin) rt.anchorMin = a.puestoMin;
            if (rt.anchorMax != a.puestoMax) rt.anchorMax = a.puestoMax;
            anclas[rt] = a;
        }

        void Letra()
        {
            int min = Mathf.CeilToInt(EscalaDeUi.LetraMinima(lienzo) - 0.01f);
            GetComponentsInChildren(false, textos);
            foreach (var t in textos)
            {
                if (t.resizeTextForBestFit)
                {
                    if (t.resizeTextMinSize < min) t.resizeTextMinSize = min;
                    if (t.resizeTextMaxSize < min) t.resizeTextMaxSize = min;
                }
                if (t.fontSize >= min) continue;
                t.fontSize = min;
                // Mejor que sobresalga a que desaparezca: la prueba de pantallas marca lo que ya no entra.
                t.verticalOverflow = VerticalWrapMode.Overflow;
            }
        }

        void Dedo()
        {
            float min = EscalaDeUi.BotonMinimo(lienzo);
            GetComponentsInChildren(false, botones);
            foreach (var b in botones)
            {
                var g = b.targetGraphic;
                if (g == null) continue;
                var r = g.rectTransform.rect;
                float dx = Mathf.Max(0f, (min - r.width) * 0.5f), dy = Mathf.Max(0f, (min - r.height) * 0.5f);
                g.raycastPadding = new Vector4(-dx, -dy, -dx, -dy);
            }
        }
    }
}
