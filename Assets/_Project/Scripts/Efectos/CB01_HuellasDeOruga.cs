namespace SP.Efectos
{
    // CB-01: cintas de huella de los vehiculos de orugas (7.B). El mecanismo esta en CintaDeSuelo.cs.
    public sealed class CB01_HuellasDeOruga : EfectoDeCinta
    {
        public override string Codigo => "CB-01";
        // Junto con CB-02 (1200) forman el tope global de 6000 segmentos.
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(0, CintaDeSuelo.TopeGlobal - CintaDeSuelo.TopeDeRodadas, 90f);
        protected override bool DeOrugas => true;
    }
}
