// VFXFinal · WP-14 · contrato v1 · WP-P4: renderer de efectos resuelto por nombre
using System;
using System.IO;
using DaVinci.VFXFinal.Rendering;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.Tests.PlayMode
{
    /// <summary>
    /// Cámara propia para capturar imágenes en los tests (plan, 10.2 y 14.4): URP con
    /// <c>UniversalAdditionalCameraData</c>, renderer <c>rendererIndex</c> si existe en el asset de URP activo (si no,
    /// el 0), profundidad y color opacos pedidos (<c>On</c>), y los componentes <see cref="CameraShaderGlobals"/> y
    /// <see cref="OutlineCameraSettings"/>. La cámara dibuja en su RenderTexture (G1: encendida, ver el constructor); <see cref="Capture"/>
    /// la vuelve a dibujar en el momento y la lee (<c>Camera.Render()</c> a una RenderTexture ARGB32 + <c>ReadPixels</c>).
    /// En el editor apaga la compilación asíncrona de shaders mientras vive (si no, la primera captura sale con el
    /// shader "cian" de espera) y la restaura en <see cref="Dispose"/>.
    /// </summary>
    public sealed class CaptureRig : IDisposable
    {
        private readonly GameObject _gameObject;
        private readonly RenderTexture _target;
        private readonly int _width;
        private readonly int _height;
        private bool _disposed;
#if UNITY_EDITOR
        private readonly bool _previousAsyncCompilation;
#endif

        /// <summary>
        /// Valor por defecto de <c>rendererIndex</c>: usar el renderer de efectos, buscado POR NOMBRE
        /// (<see cref="ProjectRenderingProfile.EffectsRendererName"/>) en el asset de URP activo (WP-P4; en Fase 1 era un 2 fijo).
        /// </summary>
        public const int EffectsRenderer = -1;

        public CaptureRig(int width = 960, int height = 540, int rendererIndex = EffectsRenderer)
        {
            _width = width > 0 ? width : 960;
            _height = height > 0 ? height : 540;

#if UNITY_EDITOR
            _previousAsyncCompilation = UnityEditor.ShaderUtil.allowAsyncCompilation;
            UnityEditor.ShaderUtil.allowAsyncCompilation = false;
#endif

            _gameObject = new GameObject("CaptureRig");
            Camera = _gameObject.AddComponent<Camera>();
            // G1/P6 (C-08): encendida. En Unity 6 (VFX Graph 17.6) las salidas con orden por cámara (las de mezcla alfa)
            // sólo se ordenan para las cámaras que dibuja el bucle del player; una cámara apagada que dibuja con Camera.Render()
            // las mostraba sin orden (todas las partículas en la primera). Con targetTexture propio dibuja sola cada cuadro,
            // también en batch, y Capture() sigue dibujando y leyendo en el momento. En 2022 queda apagada, como en Fase 1.
#if UNITY_6000_0_OR_NEWER
            Camera.enabled = true;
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
            int wanted = rendererIndex == EffectsRenderer ? effects : rendererIndex;
            RendererIndex = RendererExists(wanted) ? wanted : 0;
            UsesEffectsRenderer = effects >= 0 && RendererIndex == effects;
            data.SetRenderer(RendererIndex);
            data.requiresDepthOption = CameraOverrideOption.On;
            data.requiresColorOption = CameraOverrideOption.On;
            data.renderPostProcessing = false;

            Globals = _gameObject.AddComponent<CameraShaderGlobals>();
            Outline = _gameObject.AddComponent<OutlineCameraSettings>();

            _target = new RenderTexture(_width, _height, 24, RenderTextureFormat.ARGB32)
            {
                name = "CaptureRig",
                antiAliasing = 1,
            };
            _target.Create();
            Camera.targetTexture = _target;
        }

        public Camera Camera { get; }

        /// <summary>Renderer que quedó en uso (el pedido o el de efectos resuelto por nombre; 0 si no existía).</summary>
        public int RendererIndex { get; }

        /// <summary>
        /// true si la cámara quedó en el renderer de efectos (el que tiene <c>SilhouetteOutlineFeature</c> y las pasadas
        /// de pantalla completa). Las pruebas que antes preguntaban <c>RendererIndex != 2</c> preguntan esto.
        /// </summary>
        public bool UsesEffectsRenderer { get; }

        public CameraShaderGlobals Globals { get; }

        public OutlineCameraSettings Outline { get; }

        /// <summary>true si hay un pipeline de URP activo (si no, las capturas no tienen sentido: ignorar el test).</summary>
        public static bool UrpActive => GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset;

        /// <summary>Ubica la cámara en <paramref name="eye"/> mirando a <paramref name="target"/>.</summary>
        public void LookAt(Vector3 eye, Vector3 target, float fov = 50f)
        {
            Transform transform = Camera.transform;
            transform.position = eye;
            Vector3 forward = target - eye;
            transform.rotation = forward.sqrMagnitude > 1e-8f ? Quaternion.LookRotation(forward, Vector3.up) : Quaternion.identity;
            Camera.fieldOfView = fov;
        }

        /// <summary>
        /// INT-3: dibuja la cámara sin leer la imagen. En batch ninguna cámara dibuja sola y los VFX Graph sólo simulan
        /// en la GPU cuando una cámara los procesa: llamarlo en cada cuadro en que el VFX tiene que avanzar.
        /// </summary>
        public void Tick()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(CaptureRig));
            }

            Camera.Render();
        }

        /// <summary>Dibuja la cámara ya y devuelve la imagen (RGBA32, sin mipmaps). El llamador destruye la textura.</summary>
        public Texture2D Capture()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(CaptureRig));
            }

#if UNITY_EDITOR
            UnityEditor.ShaderUtil.allowAsyncCompilation = false;
#endif
            Camera.Render();

            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = _target;
            var image = new Texture2D(_width, _height, TextureFormat.RGBA32, false, false) { name = "Captura" };
            image.ReadPixels(new Rect(0f, 0f, _width, _height), 0, 0, false);
            image.Apply(false, false);
            RenderTexture.active = previous;
            return image;
        }

        /// <summary>Guarda la textura como PNG (crea la carpeta si falta).</summary>
        public static void SavePng(Texture2D tex, string path)
        {
            if (tex == null)
            {
                throw new ArgumentNullException(nameof(tex));
            }

            string directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllBytes(path, tex.EncodeToPNG());
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            if (Camera != null)
            {
                Camera.targetTexture = null;
            }

            if (_target != null)
            {
                _target.Release();
                Object.DestroyImmediate(_target);
            }

            if (_gameObject != null)
            {
                Object.DestroyImmediate(_gameObject);
            }

#if UNITY_EDITOR
            UnityEditor.ShaderUtil.allowAsyncCompilation = _previousAsyncCompilation;
#endif
        }

        /// <summary>
        /// true si el asset de URP activo tiene un renderer en esa posición (la lista se lee con
        /// <see cref="RendererIndexResolver.RendererNames"/>, que funciona en URP 14 y en URP 17).
        /// </summary>
        private static bool RendererExists(int index)
        {
            if (index < 0)
            {
                return false;
            }

            string[] names = RendererIndexResolver.RendererNames(GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset);
            return index < names.Length && names[index] != null;
        }
    }
}
