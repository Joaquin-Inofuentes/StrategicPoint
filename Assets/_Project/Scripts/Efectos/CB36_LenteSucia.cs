using System.Collections.Generic;
using SP.Core;
using SP.Player;
using SP.Vehicles;
using UnityEngine;
using UnityEngine.UI;

namespace SP.Efectos
{
    public enum TipoDeMancha { Gota, Barro, Polvo }

    // CB-36: gotas, barro y polvo sobre la pantalla (explosion cercana, barro al manejar, lluvia del bosque). Se limpian
    // solas en 1-2 s. Van debajo del HUD y no bloquean el mouse.
    public sealed class CB36_LenteSucia : EfectoDeCampo
    {
        public const float RadioDeExplosion = 10f;
        const float VidaMin = 1.1f, VidaMax = 2f;

        struct Mancha
        {
            public RawImage Imagen;
            public float Resta, Dura, Alfa;
            public bool Cae;
        }

        static Texture2D gota, barro, polvo;

        readonly List<Mancha> manchas = new List<Mancha>(24);
        readonly Stack<RawImage> libres = new Stack<RawImage>(24);
        readonly System.Random azar = new System.Random(3601);
        Transform lienzo;
        float hastaGota, hastaBarro;

        public override string Codigo => "CB-36";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(0, 24, 30f);
        public override int Instancias => manchas.Count;

        // Desde donde se "ve": el soldado poseido; sin el, la camara. Las comprobaciones lo fijan.
        public static Vector3? Prueba;

        bool Jugador(out Vector3 p)
        {
            if (Prueba.HasValue) { p = Prueba.Value; return true; }
            var d = PlayerInputDriver.Activo;
            if (d != null && d.Brain != null && d.Brain.Current != null) { p = d.Brain.Current.transform.position; return true; }
            return CB2630Ojo.En(out p);
        }

        protected override void AlIniciar()
        {
            hastaGota = 1f;
            hastaBarro = 0f;
            var go = new GameObject("SP_LenteSucia", typeof(RectTransform));
            go.transform.SetParent(Raiz, false);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = -5;
            lienzo = go.transform;
            Escuchar<GrenadeExplodedEvent>(e => Explosion(e.Position));
            Escuchar<VehicleDestroyedEvent>(e => { if (e.Vehicle != null) Explosion(e.Vehicle.transform.position); });
        }

        void Explosion(Vector3 donde)
        {
            if (!Jugador(out var p)) return;
            var d = donde - p;
            d.y = 0f;
            float k = 1f - d.magnitude / RadioDeExplosion;
            if (k <= 0f) return;
            Ensuciar(TipoDeMancha.Polvo, 2 + Mathf.RoundToInt(k * 3f));
            if (Contexto.SuperficieEn(donde) == SuperficieDeCampo.Barro) Ensuciar(TipoDeMancha.Barro, 1 + Mathf.RoundToInt(k * 4f));
        }

        public void Ensuciar(TipoDeMancha tipo, int cantidad)
        {
            cantidad = Mathf.RoundToInt(cantidad * Intensidad);
            for (int i = 0; i < cantidad && manchas.Count < Tope.Instancias; i++)
            {
                var img = libres.Count > 0 ? libres.Pop() : Crear();
                var r = img.rectTransform;
                // Contra los bordes: el centro de la pantalla queda legible.
                float x = Entre(0.02f, 0.98f), y = Entre(0.02f, 0.98f);
                if (Mathf.Abs(x - 0.5f) < 0.28f && Mathf.Abs(y - 0.5f) < 0.28f) x = x < 0.5f ? x - 0.3f : x + 0.3f;
                // Las gotas, solo en el 15 % exterior.
                if (tipo == TipoDeMancha.Gota)
                {
                    float borde = Entre(0.02f, 0.14f);
                    if (Entre(0f, 1f) < 0.5f) x = x < 0.5f ? borde : 1f - borde;
                    else y = y < 0.5f ? borde : 1f - borde;
                }
                r.anchorMin = r.anchorMax = new Vector2(x, y);
                r.anchoredPosition = Vector2.zero;
                float tam = tipo == TipoDeMancha.Gota ? Entre(10f, 22f) : tipo == TipoDeMancha.Barro ? Entre(50f, 130f) : Entre(140f, 320f);
                r.sizeDelta = new Vector2(tam, tipo == TipoDeMancha.Gota ? tam * 1.3f : tam);
                r.localRotation = tipo == TipoDeMancha.Gota ? Quaternion.identity : Quaternion.Euler(0f, 0f, Entre(0f, 360f));
                img.texture = tipo == TipoDeMancha.Gota ? Gota() : tipo == TipoDeMancha.Barro ? Barro() : Polvo();
                float alfa = tipo == TipoDeMancha.Gota ? 0.5f : tipo == TipoDeMancha.Barro ? 0.75f : 0.35f;
                var color = tipo == TipoDeMancha.Gota ? new Color(0.6f, 0.7f, 0.8f) : tipo == TipoDeMancha.Barro ? PaletaDeCampo.Barro : PaletaDeCampo.Polvo;
                color.a = alfa;
                img.color = color;
                img.gameObject.SetActive(true);
                float dura = Entre(VidaMin, VidaMax);
                manchas.Add(new Mancha { Imagen = img, Resta = dura, Dura = dura, Alfa = alfa, Cae = tipo == TipoDeMancha.Gota });
                ContarDisparo();
            }
        }

