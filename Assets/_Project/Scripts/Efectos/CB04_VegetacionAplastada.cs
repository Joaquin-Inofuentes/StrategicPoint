namespace SP.Efectos
{
    // CB-04: sellos y rafaga de hojas al pasar un vehiculo. Lo implementa P2.6.
    public sealed class CB04_VegetacionAplastada : EfectoDeCampo
    {
        public override string Codigo => "CB-04";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(200, 200, 60f);
    }
}
