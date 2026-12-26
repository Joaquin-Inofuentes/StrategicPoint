using UnityEngine;

namespace SP.Efectos
{
    public enum TipoDeOrden { Mover, Atacar, Defender, Capturar }

    // CB-33: anillos, flechas y linea de ruta de las ordenes. Lo implementa P5.7.
    public sealed class CB33_Marcadores : EfectoDeCampo
    {
        public override string Codigo => "CB-33";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(0, 48, 150f);

        public static void Orden(TipoDeOrden tipo, Vector3 punto) => DirectorDeEfectos.Efecto<CB33_Marcadores>()?.Marcar(tipo, punto);

        void Marcar(TipoDeOrden tipo, Vector3 punto)
        {
        }
    }
}
