// VFXFinal · WP-15 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using global::SP.Presentation;

namespace DaVinci.VFXFinal.Integration.SP.Audio
{
    /// <summary>Traducción de los enums del contrato a los del juego (anexo E SP, 4.1).</summary>
    public static class SpAudioMapping
    {
        /// <summary>Sfx, Ui y Ambient tienen el mismo canal en el juego; cualquier otro valor cae en Sfx.</summary>
        public static SfxChannel ToChannel(AudioChannel channel)
        {
            switch (channel)
            {
                case AudioChannel.Ui: return SfxChannel.Ui;
                case AudioChannel.Ambient: return SfxChannel.Ambient;
                default: return SfxChannel.Sfx;
            }
        }

        /// <summary>Perfil espacial del juego para un perfil del contrato.</summary>
        public static PerfilEspacial ToProfile(AudioSpatial spatial)
        {
            switch (spatial)
            {
                case AudioSpatial.Flat2D: return PerfilEspacial.Ui;
                case AudioSpatial.Shot3D: return PerfilEspacial.Disparo;
                case AudioSpatial.Explosion3D: return PerfilEspacial.Explosion;
                default: return PerfilEspacial.Base;
            }
        }
    }
}
