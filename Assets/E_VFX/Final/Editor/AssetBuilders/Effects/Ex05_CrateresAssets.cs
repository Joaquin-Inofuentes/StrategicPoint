// VFXFinal · A7 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Showcase;
using DaVinci.VFXFinal.Model;
using DaVinci.VFXFinal.Showcase.Scenarios;
using DaVinci.VFXFinal.View.Effects;
using UnityEngine;
using UnityEngine.Rendering;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// Assets de EX-05 (Cráteres del bombardeo): material del cráter (grafo propio) y del humo (reutiliza
    /// <c>Shaders/PS_Humo.shadergraph</c> de PS-03), config de la vista, instalador, escenario, copia del instalador de
    /// granada (radio 2), el prefab del cráter (<c>Prefabs/Views/Ex05_Crateres_Crater.prefab</c>: M_Crater + humo
    /// Shuriken), el prefab de vista reutilizable (<c>Prefabs/Views/Ex05_CrateresView.prefab</c>, lo usa EC-01) y la
    /// estación (suelo de tierra, luz rasante, cámara más alta para ver el piso).
    /// </summary>
    public sealed class Ex05_CrateresAssets : IEffectAssetBuilder
    {
        public const string ViewPrefabPath = "Prefabs/Views/Ex05_CrateresView.prefab";
        public const string DecalPrefabPath = "Prefabs/Views/Ex05_Crateres_Crater.prefab";
        public const string ConfigPath = "Data/ViewConfigs/Ex05_CrateresViewConfig.asset";
        public const string CraterMaterialPath = "Materials/EX-05_Crater.mat";
        public const string SmokeMaterialPath = "Materials/EX-05_Humo.mat";

        /// <summary>Grafo de humo de PS-03 (dependencia: PS-03 integrado antes).</summary>
        public const string SmokeGraphPath = "Shaders/PS_Humo.shadergraph";

        /// <summary>Radio de la explosión de fragmentación en la estación (ficha: "explosión de radio 2").</summary>
        public const float StationExplosionRadius = 2f;

        /// <summary>Anclas de los cráteres (locales al diorama, sobre el piso) y encuadre de la cámara.</summary>
        public static readonly Vector3 AnchorALocal = new Vector3(-0.9f, 0f, 0.4f);
        public static readonly Vector3 AnchorBLocal = new Vector3(1.15f, 0f, 1.0f);   // INT-3: antes quedaba detrás de la ficha
        public static readonly Vector3 CameraLocal = new Vector3(0f, 2.8f, -3.4f);   // INT-3: más cerca: los cráteres eran chicos en cuadro (héroe vs final 0,63 %)
        public static readonly Vector3 CameraTargetLocal = new Vector3(0f, 0.2f, 0.6f);

        public string EffectCode => "EX-05";

        public int Order => 100;

        public void Build(IAssetBuildContext context)
        {
            // 1 · Materiales.
            Material craterMat = context.Material(CraterMaterialPath, Ex05_CrateresGraphs.CraterPath, m =>
            {
                m.SetColor("_ColorTierra", new Color(0.42f, 0.34f, 0.25f, 1f));
                m.SetColor("_ColorChamuscado", new Color(0.07f, 0.06f, 0.05f, 1f));
                m.SetFloat("_IntensidadRayos", 0.75f);
                m.SetFloat("_AlturaRelieve", 0.6f);
                m.SetFloat("_DensidadRayos", 9f);
                m.SetFloat("_Calor", 0f);
                m.SetFloat("_Opacidad", 1f);
                m.SetColor("_TinteSuperficie", Color.white);
            });
            Material smokeMat = context.Material(SmokeMaterialPath, SmokeGraphPath, m =>
            {
                m.SetColor("_ColorHumo", new Color(0.18f, 0.17f, 0.16f, 0.75f));
                m.SetColor("_ColorHumoClaro", new Color(0.5f, 0.49f, 0.47f, 1f));
                m.SetColor("_ColorBrillo", new Color(1f, 0.5f, 0.18f, 1f));   // sin bloom: HDR > 1 se recorta (LECCIONES L2)
                m.SetFloat("_SuavidadBorde", 0.55f);
                m.SetFloat("_Irregularidad", 0.35f);
                m.SetFloat("_EscalaRuido", 3f);
                m.SetFloat("_AmplitudRemolino", 0.06f);
            });

            // 2 · Config, instalador, granada de la estación y escenario.
            Ex05_CrateresViewConfig config = context.Data<Ex05_CrateresViewConfig>(ConfigPath, ApplyConfig);
            Ex05_CrateresInstaller installer = context.Data<Ex05_CrateresInstaller>(
                "Data/Installers/Effects/Ex05_CrateresInstaller.asset",
                i => i.Settings = Ex05_CrateresControllerSettings.CreateDefault());
            GrenadeModelInstaller grenade = context.Data<GrenadeModelInstaller>(
                "Data/Installers/Effects/Ex05_Crateres_Grenade.asset", i =>
                {
                    i.SettingsAsset = null;
                    GrenadeSettings settings = GrenadeSettings.CreateDefault();
                    settings.FragmentationRadius = StationExplosionRadius;
                    i.Settings = settings;
                });
            Ex05_CrateresScenarioAsset scenario = context.Data<Ex05_CrateresScenarioAsset>(
                "Data/Scenarios/Ex05_CrateresScenario.asset", null);

            // 3 · Prefab del cráter (instancia de pool) y prefab de vista reutilizable.
            Mesh craterMesh = context.Mesh("M_Crater");
            GameObject decalAsset = context.Prefab(DecalPrefabPath, () => BuildDecal(config, craterMesh, craterMat, smokeMat));
            CraterDecalView decal = decalAsset != null ? decalAsset.GetComponent<CraterDecalView>() : null;
            GameObject viewAsset = context.Prefab(ViewPrefabPath, () =>
            {
                var root = new GameObject("Ex05_CrateresView");
                root.AddComponent<Ex05_CrateresView>().Configure(config, decal);
                return root;
            });

            // 4 · Estación: suelo de tierra, dos anclas, luz rasante desde la izquierda y cámara más alta.
            StationBuilder b = context.Station(EffectCode);
            Vector3 floor = b.ContentOrigin + new Vector3(0f, b.FloorHeight, 0f);
            b.Anchor(Ex05_CrateresScenario.AnchorA, floor + AnchorALocal);
            b.Anchor(Ex05_CrateresScenario.AnchorB, floor + AnchorBLocal);
            b.CameraAnchor(b.ContentOrigin + CameraLocal, b.ContentOrigin + CameraTargetLocal);
            GrazingLight(b.Props, floor);
            b.ViewPrefab(viewAsset, b.ContentOrigin);
            b.Installers(
                context.ModelInstaller<CraterModelInstaller>(),
                grenade,
                installer);
            b.Scenario(scenario);
            b.Ground(SurfaceKind.Dirt, b.FloorHeight);
            b.Save();
            context.Log.Info("EX-05: estación lista (cráter " + DecalPrefabPath + ", vista " + ViewPrefabPath + ").");
        }

        private static void ApplyConfig(Ex05_CrateresViewConfig c)
        {
            c.Pool = new PoolSettings(4, 20, OverflowPolicy.RecycleOldest, 0f);
            c.RadiusFactor = 0.45f;
            c.LiftPerRadius = 0.036f;
            c.LiftOffset = 0.004f;
            c.AppearSeconds = 0.15f;
            c.GrowSeconds = 0.3f;
            c.CoolSeconds = 6f;
            c.SmokeSeconds = 5f;
            c.RecycleFadeSeconds = 1f;
            c.SmokeRate = 7f;
            c.SmokeRadiusFactor = 0.35f;
            c.SmokeGlow = 0.45f;
            c.SurfaceTints = new[]
            {
                new CraterSurfaceTint(SurfaceKind.Dirt, new Color(1f, 1f, 1f, 1f)),
                new CraterSurfaceTint(SurfaceKind.Grass, new Color(0.82f, 0.92f, 0.72f, 1f)),
                new CraterSurfaceTint(SurfaceKind.Concrete, new Color(0.95f, 0.95f, 1f, 1f)),
                new CraterSurfaceTint(SurfaceKind.Snow, new Color(1.15f, 1.15f, 1.2f, 1f)),
            };
            c.SimulationStep = 1f / 30f;
            c.MaxSubsteps = 8;
        }

        /// <summary>Spot bajo desde la izquierda, casi paralelo al piso: marca el borde del cráter (claro de un lado, oscuro del otro).</summary>
        private static void GrazingLight(Transform parent, Vector3 floor)
        {
            var go = new GameObject("LuzRasante");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = floor + new Vector3(-3.6f, 0.75f, 0.1f);
            go.transform.localRotation = Quaternion.LookRotation(new Vector3(1f, -0.22f, 0f).normalized, Vector3.up);
            Light light = go.AddComponent<Light>();
            light.type = LightType.Spot;
            light.range = 10f;
            light.spotAngle = 80f;
            light.innerSpotAngle = 50f;
            light.intensity = 3f;
            light.color = new Color(1f, 0.93f, 0.82f, 1f);
            light.shadows = LightShadows.None;
        }

        // ------------------------------------------------------------------ prefab del cráter

        private static GameObject BuildDecal(Ex05_CrateresViewConfig config, Mesh craterMesh, Material craterMat, Material smokeMat)
        {
            var root = new GameObject("Ex05_Crateres_Crater");
            CraterDecalView view = root.AddComponent<CraterDecalView>();

            var craterObject = new GameObject("Crater");
            craterObject.transform.SetParent(root.transform, false);
            craterObject.AddComponent<MeshFilter>().sharedMesh = craterMesh;
            MeshRenderer renderer = craterObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = craterMat;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = true;
            craterObject.transform.localScale = Vector3.zero;
            craterObject.SetActive(false);

            ParticleSystem smoke = Smoke(root.transform, smokeMat);
            view.Configure(config, craterObject.transform, renderer, smoke);
            return root;
        }

        /// <summary>Hilo de humo: pocas bocanadas que suben despacio desde el centro, con la edad en UV0.z (PS_Humo).</summary>
        private static ParticleSystem Smoke(Transform parent, Material material)
        {
            var go = new GameObject("Humo");
            go.transform.SetParent(parent, false);
            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ps.useAutoRandomSeed = false;
            ps.randomSeed = 1u;

            ParticleSystem.MainModule main = ps.main;
            main.playOnAwake = false;
            main.loop = true;
            main.duration = 1f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            main.maxParticles = 48;
            main.startLifetime = new ParticleSystem.MinMaxCurve(2.5f, 3.5f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.35f, 0.7f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.35f, 0.6f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, 2f * Mathf.PI);
            main.startColor = new ParticleSystem.MinMaxGradient(Color.white);
            main.gravityModifier = new ParticleSystem.MinMaxCurve(-0.02f);

            ParticleSystem.EmissionModule emission = ps.emission;
            emission.enabled = false;
            emission.rateOverTime = new ParticleSystem.MinMaxCurve(0f);

            ParticleSystem.ShapeModule shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.3f;
            shape.radiusThickness = 1f;
            shape.rotation = new Vector3(-90f, 0f, 0f);
            shape.position = new Vector3(0f, 0.05f, 0f);
            shape.randomDirectionAmount = 0.15f;

            ParticleSystem.SizeOverLifetimeModule size = ps.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.5f), new Keyframe(1f, 2.2f)));

            ParticleSystem.ColorOverLifetimeModule color = ps.colorOverLifetime;
            color.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(new Color(0.8f, 0.78f, 0.75f), 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.75f, 0.15f), new GradientAlphaKey(0.45f, 0.6f), new GradientAlphaKey(0f, 1f) });
            color.color = new ParticleSystem.MinMaxGradient(gradient);

            ParticleSystem.RotationOverLifetimeModule rotation = ps.rotationOverLifetime;
            rotation.enabled = true;
            rotation.z = new ParticleSystem.MinMaxCurve(-0.4f, 0.4f);

            ParticleSystem.NoiseModule noise = ps.noise;
            noise.enabled = true;
            noise.strength = new ParticleSystem.MinMaxCurve(0.25f);
            noise.frequency = 0.6f;
            noise.scrollSpeed = new ParticleSystem.MinMaxCurve(0.3f);
            noise.damping = true;

            ParticleSystemRenderer renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.alignment = ParticleSystemRenderSpace.View;
            renderer.sharedMaterial = material;
            renderer.sortingFudge = 5f;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.SetActiveVertexStreams(new List<ParticleSystemVertexStream>
            {
                ParticleSystemVertexStream.Position,
                ParticleSystemVertexStream.Color,
                ParticleSystemVertexStream.UV,
                ParticleSystemVertexStream.AgePercent,
            });
            return ps;
        }
    }
}
