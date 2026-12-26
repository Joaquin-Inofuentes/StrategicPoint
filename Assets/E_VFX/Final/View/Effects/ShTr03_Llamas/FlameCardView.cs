// VFXFinal · A3 · contrato v1
using DaVinci.VFXFinal.Config.View;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// Una llama del pool de SH-TR-03: tarjetas cruzadas (<c>M_Llama_Cruz</c>) con el material de llamas. La maneja
    /// <see cref="ShTr03_LlamasView"/> (Ignite / SetTarget / Extinguish / SetWind); escribe <c>_Intensidad</c>,
    /// <c>_Fase</c> y, si la config lo pide, el viento, todo por <see cref="MaterialDriver"/> y con el reloj del ámbito.
    /// Aparece en <c>FadeInSeconds</c>, se apaga en <c>FadeOutSeconds</c> y recién ahí <see cref="IsFinished"/> la
    /// devuelve al pool. Se prepara en <see cref="OnBind"/> (las instancias del pool se enlazan al crearse).
    /// </summary>
    public sealed class FlameCardView : CueViewBehaviour, IPooledView
    {
        private static readonly int IntensityId = Shader.PropertyToID("_Intensidad");
        private static readonly int PhaseId = Shader.PropertyToID("_Fase");

        [SerializeField] private ShTr03_LlamasViewConfig config = null;
        [SerializeField] private MeshRenderer flameRenderer = null;

        private MaterialDriver _driver;
        private bool _rented;
        private bool _extinguishing;
        private bool _finished;
        private float _startTime;
        private float _extinguishTime;
        private float _extinguishFrom;
        private float _goal;
        private float _level;
        private float _phase;
        private Vector3 _windDirection;
        private float _windStrength;
        private float _windGust;
        private float _writtenIntensity = -1f;
        private float _writtenStrength = -1f;
        private float _writtenGust = -1f;
        private Vector3 _writtenDirection;

        /// <summary>Sube en cada alquiler: el manager detecta que una tarjeta reciclada ya no es la suya.</summary>
        public int Generation { get; private set; }

        /// <summary>Intensidad dibujada ahora (fundidos incluidos).</summary>
        public float CurrentIntensity { get; private set; }

        /// <summary>true entre Ignite y el comienzo del apagado.</summary>
        public bool IsBurning => _rented && !_extinguishing && !_finished;

        public bool IsFinished => _finished || !_rented;

        /// <summary>Para builders.</summary>
        public void Configure(ShTr03_LlamasViewConfig viewConfig, MeshRenderer renderer)
        {
            config = viewConfig;
            flameRenderer = renderer;
        }

        protected override void OnBind()
        {
            if (flameRenderer == null)
            {
                flameRenderer = GetComponentInChildren<MeshRenderer>(true);
            }

            _driver = flameRenderer != null ? new MaterialDriver(flameRenderer) : null;
            if (config == null)
            {
                Context.Log.Error(name + ": FlameCardView sin config.");
            }
        }

        protected override void OnReset()
        {
            // ResetCue: la llama se termina ya (sin fundido) y el pool la recoge en el próximo Tick.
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
            _extinguishing = false;
            _finished = false;
            _goal = 0f;
            _level = 0f;
            CurrentIntensity = 0f;
            _startTime = IsBound ? Context.Clock.Time : 0f;
            ClearVisual();
        }

        public void OnReturn()
        {
            // Puede llegar con la vista desenlazada (cierre del ámbito): sin Context.
            _rented = false;
            _extinguishing = false;
            _finished = false;
            CurrentIntensity = 0f;
            ClearVisual();
        }

        /// <summary>Enciende la llama alquilada en <paramref name="position"/>.</summary>
        public void Ignite(Vector3 position, float size, float intensity01, float phase01, float yawDegrees)
        {
            _phase = phase01;
            transform.rotation = Quaternion.AngleAxis(yawDegrees, Vector3.up);
            SetTarget(position, size, intensity01);
            _level = _goal;
            _startTime = IsBound ? Context.Clock.Time : 0f;
            _writtenIntensity = -1f;
            ApplyFrame();
        }

        /// <summary>Nueva posición, alto e intensidad pedidos (la intensidad dibujada la sigue suavizada).</summary>
        public void SetTarget(Vector3 position, float size, float intensity01)
        {
            transform.position = position;
            float scale = config != null ? Mathf.Max(config.MinSize, size) * config.ScalePerSize : Mathf.Max(0.25f, size);
            transform.localScale = new Vector3(scale, scale, scale);
            _goal = Mathf.Clamp01(intensity01);
        }

        /// <summary>Empieza a apagarse desde la intensidad dibujada; al terminar, <see cref="IsFinished"/>.</summary>
        public void Extinguish()
        {
            if (!_rented || _extinguishing || _finished)
            {
                return;
            }

            _extinguishing = true;
            _extinguishFrom = CurrentIntensity;
            _extinguishTime = IsBound ? Context.Clock.Time : 0f;
        }

        /// <summary>Viento ya suavizado por el manager.</summary>
        public void SetWind(Vector3 direction, float strength01, float gust01)
        {
            _windDirection = direction;
            _windStrength = strength01;
            _windGust = gust01;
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

        /// <summary>Suaviza la intensidad (Update; público para tests).</summary>
        public void Advance(float deltaTime)
        {
            if (!_rented || config == null || !(deltaTime > 0f))
            {
                return;
            }

            float k = 1f - Mathf.Exp(-deltaTime / config.IntensitySmoothSeconds);
            _level += (_goal - _level) * k;
        }

        /// <summary>Calcula la intensidad con los fundidos y escribe la tarjeta si algo cambió (Update; público para tests).</summary>
        public void ApplyFrame()
        {
            if (!IsBound || !_rented || _finished || config == null)
            {
                return;
            }

            float now = Context.Clock.Time;
            float fadeIn = Mathf.Clamp01((now - _startTime) / config.FadeInSeconds);
            float intensity = _level * fadeIn;
            if (_extinguishing)
            {
                float fadeOut = Mathf.Clamp01((now - _extinguishTime) / config.FadeOutSeconds);
                intensity = _extinguishFrom * (1f - fadeOut);
                if (fadeOut >= 1f)
                {
                    _finished = true;
                    intensity = 0f;
                }
            }

            CurrentIntensity = intensity;
            if (_driver == null)
            {
                return;
            }

            bool changed = Mathf.Abs(intensity - _writtenIntensity) >= config.MinWriteStep || (intensity == 0f && _writtenIntensity != 0f);
            if (config.WindPerRenderer)
            {
                changed |= Mathf.Abs(_windStrength - _writtenStrength) >= config.MinWriteStep
                    || Mathf.Abs(_windGust - _writtenGust) >= config.MinWriteStep
                    || (_windDirection - _writtenDirection).sqrMagnitude >= config.MinWriteStep * config.MinWriteStep;
            }

            if (!changed)
            {
                return;
            }

            _driver.SetFloat(IntensityId, intensity);
            _driver.SetFloat(PhaseId, _phase);
            if (config.WindPerRenderer)
            {
                _driver.SetVector(WindGlobalsView.DirectionId, new Vector4(_windDirection.x, _windDirection.y, _windDirection.z, 0f));
                _driver.SetFloat(WindGlobalsView.StrengthId, _windStrength);
                _driver.SetFloat(WindGlobalsView.GustId, _windGust);
            }

            _driver.Apply();
            _writtenIntensity = intensity;
            _writtenStrength = _windStrength;
            _writtenGust = _windGust;
            _writtenDirection = _windDirection;
        }

        private void ClearVisual()
        {
            _driver?.Clear();
            _writtenIntensity = -1f;
            _writtenStrength = -1f;
            _writtenGust = -1f;
            _writtenDirection = Vector3.zero;
        }
    }
}
