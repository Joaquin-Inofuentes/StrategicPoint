using UnityEngine;

namespace SP.Efectos
{
    // CB-25: bengala en paracaidas que ilumina. Lo implementa P3.12.
    public sealed class CB25_Bengala : EfectoDeCampo
    {
        public override string Codigo => "CB-25";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(200, 4, 200f);

        public static void Lanzar(Vector3 punto) => DirectorDeEfectos.Efecto<CB25_Bengala>()?.Soltar(punto);

        void Soltar(Vector3 punto)
        {
        }
    }
}
