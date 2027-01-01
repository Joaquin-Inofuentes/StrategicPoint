using UnityEngine;
using static SP.Presentation.AudioDirector;

namespace SP.Presentation
{
    // Volumen por canal y maestro, con su cache de PlayerPrefs (item 186).
    internal static class AudioDirectorGanancia
    {
        internal const string PrefSfx = "sp_volume_sfx";
        internal const string PrefUi = "sp_volume_ui";
        // El backlog solo nombra efectos e interfaz; ambiente sigue la misma
        // convencion para que el dia que haya un slider no haya que migrar
        // ninguna clave ya persistida.
        internal const string PrefAmbient = "sp_volume_ambient";
        internal const string PrefVoice = "sp_volume_voice";
        // PM2: la musica tiene su propio canal (antes compartia 'Ambient' con el viento y las fuentes).
        internal const string PrefMusic = "sp_volume_music";
        internal const string PrefVolume = "sp_volume";

        // Cache perezoso: PlayerPrefs.GetFloat es una lectura nativa y esto
        // se consulta en CADA sonido reproducido. Es float? y no float para
        // poder distinguir "todavia no lo lei" de "el usuario lo dejo en 0".
        // Un estatico con respaldo en PlayerPrefs, ademas, es el unico
        // patron de este proyecto que sobrevive al domain reload sin que
        // nadie tenga que recablear una referencia (ver CameraFxSettings).
        internal static readonly float?[] gainCache = new float?[5];
        internal static float? masterGainCache;

        internal static string PrefKeyFor(SfxChannel c)
        {
            switch (c)
            {
                case SfxChannel.Ui: return PrefUi;
                case SfxChannel.Ambient: return PrefAmbient;
                case SfxChannel.Voice: return PrefVoice;
                case SfxChannel.Music: return PrefMusic;
                default: return PrefSfx;
            }
        }

        internal static float GainFor(SfxChannel c)
        {
            if (masterGainCache == null) masterGainCache = Mathf.Clamp01(PlayerPrefs.GetFloat(PrefVolume, 1f));
            int i = (int)c;
            if (i < 0 || i >= gainCache.Length) return masterGainCache.Value;
            if (gainCache[i] == null) gainCache[i] = Mathf.Clamp01(PlayerPrefs.GetFloat(PrefKeyFor(c), 1f));
            return gainCache[i].Value * masterGainCache.Value;
        }

        // PM2: el valor del slider de un canal SIN el maestro (GainFor ya lo multiplica; mostrar eso en el slider lo dejaba corrido).
        internal static float ChannelSetting(SfxChannel c)
        {
            int i = (int)c;
            if (i < 0 || i >= gainCache.Length) return 1f;
            if (gainCache[i] == null) gainCache[i] = Mathf.Clamp01(PlayerPrefs.GetFloat(PrefKeyFor(c), 1f));
            return gainCache[i].Value;
        }

        internal static float MasterSetting()
        {
            if (masterGainCache == null) masterGainCache = Mathf.Clamp01(PlayerPrefs.GetFloat(PrefVolume, 1f));
            return masterGainCache.Value;
        }

        internal static void SetGain(SfxChannel c, float v)
        {
            int i = (int)c;
            if (i < 0 || i >= gainCache.Length) return;
            v = Mathf.Clamp01(v);
            gainCache[i] = v;
            PlayerPrefs.SetFloat(PrefKeyFor(c), v);
            PlayerPrefs.Save();
        }

        internal static void SetMasterGain(float v)
        {
            v = Mathf.Clamp01(v);
            masterGainCache = v;
            PlayerPrefs.SetFloat(PrefVolume, v);
            PlayerPrefs.Save();
        }

        internal static void InvalidateGainCache()
        {
            for (int i = 0; i < gainCache.Length; i++) gainCache[i] = null;
            masterGainCache = null;
        }
    }
}
