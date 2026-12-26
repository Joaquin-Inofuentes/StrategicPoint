// VFXFinal · A7 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Showcase;
using DaVinci.VFXFinal.Showcase.Scenarios;
using DaVinci.VFXFinal.View.Effects;
using UnityEngine;
using UnityEngine.Rendering;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// Assets de EX-06 (Lluvia o ceniza): 5 materiales de partículas, config de la vista, instalador, escenario, el
    /// prefab de vista con los dos aparejos Shuriken (<c>Prefabs/Views/Ex06_ClimaView.prefab</c>) y la estación: tarima
    /// con media maqueta de bosque (izquierda) y media de ciudad (derecha), que la vista moja y encenaza.
    /// </summary>
    public sealed class Ex06_ClimaAssets : IEffectAssetBuilder
    {
        public const string ViewPrefabPath = "Prefabs/Views/Ex06_ClimaView.prefab";
        public const string ConfigPath = "Data/ViewConfigs/Ex06_ClimaViewConfig.asset";
        public const string RainMaterialPath = "Materials/EX-06_Gotas.mat";
        public const string SplashMaterialPath = "Materials/EX-06_Salpicadura.mat";
        public const string MistMaterialPath = "Materials/EX-06_Bruma.mat";
        public const string AshMaterialPath = "Materials/EX-06_Ceniza.mat";
        public const string EmberMaterialPath = "Materials/EX-06_Ascuas.mat";

        /// <summary>Altura (m) de la caja de lluvia sobre el piso de la estación y su tamaño en XZ.</summary>
        public const float RainHeight = 7f;
        public static readonly Vector2 RainArea = new Vector2(6.5f, 6f);

        /// <summary>Centro (m sobre el piso) y espesor de la capa de ceniza, y su tamaño en XZ.</summary>
        public const float AshCenter = 3f;
        public const float AshThickness = 3f;
        public static readonly Vector2 AshArea = new Vector2(6.5f, 5.5f);

        public string EffectCode => "EX-06";

        public int Order => 100;

        public void Build(IAssetBuildContext context)
        {
            // 1 · Materiales (shaders de los grafos del paso 03).
            Material rainMat = context.Material(RainMaterialPath, Ex06_ClimaGraphs.RainPath, m =>
            {
                m.SetColor("_ColorLluvia", new Color(0.72f, 0.8f, 0.9f, 0.65f));
                m.SetFloat("_BrilloReflejo", 0.8f);
                m.SetFloat("_SuavidadBorde", 0.6f);
                m.SetFloat("_ModoBruma", 0f);
                m.SetFloat("_DistanciaFundido", 0.1f);
            });
            Material splashMat = context.Material(SplashMaterialPath, Ex06_ClimaGraphs.RainPath, m =>
            {
                m.SetColor("_ColorLluvia", new Color(0.82f, 0.88f, 0.95f, 0.7f));
                m.SetFloat("_BrilloReflejo", 0.4f);
                m.SetFloat("_SuavidadBorde", 0.5f);
                m.SetFloat("_ModoBruma", 0.4f);
                m.SetFloat("_DistanciaFundido", 0.05f);
            });
            Material mistMat = context.Material(MistMaterialPath, Ex06_ClimaGraphs.RainPath, m =>
            {
                m.SetColor("_ColorLluvia", new Color(0.78f, 0.82f, 0.88f, 0.22f));
                m.SetFloat("_BrilloReflejo", 0f);
                m.SetFloat("_SuavidadBorde", 0.9f);
                m.SetFloat("_ModoBruma", 1f);
                m.SetFloat("_DistanciaFundido", 0.6f);
            });
            Material ashMat = context.Material(AshMaterialPath, Ex06_ClimaGraphs.AshPath, m =>
            {
                m.SetColor("_ColorCeniza", new Color(0.36f, 0.35f, 0.33f, 0.9f));
                m.SetColor("_ColorCenizaClara", new Color(0.68f, 0.66f, 0.62f, 1f));
                m.SetFloat("_SuavidadBorde", 0.35f);
                m.SetFloat("_Irregularidad", 0.45f);
                m.SetFloat("_ModoBrasa", 0f);
                m.SetFloat("_VelocidadVolteo", 2.5f);
            });
            Material emberMat = context.Material(EmberMaterialPath, Ex06_ClimaGraphs.AshPath, m =>
            {
                m.SetColor("_ColorBrasa", new Color(1f, 0.75f, 0.45f, 1f));   // sin bloom: HDR > 1 se recorta (LECCIONES L2)
                m.SetFloat("_SuavidadBorde", 0.45f);
                m.SetFloat("_Irregularidad", 0.1f);
                m.SetFloat("_ModoBrasa", 1f);
                m.SetFloat("_VelocidadVolteo", 1.5f);
                m.SetFloat("_VelocidadParpadeo", 8f);
            });

            // 2 · Config de la vista.
            Ex06_ClimaViewConfig config = context.Data<Ex06_ClimaViewConfig>(ConfigPath, ApplyConfig);

            // 3 · Instalador y escenario.
            Ex06_ClimaInstaller installer = context.Data<Ex06_ClimaInstaller>(
                "Data/Installers/Effects/Ex06_ClimaInstaller.asset",
                i => i.Settings = Ex06_ClimaControllerSettings.CreateDefault());
            Ex06_ClimaScenarioAsset scenario = context.Data<Ex06_ClimaScenarioAsset>(
                "Data/Scenarios/Ex06_ClimaScenario.asset", null);

            // 4 · Prefab de vista reutilizable con los dos aparejos.
            GameObject viewAsset = context.Prefab(ViewPrefabPath,
                () => BuildView(config, rainMat, splashMat, mistMat, ashMat, emberMat));

            // 5 · Estación: tarima con media maqueta de bosque y media de ciudad.
            StationBuilder b = context.Station(EffectCode);
            Vector3 floor = b.ContentOrigin + new Vector3(0f, b.FloorHeight, 0f);
            var maqueta = new List<GameObject>();
            BuildForest(context, b, floor, maqueta);
            BuildCity(context, b, floor, maqueta);

            GameObject view = b.ViewPrefab(viewAsset, floor);
            for (int i = 0; i < maqueta.Count; i++)
            {
                b.AddTargets(view, maqueta[i]);
            }

            b.Installers(
                context.ModelInstaller<WeatherModelInstaller>(),
                context.ModelInstaller<WindModelInstaller>(),
                installer);
            b.Scenario(scenario);
            b.Ground(SurfaceKind.Dirt, b.FloorHeight);
            b.Save();
            context.Log.Info("EX-06: estación lista (vista " + ViewPrefabPath + ", " + maqueta.Count + " piezas de maqueta).");
        }

        private static void ApplyConfig(Ex06_ClimaViewConfig c)
        {
            c.FollowCamera = false;
            c.MaxRainParticles = 2000;
            c.MaxAshParticles = 1000;
            c.CrossfadeSeconds = 2f;
            c.RainRate = 2600f;
            c.MistRate = 6f;
            c.AshRate = 150f;
            c.EmberFraction = 0.05f;
            c.ShaderIntensityRange = new Vector2(0.5f, 1f);
            c.RainWindSpeed = 9f;
            c.AshWindSpeed = 3.5f;
            c.MistWindSpeed = 1f;
            c.WetnessSmoothSeconds = 1f;
            c.DryColor = new Color(0.55f, 0.56f, 0.58f, 1f);
            c.WetColor = new Color(0.28f, 0.29f, 0.31f, 1f);
            c.AshColor = new Color(0.8f, 0.79f, 0.76f, 1f);
            c.AshCoverMax = 0.75f;
            c.DrySmoothness = 0.15f;
            c.WetSmoothness = 0.8f;
            c.SimulationStep = 1f / 30f;
            c.MaxSubsteps = 6;
        }

        // ------------------------------------------------------------------ maqueta

        private static void BuildForest(IAssetBuildContext context, StationBuilder b, Vector3 floor, List<GameObject> maqueta)
        {
            maqueta.Add(b.Prop("PisoBosque", context.Mesh("M_Quad"), null, floor + new Vector3(-1.5f, 0.005f, 0f),
                new Vector3(90f, 0f, 0f), new Vector3(2.95f, 5.8f, 1f)));
            Mesh tree = context.Mesh("M_Arbol_Conifera");
            maqueta.Add(Tree(b.Prop("Conifera_A", tree, null, floor + new Vector3(-2.1f, 0f, 1.2f), new Vector3(0f, 20f, 0f), Vector3.one)));
            maqueta.Add(Tree(b.Prop("Conifera_B", tree, null, floor + new Vector3(-0.9f, 0f, 1.9f), new Vector3(0f, 140f, 0f), new Vector3(0.8f, 0.85f, 0.8f))));
            maqueta.Add(Tree(b.Prop("Conifera_C", tree, null, floor + new Vector3(-2.4f, 0f, -0.6f), new Vector3(0f, 75f, 0f), new Vector3(0.7f, 0.7f, 0.7f))));
            Mesh bush = context.Mesh("M_Arbusto");
            maqueta.Add(b.Prop("Arbusto_A", bush, null, floor + new Vector3(-1.2f, 0f, 0.2f), new Vector3(0f, 30f, 0f), new Vector3(0.8f, 0.8f, 0.8f)));
            maqueta.Add(b.Prop("Arbusto_B", bush, null, floor + new Vector3(-0.7f, 0f, -1.4f), new Vector3(0f, 200f, 0f), new Vector3(0.6f, 0.6f, 0.6f)));
        }

        private static void BuildCity(IAssetBuildContext context, StationBuilder b, Vector3 floor, List<GameObject> maqueta)
        {
            maqueta.Add(b.Prop("PisoCiudad", context.Mesh("M_Quad"), null, floor + new Vector3(1.5f, 0.005f, 0f),
                new Vector3(90f, 0f, 0f), new Vector3(2.95f, 5.8f, 1f)));
            Mesh box = context.Mesh("M_Cajon");   // 0,7 x 0,5 x 0,5, pivote en la base: escalado hace de edificio
            maqueta.Add(b.Prop("Edificio_A", box, null, floor + new Vector3(1.0f, 0f, 1.6f), Vector3.zero, new Vector3(1.4f, 4.4f, 1.8f)));
            maqueta.Add(b.Prop("Edificio_B", box, null, floor + new Vector3(2.2f, 0f, 1.1f), new Vector3(0f, 8f, 0f), new Vector3(1.2f, 3.0f, 2.0f)));
            maqueta.Add(b.Prop("Edificio_C", box, null, floor + new Vector3(1.9f, 0f, -0.5f), new Vector3(0f, -6f, 0f), new Vector3(1.0f, 2.0f, 1.6f)));
            Mesh sandbag = context.Mesh("M_Saco_Arena");
            maqueta.Add(b.Prop("Saco_A", sandbag, null, floor + new Vector3(0.7f, 0f, -1.5f), new Vector3(0f, 5f, 0f), Vector3.one));
            maqueta.Add(b.Prop("Saco_B", sandbag, null, floor + new Vector3(1.3f, 0f, -1.55f), new Vector3(0f, -4f, 0f), Vector3.one));
            maqueta.Add(b.Prop("Saco_C", sandbag, null, floor + new Vector3(1.0f, 0.155f, -1.52f), new Vector3(0f, 2f, 0f), Vector3.one));
            maqueta.Add(b.Prop("Barril", context.Mesh("M_Barril"), null, floor + new Vector3(2.4f, 0f, -1.6f), Vector3.zero, new Vector3(0.8f, 0.8f, 0.8f)));
        }

        /// <summary>La conífera tiene 2 submeshes (follaje y tronco): el renderer necesita dos materiales.</summary>
        private static GameObject Tree(GameObject go)
        {
            MeshRenderer renderer = go != null ? go.GetComponent<MeshRenderer>() : null;
            if (renderer != null && renderer.sharedMaterial != null)
            {
                Material shared = renderer.sharedMaterial;
                renderer.sharedMaterials = new[] { shared, shared };
            }

            return go;
        }

        // ------------------------------------------------------------------ aparejos Shuriken

        private static GameObject BuildView(Ex06_ClimaViewConfig config, Material rainMat, Material splashMat,
            Material mistMat, Material ashMat, Material emberMat)
        {
            var root = new GameObject("Ex06_ClimaView");
            Ex06_ClimaView view = root.AddComponent<Ex06_ClimaView>();

            var floorPlane = new GameObject("PlanoPiso");
            floorPlane.transform.SetParent(root.transform, false);
            floorPlane.transform.localPosition = new Vector3(0f, 0.01f, 0f);

            int maxRain = config != null ? config.MaxRainParticles : 2000;
            int maxAsh = config != null ? config.MaxAshParticles : 1000;

            var rainRig = new GameObject("Lluvia");
            rainRig.transform.SetParent(root.transform, false);
            ParticleSystem rain = Rain(rainRig.transform, rainMat, maxRain, floorPlane.transform);
            ParticleSystem splash = Splash(rain.transform, splashMat);
            ParticleSystem.SubEmittersModule subEmitters = rain.subEmitters;
            subEmitters.enabled = true;
            subEmitters.AddSubEmitter(splash, ParticleSystemSubEmitterType.Collision,
                ParticleSystemSubEmitterProperties.InheritNothing, 0.5f);
            ParticleSystem mist = Mist(rainRig.transform, mistMat);

            var ashRig = new GameObject("Ceniza");
            ashRig.transform.SetParent(root.transform, false);
            ParticleSystem ash = Ash(ashRig.transform, "Copos", ashMat, maxAsh, floorPlane.transform, false);
            ParticleSystem embers = Ash(ashRig.transform, "Ascuas", emberMat, Mathf.Max(20, maxAsh / 10), floorPlane.transform, true);

            view.Configure(config, rain, splash, mist, ash, embers);
            return root;
        }

        private static ParticleSystem Rain(Transform parent, Material material, int maxParticles, Transform floorPlane)
        {
            ParticleSystem ps = NewSystem(parent, "Gotas", material, maxParticles, 0f);
            ParticleSystem.MainModule main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.65f, 0.8f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(13f, 15f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.04f, 0.06f);   // >= 4 cm de ancho: se lee a 7 m (LECCIONES L3)
            main.gravityModifier = new ParticleSystem.MinMaxCurve(0f);
            BoxShape(ps, RainArea, 0.1f, RainHeight);

            ParticleSystem.ColorOverLifetimeModule color = ps.colorOverLifetime;
            color.enabled = true;
            color.color = new ParticleSystem.MinMaxGradient(Gradient(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.08f), new GradientAlphaKey(1f, 1f) }));

            Velocity(ps);

            ParticleSystem.CollisionModule collision = ps.collision;
            collision.enabled = true;
            collision.type = ParticleSystemCollisionType.Planes;
            collision.mode = ParticleSystemCollisionMode.Collision3D;
            collision.SetPlane(0, floorPlane);
            collision.bounce = new ParticleSystem.MinMaxCurve(0f);
            collision.dampen = new ParticleSystem.MinMaxCurve(1f);
            collision.lifetimeLoss = new ParticleSystem.MinMaxCurve(1f);   // la gota muere al tocar el piso
            collision.radiusScale = 0.1f;
            collision.sendCollisionMessages = false;

            ParticleSystemRenderer renderer = ps.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Stretch;
            renderer.velocityScale = 0.045f;
            renderer.lengthScale = 1f;
            return ps;
        }

        private static ParticleSystem Splash(Transform parent, Material material)
        {
            ParticleSystem ps = NewSystem(parent, "Salpicadura", material, 500, -2f);
            ParticleSystem.MainModule main = ps.main;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.18f, 0.3f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.6f, 1.4f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.1f);
            main.gravityModifier = new ParticleSystem.MinMaxCurve(1f);

            ParticleSystem.EmissionModule emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = new ParticleSystem.MinMaxCurve(0f);
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 2) });

            ParticleSystem.ShapeModule shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Hemisphere;
            shape.radius = 0.02f;
            shape.rotation = new Vector3(-90f, 0f, 0f);

            ParticleSystem.ColorOverLifetimeModule color = ps.colorOverLifetime;
            color.enabled = true;
            color.color = new ParticleSystem.MinMaxGradient(Gradient(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) }));
            return ps;
        }

        private static ParticleSystem Mist(Transform parent, Material material)
        {
            ParticleSystem ps = NewSystem(parent, "Bruma", material, 48, 6f);
            ParticleSystem.MainModule main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(3f, 4.5f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.02f, 0.12f);
            main.startSize = new ParticleSystem.MinMaxCurve(1.2f, 2.2f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, 2f * Mathf.PI);
            BoxShape(ps, new Vector2(6f, 5f), 0.3f, 0.25f);

            ParticleSystem.ColorOverLifetimeModule color = ps.colorOverLifetime;
            color.enabled = true;
            color.color = new ParticleSystem.MinMaxGradient(Gradient(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.3f), new GradientAlphaKey(1f, 0.7f), new GradientAlphaKey(0f, 1f) }));

            ParticleSystem.RotationOverLifetimeModule rotation = ps.rotationOverLifetime;
            rotation.enabled = true;
            rotation.z = new ParticleSystem.MinMaxCurve(-0.15f, 0.15f);

            Velocity(ps);
            return ps;
        }

        private static ParticleSystem Ash(Transform parent, string name, Material material, int maxParticles, Transform floorPlane, bool embers)
        {
            ParticleSystem ps = NewSystem(parent, name, material, maxParticles, embers ? -4f : 0f);
            ParticleSystem.MainModule main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(5f, 7f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.35f, 0.8f);   // INT-3: velocidad media medida 1,89 m/s (> 1,5 de la aceptación c)
            main.startSize = embers ? new ParticleSystem.MinMaxCurve(0.06f, 0.09f) : new ParticleSystem.MinMaxCurve(0.08f, 0.16f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, 2f * Mathf.PI);
            main.startColor = embers
                ? new ParticleSystem.MinMaxGradient(Color.white)
                : new ParticleSystem.MinMaxGradient(new Color(0.8f, 0.8f, 0.8f, 1f), Color.white);
            main.gravityModifier = new ParticleSystem.MinMaxCurve(0f);   // cae a la velocidad inicial: copo que flota
            BoxShape(ps, AshArea, AshThickness, AshCenter);

            ParticleSystem.ColorOverLifetimeModule color = ps.colorOverLifetime;
            color.enabled = true;
            color.color = new ParticleSystem.MinMaxGradient(Gradient(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.1f), new GradientAlphaKey(1f, 0.85f), new GradientAlphaKey(0f, 1f) }));

            ParticleSystem.NoiseModule noise = ps.noise;
            noise.enabled = true;
            noise.strength = new ParticleSystem.MinMaxCurve(embers ? 0.6f : 0.45f);
            noise.frequency = 0.45f;
            noise.scrollSpeed = new ParticleSystem.MinMaxCurve(0.35f);
            noise.damping = true;
            noise.octaveCount = 2;
            noise.quality = ParticleSystemNoiseQuality.Medium;

            ParticleSystem.RotationOverLifetimeModule rotation = ps.rotationOverLifetime;
            rotation.enabled = true;
            rotation.z = new ParticleSystem.MinMaxCurve(-1.6f, 1.6f);

            Velocity(ps);

            ParticleSystem.CollisionModule collision = ps.collision;
            collision.enabled = true;
            collision.type = ParticleSystemCollisionType.Planes;
            collision.mode = ParticleSystemCollisionMode.Collision3D;
            collision.SetPlane(0, floorPlane);
            collision.bounce = new ParticleSystem.MinMaxCurve(0f);
            collision.dampen = new ParticleSystem.MinMaxCurve(1f);
            collision.lifetimeLoss = new ParticleSystem.MinMaxCurve(1f);
            collision.sendCollisionMessages = false;
            return ps;
        }

        // ------------------------------------------------------------------ ayudas de Shuriken

        /// <summary>
        /// Sistema base: sin playOnAwake (lo simula la vista con el reloj del ámbito), en loop, espacio de mundo, semilla
        /// fija, emisión en 0 (la sube la vista), sombras apagadas y custom vertex streams Position, Color, UV y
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
            emission.enabled = true;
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

        /// <summary>
        /// Caja horizontal de <paramref name="area"/> (x, z) y <paramref name="thickness"/> de alto, centrada a
        /// <paramref name="height"/> m sobre el piso, que emite hacia -Y desde su volumen (la caja se gira 90 grados en X:
        /// su +Z local, la dirección de emisión, queda hacia abajo).
        /// </summary>
        private static void BoxShape(ParticleSystem ps, Vector2 area, float thickness, float height)
        {
            ParticleSystem.ShapeModule shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.boxThickness = Vector3.zero;
            shape.scale = new Vector3(area.x, area.y, thickness);
            shape.rotation = new Vector3(90f, 0f, 0f);
            shape.position = new Vector3(0f, height, 0f);
            shape.randomDirectionAmount = 0f;
        }

        /// <summary>Velocity over Lifetime en mundo, en 0 (la vista pone el viento).</summary>
        private static void Velocity(ParticleSystem ps)
        {
            ParticleSystem.VelocityOverLifetimeModule velocity = ps.velocityOverLifetime;
            velocity.enabled = true;
            velocity.space = ParticleSystemSimulationSpace.World;
            velocity.x = new ParticleSystem.MinMaxCurve(0f);
            velocity.y = new ParticleSystem.MinMaxCurve(0f);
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
