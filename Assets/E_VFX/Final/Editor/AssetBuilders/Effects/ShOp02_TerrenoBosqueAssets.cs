// VFXFinal · A1 · contrato v1 · ola 5 (W5_H2): cámara sobre los charcos, mezcla de la vista 0,5 s, reflejo del cielo
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Showcase;
using DaVinci.VFXFinal.Showcase.Scenarios;
using DaVinci.VFXFinal.View.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// SH-OP-02 · assets: material del terreno, config, instalador, escenario, prefab de vista reutilizable y la estación
    /// (tarima cubierta por el parche M_Terreno_Parche de 6 x 6 m con lomas de hasta 1,2 m; WeatherModel).
    /// <para>
    /// Ola 5 (REV-A §2): la cámara sube a 3,1 m y mira hacia abajo (~22°) para ver desde arriba la franja baja del frente,
    /// donde se juntan los charcos (la estándar, a 1,7 m de alto, los veía de canto). Queda en z = -7 como la estándar: la
    /// ficha se ubica a 4,5 m de la cámara en horizontal y así sigue delante de la tarima, no clavada en el terreno. La
    /// vista mezcla en 0,5 s en vez de 1 s (con 1 s la humedad mostrada iba ~0,3 por detrás del modelo y en el héroe
    /// llegaba a 0,35).
    /// </para>
    /// </summary>
    public sealed class ShOp02_TerrenoBosqueAssets : IEffectAssetBuilder
    {
        public const string MaterialPath = "Materials/SH-OP-02_TerrenoBosque.mat";
        public const string ViewConfigPath = "Data/ViewConfigs/ShOp02_TerrenoBosqueViewConfig.asset";
        public const string InstallerPath = "Data/Installers/Effects/ShOp02_TerrenoBosqueInstaller.asset";
        public const string ScenarioPath = "Data/Scenarios/ShOp02_TerrenoBosqueScenario.asset";
        public const string ViewPrefabPath = "Prefabs/Views/ShOp02_TerrenoBosqueView.prefab";

        /// <summary>
        /// El parche mide lo mismo que la tarima (6 x 6) y vale y = 0 en el borde: se apoya 1 cm arriba para que el borde
        /// no titile contra la cara de la tarima.
        /// </summary>
        public const float Lift = 0.01f;

        /// <summary>Segundos de mezcla de la vista (config generada). Ola 5: 0,5 (antes 1).</summary>
        public const float ViewBlendSeconds = 0.5f;

        /// <summary>
        /// Cámara de la estación (relativa al origen del contenido): a 3,1 m de alto, mira el parche desde ~22 grados para
        /// que se vean los charcos de la franja baja del frente. z = -7 como la estándar (la ficha queda donde siempre).
        /// </summary>
        public static readonly Vector3 CameraEye = new Vector3(0f, 3.1f, -7f);

        public static readonly Vector3 CameraTarget = new Vector3(0f, 0.45f, -0.4f);

        public string EffectCode => "SH-OP-02";

        public int Order => 100;

        public void Build(IAssetBuildContext context)
        {
            Material material = context.Material(MaterialPath, ShOp02_TerrenoBosqueGraphs.GraphPath, m =>
            {
                m.SetColor("_ColorBarro", ShOp02_TerrenoBosqueGraphs.DefaultMudColor);
                m.SetColor("_ColorHojas", ShOp02_TerrenoBosqueGraphs.DefaultLeavesColor);
                m.SetColor("_ColorPasto", ShOp02_TerrenoBosqueGraphs.DefaultGrassColor);
                m.SetColor("_ColorRoca", ShOp02_TerrenoBosqueGraphs.DefaultRockColor);
                m.SetFloat("_EscalaTextura", ShOp02_TerrenoBosqueGraphs.DefaultTextureScale);
                m.SetFloat("_AlturaBarro", ShOp02_TerrenoBosqueGraphs.DefaultMudHeight);
                m.SetFloat("_AlturaPasto", ShOp02_TerrenoBosqueGraphs.DefaultGrassHeight);
                m.SetFloat("_PendienteRoca", ShOp02_TerrenoBosqueGraphs.DefaultRockSlope);
                m.SetFloat("_DurezaMezcla", ShOp02_TerrenoBosqueGraphs.DefaultBlendHardness);
                m.SetColor("_ColorReflejo", ShOp02_TerrenoBosqueGraphs.DefaultReflectionColor);
                m.SetFloat("_ReflejoCielo", ShOp02_TerrenoBosqueGraphs.DefaultSkyReflection);
                m.SetFloat("_Humedad", 0f);
                m.SetFloat("_IntensidadLluvia", 0f);
                m.SetFloat("_CoberturaCeniza", 0f);
            });

            ShOp02_TerrenoBosqueViewConfig config = context.Data<ShOp02_TerrenoBosqueViewConfig>(ViewConfigPath, c =>
            {
                c.BlendSeconds = ViewBlendSeconds;
            });

            ShOp02_TerrenoBosqueInstaller installer = context.Data<ShOp02_TerrenoBosqueInstaller>(InstallerPath, null);
            ShOp02_TerrenoBosqueScenarioAsset scenario = context.Data<ShOp02_TerrenoBosqueScenarioAsset>(ScenarioPath, null);

            context.Prefab(ViewPrefabPath, () =>
            {
                var root = new GameObject("ShOp02_TerrenoBosqueView");
                root.AddComponent<ShOp02_TerrenoBosqueView>().Configure(config);
                return root;
            });

            StationBuilder station = context.Station(EffectCode);
            Vector3 center = station.ContentOrigin + new Vector3(0f, station.FloorHeight + Lift, 0f);
            GameObject terrain = station.Prop("Terreno", context.Mesh("M_Terreno_Parche"), material, center, Vector3.zero, Vector3.one);

            ShOp02_TerrenoBosqueView view = station.View<ShOp02_TerrenoBosqueView>("TerrenoBosque", Vector3.zero);
            view.Configure(config);
            view.ClearTargets();
            view.AddTarget(terrain);

            station.CameraAnchor(station.ContentOrigin + CameraEye, station.ContentOrigin + CameraTarget);
            station.Installers(context.ModelInstaller<WeatherModelInstaller>(), installer);
            station.Scenario(scenario);
            station.Ground(SurfaceKind.Dirt, station.FloorHeight);
            station.Save();
            context.Log.Info("SH-OP-02: estación lista (parche de terreno, vista, Weather, cámara sobre los charcos).");
        }
    }
}
