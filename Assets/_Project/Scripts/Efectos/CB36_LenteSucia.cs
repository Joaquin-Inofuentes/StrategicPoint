namespace SP.Efectos
{
    // CB-36: gotas, barro y polvo sobre la pantalla. Lo implementa P4.8.
    public sealed class CB36_LenteSucia : EfectoDeCampo
    {
        public override string Codigo => "CB-36";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(0, 24, 30f);
    }
}
