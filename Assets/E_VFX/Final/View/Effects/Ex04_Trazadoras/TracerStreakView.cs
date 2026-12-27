// VFXFinal · A9 · contrato v1
using DaVinci.VFXFinal.Config.View;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// Un trazo de EX-04 (instancia de pool). La raíz lleva la malla <c>M_Trazadora</c> (pivote en la cola, cabeza en
    /// +Z, largo 1): se ubica en la cola, mira en la dirección del disparo y se estira en Z con el largo actual.
    /// <list type="bullet">
    /// <item>La cabeza va del origen al fin a la velocidad del cue, con el reloj del ámbito.</item>
    /// <item>Mientras vuela, largo = mínimo entre <c>MaxLength</c> y lo recorrido.</item>
    /// <item>Al llegar, la cola alcanza a la cabeza en <c>TailRetractSeconds</c> (la intensidad baja a 0) y termina:
    /// <see cref="IsFinished"/> y el pool la devuelve.</item>
    /// </list>
    /// Escribe por MaterialPropertyBlock <c>_Largo</c> (m, para que la cabeza mida siempre lo mismo),
    /// <c>_Intensidad</c> y <c>_Semilla</c> (desfase del parpadeo). No escucha cues propios: la lanza
    /// <see cref="Ex04_TrazadorasView"/>.
    /// </summary>
    public sealed class TracerStreakView : CueViewBehaviour, IPooledView
    {
        private static readonly int LengthId = Shader.PropertyToID("_Largo");
        private static readonly int IntensityId = Shader.PropertyToID("_Intensidad");
        private static readonly int SeedId = Shader.PropertyToID("_Semilla");
        private static readonly int ColorId = Shader.PropertyToID("_ColorTrazadora");

        [Tooltip("Renderer de la malla M_Trazadora (en esta misma raíz).")]
        [SerializeField]
        private Renderer streakRenderer;

        private MaterialDriver _driver;
        private Ex04_TrazadorasViewConfig _config;
        private Vector3 _origin;
        private Vector3 _direction = Vector3.forward;
        private float _distance;
        private float _speed;
        private float _startTime;
        private float _seed;
        private bool _running;
        private bool _finished = true;

        private Color? _tint;

        /// <summary>Color propio de este trazo (bando y arma de la bala); null = el del material.</summary>
        public void Tint(Color? color)
        {
            if (color == null && _tint != null)
            {
                _driver?.Clear();
            }

            _tint = color;
        }

        /// <summary>Renderer del trazo (para builders).</summary>
        public void Configure(Renderer renderer)
        {
            streakRenderer = renderer;
        }

        public Renderer StreakRenderer => streakRenderer;

        /// <summary>true mientras el trazo existe (vuela o recoge la cola).</summary>
        public bool IsRunning => _running;

        /// <summary>Largo actual del trazo (m).</summary>
        public float CurrentLength { get; private set; }

        /// <summary>Distancia recorrida por la cabeza desde el origen (m).</summary>
        public float CurrentHead { get; private set; }

        /// <summary>Intensidad actual (1 en vuelo, baja a 0 al recoger la cola).</summary>
        public float CurrentIntensity { get; private set; }

        /// <summary>
        /// true cuando el trazo terminó. Se recalcula con el reloj del ámbito al consultarlo, así el pool lo devuelve en
        /// su Tick aunque todavía no haya corrido el Update de este cuadro.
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

        protected override void OnBind()
        {
            _driver = streakRenderer != null ? new MaterialDriver(streakRenderer) : null;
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
            CurrentLength = 0f;
            CurrentHead = 0f;
            CurrentIntensity = 0f;
            SetVisible(false);
        }

        public void OnReturn()
        {
            // Puede llegar desenlazada (cierre del ámbito): no usar Context.
            Stop();
        }

        /// <summary>
        /// Arranca el trazo (lo llama Ex04_TrazadorasView justo después de alquilarlo). Velocidad o distancia no
        /// positivas: termina en el acto.
        /// </summary>
        public void Launch(Vector3 origin, Vector3 end, float speed, float seed, Ex04_TrazadorasViewConfig config)
        {
            Vector3 delta = end - origin;
            _distance = delta.magnitude;
            _config = config;
            if (!IsBound || config == null || !(speed > 0f) || !(_distance > 1e-4f))
            {
                Stop();
                return;
            }

            _origin = origin;
            _direction = delta / _distance;
            _speed = speed;
            _seed = seed;
            _startTime = Context.Clock.Time;
            _running = true;
            _finished = false;
            SetVisible(true);
            Refresh();
        }

        /// <summary>Recalcula el trazo con el reloj del ámbito (lo llama Update; público para tests).</summary>
        public void Refresh()
        {
            if (!_running || !IsBound || _config == null)
            {
                return;
            }

            float elapsed = Context.Clock.Time - _startTime;
            bool done = Evaluate(_distance, _speed, _config.MaxLength, _config.TailRetractSeconds, elapsed,
                out float tail, out float head, out float intensity);
            CurrentHead = head;
            CurrentLength = head - tail;
            CurrentIntensity = intensity;
            if (done)
            {
                Stop();
                return;
            }

            float width = _config.WidthScale;
            Transform t = transform;
            t.SetPositionAndRotation(_origin + _direction * tail, Quaternion.LookRotation(_direction, Vector3.up));
            t.localScale = new Vector3(width, width, Mathf.Max(CurrentLength, _config.MinScaleLength));
            if (_driver != null)
            {
                _driver.SetFloat(LengthId, Mathf.Max(CurrentLength, _config.MinScaleLength));
                _driver.SetFloat(IntensityId, intensity);
                _driver.SetFloat(SeedId, _seed);
                if (_tint.HasValue)
                {
                    _driver.SetColor(ColorId, _tint.Value);
                }

                _driver.Apply();
            }
        }

        /// <summary>
        /// Cinemática pura del trazo (sin Unity): con la cabeza a <c>velocidad · t</c> hasta el fin, la cola a
        /// <c>max(0, cabeza - largoMáximo)</c> y, al llegar, la cola que alcanza a la cabeza en
        /// <paramref name="retractSeconds"/>. Devuelve true cuando el trazo terminó.
        /// </summary>
        public static bool Evaluate(float distance, float speed, float maxLength, float retractSeconds, float elapsed,
            out float tail, out float head, out float intensity01)
        {
            if (!(speed > 0f) || !(distance > 0f))
            {
                tail = head = Mathf.Max(0f, distance);
                intensity01 = 0f;
                return true;
            }

            float t = elapsed > 0f ? elapsed : 0f;
            float arrival = distance / speed;
            float cap = maxLength > 0f ? maxLength : distance;
            if (t < arrival)
            {
                head = t * speed;
                tail = Mathf.Max(0f, head - cap);
                intensity01 = 1f;
                return false;
            }

            head = distance;
            float tailAtArrival = Mathf.Max(0f, distance - cap);
            float k = retractSeconds > 0f ? (t - arrival) / retractSeconds : 1f;
            if (k >= 1f)
            {
                tail = distance;
                intensity01 = 0f;
                return true;
            }

            tail = Mathf.Lerp(tailAtArrival, distance, k);
            intensity01 = 1f - k;
            return false;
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
            CurrentLength = 0f;
            CurrentIntensity = 0f;
            SetVisible(false);
            if (wasActive && _driver != null)
            {
                _driver.SetFloat(IntensityId, 0f);
                _driver.Apply();
            }
        }

        private void SetVisible(bool visible)
        {
            if (streakRenderer != null)
            {
                streakRenderer.enabled = visible;
            }
        }
    }
}
