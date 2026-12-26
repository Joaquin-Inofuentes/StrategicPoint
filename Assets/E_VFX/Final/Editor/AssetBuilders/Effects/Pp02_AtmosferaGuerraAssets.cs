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
    /// PP-02 · Humo, polvo y niebla de guerra: material OBLIGATORIO <c>Materials/PP-02_Atmosfera.mat</c> (feature
    /// "PP-02 Atmosfera", requisito Depth), config de la vista, instalador, escenario, prefab de vista y estación Monitor
    /// con un corredor de cinco pilares a profundidad creciente (de 4 a 13 m de la cámara del monitor: el diorama
    /// termina en su fondo a z = +6). Además de Weather y Wind, la estación instala GrenadeModel para la explosión de
    /// 4 s de la ficha (el seed no lista un modelo que publique ExplosionOccurred).
    /// </summary>
    public sealed class Pp02_AtmosferaGuerraAssets : IEffectAssetBuilder
    {
        public const string MaterialPath = "Materials/PP-02_Atmosfera.mat";
        public const string ConfigPath = "Data/ViewConfigs/Pp02_AtmosferaGuerraViewConfig.asset";
        public const string InstallerPath = "Data/Installers/Effects/Pp02_AtmosferaGuerraInstaller.asset";
        public const string ScenarioPath = "Data/Scenarios/Pp02_AtmosferaGuerraScenario.asset";
        public const string ViewPrefabPath = "Prefabs/Views/Pp02_AtmosferaGuerraView.prefab";

        /// <summary>Profundidades (z del diorama) de los cinco pilares; la cámara del monitor está en z = -7.</summary>
        public static readonly float[] PillarDepths = { -3f, -0.5f, 2f, 4f, 5.5f };

        public static readonly Vector3 ExplosionPoint = new Vector3(0.4f, 0f, 2.6f);

        public string EffectCode => "PP-02";

        public int Order => 100;

        public void Build(IAssetBuildContext context)
        {
            // 1 · Material de la pasada (estilo); los dinámicos son globals por cámara.
            context.Material(MaterialPath, Pp02_AtmosferaGuerraGraphs.GraphPath, m =>
            {
                m.SetColor("_ColorBosque", new Color(0.40f, 0.50f, 0.43f, 1f));
                m.SetColor("_ColorCiudad", new Color(0.52f, 0.46f, 0.38f, 1f));
                m.SetColor("_ColorSol", new Color(1f, 0.80f, 0.52f, 1f));
                m.SetColor("_ColorPolvo", new Color(0.46f, 0.37f, 0.27f, 1f));
                m.SetFloat("_OpacidadMaxima", 0.75f);
                m.SetFloat("_InicioNiebla", 3f);
                m.SetFloat("_EscalaDensidad", 0.25f);
                m.SetFloat("_AlturaTope", 6f);
                m.SetFloat("_CaidaAltura", 5f);
                m.SetFloat("_EscalaHumo", 0.2f);
                // Ola 5: el humo se apaga a partir de Alcance Humo (y en el cielo) para no dibujar rayas verticales, y
                // la viñeta cumple el criterio (d) de la ficha (esquinas con 70 % o menos de la luz del centro): con
                // 0,35 / 0,75 las esquinas quedaban al 89-97 %. Valores en el grafo (fuente única).
                m.SetFloat("_AlcanceHumo", Pp02_AtmosferaGuerraGraphs.DefaultSmokeReach);
                m.SetFloat("_IntensidadVineta", Pp02_AtmosferaGuerraGraphs.DefaultVignetteIntensity);
                m.SetFloat("_RadioVineta", Pp02_AtmosferaGuerraGraphs.DefaultVignetteRadius);
            });

            // 2 · Config de la vista.
            Pp02_AtmosferaGuerraViewConfig config = context.Data<Pp02_AtmosferaGuerraViewConfig>(ConfigPath, c =>
            {
                c.ThemeGlobal = "_VFX_AtmosTema";
                c.DensityGlobal = "_VFX_AtmosDensidad";
                c.DustGlobal = "_VFX_AtmosPolvo";
                c.WindGlobal = "_VFX_AtmosViento";
                c.DustDecaySeconds = 6f;
                c.WindSmoothSeconds = 1f;
                c.MinBlendSeconds = 0.05f;
                c.SnapFirstCue = true;
                c.Epsilon = 0.001f;
            });

            // 3 · Instalador del efecto.
            Pp02_AtmosferaGuerraInstaller installer = context.Data<Pp02_AtmosferaGuerraInstaller>(InstallerPath, i =>
            {
                i.Settings = Pp02_AtmosferaGuerraControllerSettings.CreateDefault();
            });

            // 4 · Escenario.
            Pp02_AtmosferaGuerraScenarioAsset scenario = context.Data<Pp02_AtmosferaGuerraScenarioAsset>(ScenarioPath, null);

            // 5 · Prefab de vista reutilizable (EC-01 y EX-02 lo instancian con station.ViewPrefab).
            GameObject viewPrefab = context.Prefab(ViewPrefabPath, () =>
            {
                var root = new GameObject("Pp02_AtmosferaGuerraView");
                root.AddComponent<Pp02_AtmosferaGuerraView>().Configure(config);
                return root;
            });

            // 6 · Estación Monitor.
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

            context.Log.Info("PP-02: estación lista (material " + MaterialPath + ", vista " + viewPrefab.name + ").");
        }

        private static void BuildStation(IAssetBuildContext context, StationBuilder station, GameObject viewPrefab,
            Pp02_AtmosferaGuerraInstaller installer, Pp02_AtmosferaGuerraScenarioAsset scenario)
        {
            Transform diorama = station.Diorama;
            Vector3 origin = station.ContentOrigin;
            station.Anchor(Pp02_AtmosferaGuerraScenario.ExplosionAnchor, origin + ExplosionPoint);

            Mesh cajon = context.Mesh("M_Cajon");
            Mesh barril = context.Mesh("M_Barril");
            Mesh muro = context.Mesh("M_Muro_Panel");
            for (int i = 0; i < PillarDepths.Length; i++)
            {
                float side = i % 2 == 0 ? -1.5f : 1.5f;
                station.Prop("Pilar_" + i, cajon, null, new Vector3(side, 0f, PillarDepths[i]), Vector3.zero,
                    new Vector3(0.6f / 0.7f, 3.2f / 0.5f, 0.6f / 0.5f), diorama);
            }

            // Paredes bajas a los costados del corredor y algo de utilería para leer la profundidad.
            station.Prop("Pared_Izq", muro, null, new Vector3(-3.2f, 0f, 1f), new Vector3(0f, -90f, 0f), new Vector3(3.3f, 0.7f, 1f), diorama);
            station.Prop("Pared_Der", muro, null, new Vector3(3.2f, 0f, 1f), new Vector3(0f, 90f, 0f), new Vector3(3.3f, 0.7f, 1f), diorama);
            station.Prop("Barril_A", barril, null, new Vector3(-0.6f, 0f, -1.8f), Vector3.zero, Vector3.one, diorama);
            station.Prop("Barril_B", barril, null, new Vector3(0.9f, 0f, 3.4f), new Vector3(0f, 25f, 0f), Vector3.one, diorama);
            station.Prop("Cajon_A", cajon, null, new Vector3(0.7f, 0f, 0.6f), new Vector3(0f, 15f, 0f), Vector3.one, diorama);

            station.ViewPrefab(viewPrefab, Vector3.zero);
            station.Installers(
                context.ModelInstaller<WeatherModelInstaller>(),
                context.ModelInstaller<WindModelInstaller>(),
                context.ModelInstaller<GrenadeModelInstaller>(),
                installer);
            station.Scenario(scenario);
            station.Save();
        }
    }
}
