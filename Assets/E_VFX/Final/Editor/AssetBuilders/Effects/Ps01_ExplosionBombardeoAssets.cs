// VFXFinal · A6 · contrato v1
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Showcase;
using DaVinci.VFXFinal.Model;
using DaVinci.VFXFinal.Showcase.Scenarios;
using DaVinci.VFXFinal.View.Effects;
using UnityEngine;
using UnityEngine.VFX;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// Assets de PS-01: config de la vista, instalador, copias propias del BombardmentModel (primer impacto a 0,8 s) y del
    /// GrenadeModel (fragmentación con potencia 0,5), escenario, prefabs del emisor (instancia de pool con el VFX), de la luz
    /// de destello y de la vista director (reutilizable por EC-01 y EC-02), y la estación (tarima de tierra, parche de
    /// concreto para la granada y una vara de 3 m como referencia de altura). Ola 5: la estación instala también el
    /// WindModel compartido (el escenario pide viento a los 0,1 s) para que la columna de humo se incline (REV-B §16).
    /// </summary>
    public sealed class Ps01_ExplosionBombardeoAssets : IEffectAssetBuilder
    {
        public const string ConfigPath = "Data/ViewConfigs/Ps01_ExplosionBombardeoViewConfig.asset";
        public const string InstallerPath = "Data/Installers/Effects/Ps01_ExplosionBombardeoInstaller.asset";
        public const string BombardmentPath = "Data/Installers/Effects/Ps01_ExplosionBombardeo_Bombardment.asset";
        public const string GrenadePath = "Data/Installers/Effects/Ps01_ExplosionBombardeo_Grenade.asset";
        public const string ScenarioPath = "Data/Scenarios/Ps01_ExplosionBombardeoScenario.asset";
        public const string EmitterPrefabPath = "Prefabs/Views/Ps01_ExplosionBombardeo_Emisor.prefab";
        public const string LightPrefabPath = "Prefabs/Views/Ps01_ExplosionBombardeo_Luz.prefab";
        public const string ViewPrefabPath = "Prefabs/Views/Ps01_ExplosionBombardeoView.prefab";

        /// <summary>Punto del proyectil sobre el piso (local de la estación, sin FloorHeight).</summary>
        public static readonly Vector3 ImpactAboveFloor = new Vector3(-0.4f, 0f, 0.4f);

        /// <summary>Punto de la granada: 1,5 m a la derecha del proyectil, sobre el parche de concreto.</summary>
        public static readonly Vector3 GrenadeAboveFloor = new Vector3(1.1f, 0f, 0.1f);

        /// <summary>Vara de referencia (3 m) a la izquierda y atrás.</summary>
        public static readonly Vector3 PoleAboveFloor = new Vector3(-1.9f, 0f, 1.2f);

        public const float PoleHeight = 3f;

        public string EffectCode => "PS-01";

        public int Order => 100;

        public void Build(IAssetBuildContext context)
        {
            // 1 · Config de la vista.
            Ps01_ExplosionBombardeoViewConfig config = context.Data<Ps01_ExplosionBombardeoViewConfig>(ConfigPath, c => c.ResetToDefaults());

            // 2 · Instalador del efecto y copias propias de los modelos.
            Ps01_ExplosionBombardeoInstaller installer = context.Data<Ps01_ExplosionBombardeoInstaller>(InstallerPath,
                i => i.Settings = Ps01_ExplosionBombardeoControllerSettings.CreateDefault());
            BombardmentModelInstaller bombardment = context.Data<BombardmentModelInstaller>(BombardmentPath, i =>
            {
                BombardmentSettings settings = BombardmentSettings.CreateDefault();
                settings.FirstImpactDelaySeconds = Ps01_ExplosionBombardeoScenario.ShellImpactSeconds;
                settings.ShellPower01 = 1f;
                i.SettingsAsset = null;
                i.Settings = settings;
            });
            GrenadeModelInstaller grenade = context.Data<GrenadeModelInstaller>(GrenadePath, i =>
            {
                GrenadeSettings settings = GrenadeSettings.CreateDefault();
                settings.FragmentationPower01 = 0.5f;
                settings.MaxBounces = 0;
                i.SettingsAsset = null;
                i.Settings = settings;
            });

            // 3 · Escenario.
            Ps01_ExplosionBombardeoScenarioAsset scenario = context.Data<Ps01_ExplosionBombardeoScenarioAsset>(ScenarioPath, null);

            // 4 · Emisor (instancia de pool): VisualEffect con el .vfx de la rebanada + la vista en papel de emisor.
            VisualEffectAsset vfx = context.Load<VisualEffectAsset>(Ps01_ExplosionBombardeoGraphs.VfxRelative);
            GameObject emitterAsset = context.Prefab(EmitterPrefabPath, () =>
            {
                var root = new GameObject("Ps01_ExplosionBombardeo_Emisor");
                VisualEffect effect = root.AddComponent<VisualEffect>();
                effect.visualEffectAsset = vfx;
                root.AddComponent<Ps01_ExplosionBombardeoView>().Configure(config, null, null, effect);
                return root;
            });

            // 5 · Luz de destello (pool aparte).
            GameObject lightAsset = context.Prefab(LightPrefabPath, () =>
            {
                var root = new GameObject("Ps01_ExplosionBombardeo_Luz");
                Light point = root.AddComponent<Light>();
                point.type = LightType.Point;
                point.shadows = LightShadows.None;
                point.range = config.LightRange;
                point.color = config.LightColor;
                point.intensity = 0f;
                point.enabled = false;
                root.AddComponent<ExplosionLightView>().Configure(point);
                return root;
            });

            // 6 · Vista director (la de la estación y la que reutilizan EC-01 y EC-02 por ruta).
            Ps01_ExplosionBombardeoView emitter = emitterAsset.GetComponent<Ps01_ExplosionBombardeoView>();
            ExplosionLightView flash = lightAsset.GetComponent<ExplosionLightView>();
            GameObject viewAsset = context.Prefab(ViewPrefabPath, () =>
            {
                var root = new GameObject("Ps01_ExplosionBombardeoView");
                root.AddComponent<Ps01_ExplosionBombardeoView>().Configure(config, emitter, flash, null);
                return root;
            });

            // 7 · Estación.
            StationBuilder station = context.Station(EffectCode);
            try
            {
                BuildStation(context, station, viewAsset);
                station.Installers(bombardment, grenade, context.ModelInstaller<WindModelInstaller>(), installer);
                station.Scenario(scenario);
                station.Ground(SurfaceKind.Dirt, station.FloorHeight);
                station.Save();
            }
            catch
            {
                station.Discard();
                throw;
            }

            context.Log.Info("PS-01: emisor " + emitterAsset.name + ", luz " + lightAsset.name + ", vista " + viewAsset.name + ", estación guardada.");
        }

        private static void BuildStation(IAssetBuildContext context, StationBuilder station, GameObject viewAsset)
        {
            ILog log = context.Log;
            float floor = station.FloorHeight;

            // Encuadre más alejado y alto que el estándar: el humo pasa los 3 m.
            station.CameraAnchor(new Vector3(0.2f, 2.4f, -8.6f), new Vector3(0f, 1.6f, 0.4f));
            station.Anchor(Ps01_ExplosionBombardeoScenario.ImpactAnchor, ImpactAboveFloor + new Vector3(0f, floor, 0f));
            station.Anchor(Ps01_ExplosionBombardeoScenario.GrenadeAnchor, GrenadeAboveFloor + new Vector3(0f, floor, 0f));

            // Suelo de tierra y parche de concreto (quads de la forja tendidos en el piso).
            Material dirt = ShowcaseBuildUtil.Lit("MAT_PS-01_Tierra", new Color(0.36f, 0.28f, 0.2f), log);
            station.Prop("Tierra", context.Mesh("M_Quad"), dirt, new Vector3(0f, floor + 0.002f, 0.3f), new Vector3(90f, 0f, 0f), new Vector3(5.8f, 5.4f, 1f));
            Material concrete = ShowcaseBuildUtil.Lit("MAT_PS-01_Concreto", new Color(0.6f, 0.6f, 0.58f), log);
            station.Prop("ParcheConcreto", context.Mesh("M_Quad"), concrete, GrenadeAboveFloor + new Vector3(0f, floor + 0.004f, 0f),
                new Vector3(90f, 0f, 0f), new Vector3(1.4f, 1.4f, 1f));

            // Vara de 3 m (cajón estirado, base en el piso) con marcas cada metro; la de 3 m en rojo.
            Material pole = ShowcaseBuildUtil.Lit("MAT_PS-01_Vara", new Color(0.85f, 0.85f, 0.8f), log);
            Material mark = ShowcaseBuildUtil.Lit("MAT_PS-01_Marca", new Color(0.8f, 0.1f, 0.08f), log);
            Mesh box = context.Mesh("M_Cajon");   // 0,7 x 0,5 x 0,5, base centrada
            Vector3 poleBase = PoleAboveFloor + new Vector3(0f, floor, 0f);
            station.Prop("Vara3m", box, pole, poleBase, Vector3.zero, new Vector3(0.1f, PoleHeight / 0.5f, 0.1f));
            for (int meter = 1; meter <= 3; meter++)
            {
                station.Prop("Marca" + meter + "m", box, meter == 3 ? mark : pole, poleBase + new Vector3(0f, meter - 0.03f, 0f), Vector3.zero,
                    new Vector3(0.4f, 0.12f, 0.3f));
            }

            // Vista director apoyada en el piso (su altura es el suelo de las chispas).
            station.ViewPrefab(viewAsset, new Vector3(0f, floor, 0f));
        }
    }
}
