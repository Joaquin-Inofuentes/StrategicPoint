// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Cues.Ports
{
    /// <summary>
    /// Por dónde suena un clip (anexo E SP, 4.1). El servicio de audio (assembly Audio) decide qué suena; el sumidero,
    /// por dónde. En el juego lo implementa <c>Integration/SP/Audio/SpAudioSink</c> con los métodos estáticos de
    /// <c>AudioDirector</c> (canales, volúmenes, voces y perfil espacial del juego; los bucles con fuentes propias que
    /// siguen la ganancia del canal). En el showcase, un pool propio. Nunca crea un <c>AudioMixer</c>.
    /// </summary>
    public interface IAudioSink
    {
        /// <summary>
        /// Un sonido puntual. <paramref name="priority01"/>: 1 = no se puede robar la voz. false si no sonó (sin voces
        /// libres o canal en cero).
        /// </summary>
        bool PlayOneShot(AudioClip clip, Vector3 position, AudioChannel channel, AudioSpatial spatial, float volume01,
            float pitch, float priority01);

        /// <summary>Arranca el bucle de clave <paramref name="key"/>, o lo actualiza si ya suena.</summary>
        void SetLoop(int key, AudioClip clip, Vector3 position, AudioChannel channel, float volume01);

        /// <summary>Corta el bucle de clave <paramref name="key"/> (no pasa nada si no existe).</summary>
        void StopLoop(int key);

        /// <summary>Corta todos los bucles (cambio de escena, integración apagada).</summary>
        void StopAllLoops();
    }
}
