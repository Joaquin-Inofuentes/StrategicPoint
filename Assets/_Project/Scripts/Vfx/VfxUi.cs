using UnityEngine;
using UnityEngine.UI;

namespace SP.Vfx
{
    // Capa de interfaz: marca de golpe, flecha de dano, borde de pantalla y cartel. El centro queda libre: el borde solo
    // oscurece las orillas y con alfa topeado.
    public sealed class VfxUi : MonoBehaviour
    {
        public const float AlfaMaximoDeBorde = 0.35f;

        static VfxUi actual;
        public static VfxUi Actual => actual != null ? actual : (actual = new GameObject("SP_VfxUi").AddComponent<VfxUi>().Armar());

        public Canvas Lienzo { get; private set; }
        Image borde, flecha;
        RectTransform marca;
        Image[] rayas;
        Text cartel, subtitulo;
        float tBorde, tFlecha, tMarca, tCartel, fuerza;
        static Sprite sBorde, sArco;

        public float AlfaDeBorde => borde.color.a;

        VfxUi Armar()
        {
            actual = this;
            Lienzo = gameObject.AddComponent<Canvas>();
            Lienzo.renderMode = RenderMode.ScreenSpaceOverlay;
            Lienzo.sortingOrder = 40;
            var escala = gameObject.AddComponent<CanvasScaler>();
            escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            escala.referenceResolution = new Vector2(1920f, 1080f);
            escala.matchWidthOrHeight = 0.5f;

            borde = Imagen("Borde", SpriteDeBorde());
            var r = borde.rectTransform;
            r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero;

            flecha = Imagen("Dano", SpriteDeArco());
            flecha.rectTransform.sizeDelta = new Vector2(620f, 620f);

            marca = new GameObject("Marca", typeof(RectTransform)).GetComponent<RectTransform>();
            marca.SetParent(transform, false);
            rayas = new Image[4];
            for (int i = 0; i < 4; i++)
            {
                var img = Imagen("Raya", null);
                img.rectTransform.SetParent(marca, false);
                img.rectTransform.sizeDelta = new Vector2(16f, 3f);
                float a = 45f + 90f * i;
                img.rectTransform.localRotation = Quaternion.Euler(0f, 0f, a);
                img.rectTransform.anchoredPosition = new Vector2(Mathf.Cos(a * Mathf.Deg2Rad), Mathf.Sin(a * Mathf.Deg2Rad)) * 18f;
                rayas[i] = img;
            }

            cartel = Letras("Cartel", 56, new Vector2(0f, -150f));
            subtitulo = Letras("Subtitulo", 28, new Vector2(0f, -205f));
            Aplicar();
            return this;
        }

        Image Imagen(string nombre, Sprite sprite)
        {
            var img = new GameObject(nombre, typeof(RectTransform)).AddComponent<Image>();
            img.transform.SetParent(transform, false);
            img.sprite = sprite;
            img.raycastTarget = false;
            img.color = Color.clear;
            return img;
        }

        Text Letras(string nombre, int tamano, Vector2 donde)
        {
            var t = new GameObject(nombre, typeof(RectTransform)).AddComponent<Text>();
            t.transform.SetParent(transform, false);
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.fontSize = tamano;
            t.fontStyle = FontStyle.Bold;
            t.alignment = TextAnchor.MiddleCenter;
            t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.rectTransform.anchorMin = t.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            t.rectTransform.anchoredPosition = donde;
            t.color = Color.clear;
            var sombra = t.gameObject.AddComponent<Shadow>();
            sombra.effectDistance = new Vector2(2f, -2f);
            return t;
        }

        public static void Golpe(bool baja = false)
        {
            if (Vfx.Apagado) return;
            var u = Actual;
            u.tMarca = baja ? 0.4f : 0.18f;
            foreach (var i in u.rayas) i.color = baja ? new Color(1f, 0.35f, 0.25f) : Color.white;
            u.Aplicar();
        }

