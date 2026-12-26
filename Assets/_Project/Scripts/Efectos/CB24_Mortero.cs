using UnityEngine;

namespace SP.Efectos
{
    // CB-24: silbido, anillo de aviso, columna de tierra y escombros. Lo implementa P3.12.
    public sealed class CB24_Mortero : EfectoDeCampo
    {
        public override string Codigo => "CB-24";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(500, 8, 150f);

        // Aviso previo al impacto (silbido y anillo en el suelo).
        public static void Anunciar(Vector3 punto, float segundos) => DirectorDeEfectos.Efecto<CB24_Mortero>()?.Aviso(punto, segundos);
        public static void Impactar(Vector3 punto) => DirectorDeEfectos.Efecto<CB24_Mortero>()?.Impacto(punto);

        void Aviso(Vector3 punto, float segundos)
        {
        }

        void Impacto(Vector3 punto)
        {
        }
    }
}
