// VFXFinal · efectos de cursada en el panel EFECTOS VFX (CU-01 a CU-10)
using System;

namespace DaVinci.VFXFinal.Settings
{
    /// <summary>
    /// Códigos y nombres de los diez efectos de cursada. No entran en los 39 del catálogo: su interruptor es un bit de
    /// <see cref="SettingsData.cursadaOffMask"/> (<see cref="SettingsService.CursadaEnabled"/>).
    /// </summary>
    public static class CursadaSwitches
    {
        public const int Count = 10;

        public static string Code(int index)
        {
            return "CU-" + (index + 1).ToString("00");
        }

        public static string Name(int index)
        {
            switch (index)
            {
                case 0: return "Nieve compacta";
                case 1: return "Nieve sobre vehículos";
                case 2: return "Parabrisas con limpiaparabrisas";
                case 3: return "Luces del patrullero";
                case 4: return "Contorno al apuntar";
                case 5: return "Huellas en la nieve";
                case 6: return "Pixelado";
                case 7: return "Dither";
                case 8: return "Nevada";
                case 9: return "Niebla de partículas";
                default: throw new ArgumentOutOfRangeException(nameof(index));
            }
        }

        /// <summary>Índice 0..9 de "CU-01".."CU-10"; -1 si no es uno de los diez.</summary>
        public static int IndexOf(string code)
        {
            for (int i = 0; i < Count; i++)
            {
                if (string.Equals(Code(i), code, StringComparison.Ordinal))
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
