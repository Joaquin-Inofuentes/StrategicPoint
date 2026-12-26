// VFXFinal · WP-20 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Rendering;
using DaVinci.VFXFinal.View;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.Tests.Game.PlayMode.Effects
{
    /// <summary>
    /// Ámbito mínimo para probar una vista de LG-01/LG-02 aislada (el assembly de pruebas del juego no ve el kit de Fase 1
    /// de <c>Tests/PlayMode/Support</c>): bus de cues real, reloj manual, cámaras, pool y un <see cref="ViewScope"/>.
    /// </summary>
    public sealed class Lg0102Scope : IDisposable
    {
        private readonly ViewScope _viewScope;
        private readonly ViewPoolService _pools;
        private readonly ViewRegistry _registry;
        private readonly XorShiftRandom _random;
        private bool _disposed;

        public Lg0102Scope()
        {
            Log = new ListLog();
            Cues = new CueBus(Log);
            Clock = new ManualClock();
            Cameras = new ViewCameras();
            _registry = new ViewRegistry();
            _random = new XorShiftRandom(1);
            Root = new GameObject("VFXF_Lg0102_TestScope");
            _viewScope = Root.AddComponent<ViewScope>();
            var poolRoot = new GameObject("VFXF_Lg0102_Pool");
            poolRoot.transform.SetParent(Root.transform, false);
            _pools = new ViewPoolService(poolRoot.transform, _viewScope, Clock, Log);
        }

        public CueBus Cues { get; }

        public ManualClock Clock { get; }

        public ViewCameras Cameras { get; }

        public ListLog Log { get; }

        public GameObject Root { get; }

        public int RentedCount => _pools.RentedCount;

        /// <summary>Instancias creadas en los pools (alquiladas o no).</summary>
        public int InstanceCount => _pools.InstanceCount;

        /// <summary>Termina ya el calentamiento pendiente de los pools.</summary>
        public void FlushPrewarm()
        {
            _pools.FlushPrewarm();
        }

        public int LiveSubscriptions => Cues.SubscriptionCount;

        public GameObject Instantiate(GameObject prefab)
        {
            return Object.Instantiate(prefab, Root.transform, false);
        }

        public void Bind()
        {
            var context = new ViewContext(Cues, Clock, _pools, Cameras, _registry, _random, Log);
            _viewScope.Bind(in context);
        }

        public void Unbind()
        {
            _viewScope.Unbind();
        }

        public void Publish<T>(in T cue) where T : struct, ICue
        {
            Cues.Publish(in cue);
        }

        /// <summary>Avanza el reloj en pasos iguales; tras cada paso, Tick del pool.</summary>
        public void Advance(float seconds, int steps = 10)
        {
            int count = steps > 0 ? steps : 1;
            float delta = seconds > 0f ? seconds / count : 0f;
            for (int i = 0; i < count; i++)
            {
                Clock.Advance(delta);
                _pools.Tick();
            }
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _viewScope.Unbind();
            _pools.Dispose();
            Object.DestroyImmediate(Root);
        }
    }

    /// <summary>
    /// Cámara de captura (versión reducida de <c>CaptureRig</c> de Fase 1): URP, renderer de efectos si existe, color de
    /// fondo liso, RenderTexture propia y <see cref="Capture"/> que dibuja y lee en el momento.
    /// </summary>
    public sealed class Lg0102Capture : IDisposable
    {
        private readonly GameObject _gameObject;
        private readonly RenderTexture _target;
        private bool _disposed;
#if UNITY_EDITOR
        private readonly bool _previousAsync;
#endif

        public Lg0102Capture(int width = 640, int height = 360)
        {
#if UNITY_EDITOR
            _previousAsync = UnityEditor.ShaderUtil.allowAsyncCompilation;
            UnityEditor.ShaderUtil.allowAsyncCompilation = false;
#endif
            Width = width;
            Height = height;
            _gameObject = new GameObject("VFXF_Lg0102_Capture");
            Camera = _gameObject.AddComponent<Camera>();
#if UNITY_6000_0_OR_NEWER
            Camera.enabled = true;
#else
            Camera.enabled = false;
#endif
            Camera.clearFlags = CameraClearFlags.SolidColor;
            Camera.backgroundColor = new Color(0.1f, 0.1f, 0.1f, 1f);
            Camera.nearClipPlane = 0.05f;
            Camera.farClipPlane = 200f;
            Camera.fieldOfView = 50f;
            UniversalAdditionalCameraData data = Camera.GetUniversalAdditionalCameraData();
            int effects = RendererIndexResolver.ResolveEffectsRenderer();
            if (effects >= 0)
            {
                data.SetRenderer(effects);
            }

            data.requiresDepthOption = CameraOverrideOption.On;
            data.requiresColorOption = CameraOverrideOption.On;
            data.renderPostProcessing = false;
            _target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32) { name = "VFXF_Lg0102_Capture", antiAliasing = 1 };
            _target.Create();
            Camera.targetTexture = _target;
        }

        public Camera Camera { get; }

        public int Width { get; }

        public int Height { get; }

        public static bool UrpActive => GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset;

        public void LookAt(Vector3 eye, Vector3 target, float fov)
        {
            Camera.transform.position = eye;
            Vector3 forward = target - eye;
            Camera.transform.rotation = forward.sqrMagnitude > 1e-8f ? Quaternion.LookRotation(forward, Vector3.up) : Quaternion.identity;
            Camera.fieldOfView = fov;
        }

        /// <summary>Dibuja sin leer (los VFX Graph sólo simulan cuando una cámara los procesa).</summary>
        public void Tick()
        {
            Camera.Render();
        }

        /// <summary>Dibuja ya y devuelve la imagen. El llamador destruye la textura.</summary>
        public Texture2D Capture()
        {
#if UNITY_EDITOR
            UnityEditor.ShaderUtil.allowAsyncCompilation = false;
#endif
            Camera.Render();
            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = _target;
            var image = new Texture2D(Width, Height, TextureFormat.RGBA32, false, false) { name = "VFXF_Lg0102_Captura" };
            image.ReadPixels(new Rect(0f, 0f, Width, Height), 0, 0, false);
            image.Apply(false, false);
            RenderTexture.active = previous;
            return image;
        }

        /// <summary>Región cuadrada de lado <paramref name="side"/> píxeles centrada en un punto del mundo.</summary>
        public RectInt RegionAround(Vector3 world, int side)
        {
            Vector3 screen = Camera.WorldToScreenPoint(world);
            int x = Mathf.RoundToInt(screen.x) - side / 2;
            int y = Mathf.RoundToInt(screen.y) - side / 2;
            return new RectInt(x, y, side, side);
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            Camera.targetTexture = null;
            _target.Release();
            Object.DestroyImmediate(_target);
            Object.DestroyImmediate(_gameObject);
#if UNITY_EDITOR
            UnityEditor.ShaderUtil.allowAsyncCompilation = _previousAsync;
#endif
        }
    }

    /// <summary>Mediciones de imagen (las mismas convenciones que <c>ImageProbe</c> de Fase 1).</summary>
    public static class Lg0102Image
    {
        /// <summary>Fracción de píxeles de la región cuya mayor diferencia RGB supera el umbral.</summary>
        public static float ChangedFraction(Texture2D a, Texture2D b, RectInt region, float threshold = 0.04f)
        {
            Color32[] pa = a.GetPixels32();
            Color32[] pb = b.GetPixels32();
            if (!Clip(region, a.width, a.height, out int x0, out int y0, out int x1, out int y1))
            {
                return 0f;
            }

            int limit = Mathf.Clamp(Mathf.FloorToInt(threshold * 255f), 0, 255);
            int changed = 0;
            for (int y = y0; y < y1; y++)
            {
                for (int x = x0; x < x1; x++)
                {
                    int i = y * a.width + x;
                    int d = Math.Max(Math.Abs(pa[i].r - pb[i].r), Math.Max(Math.Abs(pa[i].g - pb[i].g), Math.Abs(pa[i].b - pb[i].b)));
                    if (d > limit)
                    {
                        changed++;
                    }
                }
            }

            return changed / (float)((x1 - x0) * (y1 - y0));
        }

        public static float ChangedFraction(Texture2D a, Texture2D b, float threshold = 0.04f)
        {
            return ChangedFraction(a, b, new RectInt(0, 0, a.width, a.height), threshold);
        }

        /// <summary>Color medio (0..1) de los píxeles que cambiaron entre <paramref name="before"/> y <paramref name="after"/>.</summary>
        public static Color MeanChangedColor(Texture2D before, Texture2D after, float threshold = 0.04f)
        {
            Color32[] pa = before.GetPixels32();
            Color32[] pb = after.GetPixels32();
            int limit = Mathf.Clamp(Mathf.FloorToInt(threshold * 255f), 0, 255);
            double r = 0d, g = 0d, b = 0d;
            int count = 0;
            for (int i = 0; i < pa.Length; i++)
            {
                int d = Math.Max(Math.Abs(pa[i].r - pb[i].r), Math.Max(Math.Abs(pa[i].g - pb[i].g), Math.Abs(pa[i].b - pb[i].b)));
                if (d > limit)
                {
                    r += pb[i].r;
                    g += pb[i].g;
                    b += pb[i].b;
                    count++;
                }
            }

            return count == 0 ? Color.clear : new Color((float)(r / count / 255d), (float)(g / count / 255d), (float)(b / count / 255d), 1f);
        }

        /// <summary>Fracción de píxeles magenta (shader roto).</summary>
        public static float MagentaFraction(Texture2D t)
        {
            Color32[] p = t.GetPixels32();
            int count = 0;
            for (int i = 0; i < p.Length; i++)
            {
                if (p[i].r > 204 && p[i].b > 204 && p[i].g < 51)
                {
                    count++;
                }
            }

            return p.Length == 0 ? 0f : count / (float)p.Length;
        }

        private static bool Clip(RectInt region, int width, int height, out int x0, out int y0, out int x1, out int y1)
        {
            x0 = Math.Max(region.xMin, 0);
            y0 = Math.Max(region.yMin, 0);
            x1 = Math.Min(region.xMax, width);
            y1 = Math.Min(region.yMax, height);
            return x1 > x0 && y1 > y0;
        }
    }
}
