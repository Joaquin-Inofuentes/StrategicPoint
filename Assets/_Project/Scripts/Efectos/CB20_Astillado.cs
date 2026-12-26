namespace SP.Efectos
{
    // CB-20: astillas, chorro de arena y agujeros al impactar. Lo implementa P3.8.
    public sealed class CB20_Astillado : EfectoDeCampo
    {
        public override string Codigo => "CB-20";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(300, 32, 60f);
    }
}
