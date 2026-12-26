using SP.Combat;
using UnityEngine;

namespace SP.Efectos
{
    // CB-34: tela ondeante, anillo del dueno y columna de luz. Lo implementa P5.7.
    public sealed class CB34_Bandera : EfectoDeCampo
    {
        public override string Codigo => "CB-34";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(100, 8, 300f);

        public static void Crear(Transform mastil, int id) => DirectorDeEfectos.Efecto<CB34_Bandera>()?.Izar(mastil, id);

        // dueno null = neutral; progreso de captura 0..1.
        public static void Estado(int id, TeamId? dueno, float progreso) => DirectorDeEfectos.Efecto<CB34_Bandera>()?.Actualizar(id, dueno, progreso);

        void Izar(Transform mastil, int id)
        {
        }

        void Actualizar(int id, TeamId? dueno, float progreso)
        {
        }
    }
}
