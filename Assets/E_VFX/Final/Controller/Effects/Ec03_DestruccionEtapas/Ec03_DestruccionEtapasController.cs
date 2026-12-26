// VFXFinal · A4 · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Controller.Effects
{
    /// <summary>Ajustes del controller de destrucción por etapas (EC-03). Valores iniciales con <see cref="CreateDefault"/>.</summary>
    [Serializable]
    public struct Ec03_DestruccionEtapasControllerSettings
    {
        [Tooltip("Si está prendido, sólo los destruibles de este material tienen etapas de destrucción (el vidrio de la ventana tiene su propio efecto).")]
        public bool FilterByMaterial;

        [Tooltip("Material de los destruibles con etapas (con FilterByMaterial).")]
        public SurfaceKind Material;

        [Tooltip("Fuerza (0..1) de la sacudida de cámara del colapso.")]
        [Range(0f, 1f)]
        public float CollapseShakeStrength;

        [Tooltip("Duración (s) de la sacudida de cámara del colapso.")]
        [Min(0f)]
        public float CollapseShakeSeconds;

        [Tooltip("Volumen (0..1) del sonido del colapso.")]
        [Range(0f, 1f)]
        public float CollapseVolume;

        [Tooltip("Cantidad de etapas que se asume si llega una destrucción sin registro previo.")]
        [Min(2)]
        public int FallbackStageCount;

        public static Ec03_DestruccionEtapasControllerSettings CreateDefault()
        {
            return new Ec03_DestruccionEtapasControllerSettings
            {
                FilterByMaterial = true,
                Material = SurfaceKind.Concrete,
                CollapseShakeStrength = 0.7f,
                CollapseShakeSeconds = 0.8f,
                CollapseVolume = 1f,
                FallbackStageCount = 4,
            };
        }

        /// <summary>Copia con los ceros (o NaN) reemplazados por los valores por defecto (el filtro y el material se respetan).</summary>
        public Ec03_DestruccionEtapasControllerSettings Resolved()
        {
            Ec03_DestruccionEtapasControllerSettings d = CreateDefault();
            Ec03_DestruccionEtapasControllerSettings s = this;
            if (!(s.CollapseShakeStrength > 0f)) { s.CollapseShakeStrength = d.CollapseShakeStrength; }
            if (!(s.CollapseShakeSeconds > 0f)) { s.CollapseShakeSeconds = d.CollapseShakeSeconds; }
            if (!(s.CollapseVolume > 0f)) { s.CollapseVolume = d.CollapseVolume; }
            if (s.FallbackStageCount < 2) { s.FallbackStageCount = d.FallbackStageCount; }
            return s;
        }
    }

    /// <summary>
    /// EC-03: destrucción por etapas.
    /// <list type="bullet">
    /// <item><see cref="DestructibleStageChanged"/> que sube de etapa (salvo la última) → <see cref="DestructionStageCue"/>
    /// con el punto, la dirección y la causa del golpe. Nunca retrocede ni repite una etapa.</item>
    /// <item><see cref="DestructibleDestroyed"/> → <see cref="DestructionStageCue"/> de la última etapa (colapso) +
    /// <see cref="SoundCue"/> (<see cref="SoundId.Collapse"/>) + <see cref="CameraShakeCue"/>.</item>
    /// <item><see cref="DestructibleRegistered"/> guarda la cantidad de etapas y vuelve la entidad a intacto (el loop
    /// registra otra vez).</item>
    /// </list>
    /// Con <c>FilterByMaterial</c>, los destruibles de otro material se ignoran.
    /// </summary>
    public sealed class Ec03_DestruccionEtapasController : ControllerBase
    {
        private readonly Ec03_DestruccionEtapasControllerSettings _settings;
        private readonly Dictionary<EntityId, Tracked> _tracked = new Dictionary<EntityId, Tracked>();

        public Ec03_DestruccionEtapasController(IDomainBus domain, ICueBus cues, IClock clock, ILog log,
            Ec03_DestruccionEtapasControllerSettings settings)
            : base(domain, cues, clock, log)
        {
            _settings = settings.Resolved();
            On<DestructibleRegistered>(OnRegistered);
            On<DestructibleStageChanged>(OnStageChanged);
            On<DestructibleDestroyed>(OnDestroyed);
        }

        public Ec03_DestruccionEtapasControllerSettings Settings => _settings;

        /// <summary>Última etapa publicada para esa entidad (0 si no hay).</summary>
        public int LastStageOf(EntityId id)
        {
            return _tracked.TryGetValue(id, out Tracked t) ? t.Stage : 0;
        }

        private bool Accepts(SurfaceKind material)
        {
            return !_settings.FilterByMaterial || material == _settings.Material;
        }

        private void OnRegistered(in DestructibleRegistered fact)
        {
            if (fact.Id.IsNone || !Accepts(fact.Material))
            {
                return;
            }

            _tracked[fact.Id] = new Tracked(Mathf.Max(2, fact.StageCount), 0, false);
        }

        private void OnStageChanged(in DestructibleStageChanged fact)
        {
            if (fact.Id.IsNone || !Accepts(fact.Material))
            {
                return;
            }

            Tracked tracked = Get(fact.Id, fact.StageCount);
            if (tracked.Destroyed || fact.Stage <= tracked.Stage)
            {
                return;   // nunca retrocede ni repite
            }

            if (fact.Stage >= tracked.StageCount - 1)
            {
                return;   // el colapso lo da DestructibleDestroyed (con sonido y sacudida)
            }

            _tracked[fact.Id] = new Tracked(tracked.StageCount, fact.Stage, false);
            Cues.Publish(new DestructionStageCue(fact.Id, fact.Stage, tracked.StageCount, fact.Point, Normalized(fact.Direction), fact.Cause));
        }

        private void OnDestroyed(in DestructibleDestroyed fact)
        {
            if (fact.Id.IsNone || !Accepts(fact.Material))
            {
                return;
            }

            Tracked tracked = Get(fact.Id, 0);
            if (tracked.Destroyed)
            {
                return;
            }

            int last = tracked.StageCount - 1;
            _tracked[fact.Id] = new Tracked(tracked.StageCount, last, true);
            Cues.Publish(new DestructionStageCue(fact.Id, last, tracked.StageCount, fact.Position, Vector3.up, fact.Cause));
            Cues.Publish(new SoundCue(SoundId.Collapse, fact.Position, _settings.CollapseVolume, 1f));
            Cues.Publish(new CameraShakeCue(fact.Position, _settings.CollapseShakeStrength, _settings.CollapseShakeSeconds));
        }

        private Tracked Get(EntityId id, int stageCount)
        {
            if (_tracked.TryGetValue(id, out Tracked tracked))
            {
                return tracked;
            }

            return new Tracked(stageCount >= 2 ? stageCount : _settings.FallbackStageCount, 0, false);
        }

        private static Vector3 Normalized(Vector3 direction)
        {
            return direction.sqrMagnitude > 1e-8f ? direction.normalized : Vector3.up;
        }

        private readonly struct Tracked
        {
            public readonly int StageCount;
            public readonly int Stage;
            public readonly bool Destroyed;

            public Tracked(int stageCount, int stage, bool destroyed)
            {
                StageCount = stageCount;
                Stage = stage;
                Destroyed = destroyed;
            }
        }
    }
}
