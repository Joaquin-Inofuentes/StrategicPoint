namespace SP.Efectos
{
    // CB-32: linternas, laser y faros. Lo implementa P4.8.
    public sealed class CB32_LucesTacticas : EfectoDeCampo
    {
        public override string Codigo => "CB-32";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(100, 24, 90f);
    }
}
