// VFXFinal · A4 · contrato v1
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
    /// PS-02 · assets: config con un perfil por familia (mallas de la forja), instalador, escenario, prefab de vista
    /// reutilizable (5 instancias del mismo .vfx, una por familia) y estación: tarima con cinco pedestales y un bloque de
    /// cada material encima.
    /// </summary>
    public sealed class Ps02_EscombrosAssets : IEffectAssetBuilder
    {
        public const string ConfigPath = "Data/ViewConfigs/Ps02_EscombrosViewConfig.asset";
        public const string InstallerPath = "Data/Installers/Effects/Ps02_EscombrosInstaller.asset";
        public const string ScenarioPath = "Data/Scenarios/Ps02_EscombrosScenario.asset";
        public const string ViewPrefabPath = "Prefabs/Views/Ps02_EscombrosView.prefab";

        private const float PedestalHeight = 0.6f;
        private const float PedestalWidth = 0.5f;
        private const float PedestalZ = 0.3f;
        private const float PedestalSpacing = 1.1f;

        public string EffectCode => "PS-02";

        public int Order => 100;

        public void Build(IAssetBuildContext context)
        {
            // 1 · Config: perfiles por familia con su malla de la forja.
            Ps02_EscombrosViewConfig config = context.Data<Ps02_EscombrosViewConfig>(ConfigPath, c =>
            {
                c.Profiles = Ps02_EscombrosViewConfig.CreateDefaultProfiles();
                for (int i = 0; i < c.Profiles.Length; i++)
                {
                    c.Profiles[i].DebrisMesh = context.Mesh(MeshFor(c.Profiles[i].Family));
                }
            });

            // 2 · Instalador y escenario.
            Ps02_EscombrosInstaller installer = context.Data<Ps02_EscombrosInstaller>(InstallerPath, i =>
            {
                i.Settings = Controller.Effects.Ps02_EscombrosControllerSettings.CreateDefault();
            });
            Ps02_EscombrosScenarioAsset scenario = context.Data<Ps02_EscombrosScenarioAsset>(ScenarioPath, null);

            // 3 · Prefab de vista: raíz con la vista y una VisualEffect por familia (mismo asset).
            VisualEffectAsset asset = context.Load<VisualEffectAsset>(Ps02_EscombrosGraphs.VfxPath);
            GameObject viewPrefab = context.Prefab(ViewPrefabPath, () => BuildViewRoot(asset, config));

            // 4 · Estación.
            StationBuilder station = context.Station(EffectCode);
            try
            {
                BuildStation(context, station, viewPrefab);
                station.Installers(context.ModelInstaller<DestructibleModelInstaller>(), installer);
                station.Scenario(scenario);
                station.Ground(SurfaceKind.Concrete, station.FloorHeight);
                station.Save();
            }
            catch
            {
                station.Discard();
                throw;
            }

            context.Log.Info("PS-02: estación lista.");
        }

        /// <summary>Malla de los trozos de cada familia.</summary>
        public static string MeshFor(SurfaceKind family)
        {
            switch (family)
            {
                case SurfaceKind.Wood: return "M_Astilla_Madera";
                case SurfaceKind.Dirt: return "M_Terron_Tierra";
                case SurfaceKind.Metal: return "M_Esquirla_Metal";
                case SurfaceKind.Glass: return "M_Esquirla_Metal";
                default: return "M_Escombro_Concreto_A";
            }
        }

        private static GameObject BuildViewRoot(VisualEffectAsset asset, Ps02_EscombrosViewConfig config)
        {
            var root = new GameObject("Ps02_EscombrosView");
            SurfaceKind[] families = Ps02_EscombrosViewConfig.Families();
            var instances = new VisualEffect[families.Length];
            for (int i = 0; i < families.Length; i++)
            {
                var child = new GameObject("VFX_" + families[i]);
                child.transform.SetParent(root.transform, false);
                VisualEffect vfx = child.AddComponent<VisualEffect>();
                vfx.visualEffectAsset = asset;
                instances[i] = vfx;
            }

            root.AddComponent<Ps02_EscombrosView>().Configure(config, instances);
            return root;
        }

        private static void BuildStation(IAssetBuildContext context, StationBuilder station, GameObject viewPrefab)
        {
            float floor = station.FloorHeight;
            Vector3 origin = station.ContentOrigin;
            Mesh box = context.Mesh("M_Cajon");
            Vector3 boxSize = box.bounds.size;
            Material pedestal = ShowcaseBuildUtil.Lit("MAT_PS-02_Pedestal", new Color(0.28f, 0.29f, 0.31f), context.Log);

            string[] keys =
            {
                Ps02_EscombrosScenario.ConcreteKey, Ps02_EscombrosScenario.WoodKey, Ps02_EscombrosScenario.DirtKey,
                Ps02_EscombrosScenario.MetalKey, Ps02_EscombrosScenario.GlassKey,
            };
            SurfaceKind[] families = Ps02_EscombrosViewConfig.Families();
            var sources = new Renderer[keys.Length];
            for (int i = 0; i < keys.Length; i++)
            {
                float x = (i - 2) * PedestalSpacing;
                Vector3 basePos = origin + new Vector3(x, floor, PedestalZ);
                station.Prop("Pedestal_" + families[i], box, pedestal, basePos, Vector3.zero,
                    new Vector3(PedestalWidth / boxSize.x, PedestalHeight / boxSize.y, PedestalWidth / boxSize.z));

                Vector3 top = basePos + new Vector3(0f, PedestalHeight, 0f);
                GameObject block = BuildBlock(context, station, families[i], keys[i], top, box);
                Renderer blockRenderer = block.GetComponent<Renderer>();
                sources[i] = blockRenderer;
                station.Entity(block, keys[i]);
                station.Anchor(keys[i], blockRenderer != null ? blockRenderer.bounds.center : top + new Vector3(0f, 0.2f, 0f));
            }

            // Vista apoyada en el piso de la tarima: su Y de mundo es la altura del suelo para la colisión.
            GameObject view = station.ViewPrefab(viewPrefab, origin + new Vector3(0f, floor, 0f));
            Ps02_EscombrosView escombros = view.GetComponent<Ps02_EscombrosView>();
            if (escombros != null)
            {
                escombros.SetSources(sources);
            }
        }

        private static GameObject BuildBlock(IAssetBuildContext context, StationBuilder station, SurfaceKind family, string key,
            Vector3 top, Mesh box)
        {
            Vector3 boxSize = box.bounds.size;
            switch (family)
            {
                case SurfaceKind.Wood:
                    return station.Prop(key, box, ShowcaseBuildUtil.Lit("MAT_PS-02_Madera", new Color(0.55f, 0.38f, 0.2f), context.Log),
                        top, new Vector3(0f, 20f, 0f), new Vector3(0.5f / boxSize.x, 0.4f / boxSize.y, 0.4f / boxSize.z));
                case SurfaceKind.Dirt:
                {
                    Mesh dirt = context.Mesh("M_Terron_Tierra");
                    float lift = dirt.bounds.extents.y * 1.8f;
                    return station.Prop(key, dirt, ShowcaseBuildUtil.Lit("MAT_PS-02_Tierra", new Color(0.36f, 0.26f, 0.17f), context.Log),
                        top + new Vector3(0f, lift, 0f), Vector3.zero, Vector3.one * 1.8f);
                }

                case SurfaceKind.Metal:
                    return station.Prop(key, context.Mesh("M_Barril"),
                        ShowcaseBuildUtil.Lit("MAT_PS-02_Metal", new Color(0.32f, 0.34f, 0.37f), context.Log),
                        top, Vector3.zero, Vector3.one * 0.5f);
                case SurfaceKind.Glass:
                    return station.Prop(key, box, ShowcaseBuildUtil.Lit("MAT_PS-02_Vidrio", new Color(0.62f, 0.8f, 0.86f), context.Log),
                        top, Vector3.zero, new Vector3(0.35f / boxSize.x, 0.45f / boxSize.y, 0.08f / boxSize.z));
                default:
                    return station.Prop(key, box, ShowcaseBuildUtil.Lit("MAT_PS-02_Concreto", new Color(0.56f, 0.55f, 0.52f), context.Log),
                        top, Vector3.zero, new Vector3(0.42f / boxSize.x, 0.42f / boxSize.y, 0.42f / boxSize.z));
            }
        }
    }
}
