using UnityEngine;
using static SP.Presentation.AudioDirector;

namespace SP.Presentation
{
    // Reloj propio de las voces (mundo e interfaz).
    internal static class AudioDirectorReloj
    {
        // NO es Time.time (la pausa y la camara lenta paran o estiran timeScale y el audio no lo sigue) ni unscaledTime a secas:
        // en la grabacion cuadro a cuadro el juego corre mas lento que el reloj real y el audio avanza captureDeltaTime por cuadro.
        // Las voces 3D se frenan con AudioListener.pause; las 2D (ignoreListenerPause) siguen.
        internal static float relojDeMundo, relojDeInterfaz;
        internal static int cuadroDelReloj = -1;

        internal static void AvanzarReloj()
        {
            if (cuadroDelReloj == Time.frameCount) return;
            cuadroDelReloj = Time.frameCount;
            float dt = Time.captureFramerate > 0 ? Time.captureDeltaTime : Time.unscaledDeltaTime;
            relojDeInterfaz += dt;
            if (!AudioListener.pause) relojDeMundo += dt;
        }

        internal static float Now { get { AvanzarReloj(); return relojDeMundo; } }
        internal static float NowUi { get { AvanzarReloj(); return relojDeInterfaz; } }
    }
}
