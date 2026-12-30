using SP.Historia;
using UnityEngine;
using UnityEngine.UI;

namespace SP.Vfx
{
    // Capa sobre las escenas de historia: transicion de capitulo, barrido entre tomas y clima segun el fondo. Solo MIRA
    // EscenaDeHistoria.Activa (no toca sus archivos). Tiempo sin escala: la escena corre con el juego congelado. Nunca tapa
    // el cuadro de texto (30 % inferior) ni el titulo.
    public sealed class VfxHistoria : MonoBehaviour
    {
        public const int MaxPiezas = 24;                  // tope declarado: 18 de clima + 4 bandas + velo + linea
        public const float AlfaMaximoDeClima = 0.3f;
        const int Motas = 18, Bandas = 4;

        EscenaDeHistoria vista;
        Canvas lienzo;
        Image velo, linea;
        readonly Image[] motas = new Image[Motas], bandas = new Image[Bandas];
        int indice;
        float tCapitulo, tToma, reloj;
        static Sprite suave;

        public Canvas Lienzo => lienzo;
        public int Piezas => lienzo == null ? 0 : lienzo.transform.childCount;

        void Update() => Tick(Mathf.Min(Time.unscaledDeltaTime, 0.1f), EscenaDeHistoria.Activa);

        public void Tick(float dt, EscenaDeHistoria escena)
        {
            if (Vfx.Apagado || escena == null) { if (lienzo != null) lienzo.enabled = false; vista = null; return; }
            if (lienzo == null) Armar();
            lienzo.enabled = true;
            if (escena != vista) { vista = escena; indice = escena.Indice; tCapitulo = 1.4f; tToma = 0f; reloj = 0f; }
            else if (escena.Indice != indice) { indice = escena.Indice; tToma = 0.45f; }
            reloj += dt;
            tCapitulo = Mathf.Max(0f, tCapitulo - dt);
            tToma = Mathf.Max(0f, tToma - dt);

            // Capitulo nuevo: una linea dorada se abre desde el centro con un velo calido que se apaga.
            float k = 1f - tCapitulo / 1.4f;
            velo.color = new Color(1f, 0.75f, 0.35f, Mathf.Clamp01(tCapitulo - 0.6f) * 0.35f);
            linea.rectTransform.sizeDelta = new Vector2(Mathf.Lerp(0f, 1500f, 1f - (1f - k) * (1f - k)), 4f);
            linea.color = new Color(1f, 0.82f, 0.45f, Mathf.Clamp01(tCapitulo * 2f));
            // Cambio de toma: la misma linea, corta, cruza de izquierda a derecha.
            if (tToma > 0f && tCapitulo <= 0f)
            {
                linea.rectTransform.sizeDelta = new Vector2(380f, 3f);
                linea.color = new Color(1f, 0.82f, 0.45f, tToma * 1.6f);
                linea.rectTransform.anchoredPosition = new Vector2(Mathf.Lerp(-640f, 640f, 1f - tToma / 0.45f), 290f);
            }
            else linea.rectTransform.anchoredPosition = new Vector2(0f, 290f);
            Clima(escena.Capitulo.Fondo);
        }

        void Clima(Fondo f)
        {
            Color c; Vector2 tam, vel; bool niebla = false;
            switch (f)
            {
                case Fondo.Puente: c = new Color(0.7f, 0.82f, 1f, 0.25f); tam = new Vector2(2f, 46f); vel = new Vector2(-60f, -720f); break;   // lluvia
                case Fondo.Refineria: c = new Color(1f, 0.5f, 0.15f, 0.3f); tam = new Vector2(9f, 9f); vel = new Vector2(20f, 55f); break;      // brasas
                case Fondo.Campamento: c = new Color(1f, 0.65f, 0.25f, 0.25f); tam = new Vector2(7f, 7f); vel = new Vector2(6f, 38f); break;    // chispas del fogon
                case Fondo.Cruce: c = new Color(0.9f, 0.75f, 0.5f, 0.2f); tam = new Vector2(70f, 6f); vel = new Vector2(260f, -6f); break;       // polvo que cruza
                case Fondo.Antena: c = new Color(0.85f, 0.9f, 1f, 0.25f); tam = new Vector2(7f, 7f); vel = new Vector2(45f, -40f); break;       // nieve
                default: c = new Color(0.8f, 0.85f, 0.95f, 0.14f); tam = new Vector2(12f, 12f); vel = new Vector2(10f, -12f); niebla = true; break;
            }
            for (int i = 0; i < Motas; i++)
            {
                float s = Mathf.Repeat(i * 0.6180339f, 1f);
                var v = vel * (0.7f + 0.6f * s);
                var r = motas[i].rectTransform;
                r.sizeDelta = tam;
                r.anchoredPosition = new Vector2(Mathf.Repeat(s * 3571f + v.x * reloj, 1280f) - 640f, Mathf.Repeat(i * 97f + v.y * reloj, 400f) - 130f);
                motas[i].color = c;
                motas[i].sprite = tam.x == tam.y ? suave : null;   // redondas; las rayas quedan rectas
            }
            for (int i = 0; i < Bandas; i++)
            {
                var r = bandas[i].rectTransform;
                r.sizeDelta = new Vector2(620f, 90f);
                r.anchoredPosition = new Vector2(Mathf.Repeat(i * 410f + reloj * (14f + 6f * i), 1900f) - 950f, -60f + i * 28f);
                bandas[i].color = new Color(c.r, c.g, c.b, niebla ? 0.1f : 0f);
            }
        }

        void Armar()
        {
            var go = new GameObject("SP_VfxHistoria", typeof(RectTransform));
            go.transform.SetParent(transform, false);
            lienzo = go.AddComponent<Canvas>();
            lienzo.renderMode = RenderMode.ScreenSpaceOverlay;
            lienzo.sortingOrder = 1001;   // por encima de la escena (1000)
            var escala = go.AddComponent<CanvasScaler>();
            escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            escala.referenceResolution = new Vector2(1280f, 720f);
            escala.matchWidthOrHeight = 0.5f;
            if (suave == null) suave = Suave();
            for (int i = 0; i < Bandas; i++) { bandas[i] = Pieza("Banda"); bandas[i].sprite = suave; }
            for (int i = 0; i < Motas; i++) motas[i] = Pieza("Mota");
            velo = Pieza("Velo");
            velo.rectTransform.sizeDelta = new Vector2(2400f, 1400f);
            linea = Pieza("Linea");
        }

        Image Pieza(string nombre)
        {
            var img = new GameObject(nombre, typeof(RectTransform)).AddComponent<Image>();
            img.transform.SetParent(lienzo.transform, false);
            img.raycastTarget = false;
            img.color = Color.clear;
            return img;
        }

        static Sprite Suave()
        {
            const int n = 64;
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f;
                    px[y * n + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(1f - Mathf.Sqrt(u * u + v * v)) * 255f));
                }
            t.SetPixels32(px); t.Apply();
            var s = Sprite.Create(t, new Rect(0f, 0f, n, n), new Vector2(0.5f, 0.5f), 100f);
            s.hideFlags = HideFlags.HideAndDontSave;
            return s;
        }
    }
}
