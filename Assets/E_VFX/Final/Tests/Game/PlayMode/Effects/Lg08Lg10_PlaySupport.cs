// VFXFinal · WP-24 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.View;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
#if UNITY_EDITOR
using UnityEditor;
#endif
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.Tests.Game.PlayMode.Effects
{
    /// <summary>
    /// Ámbito mínimo de vistas para LG-08 y LG-10 (el <c>TestScope</c> de Fase 1 vive en otro assembly de pruebas): bus de
    /// cues real, reloj manual (el del ámbito: nunca <c>Time</c>), pool, cámaras, registro y un <see cref="Root"/> con
    /// <see cref="ViewScope"/>; una cámara de captura con textura propia, la fracción de píxeles que cambian y la carga de
    /// mallas y materiales generados (null sin ellos: las pruebas de captura se ignoran).
    /// </summary>
    public sealed class Lg08Lg10_PlayScope : IDisposable
    {
        public const string FinalRoot = "Assets/E_VFX/Final/";

        private readonly ViewScope _viewScope;
        private readonly ViewPoolService _pools;
        private readonly ViewRegistry _registry = new ViewRegistry();
        private readonly XorShiftRandom _random = new XorShiftRandom(1);
        private RenderTexture _target;
        private bool _disposed;

        public Lg08Lg10_PlayScope(string name)
        {
            Log = new ListLog();
            Cues = new CueBus(Log);
            Clock = new ManualClock();
            Cameras = new ViewCameras();
            Root = new GameObject(name);
            _viewScope = Root.AddComponent<ViewScope>();
            var poolRoot = new GameObject("VFXF_Pool");
            poolRoot.transform.SetParent(Root.transform, false);
            _pools = new ViewPoolService(poolRoot.transform, _viewScope, Clock, Log);
            var cameraObject = new GameObject("VFXF_CamaraPrueba");
            cameraObject.transform.SetParent(Root.transform, false);
            Camera = cameraObject.AddComponent<Camera>();
            Camera.clearFlags = CameraClearFlags.SolidColor;
            Camera.backgroundColor = new Color(0.32f, 0.36f, 0.4f, 1f);
            Camera.nearClipPlane = 0.05f;
            Camera.farClipPlane = 500f;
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

        /// <summary>Avanza el reloj del ámbito en pasos; después de cada paso, Tick del pool.</summary>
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

        /// <summary>Asset generado por el pipeline (ruta relativa a Final), o null fuera del Editor o si no existe.</summary>
        public static T LoadGenerated<T>(string relativePath) where T : Object
        {
#if UNITY_EDITOR
            return AssetDatabase.LoadAssetAtPath<T>(FinalRoot + relativePath);
#else
            return null;
#endif
        }

        /// <summary>La malla de la forja F2 si está generada; si no, la de una primitiva.</summary>
        public static Mesh MeshOr(string forgeName, PrimitiveType fallback)
        {
            Mesh mesh = LoadGenerated<Mesh>("Meshes/" + forgeName + ".asset");
            if (mesh != null)
            {
                return mesh;
            }

            GameObject primitive = GameObject.CreatePrimitive(fallback);
            mesh = primitive.GetComponent<MeshFilter>().sharedMesh;
            Object.DestroyImmediate(primitive);
            return mesh;
        }

        /// <summary>Hijo con malla y material compartido (puede ser null: entonces no se dibuja con URP).</summary>
        public static MeshRenderer MeshChild(Transform parent, string name, Mesh mesh, Material material)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            MeshRenderer renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            return renderer;
        }

        /// <summary>Texto 3D hijo de <paramref name="parent"/>.</summary>
        public static TextMeshPro Text(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            TextMeshPro text = go.AddComponent<TextMeshPro>();
            text.alignment = TextAlignmentOptions.Center;
            text.enableAutoSizing = true;
            text.fontSizeMin = 0.05f;
            text.fontSizeMax = 12f;
            return text;
        }

        /// <summary>Hijo vacío.</summary>
        public static Transform Child(Transform parent, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go.transform;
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
