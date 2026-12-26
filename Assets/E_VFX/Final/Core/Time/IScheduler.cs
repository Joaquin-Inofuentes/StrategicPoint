// VFXFinal · WP-10 · contrato v1
namespace DaVinci.VFXFinal.Core
{
    /// <summary>Llamada agendada. <see cref="Cancel"/> es idempotente.</summary>
    public interface IScheduledCall
    {
        /// <summary>
        /// true mientras falte ejecutarla. Una llamada de <see cref="IScheduler.After"/> deja de estar pendiente
        /// justo antes de ejecutarse; una de <see cref="IScheduler.Every"/> sigue pendiente hasta que se cancela.
        /// </summary>
        bool IsPending { get; }

        void Cancel();
    }

    /// <summary>
    /// Planificador del ámbito, sobre su <see cref="IClock"/>. Las acciones se ejecutan dentro de
    /// <see cref="ITickable.Tick"/>, nunca desde otro hilo ni por fuera del cuadro.
    /// </summary>
    public interface IScheduler
    {
        /// <summary>Ejecuta <paramref name="action"/> una vez, dentro de <paramref name="seconds"/> segundos (negativo = 0).</summary>
        IScheduledCall After(float seconds, System.Action action);

        /// <summary>Ejecuta <paramref name="action"/> cada <paramref name="intervalSeconds"/> segundos (mayor que 0); la primera vez, al cumplirse el primer intervalo.</summary>
        IScheduledCall Every(float intervalSeconds, System.Action action);

        /// <summary>Cancela todo lo pendiente.</summary>
        void CancelAll();
    }
}
