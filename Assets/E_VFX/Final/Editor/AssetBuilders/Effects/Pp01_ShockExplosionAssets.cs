// VFXFinal · A5 · contrato v1
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Editor.Showcase;
using DaVinci.VFXFinal.Model;
using DaVinci.VFXFinal.Showcase.Scenarios;
using DaVinci.VFXFinal.View.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// PP-01 · Shock de explosión: material OBLIGATORIO <c>Materials/PP-01_Shock.mat</c> (feature "PP-01 Shock"), config
    /// de la vista, instalador, escenario, prefab de vista y estación Monitor con una calle en miniatura. La estación usa
    /// una copia propia del instalador de BombardmentModel con el primer impacto a 0,5 s (el compartido tarda 2 s).
    /// </summary>
    public sealed class Pp01_ShockExplosionAssets : IEffectAssetBuilder
    {
        public const string MaterialPath = "Materials/PP-01_Shock.mat";
        public const string ConfigPath = "Data/ViewConfigs/Pp01_ShockExplosionViewConfig.asset";
        public const string InstallerPath = "Data/Installers/Effects/Pp01_ShockExplosionInstaller.asset";
        public const string BombardmentPath = "Data/Installers/Effects/Pp01_ShockExplosion_Bombardment.asset";
        public const string ScenarioPath = "Data/Scenarios/Pp01_ShockExplosionScenario.asset";
        public const string ViewPrefabPath = "Prefabs/Views/Pp01_ShockExplosionView.prefab";

        /// <summary>Puntos de las explosiones en el diorama (locales al diorama).</summary>
        public static readonly Vector3 PointA = new Vector3(-0.8f, 0f, 1f);
        public static readonly Vector3 PointB = new Vector3(1.4f, 0f, 4.5f);

        public string EffectCode => "PP-01";

        public int Order => 100;

        public void Build(IAssetBuildContext context)
        {
            // 1 · Material de la pasada (estilo); los dinámicos son globals por cámara.
            context.Material(MaterialPath, Pp01_ShockExplosionGraphs.GraphPath, m =>
            {
                m.SetFloat("_RadioMaximo", 1.2f);
                // INT-3: en el héroe (0,8 s) el destello lavaba toda la imagen y el anillo no se leía: menos destello,
                // anillo más ancho y con más distorsión y aberración.
                m.SetFloat("_AnchoAnillo", 0.12f);
                m.SetFloat("_AmplitudDistorsion", 0.05f);
                m.SetFloat("_FrecuenciaOndas", 30f);
                m.SetFloat("_AberracionCromatica", 0.014f);
                m.SetFloat("_Sacudida", 0.006f);
                m.SetFloat("_Destello", 0.22f);
            });

            // 2 · Config de la vista.
            Pp01_ShockExplosionViewConfig config = context.Data<Pp01_ShockExplosionViewConfig>(ConfigPath, c =>
            {
                c.CenterGlobal = "_VFX_ShockCenter";
                c.ProgressGlobal = "_VFX_ShockProgress";
                c.StrengthGlobal = "_VFX_ShockStrength";
                c.RemainingExponent = 2f;
                c.MinDurationSeconds = 0.05f;
            });

            // 3 · Instalador del efecto y copia del instalador del bombardeo (misma Key: el ámbito instala uno solo).
            Pp01_ShockExplosionInstaller installer = context.Data<Pp01_ShockExplosionInstaller>(InstallerPath, i =>
            {
                i.Settings = Pp01_ShockExplosionControllerSettings.CreateDefault();
            });
            BombardmentModelInstaller bombardment = context.Data<BombardmentModelInstaller>(BombardmentPath, i =>
            {
                BombardmentSettings s = BombardmentSettings.CreateDefault();
                s.FirstImpactDelaySeconds = 0.5f;
                s.WhistleLeadSeconds = 0.4f;
                s.ShellPower01 = 1f;
                s.FlareTailSeconds = 0.5f;
                i.SettingsAsset = null;
                i.Settings = s;
            });

            // 4 · Escenario.
            Pp01_ShockExplosionScenarioAsset scenario = context.Data<Pp01_ShockExplosionScenarioAsset>(ScenarioPath, null);

            // 5 · Prefab de vista reutilizable (EC-01 lo instancia con station.ViewPrefab).
            GameObject viewPrefab = context.Prefab(ViewPrefabPath, () =>
            {
                var root = new GameObject("Pp01_ShockExplosionView");
                root.AddComponent<Pp01_ShockExplosionView>().Configure(config);
                return root;
            });

            // 6 · Estación Monitor.
            StationBuilder station = context.Station(EffectCode);
            try
            {
                BuildStation(context, station, viewPrefab, installer, bombardment, scenario);
            }
            catch
            {
                station.Discard();
                throw;
            }

            context.Log.Info("PP-01: estación lista (material " + MaterialPath + ", vista " + viewPrefab.name + ").");
        }

        private static void BuildStation(IAssetBuildContext context, StationBuilder station, GameObject viewPrefab,
            Pp01_ShockExplosionInstaller installer, BombardmentModelInstaller bombardment, Pp01_ShockExplosionScenarioAsset scenario)
        {
            Transform diorama = station.Diorama;
            Vector3 origin = station.ContentOrigin;
            station.Anchor(Pp01_ShockExplosionScenario.AnchorA, origin + PointA);
            station.Anchor(Pp01_ShockExplosionScenario.AnchorB, origin + PointB);

            // Calle en miniatura: dos filas de bloques (cajón escalado), con barriles, cajones y sacos sobre la calle.
            Mesh cajon = context.Mesh("M_Cajon");
            Mesh barril = context.Mesh("M_Barril");
            Mesh saco = context.Mesh("M_Saco_Arena");
            Mesh muro = context.Mesh("M_Muro_Panel");
            float[] depths = { -1f, 2f, 5f };
            float[] leftHeights = { 3f, 4.2f, 2.6f };
            float[] rightHeights = { 2.4f, 3.6f, 4.6f };
            for (int i = 0; i < depths.Length; i++)
            {
                station.Prop("Bloque_Izq_" + i, cajon, null, new Vector3(-3.7f, 0f, depths[i]), Vector3.zero,
                    BlockScale(2f, leftHeights[i], 2.6f), diorama);
                station.Prop("Bloque_Der_" + i, cajon, null, new Vector3(3.7f, 0f, depths[i]), Vector3.zero,
                    BlockScale(2f, rightHeights[i], 2.6f), diorama);
            }

            station.Prop("Muro_Fondo", muro, null, new Vector3(0f, 0f, 5.6f), Vector3.zero, new Vector3(1.4f, 1.3f, 1f), diorama);
            station.Prop("Barril_A", barril, null, new Vector3(-2.2f, 0f, 0.2f), Vector3.zero, Vector3.one, diorama);
            station.Prop("Barril_B", barril, null, new Vector3(2.3f, 0f, 2.8f), new Vector3(0f, 30f, 0f), Vector3.one, diorama);
            station.Prop("Cajon_A", cajon, null, new Vector3(2.0f, 0f, -0.6f), new Vector3(0f, 18f, 0f), Vector3.one, diorama);
            station.Prop("Cajon_B", cajon, null, new Vector3(-1.9f, 0f, 3.5f), new Vector3(0f, -12f, 0f), Vector3.one, diorama);
            for (int i = 0; i < 3; i++)
            {
                station.Prop("Saco_" + i, saco, null, new Vector3(0.4f + 0.6f * i, 0f, -2.2f), new Vector3(0f, i * 5f, 0f), Vector3.one, diorama);
            }

            station.ViewPrefab(viewPrefab, Vector3.zero);
            station.Installers(
                bombardment,
                context.ModelInstaller<GrenadeModelInstaller>(),
                installer);
            station.Scenario(scenario);
            station.Save();
        }

        /// <summary>Escala del cajón de la forja (0,7 x 0,5 x 0,5) para un bloque de ancho x alto x fondo.</summary>
        private static Vector3 BlockScale(float width, float height, float depth)
        {
            return new Vector3(width / 0.7f, height / 0.5f, depth / 0.5f);
        }
    }
}
