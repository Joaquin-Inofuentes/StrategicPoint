// VFXFinal · efectos de cursada · CU-06: huellas en el barro (máscara acumulada)
using UnityEngine;
using UnityEngine.Rendering;

namespace DaVinci.VFXFinal.Cursada.View
{
    /// <summary>
    /// Máscara acumulada de un parche de barro: cada pisada (de soldado o de vehículo) se sella como un quad suave en una
    /// textura propia, y el material del parche la recibe como <c>_Mask</c> (la misma propiedad que hunde la superficie).
    /// Sin VFX Graph, cámaras auxiliares ni capas. Desactivarlo (interruptor CU-06) deja el barro liso.
    /// </summary>
    public sealed class CursadaTracksRig : MonoBehaviour
    {
        public const string MaskProperty = "_Mask";
        public const int Resolution = 256;

        private static Texture2D _brush;
        private RenderTexture _trail;
        private Material _mud;
        private float _halfSize;

        public RenderTexture Trail => _trail;

        /// <summary>Pisadas selladas desde que se creó (también sin dispositivo gráfico).</summary>
        public int Stamps { get; private set; }

        /// <param name="mud">Material propio del parche (copia). <paramref name="halfSize"/> = medio lado que cubre la máscara.</param>
        public static CursadaTracksRig Create(Material mud, Vector3 center, float halfSize)
        {
            var go = new GameObject("VFXF_Cursada_HuellasBarro");
            go.transform.position = center;
            var rig = go.AddComponent<CursadaTracksRig>();
            rig._mud = mud;
            rig._halfSize = Mathf.Max(0.5f, halfSize);
            rig._trail = new RenderTexture(Resolution, Resolution, 0, RenderTextureFormat.ARGB32) { name = "VFXF_Cursada_HuellasRT" };
            if (HasDevice())
            {
                rig._trail.Create();
                rig.Wipe();
            }

            if (mud != null && mud.HasProperty(MaskProperty))
            {
                mud.SetTexture(MaskProperty, rig._trail);
            }

            return rig;
        }

        /// <summary>UV de un punto del mundo dentro del parche (la misma que usa la malla del barro).</summary>
        public static Vector2 UvOf(Vector3 local, float halfSize)
        {
            return new Vector2(0.5f - local.x / (2f * halfSize), 0.5f - local.z / (2f * halfSize));
        }

        /// <summary>Sella una pisada de <paramref name="radius"/> metros. false si cae fuera o el efecto está apagado.</summary>
        public bool Stamp(Vector3 world, float radius)
        {
            Vector3 local = world - transform.position;
            if (!gameObject.activeSelf || Mathf.Abs(local.x) > _halfSize || Mathf.Abs(local.z) > _halfSize || Mathf.Abs(local.y) > 2.5f)
            {
                return false;
            }

            Stamps++;
            if (!HasDevice())
            {
                return true;
            }

            Vector2 uv = UvOf(local, _halfSize);
            float x = uv.x * Resolution;
            float y = (1f - uv.y) * Resolution;
            float r = radius / (2f * _halfSize) * Resolution;
            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = _trail;
            GL.PushMatrix();
            GL.LoadPixelMatrix(0f, Resolution, Resolution, 0f);
            Graphics.DrawTexture(new Rect(x - r, y - r, 2f * r, 2f * r), Brush());
            GL.PopMatrix();
            RenderTexture.active = previous;
            return true;
        }

        private static bool HasDevice()
        {
            return SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null;
        }

        private static Texture2D Brush()
        {
            if (_brush != null)
            {
                return _brush;
            }

            const int size = 32;
            _brush = new Texture2D(size, size, TextureFormat.RGBA32, false) { name = "VFXF_Cursada_Pisada", wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = new Vector2(x + 0.5f - size * 0.5f, y + 0.5f - size * 0.5f).magnitude / (size * 0.5f);
                    pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01((1f - d) * 2.5f));
                }
            }

            _brush.SetPixels(pixels);
            _brush.Apply();
            return _brush;
        }

        private void OnDisable()
        {
            Wipe();
        }

        private void Wipe()
        {
            if (_trail == null || !_trail.IsCreated())
            {
                return;
            }

            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = _trail;
            GL.Clear(false, true, Color.black);
            RenderTexture.active = previous;
        }

        private void OnDestroy()
        {
            if (_trail != null)
            {
                _trail.Release();
                Destroy(_trail);
            }
        }
    }
}
