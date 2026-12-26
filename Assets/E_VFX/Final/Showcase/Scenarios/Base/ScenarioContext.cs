// VFXFinal · WP-18 · contrato v1
using System;
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Showcase
{
    /// <summary>Implementación inmutable de <see cref="IScenarioContext"/>. La arma <see cref="StationRoot"/> en cada vuelta.</summary>
    public sealed class ScenarioContext : IScenarioContext
    {
        public ScenarioContext(IDomainBus domain, IClock clock, IScheduler scheduler, IRandom random,
            IStationAnchors anchors, IMockWorld world, float loopSeconds)
        {
            Domain = domain ?? throw new ArgumentNullException(nameof(domain));
            Clock = clock ?? throw new ArgumentNullException(nameof(clock));
            Scheduler = scheduler ?? throw new ArgumentNullException(nameof(scheduler));
            Random = random ?? throw new ArgumentNullException(nameof(random));
            Anchors = anchors;
            World = world;
            if (!(loopSeconds > 0f) || float.IsInfinity(loopSeconds))
            {
                throw new ArgumentOutOfRangeException(nameof(loopSeconds), loopSeconds, "La duración del loop tiene que ser finita y mayor que 0.");
            }

            LoopSeconds = loopSeconds;
        }

        public IDomainBus Domain { get; }

        public IClock Clock { get; }

        public IScheduler Scheduler { get; }

        public IRandom Random { get; }

        public IStationAnchors Anchors { get; }

        public IMockWorld World { get; }

        public float LoopSeconds { get; }
    }
}
