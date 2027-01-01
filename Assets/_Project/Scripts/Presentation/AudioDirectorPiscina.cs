using UnityEngine;
using static SP.Presentation.AudioDirector;

namespace SP.Presentation
{
    // El pool fijo de voces (item 189): armado, cosecha, silencio y conteo.
    internal sealed class AudioDirectorPiscina : AudioDirectorContexto
    {
        const string Voice3DPrefix = "Voice_";
        const string Voice2DPrefix = "UiVoice_";

        internal AudioDirectorPiscina(AudioDirector m, AudioDirectorEstado e) : base(m, e) { }

        // Idempotente: busca cada hijo por nombre antes de crearlo, asi
        // llamarlo diez veces deja exactamente 24 + 6 hijos. Es publico para
        // que el constructor de escena pueda forzar el armado en Edit mode,
        // donde OnEnable no corre (esta clase no es [ExecuteAlways]).
        internal void EnsureVoices()
        {
            // Camino rapido: esto se llama en CADA sonido reproducido. El
            // flag es un campo privado, o sea que vuelve a false solo tras
            // un domain reload -- justo cuando hay que rearmar. Igual se
            // revisa la ultima fuente por si alguien destruyo un hijo.
            if (poolReady && sources3D != null && sources3D.Length == Voice3DBudget
                && sources3D[Voice3DBudget - 1] != null) return;
            poolReady = false;

            voices3D = EnsureStates(voices3D, Voice3DBudget);
            voices2D = EnsureStates(voices2D, Voice2DBudget);
            if (sources3D == null || sources3D.Length != Voice3DBudget) sources3D = new AudioSource[Voice3DBudget];
            if (filters3D == null || filters3D.Length != Voice3DBudget) filters3D = new AudioLowPassFilter[Voice3DBudget];
            if (sources2D == null || sources2D.Length != Voice2DBudget) sources2D = new AudioSource[Voice2DBudget];

            for (int i = 0; i < Voice3DBudget; i++)
            {
                if (sources3D[i] != null && filters3D[i] != null) continue;

                var tf = EnsureChild(Voice3DPrefix + i);
                var src = tf.GetComponent<AudioSource>();
                if (src == null) src = tf.gameObject.AddComponent<AudioSource>();

                src.playOnAwake = false;
                src.loop = false;
                // Item 193: panorama real. Sin spatialBlend en 1 el sonido
                // sale centrado y no se puede saber de donde te disparan,
                // que es la mitad de la informacion de un tiroteo.
                src.spatialBlend = 1f;
                // Item 187: la curva la aplica el motor, no nosotros.
                src.rolloffMode = AudioRolloffMode.Linear;
                src.minDistance = MinDistance;
                src.maxDistance = MaxDistance;
                // Doppler en cero: desafina el clip segun la velocidad
                // relativa y nos pisaria el pitch del item 191, que es
                // justamente el que queremos controlar nosotros.
                src.dopplerLevel = 0f;

                // El filtro tiene que vivir en el MISMO GameObject que el
                // AudioSource: los filtros de audio de Unity procesan la
                // cadena de su propio objeto.
                var lp = tf.GetComponent<AudioLowPassFilter>();
                if (lp == null) lp = tf.gameObject.AddComponent<AudioLowPassFilter>();
                lp.cutoffFrequency = CutoffNear;

                sources3D[i] = src;
                filters3D[i] = lp;
            }

            for (int i = 0; i < Voice2DBudget; i++)
            {
                if (sources2D[i] != null) continue;

                var tf = EnsureChild(Voice2DPrefix + i);
                var src = tf.GetComponent<AudioSource>();
                if (src == null) src = tf.gameObject.AddComponent<AudioSource>();

                src.playOnAwake = false;
                src.loop = false;
                src.ignoreListenerPause = true;   // los clics de menu suenan aunque el juego este en pausa
                // Interfaz: 2D puro y SIN filtro. Un clic de menu que se
                // escucha mas opaco porque el jugador camino diez metros
                // seria un error, no un efecto.
                src.spatialBlend = 0f;
                src.dopplerLevel = 0f;

                sources2D[i] = src;
            }

            poolReady = true;
        }

        static VoiceState[] EnsureStates(VoiceState[] existing, int count)
        {
            if (existing != null && existing.Length == count) return existing;
            var states = new VoiceState[count];
            // default(VoiceState).Free es FALSE: sin este bucle un array
            // recien creado se leeria como "24 voces ocupadas" y
            // ActiveVoiceCount mentiria desde el primer frame.
            for (int i = 0; i < count; i++) states[i].Free = true;
            return states;
        }

        Transform EnsureChild(string childName)
        {
            var tf = transform.Find(childName);
            if (tf != null) return tf;
            var go = new GameObject(childName);
            go.transform.SetParent(transform, false);
            return go.transform;
        }

        internal static void ReapExpired(VoiceState[] voices, float now)
        {
            if (voices == null) return;
            for (int i = 0; i < voices.Length; i++)
            {
                if (voices[i].Free || !IsIdle(voices[i], now)) continue;
                voices[i].Free = true;
                voices[i].Audibility = 0f;
            }
        }

        internal void StopAllVoices()
        {
            SilenceAll(sources3D, voices3D);
            SilenceAll(sources2D, voices2D);
        }

        internal static void SilenceAll(AudioSource[] sources, VoiceState[] voices)
        {
            if (sources == null) return;
            for (int i = 0; i < sources.Length; i++)
            {
                if (sources[i] != null) sources[i].Stop();
                if (voices != null && i < voices.Length)
                {
                    voices[i].Free = true;
                    voices[i].Audibility = 0f;
                    voices[i].ExpiresAt = 0f;
                }
            }
        }

        internal static int CountIdle(VoiceState[] voices, int budget, float now)
        {
            // Pool todavia sin armar (Edit mode, o antes del primer
            // OnEnable): estan todas libres. Devolver cero haria que
            // ActiveVoiceCount informara 30 voces sonando sin que exista una
            // sola fuente.
            if (voices == null) return budget;
            int n = 0;
            // Una voz vencida cuenta como libre aunque Update todavia no la
            // haya cosechado, o el conteo dependeria del orden de ejecucion.
            for (int i = 0; i < voices.Length; i++)
                if (IsIdle(voices[i], now)) n++;
            return n;
        }
    }
}
