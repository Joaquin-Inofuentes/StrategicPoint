// VFXFinal · WP-13 · contrato v2-SP
using DaVinci.VFXFinal.Rendering;
using global::SP.Core;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace DaVinci.VFXFinal.Integration.SP.Bootstrap
{
    /// <summary>
    /// Renderer de efectos en la cámara del juego (anexo D SP, 3, paso 7; anexo C, 2.2 A4): la cámara es
    /// <c>CamaraPrincipal.Actual</c> (<c>Core/CamaraPrincipal.cs:11</c>); el índice sale <b>por nombre</b> de
    /// <see cref="RendererIndexResolver.ResolveEffectsRenderer"/> (nunca un número fijo, regla P4). Se revisa cada
    /// <c>CameraCheckPeriod</c>: si la cámara cambió, la anterior vuelve al renderer por defecto (-1) y se ajusta la nueva.
    /// Sin renderer de efectos en el asset activo no toca nada (y lo avisa una vez). Agrega <c>CameraShaderGlobals</c> y
    /// <c>OutlineCameraSettings</c> si faltan (sin ellos PP-01..03, LG-04 y SH-EL-01 no dibujan) y quita sólo los que puso.
    /// Si la cámara no tiene <c>UniversalAdditionalCameraData</c>, la deja como está y también lo avisa una vez (el juego se lo pone con
    /// <c>PostFxDirector.EnableOnCamera</c>, <c>Presentation/PostFxDirector.cs:206</c>, que necesita para su
    /// postproceso). Al desarmar, devuelve el renderer por defecto:
    /// <c>Bug850b</c> espera -1 o 0. URP no expone el índice original (los checks lo leen por reflexión), por eso se
    /// restaura -1 y no el valor previo.
    /// </summary>
    public sealed class SpCameraBinder
    {
        private readonly Camera[] _single = new Camera[1];
        private Camera _bound;
        private Camera _examined;
        private bool _warned;
        private CameraShaderGlobals _addedGlobals;
        private OutlineCameraSettings _addedOutline;

        /// <summary>Cámara con nuestro renderer (null si ninguna).</summary>
        public Camera Bound => _bound;

        /// <summary>Índice puesto (-1 si ninguno).</summary>
        public int BoundIndex { get; private set; } = -1;

        /// <summary>Lista de una cámara para el ámbito (vacía si no hay cámara).</summary>
        public Camera[] Cameras => _single[0] != null ? _single : System.Array.Empty<Camera>();

        /// <summary>Revisa la cámara del juego. true si cambió (el anfitrión actualiza la lista de cámaras del ámbito).</summary>
        public bool Refresh()
        {
            Camera camera = CamaraPrincipal.Actual;
            if (camera == _examined)
            {
                return false;
            }

            Release();
            _examined = camera;
            _single[0] = camera;
            if (camera == null)
            {
                return true;
            }

            if (!camera.TryGetComponent(out UniversalAdditionalCameraData data))
            {
                WarnOnce("la cámara principal no tiene UniversalAdditionalCameraData: queda con el renderer por defecto"
                    + " (los efectos de pantalla no se verán).");
                return true;
            }

            int index = RendererIndexResolver.ResolveEffectsRenderer();
            if (index < 0)
            {
                WarnOnce("el asset de URP activo no tiene el renderer " + ProjectRenderingProfile.EffectsRendererName
                    + ": la cámara queda con el suyo (los efectos de pantalla no se verán).");
                return true;
            }

            data.SetRenderer(index);
            AddPassComponents(camera);
            _bound = camera;
            BoundIndex = index;
            return true;
        }

        /// <summary>Devuelve la cámara al renderer por defecto.</summary>
        public void Release()
        {
            if (_bound != null && _bound.TryGetComponent(out UniversalAdditionalCameraData data))
            {
                data.SetRenderer(-1);
            }

            RemovePassComponents();
            _bound = null;
            _examined = null;
            _single[0] = null;
            BoundIndex = -1;
        }

        /// <summary>Lo que leen los pases de pantalla y el outline; sólo se agrega (y después se quita) lo que falta.</summary>
        private void AddPassComponents(Camera camera)
        {
            if (!camera.TryGetComponent(out CameraShaderGlobals _))
            {
                _addedGlobals = camera.gameObject.AddComponent<CameraShaderGlobals>();
            }

            if (!camera.TryGetComponent(out OutlineCameraSettings _))
            {
                _addedOutline = camera.gameObject.AddComponent<OutlineCameraSettings>();
            }
        }

        private void RemovePassComponents()
        {
            Remove(_addedGlobals);
            Remove(_addedOutline);
            _addedGlobals = null;
            _addedOutline = null;
        }

        private static void Remove(Component component)
        {
            if (component == null)
            {
                return;
            }

            if (Application.isPlaying)
            {
                Object.Destroy(component);
            }
            else
            {
                Object.DestroyImmediate(component);
            }
        }

        private void WarnOnce(string reason)
        {
            if (_warned)
            {
                return;
            }

            _warned = true;
            Debug.LogWarning("[VFXFinal] Renderer de efectos sin poner: " + reason);
        }
    }
}
