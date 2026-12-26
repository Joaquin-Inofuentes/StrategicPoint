namespace SP.Efectos
{
    // CB-16: anillo de polvo y hojas bajo el helicoptero. Lo implementa P2.15.
    public sealed class CB16_LavadoDeRotor : EfectoDeCampo
    {
        public override string Codigo => "CB-16";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(500, 4, 100f);
    }
}
