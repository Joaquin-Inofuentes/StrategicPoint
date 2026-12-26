// VFXFinal · A4 · contrato v1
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
    /// SH-TR-02 · assets: material del vidrio, config de la vista, instalador (controller + copia del Destructible con
    /// PublishOnEveryHit), escenario, prefab de vista reutilizable y estación (tarima con marco, paño de 2 x 1,5 m y
    /// utilería de colores detrás para que la refracción se note).
    /// </summary>
    public sealed class ShTr02_VidrioRotoAssets : IEffectAssetBuilder
    {
        public const string MaterialPath = "Materials/SH-TR-02_VidrioRoto.mat";
        public const string ConfigPath = "Data/ViewConfigs/ShTr02_VidrioRotoViewConfig.asset";
        public const string InstallerPath = "Data/Installers/Effects/ShTr02_VidrioRotoInstaller.asset";
        public const string DestructiblePath = "Data/Installers/Effects/ShTr02_VidrioRoto_Destructible.asset";
        public const string ScenarioPath = "Data/Scenarios/ShTr02_VidrioRotoScenario.asset";
        public const string ViewPrefabPath = "Prefabs/Views/ShTr02_VidrioRotoView.prefab";

        /// <summary>Centro del paño sobre el piso de la tarima (local de la estación, sin FloorHeight).</summary>
        private static readonly Vector3 PaneCenterAboveFloor = new Vector3(0f, 1.25f, 0.6f);

        /// <summary>Punto de las balas: arriba a la derecha del centro del paño (las grietas crecen desde ahí).</summary>
        private static readonly Vector3 ImpactOffset = new Vector3(0.35f, 0.2f, 0f);

        public string EffectCode => "SH-TR-02";

        public int Order => 100;

        public void Build(IAssetBuildContext context)
        {
            // 1 · Material del paño (shader del grafo del paso 03).
            Material glass = context.Material(MaterialPath, ShTr02_VidrioRotoGraphs.GraphPath, m =>
            {
                m.SetFloat("_Opacidad", 0.55f);       // INT-3: 0,15 -> 0,55 y grietas más anchas: el vidrio y las esquirlas se leen
                m.SetFloat("_FuerzaRefraccion", 0.02f);
                m.SetFloat("_AnchoGrieta", 0.065f);
                m.SetFloat("_VelocidadEstallido", 1.6f);   // INT-3: más cerca del marco: en el héroe quedan más esquirlas en cuadro (0,93 % < 1 % con 2)
            });

            // 2 · Config de la vista.
            ShTr02_VidrioRotoViewConfig config = context.Data<ShTr02_VidrioRotoViewConfig>(ConfigPath, c =>
            {
                c.CrackSeconds = 0.15f;
                c.ShatterSeconds = 1.1f;   // INT-3: 0,8 -> 1,1 s, el vuelo se ve más
                c.PaneWidth = 2f;
                c.PaneHeight = 1.5f;
            });

            // 3 · Instalador del efecto y copia propia del Destructible (la primera bala no cambia de etapa: sin
            //     PublishOnEveryHit no se vería).
            ShTr02_VidrioRotoInstaller installer = context.Data<ShTr02_VidrioRotoInstaller>(InstallerPath, i =>
            {
                i.Settings = Controller.Effects.ShTr02_VidrioRotoControllerSettings.CreateDefault();
            });
            DestructibleModelInstaller destructible = context.Data<DestructibleModelInstaller>(DestructiblePath, i =>
            {
                DestructibleSettings settings = DestructibleSettings.CreateDefault();
                settings.PublishOnEveryHit = true;
                i.SettingsAsset = null;
                i.Settings = settings;
            });

            // 4 · Escenario.
            ShTr02_VidrioRotoScenarioAsset scenario = context.Data<ShTr02_VidrioRotoScenarioAsset>(ScenarioPath, null);

            // 5 · Prefab de vista reutilizable (sin objetivos: la estación o un complejo los agregan con AddTargets).
            GameObject viewPrefab = context.Prefab(ViewPrefabPath, () =>
            {
                var root = new GameObject("ShTr02_VidrioRotoView");
                root.AddComponent<ShTr02_VidrioRotoView>().Configure(config);
                return root;
            });

            // 6 · Estación.
            StationBuilder station = context.Station(EffectCode);
            try
            {
                BuildStation(context, station, glass, viewPrefab);
                station.Installers(destructible, installer);
                station.Scenario(scenario);
                station.Ground(SurfaceKind.Concrete, station.FloorHeight);
                station.Save();
            }
            catch
            {
                station.Discard();
                throw;
            }

            context.Log.Info("SH-TR-02: estación lista.");
        }

        private static void BuildStation(IAssetBuildContext context, StationBuilder station, Material glass, GameObject viewPrefab)
        {
            float floor = station.FloorHeight;
            Vector3 pane = station.ContentOrigin + PaneCenterAboveFloor + new Vector3(0f, floor, 0f);
            station.Anchor(ShTr02_VidrioRotoScenario.GlassKey, pane);
            station.Anchor(ShTr02_VidrioRotoScenario.ImpactAnchor, pane + ImpactOffset);

            // Paño (M_Vidrio_Esquirlas: 2 x 1,5, pivote en el centro, cara a -Z).
            GameObject glassObject = station.Prop("Vidrio", context.Mesh("M_Vidrio_Esquirlas"), glass, pane, Vector3.zero, Vector3.one);
            MeshRenderer glassRenderer = glassObject.GetComponent<MeshRenderer>();
            glassRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            station.Entity(glassObject, ShTr02_VidrioRotoScenario.GlassKey);

            // Marco de madera oscura (4 listones de M_Cajon escalado; el pivote del cajón está en el centro de su base).
            Mesh box = context.Mesh("M_Cajon");
            Material frame = ShowcaseBuildUtil.Lit("MAT_SH-TR-02_Marco", new Color(0.22f, 0.15f, 0.10f), context.Log);
            const float bar = 0.08f;
            const float depth = 0.1f;
            Vector3 boxSize = box.bounds.size;
            float paneHalfW = 1f;
            float paneHalfH = 0.75f;
            Vector3 side = new Vector3(bar / boxSize.x, (paneHalfH * 2f + bar * 2f) / boxSize.y, depth / boxSize.z);
            Vector3 top = new Vector3((paneHalfW * 2f + bar * 2f) / boxSize.x, bar / boxSize.y, depth / boxSize.z);
            station.Prop("Marco_Izquierdo", box, frame, pane + new Vector3(-paneHalfW - bar * 0.5f, -paneHalfH - bar, 0f), Vector3.zero, side);
            station.Prop("Marco_Derecho", box, frame, pane + new Vector3(paneHalfW + bar * 0.5f, -paneHalfH - bar, 0f), Vector3.zero, side);
            station.Prop("Marco_Superior", box, frame, pane + new Vector3(0f, paneHalfH, 0f), Vector3.zero, top);
            station.Prop("Marco_Inferior", box, frame, pane + new Vector3(0f, -paneHalfH - bar, 0f), Vector3.zero, top);
            // Pie del marco hasta la tarima.
            float legHeight = pane.y - paneHalfH - bar - floor;
            if (legHeight > 0.01f)
            {
                Vector3 leg = new Vector3(bar / boxSize.x, legHeight / boxSize.y, depth / boxSize.z);
                station.Prop("Pata_Izquierda", box, frame, new Vector3(pane.x - paneHalfW, floor, pane.z), Vector3.zero, leg);
                station.Prop("Pata_Derecha", box, frame, new Vector3(pane.x + paneHalfW, floor, pane.z), Vector3.zero, leg);
            }

            // Utilería de colores detrás: franjas verticales vivas y objetos (la refracción corre sus bordes).
            Mesh quad = context.Mesh("M_Quad");
            Color[] stripes =
            {
                new Color(0.85f, 0.18f, 0.12f), new Color(0.95f, 0.78f, 0.15f), new Color(0.15f, 0.45f, 0.85f),
                new Color(0.20f, 0.65f, 0.30f),
            };
            for (int i = 0; i < stripes.Length; i++)
            {
                Material m = ShowcaseBuildUtil.Lit("MAT_SH-TR-02_Franja" + i, stripes[i], context.Log);
                float x = -0.9f + 0.6f * i;
                station.Prop("Franja_" + i, quad, m, station.ContentOrigin + new Vector3(x, floor + 1.45f, 2.6f), Vector3.zero,
                    new Vector3(0.6f, 2.2f, 1f));
            }

            Material red = ShowcaseBuildUtil.Lit("MAT_SH-TR-02_Barril", new Color(0.7f, 0.12f, 0.08f), context.Log);
            Material crate = ShowcaseBuildUtil.Lit("MAT_SH-TR-02_Cajon", new Color(0.55f, 0.42f, 0.22f), context.Log);
            station.Prop("Barril", context.Mesh("M_Barril"), red, station.ContentOrigin + new Vector3(-0.7f, floor, 1.8f), Vector3.zero, Vector3.one * 1.2f);
            station.Prop("Cajon_Abajo", box, crate, station.ContentOrigin + new Vector3(0.55f, floor, 1.9f), new Vector3(0f, 15f, 0f), Vector3.one * 1.3f);
            station.Prop("Cajon_Arriba", box, crate, station.ContentOrigin + new Vector3(0.5f, floor + 0.65f, 1.9f), new Vector3(0f, -10f, 0f), Vector3.one);

            // Vista: el prefab reutilizable, dirigida al paño.
            GameObject view = station.ViewPrefab(viewPrefab, Vector3.zero);
            if (station.AddTargets(view, glassObject) == 0)
            {
                context.Log.Warn("SH-TR-02: el prefab de vista no tiene vistas dirigidas.");
            }
        }
    }
}
