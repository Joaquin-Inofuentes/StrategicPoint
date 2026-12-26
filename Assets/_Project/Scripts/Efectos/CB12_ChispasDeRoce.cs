namespace SP.Efectos
{
    // CB-12: chispas al raspar muros o girar en asfalto. Lo implementa P2.9.
    public sealed class CB12_ChispasDeRoce : EfectoDeCampo
    {
        public override string Codigo => "CB-12";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(200, 12, 60f);
    }
}
