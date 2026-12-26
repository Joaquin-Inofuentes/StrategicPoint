// VFXFinal · A3 · contrato v1
using DaVinci.VFXFinal.Config.View;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// Un cuadro de distorsión del pool de SH-EL-04 (<c>M_Quad</c> con el material de refracción; un
    /// <see cref="BillboardY"/> en el mismo prefab lo gira hacia la cámara). Lo maneja
    /// <see cref="ShEl04_DistorsionCalorView"/>: se ubica sobre la fuente, se escala con su radio y escribe
    /// <c>_Intensidad</c> por <see cref="MaterialDriver"/> con fundidos de <c>FadeSeconds</c> según el reloj del ámbito.
    /// </summary>
    public sealed class HeatHazeQuadView : CueViewBehaviour, IPooledView
    {
        private static readonly int IntensityId = Shader.PropertyToID("_Intensidad");

        [SerializeField] private ShEl04_DistorsionCalorViewConfig config = null;
        [SerializeField] private MeshRenderer quadRenderer = null;

        private MaterialDriver _driver;
        private bool _rented;
        private bool _fadingOut;
        private bool _finished;
        private float _goal;
        private float _level;
        private float _fade;
        private float _written = -1f;

        /// <summary>Sube en cada alquiler: el manager detecta un cuadro reciclado.</summary>
        public int Generation { get; private set; }

        /// <summary>Intensidad dibujada ahora (fundidos incluidos).</summary>
        public float CurrentIntensity { get; private set; }

        /// <summary>true mientras está prendido y no se está apagando.</summary>
        public bool IsActive => _rented && !_fadingOut && !_finished;

        public bool IsFinished => _finished || !_rented;

        /// <summary>Para builders.</summary>
        public void Configure(ShEl04_DistorsionCalorViewConfig viewConfig, MeshRenderer renderer)
        {
            config = viewConfig;
            quadRenderer = renderer;
        }

        protected override void OnBind()
        {
            if (quadRenderer == null)
            {
                quadRenderer = GetComponentInChildren<MeshRenderer>(true);
            }

            _driver = quadRenderer != null ? new MaterialDriver(quadRenderer) : null;
            if (config == null)
            {
                Context.Log.Error(name + ": HeatHazeQuadView sin config.");
            }
        }

        protected override void OnReset()
        {
            if (_rented)
            {
                _finished = true;
            }

            ClearVisual();
        }

        protected override void OnUnbind()
        {
            ClearVisual();
            _driver = null;
        }

        public void OnRent()
        {
            Generation++;
            _rented = true;
            _fadingOut = false;
            _finished = false;
            _goal = 0f;
            _level = 0f;
            _fade = 0f;
            CurrentIntensity = 0f;
            ClearVisual();
        }

        public void OnReturn()
        {
            _rented = false;
            _fadingOut = false;
            _finished = false;
            CurrentIntensity = 0f;
            ClearVisual();
        }

        /// <summary>Ubica y escala el cuadro sobre la fuente y fija la fuerza pedida.</summary>
        public void SetSource(Vector3 sourcePosition, float radius, float strength01)
        {
            float r = Mathf.Max(0.01f, radius);
            if (config != null)
            {
                float max = Mathf.Max(config.MinSize, config.MaxSize);
                float width = Mathf.Clamp(r * config.WidthPerRadius, config.MinSize, max);
                float height = Mathf.Clamp(r * config.HeightPerRadius, config.MinSize, max);
                transform.position = sourcePosition + Vector3.up * config.HeightOffset;
                transform.localScale = new Vector3(width, height, 1f);
            }
            else
            {
                transform.position = sourcePosition;
            }

            _goal = Mathf.Clamp01(strength01);
            if (_level <= 0f)
            {
                _level = _goal;
            }
        }

        /// <summary>Empieza el fundido de salida; al terminar, <see cref="IsFinished"/>.</summary>
        public void FadeOut()
        {
            if (_rented && !_finished)
            {
                _fadingOut = true;
            }
        }

        private void Update()
        {
            if (!IsBound)
            {
                return;
            }

            Advance(Context.Clock.DeltaTime);
            ApplyFrame();
        }

        /// <summary>Avanza fundidos y suavizado con el delta del reloj del ámbito (Update; público para tests).</summary>
        public void Advance(float deltaTime)
        {
            if (!_rented || _finished || config == null || !(deltaTime > 0f))
            {
                return;
            }

            float step = deltaTime / config.FadeSeconds;
            _fade = _fadingOut ? Mathf.Max(0f, _fade - step) : Mathf.Min(1f, _fade + step);
            float k = 1f - Mathf.Exp(-deltaTime / config.StrengthSmoothSeconds);
            _level += (_goal - _level) * k;
            if (_fadingOut && _fade <= 0f)
            {
                _finished = true;
            }
        }

        /// <summary>Escribe la intensidad si cambió (Update; público para tests).</summary>
        public void ApplyFrame()
        {
            if (!IsBound || !_rented || config == null)
            {
                return;
            }

            float intensity = _finished ? 0f : _level * _fade;
            CurrentIntensity = intensity;
            if (_driver == null)
            {
                return;
            }

            if (Mathf.Abs(intensity - _written) < config.MinWriteStep && !(intensity == 0f && _written != 0f))
            {
                return;
            }

            _driver.SetFloat(IntensityId, intensity);
            _driver.Apply();
            _written = intensity;
        }

        private void ClearVisual()
        {
            _driver?.Clear();
            _written = -1f;
        }
    }
}
