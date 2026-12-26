namespace SP.Efectos
{
    // CB-19: polvo en el cubierto y medidor de supresion. Lo implementa P3.7.
    public sealed class CB19_Supresion : EfectoDeCampo
    {
        public override string Codigo => "CB-19";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(200, 24, 60f);
    }
}
