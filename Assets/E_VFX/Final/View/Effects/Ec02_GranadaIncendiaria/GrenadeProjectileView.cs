// VFXFinal · A9 · contrato v1
using DaVinci.VFXFinal.Config.View;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// Granada visual de EC-02 (instancia de pool). Recorre la misma parábola analítica que el GrenadeModel
    /// (<c>p(t) = origen + v·t + ½·g·t²</c>, con origen, velocidad y gravedad del <c>GrenadeFlightCue</c>) con el reloj
    /// del ámbito: no integra por cuadro, así que llega al punto del estallido aunque el ritmo de cuadros varíe.
    /// <list type="bullet">
    /// <item>El cuerpo (hijo con <c>M_Granada</c>) gira sobre un eje sorteado por instancia.</item>
    /// <item>La raíz lleva un <see cref="TrailRenderer"/> con el material de <c>EC-02_EstelaGranada</c>: la estela.</item>
    /// <item>Al retirarse (cue inactivo o tope de vuelo) el cuerpo se oculta, la estela deja de emitir y su
    /// <c>_Intensidad</c> (MaterialPropertyBlock) baja a 0 en <c>TrailFadeSeconds</c>; entonces termina y el pool la
    /// devuelve.</item>
    /// </list>
    /// No escucha cues propios: la lanza y la retira <see cref="Ec02_GranadaIncendiariaView"/>.
    /// </summary>
    public sealed class GrenadeProjectileView : CueViewBehaviour, IPooledView
    {
        private static readonly int IntensityId = Shader.PropertyToID("_Intensidad");
        private static readonly int SeedId = Shader.PropertyToID("_Semilla");

        [Tooltip("Hijo con la malla M_Granada (gira; se oculta al estallar).")]
        [SerializeField]
        private Transform body;

        [Tooltip("Renderer del cuerpo.")]
        [SerializeField]
        private Renderer bodyRenderer;

        [Tooltip("Estela (TrailRenderer en esta misma raíz, material EC-02_EstelaGranada).")]
        [SerializeField]
        private TrailRenderer trail;

        private MaterialDriver _trailDriver;
        private Ec02_GranadaIncendiariaViewConfig _config;
        private Vector3 _origin;
        private Vector3 _velocity;
        private float _gravity;
        private float _startTime;
        private float _retireTime;
        private float _seed;
        private Vector3 _spinAxis = Vector3.right;
        private bool _flying;
        private bool _retiring;
        private bool _finished = true;

        /// <summary>Referencias del prefab (para builders y tests).</summary>
        public void Configure(Transform bodyTransform, Renderer bodyMesh, TrailRenderer trailRenderer)
        {
            body = bodyTransform;
            bodyRenderer = bodyMesh;
            trail = trailRenderer;
        }

        public Transform Body => body;

        public TrailRenderer Trail => trail;

        /// <summary>Id de la granada del dominio que representa (0 si está libre).</summary>
        public int GrenadeId { get; private set; }

        /// <summary>true mientras vuela (antes del cue inactivo).</summary>
        public bool IsFlying => _flying;

        /// <summary>Intensidad actual de la estela (1 en vuelo, baja a 0 al retirarse).</summary>
        public float TrailIntensity { get; private set; }

        /// <summary>Segundos de vuelo desde el lanzamiento (con el reloj del ámbito).</summary>
        public float FlightSeconds { get; private set; }

        /// <summary>
        /// true cuando terminó (retirada y estela apagada). Se recalcula con el reloj del ámbito al consultarlo, así el
        /// pool la devuelve en su Tick aunque todavía no haya corrido el Update de este cuadro.
        /// </summary>
        public bool IsFinished
        {
            get
            {
                if (!_finished)
                {
                    Refresh();
                }

                return _finished;
            }
        }

        /// <summary>Posición analítica de la parábola (misma cuenta que <c>GrenadeModel.PositionAt</c>, g hacia -Y).</summary>
        public static Vector3 PositionAt(Vector3 origin, Vector3 velocity, float gravity, float seconds)
        {
            return origin + velocity * seconds + new Vector3(0f, -0.5f * gravity * seconds * seconds, 0f);
        }

        /// <summary>Intensidad de la estela a <paramref name="sinceRetire"/> segundos del retiro (1 -> 0 en <paramref name="fadeSeconds"/>).</summary>
        public static float TrailFade(float sinceRetire, float fadeSeconds)
        {
            if (!(sinceRetire > 0f))
            {
                return 1f;
            }

            return fadeSeconds > 0f ? Mathf.Clamp01(1f - sinceRetire / fadeSeconds) : 0f;
        }

        protected override void OnBind()
        {
            _trailDriver = trail != null ? new MaterialDriver(trail) : null;
        }

        protected override void OnReset()
        {
            Stop();
        }

        protected override void OnUnbind()
        {
            Stop();
            _trailDriver?.Clear();
        }

        public void OnRent()
        {
            _flying = false;
            _retiring = false;
            _finished = false;
            GrenadeId = 0;
            FlightSeconds = 0f;
            TrailIntensity = 0f;
            SetBodyVisible(false);
            if (trail != null)
            {
                trail.emitting = false;
                trail.Clear();
            }
        }

        public void OnReturn()
        {
            // Puede llegar desenlazada (cierre del ámbito): no usar Context.
            Stop();
        }

        /// <summary>
        /// Arranca el vuelo (lo llama Ec02_GranadaIncendiariaView justo después de alquilarla). Sin ámbito o sin config
        /// termina en el acto.
        /// </summary>
        public void Launch(int grenadeId, Vector3 origin, Vector3 velocity, float gravity, Vector3 spinAxis, float seed,
            Ec02_GranadaIncendiariaViewConfig config)
        {
            _config = config;
            if (!IsBound || config == null)
            {
                Stop();
                return;
            }

            GrenadeId = grenadeId;
            _origin = origin;
            _velocity = velocity;
            _gravity = gravity > 0f ? gravity : 0f;
            _spinAxis = spinAxis.sqrMagnitude > 1e-6f ? spinAxis.normalized : Vector3.right;
            _seed = seed;
            _startTime = Context.Clock.Time;
            _flying = true;
            _retiring = false;
            _finished = false;
            TrailIntensity = 1f;

            transform.position = origin;
            if (body != null)
            {
                body.localScale = Vector3.one * config.GrenadeScale;
                body.localRotation = Quaternion.identity;
            }

            if (trail != null)
            {
                trail.time = config.TrailSeconds;
                trail.widthMultiplier = config.TrailWidth;
                trail.Clear();
                trail.emitting = true;
            }

            SetBodyVisible(true);
            WriteTrail(1f);
            Refresh();
        }

        /// <summary>Retira la granada (cue inactivo: estalló). Oculta el cuerpo y apaga la estela de a poco.</summary>
        public void Retire()
        {
            if (!_flying || !IsBound)
            {
                return;
            }

            Refresh();
            _flying = false;
            _retiring = true;
            _retireTime = Context.Clock.Time;
            SetBodyVisible(false);
            if (trail != null)
            {
                trail.emitting = false;
            }
        }

        /// <summary>Recalcula posición, giro y estela con el reloj del ámbito (lo llama Update; público para tests).</summary>
        public void Refresh()
        {
            if (_finished || !IsBound || _config == null)
            {
                return;
            }

            float now = Context.Clock.Time;
            if (_flying)
            {
                FlightSeconds = Mathf.Max(0f, now - _startTime);
                transform.position = PositionAt(_origin, _velocity, _gravity, FlightSeconds);
                if (body != null)
                {
                    body.localRotation = Quaternion.AngleAxis(_config.SpinDegreesPerSecond * FlightSeconds + _seed, _spinAxis);
                }

                if (FlightSeconds >= _config.MaxFlightSeconds)
                {
                    Retire();
                }

                return;
            }

            if (_retiring)
            {
                float intensity = TrailFade(now - _retireTime, _config.TrailFadeSeconds);
                TrailIntensity = intensity;
                WriteTrail(intensity);
                if (intensity <= 0f)
                {
                    Stop();
                }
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
            bool wasActive = !_finished;
            _flying = false;
            _retiring = false;
            _finished = true;
            TrailIntensity = 0f;
            SetBodyVisible(false);
            if (trail != null)
            {
                trail.emitting = false;
                trail.Clear();
            }

            if (wasActive && _trailDriver != null)
            {
                _trailDriver.SetFloat(IntensityId, 0f);
                _trailDriver.Apply();
            }
        }

        private void WriteTrail(float intensity)
        {
            if (_trailDriver == null)
            {
                return;
            }

            _trailDriver.SetFloat(IntensityId, intensity);
            _trailDriver.SetFloat(SeedId, _seed);
            _trailDriver.Apply();
        }

        private void SetBodyVisible(bool visible)
        {
            if (bodyRenderer != null)
            {
                bodyRenderer.enabled = visible;
            }
        }
    }
}
