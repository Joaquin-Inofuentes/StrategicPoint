namespace SP.Efectos
{
    // CB-17: rebufo, estela en espiral y brillo del motor. Lo implementa P3.7.
    public sealed class CB17_EstelaDeCohete : EfectoDeCampo
    {
        public override string Codigo => "CB-17";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(400, 12, 150f);
    }
}
