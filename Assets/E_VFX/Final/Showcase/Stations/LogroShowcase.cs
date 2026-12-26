// VFXFinal · WP-27 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Showcase
{
    /// <summary>
    /// Lo que el showcase sabe de las 10 estaciones de logro, sacado de <see cref="EffectRoster"/> y de la grilla del
    /// contrato v2-SP (sección 6): LG-01 a LG-05 en la fila 7 y LG-06 a LG-10 en la fila 8, columnas 0 a 4. No lee el
    /// catálogo ni conoce a las rebanadas: sirve para que el escenario de humo, la sonda del ejecutable y las pruebas
    /// verifiquen la grilla sin editar nada cuando llega cada rebanada (el catálogo decide qué estación es real y cuál
    /// queda PENDIENTE).
    /// </summary>
    public static class LogroShowcase
    {
        /// <summary>Estaciones del showcase de Fase 1 (SH-OP a EX).</summary>
        public const int PhaseOneStations = 29;

        /// <summary>Estaciones de logro (números 30 a 39).</summary>
        public const int LogroStations = 10;

        /// <summary>Estaciones del showcase completo.</summary>
        public const int TotalStations = PhaseOneStations + LogroStations;

        /// <summary>Primera fila de logro (las filas 0 a 6 son de Fase 1).</summary>
        public const int FirstRow = 7;

        /// <summary>Última fila del showcase (la tecla 9 salta a ella).</summary>
        public const int LastRow = 8;

        /// <summary>Estaciones por fila de logro.</summary>
        public const int StationsPerRow = 5;

        /// <summary>Cantidad de filas (teclas 1 a 9).</summary>
        public const int RowCount = LastRow + 1;

        /// <summary>true si el número es de un efecto de logro (30 a 39).</summary>
        public static bool IsLogroNumber(int number)
        {
            return number >= EffectRoster.FirstLogroNumber && number < EffectRoster.FirstLogroNumber + LogroStations;
        }

        /// <summary>true si el código es el de un efecto de logro del listado (LG-01 a LG-10).</summary>
        public static bool IsLogroCode(string code)
        {
            return EffectRoster.TryFind(code, out EffectRosterEntry entry) && entry.IsLogro;
        }

        /// <summary>Fila que le toca al efecto de logro número <paramref name="number"/> (30 a 34 = 7; 35 a 39 = 8).</summary>
        public static int ExpectedRow(int number)
        {
            return FirstRow + (number - EffectRoster.FirstLogroNumber) / StationsPerRow;
        }

        /// <summary>Columna que le toca (0 a 4).</summary>
        public static int ExpectedColumn(int number)
        {
            return (number - EffectRoster.FirstLogroNumber) % StationsPerRow;
        }

        /// <summary>Los diez efectos de logro del listado, en orden de número.</summary>
        public static IReadOnlyList<EffectRosterEntry> Entries()
        {
            var list = new List<EffectRosterEntry>(LogroStations);
            for (int i = 0; i < EffectRoster.Count; i++)
            {
                EffectRosterEntry entry = EffectRoster.At(i);
                if (entry.IsLogro)
                {
                    list.Add(entry);
                }
            }

            return list;
        }

        /// <summary>Nombre de la fila para la ayuda y los informes ("SH-OP", ..., "EX", "LG 1", "LG 2").</summary>
        public static string RowLabel(int row)
        {
            switch (row)
            {
                case 0: return "SH-OP";
                case 1: return "SH-TR";
                case 2: return "SH-EL";
                case 3: return "PP";
                case 4: return "PS";
                case 5: return "EC";
                case 6: return "EX";
                case 7: return "LG-01 a LG-05";
                case 8: return "LG-06 a LG-10";
                default: return "fila " + row;
            }
        }
    }
}
