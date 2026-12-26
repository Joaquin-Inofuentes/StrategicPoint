namespace SP.Efectos
{
    // CB-02: rodadas finas y derrapes de los vehiculos de ruedas. Lo implementa P2.5.
    public sealed class CB02_Rodadas : EfectoDeCampo
    {
        public override string Codigo => "CB-02";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(0, 2000, 90f);
    }
}
