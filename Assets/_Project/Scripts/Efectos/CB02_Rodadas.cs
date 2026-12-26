namespace SP.Efectos
{
    // CB-02: rodadas finas y derrapes de los vehiculos de ruedas. El mecanismo esta en CintaDeSuelo.cs.
    public sealed class CB02_Rodadas : EfectoDeCinta
    {
        public override string Codigo => "CB-02";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(0, CintaDeSuelo.TopeDeRodadas, 90f);
        protected override bool DeOrugas => false;
    }
}
