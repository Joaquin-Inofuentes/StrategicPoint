namespace SP.Efectos
{
    // CB-18: trazo desviado y chispa de los impactos rasantes. Lo implementa P3.7.
    public sealed class CB18_Rebotes : EfectoDeCampo
    {
        public override string Codigo => "CB-18";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(150, 32, 70f);
    }
}
