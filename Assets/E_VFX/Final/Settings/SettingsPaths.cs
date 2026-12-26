// VFXFinal · WP-14 · contrato v2-SP
using System;
using UnityEngine;

namespace DaVinci.VFXFinal.Settings
{
    /// <summary>
    /// Dónde va el archivo: <c>Application.persistentDataPath</c> (que depende de <c>companyName</c> y
    /// <c>productName</c> del proyecto: en la copia, "JOACO" y "Strategic Point VFX"). Nunca las preferencias de Unity.
    /// </summary>
    public static class SettingsPaths
    {
        public const string FileName = "vfxfinal_ajustes.json";

        /// <summary>Nombre de producto que debe tener la carpeta de datos de la copia con efectos.</summary>
        public const string ExpectedProductFolder = "Strategic Point VFX";

        /// <summary>Ruta completa del archivo bajo <paramref name="dataFolder"/> (<c>Application.persistentDataPath</c>).</summary>
        public static string FileIn(string dataFolder)
        {
            if (string.IsNullOrEmpty(dataFolder))
            {
                throw new ArgumentException("carpeta vacía", nameof(dataFolder));
            }

            return System.IO.Path.Combine(dataFolder, FileName);
        }

        /// <summary>Ruta real en esta ejecución.</summary>
        public static string DefaultFile() => FileIn(Application.persistentDataPath);

        /// <summary>
        /// true si la carpeta de datos termina en el nombre de producto de la copia. Si es false (por ejemplo
        /// "Strategic Point"), el <c>productName</c> del proyecto no se cambió y el archivo quedaría junto al del juego
        /// original: el arranque debe avisarlo.
        /// </summary>
        public static bool LooksLikeVfxProduct(string dataFolder)
        {
            if (string.IsNullOrEmpty(dataFolder))
            {
                return false;
            }

            string trimmed = dataFolder.Replace('\\', '/').TrimEnd('/');
            return trimmed.EndsWith("/" + ExpectedProductFolder, StringComparison.OrdinalIgnoreCase);
        }
    }
}
