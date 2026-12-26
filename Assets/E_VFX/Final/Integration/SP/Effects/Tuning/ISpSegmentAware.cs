// VFXFinal · WP-25 · contrato v2-SP
using DaVinci.VFXFinal.Bridge.Levels;

namespace DaVinci.VFXFinal.Integration.SP.Effects
{
    /// <summary>Parte que reacciona al cambio de tramo con el perfil del tramo nuevo.</summary>
    public interface ISpSegmentAware
    {
        void OnSegmentChanged(SegmentMask segment, in TramoProfile profile);
    }
}
