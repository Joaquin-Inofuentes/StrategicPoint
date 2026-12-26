// VFXFinal · A6 · contrato v1
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Showcase;
using DaVinci.VFXFinal.Showcase.Scenarios;
using DaVinci.VFXFinal.View.Effects;
using UnityEngine;
using UnityEngine.VFX;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// Assets de EX-01: config de la vista, instalador, escenario, prefab del emisor (VFX + luz chica, instancia de pool),
    /// prefab de la vista (reutilizable por EC-01) y la estación (tarima, vara de 4 m y dos bengalas en el piso). Suma
    /// WindModelInstaller (compartido) porque el escenario cambia el viento y el seed sólo declara SignalSmoke.
    /// </summary>
    public sealed class Ex01_HumoBengalaAssets : IEffectAssetBuilder
    {
        public const string ConfigPath = "Data/ViewConfigs/Ex01_HumoBengalaViewConfig.asset";
        public const string InstallerPath = "Data/Installers/Effects/Ex01_HumoBengalaInstaller.asset";
        public const string ScenarioPath = "Data/Scenarios/Ex01_HumoBengalaScenario.asset";
        public const string EmitterPrefabPath = "Prefabs/Views/Ex01_HumoBengala_Emisor.prefab";
        public const string ViewPrefabPath = "Prefabs/Views/Ex01_HumoBengalaView.prefab";

        /// <summary>Bengalas sobre el piso (local de la estación, sin FloorHeight).</summary>
        public static readonly Vector3 FlareAAboveFloor = new Vector3(-0.9f, 0f, 0.4f);
        public static readonly Vector3 FlareBAboveFloor = new Vector3(1f, 0f, 0f);

        /// <summary>Vara de referencia (4 m) atrás a la izquierda.</summary>
        public static readonly Vector3 PoleAboveFloor = new Vector3(-2f, 0f, 1.4f);

        public const float PoleHeight = 4f;

        public string EffectCode => "EX-01";

        public int Order => 100;

        public void Build(IAssetBuildContext context)
        {
            // 1 · Config, instalador y escenario.
            Ex01_HumoBengalaViewConfig config = context.Data<Ex01_HumoBengalaViewConfig>(ConfigPath, c => c.ResetToDefaults());
            Ex01_HumoBengalaInstaller installer = context.Data<Ex01_HumoBengalaInstaller>(InstallerPath, null);
            Ex01_HumoBengalaScenarioAsset scenario = context.Data<Ex01_HumoBengalaScenarioAsset>(ScenarioPath, null);

            // 2 · Emisor (instancia de pool): VisualEffect + luz puntual chica (apagada hasta que la bengala prende).
            VisualEffectAsset vfx = context.Load<VisualEffectAsset>(Ex01_HumoBengalaGraphs.VfxRelative);
            GameObject emitterAsset = context.Prefab(EmitterPrefabPath, () =>
            {
                var root = new GameObject("Ex01_HumoBengala_Emisor");
                VisualEffect effect = root.AddComponent<VisualEffect>();
                effect.visualEffectAsset = vfx;
                Transform lightTransform = ShowcaseBuildUtil.Child(root.transform, "Luz");
                lightTransform.localPosition = new Vector3(0f, 0.3f, 0f);
                Light point = lightTransform.gameObject.AddComponent<Light>();
                point.type = LightType.Point;
                point.shadows = LightShadows.None;
                point.range = config.LightRange;
                point.intensity = 0f;
                point.enabled = false;
                root.AddComponent<SignalSmokeEmitterView>().Configure(effect, point);
                return root;
            });

            // 3 · Vista (la de la estación y la que reutiliza EC-01 por ruta).
            SignalSmokeEmitterView emitter = emitterAsset.GetComponent<SignalSmokeEmitterView>();
            GameObject viewAsset = context.Prefab(ViewPrefabPath, () =>
            {
                var root = new GameObject("Ex01_HumoBengalaView");
                root.AddComponent<Ex01_HumoBengalaView>().Configure(config, emitter);
                return root;
            });

            // 4 · Estación.
            StationBuilder station = context.Station(EffectCode);
            try
            {
                BuildStation(context, station, viewAsset);
                station.Installers(
                    context.ModelInstaller<SignalSmokeModelInstaller>(),
                    context.ModelInstaller<WindModelInstaller>(),
                    installer);
                station.Scenario(scenario);
                station.Ground(SurfaceKind.Dirt, station.FloorHeight);
                station.Save();
            }
            catch
            {
                station.Discard();
                throw;
            }

            context.Log.Info("EX-01: emisor " + emitterAsset.name + ", vista " + viewAsset.name + ", estación guardada.");
        }

        private static void BuildStation(IAssetBuildContext context, StationBuilder station, GameObject viewAsset)
        {
            ILog log = context.Log;
            float floor = station.FloorHeight;

            // Encuadre alto: la columna pasa los 4 m.
            station.CameraAnchor(new Vector3(0f, 2.6f, -9f), new Vector3(0f, 2.1f, 0.3f));
            station.Anchor(Ex01_HumoBengalaScenario.FlareA, FlareAAboveFloor + new Vector3(0f, floor, 0f));
            station.Anchor(Ex01_HumoBengalaScenario.FlareB, FlareBAboveFloor + new Vector3(0f, floor, 0f));

            // Suelo de tierra.
            Material dirt = ShowcaseBuildUtil.Lit("MAT_EX-01_Tierra", new Color(0.34f, 0.3f, 0.24f), log);
            station.Prop("Tierra", context.Mesh("M_Quad"), dirt, new Vector3(0f, floor + 0.002f, 0.3f), new Vector3(90f, 0f, 0f), new Vector3(5.8f, 5.4f, 1f));

            // Las dos bengalas: un tubito (granada de la forja estirada) en cada ancla.
            Material casing = ShowcaseBuildUtil.Lit("MAT_EX-01_Bengala", new Color(0.25f, 0.25f, 0.27f), log);
            Mesh tube = context.Mesh("M_Granada");   // 8,5 x 10,6 x 8,4 cm
            station.Prop("BengalaA", tube, casing, FlareAAboveFloor + new Vector3(0f, floor + 0.07f, 0f), Vector3.zero, new Vector3(0.7f, 1.3f, 0.7f));
            station.Prop("BengalaB", tube, casing, FlareBAboveFloor + new Vector3(0f, floor + 0.07f, 0f), Vector3.zero, new Vector3(0.7f, 1.3f, 0.7f));

            // Vara de 4 m (cajón estirado, base en el piso) con marcas cada metro; la de 4 m roja.
            Material pole = ShowcaseBuildUtil.Lit("MAT_EX-01_Vara", new Color(0.85f, 0.85f, 0.8f), log);
            Material mark = ShowcaseBuildUtil.Lit("MAT_EX-01_Marca", new Color(0.8f, 0.1f, 0.08f), log);
            Mesh box = context.Mesh("M_Cajon");   // 0,7 x 0,5 x 0,5, base centrada
            Vector3 poleBase = PoleAboveFloor + new Vector3(0f, floor, 0f);
            station.Prop("Vara4m", box, pole, poleBase, Vector3.zero, new Vector3(0.1f, PoleHeight / 0.5f, 0.1f));
            for (int meter = 1; meter <= 4; meter++)
            {
                station.Prop("Marca" + meter + "m", box, meter == 4 ? mark : pole, poleBase + new Vector3(0f, meter - 0.03f, 0f), Vector3.zero,
                    new Vector3(0.4f, 0.12f, 0.3f));
            }

            station.ViewPrefab(viewAsset, new Vector3(0f, floor, 0f));
        }
    }
}
