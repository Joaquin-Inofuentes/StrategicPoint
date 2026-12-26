// VFXFinal · WP-12 · contrato v2-SP
namespace DaVinci.VFXFinal.Bridge
{
    /// <summary>Qué hizo ExplosionDeduper con un aviso.</summary>
    public enum ExplosionReportOutcome
    {
        /// <summary>Explosión nueva: sale en el próximo Flush.</summary>
        Added = 0,

        /// <summary>Otro aviso de una explosión de este cuadro: se unió (la del mejor aviso manda).</summary>
        Merged = 1,

        /// <summary>Aviso tardío de una explosión ya publicada: se descarta.</summary>
        Late = 2,
    }
}
