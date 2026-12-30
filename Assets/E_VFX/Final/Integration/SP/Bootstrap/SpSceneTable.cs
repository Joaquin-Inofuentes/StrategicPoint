// VFXFinal · WP-13 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Bridge;
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Integration.SP.Bootstrap
{
    /// <summary>
    /// Tabla de escenas del arranque (anexo D SP, 3, paso 1). Escenas principales: el puente se arma en ellas. Sectores:
    /// las tres escenas aditivas que <c>SP.Core.CargadorDeEntorno</c> carga al arrancar la Operación
    /// (<c>Core/CargadorDeEntorno.cs:17</c> y <c>:28</c>); el juego no avisa cuando terminan de cargar, así que el fin de
    /// carga de un sector es su <c>SceneManager.sceneLoaded</c>. Menú, carga y escenas de prueba no están: ahí no se hace
    /// nada. El guion y el tramo de cada escena los decide <see cref="SegmentMapper"/> (WP-12). Sin estado.
    /// </summary>
    public static class SpSceneTable
    {
        private static readonly string[] MainScenes = 
        {
            "SC_Operacion", "SC_Gameplay", "SC_Tutorial",
            "SC_Nivel3", "SC_Nivel4", "SC_Nivel5", "SC_Dominio", "SC_DominioBruma",   // Fase Coherencia
        };

        private static readonly string[] SectorScenes =
        {
            "SC_Operacion_Cuarteles", "SC_Operacion_Ruta", "SC_Operacion_Ciudad",
        };

        /// <summary>Escenas principales, en orden (para informes).</summary>
        public static int MainCount => MainScenes.Length;

        /// <summary>Nombre de la escena principal <paramref name="index"/>.</summary>
        public static string MainAt(int index) => MainScenes[index];

        /// <summary>Sectores, en orden (para informes).</summary>
        public static int SectorCount => SectorScenes.Length;

        /// <summary>Nombre del sector <paramref name="index"/>.</summary>
        public static string SectorAt(int index) => SectorScenes[index];

        /// <summary>true si en <paramref name="sceneName"/> se arma el puente.</summary>
        public static bool IsMain(string sceneName) => IndexOf(MainScenes, sceneName) >= 0;

        /// <summary>true si <paramref name="sceneName"/> es un sector aditivo de la Operación.</summary>
        public static bool IsSector(string sceneName) => IndexOf(SectorScenes, sceneName) >= 0;

        /// <summary>Guion de una escena principal (Operación, aldea o tutorial).</summary>
        public static bool TryTrack(string sceneName, out MissionTrack track)
        {
            return SegmentMapper.TryTrackForScene(sceneName, out track);
        }

        /// <summary>Tramo de una escena (sector o escena de un solo tramo).</summary>
        public static bool TryTheme(string sceneName, out LevelTheme theme)
        {
            return SegmentMapper.TryFromScene(sceneName, out theme);
        }

        private static int IndexOf(string[] names, string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName))
            {
                return -1;
            }

            for (int i = 0; i < names.Length; i++)
            {
                if (string.Equals(names[i], sceneName, StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
