namespace SP.Efectos
{
    // CB-29: incendios, columnas y antiaereas en el horizonte. Lo implementa P3.14.
    public sealed class CB29_FrenteLejano : EfectoDeCampo
    {
        public override string Codigo => "CB-29";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(250, 12, 600f);
    }
}
