// VFXFinal · WP-24 · contrato v2-SP
using System.Globalization;
using System.Text;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Textos de la cinta de LG-08, puros (los prueban los tests de edición). El resumen sale de los campos de
    /// <c>MissionBannerCue</c>, que copian los de <c>MissionCompleted</c> (aceptación: "los números son los de
    /// MissionCompleted"): tiempo mm:ss, bajas, tiros a la cabeza y puntaje (el puntaje en 0 no se muestra: es "sin
    /// puntaje instalado").
    /// </summary>
    public static class Lg08_BannerText
    {
        /// <summary>Separador entre datos del resumen.</summary>
        public const string DefaultSeparator = " · ";

        /// <summary>Nombre de la misión según su id (1 Bosque, 2 Ruta, 3 Ciudad, 11 Aldea, 21 Tutorial; WP-12).</summary>
        public static string MissionName(int missionId, int[] ids, string[] names, string fallbackFormat)
        {
            if (ids != null && names != null)
            {
                int count = ids.Length < names.Length ? ids.Length : names.Length;
                for (int i = 0; i < count; i++)
                {
                    if (ids[i] == missionId && !string.IsNullOrEmpty(names[i]))
                    {
                        return names[i];
                    }
                }
            }

            string format = string.IsNullOrEmpty(fallbackFormat) ? "MISIÓN {0}" : fallbackFormat;
            try
            {
                return string.Format(CultureInfo.InvariantCulture, format, missionId);
            }
            catch (System.FormatException)
            {
                return "MISIÓN " + missionId.ToString(CultureInfo.InvariantCulture);
            }
        }

        /// <summary>Tiempo como mm:ss (h:mm:ss desde una hora). Negativo, NaN o infinito: 00:00.</summary>
        public static string Clock(float seconds)
        {
            if (float.IsNaN(seconds) || float.IsInfinity(seconds) || seconds < 0f)
            {
                seconds = 0f;
            }

            int total = (int)(seconds + 0.5f);
            int hours = total / 3600;
            int minutes = (total / 60) % 60;
            int secs = total % 60;
            return hours > 0
                ? hours.ToString(CultureInfo.InvariantCulture) + ":" + minutes.ToString("00", CultureInfo.InvariantCulture) + ":" + secs.ToString("00", CultureInfo.InvariantCulture)
                : minutes.ToString("00", CultureInfo.InvariantCulture) + ":" + secs.ToString("00", CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Resumen de una misión cumplida: "BOSQUE · 02:05 · 12 BAJAS · 4 A LA CABEZA · 1800 PTS". Bajas y tiros a la
        /// cabeza se muestran siempre (también en 0); el puntaje sólo si es mayor que 0.
        /// </summary>
        public static string Summary(string missionName, float seconds, int kills, int headshots, int score, string killsLabel,
            string headshotsLabel, string scoreLabel, string separator)
        {
            string sep = string.IsNullOrEmpty(separator) ? DefaultSeparator : separator;
            var builder = new StringBuilder(64);
            if (!string.IsNullOrEmpty(missionName))
            {
                builder.Append(missionName).Append(sep);
            }

            builder.Append(Clock(seconds));
            builder.Append(sep).Append(Max0(kills).ToString(CultureInfo.InvariantCulture)).Append(' ').Append(killsLabel);
            builder.Append(sep).Append(Max0(headshots).ToString(CultureInfo.InvariantCulture)).Append(' ').Append(headshotsLabel);
            if (score > 0)
            {
                builder.Append(sep).Append(score.ToString(CultureInfo.InvariantCulture)).Append(' ').Append(scoreLabel);
            }

            return builder.ToString();
        }

        private static int Max0(int value)
        {
            return value > 0 ? value : 0;
        }
    }
}
