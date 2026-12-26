// VFXFinal · WP-14 · contrato v1
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.View
{
    /// <summary>
    /// Todo lo que una vista recibe de su ámbito al enlazarse (anexo B, 7.1). Lo arma el composition root (o
    /// <c>TestScope</c> en los tests) y lo reparte <see cref="ViewScope.Bind"/>. Ninguna vista busca nada por fuera
    /// de esto.
    /// </summary>
    public readonly struct ViewContext
    {
        /// <summary>Bus de cues del ámbito: la vista escucha acá con <c>Listen</c>.</summary>
        public readonly ICueBus Cues;

        /// <summary>Reloj del ámbito (se puede pausar por estación). Las vistas no leen <c>UnityEngine.Time</c>.</summary>
        public readonly IClock Clock;

        /// <summary>Pools de vistas del ámbito (la clave es el prefab).</summary>
        public readonly IViewPools Pools;

        /// <summary>Cámaras del ámbito (lista viva: puede cambiar sin reconstruir).</summary>
        public readonly IViewCameras Cameras;

        /// <summary>Registro local para que una vista de conjunto conozca a las de objeto sin búsquedas globales.</summary>
        public readonly IViewRegistry Registry;

        /// <summary>Azar determinista para variaciones visuales (semilla del ámbito).</summary>
        public readonly IRandom Random;

        /// <summary>Registro del ámbito.</summary>
        public readonly ILog Log;

        public ViewContext(ICueBus cues, IClock clock, IViewPools pools, IViewCameras cameras, IViewRegistry registry, IRandom random, ILog log)
        {
            Cues = cues;
            Clock = clock;
            Pools = pools;
            Cameras = cameras;
            Registry = registry;
            Random = random;
            Log = log;
        }

        /// <summary>true si tiene al menos bus de cues, reloj y log (lo mínimo para enlazar una vista).</summary>
        public bool IsValid => Cues != null && Clock != null && Log != null;
    }
}
