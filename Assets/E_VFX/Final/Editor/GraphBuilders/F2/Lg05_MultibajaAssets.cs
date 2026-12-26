// VFXFinal · WP-21 · contrato v2-SP
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Composition.Installers.Game;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Controller.Game;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Showcase;
using DaVinci.VFXFinal.Showcase.Scenarios;
using DaVinci.VFXFinal.View.Game;
using TMPro;
using UnityEngine;
using UnityEngine.VFX;

namespace DaVinci.VFXFinal.Editor.F2
{
    /// <summary>
    /// Assets de LG-05: config de la vista, instalador, escenario, prefab del emisor (instancia de pool con el VFX), prefab
    /// del director (con el cartel TextMeshPro) y la estación (arena con el tirador y tres maniquíes). En
    /// <c>Editor/GraphBuilders/F2/</c>, la carpeta de la rebanada.
    /// </summary>
    public sealed class Lg05_MultibajaAssets : IEffectAssetBuilder
    {
        public const string ConfigPath = "Data/ViewConfigs/Lg05_MultibajaViewConfig.asset";
        public const string InstallerPath = "Data/Installers/Effects/Lg05_MultibajaInstaller.asset";
        public const string ScenarioPath = "Data/Scenarios/Lg05_MultibajaScenario.asset";
        public const string EmitterPrefabPath = "Prefabs/Views/Lg05_Multibaja_Emisor.prefab";
        public const string ViewPrefabPath = "Prefabs/Views/Lg05_MultibajaView.prefab";

        /// <summary>Tamaño de letra del cartel con escala 1 (la vista lo escala al alto pedido en la config).</summary>
        public const float BannerFontSize = 10f;

        public string EffectCode => "LG-05";

        public int Order => 100;

        public void Build(IAssetBuildContext context)
        {
            Lg05_MultibajaViewConfig config = context.Data<Lg05_MultibajaViewConfig>(ConfigPath, c => c.ResetToDefaults());
            Lg05_MultibajaInstaller installer = context.Data<Lg05_MultibajaInstaller>(InstallerPath,
                i => i.Settings = Lg05MultibajaSettings.CreateDefault());
            Lg05_MultibajaScenarioAsset scenario = context.Data<Lg05_MultibajaScenarioAsset>(ScenarioPath, null);

            VisualEffectAsset vfx = context.Load<VisualEffectAsset>(Lg05_MultibajaGraphs.VfxRelative);
            GameObject emitterAsset = context.Prefab(EmitterPrefabPath, () =>
            {
                var root = new GameObject("VFXF_Lg05_Multibaja_Emisor");
                VisualEffect effect = root.AddComponent<VisualEffect>();
                effect.visualEffectAsset = vfx;
                root.AddComponent<Lg05MultibajaView>().Configure(config, null, null, effect);
                return root;
            });

            Lg05MultibajaView emitter = emitterAsset.GetComponent<Lg05MultibajaView>();
            GameObject viewAsset = context.Prefab(ViewPrefabPath, () =>
            {
                var root = new GameObject("VFXF_Lg05_Multibaja");
                var bannerObject = new GameObject("VFXF_Cartel");
                bannerObject.transform.SetParent(root.transform, false);
                TextMeshPro banner = bannerObject.AddComponent<TextMeshPro>();
                banner.text = string.Empty;
                banner.fontSize = BannerFontSize;
                banner.alignment = TextAlignmentOptions.Center;
                banner.color = config.BannerColor;
                banner.rectTransform.sizeDelta = new Vector2(40f, 6f);
                banner.enabled = false;
                root.AddComponent<Lg05MultibajaView>().Configure(config, emitter, banner, null);
                return root;
            });

            StationBuilder station = context.Station(EffectCode);
            try
            {
                BuildStation(context, station, viewAsset);
                station.Installers(
                    context.ModelInstaller<VitalsModelInstaller>(),
                    context.ModelInstaller<HitAttributionModelInstaller>(),
                    context.ModelInstaller<StreakMirrorModelInstaller>(),
                    installer);
                station.Scenario(scenario);
                station.Ground(SurfaceKind.Concrete, station.FloorHeight);
                station.Save();
            }
            catch
            {
                station.Discard();
                throw;
            }

            context.Log.Info("LG-05: emisor " + emitterAsset.name + ", vista " + viewAsset.name + ", estación guardada.");
        }

        private static void BuildStation(IAssetBuildContext context, StationBuilder station, GameObject viewAsset)
        {
            ILog log = context.Log;
            float floor = station.FloorHeight;
            station.CameraAnchor(new Vector3(0f, 3f, -8f), new Vector3(0f, 1.1f, 0.8f));
            station.Anchor(Lg05_MultibajaScenario.ShooterAnchor, new Vector3(0f, floor, -3.5f));
            Material skin = ShowcaseBuildUtil.Lit("MAT_LG-05_Maniqui", new Color(0.40f, 0.42f, 0.34f), log);
            for (int i = 0; i < Lg05_MultibajaScenario.TargetAnchors.Length; i++)
            {
                string key = Lg05_MultibajaScenario.TargetAnchors[i];
                var feet = new Vector3(-2f + 2f * i, floor, 1.2f + (i == 1 ? 0.6f : 0f));
                station.Anchor(key, feet);
                Transform root = ShowcaseBuildUtil.Child(station.Props, "Maniqui_" + key);
                root.localPosition = feet;
                root.localRotation = Quaternion.Euler(0f, 180f, 0f);
                Vector3 one = Vector3.one;
                station.Prop("Pelvis", context.Mesh("M_Soldado_Maniqui_Pelvis"), skin, new Vector3(0f, 0.92f, 0f), Vector3.zero, one, root);
                GameObject torso = station.Prop("Torso", context.Mesh("M_Soldado_Maniqui_Torso"), skin, new Vector3(0f, 1.02f, 0f), Vector3.zero, one, root);
                station.Prop("Cabeza", context.Mesh("M_Soldado_Maniqui_Cabeza"), skin, new Vector3(0f, 1.45f, 0f), Vector3.zero, one, root);
                station.Entity(torso, key);
            }

            station.ViewPrefab(viewAsset, new Vector3(0f, floor, 0f));
        }
    }
}
