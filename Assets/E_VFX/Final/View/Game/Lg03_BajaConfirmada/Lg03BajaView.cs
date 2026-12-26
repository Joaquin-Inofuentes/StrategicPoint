// VFXFinal · WP-21 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Game
{
    /// <summary>
    /// Vista de la baja confirmada (LG-03, efecto 32). La misma clase cumple dos papeles, como en PS-04:
    /// <list type="bullet">
    /// <item><b>Director</b> (con <c>instancePrefab</c>): escucha <see cref="KillConfirmCue"/>, busca el suelo debajo del
    /// caído con un rayo (sin reservar memoria) y alquila del pool una instancia en ese punto, inclinada según la
    /// pendiente.</item>
    /// <item><b>Instancia</b> (con <c>ringRenderer</c> y <c>scoreRenderer</c>): el anillo (<c>M_Anillo_Suelo</c> con
    /// <c>LG-03_AnilloBaja</c>) y el puntaje (<c>M_Quad_Camara</c> con <c>LG-03_PuntajeFlotante</c>). Escribe
    /// <c>_Avance</c>, <c>_Opacidad</c>, <c>_Color</c>, <c>_Valor</c>, <c>_Altura</c> y <c>_MostrarSigno</c> con
    /// <see cref="MaterialDriver"/> (nunca instancia materiales) según <see cref="Lg03BajaPlan"/>, con el reloj del
    /// ámbito. El puntaje mira a la cámara; su subida la hace el shader (<c>_Altura</c>, en mundo).</item>
    /// </list>
    /// </summary>
    public sealed class Lg03BajaView : CueViewBehaviour, IPooledView
    {
        public const string ProgressProperty = "_Avance";
        public const string ColorProperty = "_ColorBaja";   // G2b C-11 (patrón C-05): "_Color" es referencia por defecto
        public const string OpacityProperty = "_Opacidad";
        public const string ValueProperty = "_Valor";
        public const string HeightProperty = "_Altura";
        public const string ShowSignProperty = "_MostrarSigno";
        public const string StartRadiusProperty = "_RadioInicial";
        public const string EndRadiusProperty = "_RadioFinal";

        /// <summary>Celdas del puntaje: signo + tres dígitos (el ancho del quad es 4 celdas).</summary>
        public const int ScoreCells = 4;

        /// <summary>Ancho de una celda respecto de su alto.</summary>
        public const float CellAspect = 0.62f;

        /// <summary>Golpes que mira el rayo del suelo (arreglo fijo).</summary>
        public const int MaxGroundHits = 8;

        private static readonly int ProgressId = Shader.PropertyToID(ProgressProperty);
        private static readonly int ColorId = Shader.PropertyToID(ColorProperty);
        private static readonly int OpacityId = Shader.PropertyToID(OpacityProperty);
        private static readonly int ValueId = Shader.PropertyToID(ValueProperty);
        private static readonly int HeightId = Shader.PropertyToID(HeightProperty);
        private static readonly int ShowSignId = Shader.PropertyToID(ShowSignProperty);
        private static readonly int StartRadiusId = Shader.PropertyToID(StartRadiusProperty);
        private static readonly int EndRadiusId = Shader.PropertyToID(EndRadiusProperty);

        [SerializeField] private Lg03_BajaConfirmadaViewConfig config;

        [Tooltip("Sólo en el director: prefab de la instancia que se alquila por cada baja.")]
        [SerializeField] private Lg03BajaView instancePrefab;

        [Tooltip("Sólo en la instancia: el anillo (M_Anillo_Suelo).")]
        [SerializeField] private MeshRenderer ringRenderer;

        [Tooltip("Sólo en la instancia: el puntaje (M_Quad_Camara).")]
        [SerializeField] private MeshRenderer scoreRenderer;

        private readonly List<Lg03BajaView> _active = new List<Lg03BajaView>();
        private readonly RaycastHit[] _hits = new RaycastHit[MaxGroundHits];
        private readonly Vector3[] _hitPoints = new Vector3[MaxGroundHits];
        private readonly Vector3[] _hitNormals = new Vector3[MaxGroundHits];
        private readonly float[] _hitDistances = new float[MaxGroundHits];

        private MaterialDriver _ringDriver;
        private MaterialDriver _scoreDriver;
        private Lg03BajaTuning _tuning = Lg03BajaTuning.CreateDefault();
        private Lg03BajaFrame _frame;
        private bool _playing;
        private float _startedAt;
        private float _baseHeight = 1.1f;
        private int _shownValue;
        private bool _shownMeters;

        /// <summary>true si esta instancia es el director.</summary>
        public bool IsDirector => instancePrefab != null;

        /// <summary>Director: instancias alquiladas que todavía no terminaron.</summary>
        public int ActiveInstances
        {
            get
            {
                Prune();
                return _active.Count;
            }
        }

        /// <summary>Director: la última instancia alquilada (diagnóstico y tests).</summary>
        public Lg03BajaView LastInstance { get; private set; }

        /// <summary>Instancia: true entre <see cref="Play"/> y la devolución al pool.</summary>
        public bool IsPlaying => _playing;

        /// <summary>Instancia: el número que está dibujando (el mismo que se escribió en <c>_Valor</c>).</summary>
        public int ShownValue => _shownValue;

        /// <summary>Instancia: true si el número son metros.</summary>
        public bool ShownMeters => _shownMeters;

        /// <summary>Instancia: el último estado calculado.</summary>
        public Lg03BajaFrame LastFrame => _frame;

        public MeshRenderer RingRenderer => ringRenderer;

        public MeshRenderer ScoreRenderer => scoreRenderer;

        public Lg03_BajaConfirmadaViewConfig Config => config;

        /// <summary>Para los builders: director (con <paramref name="instance"/>) o instancia (con los renderers).</summary>
        public void Configure(Lg03_BajaConfirmadaViewConfig viewConfig, Lg03BajaView instance, MeshRenderer ring, MeshRenderer score)
        {
            config = viewConfig;
            instancePrefab = instance;
            ringRenderer = ring;
            scoreRenderer = score;
        }

        /// <summary>Copia los tiempos de la config al cálculo puro (lo usan los tests).</summary>
        public static Lg03BajaTuning TuningOf(Lg03_BajaConfirmadaViewConfig source)
        {
            return new Lg03BajaTuning
            {
                RingSeconds = source.RingSeconds,
                ScoreSeconds = source.ScoreSeconds,
                ScoreRiseMeters = source.ScoreRiseMeters,
            };
        }

        protected override void OnBind()
        {
            if (IsDirector)
            {
                if (config == null)
                {
                    Context.Log.Warn(name + ": Lg03BajaView sin config; no va a mostrar bajas.");
                }
                else if (Context.Pools != null)
                {
                    Context.Pools.Prewarm(instancePrefab, config.Pool);
                }

                Listen<KillConfirmCue>(OnKillConfirm);
            }

            OnReset();
        }

        protected override void OnReset()
        {
            if (IsDirector)
            {
                ReturnAll();
                LastInstance = null;
                return;
            }

            StopInstance();
        }

        protected override void OnUnbind()
        {
            if (IsDirector)
            {
                ReturnAll();
                return;
            }

            StopInstance();
        }

        // ------------------------------------------------------------------ director

        private void OnKillConfirm(in KillConfirmCue cue)
        {
            if (config == null || Context.Pools == null)
            {
                return;
            }

            Vector3 point = cue.Position;
            Vector3 normal = Vector3.up;
            if (config.AlignToGround)
            {
                FindGround(cue.Position, out point, out normal);
            }

            Quaternion rotation = Quaternion.FromToRotation(Vector3.up, normal);
            Vector3 position = point + normal * config.GroundLift;
            Prune();
            Lg03BajaView instance = Context.Pools.Rent(instancePrefab, position, rotation, config.Pool);
            if (instance == null)
            {
                return;   // pool lleno con DropNew
            }

            instance.Play(in cue, config);
            _active.Add(instance);
            LastInstance = instance;
        }

        /// <summary>Rayo hacia abajo desde arriba del cue; sin suelo válido, el punto del cue y +Y.</summary>
        private void FindGround(Vector3 cuePosition, out Vector3 point, out Vector3 normal)
        {
            Vector3 origin = cuePosition + Vector3.up * config.GroundProbeUp;
            float distance = config.GroundProbeUp + config.GroundProbeDistance;
            int count = Physics.RaycastNonAlloc(origin, Vector3.down, _hits, distance, config.GroundLayers, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                _hitPoints[i] = _hits[i].point;
                _hitNormals[i] = _hits[i].normal;
                _hitDistances[i] = _hits[i].distance;
            }

            float minUp = Lg03BajaPlan.CosDegrees(config.MaxSlopeDegrees);
            if (!Lg03BajaPlan.PickGround(_hitPoints, _hitNormals, _hitDistances, count, cuePosition, config.GroundProbeUp, minUp,
                    out point, out normal))
            {
                point = cuePosition;
                normal = Vector3.up;
            }
        }

        private void Prune()
        {
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                if (_active[i] == null || !_active[i].IsPlaying)
                {
                    _active.RemoveAt(i);
                }
            }
        }

        private void ReturnAll()
        {
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                if (_active[i] != null && IsBound && Context.Pools != null)
                {
                    Context.Pools.Return(_active[i]);
                }
            }

            _active.Clear();
        }

        // ------------------------------------------------------------------ instancia

        /// <summary>Instancia: fija color, valor y medidas y arranca la animación.</summary>
        public void Play(in KillConfirmCue cue, Lg03_BajaConfirmadaViewConfig viewConfig)
        {
            Lg03_BajaConfirmadaViewConfig c = viewConfig != null ? viewConfig : config;
            _playing = true;
            _startedAt = IsBound ? Context.Clock.Time : 0f;
            _shownValue = Lg03BajaPlan.ClampValue(cue.Value);
            _shownMeters = cue.ValueIsMeters;
            if (c != null)
            {
                _tuning = TuningOf(c);
                _baseHeight = c.ScoreBaseHeight;
            }

            EnsureDrivers();
            if (_ringDriver != null && c != null)
            {
                _ringDriver.SetColor(ColorId, cue.Headshot ? c.HeadshotRingColor : c.RingColor);
                _ringDriver.SetFloat(StartRadiusId, c.RingStartRadius);
                _ringDriver.SetFloat(EndRadiusId, c.RingEndRadius);
                float extent = Mathf.Max(c.RingEndRadius, c.RingStartRadius) + 0.5f;
                ringRenderer.localBounds = new Bounds(Vector3.zero, new Vector3(extent * 2f, 1f, extent * 2f));
            }

            if (_scoreDriver != null && c != null)
            {
                Color color = cue.Headshot ? c.HeadshotScoreColor : (cue.ValueIsMeters ? c.MetersColor : c.ScoreColor);
                _scoreDriver.SetColor(ColorId, color);
                _scoreDriver.SetFloat(ValueId, _shownValue);
                _scoreDriver.SetFloat(ShowSignId, cue.ValueIsMeters ? 0f : 1f);
                Transform score = scoreRenderer.transform;
                score.localScale = new Vector3(c.ScoreGlyphHeight * CellAspect * ScoreCells, c.ScoreGlyphHeight, 1f);

                // _Altura mueve los vértices en mundo: se agrandan los límites para que no lo recorte la cámara.
                float rise = (c.ScoreRiseMeters + 0.5f) / Mathf.Max(0.01f, c.ScoreGlyphHeight * CellAspect);
                scoreRenderer.localBounds = new Bounds(Vector3.zero, new Vector3(1f + rise * 2f, 1f + rise * 2f, 1f + rise * 2f));
            }

            Animate(0f);
            Face();
        }

        private void EnsureDrivers()
        {
            if (_ringDriver == null && ringRenderer != null)
            {
                _ringDriver = new MaterialDriver(ringRenderer);
            }

            if (_scoreDriver == null && scoreRenderer != null)
            {
                _scoreDriver = new MaterialDriver(scoreRenderer);
            }
        }

        private void Update()
        {
            if (!IsBound || !_playing)
            {
                return;
            }

            Animate(Context.Clock.Time - _startedAt);
        }

        private void LateUpdate()
        {
            if (!IsBound || !_playing)
            {
                return;
            }

            Face();
        }

        private void Animate(float seconds)
        {
            _frame = Lg03BajaPlan.Evaluate(seconds, in _tuning);
            if (_ringDriver != null)
            {
                _ringDriver.SetFloat(ProgressId, _frame.RingProgress01);
                _ringDriver.SetFloat(OpacityId, _frame.RingOpacity01);
                _ringDriver.Apply();
            }

            if (_scoreDriver != null)
            {
                _scoreDriver.SetFloat(HeightId, _frame.ScoreHeight);
                _scoreDriver.SetFloat(OpacityId, _frame.ScoreOpacity01);
                _scoreDriver.Apply();
            }
        }

        /// <summary>El puntaje queda derecho en mundo sobre el caído (aunque el anillo esté inclinado) y mira a la cámara.</summary>
        private void Face()
        {
            if (scoreRenderer == null)
            {
                return;
            }

            Transform score = scoreRenderer.transform;
            score.position = transform.position + Vector3.up * _baseHeight;
            Camera camera = IsBound && Context.Cameras != null ? Context.Cameras.Primary : null;
            if (camera != null)
            {
                score.rotation = camera.transform.rotation;
            }
        }

        private void StopInstance()
        {
            _playing = false;
            _ringDriver?.Clear();
            _scoreDriver?.Clear();
        }

        public void OnRent()
        {
            _playing = false;
        }

        public bool IsFinished => !_playing || !IsBound || _frame.Finished;

        public void OnReturn()
        {
            StopInstance();
        }
    }
}
