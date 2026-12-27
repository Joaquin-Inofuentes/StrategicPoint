using UnityEngine;

namespace SP.Core
{
    // Unico punto de runtime que escribe Time.timeScale (pausa, camara lenta, cinematicas, modo dios). En una sesion de red no hace nada:
    // una maquina no puede frenar el reloj de las demas (PLAN_FASE_ZOMBIS 5.1).
    public static class RelojDeJuego
    {
        public static bool PedirEscala(float escala)
        {
            if (SP.Red.Sesion.EnRed) return false;
            Time.timeScale = escala;
            return true;
        }
    }
}
