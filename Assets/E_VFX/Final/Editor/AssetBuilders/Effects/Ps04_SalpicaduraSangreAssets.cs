// VFXFinal · A6 · contrato v1
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Showcase;
using DaVinci.VFXFinal.Showcase.Scenarios;
using DaVinci.VFXFinal.View.Effects;
using UnityEngine;
using UnityEngine.VFX;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// Assets de PS-04: config de la vista, instalador, escenario, prefab del emisor (instancia de pool con el VFX),
    /// prefab de la vista director (reutilizable por EC-04) y la estación (tarima con piso claro, pared de fondo y un
    /// maniquí armado con las mallas de la forja).
    /// </summary>
    public sealed class Ps04_SalpicaduraSangreAssets : IEffectAssetBuilder
    {
        public const string ConfigPath = "Data/ViewConfigs/Ps04_SalpicaduraSangreViewConfig.asset";
        public const string InstallerPath = "Data/Installers/Effects/Ps04_SalpicaduraSangreInstaller.asset";
        public const string ScenarioPath = "Data/Scenarios/Ps04_SalpicaduraSangreScenario.asset";
        public const string EmitterPrefabPath = "Prefabs/Views/Ps04_SalpicaduraSangre_Emisor.prefab";
        public const string ViewPrefabPath = "Prefabs/Views/Ps04_SalpicaduraSangreView.prefab";

        /// <summary>Pies del maniquí (local de la estación, sobre la tarima). Mira a la cámara (-Z).</summary>
        public static readonly Vector3 MannequinFeet = new Vector3(0f, StationBuilder.TarimaHeight, 0.2f);

        /// <summary>Punto de impacto: el frente del pecho del maniquí.</summary>
        public static readonly Vector3 ChestLocal = new Vector3(0f, StationBuilder.TarimaHeight + 1.25f, 0.09f);

        public string EffectCode => "PS-04";

        public int Order => 100;

        public void Build(IAssetBuildContext context)
        {
            // 1 · Config de la vista.
            Ps04_SalpicaduraSangreViewConfig config = context.Data<Ps04_SalpicaduraSangreViewConfig>(ConfigPath, c => c.ResetToDefaults());

            // 2 · Instalador del efecto (ajustes del controller).
            Ps04_SalpicaduraSangreInstaller installer = context.Data<Ps04_SalpicaduraSangreInstaller>(InstallerPath,
                i => i.Settings = Ps04_SalpicaduraSangreControllerSettings.CreateDefault());

            // 3 · Escenario.
            Ps04_SalpicaduraSangreScenarioAsset scenario = context.Data<Ps04_SalpicaduraSangreScenarioAsset>(ScenarioPath, null);

            // 4 · Emisor (instancia de pool): VisualEffect con el .vfx de la rebanada + la vista en papel de emisor.
            VisualEffectAsset vfx = context.Load<VisualEffectAsset>(Ps04_SalpicaduraSangreGraphs.VfxRelative);
            GameObject emitterAsset = context.Prefab(EmitterPrefabPath, () =>
            {
                var root = new GameObject("Ps04_SalpicaduraSangre_Emisor");
                VisualEffect effect = root.AddComponent<VisualEffect>();
                effect.visualEffectAsset = vfx;
                root.AddComponent<Ps04_SalpicaduraSangreView>().Configure(config, null, effect);
                return root;
            });

            // 5 · Vista director (la que va en la estación y la que reutiliza EC-04 por ruta).
            Ps04_SalpicaduraSangreView emitter = emitterAsset.GetComponent<Ps04_SalpicaduraSangreView>();
            GameObject viewAsset = context.Prefab(ViewPrefabPath, () =>
            {
                var root = new GameObject("Ps04_SalpicaduraSangreView");
                root.AddComponent<Ps04_SalpicaduraSangreView>().Configure(config, emitter, null);
                return root;
            });

            // 6 · Estación.
            StationBuilder station = context.Station(EffectCode);
            try
            {
                BuildStation(context, station, viewAsset);
                station.Installers(
                    context.ModelInstaller<VitalsModelInstaller>(),
                    context.ModelInstaller<BallisticsModelInstaller>(),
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

            context.Log.Info("PS-04: emisor " + emitterAsset.name + ", vista " + viewAsset.name + ", estación guardada.");
        }

        private static void BuildStation(IAssetBuildContext context, StationBuilder station, GameObject viewAsset)
        {
            ILog log = context.Log;

            // Encuadre un poco más alto que el estándar: las manchas están en el piso.
            station.CameraAnchor(new Vector3(0f, 2.3f, -6.8f), new Vector3(0f, 1.0f, 0.4f));
            station.Anchor(Ps04_SalpicaduraSangreScenario.ChestAnchor, ChestLocal);

            // Piso claro para que la sangre oscura se lea (quad de la forja tendido en el piso).
            Material floor = ShowcaseBuildUtil.Lit("MAT_PS-04_PisoClaro", new Color(0.74f, 0.73f, 0.70f), log);
            station.Prop("PisoClaro", context.Mesh("M_Quad"), floor, new Vector3(0f, station.FloorHeight + 0.002f, 0.6f),
                new Vector3(90f, 0f, 0f), new Vector3(5f, 4.4f, 1f));

            // Maniquí de pie mirando a la cámara, con las piezas de la forja (FORJAS.md, "Maniquí del soldado").
            Material skin = ShowcaseBuildUtil.Lit("MAT_PS-04_Maniqui", new Color(0.40f, 0.42f, 0.34f), log);
            Transform mannequin = ShowcaseBuildUtil.Child(station.Props, "Maniqui");
            mannequin.localPosition = MannequinFeet;
            mannequin.localRotation = Quaternion.Euler(0f, 180f, 0f);
            Vector3 one = Vector3.one;
            station.Prop("Pelvis", context.Mesh("M_Soldado_Maniqui_Pelvis"), skin, new Vector3(0f, 0.92f, 0f), Vector3.zero, one, mannequin);
            GameObject torso = station.Prop("Torso", context.Mesh("M_Soldado_Maniqui_Torso"), skin, new Vector3(0f, 1.02f, 0f), Vector3.zero, one, mannequin);
            station.Prop("Cabeza", context.Mesh("M_Soldado_Maniqui_Cabeza"), skin, new Vector3(0f, 1.45f, 0f), Vector3.zero, one, mannequin);
            station.Prop("Casco", context.Mesh("M_Soldado_Maniqui_Casco"), skin, new Vector3(0f, 1.45f, 0f), Vector3.zero, one, mannequin);
            for (int side = -1; side <= 1; side += 2)
            {
                string tag = side < 0 ? "Der" : "Izq";
                station.Prop("Brazo" + tag, context.Mesh("M_Soldado_Maniqui_Brazo"), skin, new Vector3(0.215f * side, 1.40f, 0f), Vector3.zero, one, mannequin);
                station.Prop("Antebrazo" + tag, context.Mesh("M_Soldado_Maniqui_Antebrazo"), skin, new Vector3(0.215f * side, 1.10f, 0f), Vector3.zero, one, mannequin);
                station.Prop("Muslo" + tag, context.Mesh("M_Soldado_Maniqui_Muslo"), skin, new Vector3(0.095f * side, 0.90f, 0f), Vector3.zero, one, mannequin);
                station.Prop("Pierna" + tag, context.Mesh("M_Soldado_Maniqui_Pierna"), skin, new Vector3(0.095f * side, 0.48f, 0f), Vector3.zero, one, mannequin);
            }

            station.Entity(torso, Ps04_SalpicaduraSangreScenario.ChestAnchor);

            // Vista director apoyada en el piso: su altura es el suelo de las manchas (GroundHeightMode = ViewTransform).
            station.ViewPrefab(viewAsset, new Vector3(0f, station.FloorHeight, 0f));
        }
    }
}
