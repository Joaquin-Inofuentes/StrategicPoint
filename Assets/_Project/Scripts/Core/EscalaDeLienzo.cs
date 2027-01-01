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

        // Igual con la letra: se recuerda como estaba cada texto para volver al girar o al dejar de ser tactil.
        struct Estado
        {
            public int Cuerpo, Min, Max; public bool Ajusta; public VerticalWrapMode Corte; public HorizontalWrapMode Renglon;
            public static Estado De(Text t) => new Estado { Cuerpo = t.fontSize, Min = t.resizeTextMinSize, Max = t.resizeTextMaxSize, Ajusta = t.resizeTextForBestFit, Corte = t.verticalOverflow, Renglon = t.horizontalOverflow };
            public bool Igual(Estado o) => Cuerpo == o.Cuerpo && Min == o.Min && Max == o.Max && Ajusta == o.Ajusta && Corte == o.Corte && Renglon == o.Renglon;
            public void En(Text t) { t.fontSize = Cuerpo; t.resizeTextMinSize = Min; t.resizeTextMaxSize = Max; t.resizeTextForBestFit = Ajusta; t.verticalOverflow = Corte; t.horizontalOverflow = Renglon; }
        }
        readonly Dictionary<Text, (Estado original, Estado puesto)> letras = new Dictionary<Text, (Estado, Estado)>();
        bool aplicado;

        void OnEnable() { proxima = 0f; Canvas.willRenderCanvases += Revisar; }
        void OnDisable() { Canvas.willRenderCanvases -= Revisar; }

        void Revisar()
        {
            if (EscalaDeUi.TactilDePrueba.HasValue) return;   // en pruebas y capturas aplica quien fija la medida
            if ((!EscalaDeUi.Tactil && !aplicado) || Time.unscaledTime < proxima) return;
            proxima = Time.unscaledTime + Cada;
            Aplicar();
        }

        // Publico para pruebas y capturas: aplica ya.
        public void Aplicar()
        {
            if (lienzo == null) lienzo = GetComponent<Canvas>();
            if (lienzo == null || !lienzo.isRootCanvas || lienzo.renderMode == RenderMode.WorldSpace) return;
            var px = EscalaDeUi.Pixeles(lienzo);
            aplicado = EscalaDeUi.Tactil;
            var s = aplicado ? EscalaDeUi.ZonaSegura(px.x, px.y) : new Rect(0f, 0f, px.x, px.y);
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
            int min = aplicado ? Mathf.CeilToInt(EscalaDeUi.LetraMinima(lienzo) - 0.01f) : 0;
            GetComponentsInChildren(false, textos);
            foreach (var t in textos)
            {
                var ahora = Estado.De(t);
                if (!letras.TryGetValue(t, out var l) || !l.puesto.Igual(ahora)) l = (ahora, ahora);   // otro codigo lo cambio
                var q = l.original;
                // Con ajuste automatico alcanza con subir el piso, siempre que la caja de para una linea de ese cuerpo.
                if (q.Ajusta && t.rectTransform.rect.height >= min * 1.2f) { q.Min = Mathf.Max(q.Min, min); q.Max = Mathf.Max(q.Max, min); }
                else if ((q.Ajusta ? q.Max : q.Cuerpo) < min)
                {
                    // Mejor que sobresalga a que desaparezca: la prueba de pantallas marca lo que ya no entra.
                    q.Cuerpo = min; q.Ajusta = false; q.Corte = VerticalWrapMode.Overflow;
                    if (t.text.IndexOf(' ') < 0 && t.text.IndexOf('\n') < 0) q.Renglon = HorizontalWrapMode.Overflow;   // una palabra no se parte
                }
                if (!q.Igual(ahora)) q.En(t);
                l.puesto = q;
                letras[t] = l;
            }
        }

        void Dedo()
        {
            float min = aplicado ? EscalaDeUi.BotonMinimo(lienzo) : 0f;
            GetComponentsInChildren(false, botones);
            foreach (var b in botones)
            {
                var g = b.targetGraphic;
                if (g == null) continue;
                var r = g.rectTransform.rect;
                // El margen va en unidades del boton: si un padre lo agranda o achica (zoom de un panel), se descuenta.
                float k = Mathf.Max(0.05f, Mathf.Abs(g.rectTransform.lossyScale.x / Mathf.Max(0.0001f, lienzo.transform.lossyScale.x)));
                float dx = Mathf.Max(0f, (min / k - r.width) * 0.5f), dy = Mathf.Max(0f, (min / k - r.height) * 0.5f);
                g.raycastPadding = new Vector4(-dx, -dy, -dx, -dy);
            }
        }
    }
}
