// VFXFinal · WP-25 · contrato v2-SP
namespace DaVinci.VFXFinal.Bridge.Levels
{
    /// <summary>Un criterio de nivel (N0..N6). Informativo = se informa sin hacer fallar el check.</summary>
    public readonly struct LevelCheckResult
    {
        public readonly string Id;
        public readonly bool Ok;
        public readonly string Detail;
        public readonly bool Informative;

        public LevelCheckResult(string id, bool ok, string detail, bool informative)
        {
            Id = id;
            Ok = ok;
            Detail = detail ?? string.Empty;
            Informative = informative;
        }

        /// <summary>true si el criterio hace fallar el check.</summary>
        public bool Fails => !Ok && !Informative;
    }
}
