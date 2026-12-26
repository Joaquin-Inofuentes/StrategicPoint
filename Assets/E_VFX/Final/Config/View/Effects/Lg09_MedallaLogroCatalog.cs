// VFXFinal · WP-23 · contrato v2-SP
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>Forma del emblema calculado en el shader de LG-09 (valor de <c>_Emblema</c>).</summary>
    public enum Lg09_Emblem
    {
        Estrella = 0,
        Mira = 1,
        Llama = 2,
        Escudo = 3,
        Cruz = 4,
    }

    /// <summary>
    /// Los doce logros de WP-11 (anexo E SP, 2) vistos por LG-09: nombre en español (el texto pasa por
    /// <see cref="ITextProvider"/> si hay uno), emblema y nivel del shader. El nivel de cada logro lo decide
    /// <c>AchievementModel.TierOf</c> y llega en el cue; acá sólo se traduce a <c>_Nivel</c>.
    /// </summary>
    public static class Lg09_MedallaLogroCatalog
    {
        /// <summary>Cantidad de logros (valores 0..11 de <see cref="AchievementId"/>).</summary>
        public const int Count = 12;

        /// <summary>Cantidad de emblemas distintos.</summary>
        public const int EmblemCount = 5;

        private static readonly string[] Names =
        {
            "Primera sangre", "Tirador", "Furia", "Doble baja", "Triple baja", "Granadero", "Demoledor", "Apagón",
            "Derribatorres", "Cazatanques", "Médico de combate", "Veterano",
        };

        private static readonly Lg09_Emblem[] Emblems =
        {
            Lg09_Emblem.Mira,      // PrimeraSangre
            Lg09_Emblem.Mira,      // Tirador
            Lg09_Emblem.Llama,     // Furia
            Lg09_Emblem.Estrella,  // DobleBaja
            Lg09_Emblem.Estrella,  // TripleBaja
            Lg09_Emblem.Llama,     // Granadero
            Lg09_Emblem.Llama,     // Demoledor
            Lg09_Emblem.Escudo,    // Apagon
            Lg09_Emblem.Escudo,    // Derribatorres
            Lg09_Emblem.Escudo,    // Cazatanques
            Lg09_Emblem.Cruz,      // Medico
            Lg09_Emblem.Estrella,  // Veterano
        };

        /// <summary>true si el valor es uno de los doce logros.</summary>
        public static bool IsKnown(AchievementId id)
        {
            int index = (int)id;
            return index >= 0 && index < Count;
        }

        /// <summary>Nombre en español del logro ("Médico de combate"); vacío si no es uno de los doce.</summary>
        public static string SpanishName(AchievementId id)
        {
            return IsKnown(id) ? Names[(int)id] : string.Empty;
        }

        /// <summary>Nombre a mostrar: el de <paramref name="text"/> si hay proveedor, si no el español.</summary>
        public static string DisplayName(AchievementId id, ITextProvider text)
        {
            string spanish = SpanishName(id);
            if (text == null || spanish.Length == 0)
            {
                return spanish;
            }

            string translated = text.Text(spanish);
            return string.IsNullOrEmpty(translated) ? spanish : translated;
        }

        /// <summary>Emblema del logro (estrella si no es uno de los doce).</summary>
        public static Lg09_Emblem EmblemOf(AchievementId id)
        {
            return IsKnown(id) ? Emblems[(int)id] : Lg09_Emblem.Estrella;
        }

        /// <summary>Valor de <c>_Nivel</c>: 0 bronce, 1 plata, 2 oro (lo desconocido cuenta como bronce).</summary>
        public static float LevelValue(MedalTier tier)
        {
            switch (tier)
            {
                case MedalTier.Silver: return 1f;
                case MedalTier.Gold: return 2f;
                default: return 0f;
            }
        }
    }
}
