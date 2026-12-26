namespace SP.Efectos
{
    // CB-03: terrones, polvo y salpicaduras segun superficie y velocidad. Lo implementa P2.6.
    public sealed class CB03_BarroDeRodadura : EfectoDeCampo
    {
        public override string Codigo => "CB-03";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(600, 24, 70f);
    }
}
