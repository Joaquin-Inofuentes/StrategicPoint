namespace SP.Efectos
{
    // CB-21: trazos radiales, anillo de polvo y terrones. Lo implementa P3.8.
    public sealed class CB21_Metralla : EfectoDeCampo
    {
        public override string Codigo => "CB-21";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(300, 8, 80f);
    }
}
