namespace SP.Efectos
{
    // CB-13: placas, arcos y llamas segun la vida del vehiculo. Lo implementa P2.8.
    public sealed class CB13_DanoDeVehiculo : EfectoDeCampo
    {
        public override string Codigo => "CB-13";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(400, 32, 90f);
    }
}