        // angulo en grados respecto del frente de la camara (0 = adelante, 90 = derecha).
        public static void DanoDesde(float angulo, float cantidad = 0.6f)
        {
            if (Vfx.Apagado || !VfxNucleo.Valido(angulo)) return;
            var u = Actual;
            u.tFlecha = 1.2f;
            u.flecha.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -angulo);
            u.Aplicar();
            Borde(new Color(0.75f, 0.05f, 0.03f), cantidad * 0.6f);
        }

        // Para estados propios: dano (rojo), veneno (verde), frio (celeste), curacion...
        public static void Borde(Color color, float cantidad = 0.6f)
        {
            if (Vfx.Apagado || !VfxNucleo.Valido(cantidad)) return;
            var u = Actual;
            u.fuerza = Mathf.Clamp01(cantidad);
            u.tBorde = 1f;
            u.borde.color = color;
            u.Aplicar();
        }

        public static void Cartel(string titulo, string detalle = "", Color? color = null)
        {
            if (Vfx.Apagado) return;
            var u = Actual;
            u.cartel.text = titulo;
            u.subtitulo.text = detalle;
            u.cartel.color = color ?? new Color(1f, 0.82f, 0.35f);
            u.subtitulo.color = Color.white;
            u.tCartel = 3f;
            u.Aplicar();
        }

        public void Tick(float dt)
        {
            tBorde = Mathf.Max(0f, tBorde - dt);
            tFlecha = Mathf.Max(0f, tFlecha - dt);
            tMarca = Mathf.Max(0f, tMarca - dt);
            tCartel = Mathf.Max(0f, tCartel - dt);
            Aplicar();
        }

        void Aplicar()
        {
            Alfa(borde, Mathf.Min(AlfaMaximoDeBorde, fuerza * tBorde));
            Alfa(flecha, Mathf.Clamp01(tFlecha) * 0.85f, new Color(1f, 0.2f, 0.15f));
            foreach (var i in rayas) Alfa(i, Mathf.Clamp01(tMarca * 8f));
            marca.localScale = Vector3.one * (1f + tMarca);
            Alfa(cartel, Mathf.Clamp01(tCartel * 2f));
            Alfa(subtitulo, Mathf.Clamp01(tCartel * 2f));
        }

        static void Alfa(Graphic g, float a, Color? rgb = null)
        {
            var c = rgb ?? g.color;
            c.a = a;
            g.color = c;
        }

        static Sprite Dibujar(string nombre, int lado, System.Func<float, float, float> alfa)
        {
            var t = new Texture2D(lado, lado, TextureFormat.RGBA32, false) { name = nombre, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            var px = new Color32[lado * lado];
            for (int y = 0; y < lado; y++)
                for (int x = 0; x < lado; x++)
                    px[y * lado + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(alfa((x + 0.5f) / lado * 2f - 1f, (y + 0.5f) / lado * 2f - 1f)) * 255f));
            t.SetPixels32(px);
            t.Apply();
            var s = Sprite.Create(t, new Rect(0f, 0f, lado, lado), new Vector2(0.5f, 0.5f), 100f);
            s.hideFlags = HideFlags.HideAndDontSave;
            return s;
        }

        // Transparente en todo el centro; sube solo cerca de las orillas.
        static Sprite SpriteDeBorde() => sBorde != null ? sBorde : (sBorde = Dibujar("SP_Borde", 128, (u, v) =>
        {
            float d = Mathf.Max(Mathf.Abs(u), Mathf.Abs(v)) * 0.6f + Mathf.Sqrt(u * u + v * v) * 0.4f;
            return Mathf.SmoothStep(0f, 1f, (d - 0.78f) / 0.3f);
        }));

        static Sprite SpriteDeArco() => sArco != null ? sArco : (sArco = Dibujar("SP_Arco", 256, (u, v) =>
        {
            float r = Mathf.Sqrt(u * u + v * v), a = Mathf.Abs(Mathf.Atan2(u, v));
            return (1f - Mathf.Abs(r - 0.9f) / 0.08f) * Mathf.Clamp01((0.5f - a) * 4f);
        }));

        void Update() => Tick(Time.unscaledDeltaTime);
        void OnDestroy() { if (actual == this) actual = null; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => actual = null;
    }
}
