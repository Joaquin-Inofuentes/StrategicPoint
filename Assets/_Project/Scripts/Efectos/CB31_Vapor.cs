namespace SP.Efectos
{
    // CB-31: vapor, antorcha de gas y cables con chispas. Lo implementa P4.8.
    public sealed class CB31_Vapor : EfectoDeCampo
    {
        public override string Codigo => "CB-31";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(400, 24, 70f);
    }
}
