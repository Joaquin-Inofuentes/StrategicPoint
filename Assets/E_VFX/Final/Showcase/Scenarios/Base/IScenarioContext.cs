// VFXFinal · WP-18 · contrato v1
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Showcase
{
    /// <summary>Lo que un escenario puede usar: el ámbito de UNA vuelta del loop (se crea uno nuevo por vuelta).</summary>
    public interface IScenarioContext
    {
        /// <summary>Bus de dominio del ámbito: acá se publican los comandos.</summary>
        IDomainBus Domain { get; }

        /// <summary>Reloj del ámbito (arranca en 0 en cada vuelta).</summary>
        IClock Clock { get; }

        IScheduler Scheduler { get; }

        /// <summary>Azar determinista del ámbito (misma semilla en cada vuelta: el loop se repite igual).</summary>
        IRandom Random { get; }

        /// <summary>Anclas de la estación (posiciones de mundo).</summary>
        IStationAnchors Anchors { get; }

        /// <summary>Mundo simulado: entidades, suelo y superficies.</summary>
        IMockWorld World { get; }

        float LoopSeconds { get; }
    }
}
