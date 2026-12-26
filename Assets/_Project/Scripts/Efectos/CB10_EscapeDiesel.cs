namespace SP.Efectos
{
    // CB-10: humo de escape al acelerar y en ralenti. Lo implementa P2.9.
    public sealed class CB10_EscapeDiesel : EfectoDeCampo
    {
        public override string Codigo => "CB-10";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(300, 12, 70f);
    }
}
