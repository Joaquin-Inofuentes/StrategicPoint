namespace SP.Efectos
{
    // CB-28: rafagas con hojas, papeles y arena. Lo implementa P3.13.
    public sealed class CB28_Viento : EfectoDeCampo
    {
        public override string Codigo => "CB-28";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(350, 4, 60f);
    }
}
