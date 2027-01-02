using UnityEngine;
using static SP.Presentation.AudioDirector;

namespace SP.Presentation
{
    // Nivelacion de picos: cuanto se recorta cada clip segun su sonoridad.
    internal static class AudioDirectorNivel
    {
        static readonly System.Collections.Generic.Dictionary<AudioClip, float> recortes = new System.Collections.Generic.Dictionary<AudioClip, float>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ReiniciarRecortes() { recortes.Clear(); }

        // Funcion pura (se prueba sin audio): cuanto hay que multiplicar el volumen de un clip de esa sonoridad.
        internal static float RecorteParaRms(float rmsDb)
        {
            if (float.IsNaN(rmsDb) || rmsDb <= RmsReferenciaDb) return 1f;
            return Mathf.Clamp(Mathf.Pow(10f, (RmsReferenciaDb - rmsDb) / 20f), RecorteMinimo, 1f);
        }

        // De un clip que queda comprimido en memoria no se pueden leer muestras: GetData tira un error de consola en cada intento.
        internal static bool SePuedeLeer(AudioClip clip) => clip != null && clip.loadType == AudioClipLoadType.DecompressOnLoad;

        internal static float RecorteDe(AudioClip clip)
        {
            if (clip == null) return 1f;
            if (recortes.TryGetValue(clip, out var r)) return r;
            r = 1f;
            try
            {
                if (clip.loadState != AudioDataLoadState.Loaded) { if (clip.loadState == AudioDataLoadState.Unloaded) clip.LoadAudioData(); return 1f; }
                // Un clip largo (musica, ambiente) no pasa por aca: se mide como mucho 6 s, de sobra para un disparo o un rotor.
                int n = Mathf.Min(clip.samples, clip.frequency * 6);
                // Un clip de Resources con preload apagado llega 'Unloaded': GetData no puede leerlo todavia. Se lo manda cargar y NO se
                // cachea el 1 provisorio (se mide en la proxima reproduccion); cachearlo lo dejaria sin nivelar para siempre.
                if (clip.loadState == AudioDataLoadState.Unloaded) { clip.LoadAudioData(); return 1f; }
                if (clip.loadState == AudioDataLoadState.Loading) return 1f;
                if (n > 0 && SePuedeLeer(clip) && clip.loadState == AudioDataLoadState.Loaded)
                {
                    var datos = new float[clip.samples * clip.channels];
                    if (!LecturaDeMuestras.Leer(clip, datos)) return 1f;   // todavia no sirve: se mide en la proxima
                    {
                        int total = n * clip.channels; double suma = 0;
                        for (int i = 0; i < total; i++) suma += datos[i] * datos[i];
                        double rms = System.Math.Sqrt(suma / total);
                        r = RecorteParaRms(20f * Mathf.Log10((float)System.Math.Max(rms, 1e-9)));
                    }
                }
            }
            catch (System.Exception) { r = 1f; }
            recortes[clip] = r;
            return r;
        }
    }
}
