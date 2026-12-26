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
    /// Assets de PS-03 (Fuego y chispas): 5 materiales de partículas, config de la vista, instalador, escenario, el
    /// prefab del emisor (4 ParticleSystem Shuriken + luz, armado con la API pública), el prefab de vista reutilizable
    /// (<c>Prefabs/Views/Ps03_FuegoChispasView.prefab</c>, lo usan EX-02 y EC-02) y la estación (tarima con un plano
    /// gris de referencia para la luz).
    /// </summary>
    public sealed class Ps03_FuegoChispasAssets : IEffectAssetBuilder
    {
        public const string ViewPrefabPath = "Prefabs/Views/Ps03_FuegoChispasView.prefab";
        public const string EmitterPrefabPath = "Prefabs/Views/Ps03_FuegoChispas_Emisor.prefab";
        public const string ConfigPath = "Data/ViewConfigs/Ps03_FuegoChispasViewConfig.asset";
        public const string FlameMaterialPath = "Materials/PS-03_Llamas.mat";
        public const string SparkMaterialPath = "Materials/PS-03_Chispas.mat";
        public const string TrailMaterialPath = "Materials/PS-03_Estela.mat";
        public const string EmberMaterialPath = "Materials/PS-03_Brasas.mat";
        public const string SmokeMaterialPath = "Materials/PS-03_Humo.mat";

        /// <summary>Radio y duración del área de fuego en la estación (copia propia del instalador de granada).</summary>
        public const float StationFireRadius = 1.2f;
        public const float StationFireSeconds = 6f;

        public string EffectCode => "PS-03";

        public int Order => 100;

        public void Build(IAssetBuildContext context)
        {
            // 1 · Materiales (shaders de los grafos del paso 03).
            Material flameMat = context.Material(FlameMaterialPath, Ps03_FuegoChispasGraphs.FirePath, m =>
            {
                m.SetColor("_ColorFuego", new Color(1f, 1f, 1f, 1f));
                m.SetFloat("_IntensidadEmision", 1.4f);
                m.SetFloat("_SuavidadBorde", 0.35f);
                m.SetFloat("_Irregularidad", 0.3f);
                m.SetFloat("_EscalaRuido", 5f);
                m.SetFloat("_ModoEstela", 0f);
                m.SetFloat("_AmplitudOndulacion", 0.06f);
            });
            Material sparkMat = context.Material(SparkMaterialPath, Ps03_FuegoChispasGraphs.FirePath, m =>
            {
                m.SetColor("_ColorFuego", new Color(1f, 0.92f, 0.75f, 1f));
                m.SetFloat("_IntensidadEmision", 1.6f);
                m.SetFloat("_SuavidadBorde", 0.5f);
                m.SetFloat("_Irregularidad", 0.05f);
                m.SetFloat("_EscalaRuido", 2f);
                m.SetFloat("_ModoEstela", 0f);
                m.SetFloat("_AmplitudOndulacion", 0f);
            });
            Material trailMat = context.Material(TrailMaterialPath, Ps03_FuegoChispasGraphs.FirePath, m =>
            {
                m.SetColor("_ColorFuego", new Color(1f, 0.8f, 0.55f, 1f));
                m.SetFloat("_IntensidadEmision", 1.4f);
                m.SetFloat("_SuavidadBorde", 0.5f);
                m.SetFloat("_Irregularidad", 0f);
                m.SetFloat("_EscalaRuido", 2f);
                m.SetFloat("_ModoEstela", 1f);
                m.SetFloat("_AmplitudOndulacion", 0f);
            });
            Material emberMat = context.Material(EmberMaterialPath, Ps03_FuegoChispasGraphs.FirePath, m =>
            {
                m.SetColor("_ColorFuego", new Color(1f, 0.7f, 0.45f, 1f));
                m.SetFloat("_IntensidadEmision", 1.5f);
                m.SetFloat("_SuavidadBorde", 0.4f);
                m.SetFloat("_Irregularidad", 0.1f);
                m.SetFloat("_EscalaRuido", 3f);
                m.SetFloat("_ModoEstela", 0f);
                m.SetFloat("_AmplitudOndulacion", 0f);
            });
            Material smokeMat = context.Material(SmokeMaterialPath, Ps03_FuegoChispasGraphs.SmokePath, m =>
            {
                m.SetColor("_ColorHumo", new Color(0.2f, 0.19f, 0.18f, 0.85f));
                m.SetColor("_ColorHumoClaro", new Color(0.55f, 0.54f, 0.52f, 1f));
                m.SetColor("_ColorBrillo", new Color(1f, 0.55f, 0.2f, 1f));   // sin bloom: HDR > 1 se recorta (LECCIONES L2)
                m.SetFloat("_SuavidadBorde", 0.5f);
                m.SetFloat("_Irregularidad", 0.35f);
                m.SetFloat("_EscalaRuido", 3f);
            });

            // 2 · Config de la vista (valores del código, escritos explícitamente para que regenerar sea determinista).
            Ps03_FuegoChispasViewConfig config = context.Data<Ps03_FuegoChispasViewConfig>(ConfigPath, ApplyConfig);

            // 3 · Instalador del efecto y copia del instalador de granada para la estación (área de 1,2 m y 6 s).
            Ps03_FuegoChispasInstaller installer = context.Data<Ps03_FuegoChispasInstaller>(
                "Data/Installers/Effects/Ps03_FuegoChispasInstaller.asset",
                i => i.Settings = Ps03_FuegoChispasControllerSettings.CreateDefault());
            GrenadeModelInstaller grenade = context.Data<GrenadeModelInstaller>(
                "Data/Installers/Effects/Ps03_FuegoChispas_Grenade.asset", i =>
                {
                    i.SettingsAsset = null;
                    GrenadeSettings settings = GrenadeSettings.CreateDefault();
                    settings.FireRadius = StationFireRadius;
                    settings.FireSeconds = StationFireSeconds;
                    i.Settings = settings;
                });

            // 4 · Escenario.
            Ps03_FuegoChispasScenarioAsset scenario = context.Data<Ps03_FuegoChispasScenarioAsset>(
                "Data/Scenarios/Ps03_FuegoChispasScenario.asset", null);

            // 5 · Prefab del emisor (instancia de pool) y prefab de vista reutilizable.
            GameObject emitterAsset = context.Prefab(EmitterPrefabPath,
                () => BuildEmitter(config, flameMat, sparkMat, trailMat, emberMat, smokeMat));
            FireEmitterView emitter = emitterAsset != null ? emitterAsset.GetComponent<FireEmitterView>() : null;
            GameObject viewAsset = context.Prefab(ViewPrefabPath, () =>
            {
                var root = new GameObject("Ps03_FuegoChispasView");
                root.AddComponent<Ps03_FuegoChispasView>().Configure(config, emitter);
                return root;
            });

            // 6 · Estación.
            StationBuilder b = context.Station(EffectCode);
            Vector3 floor = b.ContentOrigin + new Vector3(0f, b.FloorHeight, 0f);
            b.Anchor(Ps03_FuegoChispasScenario.FireAnchor, floor + new Vector3(0f, 0f, 0.3f));
            b.Prop("PlanoReferencia", context.Mesh("M_Quad"), null, floor + new Vector3(0f, 1.1f, 1.9f), Vector3.zero,
                new Vector3(2.4f, 1.8f, 1f));
            b.ViewPrefab(viewAsset, b.ContentOrigin);
            b.Installers(
                context.ModelInstaller<CombustionModelInstaller>(),
                grenade,
                context.ModelInstaller<WindModelInstaller>(),
                installer);
            b.Scenario(scenario);
            b.Ground(SurfaceKind.Concrete, b.FloorHeight);
            b.Save();
            context.Log.Info("PS-03: estación lista (emisor " + EmitterPrefabPath + ", vista " + ViewPrefabPath + ").");
        }

        private static void ApplyConfig(Ps03_FuegoChispasViewConfig c)
        {
            c.Pool = new PoolSettings(4, 12, OverflowPolicy.DropNew, 0f);
            c.FlameRate = 80f;
            c.SparkRate = 22f;
            c.SmokeRate = 12f;
            c.EmberRate = 9f;
            c.EmissionByIntensity = new Vector2(0.25f, 1f);
            c.SizeByIntensity = new Vector2(0.6f, 1f);
            c.ReferenceRadius = 1f;
            c.RadiusFactorRange = new Vector2(0.4f, 2.5f);
            c.ShapeRadiusFactor = 0.8f;
            c.RampSeconds = 0.3f;
            c.LightRange = 4.5f;
            c.LightIntensity = 2.6f;
            c.LightColor = new Color(1f, 0.55f, 0.2f, 1f);
            c.LightHeight = 0.6f;
            c.LightFlickerAmplitude = 0.3f;
            c.LightFlickerFrequency = 7f;
            c.LightFadeSeconds = 0.4f;
            c.WindFlameLean = 0.6f;
            c.WindSparkPush = 1.2f;
            c.WindSmokePush = 2.2f;
            c.SimulationStep = 1f / 30f;
            c.MaxSubsteps = 12;
            c.MaxLingerSeconds = 6f;
        }

        // ------------------------------------------------------------------ emisor Shuriken

        private static GameObject BuildEmitter(Ps03_FuegoChispasViewConfig config, Material flameMat, Material sparkMat,
            Material trailMat, Material emberMat, Material smokeMat)
        {
            var root = new GameObject("Ps03_FuegoChispas_Emisor");
            FireEmitterView view = root.AddComponent<FireEmitterView>();

            var floorPlane = new GameObject("PlanoPiso");
            floorPlane.transform.SetParent(root.transform, false);
            floorPlane.transform.localPosition = new Vector3(0f, 0.01f, 0f);

            ParticleSystem flames = Flames(root.transform, flameMat);
            ParticleSystem sparks = Sparks(root.transform, sparkMat, trailMat);
            ParticleSystem smoke = Smoke(root.transform, smokeMat);
            ParticleSystem embers = Embers(root.transform, emberMat, floorPlane.transform);

            var lightObject = new GameObject("Luz");
            lightObject.transform.SetParent(root.transform, false);
            lightObject.transform.localPosition = new Vector3(0f, config != null ? config.LightHeight : 0.6f, 0f);
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.range = config != null ? config.LightRange : 4.5f;
            light.intensity = 0f;
            light.color = config != null ? config.LightColor : new Color(1f, 0.55f, 0.2f, 1f);
            light.shadows = LightShadows.None;
            light.enabled = false;

            view.Configure(config, flames, sparks, smoke, embers, light);
            return root;
        }

        private static ParticleSystem Flames(Transform parent, Material material)
        {
            ParticleSystem ps = NewSystem(parent, "Llamas", material, 64, -10f);
            ParticleSystem.MainModule main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.55f, 0.95f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.6f, 1.4f);
            main.startSize = Range(0.7f, 0.5f);
            main.startRotation = new ParticleSystem.MinMaxCurve(-0.3f, 0.3f);
            main.gravityModifier = new ParticleSystem.MinMaxCurve(-0.12f);
            CircleShape(ps, 1f, 0.1f, 0f);

            ParticleSystem.SizeOverLifetimeModule size = ps.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(
                new Keyframe(0f, 0.55f), new Keyframe(0.3f, 1f), new Keyframe(1f, 0.25f)));

            ParticleSystem.ColorOverLifetimeModule color = ps.colorOverLifetime;
            color.enabled = true;
            color.color = new ParticleSystem.MinMaxGradient(Gradient(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(new Color(1f, 0.85f, 0.7f), 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.1f), new GradientAlphaKey(1f, 0.6f), new GradientAlphaKey(0f, 1f) }));

            Noise(ps, 0.5f, 1.2f, 0.8f);
            Velocity(ps, 0f);
            return ps;
        }

        private static ParticleSystem Sparks(Transform parent, Material material, Material trailMaterial)
        {
            ParticleSystem ps = NewSystem(parent, "Chispas", material, 36, -12f);
            ParticleSystem.MainModule main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.8f, 1.5f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1f, 2.5f);
            main.startSize = Range(0.08f, 0.5f);   // >= 4 cm de ancho para que se lea a 7 m (LECCIONES L3)
            main.gravityModifier = new ParticleSystem.MinMaxCurve(-0.1f);
            CircleShape(ps, 0.6f, 0.35f, 0f);

            ParticleSystem.ColorOverLifetimeModule color = ps.colorOverLifetime;
            color.enabled = true;
            color.color = new ParticleSystem.MinMaxGradient(Gradient(
                new[] { new GradientColorKey(new Color(1f, 0.95f, 0.8f), 0f), new GradientColorKey(new Color(1f, 0.55f, 0.2f), 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.7f), new GradientAlphaKey(0f, 1f) }));

            Noise(ps, 1.4f, 0.9f, 1.2f);
            Velocity(ps, 0f);

            ParticleSystem.TrailModule trails = ps.trails;
            trails.enabled = true;
            trails.mode = ParticleSystemTrailMode.PerParticle;
            trails.ratio = 0.7f;
            trails.lifetime = new ParticleSystem.MinMaxCurve(0.18f);
            trails.minVertexDistance = 0.04f;
            trails.dieWithParticles = true;
            trails.inheritParticleColor = true;
            trails.textureMode = ParticleSystemTrailTextureMode.Stretch;
            trails.widthOverTrail = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));
            trails.colorOverTrail = new ParticleSystem.MinMaxGradient(Gradient(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) }));

            ParticleSystemRenderer renderer = ps.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Stretch;
            renderer.velocityScale = 0.06f;
            renderer.lengthScale = 1.2f;
            renderer.trailMaterial = trailMaterial;
            return ps;
        }

        private static ParticleSystem Smoke(Transform parent, Material material)
        {
            ParticleSystem ps = NewSystem(parent, "Humo", material, 32, 10f);
            ParticleSystem.MainModule main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(2.5f, 3.5f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.5f, 0.9f);
            main.startSize = Range(0.9f, 0.65f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, 2f * Mathf.PI);
            main.gravityModifier = new ParticleSystem.MinMaxCurve(-0.03f);
            CircleShape(ps, 0.5f, 0.15f, 0.6f);

            ParticleSystem.SizeOverLifetimeModule size = ps.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.5f), new Keyframe(1f, 1.9f)));

            ParticleSystem.ColorOverLifetimeModule color = ps.colorOverLifetime;
            color.enabled = true;
            color.color = new ParticleSystem.MinMaxGradient(Gradient(
                new[] { new GradientColorKey(new Color(0.8f, 0.78f, 0.75f), 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.8f, 0.15f), new GradientAlphaKey(0.55f, 0.6f), new GradientAlphaKey(0f, 1f) }));

            ParticleSystem.RotationOverLifetimeModule rotation = ps.rotationOverLifetime;
            rotation.enabled = true;
            rotation.z = new ParticleSystem.MinMaxCurve(-0.4f, 0.4f);

            Velocity(ps, 0.3f);
            return ps;
        }

        private static ParticleSystem Embers(Transform parent, Material material, Transform floorPlane)
        {
            ParticleSystem ps = NewSystem(parent, "Brasas", material, 18, -8f);
            ParticleSystem.MainModule main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1.5f, 2.5f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1.5f, 3f);
            main.startSize = Range(0.08f, 0.6f);
            main.gravityModifier = new ParticleSystem.MinMaxCurve(1f);
            CircleShape(ps, 0.5f, 0.6f, 0.15f);

            ParticleSystem.ColorOverLifetimeModule color = ps.colorOverLifetime;
            color.enabled = true;
            color.color = new ParticleSystem.MinMaxGradient(Gradient(
                new[] { new GradientColorKey(new Color(1f, 0.85f, 0.5f), 0f), new GradientColorKey(new Color(0.8f, 0.25f, 0.08f), 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.75f), new GradientAlphaKey(0f, 1f) }));

            ParticleSystem.CollisionModule collision = ps.collision;
            collision.enabled = true;
            collision.type = ParticleSystemCollisionType.Planes;
            collision.mode = ParticleSystemCollisionMode.Collision3D;
            collision.SetPlane(0, floorPlane);
            collision.bounce = new ParticleSystem.MinMaxCurve(0.4f);
            collision.dampen = new ParticleSystem.MinMaxCurve(0.35f);
            collision.lifetimeLoss = new ParticleSystem.MinMaxCurve(0f);
            collision.radiusScale = 0.5f;
            collision.sendCollisionMessages = false;
            return ps;
        }

        // ------------------------------------------------------------------ ayudas de Shuriken

        /// <summary>
        /// Sistema base: sin playOnAwake (lo simula la vista con el reloj del ámbito), en loop, espacio de mundo, semilla
        /// fija, emisión apagada (la enciende la vista), sombras apagadas y custom vertex streams Position, Color, UV y
        /// AgePercent (la edad llega a UV0.z del Shader Graph).
        /// </summary>
        private static ParticleSystem NewSystem(Transform parent, string name, Material material, int maxParticles, float sortingFudge)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ps.useAutoRandomSeed = false;
            ps.randomSeed = 1u;

            ParticleSystem.MainModule main = ps.main;
            main.playOnAwake = false;
            main.loop = true;
            main.duration = 1f;
            main.startColor = new ParticleSystem.MinMaxGradient(Color.white);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            main.maxParticles = maxParticles;

            ParticleSystem.EmissionModule emission = ps.emission;
            emission.enabled = false;
            emission.rateOverTime = new ParticleSystem.MinMaxCurve(0f);

            ParticleSystemRenderer renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.alignment = ParticleSystemRenderSpace.View;
            renderer.sharedMaterial = material;
            renderer.sortingFudge = sortingFudge;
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

        /// <summary>Tamaño inicial entre <c>max · minRatio</c> y <c>max</c> en modo de dos curvas (el multiplicador escala ambos).</summary>
        private static ParticleSystem.MinMaxCurve Range(float max, float minRatio)
        {
            return new ParticleSystem.MinMaxCurve(max, AnimationCurve.Constant(0f, 1f, minRatio), AnimationCurve.Constant(0f, 1f, 1f));
        }

        /// <summary>Círculo acostado en XZ que emite hacia +Y, opcionalmente subido <paramref name="height"/> m.</summary>
        private static void CircleShape(ParticleSystem ps, float radius, float randomDirection, float height)
        {
            ParticleSystem.ShapeModule shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = radius;
            shape.radiusThickness = 1f;
            shape.arc = 360f;
            shape.rotation = new Vector3(-90f, 0f, 0f);
            shape.position = new Vector3(0f, height, 0f);
            shape.randomDirectionAmount = randomDirection;
        }

        private static void Noise(ParticleSystem ps, float strength, float frequency, float scroll)
        {
            ParticleSystem.NoiseModule noise = ps.noise;
            noise.enabled = true;
            noise.strength = new ParticleSystem.MinMaxCurve(strength);
            noise.frequency = frequency;
            noise.scrollSpeed = new ParticleSystem.MinMaxCurve(scroll);
            noise.damping = true;
            noise.octaveCount = 2;
            noise.quality = ParticleSystemNoiseQuality.Medium;
        }

        /// <summary>Velocity over Lifetime en mundo, las tres componentes constantes (la vista suma el viento).</summary>
        private static void Velocity(ParticleSystem ps, float lift)
        {
            ParticleSystem.VelocityOverLifetimeModule velocity = ps.velocityOverLifetime;
            velocity.enabled = true;
            velocity.space = ParticleSystemSimulationSpace.World;
            velocity.x = new ParticleSystem.MinMaxCurve(0f);
            velocity.y = new ParticleSystem.MinMaxCurve(lift);
            velocity.z = new ParticleSystem.MinMaxCurve(0f);
        }

        private static Gradient Gradient(GradientColorKey[] colors, GradientAlphaKey[] alphas)
        {
            var gradient = new Gradient();
            gradient.SetKeys(colors, alphas);
            return gradient;
        }
    }
}
