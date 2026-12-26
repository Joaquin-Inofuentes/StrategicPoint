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
                case 0: return "Barro blando";
                case 1: return "Polvo y ceniza acumulados";
                case 2: return "Parabrisas con lluvia y polvo";
                case 3: return "Balizas de alarma";
                case 4: return "Contorno al apuntar";
                case 5: return "Huellas en el barro";
                case 6: return "Interferencia de señal";
                case 7: return "Aturdimiento";
                case 8: return "Ceniza y pavesas";
                case 9: return "Niebla baja";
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
