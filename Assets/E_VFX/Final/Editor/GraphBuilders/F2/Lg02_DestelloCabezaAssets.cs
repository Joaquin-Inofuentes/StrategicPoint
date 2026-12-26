// VFXFinal · WP-20 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Controller.Game;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Showcase;
using DaVinci.VFXFinal.Showcase;
using DaVinci.VFXFinal.Showcase.Scenarios;
using DaVinci.VFXFinal.View.Game;
using UnityEngine;
using UnityEngine.VFX;

namespace DaVinci.VFXFinal.Editor.F2
{
    /// <summary>
    /// Assets de LG-02: config de la vista, instalador, escenario, prefab del emisor (instancia de pool con el VFX), prefab
    /// de la vista director y la estación (Tarima: el maniquí recibe tiros a la cabeza). Prefijo <c>VFXF_</c> en objetos.
    /// La estación es opcional: si el catálogo todavía no tiene la definición de LG-02 (la ordena WP-27), se avisa y se
    /// sigue.
    /// </summary>
    public sealed class Lg02_DestelloCabezaAssets : IEffectAssetBuilder
    {
        public const string ConfigPath = "Data/ViewConfigs/Lg02_DestelloCabezaViewConfig.asset";
        public const string InstallerPath = "Data/Installers/Effects/Lg02_DestelloCabezaInstaller.asset";
        public const string ScenarioPath = "Data/Scenarios/Lg02_DestelloCabezaScenario.asset";
        public const string EmitterPrefabPath = "Prefabs/Views/VFXF_Lg02_DestelloCabeza_Emisor.prefab";
        public const string ViewPrefabPath = "Prefabs/Views/VFXF_Lg02_DestelloCabezaView.prefab";

        public string EffectCode => "LG-02";

        public int Order => 100;

        public void Build(IAssetBuildContext context)
        {
            Lg02_DestelloCabezaViewConfig config = context.Data<Lg02_DestelloCabezaViewConfig>(ConfigPath, c => c.ResetToDefaults());
            Lg02_DestelloCabezaInstaller installer = context.Data<Lg02_DestelloCabezaInstaller>(InstallerPath,
                i => i.Settings = Lg02_DestelloCabezaControllerSettings.CreateDefault());
            Lg02_DestelloCabezaScenarioAsset scenario = context.Data<Lg02_DestelloCabezaScenarioAsset>(ScenarioPath, null);

            VisualEffectAsset vfx = context.Load<VisualEffectAsset>(Lg02_DestelloCabezaGraphs.VfxRelative);
            GameObject emitterAsset = context.Prefab(EmitterPrefabPath, () =>
            {
                var root = new GameObject("VFXF_Lg02_DestelloCabeza_Emisor");
                VisualEffect effect = root.AddComponent<VisualEffect>();
                effect.visualEffectAsset = vfx;
                root.AddComponent<Lg02_DestelloCabezaView>().Configure(config, null, effect);
                return root;
            });

            Lg02_DestelloCabezaView emitter = emitterAsset.GetComponent<Lg02_DestelloCabezaView>();
            GameObject viewAsset = context.Prefab(ViewPrefabPath, () =>
            {
                var root = new GameObject("VFXF_Lg02_DestelloCabezaView");
                root.AddComponent<Lg02_DestelloCabezaView>().Configure(config, emitter, null);
                return root;
            });

            TryBuildStation(context, viewAsset, installer, scenario);
            context.Log.Info("LG-02: emisor " + emitterAsset.name + ", vista " + viewAsset.name + ".");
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
                context.Log.Warn("LG-02: sin estación todavía (" + e.Message + "); la arma WP-27 con el catálogo de 39.");
                return;
            }

            try
            {
                station.CameraAnchor(new Vector3(0.8f, 1.9f, -4.2f), new Vector3(0f, 1.75f, 0.2f));
                Lg0102_Mannequin.Build(context, station, "LG-02", Lg02_DestelloCabezaScenario.ChestAnchor,
                    Lg02_DestelloCabezaScenario.HeadAnchor);
                station.ViewPrefab(viewAsset, Vector3.zero);
                station.Installers(Lg01_MarcadorImpactoAssets.StationInstallers(context, installer));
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
