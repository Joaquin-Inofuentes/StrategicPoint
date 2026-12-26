// VFXFinal · WP-29 · contrato v2-SP
namespace DaVinci.VFXFinal.Settings.Performance
{
    /// <summary>
    /// Un criterio del presupuesto con su número: identificador corto (P1, P2, G1, Q1...), si se cumplió, el detalle y si
    /// es sólo informativo (no hace fallar). Mismo formato que <c>VfxCriterio</c> de WP-18, para que el check lo copie.
    /// </summary>
    public sealed class BudgetCheck
    {
        public BudgetCheck(string id, bool ok, string detail, bool informative = false)
        {
            Id = id ?? string.Empty;
            Ok = ok;
            Detail = detail ?? string.Empty;
            Informative = informative;
        }

        public string Id { get; }

        public bool Ok { get; }

        public string Detail { get; }

        public bool Informative { get; }

        /// <summary>true si hace fallar.</summary>
        public bool Fails => !Ok && !Informative;

        public override string ToString() => Id + (Ok ? " ok" : Informative ? " (info)" : " FALLA") + ": " + Detail;
    }
}
