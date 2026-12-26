// VFXFinal · WP-21 · contrato v2-SP
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Composition.Installers.Game;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Controller.Game;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Showcase;
using DaVinci.VFXFinal.Model.Game;
using DaVinci.VFXFinal.Showcase.Scenarios;
using DaVinci.VFXFinal.View.Game;
using UnityEngine;
using UnityEngine.Rendering;

namespace DaVinci.VFXFinal.Editor.F2
{
    /// <summary>
    /// Assets de LG-03: config de la vista, instalador del efecto, atribución de golpes con puntos (sólo para esta
    /// estación: el número muestra "+100"), escenario, los dos materiales, el prefab de la instancia (anillo + puntaje), el
    /// prefab del director y la estación (arena con el tirador y dos maniquíes). Va en <c>Editor/GraphBuilders/F2/</c>
    /// porque es la carpeta de la rebanada que la ficha 21 le da a WP-21.
    /// </summary>
    public sealed class Lg03_BajaConfirmadaAssets : IEffectAssetBuilder
    {
        public const string ConfigPath = "Data/ViewConfigs/Lg03_BajaConfirmadaViewConfig.asset";
        public const string InstallerPath = "Data/Installers/Effects/Lg03_BajaConfirmadaInstaller.asset";
        public const string AttributionPath = "Data/Installers/Effects/Lg03_BajaConfirmada_HitAttribution.asset";
        public const string ScenarioPath = "Data/Scenarios/Lg03_BajaConfirmadaScenario.asset";
        public const string RingMaterialPath = "Materials/LG-03_Anillo.mat";
        public const string ScoreMaterialPath = "Materials/LG-03_Puntaje.mat";
        public const string InstancePrefabPath = "Prefabs/Views/Lg03_BajaConfirmada_Instancia.prefab";
        public const string ViewPrefabPath = "Prefabs/Views/Lg03_BajaConfirmadaView.prefab";

        /// <summary>Pendiente de la rampa de la estación (grados).</summary>
        public const float RampDegrees = 14f;

        public string EffectCode => "LG-03";

        public int Order => 100;

        public void Build(IAssetBuildContext context)
        {
            // 1 · Config, instalador y escenario.
            Lg03_BajaConfirmadaViewConfig config = context.Data<Lg03_BajaConfirmadaViewConfig>(ConfigPath, c => c.ResetToDefaults());
            Lg03_BajaConfirmadaInstaller installer = context.Data<Lg03_BajaConfirmadaInstaller>(InstallerPath,
                i => i.Settings = Lg03BajaSettings.CreateDefault());
            HitAttributionModelInstaller attribution = context.Data<HitAttributionModelInstaller>(AttributionPath, i =>
            {
                HitAttributionSettings settings = HitAttributionSettings.CreateDefault();
                settings.AwardPoints = true;
                i.SettingsAsset = null;
                i.Settings = settings;
            });
            Lg03_BajaConfirmadaScenarioAsset scenario = context.Data<Lg03_BajaConfirmadaScenarioAsset>(ScenarioPath, null);

            // 2 · Materiales (invisibles hasta que la vista escribe _Opacidad).
            Material ringMaterial = context.Material(RingMaterialPath, Lg03_BajaConfirmadaGraphs.RingGraphPath, m =>
            {
                m.SetFloat(Lg03BajaView.OpacityProperty, 0f);
                m.SetFloat(Lg03BajaView.StartRadiusProperty, config.RingStartRadius);
                m.SetFloat(Lg03BajaView.EndRadiusProperty, config.RingEndRadius);
                m.SetColor(Lg03BajaView.ColorProperty, config.RingColor);
            });
            Material scoreMaterial = context.Material(ScoreMaterialPath, Lg03_BajaConfirmadaGraphs.ScoreGraphPath, m =>
            {
                m.SetFloat(Lg03BajaView.OpacityProperty, 0f);
                m.SetColor(Lg03BajaView.ColorProperty, config.ScoreColor);
            });

            // 3 · Instancia de pool: anillo en el suelo + puntaje.
            Mesh ringMesh = context.Mesh(F2MeshNames.AnilloSuelo);
            Mesh quadMesh = context.Mesh(F2MeshNames.QuadCamara);
            GameObject instanceAsset = context.Prefab(InstancePrefabPath, () =>
            {
                var root = new GameObject("VFXF_Lg03_BajaConfirmada_Instancia");
                MeshRenderer ring = Renderer(root.transform, "VFXF_Anillo", ringMesh, ringMaterial);
                MeshRenderer score = Renderer(root.transform, "VFXF_Puntaje", quadMesh, scoreMaterial);
                score.transform.localPosition = new Vector3(0f, config.ScoreBaseHeight, 0f);
                root.AddComponent<Lg03BajaView>().Configure(config, null, ring, score);
                return root;
            });

            // 4 · Director.
            Lg03BajaView instance = instanceAsset.GetComponent<Lg03BajaView>();
            GameObject viewAsset = context.Prefab(ViewPrefabPath, () =>
            {
                var root = new GameObject("VFXF_Lg03_BajaConfirmada");
                root.AddComponent<Lg03BajaView>().Configure(config, instance, null, null);
                return root;
            });

            // 5 · Estación.
            StationBuilder station = context.Station(EffectCode);
            try
            {
                BuildStation(context, station, viewAsset);
                station.Installers(context.ModelInstaller<VitalsModelInstaller>(), attribution, installer);
                station.Scenario(scenario);
                station.Ground(SurfaceKind.Concrete, station.FloorHeight);
                station.Save();
            }
            catch
            {
                station.Discard();
                throw;
            }

            context.Log.Info("LG-03: instancia " + instanceAsset.name + ", vista " + viewAsset.name + ", estación guardada.");
        }

