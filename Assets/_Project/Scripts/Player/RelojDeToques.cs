using UnityEngine;

namespace SP.Player
{
    // Con que reloj se mide un toque corto o una tecla mantenida. El grabador de video usa el del juego: cada cuadro le lleva medio segundo real.
    public static class RelojDeToques
    {
        public static bool DelJuego;
        public static float Ahora => DelJuego ? Time.time : Time.unscaledTime;
    }
}
