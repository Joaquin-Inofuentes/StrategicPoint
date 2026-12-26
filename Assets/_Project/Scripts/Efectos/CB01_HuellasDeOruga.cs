namespace SP.Efectos
{
    // CB-01: cintas de huella de los vehiculos de orugas (7.B). Lo implementa P2.5.
    public sealed class CB01_HuellasDeOruga : EfectoDeCampo
    {
        public override string Codigo => "CB-01";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(0, 6000, 90f);
    }
}
