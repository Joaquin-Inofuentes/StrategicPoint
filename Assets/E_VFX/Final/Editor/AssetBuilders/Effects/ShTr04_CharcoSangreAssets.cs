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
using UnityEngine.Rendering.Universal;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// Assets de SH-TR-04: material plantilla del charco (<c>Materials/SH-TR-04_Charco.mat</c>; cada decal del pool usa
    /// una copia propia), config de la vista, instalador, copia propia del instalador de SoldierLifecycle (caída 1,0 s,
    /// sangrado largo), escenario, prefab del decal (<c>Prefabs/Views/ShTr04_CharcoSangre_Decal.prefab</c>), prefab de
    /// vista reutilizable (<c>Prefabs/Views/ShTr04_CharcoSangreView.prefab</c>) y la estación: maniquí tendido sobre la
    /// tarima con un escalón de 5 cm donde llega el borde del charco.
    /// </summary>
    public sealed class ShTr04_CharcoSangreAssets : IEffectAssetBuilder
    {
        public const string PoolMaterialPath = "Materials/SH-TR-04_Charco.mat";
        public const string ViewConfigPath = "Data/ViewConfigs/ShTr04_CharcoSangreViewConfig.asset";
        public const string InstallerPath = "Data/Installers/Effects/ShTr04_CharcoSangreInstaller.asset";
        public const string LifecycleInstallerPath = "Data/Installers/Effects/ShTr04_CharcoSangre_SoldierLifecycle.asset";
        public const string ScenarioPath = "Data/Scenarios/ShTr04_CharcoSangreScenario.asset";
        public const string DecalPrefabPath = "Prefabs/Views/ShTr04_CharcoSangre_Decal.prefab";
        public const string ViewPrefabPath = "Prefabs/Views/ShTr04_CharcoSangreView.prefab";

        /// <summary>Altura a la que queda el eje del maniquí tendido de espaldas (media profundidad del torso).</summary>
        public const float LyingLift = 0.11f;

        /// <summary>Rotación del maniquí tendido de espaldas, con la cabeza hacia +X.</summary>
        public static Quaternion LyingRotationTowardsX => Quaternion.LookRotation(Vector3.up, Vector3.right);

        public string EffectCode => "SH-TR-04";

        public int Order => 100;

        public void Build(IAssetBuildContext context)
        {
            // 1 · Material plantilla del decal.
            Material pool = context.Material(PoolMaterialPath, ShTr04_CharcoSangreGraphs.GraphPath, m =>
            {
                m.SetColor("_ColorSangreFresca", ShTr04_CharcoSangreGraphs.PoolFresh);
                m.SetColor("_ColorSangreSeca", ShTr04_CharcoSangreGraphs.PoolDry);
                m.SetFloat("_Irregularidad", 0.35f);
                m.SetFloat("_SuavidadBorde", 0.03f);
                m.SetFloat("_AlturaMenisco", 0.4f);
                m.SetFloat("_Opacidad", 0.95f);
                m.SetFloat("_Crecimiento", 0f);
                m.SetFloat("_Secado", 0f);
            });

            // 2 · Config (secado de 2 s en el showcase), instalador, ciclo de vida propio y escenario.
            ShTr04_CharcoSangreViewConfig config = context.Data<ShTr04_CharcoSangreViewConfig>(ViewConfigPath, c =>
            {
                c.Pool = new PoolSettings(4, ShTr04_CharcoSangreCurves.DefaultPoolMax, OverflowPolicy.RecycleOldest, 0f);
                c.DrySeconds = 2f;
                c.ProjectionDepth = ShTr04_CharcoSangreCurves.DefaultProjectionDepth;
                c.ProjectionAbove = ShTr04_CharcoSangreCurves.DefaultProjectionAbove;
                c.FadeSeconds = ShTr04_CharcoSangreCurves.DefaultFadeSeconds;
                c.MinWriteStep = ShTr04_CharcoSangreCurves.DefaultMinWriteStep;
            });
            ShTr04_CharcoSangreInstaller installer = context.Data<ShTr04_CharcoSangreInstaller>(InstallerPath,
                i =>
                {
                    // INT-3: con radio 0,6 el charco era 1,06 % del cuadro (mínimo 2 %): 0,95 m en la estación.
                    ShTr04_CharcoSangreControllerSettings s = ShTr04_CharcoSangreControllerSettings.CreateDefault();
                    s.Radius = 0.95f;
                    i.Settings = s;
                });
            SoldierLifecycleModelInstaller lifecycle = context.Data<SoldierLifecycleModelInstaller>(LifecycleInstallerPath, i =>
            {
                SoldierLifecycleSettings s = SoldierLifecycleSettings.CreateDefault();
                s.FallSeconds = ShTr04_CharcoSangreScenario.FallSeconds;
                s.BleedSeconds = ShTr04_CharcoSangreScenario.BleedSeconds;
                i.SettingsAsset = null;
                i.Settings = s;
            });
            ShTr04_CharcoSangreScenarioAsset scenario = context.Data<ShTr04_CharcoSangreScenarioAsset>(ScenarioPath, null);

            // 3 · Prefab del decal (DecalProjector + BloodPoolDecalView) y prefab de la vista de conjunto.
            GameObject decalPrefab = context.Prefab(DecalPrefabPath, () =>
            {
                var root = new GameObject("ShTr04_CharcoSangre_Decal");
                DecalProjector projector = root.AddComponent<DecalProjector>();
                projector.material = pool;   // vista previa; en runtime cada instancia pone su copia
                float size = ShTr04_CharcoSangreCurves.BoxSize(ShTr04_CharcoSangreControllerSettings.DefaultRadius);
                float depth = config.ProjectionDepth + config.ProjectionAbove;
                projector.size = new Vector3(size, size, depth);
                projector.pivot = new Vector3(0f, 0f, depth * 0.5f);
                projector.enabled = false;
                root.AddComponent<BloodPoolDecalView>().Configure(projector, pool);
                return root;
            });
            BloodPoolDecalView decal = decalPrefab.GetComponent<BloodPoolDecalView>();
            GameObject viewPrefab = context.Prefab(ViewPrefabPath, () =>
            {
                var root = new GameObject("ShTr04_CharcoSangreView");
                root.AddComponent<ShTr04_CharcoSangreView>().Configure(config, decal);
                return root;
            });

            // 4 · Estación.
            Material body = context.Load<Material>(ShOp04_SangreEscurridaAssets.BodyMaterialPath);
            Material step = context.Load<Material>(ShOp04_SangreEscurridaAssets.WallMaterialPath);
            StationBuilder b = context.Station(EffectCode);
            try
            {
                float floor = b.FloorHeight;
                Vector3 origin = b.ContentOrigin;
                Vector3 feet = origin + new Vector3(-0.75f, floor, 0.1f);

                GameObject soldier = ShOp04_SangreEscurridaAssets.BuildMannequin(context, b, "Soldado", body,
                    feet + new Vector3(0f, LyingLift, 0f), LyingRotationTowardsX, null, null);
                b.Entity(soldier, ShTr04_CharcoSangreScenario.SoldierAnchor);
                b.Anchor(ShTr04_CharcoSangreScenario.SoldierAnchor, feet + new Vector3(0.25f, 0.35f, 0f));

                // Escalón de 5 cm (M_Placa acostada, 1,6 x 1,0) al costado del cuerpo (z de +0,4 a +1,4 desde el eje): el
                // borde del charco (radio 0,48 a 0,72 alrededor de x = +1,25) lo alcanza y el decal sigue el relieve.
                b.Prop("Escalon", context.Mesh("M_Placa"), step, feet + new Vector3(1.25f, 0.025f, 0.9f),
                    new Vector3(90f, 0f, 0f), Vector3.one);

                // Encuadre en picada y cercano: el charco tiene que ocupar área (lección L4).
                b.CameraAnchor(origin + new Vector3(-0.3f, floor + 2.0f, -2.0f), origin + new Vector3(0.5f, floor, 0.3f));
                b.ViewPrefab(viewPrefab, Vector3.zero);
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

            context.Log.Info("SH-TR-04: estación lista (maniquí tendido, escalón de 5 cm, pool de " + config.Pool.Max + " decals).");
        }
    }
}
