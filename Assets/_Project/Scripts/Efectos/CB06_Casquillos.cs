namespace SP.Efectos
{
    // CB-06: casquillos con rebote y monton bajo las ametralladoras. Lo implementa P2.7.
    public sealed class CB06_Casquillos : EfectoDeCampo
    {
        public override string Codigo => "CB-06";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(0, 300, 35f);
    }
}
