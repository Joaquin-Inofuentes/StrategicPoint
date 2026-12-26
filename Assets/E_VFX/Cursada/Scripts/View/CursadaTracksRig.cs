// VFXFinal · WP-28 · efectos de cursada (U-03) · interactivo 2: huellas en la nieve (camino.vfx + cámara de pisadas)
using UnityEngine;
using UnityEngine.VFX;

namespace DaVinci.VFXFinal.Cursada.View
{
    /// <summary>
    /// Armado por código de las huellas: una cámara ortográfica cenital sobre el terreno nevado que ve sólo la capa de
    /// las huellas y dibuja a una textura; un <c>VisualEffect</c> (<c>camino.vfx</c>) que sigue al objetivo y emite
    /// mientras se mueve; y el material de nieve recibe la textura como <c>_Mask</c> (sobre una copia: el asset no se toca).
    /// </summary>
    public sealed class CursadaTracksRig : MonoBehaviour
    {
        public const string MaskProperty = "_Mask";
        public const string RateProperty = "Rate";
        public const float MovingSpeed = 0.25f;
        public const string SizeProperty = "size";
        public const float FootprintSize = 0.9f;
        public const string AccumulateShaderName = "VFXF_CursadaHuellas";

        private Transform _focus;
        private Camera _main;
        private int _mainMask;
        private VisualEffect _effect;
        private Camera _camera;
        private RenderTexture _mask;
        private RenderTexture _trail;
        private Material _accumulate;
        private Vector3 _lastFocus;
        private float _baseRate;
        private bool _hasRate;

        public RenderTexture Mask => _mask;

        /// <summary>Máscara acumulada que lee la nieve (la misma del cuadro si falta el shader de suma).</summary>
        public RenderTexture Trail => _trail != null ? _trail : _mask;

        public static CursadaTracksRig Create(
            Camera main, Transform focus, VisualEffectAsset asset, Material snowCopy, Vector3 center, float halfSize, int layer)
        {
            var go = new GameObject("VFXF_Cursada_TracksRig");
            go.transform.position = center;
            var rig = go.AddComponent<CursadaTracksRig>();
            rig._main = main;
            rig._mainMask = CursadaLayers.Hide(main, layer);
            rig.Setup(focus, asset, snowCopy, center, halfSize, layer);
            return rig;
        }

        private void Setup(Transform focus, VisualEffectAsset asset, Material snow, Vector3 center, float halfSize, int layer)
        {
            _focus = focus;
            _mask = new RenderTexture(512, 512, 0, RenderTextureFormat.ARGB32) { name = "VFXF_Cursada_HuellasRT" };

            var camObject = new GameObject("VFXF_Cursada_HuellasCam");
            camObject.transform.SetParent(transform, false);
            camObject.transform.position = center + Vector3.up * 20f;
            // El Plane de Unity tiene las UV invertidas en X y Z: con la cámara girada 180 la huella cae donde se pisó.
            camObject.transform.rotation = Quaternion.Euler(90f, 180f, 0f);
            _camera = camObject.AddComponent<Camera>();
            _camera.orthographic = true;
            _camera.orthographicSize = Mathf.Max(0.5f, halfSize);
            _camera.nearClipPlane = 0.1f;
            _camera.farClipPlane = 60f;
            _camera.cullingMask = 1 << layer;
            _camera.clearFlags = CameraClearFlags.SolidColor;
            _camera.backgroundColor = Color.black;
            _camera.allowHDR = false;
            _camera.allowMSAA = false;
            _camera.targetTexture = _mask;

            if (asset != null)
            {
                var fx = new GameObject("VFXF_Cursada_HuellasVFX");
                fx.layer = layer;
                fx.transform.SetParent(transform, false);
                _effect = fx.AddComponent<VisualEffect>();
                _effect.visualEffectAsset = asset;
                if (_effect.HasFloat(SizeProperty))
                {
                    _effect.SetFloat(SizeProperty, FootprintSize);   // el asset trae 8 m: tapaba la placa de una vez
                }
                _hasRate = _effect.HasFloat(RateProperty);
                _baseRate = _hasRate ? _effect.GetFloat(RateProperty) : 0f;
            }

            Shader accumulate = Resources.Load<Shader>(AccumulateShaderName);
            if (accumulate != null)
            {
                _accumulate = new Material(accumulate);
                _trail = new RenderTexture(512, 512, 0, RenderTextureFormat.ARGB32) { name = "VFXF_Cursada_HuellasAcumuladasRT" };
                _trail.Create();
                Clear(_trail);
            }

            if (snow != null && snow.HasProperty(MaskProperty))
            {
                snow.SetTexture(MaskProperty, Trail);
            }

            if (focus != null)
            {
                _lastFocus = focus.position;
            }
        }

        private void LateUpdate()
        {
            if (_focus == null || _effect == null)
            {
                return;
            }

            if (_trail != null && _mask.IsCreated())
            {
                RenderTexture active = RenderTexture.active;
                Graphics.Blit(_mask, _trail, _accumulate);
                RenderTexture.active = active;
            }

            Vector3 p = _focus.position;
            _effect.transform.position = new Vector3(p.x, transform.position.y + 0.1f, p.z);
            float dt = Mathf.Max(Time.deltaTime, 1e-4f);
            float speed = (p - _lastFocus).magnitude / dt;
            _lastFocus = p;
            if (_hasRate)
            {
                _effect.SetFloat(RateProperty, speed > MovingSpeed ? _baseRate : 0f);
            }
        }

        private void OnDisable()
        {
            // Apagado desde el panel: la nieve queda lisa, no con las huellas ya pintadas.
            Clear(_mask);
            Clear(_trail);
        }

        private static void Clear(RenderTexture texture)
        {
            if (texture == null || !texture.IsCreated())
            {
                return;
            }

            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = texture;
            GL.Clear(false, true, Color.black);
            RenderTexture.active = previous;
        }

        private void OnDestroy()
        {
            CursadaLayers.Restore(_main, _mainMask);
            if (_mask != null)
            {
                _mask.Release();
                Destroy(_mask);
            }

            if (_trail != null)
            {
                _trail.Release();
                Destroy(_trail);
            }

            if (_accumulate != null)
            {
                Destroy(_accumulate);
            }
        }
    }
}
