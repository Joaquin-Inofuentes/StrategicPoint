using UnityEngine;

namespace SP.Efectos
{
    public enum TipoDeRefuerzo { Soldados, Torreta, VehiculoLigero, Blindado }

    // CB-35: humo de senal y entrega en paracaidas. Lo implementa P5.7.
    public sealed class CB35_Refuerzos : EfectoDeCampo
    {
        public override string Codigo => "CB-35";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(300, 8, 200f);

        public static void Entregar(Vector3 punto, TipoDeRefuerzo tipo) => DirectorDeEfectos.Efecto<CB35_Refuerzos>()?.Soltar(punto, tipo);

        void Soltar(Vector3 punto, TipoDeRefuerzo tipo)
        {
        }
    }
}
