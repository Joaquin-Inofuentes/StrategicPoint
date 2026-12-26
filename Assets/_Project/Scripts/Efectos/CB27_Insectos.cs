namespace SP.Efectos
{
    // CB-27: polillas en lamparas y luciernagas en el bosque. Lo implementa P3.13.
    public sealed class CB27_Insectos : EfectoDeCampo
    {
        public override string Codigo => "CB-27";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(150, 16, 35f);
    }
}
