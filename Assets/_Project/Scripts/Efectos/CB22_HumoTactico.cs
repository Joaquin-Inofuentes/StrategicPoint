using UnityEngine;

namespace SP.Efectos
{
    // CB-22: volumen de humo que bloquea la vision. Lo implementa P3.8.
    public sealed class CB22_HumoTactico : EfectoDeCampo
    {
        public override string Codigo => "CB-22";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(600, 8, 120f);

        // Grupo FUEGO Y HUMO. Volumen de 'radio' metros que dura 'segundos'.
        public static void Lanzar(Vector3 punto, float radio, float segundos) => DirectorDeEfectos.Efecto<CB22_HumoTactico>()?.Soltar(punto, radio, segundos);

        void Soltar(Vector3 punto, float radio, float segundos)
        {
        }
    }
}
