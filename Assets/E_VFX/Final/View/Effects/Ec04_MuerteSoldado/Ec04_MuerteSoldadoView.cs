// VFXFinal · A2 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// EC-04: la pose del soldado durante su muerte. Vista dirigida (<see cref="ITargetedView"/>): cada objetivo es la raíz
    /// de un maniquí de la forja con <see cref="EntityLink"/>. Con <see cref="SoldierPoseCue"/>:
    /// <list type="bullet">
    /// <item>Hit: pulso corto de la pose de golpe + inclinación hacia donde empuja el disparo; Alive: vuelve al reposo.</item>
    /// <item>Falling: se desploma (t², pivote en los pies) hacia la dirección horizontal del disparo mientras pasa a la pose
    /// de caído, en la duración del estado.</item>
    /// <item>Dead / Dissolving / Gone: tendido, con un rebote corto al tocar el piso. Si la causa es fuego, sube
    /// <c>_Quemado</c> (material SH-EL-03) en <c>BurnSeconds</c>.</item>
    /// </list>
    /// Las demás capas (sangre, charco, disolución, salpicadura, contorno) son las vistas de los atómicos, por prefab.
    /// </summary>
    public sealed class Ec04_MuerteSoldadoView : CueViewBehaviour, ITargetedView
    {
        private static readonly int QuemadoId = Shader.PropertyToID("_Quemado");

        [SerializeField] private Ec04_MuerteSoldadoViewConfig config;

        [Tooltip("Raíces de los maniquíes (EntityLink en la raíz o en un padre).")]
        [SerializeField] private List<GameObject> targets = new List<GameObject>();

        [Tooltip("Articulaciones resueltas al enlazar (para inspección).")]
        [SerializeField] private List<MannequinRig> rigs = new List<MannequinRig>();

        private readonly List<Target> _targets = new List<Target>();

        /// <summary>Configuración asignada.</summary>
        public Ec04_MuerteSoldadoViewConfig Config => config;

        /// <summary>Objetivos serializados.</summary>
        public IReadOnlyList<GameObject> Targets => targets;

        /// <summary>Para builders y tests.</summary>
        public void Configure(Ec04_MuerteSoldadoViewConfig viewConfig)
        {
            config = viewConfig;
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

        /// <summary>Estado de pose del objetivo <paramref name="index"/> (para tests); Gone si no existe.</summary>
        public SoldierState StateOf(int index)
        {
            return index >= 0 && index < _targets.Count ? _targets[index].State : SoldierState.Gone;
        }

        /// <summary>Ángulo de vuelco actual del objetivo <paramref name="index"/> (para tests).</summary>
        public float TiltOf(int index)
        {
            return index >= 0 && index < _targets.Count ? _targets[index].Tilt : 0f;
        }

        /// <summary>Rig del objetivo <paramref name="index"/> (para tests).</summary>
        public MannequinRig RigOf(int index)
        {
            return index >= 0 && index < _targets.Count ? _targets[index].Rig : null;
        }

        protected override void OnBind()
        {
            _targets.Clear();
            rigs.Clear();
            for (int i = 0; i < targets.Count; i++)
            {
                if (targets[i] == null)
                {
                    continue;
                }

                var target = new Target(targets[i]);
                if (!target.Rig.IsComplete)
                {
                    Context.Log.Warn(name + ": " + targets[i].name + " no tiene las 10 articulaciones del maniquí (" + target.Rig.FoundJoints
                        + "); se vuelca entero sin pose.");
                }

                _targets.Add(target);
                rigs.Add(target.Rig);
            }

            if (config == null)
            {
                Context.Log.Warn(name + ": Ec04_MuerteSoldadoView sin config; usa las poses por defecto.");
            }

            Listen<SoldierPoseCue>(OnPose);
        }

        protected override void OnReset()
        {
            for (int i = 0; i < _targets.Count; i++)
            {
                _targets[i].Reset();
            }
        }

        protected override void OnUnbind()
        {
            for (int i = 0; i < _targets.Count; i++)
            {
                _targets[i].Reset();
            }

            _targets.Clear();
        }

        private void OnPose(in SoldierPoseCue cue)
        {
            float now = Context.Clock.Time;
            for (int i = 0; i < _targets.Count; i++)
            {
                Target target = _targets[i];
                if (target.Link != null && target.Link.Matches(cue.Target))
                {
                    target.Enter(cue.State, now, cue.DurationSeconds, cue.Direction, cue.Cause);
                    target.Tick(now, Poses, BurnSeconds);
                }
            }
        }

        private void Update()
        {
            if (!IsBound)
            {
                return;
            }

            float now = Context.Clock.Time;
            for (int i = 0; i < _targets.Count; i++)
            {
                _targets[i].Tick(now, Poses, BurnSeconds);
            }
        }

        private Ec04_SoldierPoseSet Poses => config != null && config.Poses != null ? config.Poses : _defaultPoses;

        private float BurnSeconds => config != null ? config.BurnSeconds : 1.5f;

        private readonly Ec04_SoldierPoseSet _defaultPoses = Ec04_SoldierPoseSet.CreateDefault();

        /// <summary>Un soldado: rig, renderers (para Quemado) y el estado de pose en curso.</summary>
        private sealed class Target
        {
            public readonly EntityLink Link;
            public readonly MannequinRig Rig = new MannequinRig();
            private readonly MaterialDriver[] _drivers;
            private float _enteredAt;
            private float _duration;
            private float _hitAt = float.NegativeInfinity;
            private float _landedAt;
            private float _burnStartedAt;
            private Vector3 _axis;
            private Vector3 _hitPush;
            private bool _burning;
            private bool _active;
            private float _lastBurn;

            public Target(GameObject root)
            {
                Link = root.GetComponent<EntityLink>();
                if (Link == null)
                {
                    Link = root.GetComponentInParent<EntityLink>();
                }

                Rig.Resolve(root);
                Rig.CaptureRest();
                Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
                _drivers = new MaterialDriver[renderers.Length];
                for (int i = 0; i < renderers.Length; i++)
                {
                    _drivers[i] = new MaterialDriver(renderers[i]);
                }
            }

            public SoldierState State { get; private set; } = SoldierState.Alive;

            public float Tilt { get; private set; }

            public void Enter(SoldierState state, float now, float duration, Vector3 direction, DamageKind cause)
            {
                Vector3 facing = Rig.RestFacing;
                switch (state)
                {
                    case SoldierState.Hit:
                        _hitAt = now;
                        _hitPush = new Vector3(direction.x, 0f, direction.z);
                        if (State == SoldierState.Alive || State == SoldierState.Hit)
                        {
                            State = SoldierState.Hit;
                        }

                        break;
                    case SoldierState.Alive:
                        if (State == SoldierState.Hit)
                        {
                            State = SoldierState.Alive;
                        }

                        break;
                    case SoldierState.Falling:
                        State = SoldierState.Falling;
                        _enteredAt = now;
                        _duration = duration;
                        _axis = Ec04_PoseMath.FallAxis(direction, facing);
                        _hitAt = now;
                        _hitPush = new Vector3(direction.x, 0f, direction.z);
                        if (cause == DamageKind.Fire && !_burning)
                        {
                            _burning = true;
                            _burnStartedAt = now;
                        }

                        break;
                    case SoldierState.Dead:
                    case SoldierState.Dissolving:
                    case SoldierState.Gone:
                        if (State != SoldierState.Dead && State != SoldierState.Dissolving && State != SoldierState.Gone)
                        {
                            _landedAt = now;
                            if (_axis.sqrMagnitude < 1e-6f)
                            {
                                _axis = Ec04_PoseMath.FallAxis(direction, facing);
                            }
                        }

                        State = state;
                        break;
                }

                _active = true;
            }

            public void Tick(float now, Ec04_SoldierPoseSet poses, float burnSeconds)
            {
                if (!_active)
                {
                    return;
                }

                float tilt;
                float lift;
                Ec04_JointPose pose;
                float pulse = Ec04_PoseMath.HitPulse01(now - _hitAt, poses.HitSeconds);
                switch (State)
                {
                    case SoldierState.Falling:
                    {
                        float f = Ec04_PoseMath.Fall01(now - _enteredAt, _duration);
                        tilt = poses.FallDegrees * f;
                        lift = poses.LyingLift * f;
                        pose = Ec04_JointPose.Lerp(Ec04_JointPose.Lerp(default, poses.Golpe, pulse), poses.Caido, f);
                        break;
                    }

                    case SoldierState.Dead:
                    case SoldierState.Dissolving:
                    case SoldierState.Gone:
                        tilt = poses.FallDegrees - Ec04_PoseMath.BounceDegrees(now - _landedAt, poses.BounceSeconds, poses.BounceDegrees);
                        lift = poses.LyingLift;
                        pose = poses.Caido;
                        break;
                    default:
                    {
                        // Alive / Hit: pulso del golpe + inclinación hacia donde empuja (eje perpendicular al empuje).
                        Vector3 axis = _hitPush.sqrMagnitude > 1e-6f ? Vector3.Cross(Vector3.up, _hitPush.normalized) : Vector3.zero;
                        tilt = poses.HitLeanDegrees * pulse;
                        lift = 0f;
                        pose = Ec04_JointPose.Lerp(default, poses.Golpe, pulse);
                        Rig.Apply(pose, axis, tilt, lift);
                        Tilt = tilt;
                        if (pulse <= 0f && State == SoldierState.Alive)
                        {
                            Rig.Restore();
                            _active = _burning;
                        }

                        TickBurn(now, burnSeconds);
                        return;
                    }
                }

                Rig.Apply(pose, _axis, tilt, lift);
                Tilt = tilt;
                TickBurn(now, burnSeconds);
            }

            public void Reset()
            {
                State = SoldierState.Alive;
                Tilt = 0f;
                _active = false;
                _burning = false;
                _lastBurn = 0f;
                _hitAt = float.NegativeInfinity;
                _axis = Vector3.zero;
                _hitPush = Vector3.zero;
                Rig.Restore();
                for (int i = 0; i < _drivers.Length; i++)
                {
                    _drivers[i].Clear();
                }
            }

            private void TickBurn(float now, float burnSeconds)
            {
                if (!_burning || _lastBurn >= 1f)
                {
                    return;
                }

                float burn = burnSeconds > 0f ? Mathf.Clamp01((now - _burnStartedAt) / burnSeconds) : 1f;
                if (burn - _lastBurn < 0.01f && burn < 1f)
                {
                    return;
                }

                _lastBurn = burn;
                for (int i = 0; i < _drivers.Length; i++)
                {
                    _drivers[i].SetFloat(QuemadoId, burn);
                    _drivers[i].Apply();
                }
            }
        }
    }
}
