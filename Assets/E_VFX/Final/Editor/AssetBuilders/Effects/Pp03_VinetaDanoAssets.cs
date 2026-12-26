// VFXFinal · A5 · contrato v1
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Editor.Showcase;
using DaVinci.VFXFinal.Showcase.Scenarios;
using DaVinci.VFXFinal.View.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// PP-03 · Viñeta roja de daño: material OBLIGATORIO <c>Materials/PP-03_Vineta.mat</c> (lo busca el renderer para
    /// la feature "PP-03 Vineta"), config de la vista, instalador, escenario, prefab de vista y estación Monitor con un
    /// diorama neutro (muro, cajones, barriles y sacos grises: el rojo de la viñeta se lee sobre cualquier fondo).
    /// </summary>
    public sealed class Pp03_VinetaDanoAssets : IEffectAssetBuilder
    {
        public const string MaterialPath = "Materials/PP-03_Vineta.mat";
        public const string ConfigPath = "Data/ViewConfigs/Pp03_VinetaDanoViewConfig.asset";
        public const string InstallerPath = "Data/Installers/Effects/Pp03_VinetaDanoInstaller.asset";
        public const string ScenarioPath = "Data/Scenarios/Pp03_VinetaDanoScenario.asset";
        public const string ViewPrefabPath = "Prefabs/Views/Pp03_VinetaDanoView.prefab";

        public string EffectCode => "PP-03";

        public int Order => 100;

        public void Build(IAssetBuildContext context)
        {
            // 1 · Material de la pasada de pantalla completa (valores de estilo; los dinámicos son globals por cámara).
            context.Material(MaterialPath, Pp03_VinetaDanoGraphs.GraphPath, m =>
            {
                // INT-3: rojo más oscuro (sangre, no rojo de pantalla) y venas más marcadas: en la captura el borde era
                // un rojo plano y saturado que tapaba media pantalla.
                m.SetColor("_ColorDano", new Color(0.5f, 0.015f, 0.02f, 1f));
                m.SetColor("_ColorQuemadura", new Color(1f, 0.45f, 0.06f, 1f));
                m.SetFloat("_RadioBase", 0.85f);
                m.SetFloat("_Suavidad", 0.35f);
                m.SetFloat("_IntensidadVenas", 0.65f);
                m.SetFloat("_PulsacionesPorMinuto", 96f);
            });

            // 2 · Config de la vista.
            Pp03_VinetaDanoViewConfig config = context.Data<Pp03_VinetaDanoViewConfig>(ConfigPath, c =>
            {
                c.HitGlobal = "_VFX_VinetaGolpe";
                c.LowHealthGlobal = "_VFX_VinetaVidaBaja";
                c.BurningGlobal = "_VFX_VinetaQuemando";
                c.DirectionGlobal = "_VFX_VinetaDireccion";
                c.HitDecaySeconds = 0.6f;
                c.HitDecayExponent = 2f;
                c.SmoothSeconds = 0.3f;
                c.Epsilon = 0.001f;
                c.MinScreenDirection = 0.05f;
            });

            // 3 · Instalador del efecto con los ajustes del controller.
            Pp03_VinetaDanoInstaller installer = context.Data<Pp03_VinetaDanoInstaller>(InstallerPath, i =>
            {
                i.Settings = Pp03_VinetaDanoControllerSettings.CreateDefault();
            });

            // 4 · Escenario.
            Pp03_VinetaDanoScenarioAsset scenario = context.Data<Pp03_VinetaDanoScenarioAsset>(ScenarioPath, null);

            // 5 · Prefab de vista reutilizable (EC-02 lo instancia con station.ViewPrefab).
            GameObject viewPrefab = context.Prefab(ViewPrefabPath, () =>
            {
                var root = new GameObject("Pp03_VinetaDanoView");
                root.AddComponent<Pp03_VinetaDanoView>().Configure(config);
                return root;
            });

            // 6 · Estación Monitor: el efecto vive en el diorama que filma la cámara del monitor.
            StationBuilder station = context.Station(EffectCode);
            try
            {
                BuildStation(context, station, viewPrefab, installer, scenario);
            }
            catch
            {
                station.Discard();
                throw;
            }

            context.Log.Info("PP-03: estación lista (material " + MaterialPath + ", vista " + viewPrefab.name + ").");
        }

        private static void BuildStation(IAssetBuildContext context, StationBuilder station, GameObject viewPrefab,
            Pp03_VinetaDanoInstaller installer, Pp03_VinetaDanoScenarioAsset scenario)
        {
            Transform diorama = station.Diorama;
            Vector3 origin = station.ContentOrigin;
            station.Anchor(Pp03_VinetaDanoScenario.PlayerAnchor, origin + StationBuilder.DefaultCameraAnchor);

            Mesh muro = context.Mesh("M_Muro_Panel");
            Mesh cajon = context.Mesh("M_Cajon");
            Mesh barril = context.Mesh("M_Barril");
            Mesh saco = context.Mesh("M_Saco_Arena");
            station.Prop("Muro", muro, null, new Vector3(0f, 0f, 3f), Vector3.zero, new Vector3(1.6f, 1.2f, 1f), diorama);
            station.Prop("Cajon_A", cajon, null, new Vector3(-2.3f, 0f, 1.4f), new Vector3(0f, 12f, 0f), Vector3.one, diorama);
            station.Prop("Cajon_B", cajon, null, new Vector3(-1.5f, 0f, 1.8f), new Vector3(0f, -8f, 0f), Vector3.one, diorama);
            station.Prop("Cajon_C", cajon, null, new Vector3(-1.9f, 0.5f, 1.6f), new Vector3(0f, 25f, 0f), Vector3.one, diorama);
            station.Prop("Barril_A", barril, null, new Vector3(2.1f, 0f, 1.2f), Vector3.zero, Vector3.one, diorama);
            station.Prop("Barril_B", barril, null, new Vector3(2.8f, 0f, 1.9f), new Vector3(0f, 40f, 0f), Vector3.one, diorama);
            for (int i = 0; i < 4; i++)
            {
                float x = -0.9f + 0.6f * i;
                station.Prop("Saco_" + i, saco, null, new Vector3(x, 0f, -0.4f), new Vector3(0f, (i % 2) * 6f, 0f), Vector3.one, diorama);
                if (i < 3)
                {
                    station.Prop("Saco_Alto_" + i, saco, null, new Vector3(x + 0.3f, 0.155f, -0.4f), Vector3.zero, Vector3.one, diorama);
                }
            }

            station.ViewPrefab(viewPrefab, Vector3.zero);
            station.Installers(
                context.ModelInstaller<VitalsModelInstaller>(),
                context.ModelInstaller<CombustionModelInstaller>(),
                installer);
            station.Scenario(scenario);
            station.Save();
        }
    }
}
