using UnityEngine;

namespace SP.Efectos
{
    // CB-23: chorro de llama y parches de fuego. Lo implementa P3.12.
    public sealed class CB23_Lanzallamas : EfectoDeCampo
    {
        public override string Codigo => "CB-23";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(600, 32, 90f);

        // Se llama cada cuadro mientras dura el chorro.
        public static void Emitir(Vector3 origen, Vector3 direccion, float dt) => DirectorDeEfectos.Efecto<CB23_Lanzallamas>()?.Chorro(origen, direccion, dt);

        void Chorro(Vector3 origen, Vector3 direccion, float dt)
        {
        }
    }
}
