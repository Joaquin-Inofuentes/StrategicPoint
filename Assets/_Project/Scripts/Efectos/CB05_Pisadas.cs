namespace SP.Efectos
{
    // CB-05: pisadas alternadas sobre barro, polvo o sangre. Lo implementa P2.7.
    public sealed class CB05_Pisadas : EfectoDeCampo
    {
        public override string Codigo => "CB-05";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(0, 400, 45f);
    }
}
