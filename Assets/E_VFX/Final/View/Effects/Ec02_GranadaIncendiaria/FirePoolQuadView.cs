// VFXFinal · A9 · contrato v1
using DaVinci.VFXFinal.Config.View;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// Charco de fuego de EC-02 (instancia de pool): un cuadro <c>M_Quad</c> tendido al ras del suelo con el material de
    /// <c>EC-02_CharcoFuego</c> (aditivo). Mide el diámetro del área por <c>PoolRadiusScale</c>.
    /// <list type="bullet">
    /// <item>Crece en <c>PoolGrowSeconds</c> (0,3) al encenderse el área y arde.</item>
    /// <item>Al terminar el área (cue inactivo, o la duración más <c>PoolGraceSeconds</c> si el cue no llega) se achica
    /// en <c>PoolShrinkSeconds</c> (1,0); entonces termina y el pool lo devuelve.</item>
    /// </list>
    /// Escribe por MaterialPropertyBlock <c>_Crecimiento</c> (radio del disco), <c>_Intensidad</c> y <c>_Semilla</c>.
    /// La cuenta de las fases es una función pura (<see cref="Evaluate"/>) que prueban los tests de EditMode.
    /// </summary>
    public sealed class FirePoolQuadView : CueViewBehaviour, IPooledView
    {
        private static readonly int GrowthId = Shader.PropertyToID("_Crecimiento");
        private static readonly int IntensityId = Shader.PropertyToID("_Intensidad");
        private static readonly int SeedId = Shader.PropertyToID("_Semilla");

        [Tooltip("Renderer del cuadro (M_Quad en esta misma raíz).")]
        [SerializeField]
        private Renderer poolRenderer;

        private MaterialDriver _driver;
        private Ec02_GranadaIncendiariaViewConfig _config;
        private float _startTime;
        private float _endTime = -1f;
        private float _duration;
        private float _seed;
        private bool _running;
        private bool _finished = true;

        /// <summary>Renderer del cuadro (para builders).</summary>
        public void Configure(Renderer renderer)
        {
            poolRenderer = renderer;
        }

        public Renderer PoolRenderer => poolRenderer;

        /// <summary>Área del dominio que representa (0 si está libre).</summary>
        public int AreaId { get; private set; }

        /// <summary>true mientras existe (crece, arde o se achica).</summary>
        public bool IsRunning => _running;

        /// <summary>true desde que empezó a achicarse.</summary>
        public bool IsEnding => _endTime >= 0f;

        /// <summary>Crecimiento actual (0..1): fracción del radio del disco.</summary>
        public float Growth { get; private set; }

        /// <summary>
        /// true cuando terminó. Se recalcula con el reloj del ámbito al consultarlo, así el pool lo devuelve en su Tick
        /// aunque todavía no haya corrido el Update de este cuadro.
        /// </summary>
        public bool IsFinished
        {
            get
            {
                if (!_finished && _running)
                {
                    Refresh();
                }

                return _finished;
            }
        }

        /// <summary>
        /// Fases del charco (sin Unity). <paramref name="elapsed"/>: segundos desde que se encendió;
        /// <paramref name="endedAfter"/>: segundos desde el encendido hasta el fin del área (negativo = todavía arde).
        /// Crece con salida suave en <paramref name="growSeconds"/>, se achica con entrada suave en
        /// <paramref name="shrinkSeconds"/> desde el valor que tenía al terminar el área. Devuelve true cuando terminó.
        /// </summary>
        public static bool Evaluate(float elapsed, float endedAfter, float growSeconds, float shrinkSeconds, out float growth01)
        {
            float t = elapsed > 0f ? elapsed : 0f;
            float grow = growSeconds > 0f ? Mathf.Clamp01(t / growSeconds) : 1f;
            float grown = 1f - (1f - grow) * (1f - grow);
            if (endedAfter < 0f || t < endedAfter)
            {
                growth01 = grown;
                return false;
            }

            float atEnd = growSeconds > 0f ? Mathf.Clamp01(endedAfter / growSeconds) : 1f;
            float startValue = 1f - (1f - atEnd) * (1f - atEnd);
            float k = shrinkSeconds > 0f ? (t - endedAfter) / shrinkSeconds : 1f;
            if (k >= 1f)
            {
                growth01 = 0f;
                return true;
            }

            growth01 = startValue * (1f - k * k);
            return false;
        }

        protected override void OnBind()
        {
            _driver = poolRenderer != null ? new MaterialDriver(poolRenderer) : null;
        }

        protected override void OnReset()
        {
            Stop();
        }

        protected override void OnUnbind()
        {
            Stop();
            _driver?.Clear();
        }

        public void OnRent()
        {
            _running = false;
            _finished = false;
            _endTime = -1f;
            AreaId = 0;
            Growth = 0f;
            SetVisible(false);
        }

        public void OnReturn()
        {
            // Puede llegar desenlazada (cierre del ámbito): no usar Context.
            Stop();
        }

        /// <summary>
        /// Enciende el charco en <paramref name="position"/> (suelo) con el radio del área. Lo llama
        /// Ec02_GranadaIncendiariaView justo después de alquilarlo. Radio no positivo o sin ámbito: termina en el acto.
        /// </summary>
        public void Begin(int areaId, Vector3 position, float radius, float durationSeconds, float seed,
            Ec02_GranadaIncendiariaViewConfig config)
        {
            _config = config;
            if (!IsBound || config == null || !(radius > 0f))
            {
                Stop();
                return;
            }

            AreaId = areaId;
            _startTime = Context.Clock.Time;
            _endTime = -1f;
            _duration = durationSeconds > 0f ? durationSeconds : 0f;
            _seed = seed;
            _running = true;
            _finished = false;

            float diameter = radius * 2f * config.PoolRadiusScale;
            Transform t = transform;
            t.SetPositionAndRotation(position + Vector3.up * config.PoolHeightOffset, Quaternion.Euler(90f, 0f, 0f));
            t.localScale = new Vector3(diameter, diameter, 1f);
            SetVisible(true);
            Refresh();
        }

        /// <summary>Fin del área: empieza a achicarse (idempotente).</summary>
        public void End()
        {
            if (!_running || _endTime >= 0f || !IsBound)
            {
                return;
            }

            _endTime = Context.Clock.Time;
            Refresh();
        }

        /// <summary>Recalcula la fase con el reloj del ámbito (lo llama Update; público para tests).</summary>
        public void Refresh()
        {
            if (!_running || !IsBound || _config == null)
            {
                return;
            }

            float now = Context.Clock.Time;
            float elapsed = now - _startTime;
            if (_endTime < 0f && _duration > 0f && elapsed >= _duration + _config.PoolGraceSeconds)
            {
                _endTime = _startTime + _duration + _config.PoolGraceSeconds;   // el cue inactivo no llegó
            }

            float endedAfter = _endTime >= 0f ? _endTime - _startTime : -1f;
            bool done = Evaluate(elapsed, endedAfter, _config.PoolGrowSeconds, _config.PoolShrinkSeconds, out float growth);
            Growth = growth;
            if (done)
            {
                Stop();
                return;
            }

            if (_driver != null)
            {
                _driver.SetFloat(GrowthId, growth);
                _driver.SetFloat(IntensityId, Mathf.Clamp01(growth * 1.25f));
                _driver.SetFloat(SeedId, _seed);
                _driver.Apply();
            }
        }

        private void Update()
        {
            if (!IsBound)
            {
                return;
            }

            Refresh();
        }

        private void Stop()
        {
            bool wasActive = _running || !_finished;
            _running = false;
            _finished = true;
            Growth = 0f;
            SetVisible(false);
            if (wasActive && _driver != null)
            {
                _driver.SetFloat(GrowthId, 0f);
                _driver.SetFloat(IntensityId, 0f);
                _driver.Apply();
            }
        }

        private void SetVisible(bool visible)
        {
            if (poolRenderer != null)
            {
                poolRenderer.enabled = visible;
            }
        }
    }
}
