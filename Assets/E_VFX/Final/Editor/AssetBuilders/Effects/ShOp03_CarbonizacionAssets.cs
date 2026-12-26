// VFXFinal · A1 · contrato v1
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Showcase;
using DaVinci.VFXFinal.Showcase.Scenarios;
using DaVinci.VFXFinal.View.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// SH-OP-03 · assets: dos materiales del mismo grafo (panel de madera y cajón, con su Radio Maximo en unidades de
    /// objeto), config, instalador, escenario, prefab de vista reutilizable y la estación (tarima con panel y cajón).
    /// </summary>
    public sealed class ShOp03_CarbonizacionAssets : IEffectAssetBuilder
    {
        public const string PanelMaterialPath = "Materials/SH-OP-03_Panel.mat";
        public const string CrateMaterialPath = "Materials/SH-OP-03_Cajon.mat";
        public const string ViewConfigPath = "Data/ViewConfigs/ShOp03_CarbonizacionViewConfig.asset";
        public const string InstallerPath = "Data/Installers/Effects/ShOp03_CarbonizacionInstaller.asset";
        public const string ScenarioPath = "Data/Scenarios/ShOp03_CarbonizacionScenario.asset";
        public const string ViewPrefabPath = "Prefabs/Views/ShOp03_CarbonizacionView.prefab";

        /// <summary>Centro de la base del panel (3 x 2,2 m), local a la estación y sin la altura de la tarima.</summary>
        public static readonly Vector3 PanelBase = new Vector3(-0.9f, 0f, 0.8f);

        /// <summary>Centro de la base del cajón, local a la estación y sin la altura de la tarima.</summary>
        public static readonly Vector3 CrateBase = new Vector3(1.45f, 0f, 0.2f);

        /// <summary>Escala del cajón (M_Cajon mide 0,7 x 0,5 x 0,5 m).</summary>
        public const float CrateScale = 1.5f;

        public string EffectCode => "SH-OP-03";

        public int Order => 100;

        public void Build(IAssetBuildContext context)
        {
            // 1 · Materiales. El frente se mide en espacio objeto: el del cajón (escala 1,5) lleva el radio en unidades
            // de objeto (1,3 = 1,95 m) y el del panel, que no está escalado, 4,5 m (la diagonal desde la esquina es 3,7 m).
            // v2: el cajón tiene UV más chicas por cara que el panel; con 7 celdas sus grietas quedan del mismo tamaño.
            Material panel = context.Material(PanelMaterialPath, ShOp03_CarbonizacionGraphs.GraphPath, m => Setup(m, 4.5f, 14f));
            Material crate = context.Material(CrateMaterialPath, ShOp03_CarbonizacionGraphs.GraphPath, m => Setup(m, 1.3f, 7f));

            ShOp03_CarbonizacionViewConfig config = context.Data<ShOp03_CarbonizacionViewConfig>(ViewConfigPath, c =>
            {
                c.SmoothSeconds = 0.15f;
            });

            ShOp03_CarbonizacionInstaller installer = context.Data<ShOp03_CarbonizacionInstaller>(InstallerPath, i =>
            {
                i.Settings = ShOp03_CarbonizacionControllerSettings.CreateDefault();
            });

            ShOp03_CarbonizacionScenarioAsset scenario = context.Data<ShOp03_CarbonizacionScenarioAsset>(ScenarioPath, null);

            context.Prefab(ViewPrefabPath, () =>
            {
                var root = new GameObject("ShOp03_CarbonizacionView");
                root.AddComponent<ShOp03_CarbonizacionView>().Configure(config);
                return root;
            });

            StationBuilder station = context.Station(EffectCode);
            Vector3 lift = new Vector3(0f, station.FloorHeight, 0f);
            Vector3 panelBase = station.ContentOrigin + PanelBase + lift;
            Vector3 crateBase = station.ContentOrigin + CrateBase + lift;
            station.Anchor(ShOp03_CarbonizacionScenario.PanelKey, panelBase + new Vector3(0f, 1.1f, 0f));
            station.Anchor(ShOp03_CarbonizacionScenario.CrateKey, crateBase + new Vector3(0f, 0.25f * CrateScale, 0f));

            GameObject panelObject = station.Prop("Panel", context.Mesh("M_Muro_Panel"), panel, panelBase, Vector3.zero, Vector3.one);
            GameObject crateObject = station.Prop("Cajon", context.Mesh("M_Cajon"), crate, crateBase, new Vector3(0f, -12f, 0f),
                Vector3.one * CrateScale);
            station.Entity(panelObject, ShOp03_CarbonizacionScenario.PanelKey);
            station.Entity(crateObject, ShOp03_CarbonizacionScenario.CrateKey);

            ShOp03_CarbonizacionView view = station.View<ShOp03_CarbonizacionView>("Carbonizacion", Vector3.zero);
            view.Configure(config);
            view.ClearTargets();
            view.AddTarget(panelObject);
            view.AddTarget(crateObject);

            station.Installers(context.ModelInstaller<CombustionModelInstaller>(), installer);
            station.Scenario(scenario);
            station.Ground(SurfaceKind.Wood, station.FloorHeight);
            station.Save();
            context.Log.Info("SH-OP-03: estación lista (panel, cajón, vista, Combustion).");
        }

        private static void Setup(Material m, float maxRadius, float crackDensity)
        {
            m.SetColor("_ColorBase", ShOp03_CarbonizacionGraphs.DefaultBaseColor);
            m.SetColor("_ColorTostado", ShOp03_CarbonizacionGraphs.DefaultToastColor);
            m.SetColor("_ColorCarbon", ShOp03_CarbonizacionGraphs.DefaultCharcoalColor);
            m.SetColor("_ColorBrasa", ShOp03_CarbonizacionGraphs.DefaultEmberColor);
            m.SetFloat("_RadioMaximo", maxRadius);
            m.SetFloat("_AnchoFrente", 0.25f);
            m.SetFloat("_Irregularidad", 0.4f);
            m.SetFloat("_DensidadGrietas", crackDensity);
            m.SetFloat("_Quemado", 0f);
            m.SetFloat("_Calor", 0f);
            m.SetVector("_OrigenQuemado", Vector4.zero);
        }
    }
}
