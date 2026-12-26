namespace SP.Efectos
{
    // CB-07: goteo y charco de combustible inflamable. Lo implementa P2.14.
    public sealed class CB07_Aceite : EfectoDeCampo
    {
        public override string Codigo => "CB-07";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(0, 120, 60f);
    }
}
