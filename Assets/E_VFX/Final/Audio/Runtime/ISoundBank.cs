// VFXFinal · WP-15 · contrato v2-SP
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Audio
{
    /// <summary>
    /// Banco de sonidos que consulta <see cref="AudioService"/>. Lo implementa <see cref="SoundBankAsset"/>; los tests
    /// usan uno en memoria. Consultar no debe asignar memoria.
    /// </summary>
    public interface ISoundBank
    {
        /// <summary>Voces propias simultáneas como máximo, sumando todos los sonidos (anexo E SP, 4.4, punto 4).</summary>
        int MaxTotalVoices { get; }

        /// <summary>Bucles propios simultáneos como máximo.</summary>
        int MaxLoops { get; }

        /// <summary>Busca la regla de ese sonido.</summary>
        bool TryGet(SoundId id, out SoundRule rule);
    }
}
