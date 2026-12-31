using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SP.UI.Inicio
{
    // Dibujo plano hecho por codigo (sin texturas ni material de terceros): las miniaturas de los modos y las viñetas de la pantalla
    // de carga. Cada lamina mide 100 x 60 (y hacia arriba) y se pinta con triangulos en la malla del propio elemento de interfaz,
    // asi se ve nitida en un celular y en un monitor grande.
    public sealed class Lapiz
    {
        public const float Ancho = 100f, Alto = 60f;

        public struct Rotulo { public float X, Y, Cuerpo; public string Texto; public Color Color; }

        readonly VertexHelper vh;
        readonly Rect caja;
        readonly float escala;
        readonly Vector2 origen;
        public readonly List<Rotulo> Rotulos;
        public readonly bool Tactil;   // las viñetas de controles cambian: teclas y mouse, o palanca y dedo

        public Lapiz(VertexHelper vh, Rect caja, bool tactil, List<Rotulo> rotulos = null)
        {
            this.vh = vh; this.caja = caja; Tactil = tactil; Rotulos = rotulos;
            Encajar(caja, out escala, out origen);
        }

        // La lamina entra entera y centrada en la caja.
        public static void Encajar(Rect caja, out float escala, out Vector2 origen)
        {
            escala = Mathf.Min(caja.width / Ancho, caja.height / Alto);
            origen = new Vector2(caja.center.x - Ancho * escala * 0.5f, caja.center.y - Alto * escala * 0.5f);
        }

        Vector2 P(float x, float y) => new Vector2(origen.x + x * escala, origen.y + y * escala);

        int Vert(Vector2 p, Color c) { vh.AddVert(p, c, Vector2.zero); return vh.currentVertCount - 1; }

        // Fondo de toda la caja (no solo la lamina): si la caja es mas ancha, no quedan franjas.
        public void Fondo(Color arriba, Color abajo)
        {
            if (vh == null) return;
            int a = Vert(new Vector2(caja.xMin, caja.yMin), abajo), b = Vert(new Vector2(caja.xMin, caja.yMax), arriba);
            int c = Vert(new Vector2(caja.xMax, caja.yMax), arriba), d = Vert(new Vector2(caja.xMax, caja.yMin), abajo);
            vh.AddTriangle(a, b, c); vh.AddTriangle(a, c, d);
        }

        // Franja de lado a lado de la caja (suelo, agua) entre dos alturas de la lamina.
        public void Franja(float y0, float y1, Color color)
        {
            if (vh == null) return;
            float a = Mathf.Max(caja.yMin, origen.y + y0 * escala), b = Mathf.Min(caja.yMax, origen.y + y1 * escala);
            if (y0 <= 0f) a = caja.yMin;
            if (y1 >= Alto) b = caja.yMax;
            int v0 = Vert(new Vector2(caja.xMin, a), color), v1 = Vert(new Vector2(caja.xMin, b), color);
            int v2 = Vert(new Vector2(caja.xMax, b), color), v3 = Vert(new Vector2(caja.xMax, a), color);
            vh.AddTriangle(v0, v1, v2); vh.AddTriangle(v0, v2, v3);
        }

        public void Poli(Color color, params float[] xy)
        {
            if (vh == null || xy.Length < 6) return;
            int primero = vh.currentVertCount;
            for (int i = 0; i + 1 < xy.Length; i += 2) Vert(P(xy[i], xy[i + 1]), color);
            for (int i = 1; i < xy.Length / 2 - 1; i++) vh.AddTriangle(primero, primero + i, primero + i + 1);
        }

        public void Caja(float x, float y, float ancho, float alto, Color color) => Poli(color, x, y, x, y + alto, x + ancho, y + alto, x + ancho, y);

        public void CajaGirada(float cx, float cy, float ancho, float alto, float grados, Color color)
        {
            float r = grados * Mathf.Deg2Rad, c = Mathf.Cos(r), s = Mathf.Sin(r), a = ancho * 0.5f, b = alto * 0.5f;
            Poli(color, cx - a * c + b * s, cy - a * s - b * c, cx - a * c - b * s, cy - a * s + b * c, cx + a * c - b * s, cy + a * s + b * c, cx + a * c + b * s, cy + a * s - b * c);
        }

        public void Tri(float x1, float y1, float x2, float y2, float x3, float y3, Color color) => Poli(color, x1, y1, x2, y2, x3, y3);

        public void Elipse(float cx, float cy, float rx, float ry, Color color, int lados = 22)
        {
            if (vh == null) return;
            int centro = Vert(P(cx, cy), color);
            for (int i = 0; i <= lados; i++)
            {
                float a = i * Mathf.PI * 2f / lados;
                Vert(P(cx + Mathf.Cos(a) * rx, cy + Mathf.Sin(a) * ry), color);
                if (i > 0) vh.AddTriangle(centro, centro + i, centro + i + 1);
            }
        }

        public void Circulo(float cx, float cy, float r, Color color) => Elipse(cx, cy, r, r, color);

        // Arco de corona entre dos angulos en grados (0 = derecha, antihorario). Anillo = arco completo.
        public void Arco(float cx, float cy, float r, float grosor, float desde, float hasta, Color color, int pasos = 20)
        {
            if (vh == null) return;
            float r0 = r - grosor * 0.5f, r1 = r + grosor * 0.5f;
            int primero = vh.currentVertCount;
            for (int i = 0; i <= pasos; i++)
            {
                float a = Mathf.Lerp(desde, hasta, i / (float)pasos) * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a);
                Vert(P(cx + c * r0, cy + s * r0), color); Vert(P(cx + c * r1, cy + s * r1), color);
                if (i > 0) { int k = primero + i * 2; vh.AddTriangle(k - 2, k - 1, k + 1); vh.AddTriangle(k - 2, k + 1, k); }
            }
        }

        public void Anillo(float cx, float cy, float r, float grosor, Color color) => Arco(cx, cy, r, grosor, 0f, 360f, color, 24);

        public void Linea(float x1, float y1, float x2, float y2, float grosor, Color color)
        {
            float dx = x2 - x1, dy = y2 - y1, largo = Mathf.Sqrt(dx * dx + dy * dy);
            if (largo < 0.001f) return;
            float nx = -dy / largo * grosor * 0.5f, ny = dx / largo * grosor * 0.5f;
            Poli(color, x1 - nx, y1 - ny, x1 + nx, y1 + ny, x2 + nx, y2 + ny, x2 - nx, y2 - ny);
        }

        public void Flecha(float x1, float y1, float x2, float y2, float grosor, Color color)
        {
            float dx = x2 - x1, dy = y2 - y1, largo = Mathf.Sqrt(dx * dx + dy * dy);
            if (largo < 0.001f) return;
            float ux = dx / largo, uy = dy / largo, punta = Mathf.Min(largo * 0.6f, grosor * 2.6f), ala = grosor * 1.7f;
            float bx = x2 - ux * punta, by = y2 - uy * punta;
            Linea(x1, y1, bx, by, grosor, color);
            Tri(x2, y2, bx - uy * ala, by + ux * ala, bx + uy * ala, by - ux * ala, color);
        }

        public void Estrella(float cx, float cy, float r, Color color)
        {
            for (int i = 0; i < 5; i++)
            {
                float a = (90f + i * 72f) * Mathf.Deg2Rad, b = a + 36f * Mathf.Deg2Rad, c = a - 36f * Mathf.Deg2Rad, r2 = r * 0.42f;
                Poli(color, cx, cy, cx + Mathf.Cos(c) * r2, cy + Mathf.Sin(c) * r2, cx + Mathf.Cos(a) * r, cy + Mathf.Sin(a) * r, cx + Mathf.Cos(b) * r2, cy + Mathf.Sin(b) * r2);
            }
        }

        // Letra o signo dentro del dibujo (la tecla W, un numero): lo unico escrito que llevan las laminas.
        public void Letra(float x, float y, float cuerpo, string texto, Color color)
        {
            if (Rotulos != null) Rotulos.Add(new Rotulo { X = x, Y = y, Cuerpo = cuerpo, Texto = texto, Color = color });
        }
    }

    public sealed class Dibujo : MaskableGraphic
    {
        [SerializeField] string clave;
        [SerializeField] bool tactil;
        readonly List<Text> letras = new List<Text>();
        readonly List<Lapiz.Rotulo> rotulos = new List<Lapiz.Rotulo>();

        public string Clave => clave;
        public int Letras => letras.Count;

        public static Dibujo Crear(Transform padre, string nombre, string clave, bool tactil = false)
        {
            var go = new GameObject(nombre, typeof(RectTransform), typeof(CanvasRenderer));
            go.transform.SetParent(padre, false);
            var d = go.AddComponent<Dibujo>();
            d.raycastTarget = false;
            d.Poner(clave, tactil);
            return d;
        }

        public void Poner(string nuevaClave, bool esTactil)
        {
            clave = nuevaClave; tactil = esTactil;
            foreach (var t in letras) if (t != null) { if (Application.isPlaying) Destroy(t.gameObject); else DestroyImmediate(t.gameObject); }
            letras.Clear(); rotulos.Clear();
            Laminas.Pintar(clave, new Lapiz(null, new Rect(0f, 0f, Lapiz.Ancho, Lapiz.Alto), tactil, rotulos));
            foreach (var r in rotulos)
            {
                var go = new GameObject("Letra", typeof(RectTransform), typeof(Text));
                go.transform.SetParent(transform, false);
                var t = go.GetComponent<Text>();
                t.font = SP.Presentation.FuentesBelicas.Para(24); t.text = r.Texto; t.color = r.Color; t.fontStyle = FontStyle.Bold;
                t.alignment = TextAnchor.MiddleCenter; t.raycastTarget = false;
                t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow;
                letras.Add(t);
            }
            ColocarLetras();
            SetVerticesDirty();
        }

        public void Recolocar() { ColocarLetras(); SetVerticesDirty(); }

        void ColocarLetras()
        {
            Lapiz.Encajar(rectTransform.rect, out float escala, out Vector2 origen);
            for (int i = 0; i < letras.Count && i < rotulos.Count; i++)
            {
                if (letras[i] == null) continue;
                var rt = letras[i].rectTransform;
                rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
                // origen esta en coordenadas locales del rect; el ancla es el centro del rect.
                rt.anchoredPosition = origen + new Vector2(rotulos[i].X, rotulos[i].Y) * escala - rectTransform.rect.center;
                rt.sizeDelta = new Vector2(rotulos[i].Cuerpo * escala * 3f, rotulos[i].Cuerpo * escala * 1.4f);
                // Cuerpo fijo y escala del objeto: el texto sigue nitido y no depende del tamaño de fuente minimo.
                float k = Mathf.Max(0.01f, rotulos[i].Cuerpo * escala / 24f);
                letras[i].fontSize = 24;
                rt.sizeDelta /= k;
                rt.localScale = new Vector3(k, k, 1f);
            }
        }

        protected override void OnRectTransformDimensionsChange()
        {
            base.OnRectTransformDimensionsChange();
            ColocarLetras();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            if (string.IsNullOrEmpty(clave)) return;
            Laminas.Pintar(clave, new Lapiz(vh, rectTransform.rect, tactil));
        }
    }
}
