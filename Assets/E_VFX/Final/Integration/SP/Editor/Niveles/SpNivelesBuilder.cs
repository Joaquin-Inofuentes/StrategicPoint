// VFXFinal · WP-25 · contrato v2-SP
using UnityEditor;

namespace DaVinci.VFXFinal.Integration.SP.Niveles
{
    /// <summary>
    /// Menú de la herramienta de niveles (WP-25). Orden de uso para el Integrador:
    /// <list type="number">
    /// <item><b>Armar perfiles de nivel</b>: perfiles de tramo, tabla de superficies y tabla de intercambio por prefab
    /// (sólo escribe en <c>Data/Game/Profiles</c> y <c>Data/Game/Bridge</c>).</item>
    /// <item><b>Conectar efectos de nivel al SpRoot</b>: agrega y llena <c>SpLevelEffects</c> en el prefab raíz de WP-13
    /// (PED-W25-03).</item>
    /// </list>
    /// Desde la consola: <c>-executeMethod DaVinci.VFXFinal.Integration.SP.Niveles.SpNivelesBuilder.BuildAll</c> y
    /// <c>….SpNivelesBuilder.WireSpRoot</c>.
    /// </summary>
    public static class SpNivelesBuilder
    {
        public const string Menu = "VFXFinal/Juego/";

        [MenuItem(Menu + "Armar perfiles de nivel (WP-25)")]
        public static void BuildAll()
        {
            Build(false);
        }

        [MenuItem(Menu + "Armar perfiles de nivel con grafos de Fase 1 (sólo para mirar)")]
        public static void BuildAllWithFase1Graphs()
        {
            Build(true);
        }

        [MenuItem(Menu + "Conectar efectos de nivel al SpRoot (WP-25, PED-W25-03)")]
        public static void WireSpRoot()
        {
            var report = new SpNivelesReport("conectar SpRoot");
            if (SpRootWiring.Wire(report))
            {
                AssetDatabase.SaveAssets();
            }

            report.Log();
        }

        /// <summary>Arma perfiles y tablas; con <paramref name="fase1Fallback"/> usa los grafos de Fase 1 si falta la variante SP.</summary>
        public static SpNivelesReport Build(bool fase1Fallback)
        {
            var report = new SpNivelesReport(fase1Fallback ? "armar (con grafos de Fase 1)" : "armar");
            SpLevelDataAssets.WriteProfiles(report);
            SpLevelDataAssets.EnsureSurfaceRules(report);
            SpSwapTableBuilder.Build(fase1Fallback, report);
            AssetDatabase.SaveAssets();
            report.Log();
            return report;
        }
    }
}
