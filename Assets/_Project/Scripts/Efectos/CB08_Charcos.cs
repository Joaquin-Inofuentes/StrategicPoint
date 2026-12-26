namespace SP.Efectos
{
    // CB-08: charcos con ondas, salpicadura y reflejo. Lo implementa P2.14.
    public sealed class CB08_Charcos : EfectoDeCampo
    {
        public override string Codigo => "CB-08";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(120, 40, 60f);
    }
}
