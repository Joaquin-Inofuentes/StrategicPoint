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
    /// SH-TR-03 · assets: material de llamas, config, instalador, copia del GrenadeModel (incendiaria de radio 1,2 y
    /// 4,5 s: el área del fogón), escenario, prefab de tarjeta (M_Llama_Cruz + FlameCardView), prefab de vista reutilizable
    /// y estación (fogón con leños y piedras en la tarima). EX-02 reutiliza el prefab de vista por
    /// <see cref="ViewPrefabPath"/>.
    /// </summary>
    public sealed class ShTr03_LlamasAssets : IEffectAssetBuilder
    {
        public const string MaterialPath = "Materials/SH-TR-03_Llama.mat";
        public const string ConfigPath = "Data/ViewConfigs/ShTr03_LlamasViewConfig.asset";
        public const string InstallerPath = "Data/Installers/Effects/ShTr03_LlamasInstaller.asset";
        public const string GrenadePath = "Data/Installers/Effects/ShTr03_Llamas_Grenade.asset";
        public const string ScenarioPath = "Data/Scenarios/ShTr03_LlamasScenario.asset";
        public const string CardPrefabPath = "Prefabs/Views/ShTr03_Llamas_Tarjeta.prefab";
        public const string ViewPrefabPath = "Prefabs/Views/ShTr03_LlamasView.prefab";

        /// <summary>Radio del área de fuego del fogón (ficha: 1,2 m).</summary>
        public const float FireRadius = 1.2f;

        /// <summary>Duración del área (ficha: de 0,3 a 4,8 s).</summary>
        public const float FireSeconds = 4.5f;

        /// <summary>Centro del fogón sobre el piso de la tarima.</summary>
        private static readonly Vector3 FireAboveFloor = new Vector3(0f, 0.02f, 0.3f);

        public string EffectCode => "SH-TR-03";

        public int Order => 100;

        public void Build(IAssetBuildContext context)
        {
            // 1 · Material.
            Material flame = context.Material(MaterialPath, ShTr03_LlamasGraphs.GraphPath, m =>
            {
                m.SetFloat("_VelocidadAscenso", 1.6f);
                m.SetFloat("_EscalaRuido", 3f);
                m.SetFloat("_Distorsion", 0.25f);
                m.SetFloat("_Afinado", 1.8f);
                m.SetFloat("_FrecuenciaOnda", 5f);
                m.SetFloat("_AmplitudOnda", 0.12f);
                m.SetFloat("_InclinacionViento", 0.5f);
                m.SetFloat("_Intensidad", 1f);
                // INT-3: aditivo sin bloom sobre el muro gris salía casi blanco y chico (0,68 % de cambio en la captura):
                // colores más saturados, menos brillo y llamas más anchas (con ScalePerSize 1,7 en la config).
                m.SetColor("_ColorNucleo", new Color(1f, 0.68f, 0.28f, 1f));
                m.SetColor("_ColorMedio", new Color(1f, 0.38f, 0.06f, 1f));
                m.SetColor("_ColorPunta", new Color(0.75f, 0.12f, 0.02f, 1f));
                m.SetFloat("_BrilloLlama", 0.9f);
                m.SetFloat("_AnchoLlama", 1.4f);
            });

            // 2 · Config.
            ShTr03_LlamasViewConfig config = context.Data<ShTr03_LlamasViewConfig>(ConfigPath, c =>
            {
                c.PoolPrewarm = 8;
                c.PoolMax = 32;
                c.FadeInSeconds = 0.4f;
                c.FadeOutSeconds = 0.8f;
                c.WindPerRenderer = true;
                c.ScalePerSize = 2.1f;   // INT-3: a 7 m de cámara la llama de 1,3 m se leía como de 0,4 m
            });

            // 3 · Instaladores: efecto, copia del GrenadeModel con el área del fogón, viento y combustión por defecto.
            ShTr03_LlamasInstaller installer = context.Data<ShTr03_LlamasInstaller>(InstallerPath, i =>
            {
                i.Settings = Controller.Effects.ShTr03_LlamasControllerSettings.CreateDefault();
            });
            GrenadeModelInstaller grenade = context.Data<GrenadeModelInstaller>(GrenadePath, i =>
            {
                GrenadeSettings settings = GrenadeSettings.CreateDefault();
                settings.FireRadius = FireRadius;
                settings.FireSeconds = FireSeconds;
                i.SettingsAsset = null;
                i.Settings = settings;
            });
            WindModelInstaller wind = context.ModelInstaller<WindModelInstaller>();
            CombustionModelInstaller combustion = context.ModelInstaller<CombustionModelInstaller>();

            // 4 · Escenario.
            ShTr03_LlamasScenarioAsset scenario = context.Data<ShTr03_LlamasScenarioAsset>(ScenarioPath, null);

            // 5 · Prefabs: tarjeta del pool y vista reutilizable.
            Mesh cross = context.Mesh("M_Llama_Cruz");
            GameObject cardAsset = context.Prefab(CardPrefabPath, () =>
            {
                var root = new GameObject("ShTr03_Llamas_Tarjeta");
                root.AddComponent<MeshFilter>().sharedMesh = cross;
                MeshRenderer renderer = root.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = flame;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                root.AddComponent<FlameCardView>().Configure(config, renderer);
                return root;
            });
            FlameCardView card = cardAsset != null ? cardAsset.GetComponent<FlameCardView>() : null;
            GameObject viewPrefab = context.Prefab(ViewPrefabPath, () =>
            {
                var root = new GameObject("ShTr03_LlamasView");
                root.AddComponent<ShTr03_LlamasView>().Configure(config, card);
                return root;
            });

            // 6 · Estación.
            StationBuilder station = context.Station(EffectCode);
            try
            {
                BuildStation(context, station, viewPrefab);
                station.Installers(wind, combustion, grenade, installer);
                station.Scenario(scenario);
                station.Ground(SurfaceKind.Dirt, station.FloorHeight);
                station.Save();
            }
            catch
            {
                station.Discard();
                throw;
            }

            context.Log.Info("SH-TR-03: estación lista.");
        }

        private static void BuildStation(IAssetBuildContext context, StationBuilder station, GameObject viewPrefab)
        {
            float floor = station.FloorHeight;
            Vector3 center = station.ContentOrigin + new Vector3(0f, floor, 0f) + FireAboveFloor;
            station.Anchor(ShTr03_LlamasScenario.FireAnchor, center);

            // Suelo de ceniza bajo el fogón.
            Material ash = ShowcaseBuildUtil.Lit("MAT_SH-TR-03_Ceniza", new Color(0.16f, 0.14f, 0.13f), context.Log);
            station.Prop("Ceniza", context.Mesh("M_Quad"), ash, center + new Vector3(0f, 0.004f, 0f), new Vector3(90f, 0f, 0f),
                new Vector3(2.4f, 2.4f, 1f));

            // Leños en estrella (M_Astilla_Madera x 3 = 0,8 m) y dos apoyados.
            Mesh log = context.Mesh("M_Astilla_Madera");
            Material wood = ShowcaseBuildUtil.Lit("MAT_SH-TR-03_Lena", new Color(0.24f, 0.15f, 0.09f), context.Log);
            for (int i = 0; i < 5; i++)
            {
                station.Prop("Leno_" + i, log, wood, center + new Vector3(0f, 0.05f + 0.03f * (i % 2), 0f), new Vector3(0f, 36f * i + 10f, 0f),
                    new Vector3(3f, 3f, 3f));
            }

            station.Prop("Leno_Apoyado_0", log, wood, center + new Vector3(-0.12f, 0.22f, 0f), new Vector3(0f, 20f, 55f), new Vector3(2.4f, 3f, 3f));
            station.Prop("Leno_Apoyado_1", log, wood, center + new Vector3(0.12f, 0.22f, 0.02f), new Vector3(0f, 200f, 55f), new Vector3(2.4f, 3f, 3f));

            // Anillo de piedras (escombros de la forja) fuera del área de fuego.
            Material stone = ShowcaseBuildUtil.Lit("MAT_SH-TR-03_Piedra", new Color(0.42f, 0.41f, 0.39f), context.Log);
            string[] stones = { "M_Escombro_Concreto_A", "M_Escombro_Concreto_B" };
            const int count = 12;
            for (int i = 0; i < count; i++)
            {
                float angle = Mathf.PI * 2f * i / count;
                Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * (FireRadius + 0.2f);
                station.Prop("Piedra_" + i, context.Mesh(stones[i % 2]), stone, center + offset + new Vector3(0f, 0.08f, 0f),
                    new Vector3(0f, 31f * i, 0f), Vector3.one * 1.1f);
            }

            // Vista: el prefab reutilizable (no es dirigida: dibuja cada FlameCue donde diga).
            station.ViewPrefab(viewPrefab, Vector3.zero);
        }
    }
}
