// VFXFinal · WP-28 · efectos de cursada (U-03) · interactivo 1: Outline al apuntar (SI_Outline)
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace DaVinci.VFXFinal.Cursada.View
{
    /// <summary>
    /// Outline de la cursada: una cámara auxiliar que sólo ve la capa del contorno dibuja la "geometría de fondo"
    /// (<c>VFX_P2_OutLine_Geometria</c>) a una textura, y un triángulo de pantalla completa, dibujado sólo para la cámara
    /// del juego, pinta el borde de esa máscara (port HLSL <c>VFXF_CursadaContorno</c> del grafo de postproceso: en una
    /// imagen de UI el grafo Fullscreen no dibuja y muestreaba la textura del asset, no la propia).
    /// No guarda nada en escenas: todo se crea y se destruye con el rig.
    /// </summary>
    [DefaultExecutionOrder(100)]
    public sealed class CursadaOutlineRig : MonoBehaviour
    {
        private static readonly int MaskId = Shader.PropertyToID("_MaskTex");
        private static readonly int ThicknessId = Shader.PropertyToID("_Thickness");
        private static readonly int PulseId = Shader.PropertyToID("_PulseHz");

        private readonly Dictionary<Renderer, GameObject> _doubles = new Dictionary<Renderer, GameObject>();
        private Camera _camera;
        private RenderTexture _texture;
        private Material _geometry;
        private Material _overlay;
        private int _layer;
        private Camera _source;
        private int _sourceMask;

        /// <summary>Capa usada por el contorno.</summary>
        public int Layer => _layer;

        public static CursadaOutlineRig Create(Camera source, Material geometry, Shader overlay, int layer, float thickness, float pulseHz)
        {
            var go = new GameObject("VFXF_Cursada_OutlineRig");
            var rig = go.AddComponent<CursadaOutlineRig>();
            rig.Setup(source, geometry, overlay, layer, thickness, pulseHz);
            return rig;
        }

        /// <summary>Resalta un renderer (crea su doble en la capa del contorno).</summary>
        public void Highlight(Renderer target)
        {
            if (target == null || _doubles.ContainsKey(target))
            {
                return;
            }

            MeshFilter filter = target.GetComponent<MeshFilter>();
            if (filter == null || filter.sharedMesh == null)
            {
                return;
            }

            var go = new GameObject("VFXF_Cursada_OutlineDoble");
            go.layer = _layer;
            go.transform.SetParent(target.transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = filter.sharedMesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = _geometry;
            _doubles.Add(target, go);
        }

        /// <summary>Quita el resaltado de un renderer.</summary>
        public void Clear(Renderer target)
        {
            if (target != null && _doubles.TryGetValue(target, out GameObject go))
            {
                _doubles.Remove(target);
                Destroy(go);
            }
        }

        public bool IsHighlighted(Renderer target)
        {
            return target != null && _doubles.ContainsKey(target);
        }

        private void Setup(Camera source, Material geometry, Shader overlay, int layer, float thickness, float pulseHz)
        {
            _layer = layer;
            _source = source;
            _sourceMask = CursadaLayers.Hide(source, layer);
            _geometry = geometry != null ? new Material(geometry) { name = "VFXF_Cursada_OutlineGeometria" } : null;
            if (overlay != null)
            {
                _overlay = new Material(overlay) { name = "VFXF_Cursada_ContornoMat" };
                _overlay.SetFloat(ThicknessId, thickness);
                _overlay.SetFloat(PulseId, pulseHz);
            }

            var camObject = new GameObject("VFXF_Cursada_OutlineCam");
            camObject.transform.SetParent(transform, false);
            _camera = camObject.AddComponent<Camera>();
            _camera.cullingMask = 1 << layer;
            _camera.clearFlags = CameraClearFlags.SolidColor;
            _camera.backgroundColor = new Color(0f, 0f, 0f, 0f);
            _camera.allowHDR = false;
            _camera.allowMSAA = false;
            _camera.depth = source != null ? source.depth - 10f : -10f;
            camObject.AddComponent<CursadaCameraFollow>().Bind(_camera, source);
            EnsureTexture();
        }

        private void LateUpdate()
        {
            EnsureTexture();
            if (_overlay == null || _source == null || _doubles.Count == 0)
            {
                return;
            }

            var parameters = new RenderParams(_overlay)
            {
                camera = _source,
                worldBounds = new Bounds(_source.transform.position, Vector3.one * 1000f),
                shadowCastingMode = ShadowCastingMode.Off,
                receiveShadows = false,
            };
            Graphics.RenderPrimitives(parameters, MeshTopology.Triangles, 3);
        }

        private void EnsureTexture()
        {
            int w = Mathf.Max(16, _source != null ? _source.pixelWidth : Screen.width);
            int h = Mathf.Max(16, _source != null ? _source.pixelHeight : Screen.height);
            if (_texture != null && _texture.width == w && _texture.height == h)
            {
                return;
            }

            if (_texture != null)
            {
                _camera.targetTexture = null;
                _texture.Release();
                Destroy(_texture);
            }

            _texture = new RenderTexture(w, h, 16, RenderTextureFormat.ARGB32) { name = "VFXF_Cursada_OutlineRT" };
            _camera.targetTexture = _texture;
            if (_overlay != null)
            {
                _overlay.SetTexture(MaskId, _texture);
            }
        }

        private void OnDestroy()
        {
            CursadaLayers.Restore(_source, _sourceMask);
            foreach (KeyValuePair<Renderer, GameObject> pair in _doubles)
            {
                if (pair.Value != null)
                {
                    Destroy(pair.Value);
                }
            }

            _doubles.Clear();
            if (_texture != null)
            {
                _texture.Release();
                Destroy(_texture);
            }

            if (_geometry != null)
            {
                Destroy(_geometry);
            }

            if (_overlay != null)
            {
                Destroy(_overlay);
            }
        }
    }
}
