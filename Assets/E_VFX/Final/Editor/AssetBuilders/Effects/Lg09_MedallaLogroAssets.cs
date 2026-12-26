// VFXFinal · WP-23 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Composition.Installers.Game;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Controller.Game;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.F2;
using DaVinci.VFXFinal.Editor.Showcase;
using DaVinci.VFXFinal.Showcase.Scenarios;
using DaVinci.VFXFinal.View.Game;
using TMPro;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// Assets de LG-09: material <c>Materials/VFXF_LG-09_Medalla.mat</c> (opaco con luz), dos configs de vista (la del
    /// juego, que cuelga de la cámara arriba a la derecha, y la de la tarima, quieta y grande), instalador, escenario,
    /// prefab de vista (<c>M_Medalla</c> de WP-17 + nombre en TextMeshPro) y la estación: tarima con la medalla a la altura
    /// de la vista y los modelos reales de WP-11 que necesitan las recetas (vida, atribución, racha, objetivos,
    /// destruibles, logros). La estación necesita la definición LG-09 en el catálogo (WP-27).
    /// </summary>
    public sealed class Lg09_MedallaLogroAssets : IEffectAssetBuilder
    {
        public const string MaterialPath = "Materials/VFXF_LG-09_Medalla.mat";
        public const string ViewConfigPath = "Data/ViewConfigs/Lg09_MedallaLogroViewConfig.asset";
        public const string StageConfigPath = "Data/ViewConfigs/Lg09_MedallaLogroViewConfig_Tarima.asset";
        public const string InstallerPath = "Data/Installers/Effects/Lg09_MedallaLogroInstaller.asset";
        public const string ScenarioPath = "Data/Scenarios/Lg09_MedallaLogroScenario.asset";
        public const string ViewPrefabPath = "Prefabs/Views/Lg09_MedallaLogroView.prefab";
        public const string MedalMeshName = "M_Medalla";

        /// <summary>Diámetro de la medalla en la tarima (m).</summary>
        public const float StageDiameter = 1.1f;

        public string EffectCode => "LG-09";

        public int Order => 100;

        public void Build(IAssetBuildContext context)
        {
            // 1 · Material y malla (si la forja F2 de WP-17 no corrió, se corre acá).
            Material material = context.Material(MaterialPath, Lg09_MedallaLogroGraphs.GraphPath, SetupMaterial);
            Mesh medal = MedalMesh(context);

            // 2 · Configs, instalador y escenario.
            Lg09_MedallaLogroViewConfig config = context.Data<Lg09_MedallaLogroViewConfig>(ViewConfigPath, c => c.FollowCamera = true);
            Lg09_MedallaLogroViewConfig stage = context.Data<Lg09_MedallaLogroViewConfig>(StageConfigPath, c =>
            {
                c.FollowCamera = false;
                c.LabelSize = 2.3f;
            });
            Lg09_MedallaLogroInstaller installer = context.Data<Lg09_MedallaLogroInstaller>(InstallerPath,
                i => i.Settings = Lg09_MedallaLogroControllerSettings.CreateDefault());
            Lg09_MedallaLogroScenarioAsset scenario = context.Data<Lg09_MedallaLogroScenarioAsset>(ScenarioPath, null);

            // 3 · Prefab de vista: raíz con la vista, hijo que se mueve (medalla + nombre).
            GameObject viewPrefab = context.Prefab(ViewPrefabPath, () => BuildView(config, medal, material));

            if (context.Definition(EffectCode) == null)
            {
                context.Log.Warn("LG-09: no hay definición en el catálogo (falta el catálogo de 39, WP-27); no se arma la estación.");
                return;
            }

            // 4 · Estación: la medalla grande y quieta sobre la tarima, mirando a la cámara.
            StationBuilder b = context.Station(EffectCode);
            try
            {
                float floor = b.FloorHeight;
                Vector3 origin = b.ContentOrigin;
                GameObject view = b.ViewPrefab(viewPrefab, origin + new Vector3(0f, floor + 1.4f, 0.4f));
                ConfigureForStage(view, stage);
                b.CameraAnchor(origin + new Vector3(0f, floor + 1.5f, -3.2f), origin + new Vector3(-0.4f, floor + 1.35f, 0.4f));
                b.Installers(
                    context.ModelInstaller<VitalsMirrorModelInstaller>(),
                    context.ModelInstaller<HitAttributionModelInstaller>(),
                    context.ModelInstaller<StreakMirrorModelInstaller>(),
                    context.ModelInstaller<ObjectiveMirrorModelInstaller>(),
                    context.ModelInstaller<DestructibleMirrorModelInstaller>(),
                    context.ModelInstaller<AchievementModelInstaller>(),
                    installer);
                b.Scenario(scenario);
                b.Ground(SurfaceKind.Wood, floor);
                b.Save();
            }
            catch
            {
                b.Discard();
                throw;
            }

            context.Log.Info("LG-09: estación lista (tarima, 12 logros en 3 vueltas con los modelos de WP-11).");
        }

        /// <summary>Valores de diseño del material (los mismos que el grafo por defecto).</summary>
        public static void SetupMaterial(Material m)
        {
            m.SetColor("_ColorBronce", Lg09_MedallaLogroMath.DefaultBronze);
            m.SetColor("_ColorPlata", Lg09_MedallaLogroMath.DefaultSilver);
            m.SetColor("_ColorOro", Lg09_MedallaLogroMath.DefaultGold);
            m.SetFloat("_Metalico", 0.95f);
            m.SetFloat("_SuavidadBase", 0.72f);
            m.SetFloat("_ProfundidadRelieve", 0.04f);
            m.SetFloat("_BrilloBarrido", 1.6f);
            m.SetFloat("_AnchoBarrido", 0.22f);
            m.SetColor("_ColorBordeAparicion", Lg09_MedallaLogroGraphs.EdgeGlow);
            m.SetFloat("_AnchoBorde", 0.06f);
            m.SetFloat("_EscalaRuido", 9f);
            m.SetFloat("_Nivel", 2f);
            m.SetFloat("_Emblema", 0f);
            m.SetFloat("_Giro", 0f);
            m.SetFloat("_Aparicion", 1f);
            m.SetFloat("_Barrido", 0f);
        }

        private static GameObject BuildView(Lg09_MedallaLogroViewConfig config, Mesh medal, Material material)
        {
            var root = new GameObject("VFXF_LG09_MedallaLogro");
            var mover = new GameObject("VFXF_Medalla");
            mover.transform.SetParent(root.transform, false);

            var disc = new GameObject("VFXF_Moneda");
            disc.transform.SetParent(mover.transform, false);
            disc.AddComponent<MeshFilter>().sharedMesh = medal;
            MeshRenderer renderer = disc.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.enabled = false;

            var labelObject = new GameObject("VFXF_NombreLogro");
            labelObject.transform.SetParent(mover.transform, false);
            labelObject.transform.localPosition = config.LabelOffset;
            TextMeshPro label = labelObject.AddComponent<TextMeshPro>();
            label.text = string.Empty;
            label.fontSize = config.LabelSize;
            label.alignment = TextAlignmentOptions.Right;
            label.rectTransform.pivot = new Vector2(1f, 0.5f);
            label.rectTransform.sizeDelta = new Vector2(4f, 0.6f);
            label.color = new Color(1f, 0.95f, 0.85f, 1f);
            labelObject.SetActive(false);

            root.AddComponent<Lg09_MedallaLogroView>().Configure(config, mover.transform, renderer, label);
            return root;
        }

        private static void ConfigureForStage(GameObject view, Lg09_MedallaLogroViewConfig stage)
        {
            Lg09_MedallaLogroView component = view.GetComponent<Lg09_MedallaLogroView>();
            Transform mover = view.transform.Find("VFXF_Medalla");
            Renderer renderer = mover != null ? mover.GetComponentInChildren<MeshRenderer>(true) : null;
            TextMeshPro label = mover != null ? mover.GetComponentInChildren<TextMeshPro>(true) : null;
            if (component == null || mover == null)
            {
                throw new InvalidOperationException("LG-09: el prefab de vista no tiene la estructura esperada (VFXF_Medalla).");
            }

            mover.localScale = Vector3.one * StageDiameter;
            if (label != null)
            {
                label.fontSize = stage.LabelSize;
            }

            component.Configure(stage, mover, renderer, label);
        }

        private static Mesh MedalMesh(IAssetBuildContext context)
        {
            try
            {
                return context.Mesh(MedalMeshName);
            }
            catch (Exception)
            {
                context.Log.Warn("LG-09: falta " + MedalMeshName + "; se corre la forja de mallas F2 (F2Assets.BuildMeshes).");
                F2Assets.BuildMeshes(context.Log);
                return context.Mesh(MedalMeshName);
            }
        }
    }
}
