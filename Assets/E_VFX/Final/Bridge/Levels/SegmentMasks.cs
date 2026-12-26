// VFXFinal · WP-25 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Bridge.Levels
{
    /// <summary>Conversiones de <see cref="SegmentMask"/>: tema del tramo, nombre de escena de sector y nombres del JSON.</summary>
    public static class SegmentMasks
    {
        /// <summary>Escenas de sector de la Operación (anexo B SP, 1).</summary>
        public const string CuartelesScene = "SC_Operacion_Cuarteles";
        public const string RutaScene = "SC_Operacion_Ruta";
        public const string CiudadScene = "SC_Operacion_Ciudad";

        /// <summary>Tramo de un tema (<c>LevelSegmentChanged.Current</c>). Un valor desconocido da <see cref="SegmentMask.None"/>.</summary>
        public static SegmentMask FromTheme(LevelTheme theme)
        {
            switch (theme)
            {
                case LevelTheme.Forest: return SegmentMask.Bosque;
                case LevelTheme.Road: return SegmentMask.Ruta;
                case LevelTheme.City: return SegmentMask.Ciudad;
                default: return SegmentMask.None;
            }
        }

        /// <summary>Tramo de una escena de sector por su nombre; <see cref="SegmentMask.None"/> si no es de sector.</summary>
        public static SegmentMask FromSectorScene(string sceneName)
        {
            switch (sceneName)
            {
                case CuartelesScene: return SegmentMask.Bosque;
                case RutaScene: return SegmentMask.Ruta;
                case CiudadScene: return SegmentMask.Ciudad;
                default: return SegmentMask.None;
            }
        }

        /// <summary>true si <paramref name="mask"/> incluye todo <paramref name="segment"/> (y este no es vacío).</summary>
        public static bool Contains(SegmentMask mask, SegmentMask segment)
        {
            return segment != SegmentMask.None && (mask & segment) == segment;
        }

        /// <summary>Nombres en el orden del JSON ("Bosque", "Ruta", "Ciudad").</summary>
        public static List<string> Names(SegmentMask mask)
        {
            var names = new List<string>(3);
            if ((mask & SegmentMask.Bosque) != 0)
            {
                names.Add("Bosque");
            }

            if ((mask & SegmentMask.Ruta) != 0)
            {
                names.Add("Ruta");
            }

            if ((mask & SegmentMask.Ciudad) != 0)
            {
                names.Add("Ciudad");
            }

            return names;
        }

        /// <summary>Un nombre del JSON a su bandera; false si no es un tramo.</summary>
        public static bool TryParse(string name, out SegmentMask segment)
        {
            switch (name)
            {
                case "Bosque": segment = SegmentMask.Bosque; return true;
                case "Ruta": segment = SegmentMask.Ruta; return true;
                case "Ciudad": segment = SegmentMask.Ciudad; return true;
                default: segment = SegmentMask.None; return false;
            }
        }
    }
}
