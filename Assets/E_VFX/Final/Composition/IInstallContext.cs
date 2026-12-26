// VFXFinal · WP-15 · contrato v1
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Composition
{
    /// <summary>
    /// Lo que recibe un instalador para armar su parte del ámbito (anexo B, 8). Crea modelos y controllers con estos
    /// servicios, los entrega con <see cref="Own"/> (se liberan al cerrar el ámbito, en orden inverso) y, si avanzan en
    /// el tiempo, los agrega con <see cref="AddTickable"/>.
    /// </summary>
    public interface IInstallContext
    {
        IDomainBus Domain { get; }

        ICueBus Cues { get; }

        IClock Clock { get; }

        IScheduler Scheduler { get; }

        IRandom Random { get; }

        ILog Log { get; }

        /// <summary>ISpatialQuery, ISurfaceProbe, IViewerProbe...; lanza <see cref="System.InvalidOperationException"/> si falta.</summary>
        T Port<T>() where T : class;

        /// <summary>Se libera al cerrar el ámbito, en orden inverso al de alta.</summary>
        void Own(System.IDisposable disposable);

        /// <summary>Se llama en cada Tick del ámbito (después del reloj y del planificador), en orden de alta.</summary>
        void AddTickable(ITickable tickable);

        /// <summary>false si esa clave ya estaba marcada: un instalador llamado dos veces no instala dos veces.</summary>
        bool TryMarkInstalled(string key);
    }
}
