// VFXFinal · A6 · contrato v1
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Showcase;
using DaVinci.VFXFinal.Model;
using DaVinci.VFXFinal.Showcase.Scenarios;
using DaVinci.VFXFinal.View.Effects;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.VFX;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// Assets de EX-03: material del agujero, config de la vista, instalador, copia del instalador de Ballistics (Hitscan),
    /// escenario, prefabs del emisor (VFX, pool), del agujero (quad, pool) y de la vista director, y la estación: una fila
    /// de blancos frente a la cámara (paneles de madera, concreto y tierra, una chapa en un poste y una batea con agua).
    /// </summary>
    public sealed class Ex03_ImpactosBalaAssets : IEffectAssetBuilder
    {
        public const string HoleMaterialPath = "Materials/EX-03_Agujero.mat";
        public const string ConfigPath = "Data/ViewConfigs/Ex03_ImpactosBalaViewConfig.asset";
        public const string InstallerPath = "Data/Installers/Effects/Ex03_ImpactosBalaInstaller.asset";
        public const string BallisticsPath = "Data/Installers/Effects/Ex03_ImpactosBala_Ballistics.asset";
        public const string ScenarioPath = "Data/Scenarios/Ex03_ImpactosBalaScenario.asset";
        public const string EmitterPrefabPath = "Prefabs/Views/Ex03_ImpactosBala_Emisor.prefab";
        public const string HolePrefabPath = "Prefabs/Views/Ex03_ImpactosBala_Agujero.prefab";
        public const string ViewPrefabPath = "Prefabs/Views/Ex03_ImpactosBalaView.prefab";

        /// <summary>Profundidad (z local) de la cara de los paneles: miran a la cámara (-Z).</summary>
        public const float FaceZ = 0.3f;

        /// <summary>Altura del centro de los impactos en los paneles, sobre el piso.</summary>
        public const float ImpactHeight = 0.7f;

        /// <summary>
        /// x local de cada blanco, en el orden de <see cref="Ex03_ImpactosBalaScenario.Targets"/>. Ola 5: la fila se corre a
        /// la izquierda y se aprieta (0,95 m entre paneles) y la cámara se corre 0,3 m a la derecha (<see cref="CameraX"/>):
        /// antes la batea quedaba en x = 2, debajo de la ficha (que se ubica a 28° a la derecha de la cámara), y la
        /// salpicadura se perdía detrás del cartel (REV-B, transversal 5). La madera llega hasta x = -2,9 (borde del piso).
        /// </summary>
        public static readonly float[] TargetX = { -2.5f, -1.55f, -0.6f, 0.35f, 1.3f };

        /// <summary>Ola 5: x local de la cámara y de su objetivo (la ficha se arma desde el ancla de cámara y la acompaña).</summary>
        public const float CameraX = 0.3f;

        /// <summary>z local de la cámara (4,8 m delante de la batea; los paneles quedan a 5,1 m).</summary>
        public const float CameraZ = -4.8f;

        public const float WaterSurfaceAboveFloor = 0.12f;

        /// <summary>Radio del núcleo oscuro del agujero, en fracción del lado del quad (material <c>_RadioNucleo</c>).</summary>
        public const float HoleCoreRadius = 0.14f;

        /// <summary>Radio del borde astillado, en fracción del lado del quad (material <c>_RadioBorde</c>).</summary>
        public const float HoleRimRadius = 0.3f;

        public string EffectCode => "EX-03";

        public int Order => 100;

        public void Build(IAssetBuildContext context)
        {
            // 1 · Material del agujero (el shader sale del grafo del paso de grafos).
            Material holeMaterial = context.Material(HoleMaterialPath, Ex03_ImpactosBalaGraphs.HoleShaderRelative, m =>
            {
                m.SetFloat("_Opacidad", 1f);
                m.SetFloat("_Semilla", 0f);
                m.SetFloat("_Grietas", 0.5f);
                m.SetColor("_ColorBorde", new Color(0.8f, 0.8f, 0.78f, 1f));
                m.SetColor("_ColorNucleo", new Color(0.03f, 0.025f, 0.02f, 1f));
                m.SetFloat("_RadioNucleo", HoleCoreRadius);
                m.SetFloat("_RadioBorde", HoleRimRadius);
            });

            // 2 · Config, instaladores y escenario.
            Ex03_ImpactosBalaViewConfig config = context.Data<Ex03_ImpactosBalaViewConfig>(ConfigPath, c =>
            {
                c.ResetToDefaults();
                // INT-3: nube de impacto más grande y que dura algo más (el héroe cambiaba 0,93-1,15 % según la corrida,
                // umbral 1 %: quedaba a merced del momento exacto de la ráfaga).
                c.CloudGrowth = 3.2f;
                c.CloudSeconds = 1.4f;
            });
            Ex03_ImpactosBalaInstaller installer = context.Data<Ex03_ImpactosBalaInstaller>(InstallerPath, null);
            BallisticsModelInstaller ballistics = context.Data<BallisticsModelInstaller>(BallisticsPath, i =>
            {
                BallisticsSettings settings = BallisticsSettings.CreateDefault();
                settings.Mode = BallisticsMode.Hitscan;
                settings.MaxDistance = 10f;
                i.SettingsAsset = null;
                i.Settings = settings;
            });
            Ex03_ImpactosBalaScenarioAsset scenario = context.Data<Ex03_ImpactosBalaScenarioAsset>(ScenarioPath, null);

            // 3 · Emisor (instancia de pool con el VFX).
            VisualEffectAsset vfx = context.Load<VisualEffectAsset>(Ex03_ImpactosBalaGraphs.VfxRelative);
            GameObject emitterAsset = context.Prefab(EmitterPrefabPath, () =>
            {
                var root = new GameObject("Ex03_ImpactosBala_Emisor");
                VisualEffect effect = root.AddComponent<VisualEffect>();
                effect.visualEffectAsset = vfx;
                root.AddComponent<Ex03_ImpactosBalaView>().Configure(config, null, null, effect);
                return root;
            });

            // 4 · Agujero (instancia de pool): quad de la forja con el material del agujero, apagado hasta que se coloca.
            Mesh quad = context.Mesh("M_Quad");
            GameObject holeAsset = context.Prefab(HolePrefabPath, () =>
            {
                var root = new GameObject("Ex03_ImpactosBala_Agujero");
                root.AddComponent<MeshFilter>().sharedMesh = quad;
                MeshRenderer renderer = root.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = holeMaterial;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                renderer.lightProbeUsage = LightProbeUsage.Off;
                renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
                renderer.enabled = false;
                root.AddComponent<BulletHoleView>().Configure(renderer);
                return root;
            });

            // 5 · Vista director.
            Ex03_ImpactosBalaView emitter = emitterAsset.GetComponent<Ex03_ImpactosBalaView>();
            BulletHoleView hole = holeAsset.GetComponent<BulletHoleView>();
            GameObject viewAsset = context.Prefab(ViewPrefabPath, () =>
            {
                var root = new GameObject("Ex03_ImpactosBalaView");
                root.AddComponent<Ex03_ImpactosBalaView>().Configure(config, emitter, hole, null);
                return root;
            });

            // 6 · Estación.
            StationBuilder station = context.Station(EffectCode);
            try
            {
                BuildStation(context, station, viewAsset);
                station.Installers(ballistics, installer);
                station.Scenario(scenario);
                station.Ground(SurfaceKind.Concrete, station.FloorHeight);
                station.Save();
            }
            catch
            {
                station.Discard();
                throw;
            }

            context.Log.Info("EX-03: emisor " + emitterAsset.name + ", agujero " + holeAsset.name + ", vista " + viewAsset.name + ", estación guardada.");
        }

        private static void BuildStation(IAssetBuildContext context, StationBuilder station, GameObject viewAsset)
        {
            ILog log = context.Log;
            float floor = station.FloorHeight;

            // Cámara más cerca que la estándar: los agujeros son de 20-30 cm. Corrida a la derecha (CameraX) para que la batea
            // y su columna de gotas queden a la izquierda de la ficha.
            station.CameraAnchor(new Vector3(CameraX, 1.6f, CameraZ), new Vector3(CameraX, 0.85f, FaceZ));
            for (int t = 0; t < Ex03_ImpactosBalaScenario.Targets.Length; t++)
            {
                Vector3 anchor = Ex03_ImpactosBalaScenario.IsHorizontal(t)
                    ? new Vector3(TargetX[t], floor + WaterSurfaceAboveFloor, 0f)
                    : new Vector3(TargetX[t], floor + ImpactHeight, FaceZ);
                station.Anchor(Ex03_ImpactosBalaScenario.Targets[t], anchor);
            }

            Mesh box = context.Mesh("M_Cajon");   // 0,7 x 0,5 x 0,5, base centrada
            Mesh quad = context.Mesh("M_Quad");

            // Piso gris oscuro.
            Material floorMaterial = ShowcaseBuildUtil.Lit("MAT_EX-03_Piso", new Color(0.3f, 0.3f, 0.31f), log);
            station.Prop("Piso", quad, floorMaterial, new Vector3(0f, floor + 0.002f, 0f), new Vector3(90f, 0f, 0f), new Vector3(5.8f, 3.2f, 1f));

            // Paneles de 0,8 x 1,1 x 0,16 m con la cara en z = FaceZ.
            Panel(station, box, ShowcaseBuildUtil.Lit("MAT_EX-03_Madera", new Color(0.52f, 0.35f, 0.19f), log), "PanelMadera", TargetX[0], floor);
            Panel(station, box, ShowcaseBuildUtil.Lit("MAT_EX-03_Concreto", new Color(0.6f, 0.6f, 0.58f), log), "PanelConcreto", TargetX[1], floor);
            Panel(station, box, ShowcaseBuildUtil.Lit("MAT_EX-03_Tierra", new Color(0.38f, 0.29f, 0.2f), log), "PanelTierra", TargetX[2], floor);

            // Chapa de 0,7 x 0,6 en un poste.
            Material steel = ShowcaseBuildUtil.Lit("MAT_EX-03_Chapa", new Color(0.42f, 0.44f, 0.47f), log);
            Material dark = ShowcaseBuildUtil.Lit("MAT_EX-03_Poste", new Color(0.12f, 0.12f, 0.13f), log);
            station.Prop("Chapa", box, steel, new Vector3(TargetX[3], floor + 0.4f, FaceZ + 0.02f), Vector3.zero, new Vector3(1f, 0.6f / 0.5f, 0.04f / 0.5f));
            station.Prop("PosteChapa", box, dark, new Vector3(TargetX[3], floor, FaceZ + 0.06f), Vector3.zero, new Vector3(0.06f / 0.7f, 0.4f / 0.5f, 0.06f / 0.5f));

            // Batea con agua.
            Material tray = ShowcaseBuildUtil.Lit("MAT_EX-03_Batea", new Color(0.2f, 0.2f, 0.22f), log);
            Material water = ShowcaseBuildUtil.Lit("MAT_EX-03_Agua", new Color(0.18f, 0.33f, 0.48f), log);
            station.Prop("Batea", box, tray, new Vector3(TargetX[4], floor, 0f), Vector3.zero, new Vector3(0.8f / 0.7f, WaterSurfaceAboveFloor / 0.5f, 0.6f / 0.5f));
            station.Prop("Agua", quad, water, new Vector3(TargetX[4], floor + WaterSurfaceAboveFloor - 0.002f, 0f), new Vector3(90f, 0f, 0f), new Vector3(0.74f, 0.54f, 1f));

            station.ViewPrefab(viewAsset, new Vector3(0f, floor, 0f));
        }

        private static void Panel(StationBuilder station, Mesh box, Material material, string name, float x, float floor)
        {
            const float Width = 0.8f;
            const float Height = 1.1f;
            const float Depth = 0.16f;
            station.Prop(name, box, material, new Vector3(x, floor, FaceZ + Depth * 0.5f), Vector3.zero,
                new Vector3(Width / 0.7f, Height / 0.5f, Depth / 0.5f));
        }
    }
}
