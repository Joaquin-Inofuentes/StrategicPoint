// VFXFinal · A1 · contrato v1
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Showcase;
using DaVinci.VFXFinal.Model;
using DaVinci.VFXFinal.Showcase.Scenarios;
using DaVinci.VFXFinal.View.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// SH-OP-01 · assets: material del muro, config de la vista, instalador del efecto, copia propia del instalador de
    /// DestructibleModel con <c>PublishOnEveryHit</c> (cada bala tiene que dejar marca aunque no cambie la etapa),
    /// escenario, prefab de vista reutilizable y la estación (tarima con un muro de 3 x 2,2 m).
    /// </summary>
    public sealed class ShOp01_DegradacionAssets : IEffectAssetBuilder
    {
        public const string MaterialPath = "Materials/SH-OP-01_Degradacion.mat";
        public const string ViewConfigPath = "Data/ViewConfigs/ShOp01_DegradacionViewConfig.asset";
        public const string InstallerPath = "Data/Installers/Effects/ShOp01_DegradacionInstaller.asset";
        public const string DestructibleInstallerPath = "Data/Installers/Effects/ShOp01_Degradacion_Destructible.asset";
        public const string ScenarioPath = "Data/Scenarios/ShOp01_DegradacionScenario.asset";
        public const string ViewPrefabPath = "Prefabs/Views/ShOp01_DegradacionView.prefab";

        /// <summary>Centro de la base del muro, en el espacio local de la estación (sin la altura de la tarima).</summary>
        public static readonly Vector3 WallBase = new Vector3(0f, 0f, 0.6f);

        /// <summary>Alto del panel M_Muro_Panel (m).</summary>
        public const float WallHeight = 2.2f;

        public string EffectCode => "SH-OP-01";

        public int Order => 100;

        public void Build(IAssetBuildContext context)
        {
            // 1 · Material del muro (el shader sale del grafo del paso 03; mismo GUID en cada corrida).
            Material wallMaterial = context.Material(MaterialPath, ShOp01_DegradacionGraphs.GraphPath, m =>
            {
                m.SetColor("_ColorBase", ShOp01_DegradacionGraphs.DefaultBaseColor);
                m.SetColor("_ColorInterior", ShOp01_DegradacionGraphs.DefaultInteriorColor);
                m.SetColor("_ColorQuemado", ShOp01_DegradacionGraphs.DefaultBurnColor);
                m.SetFloat("_EscalaRuido", 6f);
                m.SetFloat("_DensidadGrietas", 12f);
                m.SetFloat("_ProfundidadAbolladura", 0.08f);
                m.SetFloat("_PerdidaMaterial", 1f);
                m.SetFloat("_Integridad", 1f);
                m.SetFloat("_Quemado", 0f);
                m.SetVector("_Impacto0", Vector4.zero);
                m.SetVector("_Impacto1", Vector4.zero);
                m.SetVector("_Impacto2", Vector4.zero);
                m.SetVector("_Impacto3", Vector4.zero);
            });

            // 2 · Config de la vista.
            ShOp01_DegradacionViewConfig config = context.Data<ShOp01_DegradacionViewConfig>(ViewConfigPath, c =>
            {
                c.SmoothSeconds = 0.25f;
                c.MaxImpacts = ShOp01_DegradacionViewConfig.ShaderImpactSlots;
                c.ImpactRadius = 0.45f;
            });

            // 3 · Instalador del efecto y copia propia del instalador del destruible (PublishOnEveryHit).
            ShOp01_DegradacionInstaller installer = context.Data<ShOp01_DegradacionInstaller>(InstallerPath, i =>
            {
                i.Settings = ShOp01_DegradacionControllerSettings.CreateDefault();
            });

            DestructibleModelInstaller destructible = context.Data<DestructibleModelInstaller>(DestructibleInstallerPath, i =>
            {
                DestructibleSettings settings = DestructibleSettings.CreateDefault();
                settings.PublishOnEveryHit = true;
                i.SettingsAsset = null;
                i.Settings = settings;
            });

            // 4 · Escenario.
            ShOp01_DegradacionScenarioAsset scenario = context.Data<ShOp01_DegradacionScenarioAsset>(ScenarioPath, null);

            // 5 · Prefab de vista reutilizable (sin objetivos: los agrega quien lo usa con StationBuilder.AddTargets).
            context.Prefab(ViewPrefabPath, () =>
            {
                var root = new GameObject("ShOp01_DegradacionView");
                root.AddComponent<ShOp01_DegradacionView>().Configure(config);
                return root;
            });

            // 6 · Estación: tarima con el muro de frente a la cámara.
            StationBuilder station = context.Station(EffectCode);
            Vector3 wallBase = station.ContentOrigin + WallBase + new Vector3(0f, station.FloorHeight, 0f);
            station.Anchor(ShOp01_DegradacionScenario.WallKey, wallBase + new Vector3(0f, WallHeight * 0.5f, 0f));
            GameObject wall = station.Prop("Muro", context.Mesh("M_Muro_Panel"), wallMaterial, wallBase, Vector3.zero, Vector3.one);
            station.Entity(wall, ShOp01_DegradacionScenario.WallKey);

            // La vista de la estación es un objeto propio (no una instancia anidada del prefab): así el objetivo queda
            // serializado sin depender de que se registren las modificaciones de una instancia de prefab.
            ShOp01_DegradacionView view = station.View<ShOp01_DegradacionView>("Degradacion", Vector3.zero);
            view.Configure(config);
            view.ClearTargets();
            view.AddTarget(wall);

            station.Installers(
                destructible,
                context.ModelInstaller<CombustionModelInstaller>(),
                installer);
            station.Scenario(scenario);
            station.Ground(SurfaceKind.Concrete, station.FloorHeight);
            station.Save();
            context.Log.Info("SH-OP-01: estación lista (muro, vista, Destructible con PublishOnEveryHit, Combustion).");
        }
    }
}
