// VFXFinal · WP-23 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Composition.Installers.Game;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Controller.Game;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.F2;
using DaVinci.VFXFinal.Editor.Showcase;
using DaVinci.VFXFinal.Showcase.Scenarios;
using DaVinci.VFXFinal.View.Game;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// Assets de LG-07: material <c>Materials/VFXF_LG-07_Holograma.mat</c>, config de la vista (mallas por tipo de ítem
    /// de la forja de Fase 1: proyectil para armas y bengalas, granada, cajón para botiquín y munición), instalador,
    /// escenario, dos prefabs de vista (la copia holográfica del pool y la vista de conjunto, reutilizable en el juego) y
    /// la estación (Arena interactiva: fusil, botiquín y granadas sobre el piso). La estación necesita la definición
    /// LG-07 en el catálogo (catálogo de 39, WP-27); sin ella se avisa y se arma todo lo demás.
    /// </summary>
    public sealed class Lg07_RecogerItemAssets : IEffectAssetBuilder
    {
        public const string MaterialPath = "Materials/VFXF_LG-07_Holograma.mat";
        public const string ViewConfigPath = "Data/ViewConfigs/Lg07_RecogerItemViewConfig.asset";
        public const string InstallerPath = "Data/Installers/Effects/Lg07_RecogerItemInstaller.asset";
        public const string ScenarioPath = "Data/Scenarios/Lg07_RecogerItemScenario.asset";
        public const string HologramPrefabPath = "Prefabs/Views/Lg07_HologramaView.prefab";
        public const string ViewPrefabPath = "Prefabs/Views/Lg07_RecogerItemView.prefab";

        public string EffectCode => "LG-07";

        public int Order => 100;

        public void Build(IAssetBuildContext context)
        {
            // 1 · Material (valores de diseño; la vista escribe lo dinámico por bloque de propiedades).
            Material material = context.Material(MaterialPath, Lg07_RecogerItemGraphs.GraphPath, SetupMaterial);

            // 2 · Mallas por tipo (de la forja de Fase 1; si falta alguna, la copia usa la del prefab).
            Mesh projectile = TryMesh(context, "M_Proyectil");
            Mesh grenade = TryMesh(context, "M_Granada");
            Mesh crate = TryMesh(context, "M_Cajon");

            Lg07_RecogerItemViewConfig config = context.Data<Lg07_RecogerItemViewConfig>(ViewConfigPath, c =>
            {
                c.WeaponMesh = projectile;
                c.FlaresMesh = projectile;
                c.GrenadesMesh = grenade;
                c.MedkitMesh = crate;
                c.AmmoMesh = crate;
            });
            Lg07_RecogerItemInstaller installer = context.Data<Lg07_RecogerItemInstaller>(InstallerPath,
                i => i.Settings = Lg07_RecogerItemControllerSettings.CreateDefault());
            Lg07_RecogerItemScenarioAsset scenario = context.Data<Lg07_RecogerItemScenarioAsset>(ScenarioPath, null);

            // 3 · Prefabs: la copia (pool) y la vista de conjunto.
            GameObject hologram = context.Prefab(HologramPrefabPath, () =>
            {
                var root = new GameObject("VFXF_LG07_Holograma");
                MeshFilter filter = root.AddComponent<MeshFilter>();
                filter.sharedMesh = crate;
                MeshRenderer renderer = root.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = material;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                renderer.enabled = false;
                root.AddComponent<Lg07_HologramaView>().Configure(filter, renderer);
                return root;
            });
            Lg07_HologramaView hologramView = hologram.GetComponent<Lg07_HologramaView>();
            GameObject viewPrefab = context.Prefab(ViewPrefabPath, () =>
            {
                var root = new GameObject("VFXF_LG07_RecogerItem");
                root.AddComponent<Lg07_RecogerItemView>().Configure(config, hologramView);
                return root;
            });

            if (context.Definition(EffectCode) == null)
            {
                context.Log.Warn("LG-07: no hay definición en el catálogo (falta el catálogo de 39, WP-27); no se arma la estación.");
                return;
            }

            // 4 · Estación: tres ítems en el piso de la arena, el jugador detrás de la cámara.
            StationBuilder b = context.Station(EffectCode);
            try
            {
                float floor = b.FloorHeight;
                Vector3 origin = b.ContentOrigin;
                b.ViewPrefab(viewPrefab, Vector3.zero);
                Vector3 weapon = origin + new Vector3(-1.2f, floor + 0.1f, 1.5f);
                Vector3 medkit = origin + new Vector3(0f, floor + 0.15f, 1.8f);
                Vector3 grenades = origin + new Vector3(1.2f, floor + 0.1f, 1.5f);
                b.Prop("VFXF_Fusil", projectile, null, weapon, new Vector3(0f, 0f, 90f), Vector3.one);
                b.Prop("VFXF_Botiquin", crate, null, medkit, Vector3.zero, Vector3.one * 0.7f);
                b.Prop("VFXF_Granadas", grenade, null, grenades, Vector3.zero, Vector3.one * 0.6f);
                b.Anchor(Lg07_RecogerItemScenario.WeaponAnchor, weapon);
                b.Anchor(Lg07_RecogerItemScenario.MedkitAnchor, medkit);
                b.Anchor(Lg07_RecogerItemScenario.GrenadesAnchor, grenades);
                b.Anchor(Lg07_RecogerItemScenario.PlayerAnchor, origin + new Vector3(0f, floor + 1.6f, -2.5f));
                b.CameraAnchor(origin + new Vector3(0f, floor + 1.7f, -2.6f), origin + new Vector3(0f, floor + 0.4f, 1.6f));
                b.Installers(context.ModelInstaller<PickupModelInstaller>(), installer);
                b.Scenario(scenario);
                b.Ground(SurfaceKind.Concrete, floor);
                b.Save();
            }
            catch
            {
                b.Discard();
                throw;
            }

            context.Log.Info("LG-07: estación lista (fusil, botiquín y granadas; PickupModel real).");
        }

        /// <summary>Valores de diseño del material (los mismos que el grafo por defecto).</summary>
        public static void SetupMaterial(Material m)
        {
            m.SetFloat("_GrosorLineas", 0.35f);
            m.SetFloat("_SuavidadLineas", 0.12f);
            m.SetFloat("_BrilloBorde", 1.2f);
            m.SetFloat("_PotenciaBorde", 2.5f);
            m.SetFloat("_RellenoBase", 0.18f);
            m.SetFloat("_FrecuenciaTemblor", 40f);
            m.SetColor("_ColorHolograma", Lg07_RecogerItemGraphs.DefaultColor);
            m.SetFloat("_Opacidad", 1f);
            m.SetFloat("_Absorcion", 0f);
            m.SetFloat("_Retraso", Lg07_RecogerItemMath.DefaultDelay);
            m.SetFloat("_DensidadLineas", Lg07_RecogerItemMath.DefaultLineDensity);
            m.SetFloat("_VelocidadLineas", Lg07_RecogerItemMath.DefaultLineSpeed);
            m.SetFloat("_Temblor", Lg07_RecogerItemMath.DefaultShakeAmplitude);
        }

        private static Mesh TryMesh(IAssetBuildContext context, string name)
        {
            try
            {
                return context.Mesh(name);
            }
            catch (Exception e)
            {
                context.Log.Warn("LG-07: falta la malla " + name + " (" + e.Message + "); la copia usa la del prefab.");
                return null;
            }
        }
    }
}