        protected override void AlTick(float dt)
        {
            for (int i = manchas.Count - 1; i >= 0; i--)
            {
                var m = manchas[i];
                m.Resta -= dt;
                if (m.Imagen == null) { manchas.RemoveAt(i); continue; }
                if (m.Resta <= 0f)
                {
                    m.Imagen.gameObject.SetActive(false);
                    libres.Push(m.Imagen);
                    manchas.RemoveAt(i);
                    continue;
                }
                var c = m.Imagen.color;
                c.a = m.Alfa * Mathf.Clamp01(m.Resta / (m.Dura * 0.6f));
                m.Imagen.color = c;
                if (m.Cae) m.Imagen.rectTransform.anchoredPosition += Vector2.down * (26f * dt);
                manchas[i] = m;
            }

            if (!Jugador(out var p)) return;
            hastaGota -= dt;
            if (hastaGota <= 0f)
            {
                hastaGota = Entre(0.6f, 1.6f);
                var suelo = new Vector3(p.x, 0f, p.z);
                if (Contexto.BiomaEn(suelo) == BiomaDeCampo.Bosque) Ensuciar(TipoDeMancha.Gota, 1);
            }
            hastaBarro -= dt;
            if (hastaBarro <= 0f)
            {
                hastaBarro = 0.7f;
                if (ManejandoPorBarro(p)) Ensuciar(TipoDeMancha.Barro, 2);
            }
        }

        bool ManejandoPorBarro(Vector3 p)
        {
            var todos = Vehicle.Todos;
            for (int i = 0; i < todos.Count; i++)
            {
                var v = todos[i];
                if (v == null || v.IsDestroyed || (v.transform.position - p).sqrMagnitude > 9f) continue;
                if (v.TryGetComponent<VehicleMotor>(out var motor) && Mathf.Abs(motor.CurrentSpeed) > 3f
                    && Contexto.SuperficieEn(v.transform.position) == SuperficieDeCampo.Barro) return true;
            }
            return false;
        }

        RawImage Crear()
        {
            var go = new GameObject("Mancha", typeof(RectTransform));
            go.transform.SetParent(lienzo, false);
            var img = go.AddComponent<RawImage>();
            img.raycastTarget = false;
            return img;
        }

        float Entre(float a, float b) => a + (b - a) * (float)azar.NextDouble();

        protected override void AlApagar()
        {
            manchas.Clear();
            libres.Clear();
            lienzo = null;
        }

        static Texture2D Gota() => gota != null ? gota : gota = Generar("SP_Gota", (r, a, x, y) =>
            r > 1f ? 0f : Mathf.Clamp01(0.3f + 0.7f * Mathf.Pow(r, 4f)) * Mathf.Clamp01((1f - r) * 8f));

        static Texture2D Barro() => barro != null ? barro : barro = Generar("SP_Salpicon", (r, a, x, y) =>
        {
            float borde = 0.45f + 0.5f * Mathf.PerlinNoise(Mathf.Cos(a) * 3f + 5f, Mathf.Sin(a) * 3f + 5f);
            float motas = Mathf.PerlinNoise(x * 9f + 11f, y * 9f + 3f);
            return Mathf.Clamp01((borde - r) * 6f) + (r < 1f && motas > 0.66f ? 0.8f : 0f);
        });

        static Texture2D Polvo() => polvo != null ? polvo : polvo = Generar("SP_Polvareda", (r, a, x, y) =>
            Mathf.Clamp01(1f - r) * Mathf.Clamp01(Mathf.PerlinNoise(x * 4f + 2f, y * 4f + 9f) * 1.6f - 0.2f));

        static Texture2D Generar(string nombre, System.Func<float, float, float, float, float> alfa)
        {
            const int N = 64;
            var t = new Texture2D(N, N, TextureFormat.RGBA32, false) { name = nombre, hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp };
            var pix = new Color[N * N];
            for (int j = 0; j < N; j++)
                for (int i = 0; i < N; i++)
                {
                    float x = (i + 0.5f) / N * 2f - 1f, y = (j + 0.5f) / N * 2f - 1f;
                    pix[j * N + i] = new Color(1f, 1f, 1f, Mathf.Clamp01(alfa(Mathf.Sqrt(x * x + y * y), Mathf.Atan2(y, x), x, y)));
                }
            t.SetPixels(pix);
            t.Apply(false, true);
            return t;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => Prueba = null;
    }
}
