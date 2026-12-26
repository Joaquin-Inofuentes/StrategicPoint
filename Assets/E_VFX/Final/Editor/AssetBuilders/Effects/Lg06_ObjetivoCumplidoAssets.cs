// VFXFinal · WP-22 · contrato v2-SP
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Composition.Installers.Game;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Editor.F2;
using DaVinci.VFXFinal.Editor.Showcase;
using DaVinci.VFXFinal.Showcase.Scenarios;
using DaVinci.VFXFinal.View.Effects;
using UnityEngine;
using UnityEngine.Rendering;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// LG-06 · Objetivo cumplido: materiales de la columna y de la onda, config de la vista, instalador, escenario,
    /// prefab de vista (raíz con <see cref="Lg06_ObjetivoCumplidoView"/> y, como hijos, <see cref="BeaconSlots"/>
    /// columnas sobre <c>M_Columna_Baliza</c> y <see cref="RingSlots"/> ondas sobre <c>M_Anillo_Suelo</c>, con su
    /// material asignado acá: la vista no instancia nada) y estación Arena interactiva (fila 8, columna 0) con los
    /// círculos A y B y una torre. La estación instala el modelo real del guion (ObjectiveMirrorModel, WP-11).
    /// Necesita las mallas de WP-17 (<c>F2Forja</c> antes que <c>GenerateAll</c>).
    /// </summary>
    public sealed class Lg06_ObjetivoCumplidoAssets : IEffectAssetBuilder
    {
        public const string BeaconMaterialPath = "Materials/LG-06_BalizaObjetivo.mat";
        public const string RingMaterialPath = "Materials/LG-06_OndaObjetivo.mat";
        public const string ConfigPath = "Data/ViewConfigs/Lg06_ObjetivoCumplidoViewConfig.asset";
        public const string InstallerPath = "Data/Installers/Effects/Lg06_ObjetivoCumplidoInstaller.asset";
        public const string ScenarioPath = "Data/Scenarios/Lg06_ObjetivoCumplidoScenario.asset";
        public const string ViewPrefabPath = "Prefabs/Views/Lg06_ObjetivoCumplidoView.prefab";

        /// <summary>Columnas del prefab: la activa y dos colapsando o desvaneciéndose a la vez.</summary>
        public const int BeaconSlots = 3;

        /// <summary>Ondas del prefab.</summary>
        public const int RingSlots = 2;

        public string EffectCode => "LG-06";

        public int Order => 100;

        public void Build(IAssetBuildContext context)
        {
            // 1 · Materiales (estilo; los dinámicos los escribe la vista con MaterialDriver).
            Material beaconMaterial = context.Material(BeaconMaterialPath, Lg06_ObjetivoCumplidoGraphs.BeaconGraphPath, m =>
            {
                m.SetColor(Lg06_ObjetivoCumplidoViewConfig.DefaultColorProperty, Lg06_ObjetivoCumplidoGraphs.ObjectiveGreen);
                m.SetFloat("_Estado", 0f);
                m.SetFloat("_Colapso", 0f);
                m.SetFloat("_Altura", 12f);
                m.SetFloat("_Radio", 1.1f);
                m.SetFloat("_Destello", 0f);
                m.SetFloat("_Intensidad", 1f);
                m.SetFloat("_Respiracion", 0.06f);
                m.SetFloat("_FrecuenciaRespiracion", 2.5f);
                m.SetFloat("_EstiramientoColapso", 0.6f);
                m.SetFloat("_DensidadLineas", 1.5f);
                m.SetFloat("_VelocidadLineas", 1.2f);
                m.SetFloat("_GrosorLineas", 0.25f);
                m.SetFloat("_DistanciaDesvanecer", 3f);
                m.SetFloat("_RangoDesvanecer", 5f);
            });

            Material ringMaterial = context.Material(RingMaterialPath, Lg06_ObjetivoCumplidoGraphs.RingGraphPath, m =>
            {
                m.SetColor(Lg06_ObjetivoCumplidoViewConfig.DefaultColorProperty, Lg06_ObjetivoCumplidoGraphs.ObjectiveGreen);
                m.SetFloat("_Avance", 1f);
                m.SetFloat("_Intensidad", 1f);
                m.SetFloat("_SegmentosOnda", 32f);
            });

            // 2 · Config de la vista (valores de la ficha: 12 m, colapso de 0,6 s).
            Lg06_ObjetivoCumplidoViewConfig config = context.Data<Lg06_ObjetivoCumplidoViewConfig>(ConfigPath, c =>
            {
                c.Height = 12f;
                c.Radius = 1.1f;
                c.RingStartRadius = 1f;
                c.RingEndRadius = 7f;
                c.AppearSeconds = 0.35f;
                c.CollapseSeconds = 0.6f;
                c.CollapseFadePortion = 0.35f;
                c.FlashSeconds = 0.18f;
                c.HideSeconds = 0.25f;
                c.FailSeconds = 0.6f;
                c.RingSeconds = 0.9f;
                c.Epsilon = 0.001f;
            });

            // 3 · Instalador.
            Lg06_ObjetivoCumplidoInstaller installer = context.Data<Lg06_ObjetivoCumplidoInstaller>(InstallerPath, i =>
            {
                i.Settings = Lg06_ObjetivoCumplidoControllerSettings.CreateDefault();
            });

            // 4 · Escenario.
            Lg06_ObjetivoCumplidoScenarioAsset scenario = context.Data<Lg06_ObjetivoCumplidoScenarioAsset>(ScenarioPath, null);

            // 5 · Prefab de vista con sus renderers.
            Mesh column = context.Mesh("M_Columna_Baliza");
            Mesh ring = context.Mesh("M_Anillo_Suelo");
            GameObject viewPrefab = context.Prefab(ViewPrefabPath, () =>
                BuildViewObject(config, column, ring, beaconMaterial, ringMaterial));

            // 6 · Estación Arena interactiva.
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

            context.Log.Info("LG-06: estación lista (" + BeaconSlots + " columnas, " + RingSlots + " ondas).");
        }

        /// <summary>Raíz de la vista con sus columnas y ondas (también la usa la integración del juego vía el prefab).</summary>
        public static GameObject BuildViewObject(Lg06_ObjetivoCumplidoViewConfig config, Mesh column, Mesh ring,
            Material beaconMaterial, Material ringMaterial)
        {
            var root = new GameObject("VFXF_Lg06_ObjetivoCumplidoView");
            var beacons = new MeshRenderer[BeaconSlots];
            for (int i = 0; i < BeaconSlots; i++)
            {
                beacons[i] = Renderer(root.transform, "VFXF_Lg06_Baliza_" + i, column, beaconMaterial);
            }

            var rings = new MeshRenderer[RingSlots];
            for (int i = 0; i < RingSlots; i++)
            {
                rings[i] = Renderer(root.transform, "VFXF_Lg06_Onda_" + i, ring, ringMaterial);
            }

            root.AddComponent<Lg06_ObjetivoCumplidoView>().Configure(config, beacons, rings);
            return root;
        }

        private static MeshRenderer Renderer(Transform parent, string name, Mesh mesh, Material material)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            renderer.enabled = false;
            return renderer;
        }

        private static void BuildStation(IAssetBuildContext context, StationBuilder station, GameObject viewPrefab,
            Lg06_ObjetivoCumplidoInstaller installer, Lg06_ObjetivoCumplidoScenarioAsset scenario)
        {
            Vector3 origin = station.ContentOrigin;
            station.Anchor(Lg06_ObjetivoCumplidoScenario.CircleA, origin + Lg06_ObjetivoCumplidoScenario.OffsetA);
            station.Anchor(Lg06_ObjetivoCumplidoScenario.CircleB, origin + Lg06_ObjetivoCumplidoScenario.OffsetB);
            station.Anchor(Lg06_ObjetivoCumplidoScenario.TowerAnchor, origin + Lg06_ObjetivoCumplidoScenario.OffsetTower);

            Mesh cajon = context.Mesh("M_Cajon");
            Mesh barril = context.Mesh("M_Barril");
            Mesh saco = context.Mesh("M_Saco_Arena");
            Transform props = station.Props;
            // Bordes de los dos círculos (sacos alrededor) y una "torre" de cajones para el sub-objetivo.
            for (int i = 0; i < 6; i++)
            {
                float angle = i * Mathf.PI / 3f;
                var ring = new Vector3(Mathf.Cos(angle) * 1.5f, 0f, Mathf.Sin(angle) * 1.5f);
                station.Prop("Saco_A_" + i, saco, null, origin + Lg06_ObjetivoCumplidoScenario.OffsetA + ring,
                    new Vector3(0f, -angle * Mathf.Rad2Deg, 0f), Vector3.one, props);
                station.Prop("Saco_B_" + i, saco, null, origin + Lg06_ObjetivoCumplidoScenario.OffsetB + ring,
                    new Vector3(0f, -angle * Mathf.Rad2Deg, 0f), Vector3.one, props);
            }

            Vector3 tower = origin + Lg06_ObjetivoCumplidoScenario.OffsetTower;
            station.Prop("Torre_Base", cajon, null, tower, Vector3.zero, Vector3.one, props);
            station.Prop("Torre_Medio", cajon, null, tower + new Vector3(0f, 0.5f, 0f), new Vector3(0f, 20f, 0f), Vector3.one, props);
            station.Prop("Torre_Alto", cajon, null, tower + new Vector3(0f, 1f, 0f), new Vector3(0f, -15f, 0f), Vector3.one, props);
            station.Prop("Barril", barril, null, origin + new Vector3(0.3f, 0f, 1.2f), Vector3.zero, Vector3.one, props);

            station.ViewPrefab(viewPrefab, Vector3.zero);
            station.Installers(
                context.ModelInstaller<ObjectiveMirrorModelInstaller>(),
                installer);
            station.Scenario(scenario);
            station.Save();
        }
    }
}
