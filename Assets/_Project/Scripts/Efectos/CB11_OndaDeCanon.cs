namespace SP.Efectos
{
    // CB-11: anillo de polvo y humo en la boca al disparar el canon. Lo implementa P2.9.
    public sealed class CB11_OndaDeCanon : EfectoDeCampo
    {
        public override string Codigo => "CB-11";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(300, 8, 90f);
    }
}
