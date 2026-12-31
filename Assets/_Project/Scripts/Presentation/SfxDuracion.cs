using UnityEngine;

namespace SP.Presentation
{
    // En WebGL los clips cargan de forma asincrona: hasta que terminan, clip.length da 0 y Unity avisa en la consola. Nadie fuera
    // de aca lee la duracion de un clip (prueba F4-H-SINCARGAR).
    public static class SfxDuracion
    {
        public static bool Cargado(AudioClip c) => c != null && c.loadState == AudioDataLoadState.Loaded;

        // La duracion del clip, o 'sinCargar' si todavia no esta (y lo manda cargar).
        public static float De(AudioClip c, float sinCargar)
        {
            if (c == null) return 0f;
            if (c.loadState == AudioDataLoadState.Unloaded) c.LoadAudioData();
            return Cargado(c) ? c.length : sinCargar;
        }
    }
}
