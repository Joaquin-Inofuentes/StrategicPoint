namespace SP.Efectos
{
    // CB-09: gotas de una unidad herida que se mueve. Lo implementa P2.7.
    public sealed class CB09_RastroDeSangre : EfectoDeCampo
    {
        public override string Codigo => "CB-09";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(0, 300, 45f);
    }
}
