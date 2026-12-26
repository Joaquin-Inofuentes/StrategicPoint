namespace SP.Efectos
{
    // CB-26: cono de luz con motas de polvo. Lo implementa P3.13.
    public sealed class CB26_Reflectores : EfectoDeCampo
    {
        public override string Codigo => "CB-26";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(200, 16, 120f);
    }
}
