// VFXFinal · WP-21 · contrato v2-SP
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
    /// Ámbito de vistas y cámara de captura mínimos para las pruebas de LG-03 y LG-05. Es una copia reducida de
    /// <c>TestScope</c> + <c>CaptureRig</c> de Fase 1: el assembly <c>Tests.Game.PlayMode</c> no referencia
    /// <c>Tests.PlayMode</c> y agregar la referencia es cambiar la matriz de asmdef (PED-W21-03).
    /// </summary>
    internal sealed class Lg0305PlayRig : IDisposable
    {
        public const int Width = 640;
        public const int Height = 360;

        private readonly ViewScope _viewScope;
        private readonly ViewPoolService _pools;
        private readonly ViewRegistry _registry = new ViewRegistry();
        private readonly XorShiftRandom _random = new XorShiftRandom(1);
        private readonly GameObject _cameraObject;
        private readonly RenderTexture _target;
        private bool _disposed;
#if UNITY_EDITOR
        private readonly bool _previousAsyncCompilation;
#endif

        public Lg0305PlayRig()
        {
            Log = new ListLog();
            Cues = new CueBus(Log);
            Clock = new ManualClock();
            Cameras = new ViewCameras();
            Root = new GameObject("VFXF_PruebaLg0305");
            _viewScope = Root.AddComponent<ViewScope>();
            var poolRoot = new GameObject("VFXF_Pool");
            poolRoot.transform.SetParent(Root.transform, false);
            _pools = new ViewPoolService(poolRoot.transform, _viewScope, Clock, Log);

#if UNITY_EDITOR
            _previousAsyncCompilation = UnityEditor.ShaderUtil.allowAsyncCompilation;
            UnityEditor.ShaderUtil.allowAsyncCompilation = false;
#endif
            _cameraObject = new GameObject("VFXF_CamaraPrueba");
            Camera = _cameraObject.AddComponent<Camera>();
#if UNITY_6000_0_OR_NEWER
            Camera.enabled = true;    // como CaptureRig (G1/P6): VFX 17.6 ordena las salidas sólo en cámaras del bucle
#else
            Camera.enabled = false;
#endif
            Camera.clearFlags = CameraClearFlags.SolidColor;
            Camera.backgroundColor = new Color(0.1f, 0.1f, 0.1f, 1f);
            Camera.nearClipPlane = 0.05f;
            Camera.farClipPlane = 500f;
            Camera.fieldOfView = 50f;
            UniversalAdditionalCameraData data = Camera.GetUniversalAdditionalCameraData();
            int effects = RendererIndexResolver.ResolveEffectsRenderer();
            data.SetRenderer(effects >= 0 ? effects : 0);
            data.renderPostProcessing = false;
            _target = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32) { name = "VFXF_CapturaLg0305", antiAliasing = 1 };
            _target.Create();
            Camera.targetTexture = _target;
            Cameras.Set(new[] { Camera });
        }

        public static bool UrpActive => GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset;

        public ListLog Log { get; }

        public CueBus Cues { get; }

        public ManualClock Clock { get; }

        public ViewCameras Cameras { get; }

        public GameObject Root { get; }

        public Camera Camera { get; }

        public ViewPoolService Pools => _pools;

        public GameObject Instantiate(GameObject prefab)
        {
            return Object.Instantiate(prefab, Root.transform, false);
        }

        public void Bind()
        {
            var context = new ViewContext(Cues, Clock, _pools, Cameras, _registry, _random, Log);
            _viewScope.Bind(in context);
        }

        public void LookAt(Vector3 eye, Vector3 target)
        {
            Transform t = Camera.transform;
            t.position = eye;
            Vector3 forward = target - eye;
            t.rotation = forward.sqrMagnitude > 1e-8f ? Quaternion.LookRotation(forward, Vector3.up) : Quaternion.identity;
        }

        public void Publish<T>(in T cue) where T : struct, ICue
        {
            Cues.Publish(in cue);
        }

        /// <summary>Avanza el reloj del ámbito en pasos y deja que el pool devuelva lo que terminó.</summary>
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

        public Texture2D Capture()
        {
#if UNITY_EDITOR
            UnityEditor.ShaderUtil.allowAsyncCompilation = false;
#endif
            Camera.Render();
            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = _target;
            var image = new Texture2D(Width, Height, TextureFormat.RGBA32, false, false) { name = "VFXF_Captura" };
            image.ReadPixels(new Rect(0f, 0f, Width, Height), 0, 0, false);
            image.Apply(false, false);
            RenderTexture.active = previous;
            return image;
        }

        /// <summary>Fracción de píxeles cuyo color cambió más que <paramref name="threshold"/> (0..1 por canal).</summary>
        public static float ChangedFraction(Texture2D a, Texture2D b, float threshold = 0.04f)
        {
            Color32[] pa = a.GetPixels32();
            Color32[] pb = b.GetPixels32();
            int limit = (int)(threshold * 255f);
            int changed = 0;
            for (int i = 0; i < pa.Length; i++)
            {
                int d = Math.Max(Math.Abs(pa[i].r - pb[i].r), Math.Max(Math.Abs(pa[i].g - pb[i].g), Math.Abs(pa[i].b - pb[i].b)));
                if (d > limit)
                {
                    changed++;
                }
            }

            return pa.Length > 0 ? (float)changed / pa.Length : 0f;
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

            if (_target != null)
            {
                _target.Release();
                Object.DestroyImmediate(_target);
            }

            Object.DestroyImmediate(_cameraObject);
            Object.DestroyImmediate(Root);
#if UNITY_EDITOR
            UnityEditor.ShaderUtil.allowAsyncCompilation = _previousAsyncCompilation;
#endif
        }
    }
}
