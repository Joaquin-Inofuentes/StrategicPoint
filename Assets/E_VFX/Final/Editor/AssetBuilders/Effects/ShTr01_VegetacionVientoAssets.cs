// VFXFinal · A3 · contrato v1
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Showcase;
using DaVinci.VFXFinal.Model;
using DaVinci.VFXFinal.Showcase.Scenarios;
using DaVinci.VFXFinal.View.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// SH-TR-01 · assets: cuatro materiales del grafo de vegetación (pasto, arbusto, follaje y tronco de la conífera),
    /// config de la vista, instalador del efecto, copia propia del GrenadeModel (la explosión del costado), escenario,
    /// prefab de vista reutilizable y estación (parche de 16 matas, 3 arbustos, una conífera chica y el caminante).
    /// EX-02 reutiliza los materiales y el prefab de vista por las constantes de esta clase.
    /// </summary>
    public sealed class ShTr01_VegetacionVientoAssets : IEffectAssetBuilder
    {
        public const string GrassMaterialPath = "Materials/SH-TR-01_Pasto.mat";
        public const string BushMaterialPath = "Materials/SH-TR-01_Arbusto.mat";
        public const string FoliageMaterialPath = "Materials/SH-TR-01_Follaje.mat";
        public const string TrunkMaterialPath = "Materials/SH-TR-01_Tronco.mat";
        public const string ConfigPath = "Data/ViewConfigs/ShTr01_VegetacionVientoViewConfig.asset";
        public const string InstallerPath = "Data/Installers/Effects/ShTr01_VegetacionVientoInstaller.asset";
        public const string GrenadePath = "Data/Installers/Effects/ShTr01_VegetacionViento_Grenade.asset";
        public const string ScenarioPath = "Data/Scenarios/ShTr01_VegetacionVientoScenario.asset";
        public const string ViewPrefabPath = "Prefabs/Views/ShTr01_VegetacionVientoView.prefab";

        /// <summary>Escala del terrón de la forja (0,24 m) para que el caminante sea una bola de ~0,4 m.</summary>
        private const float PusherScale = 1.6f;

        /// <summary>Matas (x, z, giro en grados, escala) sobre el piso de la tarima: grilla de 4 x 4 con desorden fijo.</summary>
        private static readonly Vector4[] Grass =
        {
            new Vector4(-1.85f, -1.75f, 10f, 1.05f), new Vector4(-0.62f, -1.88f, 75f, 0.92f), new Vector4(0.58f, -1.70f, 140f, 1.10f), new Vector4(1.82f, -1.84f, 200f, 0.95f),
            new Vector4(-1.72f, -0.62f, 33f, 1.00f), new Vector4(-0.55f, -0.78f, 250f, 1.15f), new Vector4(0.66f, -0.66f, 300f, 0.90f), new Vector4(1.90f, -0.74f, 95f, 1.08f),
            new Vector4(-1.90f, 0.42f, 160f, 0.94f), new Vector4(-0.70f, 0.36f, 20f, 1.12f), new Vector4(0.52f, 0.48f, 220f, 1.00f), new Vector4(1.76f, 0.30f, 330f, 0.97f),
            new Vector4(-1.60f, 1.48f, 280f, 1.06f), new Vector4(-0.48f, 1.56f, 120f, 0.91f), new Vector4(0.70f, 1.40f, 60f, 1.13f), new Vector4(2.30f, 1.10f, 180f, 1.00f),
        };

        /// <summary>Arbustos (x, z, giro, escala).</summary>
        private static readonly Vector4[] Bushes =
        {
            new Vector4(-2.15f, 2.05f, 25f, 1.0f), new Vector4(-0.25f, 2.35f, 130f, 0.9f), new Vector4(2.35f, -0.15f, 260f, 0.85f),
        };

        /// <summary>Conífera chica (x, z, giro, escala).</summary>
        private static readonly Vector4 Tree = new Vector4(1.45f, 2.1f, 40f, 0.9f);

        /// <summary>Ancla de la explosión: al costado izquierdo del parche (sobre el piso).</summary>
        private static readonly Vector3 ExplosionAboveFloor = new Vector3(-3.3f, 0.1f, 0.3f);

        public string EffectCode => "SH-TR-01";

        public int Order => 100;

        public void Build(IAssetBuildContext context)
        {
            // 1 · Materiales (el mismo grafo con cuatro juegos de valores).
            string graph = ShTr01_VegetacionVientoGraphs.GraphPath;
            Material grass = context.Material(GrassMaterialPath, graph, m => Leaf(m,
                new Color(0.14f, 0.28f, 0.07f), new Color(0.55f, 0.66f, 0.22f), 0.9f, 1f, 0.3f, 1f));
            Material bush = context.Material(BushMaterialPath, graph, m => Leaf(m,
                new Color(0.10f, 0.22f, 0.07f), new Color(0.36f, 0.50f, 0.16f), 0.8f, 1f, 0.22f, 0.9f));
            Material foliage = context.Material(FoliageMaterialPath, graph, m => Leaf(m,
                new Color(0.05f, 0.16f, 0.07f), new Color(0.18f, 0.36f, 0.14f), 1f, 0.55f, 0.12f, 0.6f));
            Material trunk = context.Material(TrunkMaterialPath, graph, m =>
            {
                Leaf(m, new Color(0.22f, 0.14f, 0.08f), new Color(0.28f, 0.18f, 0.1f), 1f, 0f, 0f, 0f);
                m.SetFloat("_IntensidadContraluz", 0f);
                m.SetFloat("_VariacionColor", 0.1f);
            });

            // 2 · Config de la vista (valores de la ficha; el recorrido del caminante es local a su padre, a ras del piso).
            ShTr01_VegetacionVientoViewConfig config = context.Data<ShTr01_VegetacionVientoViewConfig>(ConfigPath, c =>
            {
                c.WindScope = ShTr01_VegetacionVientoViewConfig.WindMode.PerRenderer;
                c.ImpulseSpeed = 12f;
                c.ImpulseDecaySeconds = 1.2f;
                c.PusherRadius = 0.8f;
                c.PusherBallRadius = 0.12f * PusherScale;
                c.PusherStartLocal = new Vector3(-2.9f, 0.12f * PusherScale, -0.75f);
                c.PusherEndLocal = new Vector3(2.9f, 0.12f * PusherScale, -0.75f);
            });

            // 3 · Instaladores: el del efecto y una copia del GrenadeModel con la explosión de la ficha (fragmentación,
            //     fuerza 0,6). Viento y combustión, los de modelo por defecto.
            ShTr01_VegetacionVientoInstaller installer = context.Data<ShTr01_VegetacionVientoInstaller>(InstallerPath, i =>
            {
                i.Settings = Controller.Effects.ShTr01_VegetacionVientoControllerSettings.CreateDefault();
            });
            GrenadeModelInstaller grenade = context.Data<GrenadeModelInstaller>(GrenadePath, i =>
            {
                GrenadeSettings settings = GrenadeSettings.CreateDefault();
                settings.FragmentationPower01 = 0.6f;
                settings.FragmentationRadius = 4f;
                i.SettingsAsset = null;
                i.Settings = settings;
            });
            WindModelInstaller wind = context.ModelInstaller<WindModelInstaller>();
            CombustionModelInstaller combustion = context.ModelInstaller<CombustionModelInstaller>();

            // 4 · Escenario.
            ShTr01_VegetacionVientoScenarioAsset scenario = context.Data<ShTr01_VegetacionVientoScenarioAsset>(ScenarioPath, null);

            // 5 · Prefab de vista reutilizable (sin objetivos ni caminante: los pone la estación o un complejo).
            GameObject viewPrefab = context.Prefab(ViewPrefabPath, () =>
            {
                var root = new GameObject("ShTr01_VegetacionVientoView");
                root.AddComponent<ShTr01_VegetacionVientoView>().Configure(config, null);
                return root;
            });

            // 6 · Estación.
            StationBuilder station = context.Station(EffectCode);
            try
            {
                BuildStation(context, station, config, viewPrefab, grass, bush, foliage, trunk);
                station.Installers(wind, combustion, grenade, installer);
                station.Scenario(scenario);
                station.Ground(SurfaceKind.Grass, station.FloorHeight);
                station.Save();
            }
            catch
            {
                station.Discard();
                throw;
            }

            context.Log.Info("SH-TR-01: estación lista.");
        }

        /// <summary>Valores comunes de un material de vegetación.</summary>
        private static void Leaf(Material m, Color baseColor, Color tipColor, float width, float shape, float wind, float push)
        {
            m.SetColor("_ColorBase", baseColor);
            m.SetColor("_ColorPunta", tipColor);
            m.SetFloat("_AnchoHoja", width);
            m.SetFloat("_FormaHoja", shape);
            m.SetFloat("_AmplitudViento", wind);
            m.SetFloat("_FuerzaEmpuje", push);
            m.SetFloat("_CorteAlfa", 0.35f);
            m.SetFloat("_FrecuenciaViento", 1.2f);
            m.SetFloat("_VelocidadViento", 2f);
        }

        private static void BuildStation(IAssetBuildContext context, StationBuilder station, ShTr01_VegetacionVientoViewConfig config,
            GameObject viewPrefab, Material grass, Material bush, Material foliage, Material trunk)
        {
            float floor = station.FloorHeight;
            Vector3 origin = station.ContentOrigin + new Vector3(0f, floor, 0f);
            station.Anchor(ShTr01_VegetacionVientoScenario.ExplosionAnchor, origin + ExplosionAboveFloor);

            // Suelo de tierra y pasto debajo del parche (un cuadro tendido apenas sobre la tarima).
            Material soil = ShowcaseBuildUtil.Lit("MAT_SH-TR-01_Suelo", new Color(0.24f, 0.2f, 0.13f), context.Log);
            station.Prop("Suelo_Parche", context.Mesh("M_Quad"), soil, origin + new Vector3(0f, 0.004f, 0.2f), new Vector3(90f, 0f, 0f),
                new Vector3(5.6f, 5.2f, 1f));

            // Vista: el prefab reutilizable, dirigida a cada planta.
            GameObject view = station.ViewPrefab(viewPrefab, Vector3.zero);
            var targets = new System.Collections.Generic.List<GameObject>();

            Mesh grassMesh = context.Mesh("M_Pasto_Mata");
            for (int i = 0; i < Grass.Length; i++)
            {
                targets.Add(Plant(station, "Mata_" + i.ToString("00"), grassMesh, new[] { grass }, origin, Grass[i]));
            }

            Mesh bushMesh = context.Mesh("M_Arbusto");
            for (int i = 0; i < Bushes.Length; i++)
            {
                targets.Add(Plant(station, "Arbusto_" + i, bushMesh, new[] { bush }, origin, Bushes[i]));
            }

            // Conífera: dos submeshes = dos materiales (follaje y tronco).
            targets.Add(Plant(station, "Conifera", context.Mesh("M_Arbol_Conifera"), new[] { foliage, trunk }, origin, Tree));

            for (int i = 0; i < targets.Count; i++)
            {
                if (station.AddTargets(view, targets[i]) == 0)
                {
                    context.Log.Warn("SH-TR-01: el prefab de vista no tiene vistas dirigidas.");
                    break;
                }
            }

            // Caminante: un terrón rodando bajo un padre a ras del piso; la vista lee su posición.
            Transform path = station.ViewObject("Caminante_Recorrido", origin).transform;
            Material ball = ShowcaseBuildUtil.Lit("MAT_SH-TR-01_Caminante", new Color(0.45f, 0.32f, 0.2f), context.Log);
            GameObject pusher = station.Prop("Caminante", context.Mesh("M_Terron_Tierra"), ball, config.PusherStartLocal, Vector3.zero,
                Vector3.one * PusherScale, path);
            pusher.AddComponent<PusherMover>().Configure(config);
            ShTr01_VegetacionVientoView vegetation = view.GetComponentInChildren<ShTr01_VegetacionVientoView>(true);
            if (vegetation != null)
            {
                vegetation.Configure(config, pusher.transform);
                // Cambios por código en una instancia de prefab anidado: se registran para que el guardado los conserve.
                UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(vegetation);
            }
        }

        private static GameObject Plant(StationBuilder station, string name, Mesh mesh, Material[] materials, Vector3 origin, Vector4 placement)
        {
            GameObject go = station.Prop(name, mesh, materials[0], origin + new Vector3(placement.x, 0f, placement.y),
                new Vector3(0f, placement.z, 0f), Vector3.one * placement.w);
            MeshRenderer renderer = go.GetComponent<MeshRenderer>();
            if (materials.Length > 1)
            {
                renderer.sharedMaterials = materials;
            }

            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            return go;
        }
    }
}
