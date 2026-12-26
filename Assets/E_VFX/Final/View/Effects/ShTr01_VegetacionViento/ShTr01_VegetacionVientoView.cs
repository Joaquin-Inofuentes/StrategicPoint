// VFXFinal · A3 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// SH-TR-01 · Vegetación con viento. Vista de conjunto sobre una lista de matas (objetivos de
    /// <see cref="ITargetedView"/>: cada objetivo es el GameObject de una planta, con su <see cref="EntityLink"/> y sus
    /// renderers con el material <c>SH-TR-01_*</c>).
    /// <list type="bullet">
    /// <item><see cref="WindCue"/>: en modo <c>PerRenderer</c> escribe <c>_VFX_VientoDireccion</c>, <c>_VFX_VientoFuerza</c> y
    /// <c>_VFX_VientoRafaga</c> por MaterialPropertyBlock, suavizados; en modo <c>Global</c> no los toca (los pone
    /// <see cref="WindGlobalsView"/>).</item>
    /// <item><see cref="FoliageImpulseCue"/>: onda de explosión: <c>_VFX_ImpulsoOrigen</c> (xyz, w = fuerza) y
    /// <c>_VFX_ImpulsoTiempo</c> (edad de la onda en segundos del reloj del ámbito; el shader no usa su propio _Time
    /// porque el reloj de la estación se pausa y reinicia).</item>
    /// <item>Caminante opcional (<c>pusher</c>): <c>_VFX_Empujador</c> = (posición, radio).</item>
    /// <item><see cref="FoliageBurnCue"/> dirigido: <c>_Quemado</c> en los renderers del objetivo cuyo EntityLink coincide.</item>
    /// </list>
    /// Neutro (sin cues o tras ResetCue): viento 0, sin onda, sin empujador fuera del recorrido, quemado 0.
    /// </summary>
    public sealed class ShTr01_VegetacionVientoView : CueViewBehaviour, ITargetedView
    {
        private static readonly int PusherId = Shader.PropertyToID("_VFX_Empujador");
        private static readonly int ImpulseOriginId = Shader.PropertyToID("_VFX_ImpulsoOrigen");
        private static readonly int ImpulseTimeId = Shader.PropertyToID("_VFX_ImpulsoTiempo");
        private static readonly int BurnId = Shader.PropertyToID("_Quemado");
        private static readonly int WaveSpeedId = Shader.PropertyToID("_VelocidadOnda");
        private static readonly int WaveDecayId = Shader.PropertyToID("_DecaimientoOnda");
        private static readonly int WaveWidthId = Shader.PropertyToID("_AnchoOnda");
        private static readonly int WaveAmplitudeId = Shader.PropertyToID("_AmplitudOnda");

        [SerializeField] private ShTr01_VegetacionVientoViewConfig config = null;
        [Tooltip("Plantas de la estación (GameObject con EntityLink y renderers de vegetación).")]
        [SerializeField] private List<GameObject> targets = new List<GameObject>();
        [Tooltip("Caminante opcional que aparta la vegetación (null = sin empujador).")]
        [SerializeField] private Transform pusher = null;

        private readonly List<Plant> _plants = new List<Plant>();
        private readonly List<Renderer> _scratch = new List<Renderer>();

        private Vector3 _windDirection;
        private float _windStrength;
        private float _windGust;
        private Vector3 _windDirectionGoal;
        private float _windStrengthGoal;
        private float _windGustGoal;

        private bool _hasImpulse;
        private Vector3 _impulseOrigin;
        private float _impulseRadius;
        private float _impulseStrength;
        private float _impulseStart;

        private bool _forceWrite;
        private Frame _written;

        /// <summary>Config asignada (para tests y builders).</summary>
        public ShTr01_VegetacionVientoViewConfig Config => config;

        /// <summary>Cantidad de plantas enlazadas (objetivos con al menos un renderer).</summary>
        public int PlantCount => _plants.Count;

        /// <summary>Fuerza de viento dibujada ahora (suavizada).</summary>
        public float CurrentWindStrength => _windStrength;

        /// <summary>Quemado dibujado ahora para un objetivo (-1 si no es una de sus plantas).</summary>
        public float BurnOf(EntityId id)
        {
            for (int i = 0; i < _plants.Count; i++)
            {
                if (_plants[i].Link != null && _plants[i].Link.Matches(id))
                {
                    return _plants[i].Burn;
                }
            }

            return -1f;
        }

        /// <summary>Para builders: config y caminante (opcional).</summary>
        public void Configure(ShTr01_VegetacionVientoViewConfig viewConfig, Transform pusherTransform)
        {
            config = viewConfig;
            pusher = pusherTransform;
        }

        public void AddTarget(GameObject target)
        {
            if (target != null && !targets.Contains(target))
            {
                targets.Add(target);
            }
        }

        public void ClearTargets()
        {
            targets.Clear();
        }

        protected override void OnBind()
        {
            if (config == null)
            {
                Context.Log.Error(name + ": ShTr01_VegetacionVientoView sin config.");
            }

            CollectPlants();
            Listen<WindCue>(OnWind);
            Listen<FoliageImpulseCue>(OnImpulse);
            Listen<FoliageBurnCue>(OnBurn);
            OnReset();
        }

        protected override void OnReset()
        {
            _windDirection = Vector3.zero;
            _windStrength = 0f;
            _windGust = 0f;
            _windDirectionGoal = Vector3.zero;
            _windStrengthGoal = 0f;
            _windGustGoal = 0f;
            _hasImpulse = false;
            for (int i = 0; i < _plants.Count; i++)
            {
                _plants[i].Burn = 0f;
                _plants[i].BurnGoal = 0f;
                _plants[i].ClearDrivers();
            }

            // Neutro = sin MaterialPropertyBlock (los valores del material y globals en cero). Lo próximo que difiera del
            // estado neutro (un WindCue, el caminante, una onda) vuelve a escribir.
            _written = default(Frame);
            _forceWrite = false;
            ApplyFrame();
        }

        protected override void OnUnbind()
        {
            for (int i = 0; i < _plants.Count; i++)
            {
                _plants[i].ClearDrivers();
            }

            _plants.Clear();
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

        /// <summary>Avanza el suavizado (lo llama Update con el delta del reloj del ámbito; público para tests).</summary>
        public void Advance(float deltaTime)
        {
            if (!IsBound || config == null || !(deltaTime > 0f))
            {
                return;
            }

            float kWind = 1f - Mathf.Exp(-deltaTime / config.WindSmoothSeconds);
            _windStrength += (_windStrengthGoal - _windStrength) * kWind;
            _windGust += (_windGustGoal - _windGust) * kWind;
            Vector3 mixed = Vector3.Lerp(_windDirection, _windDirectionGoal, kWind);
            _windDirection = mixed.sqrMagnitude > 1e-8f ? mixed.normalized : _windDirectionGoal;

            float kBurn = 1f - Mathf.Exp(-deltaTime / config.BurnSmoothSeconds);
            for (int i = 0; i < _plants.Count; i++)
            {
                Plant plant = _plants[i];
                plant.Burn += (plant.BurnGoal - plant.Burn) * kBurn;
                if (Mathf.Abs(plant.BurnGoal - plant.Burn) < 1e-4f)
                {
                    plant.Burn = plant.BurnGoal;
                }
            }
        }

        /// <summary>Escribe los renderers con el estado actual si algo cambió (lo llama Update; público para tests).</summary>
        public void ApplyFrame()
        {
            if (!IsBound || config == null)
            {
                return;
            }

            Frame frame = CurrentFrame();
            bool shared = _forceWrite || !frame.SameAs(in _written, config.MinWriteStep);
            bool global = config.WindScope == ShTr01_VegetacionVientoViewConfig.WindMode.Global;
            for (int i = 0; i < _plants.Count; i++)
            {
                Plant plant = _plants[i];
                bool burnChanged = _forceWrite || Mathf.Abs(plant.Burn - plant.WrittenBurn) >= config.MinWriteStep
                    || (plant.Burn != plant.WrittenBurn && (plant.Burn == 0f || plant.Burn == 1f));
                if (!shared && !burnChanged)
                {
                    continue;
                }

                for (int d = 0; d < plant.Drivers.Count; d++)
                {
                    MaterialDriver driver = plant.Drivers[d];
                    if (!global)
                    {
                        driver.SetVector(WindGlobalsView.DirectionId, new Vector4(frame.WindDirection.x, frame.WindDirection.y, frame.WindDirection.z, 0f));
                        driver.SetFloat(WindGlobalsView.StrengthId, frame.WindStrength);
                        driver.SetFloat(WindGlobalsView.GustId, frame.WindGust);
                    }

                    driver.SetVector(PusherId, frame.Pusher);
                    driver.SetVector(ImpulseOriginId, frame.ImpulseOrigin);
                    driver.SetFloat(ImpulseTimeId, frame.ImpulseAge);
                    driver.SetFloat(WaveSpeedId, config.ImpulseSpeed);
                    driver.SetFloat(WaveDecayId, config.ImpulseDecaySeconds);
                    driver.SetFloat(WaveWidthId, config.ImpulseRingWidth);
                    driver.SetFloat(WaveAmplitudeId, config.ImpulseAmplitude);
                    driver.SetFloat(BurnId, plant.Burn);
                    driver.Apply();
                }

                plant.WrittenBurn = plant.Burn;
            }

            _written = frame;
            _forceWrite = false;
        }

        private Frame CurrentFrame()
        {
            var frame = new Frame
            {
                WindDirection = _windDirection,
                WindStrength = Mathf.Clamp01(_windStrength),
                WindGust = Mathf.Clamp01(_windGust),
            };

            if (pusher != null && pusher.gameObject.activeInHierarchy)
            {
                Vector3 p = pusher.position;
                frame.Pusher = new Vector4(p.x, p.y, p.z, config.PusherRadius);
            }

            if (_hasImpulse)
            {
                float age = Mathf.Max(0f, Context.Clock.Time - _impulseStart);
                float front = age * config.ImpulseSpeed;
                float fadeWidth = Mathf.Max(0.01f, _impulseRadius * config.ImpulseFadeFraction);
                float reach = Mathf.Clamp01((_impulseRadius - front) / fadeWidth);
                float strength = _impulseStrength * reach;
                if (reach <= 0f)
                {
                    _hasImpulse = false;   // la onda pasó el radio del cue: deja de escribirse
                    strength = 0f;
                }

                frame.ImpulseOrigin = new Vector4(_impulseOrigin.x, _impulseOrigin.y, _impulseOrigin.z, strength);
                frame.ImpulseAge = age;
            }

            return frame;
        }

        private void OnWind(in WindCue cue)
        {
            Vector3 direction = cue.Direction.sqrMagnitude > 1e-8f ? cue.Direction.normalized : Vector3.zero;
            _windDirectionGoal = direction;
            _windStrengthGoal = Mathf.Clamp01(cue.Strength01);
            _windGustGoal = Mathf.Clamp01(cue.Gust01);
            if (_windDirection.sqrMagnitude < 1e-8f)
            {
                _windDirection = direction;   // primera dirección: sin girar desde cero
            }
        }

        private void OnImpulse(in FoliageImpulseCue cue)
        {
            if (!(cue.Radius > 0f) || !(cue.Strength01 > 0f))
            {
                return;
            }

            _hasImpulse = true;
            _impulseOrigin = cue.Position;
            _impulseRadius = cue.Radius;
            _impulseStrength = Mathf.Clamp01(cue.Strength01);
            _impulseStart = Context.Clock.Time;
        }

        private void OnBurn(in FoliageBurnCue cue)
        {
            for (int i = 0; i < _plants.Count; i++)
            {
                Plant plant = _plants[i];
                if (plant.Link != null && plant.Link.Matches(cue.Target))
                {
                    plant.BurnGoal = Mathf.Clamp01(cue.Burn01);
                }
            }
        }

        private void CollectPlants()
        {
            _plants.Clear();
            var seen = new HashSet<Renderer>();
            for (int i = 0; i < targets.Count; i++)
            {
                GameObject target = targets[i];
                if (target == null)
                {
                    continue;
                }

                var plant = new Plant(target.GetComponent<EntityLink>());
                _scratch.Clear();
                target.GetComponentsInChildren(true, _scratch);
                for (int r = 0; r < _scratch.Count; r++)
                {
                    if (_scratch[r] != null && seen.Add(_scratch[r]))
                    {
                        plant.Drivers.Add(new MaterialDriver(_scratch[r]));
                    }
                }

                if (plant.Drivers.Count > 0)
                {
                    _plants.Add(plant);
                }
            }

            _scratch.Clear();
        }

        private sealed class Plant
        {
            public readonly EntityLink Link;
            public readonly List<MaterialDriver> Drivers = new List<MaterialDriver>();
            public float Burn;
            public float BurnGoal;
            public float WrittenBurn;

            public Plant(EntityLink link)
            {
                Link = link;
            }

            public void ClearDrivers()
            {
                for (int i = 0; i < Drivers.Count; i++)
                {
                    Drivers[i].Clear();
                }

                WrittenBurn = 0f;
            }
        }

        private struct Frame
        {
            public Vector3 WindDirection;
            public float WindStrength;
            public float WindGust;
            public Vector4 Pusher;
            public Vector4 ImpulseOrigin;
            public float ImpulseAge;

            public bool SameAs(in Frame other, float epsilon)
            {
                return Mathf.Abs(WindStrength - other.WindStrength) < epsilon
                    && Mathf.Abs(WindGust - other.WindGust) < epsilon
                    && (WindDirection - other.WindDirection).sqrMagnitude < epsilon * epsilon
                    && (Pusher - other.Pusher).sqrMagnitude < epsilon * epsilon
                    && (ImpulseOrigin - other.ImpulseOrigin).sqrMagnitude < epsilon * epsilon
                    && Mathf.Abs(ImpulseAge - other.ImpulseAge) < epsilon;
            }
        }
    }
}
