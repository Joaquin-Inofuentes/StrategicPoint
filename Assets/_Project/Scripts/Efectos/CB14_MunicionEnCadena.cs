namespace SP.Efectos
{
    // CB-14: estallidos secundarios tras destruirse un vehiculo. Lo implementa P2.8.
    public sealed class CB14_MunicionEnCadena : EfectoDeCampo
    {
        public override string Codigo => "CB-14";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(300, 8, 120f);
    }
}
