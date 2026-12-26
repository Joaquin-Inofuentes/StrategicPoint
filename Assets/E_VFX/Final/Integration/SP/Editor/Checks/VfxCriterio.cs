// VFXFinal · WP-18 · contrato v2-SP
namespace DaVinci.VFXFinal.Integration.SP.Checks
{
    /// <summary>
    /// Un criterio medido por un check: identificador corto (C1, L2, H3...), si se cumplió, el detalle con los números
    /// y si es sólo informativo (un informativo que no se cumple no hace fallar el check).
    /// </summary>
    public sealed class VfxCriterio
    {
        public VfxCriterio(string id, bool ok, string detalle, bool informativo = false)
        {
            Id = id;
            Ok = ok;
            Detalle = detalle ?? string.Empty;
            Informativo = informativo;
        }

        public string Id { get; }

        public bool Ok { get; }

        public string Detalle { get; }

        public bool Informativo { get; }

        /// <summary>true si hace fallar el check.</summary>
        public bool Falla => !Ok && !Informativo;

        public override string ToString() => Id + (Ok ? " ok" : Informativo ? " (info)" : " FALLA") + ": " + Detalle;
    }
}
