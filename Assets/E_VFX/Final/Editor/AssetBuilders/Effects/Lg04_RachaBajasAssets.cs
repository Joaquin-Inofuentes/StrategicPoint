// VFXFinal · WP-22 · contrato v2-SP
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Composition.Installers.Game;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Editor.F2;
using DaVinci.VFXFinal.Editor.Showcase;
using DaVinci.VFXFinal.Showcase.Scenarios;
using DaVinci.VFXFinal.View.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// LG-04 · Racha de bajas: material OBLIGATORIO <c>Materials/LG-04_AuraRacha.mat</c> (lo busca el renderer para la
    /// feature "LG-04 Aura", ver PEDIDOS de WP-22), config de la vista, instalador, escenario, prefab de vista y estación
    /// Monitor (fila 7, columna 3) con un diorama neutro: el aura se lee en los bordes del monitor sobre cualquier fondo.
    /// La estación instala el modelo real de la racha (StreakMirrorModel, WP-11) y el escenario publica los comandos de
    /// la sonda: la cadena es la misma que en el juego.
    /// </summary>
    public sealed class Lg04_RachaBajasAssets : IEffectAssetBuilder
    {
        public const string MaterialPath = "Materials/LG-04_AuraRacha.mat";
        public const string MaterialFile = "LG-04_AuraRacha.mat";
        public const string FeatureName = "LG-04 Aura";
        public const string ConfigPath = "Data/ViewConfigs/Lg04_RachaBajasViewConfig.asset";
        public const string InstallerPath = "Data/Installers/Effects/Lg04_RachaBajasInstaller.asset";
        public const string ScenarioPath = "Data/Scenarios/Lg04_RachaBajasScenario.asset";
        public const string ViewPrefabPath = "Prefabs/Views/Lg04_RachaBajasView.prefab";

        public string EffectCode => "LG-04";

        public int Order => 100;

        public void Build(IAssetBuildContext context)
        {
            // 1 · Material de la pasada de pantalla completa (estilo; los dinámicos son globals por cámara).
            context.Material(MaterialPath, Lg04_RachaBajasGraphs.GraphPath, m =>
            {
                m.SetColor("_ColorRacha", Lg04_RachaBajasGraphs.WarmColor);
                m.SetColor("_ColorFuria", Lg04_RachaBajasGraphs.FuryColor);
                m.SetFloat("_AnchoBorde", 0.3f);
                m.SetFloat("_DensidadRayos", 22f);
                m.SetFloat("_ContrasteRayos", 3f);
                m.SetFloat("_VelocidadRayos", 0.8f);
            });

            // 2 · Config de la vista.
            Lg04_RachaBajasViewConfig config = context.Data<Lg04_RachaBajasViewConfig>(ConfigPath, c =>
            {
                c.IntensityGlobal = Lg04_RachaBajasViewConfig.DefaultIntensityGlobal;
                c.PulseGlobal = Lg04_RachaBajasViewConfig.DefaultPulseGlobal;
                c.FuryGlobal = Lg04_RachaBajasViewConfig.DefaultFuryGlobal;
                c.LevelSmoothSeconds = 0.25f;
                c.PulseSeconds = 0.45f;
                c.PulseDecayExponent = 2f;
                c.FurySmoothSeconds = 0.3f;
                c.FuryBeatsPerSecond = 1.6f;
                c.CalmFuryBeatsPerSecond = 0.7f;
                c.FuryFloor = 0.45f;
                c.CalmFuryDepth = 0.4f;
                c.Epsilon = 0.001f;
            });

            // 3 · Instalador del efecto con los ajustes del controller.
            Lg04_RachaBajasInstaller installer = context.Data<Lg04_RachaBajasInstaller>(InstallerPath, i =>
            {
                i.Settings = Lg04_RachaBajasControllerSettings.CreateDefault();
            });

            // 4 · Escenario.
            Lg04_RachaBajasScenarioAsset scenario = context.Data<Lg04_RachaBajasScenarioAsset>(ScenarioPath, null);

            // 5 · Prefab de vista (lo instancia también la integración del juego).
            GameObject viewPrefab = context.Prefab(ViewPrefabPath, () =>
            {
                var root = new GameObject("VFXF_Lg04_RachaBajasView");
                root.AddComponent<Lg04_RachaBajasView>().Configure(config);
                return root;
            });

            // 6 · Estación Monitor.
            StationBuilder station = context.Station(EffectCode);
            try
            {
                BuildStation(context, station, viewPrefab, installer, scenario);
            }
            catch
            {
                station.Discard();
                throw;
            }

            context.Log.Info("LG-04: estación lista (material " + MaterialPath + ", vista " + viewPrefab.name + ").");
        }

        private static void BuildStation(IAssetBuildContext context, StationBuilder station, GameObject viewPrefab,
            Lg04_RachaBajasInstaller installer, Lg04_RachaBajasScenarioAsset scenario)
        {
            Transform diorama = station.Diorama;
            Mesh muro = context.Mesh("M_Muro_Panel");
            Mesh cajon = context.Mesh("M_Cajon");
            Mesh barril = context.Mesh("M_Barril");
            station.Prop("Muro", muro, null, new Vector3(0f, 0f, 3f), Vector3.zero, new Vector3(1.6f, 1.2f, 1f), diorama);
            station.Prop("Cajon_A", cajon, null, new Vector3(-2.0f, 0f, 1.5f), new Vector3(0f, 15f, 0f), Vector3.one, diorama);
            station.Prop("Cajon_B", cajon, null, new Vector3(-1.3f, 0f, 1.9f), new Vector3(0f, -10f, 0f), Vector3.one, diorama);
            station.Prop("Barril_A", barril, null, new Vector3(1.8f, 0f, 1.4f), Vector3.zero, Vector3.one, diorama);
            station.Prop("Barril_B", barril, null, new Vector3(2.5f, 0f, 2.0f), new Vector3(0f, 30f, 0f), Vector3.one, diorama);

            station.ViewPrefab(viewPrefab, Vector3.zero);
            station.Installers(
                context.ModelInstaller<StreakMirrorModelInstaller>(),
                installer);
            station.Scenario(scenario);
            station.Save();
        }
    }
}