        private static MeshRenderer Renderer(Transform parent, string name, Mesh mesh, Material material)
        {
            GameObject go = ShowcaseBuildUtil.MeshObject(parent, name, mesh, material);
            MeshRenderer renderer = go.GetComponent<MeshRenderer>();
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            return renderer;
        }

        private static void BuildStation(IAssetBuildContext context, StationBuilder station, GameObject viewAsset)
        {
            ILog log = context.Log;
            float floor = station.FloorHeight;
            station.CameraAnchor(new Vector3(0f, 3.4f, -7.5f), new Vector3(0f, 0.9f, 0.8f));
            station.Anchor(Lg03_BajaConfirmadaScenario.ShooterAnchor, new Vector3(0f, floor, -3.2f));
            station.Anchor(Lg03_BajaConfirmadaScenario.TargetAnchor, new Vector3(-1.4f, floor, 1.2f));
            Vector3 rampCenter = new Vector3(1.5f, floor + 0.25f, 0.6f);
            station.Anchor(Lg03_BajaConfirmadaScenario.SecondTargetAnchor, rampCenter);

            // Una rampa de 14° bajo el segundo maniquí, con collider: el anillo tiene que seguir la pendiente (ficha 32).
            Material ramp = ShowcaseBuildUtil.Lit("MAT_LG-03_Rampa", new Color(0.52f, 0.5f, 0.47f), log);
            GameObject rampProp = station.Prop("Rampa", context.Mesh("M_Quad"), ramp, rampCenter, new Vector3(90f - RampDegrees, 0f, 0f),
                new Vector3(3f, 3f, 1f));
            rampProp.AddComponent<MeshCollider>().sharedMesh = rampProp.GetComponent<MeshFilter>().sharedMesh;

            Material skin = ShowcaseBuildUtil.Lit("MAT_LG-03_Maniqui", new Color(0.40f, 0.42f, 0.34f), log);
            Mannequin(context, station, skin, Lg03_BajaConfirmadaScenario.TargetAnchor, new Vector3(-1.4f, floor, 1.2f));
            Mannequin(context, station, skin, Lg03_BajaConfirmadaScenario.SecondTargetAnchor, rampCenter);

            station.ViewPrefab(viewAsset, new Vector3(0f, floor, 0f));
        }

        private static void Mannequin(IAssetBuildContext context, StationBuilder station, Material skin, string key, Vector3 feet)
        {
            Transform root = ShowcaseBuildUtil.Child(station.Props, "Maniqui_" + key);
            root.localPosition = feet;
            root.localRotation = Quaternion.Euler(0f, 180f, 0f);
            Vector3 one = Vector3.one;
            station.Prop("Pelvis", context.Mesh("M_Soldado_Maniqui_Pelvis"), skin, new Vector3(0f, 0.92f, 0f), Vector3.zero, one, root);
            GameObject torso = station.Prop("Torso", context.Mesh("M_Soldado_Maniqui_Torso"), skin, new Vector3(0f, 1.02f, 0f), Vector3.zero, one, root);
            station.Prop("Cabeza", context.Mesh("M_Soldado_Maniqui_Cabeza"), skin, new Vector3(0f, 1.45f, 0f), Vector3.zero, one, root);
            station.Entity(torso, key);
        }
    }
}
