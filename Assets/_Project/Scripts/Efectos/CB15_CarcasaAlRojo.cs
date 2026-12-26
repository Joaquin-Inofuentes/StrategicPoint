namespace SP.Efectos
{
    // CB-15: brillo, brasas y columna de humo de los restos. Lo implementa P2.8.
    public sealed class CB15_CarcasaAlRojo : EfectoDeCampo
    {
        public override string Codigo => "CB-15";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(250, 8, 150f);
    }
}
