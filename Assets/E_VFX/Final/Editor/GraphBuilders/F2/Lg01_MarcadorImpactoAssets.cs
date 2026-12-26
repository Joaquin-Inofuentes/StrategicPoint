// VFXFinal · WP-20 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Composition.Installers.Game;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Controller.Game;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Showcase;
using DaVinci.VFXFinal.Showcase;
using DaVinci.VFXFinal.Showcase.Scenarios;
using DaVinci.VFXFinal.View.Game;
using UnityEngine;
using UnityEngine.Rendering;

namespace DaVinci.VFXFinal.Editor.F2
{
    /// <summary>
    /// Assets de LG-01: config de la vista, instalador, escenario, material, prefab de la vista (raíz con la vista y un
    /// quad <c>M_Quad_Camara</c> apagado) y la estación (Monitor: un maniquí enemigo que recibe disparos cada 1,2 s). Todo
    /// con prefijo <c>VFXF_</c> en los objetos y materiales. La estación es opcional: si el catálogo todavía no tiene la
    /// definición de LG-01 (la ordena WP-27), se avisa y se sigue; los demás assets quedan igual.
    /// </summary>
    public sealed class Lg01_MarcadorImpactoAssets : IEffectAssetBuilder
    {
        public const string ConfigPath = "Data/ViewConfigs/Lg01_MarcadorImpactoViewConfig.asset";
        public const string InstallerPath = "Data/Installers/Effects/Lg01_MarcadorImpactoInstaller.asset";
        public const string ScenarioPath = "Data/Scenarios/Lg01_MarcadorImpactoScenario.asset";
        public const string MaterialPath = "Materials/VFXF_LG-01_MarcadorImpacto.mat";
        public const string ViewPrefabPath = "Prefabs/Views/VFXF_Lg01_MarcadorImpactoView.prefab";
        public const string MarkerObjectName = "VFXF_Lg01_Marca";

        /// <summary>Cola de render: transparente tardío, encima de las partículas (el shader no usa profundidad).</summary>
        public const int RenderQueue = 3900;

        public string EffectCode => "LG-01";

        public int Order => 100;

        public void Build(IAssetBuildContext context)
        {
            Lg01_MarcadorImpactoViewConfig config = context.Data<Lg01_MarcadorImpactoViewConfig>(ConfigPath, c => c.ResetToDefaults());
            Lg01_MarcadorImpactoInstaller installer = context.Data<Lg01_MarcadorImpactoInstaller>(InstallerPath,
                i => i.Settings = Lg01_MarcadorImpactoControllerSettings.CreateDefault());
            Lg01_MarcadorImpactoScenarioAsset scenario = context.Data<Lg01_MarcadorImpactoScenarioAsset>(ScenarioPath, null);
            Material material = context.Material(MaterialPath, Lg01_MarcadorImpactoGraphs.ShaderRelative, m => m.renderQueue = RenderQueue);
            Mesh quad = context.Mesh("M_Quad_Camara");

            GameObject viewAsset = context.Prefab(ViewPrefabPath, () =>
            {
                var root = new GameObject("VFXF_Lg01_MarcadorImpactoView");
                var marker = new GameObject(MarkerObjectName);
                marker.transform.SetParent(root.transform, false);
                marker.AddComponent<MeshFilter>().sharedMesh = quad;
                MeshRenderer renderer = marker.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = material;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                renderer.lightProbeUsage = LightProbeUsage.Off;
                renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
                renderer.enabled = false;
                root.AddComponent<Lg01_MarcadorImpactoView>().Configure(config, renderer);
                return root;
            });

            TryBuildStation(context, viewAsset, installer, scenario);
            context.Log.Info("LG-01: vista " + viewAsset.name + ", material " + material.name + ".");
        }

        /// <summary>Instaladores de la estación: vida del maniquí, atribución de golpes (WP-11) y el efecto.</summary>
        public static InstallerAsset[] StationInstallers(IAssetBuildContext context, InstallerAsset effectInstaller)
        {
            return new InstallerAsset[]
            {
                context.ModelInstaller<VitalsModelInstaller>(),
                context.ModelInstaller<HitAttributionModelInstaller>(),
                effectInstaller,
            };
        }

        private void TryBuildStation(IAssetBuildContext context, GameObject viewAsset, InstallerAsset installer, ScenarioAsset scenario)
        {
            StationBuilder station;
            try
            {
                station = context.Station(EffectCode);
            }
            catch (Exception e)
            {
                context.Log.Warn("LG-01: sin estación todavía (" + e.Message + "); la arma WP-27 con el catálogo de 39.");
                return;
            }

            try
            {
                station.CameraAnchor(new Vector3(0f, 1.65f, -5.5f), new Vector3(0f, 1.4f, 0.2f));
                Lg0102_Mannequin.Build(context, station, "LG-01", Lg01_MarcadorImpactoScenario.ChestAnchor,
                    Lg01_MarcadorImpactoScenario.HeadAnchor);
                station.ViewPrefab(viewAsset, Vector3.zero);
                station.Installers(StationInstallers(context, installer));
                station.Scenario(scenario);
                station.Ground(SurfaceKind.Concrete, station.FloorHeight);
                station.Save();
            }
            catch
            {
                station.Discard();
                throw;
            }
        }
    }
}
