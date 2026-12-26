// VFXFinal · WP-22 · contrato v2-SP
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// LG-06 · Objetivo cumplido, clase Permanente. Maneja columnas de luz (<c>M_Columna_Baliza</c> con
    /// <c>LG-06_BalizaObjetivo</c>) y ondas de suelo (<c>M_Anillo_Suelo</c> con <c>LG-06_OndaObjetivo</c>) que vienen YA
    /// armadas en su prefab (renderers hijos con su material: la vista no instancia materiales ni objetos; escribe las
    /// propiedades con <see cref="MaterialDriver"/>). Por <see cref="ObjectiveBeaconCue"/>:
    /// <list type="bullet">
    /// <item><c>Active</c>: una columna aparece en la posición, con el color del tipo de objetivo. Si ya estaba, sólo se
    /// actualiza (el refresco del controller no la hace parpadear). Si había otra activa, esa se desvanece: nunca dos.</item>
    /// <item><c>Completed</c>: la columna colapsa (<c>_Colapso</c> de 0 a 1 en <c>CollapseSeconds</c>, menos de 0,8 s),
    /// termina con un destello y una onda recorre el suelo. Si no había columna (sub-objetivo), aparece entera y colapsa.</item>
    /// <item><c>Failed</c>: se apaga en rojo. <c>Hidden</c>: se desvanece (si estaba colapsando, termina el colapso).</item>
    /// </list>
    /// Ajustes: <see cref="EffectTuningCue"/> del número 35 apaga los renderers en el acto (el estado se conserva) e
    /// intensidad multiplica <c>_Intensidad</c>. <see cref="OnReset"/> apaga todo.
    /// </summary>
    public sealed class Lg06_ObjetivoCumplidoView : CueViewBehaviour
    {
        public const string EffectCode = "LG-06";

        private const int PhaseFree = 0;
        private const int PhaseAppear = 1;
        private const int PhaseCollapse = 2;
        private const int PhaseFade = 3;

        [SerializeField] private Lg06_ObjetivoCumplidoViewConfig config;
        [SerializeField] private MeshRenderer[] beacons = new MeshRenderer[0];
        [SerializeField] private MeshRenderer[] rings = new MeshRenderer[0];

        private MaterialDriver[] _beaconDrivers = new MaterialDriver[0];
        private MaterialDriver[] _ringDrivers = new MaterialDriver[0];
        private int[] _phase = new int[0];
        private int[] _index = new int[0];
        private float[] _start = new float[0];
        private float[] _fadeFrom = new float[0];
        private float[] _fadeSeconds = new float[0];
        private float[] _visibility = new float[0];
        private float[] _collapse = new float[0];
        private float[] _flash = new float[0];
        private Color[] _color = new Color[0];
        private bool[] _ringBusy = new bool[0];
        private float[] _ringStart = new float[0];
        private float[] _ringProgress = new float[0];

        private int _stateId;
        private int _collapseId;
        private int _colorId;
        private int _heightId;
        private int _radiusId;
        private int _flashId;
        private int _intensityId;
        private int _progressId;
        private bool _idsReady;
        private int _effectNumber = -1;

        private bool _tuningEnabled = true;
        private float _tuningIntensity = 1f;

        public Lg06_ObjetivoCumplidoViewConfig Config => config;

        /// <summary>Columnas que maneja (hijos del prefab).</summary>
        public int BeaconCount => beacons != null ? beacons.Length : 0;

        /// <summary>Ondas que maneja.</summary>
        public int RingCount => rings != null ? rings.Length : 0;

        public bool TuningEnabled => _tuningEnabled;

        public float TuningIntensity => _tuningIntensity;

        /// <summary>Columnas en uso (apareciendo, activas, colapsando o desvaneciéndose).</summary>
        public int BusyBeacons
        {
            get
            {
                int count = 0;
                for (int i = 0; i < _phase.Length; i++)
                {
                    count += _phase[i] != PhaseFree ? 1 : 0;
                }

                return count;
            }
        }

        /// <summary>Columnas activas (aparecidas o apareciendo, no colapsando).</summary>
        public int ActiveBeacons
        {
            get
            {
                int count = 0;
                for (int i = 0; i < _phase.Length; i++)
                {
                    count += _phase[i] == PhaseAppear ? 1 : 0;
                }

                return count;
            }
        }

        /// <summary>Ondas en uso.</summary>
        public int BusyRings
        {
            get
            {
                int count = 0;
                for (int i = 0; i < _ringBusy.Length; i++)
                {
                    count += _ringBusy[i] ? 1 : 0;
                }

                return count;
            }
        }

        /// <summary>Visibilidad (_Estado) de la columna de ese índice de objetivo; -1 si no hay.</summary>
        public float VisibilityOf(int objectiveIndex)
        {
            int slot = FindSlot(objectiveIndex);
            return slot >= 0 ? _visibility[slot] : -1f;
        }

        /// <summary>Colapso (_Colapso) de la columna de ese índice; -1 si no hay.</summary>
        public float CollapseOf(int objectiveIndex)
        {
            int slot = FindSlot(objectiveIndex);
            return slot >= 0 ? _collapse[slot] : -1f;
        }

        /// <summary>Para los builders y los tests: asigna config y renderers (antes de enlazar).</summary>
        public void Configure(Lg06_ObjetivoCumplidoViewConfig viewConfig, MeshRenderer[] beaconRenderers, MeshRenderer[] ringRenderers)
        {
            config = viewConfig;
            beacons = beaconRenderers ?? new MeshRenderer[0];
            rings = ringRenderers ?? new MeshRenderer[0];
            _idsReady = false;
        }

        /// <summary>Avanza las curvas hasta el reloj del ámbito y escribe las propiedades. Lo llama <c>Update</c>; los tests, directo.</summary>
        public void ApplyNow()
        {
            if (!IsBound || config == null)
            {
                return;
            }

            EnsureIds();
            float now = Context.Clock.Time;
            for (int i = 0; i < _phase.Length; i++)
            {
                StepBeacon(i, now);
            }

            for (int i = 0; i < _ringBusy.Length; i++)
            {
                StepRing(i, now);
            }
        }

        protected override void OnBind()
        {
            if (config == null)
            {
                Context.Log.Error(name + ": Lg06_ObjetivoCumplidoView sin config; la baliza queda apagada.");
            }

            _effectNumber = EffectRoster.TryFind(EffectCode, out EffectRosterEntry entry) ? entry.Number : -1;
            EnsureIds();
            AllocateSlots();
            Listen<ObjectiveBeaconCue>(OnBeacon);
            Listen<EffectTuningCue>(OnTuning);
            HideEverything();
        }

        protected override void OnReset()
        {
            HideEverything();
        }

        protected override void OnUnbind()
        {
            HideEverything();
        }

        private void Update()
        {
            if (!IsBound)
            {
                return;
            }

            ApplyNow();
        }

        // ---------------------------------------------------------------- cues

        private void OnBeacon(in ObjectiveBeaconCue cue)
        {
            if (config == null || _phase.Length == 0)
            {
                return;
            }

            float now = Context.Clock.Time;
            int slot = FindSlot(cue.Index);
            switch (cue.State)
            {
                case ObjectiveState.Active:
                    FadeOtherActives(cue.Index, now);
                    if (slot >= 0 && _phase[slot] == PhaseAppear)
                    {
                        Place(slot, cue.Position, config.ColorOf((int)cue.Kind));
                        return;
                    }

                    if (slot < 0)
                    {
                        slot = TakeSlot();
                    }

                    _index[slot] = cue.Index;
                    Place(slot, cue.Position, config.ColorOf((int)cue.Kind));
                    StartPhase(slot, PhaseAppear, now, _visibility[slot]);
                    return;

                case ObjectiveState.Completed:
                    bool fresh = slot < 0;
                    if (fresh)
                    {
                        slot = TakeSlot();
                        _index[slot] = cue.Index;
                        Place(slot, cue.Position, config.ColorOf((int)cue.Kind));
                    }

                    if (_phase[slot] != PhaseCollapse)
                    {
                        _visibility[slot] = fresh ? 1f : Mathf.Max(_visibility[slot], 0.6f);
                        StartPhase(slot, PhaseCollapse, now, _visibility[slot]);
                    }

                    StartRing(cue.Position, config.ColorOf((int)cue.Kind), now);
                    return;

                case ObjectiveState.Failed:
                    if (slot >= 0 && _phase[slot] != PhaseCollapse)
                    {
                        _color[slot] = config.FailedColor;
                        StartFade(slot, now, config.FailSeconds);
                    }

                    return;

                default:   // Hidden
                    if (slot >= 0 && _phase[slot] == PhaseAppear)
                    {
                        StartFade(slot, now, config.HideSeconds);
                    }

                    return;
            }
        }

        private void OnTuning(in EffectTuningCue cue)
        {
            if (cue.EffectNumber != _effectNumber)
            {
                return;
            }

            _tuningEnabled = cue.Enabled;
            _tuningIntensity = float.IsNaN(cue.Intensity) ? 1f : Mathf.Max(0f, cue.Intensity);
            if (IsBound && config != null)
            {
                ApplyNow();
            }
        }

        // ---------------------------------------------------------------- columnas

        private void StepBeacon(int slot, float now)
        {
            int phase = _phase[slot];
            if (phase == PhaseFree)
            {
                return;
            }

            float elapsed = now - _start[slot];
            _flash[slot] = 0f;
            _collapse[slot] = 0f;
            switch (phase)
            {
                case PhaseAppear:
                    float appear = Lg06_BeaconMath.Appear(elapsed, config.AppearSeconds);
                    _visibility[slot] = Mathf.Lerp(_fadeFrom[slot], 1f, appear);
                    if (config.ActiveDimAfterSeconds > 0f && elapsed > config.ActiveDimAfterSeconds)
                    {
                        float dim = (elapsed - config.ActiveDimAfterSeconds) / Mathf.Max(0.01f, config.ActiveDimFadeSeconds);
                        _visibility[slot] *= Mathf.Lerp(1f, config.ActiveDimLevel, Mathf.Clamp01(dim));
                    }

                    break;

                case PhaseCollapse:
                    float collapse = Lg06_BeaconMath.Collapse(elapsed, config.CollapseSeconds);
                    _collapse[slot] = collapse;
                    _visibility[slot] = _fadeFrom[slot] * Lg06_BeaconMath.CollapseVisibility(collapse, config.CollapseFadePortion);
                    _flash[slot] = Lg06_BeaconMath.Flash(elapsed, config.CollapseSeconds, config.FlashSeconds);
                    if (collapse >= 1f)
                    {
                        Free(slot);
                        return;
                    }

                    break;

                default:   // PhaseFade
                    _visibility[slot] = Lg06_BeaconMath.Fade(elapsed, _fadeSeconds[slot], _fadeFrom[slot]);
                    if (_visibility[slot] <= config.Epsilon)
                    {
                        Free(slot);
                        return;
                    }

                    break;
            }

            WriteBeacon(slot);
        }

        private void WriteBeacon(int slot)
        {
            MeshRenderer renderer = beacons[slot];
            MaterialDriver driver = _beaconDrivers[slot];
            if (renderer == null || driver == null)
            {
                return;
            }

            bool visible = _tuningEnabled && _tuningIntensity > 0f && (_visibility[slot] > config.Epsilon || _flash[slot] > config.Epsilon);
            renderer.enabled = visible;
            if (!visible)
            {
                return;
            }

            driver.SetFloat(_stateId, _visibility[slot]);
            driver.SetFloat(_collapseId, _collapse[slot]);
            driver.SetFloat(_flashId, _flash[slot]);
            driver.SetColor(_colorId, _color[slot]);
            driver.SetFloat(_heightId, config.Height);
            driver.SetFloat(_radiusId, config.Radius);
            driver.SetFloat(_intensityId, _tuningIntensity);
            driver.Apply();
        }

        private void Place(int slot, Vector3 position, Color color)
        {
            _color[slot] = color;
            MeshRenderer renderer = beacons[slot];
            if (renderer == null)
            {
                return;
            }

            renderer.transform.position = position;
            // La malla es unitaria (1 m de alto, radio 0,5) y el shader la estira: los bounds tienen que cubrir la
            // columna entera (con el estiramiento del colapso) para que no la recorte la cámara.
            float diameter = config.Radius * 2.4f;
            float height = config.Height * 1.7f;
            renderer.localBounds = new Bounds(new Vector3(0f, height * 0.5f, 0f), new Vector3(diameter, height, diameter));
        }

        private void StartPhase(int slot, int phase, float now, float from)
        {
            _phase[slot] = phase;
            _start[slot] = now;
            _fadeFrom[slot] = Mathf.Clamp01(from);
        }

        private void StartFade(int slot, float now, float seconds)
        {
            StartPhase(slot, PhaseFade, now, _visibility[slot]);
            _fadeSeconds[slot] = seconds;
        }

        private void FadeOtherActives(int index, float now)
        {
            for (int i = 0; i < _phase.Length; i++)
            {
                if (_phase[i] == PhaseAppear && _index[i] != index)
                {
                    StartFade(i, now, config.HideSeconds);
                }
            }
        }

        private int FindSlot(int index)
        {
            for (int i = 0; i < _phase.Length; i++)
            {
                if (_phase[i] != PhaseFree && _index[i] == index)
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>Una columna libre; si no hay, la que se está desvaneciendo o colapsando desde hace más tiempo.</summary>
        private int TakeSlot()
        {
            int oldest = 0;
            float oldestStart = float.PositiveInfinity;
            for (int i = 0; i < _phase.Length; i++)
            {
                if (_phase[i] == PhaseFree)
                {
                    _visibility[i] = 0f;
                    return i;
                }

                if (_phase[i] != PhaseAppear && _start[i] < oldestStart)
                {
                    oldestStart = _start[i];
                    oldest = i;
                }
            }

            Free(oldest);
            return oldest;
        }

        private void Free(int slot)
        {
            _phase[slot] = PhaseFree;
            _index[slot] = int.MinValue;
            _visibility[slot] = 0f;
            _collapse[slot] = 0f;
            _flash[slot] = 0f;
            if (slot < beacons.Length && beacons[slot] != null)
            {
                beacons[slot].enabled = false;
            }

            if (slot < _beaconDrivers.Length && _beaconDrivers[slot] != null)
            {
                _beaconDrivers[slot].Clear();
            }
        }

        // ---------------------------------------------------------------- ondas

        private void StartRing(Vector3 position, Color color, float now)
        {
            if (_ringBusy.Length == 0)
            {
                return;
            }

            int slot = 0;
            float oldest = float.PositiveInfinity;
            for (int i = 0; i < _ringBusy.Length; i++)
            {
                if (!_ringBusy[i])
                {
                    slot = i;
                    break;
                }

                if (_ringStart[i] < oldest)
                {
                    oldest = _ringStart[i];
                    slot = i;
                }
            }

            _ringBusy[slot] = true;
            _ringStart[slot] = now;
            _ringProgress[slot] = 0f;
            MeshRenderer renderer = rings[slot];
            if (renderer != null)
            {
                renderer.transform.position = position + Vector3.up * 0.03f;
            }

            if (_ringDrivers[slot] != null)
            {
                _ringDrivers[slot].SetColor(_colorId, color);
            }

            StepRing(slot, now);
        }

        private void StepRing(int slot, float now)
        {
            if (!_ringBusy[slot])
            {
                return;
            }

            float progress = Lg06_BeaconMath.RingProgress(now - _ringStart[slot], config.RingSeconds);
            _ringProgress[slot] = progress;
            MeshRenderer renderer = rings[slot];
            MaterialDriver driver = _ringDrivers[slot];
            if (progress >= 1f || renderer == null || driver == null)
            {
                FreeRing(slot);
                return;
            }

            bool visible = _tuningEnabled && _tuningIntensity > 0f;
            renderer.enabled = visible;
            float radius = Lg06_BeaconMath.RingRadius(progress, config.RingStartRadius, config.RingEndRadius);
            renderer.transform.localScale = new Vector3(radius, 1f, radius);
            if (!visible)
            {
                return;
            }

            driver.SetFloat(_progressId, progress);
            driver.SetFloat(_intensityId, _tuningIntensity);
            driver.Apply();
        }

        private void FreeRing(int slot)
        {
            _ringBusy[slot] = false;
            _ringProgress[slot] = 0f;
            if (slot < rings.Length && rings[slot] != null)
            {
                rings[slot].enabled = false;
                rings[slot].transform.localScale = Vector3.one;
            }

            if (slot < _ringDrivers.Length && _ringDrivers[slot] != null)
            {
                _ringDrivers[slot].Clear();
            }
        }

        // ---------------------------------------------------------------- estado

        private void AllocateSlots()
        {
            int count = beacons != null ? beacons.Length : 0;
            if (_phase.Length != count)
            {
                _beaconDrivers = new MaterialDriver[count];
                _phase = new int[count];
                _index = new int[count];
                _start = new float[count];
                _fadeFrom = new float[count];
                _fadeSeconds = new float[count];
                _visibility = new float[count];
                _collapse = new float[count];
                _flash = new float[count];
                _color = new Color[count];
            }

            for (int i = 0; i < count; i++)
            {
                if (_beaconDrivers[i] == null && beacons[i] != null)
                {
                    _beaconDrivers[i] = new MaterialDriver(beacons[i]);
                }
            }

            int ringCount = rings != null ? rings.Length : 0;
            if (_ringBusy.Length != ringCount)
            {
                _ringDrivers = new MaterialDriver[ringCount];
                _ringBusy = new bool[ringCount];
                _ringStart = new float[ringCount];
                _ringProgress = new float[ringCount];
            }

            for (int i = 0; i < ringCount; i++)
            {
                if (_ringDrivers[i] == null && rings[i] != null)
                {
                    _ringDrivers[i] = new MaterialDriver(rings[i]);
                }
            }
        }

        private void HideEverything()
        {
            for (int i = 0; i < _phase.Length; i++)
            {
                Free(i);
            }

            for (int i = 0; i < _ringBusy.Length; i++)
            {
                FreeRing(i);
            }
        }

        private void EnsureIds()
        {
            if (_idsReady || config == null)
            {
                return;
            }

            _stateId = Shader.PropertyToID(config.StateProperty);
            _collapseId = Shader.PropertyToID(config.CollapseProperty);
            _colorId = Shader.PropertyToID(config.ColorProperty);
            _heightId = Shader.PropertyToID(config.HeightProperty);
            _radiusId = Shader.PropertyToID(config.RadiusProperty);
            _flashId = Shader.PropertyToID(config.FlashProperty);
            _intensityId = Shader.PropertyToID(config.IntensityProperty);
            _progressId = Shader.PropertyToID(config.ProgressProperty);
            _idsReady = true;
        }
    }
}
