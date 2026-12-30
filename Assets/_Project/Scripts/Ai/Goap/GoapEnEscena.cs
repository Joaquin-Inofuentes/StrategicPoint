using UnityEngine;
using SP.Combat;

namespace SP.Ai.Goap
{
    // Activacion por modo o escena: pone GOAP a las unidades del bando elegido, incluidas las que aparezcan despues.
    public sealed class GoapEnEscena : MonoBehaviour
    {
        public bool enemigos = true;
        public bool aliados;
        float reloj;

        void Update()
        {
            reloj -= Time.deltaTime;
            if (reloj > 0f) return;
            reloj = 1f;
            if (enemigos) ServicioGoap.ActivarEnEquipo(TeamId.Enemy);
            if (aliados) ServicioGoap.ActivarEnEquipo(TeamId.Player);
        }
    }
}
