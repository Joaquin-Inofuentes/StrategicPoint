// VFXFinal · A2 · contrato v1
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
    /// Assets de SH-EL-03: el material del soldado (<c>Materials/SH-EL-03_Soldado.mat</c>, limpio, el que usa EC-04) y una
    /// variante con una herida fija en el pecho para el torso de la estación, config de la vista, instalador, la copia
    /// propia del instalador de SoldierLifecycle con los tiempos de la ficha (caída 0,8 s, sangrado 0,8 s, disolución
    /// 3,0 s), escenario, prefab de vista reutilizable (<c>Prefabs/Views/ShEl03_DisolucionView.prefab</c>, sin objetivos)
    /// y la estación: tres maniquíes de pie.
    /// </summary>
    public sealed class ShEl03_DisolucionAssets : IEffectAssetBuilder
    {
        public const string SoldierMaterialPath = "Materials/SH-EL-03_Soldado.mat";
        public const string WoundedMaterialPath = "Materials/SH-EL-03_SoldadoHerido.mat";
        public const string ViewConfigPath = "Data/ViewConfigs/ShEl03_DisolucionViewConfig.asset";
        public const string InstallerPath = "Data/Installers/Effects/ShEl03_DisolucionInstaller.asset";
        public const string LifecycleInstallerPath = "Data/Installers/Effects/ShEl03_Disolucion_SoldierLifecycle.asset";
        public const string ScenarioPath = "Data/Scenarios/ShEl03_DisolucionScenario.asset";
        public const string ViewPrefabPath = "Prefabs/Views/ShEl03_DisolucionView.prefab";

        /// <summary>Herida fija del torso en su espacio objeto (pivote en la cintura; el pecho mira a +Z local).</summary>
        public static readonly Vector4 TorsoWound = new Vector4(0.03f, 0.30f, ShOp04_SangreEscurridaAssets.ChestHalfDepth, 1f);

        private const float Spacing = 0.75f;
        private const float BodyZ = 0.2f;

        public string EffectCode => "SH-EL-03";

        public int Order => 100;

        public void Build(IAssetBuildContext context)
        {
            // 1 · Materiales: limpio (EC-04 le escribe la sangre por MPB) y herido (la herida va en el material).
            Material clean = context.Material(SoldierMaterialPath, ShEl03_DisolucionGraphs.GraphPath, SetupSoldier);
            Material wounded = context.Material(WoundedMaterialPath, ShEl03_DisolucionGraphs.GraphPath, m =>
            {
                SetupSoldier(m);
                m.SetVector("_PuntoImpacto", TorsoWound);
                m.SetFloat("_Cantidad", 1f);
                m.SetFloat("_Escurrido", 0.8f);
                m.SetFloat("_Secado", 0.3f);
            });

            // 2 · Config, instalador, ciclo de vida propio y escenario.
            ShEl03_DisolucionViewConfig config = context.Data<ShEl03_DisolucionViewConfig>(ViewConfigPath, c =>
            {
                c.Ease = ShEl03_DisolucionCurves.DefaultEase;
                c.DisableShadowsAt = ShEl03_DisolucionCurves.DefaultDisableShadowsAt;
                c.FallbackSeconds = ShEl03_DisolucionCurves.DefaultFallbackSeconds;
                c.MinWriteStep = ShEl03_DisolucionCurves.DefaultMinWriteStep;
            });
            ShEl03_DisolucionInstaller installer = context.Data<ShEl03_DisolucionInstaller>(InstallerPath,
                i => i.Settings = ShEl03_DisolucionControllerSettings.CreateDefault());
            SoldierLifecycleModelInstaller lifecycle = context.Data<SoldierLifecycleModelInstaller>(LifecycleInstallerPath, i =>
            {
                SoldierLifecycleSettings s = SoldierLifecycleSettings.CreateDefault();
                s.FallSeconds = ShEl03_DisolucionScenario.FallSeconds;
                s.BleedSeconds = ShEl03_DisolucionScenario.BleedSeconds;
                s.DissolveSeconds = ShEl03_DisolucionScenario.DissolveSeconds;
                i.SettingsAsset = null;
                i.Settings = s;
            });
            ShEl03_DisolucionScenarioAsset scenario = context.Data<ShEl03_DisolucionScenarioAsset>(ScenarioPath, null);

            // 3 · Prefab de vista reutilizable (EC-04 le agrega objetivos con StationBuilder.AddTargets).
            GameObject viewPrefab = context.Prefab(ViewPrefabPath, () =>
            {
                var root = new GameObject("ShEl03_DisolucionView");
                root.AddComponent<ShEl03_DisolucionView>().Configure(config);
                return root;
            });

            // 4 · Estación: tres maniquíes de pie mirando a la cámara, encuadre cerrado (el cuerpo tiene que ocupar área).
            StationBuilder b = context.Station(EffectCode);
            try
            {
                float floor = b.FloorHeight;
                Vector3 origin = b.ContentOrigin;
                GameObject view = b.ViewPrefab(viewPrefab, Vector3.zero);
                AddSoldier(context, b, view, clean, wounded, origin, floor, -Spacing,
                    ShEl03_DisolucionScenario.LeftSoldierAnchor, ShEl03_DisolucionScenario.LeftChestAnchor);
                AddSoldier(context, b, view, clean, wounded, origin, floor, 0f,
                    ShEl03_DisolucionScenario.SoldierAnchor, ShEl03_DisolucionScenario.ChestAnchor);
                AddSoldier(context, b, view, clean, wounded, origin, floor, Spacing,
                    ShEl03_DisolucionScenario.RightSoldierAnchor, ShEl03_DisolucionScenario.RightChestAnchor);

                b.CameraAnchor(origin + new Vector3(0f, floor + 1.0f, -2.8f), origin + new Vector3(0f, floor + 0.9f, BodyZ));
                b.Installers(context.ModelInstaller<VitalsModelInstaller>(), lifecycle, installer);
                b.Scenario(scenario);
                b.Ground(SurfaceKind.Concrete, floor);
                b.Save();
            }
            catch
            {
                b.Discard();
                throw;
            }

            context.Log.Info("SH-EL-03: estación lista (3 maniquíes, SoldierLifecycle propio 0,8/0,8/3,0).");
        }

        /// <summary>Valores del uniforme y de la sangre del cuerpo (finos, como en SH-OP-04_Cuerpo).</summary>
        public static void SetupSoldier(Material m)
        {
            m.SetColor("_ColorUniforme", ShEl03_DisolucionGraphs.UniformColor);
            m.SetColor("_ColorSecundario", ShEl03_DisolucionGraphs.SecondaryColor);
            m.SetFloat("_EscalaCamuflaje", 3f);
            m.SetFloat("_SuavidadUniforme", 0.25f);
            m.SetFloat("_EscalaRuido", 12f);
            m.SetFloat("_EscalaGradiente", 0.6f);
            m.SetFloat("_AnchoBorde", 0.06f);
            m.SetColor("_ColorBorde", ShEl03_DisolucionGraphs.EdgeColor);
            m.SetFloat("_IntensidadBorde", 1.5f);
            m.SetFloat("_EmpujeBorde", 0.05f);
            m.SetFloat("_ElevacionCeniza", 0.25f);
            m.SetFloat("_DensidadChorros", 28f);
            m.SetFloat("_LargoMaximo", 0.55f);
            m.SetFloat("_RadioMancha", 0.10f);
        }

        private static void AddSoldier(IAssetBuildContext context, StationBuilder b, GameObject view, Material clean, Material wounded,
            Vector3 origin, float floor, float x, string bodyAnchor, string chestAnchor)
        {
            Vector3 feet = origin + new Vector3(x, floor, BodyZ);
            GameObject soldier = ShOp04_SangreEscurridaAssets.BuildMannequin(context, b, bodyAnchor, clean, feet,
                Quaternion.Euler(0f, 180f, 0f), null, wounded);
            b.Entity(soldier, bodyAnchor);
            Vector3 chestCenter = feet + new Vector3(0f, ShOp04_SangreEscurridaAssets.ChestHeight, 0f);
            b.Anchor(bodyAnchor, chestCenter);
            b.Anchor(chestAnchor, chestCenter + new Vector3(-0.03f, 0.02f, -ShOp04_SangreEscurridaAssets.ChestHalfDepth));
            b.AddTargets(view, soldier);
        }
    }
}
