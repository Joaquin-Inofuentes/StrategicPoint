// VFXFinal · WP-22 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Rendering;
using DaVinci.VFXFinal.View;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.Tests.Game.PlayMode
{
    /// <summary>
    /// Banco de pruebas de las vistas de LG-04 y LG-06 (Tests.Game.PlayMode no ve el <c>TestScope</c>/<c>CaptureRig</c>
    /// de Fase 1): ámbito mínimo de vistas (bus de cues, reloj manual, cámaras, pool, <see cref="ViewScope"/>) y una
    /// cámara URP en el renderer de efectos (resuelto por nombre) con <see cref="CameraShaderGlobals"/>, que dibuja a una
    /// RenderTexture propia para capturar. Sin modelos ni controllers: el test publica los cues.
    /// <see cref="Dispose"/> desenlaza y destruye todo (inmediato).
    /// </summary>
    public sealed class Wp22PlayRig : IDisposable
    {
        private readonly ViewScope _viewScope;
        private readonly ViewPoolService _pools;
        private readonly ViewRegistry _registry = new ViewRegistry();
        private readonly XorShiftRandom _random;
        private readonly GameObject _cameraObject;
        private readonly RenderTexture _target;
        private readonly int _width;
        private readonly int _height;
        private bool _disposed;
#if UNITY_EDITOR
        private readonly bool _previousAsync;
#endif

        public Wp22PlayRig(int width = 320, int height = 180, int seed = 22)
        {
            _width = width;
            _height = height;
            Log = new ListLog();
            Cues = new CueBus(Log);
            Clock = new ManualClock();
            Cameras = new ViewCameras();
            _random = new XorShiftRandom(seed);

            Root = new GameObject("VFXF_Wp22PlayRig");
            _viewScope = Root.AddComponent<ViewScope>();
            var poolRoot = new GameObject("VFXF_Wp22Pool");
            poolRoot.transform.SetParent(Root.transform, false);
            _pools = new ViewPoolService(poolRoot.transform, _viewScope, Clock, Log);

#if UNITY_EDITOR
            _previousAsync = UnityEditor.ShaderUtil.allowAsyncCompilation;
            UnityEditor.ShaderUtil.allowAsyncCompilation = false;
#endif
            _cameraObject = new GameObject("VFXF_Wp22Camera");
            Camera = _cameraObject.AddComponent<Camera>();
#if UNITY_6000_0_OR_NEWER
            Camera.enabled = true;
#else
            Camera.enabled = false;
#endif
            Camera.clearFlags = CameraClearFlags.SolidColor;
            Camera.backgroundColor = new Color(0.4f, 0.4f, 0.42f, 1f);
            Camera.nearClipPlane = 0.05f;
            Camera.farClipPlane = 300f;
            Camera.fieldOfView = 50f;
            UniversalAdditionalCameraData data = Camera.GetUniversalAdditionalCameraData();
            int effects = RendererIndexResolver.ResolveEffectsRenderer();
            UsesEffectsRenderer = effects >= 0;
            data.SetRenderer(effects >= 0 ? effects : 0);
            data.requiresDepthOption = CameraOverrideOption.On;
            data.requiresColorOption = CameraOverrideOption.On;
            data.renderPostProcessing = false;
            Globals = _cameraObject.AddComponent<CameraShaderGlobals>();
            _target = new RenderTexture(_width, _height, 24, RenderTextureFormat.ARGB32) { name = "VFXF_Wp22Target", antiAliasing = 1 };
            _target.Create();
            Camera.targetTexture = _target;
            Cameras.Set(new[] { Camera });
        }

        public ListLog Log { get; }

        public CueBus Cues { get; }

        public ManualClock Clock { get; }

        public ViewCameras Cameras { get; }

        public GameObject Root { get; }

        public Camera Camera { get; }

        public CameraShaderGlobals Globals { get; }

        /// <summary>true si el asset de URP activo tiene el renderer de efectos (con las pasadas de pantalla completa).</summary>
        public bool UsesEffectsRenderer { get; }

        /// <summary>true si hay un pipeline de URP activo.</summary>
        public static bool UrpActive => GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset;

        public int LiveSubscriptions => Cues.SubscriptionCount;

        public ViewContext Context => new ViewContext(Cues, Clock, _pools, Cameras, _registry, _random, Log);

        /// <summary>Hijo de <see cref="Root"/> con la vista (sin enlazar).</summary>
        public T AddView<T>(string name) where T : CueViewBehaviour
        {
            var child = new GameObject(name);
            child.transform.SetParent(Root.transform, false);
            return child.AddComponent<T>();
        }

        /// <summary>Un renderer hijo de <paramref name="parent"/> con esa malla y material (apagado, como en el prefab).</summary>
        public static MeshRenderer AddRenderer(Transform parent, string name, Mesh mesh, Material material)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.enabled = false;
            return renderer;
        }

        public void Bind()
        {
            ViewContext context = Context;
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

        /// <summary>Avanza el reloj en <paramref name="steps"/> pasos; tras cada paso, Tick del pool y <paramref name="apply"/>.</summary>
        public void Advance(float seconds, Action apply, int steps = 10)
        {
            int count = steps > 0 ? steps : 1;
            float delta = seconds > 0f ? seconds / count : 0f;
            for (int i = 0; i < count; i++)
            {
                Clock.Advance(delta);
                _pools.Tick();
                apply?.Invoke();
            }
        }

        public void LookAt(Vector3 eye, Vector3 target)
        {
            Camera.transform.position = eye;
            Vector3 forward = target - eye;
            Camera.transform.rotation = forward.sqrMagnitude > 1e-8f ? Quaternion.LookRotation(forward, Vector3.up) : Quaternion.identity;
        }

        /// <summary>Dibuja ya y devuelve la imagen (RGBA32). El llamador la destruye.</summary>
        public Texture2D Capture()
        {
#if UNITY_EDITOR
            UnityEditor.ShaderUtil.allowAsyncCompilation = false;
#endif
            Camera.Render();
            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = _target;
            var image = new Texture2D(_width, _height, TextureFormat.RGBA32, false, false);
            image.ReadPixels(new Rect(0f, 0f, _width, _height), 0, 0, false);
            image.Apply(false, false);
            RenderTexture.active = previous;
            return image;
        }

        /// <summary>Fracción de píxeles de <paramref name="region"/> cuyo canal RGB más distinto difiere más de <paramref name="threshold"/>.</summary>
        public static float ChangedFraction(Texture2D a, Texture2D b, RectInt region, float threshold = 0.04f)
        {
            Color32[] pa = a.GetPixels32();
            Color32[] pb = b.GetPixels32();
            int limit = Mathf.RoundToInt(threshold * 255f);
            int changed = 0;
            int total = 0;
            for (int y = region.yMin; y < region.yMax; y++)
            {
                for (int x = region.xMin; x < region.xMax; x++)
                {
                    int i = y * a.width + x;
                    int d = Mathf.Max(Mathf.Abs(pa[i].r - pb[i].r), Mathf.Max(Mathf.Abs(pa[i].g - pb[i].g), Mathf.Abs(pa[i].b - pb[i].b)));
                    changed += d > limit ? 1 : 0;
                    total++;
                }
            }

            return total > 0 ? changed / (float)total : 0f;
        }

        /// <summary>Diferencia media (0..1, por canal RGB) entre dos imágenes en la región.</summary>
        public static float MeanDifference(Texture2D a, Texture2D b, RectInt region)
        {
            Color32[] pa = a.GetPixels32();
            Color32[] pb = b.GetPixels32();
            double sum = 0d;
            int total = 0;
            for (int y = region.yMin; y < region.yMax; y++)
            {
                for (int x = region.xMin; x < region.xMax; x++)
                {
                    int i = y * a.width + x;
                    sum += (Mathf.Abs(pa[i].r - pb[i].r) + Mathf.Abs(pa[i].g - pb[i].g) + Mathf.Abs(pa[i].b - pb[i].b)) / (3d * 255d);
                    total++;
                }
            }

            return total > 0 ? (float)(sum / total) : 0f;
        }

        public static RectInt Full(Texture2D t) => new RectInt(0, 0, t.width, t.height);

        /// <summary>Rectángulo central con esa fracción del ancho y del alto.</summary>
        public static RectInt Center(Texture2D t, float fraction)
        {
            int w = Mathf.Max(1, Mathf.RoundToInt(t.width * fraction));
            int h = Mathf.Max(1, Mathf.RoundToInt(t.height * fraction));
            return new RectInt((t.width - w) / 2, (t.height - h) / 2, w, h);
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
            if (Camera != null)
            {
                Camera.targetTexture = null;
            }

            _target.Release();
            Object.DestroyImmediate(_target);
            Object.DestroyImmediate(_cameraObject);
            Object.DestroyImmediate(Root);
#if UNITY_EDITOR
            UnityEditor.ShaderUtil.allowAsyncCompilation = _previousAsync;
#endif
        }
    }
}
