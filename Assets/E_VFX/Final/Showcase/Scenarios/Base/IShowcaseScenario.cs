// VFXFinal · WP-18 · contrato v1
namespace DaVinci.VFXFinal.Showcase
{
    /// <summary>
    /// El mock del juego de una estación: publica en el <c>IDomainBus</c> del ámbito los mismos comandos que en
    /// Fase 2 publicarán los adaptadores. Dura exactamente <see cref="IScenarioContext.LoopSeconds"/>; el loop lo
    /// maneja <see cref="StationRoot"/>: Begin al empezar cada vuelta (con un contexto nuevo), Tick por cuadro, End al
    /// terminar la vuelta. Sólo publica comandos de dominio (nunca cues).
    /// </summary>
    public interface IShowcaseScenario
    {
        /// <summary>Registra entidades y agenda la línea de tiempo.</summary>
        void Begin(IScenarioContext context);

        /// <param name="loopTime">Segundos desde el inicio de la vuelta (0..LoopSeconds).</param>
        /// <param name="deltaTime">Avance de este paso.</param>
        void Tick(float loopTime, float deltaTime);

        /// <summary>Tecla E o clic: repite la acción principal fuera de la línea de tiempo.</summary>
        void TriggerInteraction();

        void End();
    }
}
