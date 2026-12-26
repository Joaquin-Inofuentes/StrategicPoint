// VFXFinal · WP-23 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.View;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.Tests.Game.PlayMode.Effects
{
    /// <summary>
    /// Ámbito mínimo de vistas para LG-07 y LG-09 (el <c>TestScope</c> de Fase 1 vive en otro assembly de pruebas): bus de
    /// cues real, reloj manual, pool, cámaras, registro y un <see cref="Root"/> con <see cref="ViewScope"/>; más una
    /// cámara de captura con textura propia y la fracción de píxeles que cambian entre dos capturas.
    /// </summary>
    public sealed class Lg07Lg09_PlayScope : IDisposable
    {
        private readonly ViewScope _viewScope;
        private readonly ViewPoolService _pools;
        private readonly ViewRegistry _registry = new ViewRegistry();
        private readonly XorShiftRandom _random = new XorShiftRandom(1);
        private RenderTexture _target;
        private bool _disposed;

        public Lg07Lg09_PlayScope()
        {
            Log = new ListLog();
            Cues = new CueBus(Log);
            Clock = new ManualClock();
            Cameras = new ViewCameras();
            Root = new GameObject("VFXF_PruebaLg07Lg09");
            _viewScope = Root.AddComponent<ViewScope>();
            var poolRoot = new GameObject("VFXF_Pool");
            poolRoot.transform.SetParent(Root.transform, false);
            _pools = new ViewPoolService(poolRoot.transform, _viewScope, Clock, Log);
            var cameraObject = new GameObject("VFXF_CamaraPrueba");
            cameraObject.transform.SetParent(Root.transform, false);
            Camera = cameraObject.AddComponent<Camera>();
            Camera.clearFlags = CameraClearFlags.SolidColor;
            Camera.backgroundColor = new Color(0.1f, 0.1f, 0.1f, 1f);
            Camera.nearClipPlane = 0.05f;
            Camera.fieldOfView = 60f;
            Camera.enabled = false;
            Cameras.Set(new[] { Camera });
        }

        public CueBus Cues { get; }

        public ManualClock Clock { get; }

        public ViewCameras Cameras { get; }

        public ListLog Log { get; }

        public GameObject Root { get; }

        public Camera Camera { get; }

        public ViewPoolService Pools => _pools;

        public static bool UrpActive => GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset;

        public ViewContext Context => new ViewContext(Cues, Clock, _pools, Cameras, _registry, _random, Log);

        public T AddView<T>(string name) where T : Component
        {
            var child = new GameObject(name);
            child.transform.SetParent(Root.transform, false);
            return child.AddComponent<T>();
        }

        public void Bind()
        {
            ViewContext context = Context;
            _viewScope.Bind(in context);
        }

        public void Publish<T>(in T cue) where T : struct, ICue
        {
            Cues.Publish(in cue);
        }

        /// <summary>Avanza el reloj en pasos; después de cada paso, Tick del pool.</summary>
        public void Advance(float seconds, int steps = 10)
        {
            int count = steps > 0 ? steps : 1;
            for (int i = 0; i < count; i++)
            {
                Clock.Advance(seconds / count);
                _pools.Tick();
            }
        }

        /// <summary>Dibuja la cámara de prueba en una textura propia y la devuelve leída.</summary>
        public Texture2D Capture(int width = 480, int height = 270)
        {
            if (_target == null)
            {
                _target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32) { name = "VFXF_CapturaPrueba", antiAliasing = 1 };
                _target.Create();
            }

            Camera.targetTexture = _target;
            Camera.Render();
            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = _target;
            var image = new Texture2D(_target.width, _target.height, TextureFormat.RGBA32, false, false);
            image.ReadPixels(new Rect(0f, 0f, _target.width, _target.height), 0, 0, false);
            image.Apply(false, false);
            RenderTexture.active = previous;
            return image;
        }

        /// <summary>Fracción de píxeles cuyo color cambió más que <paramref name="threshold"/> en algún canal.</summary>
        public static float ChangedFraction(Texture2D a, Texture2D b, float threshold = 0.04f)
        {
            Color32[] pa = a.GetPixels32();
            Color32[] pb = b.GetPixels32();
            int limit = (int)(threshold * 255f);
            int changed = 0;
            for (int i = 0; i < pa.Length; i++)
            {
                if (Math.Abs(pa[i].r - pb[i].r) > limit || Math.Abs(pa[i].g - pb[i].g) > limit || Math.Abs(pa[i].b - pb[i].b) > limit)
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

            Object.DestroyImmediate(Root);
        }
    }
}
