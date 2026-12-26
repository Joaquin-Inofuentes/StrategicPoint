// VFXFinal · A2 · contrato v1
using DaVinci.VFXFinal.Config.View;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// SH-TR-04: un charco (instancia del pool de <see cref="ShTr04_CharcoSangreView"/>). <see cref="DecalProjector"/> no
    /// acepta MaterialPropertyBlock, así que cada instancia tiene SU PROPIA instancia de material: se crea en
    /// <see cref="OnBind"/> (el pool enlaza al crear, o sea al precalentar) y se destruye con el objeto (al cerrar el
    /// ámbito el pool destruye sus instancias). Es la ÚNICA vista autorizada a instanciar materiales
    /// (ArchitectureTests.Views_DoNotInstantiateMaterials).
    /// <para>
    /// Anima <c>_Crecimiento</c> con salida suave en los segundos del cue y después <c>_Secado</c> en <c>DrySeconds</c>;
    /// al apagarse, funde <see cref="DecalProjector.fadeFactor"/> y queda terminado (el pool la devuelve).
    /// </para>
    /// </summary>
    public sealed class BloodPoolDecalView : CueViewBehaviour, IPooledView
    {
        private static readonly int CrecimientoId = Shader.PropertyToID("_Crecimiento");
        private static readonly int SecadoId = Shader.PropertyToID("_Secado");
        private static readonly int SemillaId = Shader.PropertyToID("_Semilla");

        [Tooltip("Proyector de esta instancia (en la misma raíz).")]
        [SerializeField] private DecalProjector projector;

        [Tooltip("Material plantilla (Materials/SH-TR-04_Charco.mat); cada instancia usa una copia propia.")]
        [SerializeField] private Material template;

        private Material _instance;
        private ShTr04_CharcoSangreViewConfig _config;
        private float _startedAt;
        private float _growSeconds;
        private float _fadeStartedAt;
        private bool _running;
        private bool _fading;
        private bool _finished = true;

        /// <summary>Id del charco que muestra (el del soldado); 0 si está libre.</summary>
        public int PoolId { get; private set; }

        /// <summary>Último Crecimiento escrito.</summary>
        public float LastGrow { get; private set; }

        /// <summary>Último Secado escrito.</summary>
        public float LastDry { get; private set; }

        /// <summary>Último factor de fundido aplicado.</summary>
        public float LastFade { get; private set; } = 1f;

        /// <summary>true mientras muestra un charco (creciendo, secándose o fundiéndose).</summary>
        public bool IsRunning => _running;

        /// <summary>Instancia propia del material (null antes de enlazar o tras destruirse).</summary>
        public Material OwnedMaterial => _instance;

        /// <summary>Proyector asignado.</summary>
        public DecalProjector Projector => projector;

        public bool IsFinished
        {
            get
            {
                if (_running && !_finished)
                {
                    Refresh();
                }

                return _finished;
            }
        }

        /// <summary>Para builders y tests.</summary>
        public void Configure(DecalProjector decalProjector, Material templateMaterial)
        {
            projector = decalProjector;
            template = templateMaterial;
        }

        protected override void OnBind()
        {
            if (_instance == null && template != null)
            {
                _instance = new Material(template) { name = template.name + " (charco)" };
            }

            if (projector != null)
            {
                projector.material = _instance;
                projector.enabled = false;
            }
        }

        protected override void OnReset()
        {
            Stop();
        }

        protected override void OnUnbind()
        {
            Stop();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            if (_instance != null)
            {
                if (Application.isPlaying)
                {
                    Destroy(_instance);
                }
                else
                {
                    DestroyImmediate(_instance);
                }

                _instance = null;
            }
        }

        public void OnRent()
        {
            _running = false;
            _fading = false;
            _finished = false;
            PoolId = 0;
            LastGrow = 0f;
            LastDry = 0f;
            LastFade = 1f;
            if (projector != null)
            {
                projector.enabled = false;
            }
        }

        public void OnReturn()
        {
            // Puede llegar desenlazada (cierre del ámbito): no usar Context.
            Stop();
        }

        /// <summary>
        /// Arranca un charco de radio <paramref name="radius"/> centrado en <paramref name="position"/> sobre una superficie
        /// de normal <paramref name="normal"/>: orienta y dimensiona la caja y anima desde Crecimiento 0.
        /// </summary>
        public void Begin(int poolId, Vector3 position, Vector3 normal, float radius, float growSeconds, float seed,
            ShTr04_CharcoSangreViewConfig config)
        {
            _config = config;
            if (!IsBound || config == null || projector == null || _instance == null)
            {
                Stop();
                return;
            }

            Vector3 up = normal.sqrMagnitude > 1e-6f ? normal.normalized : Vector3.up;
            Vector3 reference = Mathf.Abs(Vector3.Dot(up, Vector3.forward)) > 0.95f ? Vector3.right : Vector3.forward;
            transform.SetPositionAndRotation(position + up * config.ProjectionAbove, Quaternion.LookRotation(-up, reference));
            float size = ShTr04_CharcoSangreCurves.BoxSize(radius);
            float depth = config.ProjectionDepth + config.ProjectionAbove;
            projector.size = new Vector3(size, size, depth);
            projector.pivot = new Vector3(0f, 0f, depth * 0.5f);
            projector.fadeFactor = 1f;

            PoolId = poolId;
            _growSeconds = growSeconds;
            _startedAt = Context.Clock.Time;
            _running = true;
            _fading = false;
            _finished = false;
            LastFade = 1f;
            _instance.SetFloat(SemillaId, seed);
            Write(0f, 0f);
            projector.enabled = true;
        }

        /// <summary>Empieza el fundido final (el charco ya se secó o se apaga); al terminar queda <see cref="IsFinished"/>.</summary>
        public void FadeOut()
        {
            if (!_running || _fading || !IsBound)
            {
                return;
            }

            _fading = true;
            _fadeStartedAt = Context.Clock.Time;
        }

        /// <summary>Avanza las curvas con el reloj del ámbito (lo llaman el Update y el pool).</summary>
        public void Refresh()
        {
            if (!_running || !IsBound || _config == null)
            {
                return;
            }

            float now = Context.Clock.Time;
            float elapsed = now - _startedAt;
            float grow = ShTr04_CharcoSangreCurves.Grow01(elapsed, _growSeconds);
            float dry = ShTr04_CharcoSangreCurves.Dry01(elapsed, _growSeconds, _config.DrySeconds);
            if (Mathf.Abs(grow - LastGrow) >= _config.MinWriteStep || Mathf.Abs(dry - LastDry) >= _config.MinWriteStep
                || (grow >= 1f && LastGrow < 1f) || (dry >= 1f && LastDry < 1f))
            {
                Write(grow, dry);
            }

            if (_fading)
            {
                float fade = ShTr04_CharcoSangreCurves.Fade01(now - _fadeStartedAt, _config.FadeSeconds);
                LastFade = fade;
                projector.fadeFactor = fade;
                if (fade <= 0f)
                {
                    Stop();
                }
            }
        }

        private void Update()
        {
            Refresh();
        }

        private void Write(float grow, float dry)
        {
            LastGrow = grow;
            LastDry = dry;
            _instance.SetFloat(CrecimientoId, grow);
            _instance.SetFloat(SecadoId, dry);
        }

        private void Stop()
        {
            _running = false;
            _fading = false;
            _finished = true;
            PoolId = 0;
            if (projector != null)
            {
                projector.enabled = false;
            }

            if (_instance != null)
            {
                _instance.SetFloat(CrecimientoId, 0f);
                _instance.SetFloat(SecadoId, 0f);
            }
        }
    }
}
