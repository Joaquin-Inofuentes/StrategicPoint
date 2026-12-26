namespace SP.Efectos
{
    // CB-30: relampagos, lluvia racheada y goteo. Lo implementa P3.14.
    public sealed class CB30_Tormenta : EfectoDeCampo
    {
        public override string Codigo => "CB-30";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(900, 4, 80f);
    }
}
