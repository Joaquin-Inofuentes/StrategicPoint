// VFXFinal · WP-14 · contrato v2-SP
namespace DaVinci.VFXFinal.Settings
{
    /// <summary>Efectos que "reducir destellos" limita (anexo E SP, 3.2): racha, misión cumplida, victoria y shock.</summary>
    public static class EffectFlash
    {
        public static bool IsFlashing(string effectCode)
        {
            return effectCode == "LG-04" || effectCode == "LG-08" || effectCode == "LG-10" || effectCode == "PP-01";
        }
    }
}
