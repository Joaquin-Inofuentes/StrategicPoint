// VFXFinal · A9 · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Shared;
using DaVinci.VFXFinal.Editor.Showcase;
using DaVinci.VFXFinal.Model;
using DaVinci.VFXFinal.Showcase.Scenarios;
using DaVinci.VFXFinal.View;
using DaVinci.VFXFinal.View.Effects;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// EC-02 · Assets y estación (arena 12 x 12). Propios: materiales de la estela y del charco, config de la vista,
    /// instalador, copia del instalador de SoldierLifecycle (tiempos de la estación), escenario, prefabs de la granada,
    /// del charco y de la vista, tabla de sonidos y config de sacudida. Compone los nueve atómicos reutilizando sus
    /// prefabs de vista (<c>Prefabs/Views/&lt;S&gt;View.prefab</c>) y sus instaladores por ruta, sin depender de sus clases:
    /// las vistas dirigidas reciben sus objetivos con <c>StationBuilder.AddTargets</c> (cajones y soldados a SH-OP-03,
    /// matas a SH-TR-01, lechos de brasas a SH-EL-02, soldados a SH-EL-03). Si un atómico todavía no está integrado se
    /// avisa y se sigue sin él (la estación queda incompleta, pero el builder no tira la corrida).
    /// </summary>
    public sealed class Ec02_GranadaIncendiariaAssets : IEffectAssetBuilder
    {
        public const string TrailMaterialPath = "Materials/EC-02_EstelaGranada.mat";
        public const string PoolMaterialPath = "Materials/EC-02_CharcoFuego.mat";
        public const string ConfigPath = "Data/ViewConfigs/Ec02_GranadaIncendiariaViewConfig.asset";
        public const string ShakeConfigPath = "Data/ViewConfigs/Ec02_GranadaIncendiaria_Sacudida.asset";
        public const string SoundTablePath = "Data/ViewConfigs/Ec02_GranadaIncendiaria_Sonidos.asset";
        public const string InstallerPath = "Data/Installers/Effects/Ec02_GranadaIncendiariaInstaller.asset";
        public const string LifecyclePath = "Data/Installers/Effects/Ec02_GranadaIncendiaria_SoldierLifecycle.asset";
        public const string ScenarioPath = "Data/Scenarios/Ec02_GranadaIncendiariaScenario.asset";
        public const string GrenadePrefabPath = "Prefabs/Views/Ec02_GranadaIncendiaria_Granada.prefab";
        public const string PoolPrefabPath = "Prefabs/Views/Ec02_GranadaIncendiaria_Charco.prefab";
        public const string ViewPrefabPath = "Prefabs/Views/Ec02_GranadaIncendiariaView.prefab";

        // Materiales de los atómicos (si ya están generados se reutilizan tal cual).
        public const string CrateMaterialPath = "Materials/SH-OP-03_Cajon.mat";
        public const string GrassMaterialPath = "Materials/SH-TR-01_Pasto.mat";
        public const string BushMaterialPath = "Materials/SH-TR-01_Arbusto.mat";

        // Materiales propios con el shader de un atómico (respaldo, o cuando el atómico no trae uno para este uso).
        public const string OwnCrateMaterialPath = "Materials/EC-02_Cajon.mat";
        public const string OwnGrassMaterialPath = "Materials/EC-02_Pasto.mat";
        public const string OwnBushMaterialPath = "Materials/EC-02_Arbusto.mat";
        public const string SoldierMaterialPath = "Materials/EC-02_Soldado.mat";
        public const string EmberMaterialPath = "Materials/EC-02_Brasas.mat";

        public const string CarbonizationGraph = "Shaders/SH-OP-03_Carbonizacion.shadergraph";
        public const string VegetationGraph = "Shaders/SH-TR-01_VegetacionViento.shadergraph";
        public const string DissolveGraph = "Shaders/SH-EL-03_Disolucion.shadergraph";
        public const string EmberGraph = "Shaders/SH-EL-02_Brasas.shadergraph";

        public const string Ps01 = "Ps01_ExplosionBombardeo";
        public const string Ps03 = "Ps03_FuegoChispas";
        public const string ShTr03 = "ShTr03_Llamas";
        public const string ShEl04 = "ShEl04_DistorsionCalor";
        public const string ShOp03 = "ShOp03_Carbonizacion";
        public const string ShTr01 = "ShTr01_VegetacionViento";
        public const string ShEl02 = "ShEl02_Brasas";
        public const string Pp03 = "Pp03_VinetaDano";
        public const string ShEl03 = "ShEl03_Disolucion";

        /// <summary>Slugs de los nueve atómicos que compone (orden de la ficha).</summary>
        public static readonly string[] ComposedSlugs = { Ps01, Ps03, ShTr03, ShEl04, ShOp03, ShTr01, ShEl02, Pp03, ShEl03 };

        /// <summary>Escala de los cajones: M_Cajon (0,7 x 0,5 x 0,5) x 1,5, como en la estación de SH-OP-03.</summary>
        public const float CrateScale = 1.5f;

        public const float CrateHeight = 0.5f * CrateScale;

        // ------------------------------------------------------------------ disposición (local de la estación)

        /// <summary>Mano del lanzador, detrás de los sacos de la izquierda.</summary>
        public static readonly Vector3 LauncherLocal = new Vector3(-4.8f, 1.5f, -0.6f);

        /// <summary>Punto del suelo donde cae la incendiaria automática.</summary>
        public static readonly Vector3 TargetLocal = new Vector3(0.3f, 0f, 0.8f);

        /// <summary>Jugador invisible en el borde cercano del área (la viñeta de PP-03).</summary>
        public static readonly Vector3 PlayerLocal = new Vector3(0.2f, 1f, -1.9f);

        /// <summary>Pies del soldado A (dentro del área) y del B (fuera, junto al arbusto grande).</summary>
        public static readonly Vector3 SoldierAFeet = new Vector3(-0.6f, 0f, -0.3f);

        public static readonly Vector3 SoldierBFeet = new Vector3(4.4f, 0f, 0.3f);

        /// <summary>Altura del ancla de un soldado (centro de su esfera en el MockWorld, a la altura del pecho).</summary>
        public const float SoldierAnchorHeight = 0.95f;

        public const float SoldierAYaw = 190f;
        public const float SoldierBYaw = 250f;

        /// <summary>Cámara de la arena: más alta y atrás que la estándar para leer el charco en el suelo y el arco.</summary>
        public static readonly Vector3 CameraLocal = new Vector3(0f, 4.2f, -8.2f);

        public static readonly Vector3 CameraTargetLocal = new Vector3(0f, 0.7f, 0.6f);

        /// <summary>Base (centro de la cara de abajo) y giro Y de cada cajón; el ancla queda en el centro del cajón.</summary>
        public static Vector3 CrateBase(string key, out float yaw)
        {
            switch (key)
            {
                case "Cajon_A": yaw = 15f; return new Vector3(1.4f, 0f, 2f);
                case "Cajon_B": yaw = -8f; return new Vector3(1.45f, CrateHeight, 2.05f);
                case "Cajon_C": yaw = -20f; return new Vector3(-1.2f, 0f, 1.6f);
                case "Cajon_D": yaw = 30f; return new Vector3(3.9f, 0f, 2.4f);
                case "Cajon_E": yaw = 10f; return new Vector3(-4.8f, 0f, 4.2f);
                default: yaw = 0f; return Vector3.zero;
            }
        }

        /// <summary>Base, giro Y y escala de cada mata o arbusto; el ancla queda a media altura.</summary>
        public static Vector3 PlantBase(string key, out float yaw, out float scale, out bool bush)
        {
            switch (key)
            {
                case "Mata_1": yaw = 20f; scale = 1.3f; bush = false; return new Vector3(0.9f, 0f, -0.4f);
                case "Mata_2": yaw = 75f; scale = 1.2f; bush = false; return new Vector3(-1.6f, 0f, -0.2f);
                case "Mata_3": yaw = 140f; scale = 1.3f; bush = false; return new Vector3(2.2f, 0f, -0.6f);
                case "Arbusto_1": yaw = 30f; scale = 1f; bush = true; return new Vector3(-0.5f, 0f, 2.7f);
                case "Arbusto_2": yaw = 200f; scale = 1.1f; bush = true; return new Vector3(4.9f, 0f, 1.3f);
                default: yaw = 0f; scale = 1f; bush = false; return Vector3.zero;
            }
        }

        /// <summary>Posición local del ancla de cada clave del escenario (la usan la estación y los tests).</summary>
        public static Vector3 AnchorLocal(string key)
        {
            switch (key)
            {
                case Ec02_GranadaIncendiariaScenario.LauncherAnchor: return LauncherLocal;
                case Ec02_GranadaIncendiariaScenario.TargetAnchor: return TargetLocal;
                case Ec02_GranadaIncendiariaScenario.PlayerAnchor: return PlayerLocal;
                case Ec02_GranadaIncendiariaScenario.SoldierAAnchor: return SoldierAFeet + Vector3.up * SoldierAnchorHeight;
                case Ec02_GranadaIncendiariaScenario.SoldierBAnchor: return SoldierBFeet + Vector3.up * SoldierAnchorHeight;
            }

            if (key != null && key.StartsWith("Cajon_", StringComparison.Ordinal))
            {
                return CrateBase(key, out _) + Vector3.up * (CrateHeight * 0.5f);
            }

            if (key != null && (key.StartsWith("Mata_", StringComparison.Ordinal) || key.StartsWith("Arbusto_", StringComparison.Ordinal)))
            {
                Vector3 plant = PlantBase(key, out _, out float scale, out bool bush);
                return plant + Vector3.up * ((bush ? 0.45f : 0.26f) * scale);
            }

            return Vector3.zero;
        }

        public string EffectCode => "EC-02";

        public int Order => 200;

        public void Build(IAssetBuildContext context)
        {
            ILog log = context.Log;

            // 1 · Materiales propios (los shaders salen de los grafos del paso 03).
            Material trailMaterial = context.Material(TrailMaterialPath, Ec02_GranadaIncendiariaGraphs.TrailGraphPath, m =>
            {
                m.SetColor("_ColorHumo", new Color(0.36f, 0.34f, 0.31f, 1f));
                m.SetColor("_ColorBrasa", new Color(1f, 0.48f, 0.1f, 1f));
                m.SetFloat("_LargoBrasa", 0.18f);
                m.SetFloat("_OpacidadHumo", 0.6f);
                m.SetFloat("_FrecuenciaOndas", 9f);
                m.SetFloat("_VelocidadOndas", 6f);
                m.SetFloat("_AmplitudOndas", 0.22f);
                m.SetFloat("_Intensidad", 1f);
                m.SetFloat("_Semilla", 0f);
            });
            Material poolMaterial = context.Material(PoolMaterialPath, Ec02_GranadaIncendiariaGraphs.PoolGraphPath, m =>
            {
                m.SetFloat("_RadioCharco", 0.77f);
                m.SetFloat("_SuavidadBorde", 0.12f);
                m.SetFloat("_Irregularidad", 0.15f);
                m.SetFloat("_IntensidadCalor", 1.3f);
                m.SetFloat("_EscalaRuido", 6f);
                m.SetFloat("_VelocidadLlamas", 0.7f);
                m.SetFloat("_VelocidadParpadeo", 9f);
                m.SetFloat("_Crecimiento", 1f);
                m.SetFloat("_Intensidad", 1f);
                m.SetFloat("_Semilla", 0f);
            });

            // 2 · Config de la vista, sacudida y sonidos.
            Ec02_GranadaIncendiariaViewConfig config = context.Data<Ec02_GranadaIncendiariaViewConfig>(ConfigPath, c =>
            {
                c.GrenadePool = new PoolSettings(2, 4, OverflowPolicy.DropNew, 14f);
                c.SpinDegreesPerSecond = 540f;
                c.GrenadeScale = 2.4f;
                c.TrailSeconds = 0.55f;
                c.TrailWidth = 0.2f;
                c.TrailFadeSeconds = 0.45f;
                c.MaxFlightSeconds = 10f;
                c.FirePool = new PoolSettings(1, 4, OverflowPolicy.DropNew, 20f);
                c.PoolGrowSeconds = 0.3f;
                c.PoolShrinkSeconds = 1f;
                c.PoolRadiusScale = 1.3f;
                c.PoolHeightOffset = 0.03f;
                c.PoolGraceSeconds = 0.5f;
                c.SeedRange = 100f;
            });
            CameraShakeConfig shake = context.Data<CameraShakeConfig>(ShakeConfigPath, c =>
            {
                c.Settings = CameraShakeSettings.CreateDefault();
            });
            AudioClip explosion = context.Audio("A_Explosion");
            AudioClip bounce = context.Audio("A_Impacto");
            AudioClip fire = context.Audio("A_Fuego_Loop");
            SoundTable sounds = context.Data<SoundTable>(SoundTablePath, t =>
            {
                t.SetEntries(new[]
                {
                    SoundEntry.Create(SoundId.ExplosionNear, explosion),
                    SoundEntry.Create(SoundId.ExplosionFar, explosion),
                    SoundEntry.Create(SoundId.GrenadeBounce, bounce),
                    SoundEntry.Create(SoundId.FireLoop, fire),
                });
            });

            // 3 · Instaladores propios: el del efecto y la copia de SoldierLifecycle (caída y sangrado cortos: el
            //     maniquí no tiene poses en este complejo; la disolución dura 3 s, como en SH-EL-03).
            Ec02_GranadaIncendiariaInstaller installer = context.Data<Ec02_GranadaIncendiariaInstaller>(InstallerPath, i =>
            {
                i.Settings = Ec02_GranadaIncendiariaControllerSettings.CreateDefault();
                i.Settings.Gravity = GrenadeSettings.CreateDefault().Gravity;
            });
            SoldierLifecycleModelInstaller lifecycle = context.Data<SoldierLifecycleModelInstaller>(LifecyclePath, i =>
            {
                SoldierLifecycleSettings settings = SoldierLifecycleSettings.CreateDefault();
                settings.FallSeconds = 0.3f;
                settings.BleedSeconds = 0.5f;
                settings.DissolveSeconds = 3f;
                i.SettingsAsset = null;
                i.Settings = settings;
            });

            // 4 · Escenario.
            Ec02_GranadaIncendiariaScenarioAsset scenario = context.Data<Ec02_GranadaIncendiariaScenarioAsset>(ScenarioPath, null);

            // 5 · Prefabs propios: granada (pool), charco (pool) y la vista reutilizable.
            Material grenadeBody = ShowcaseBuildUtil.Lit("MAT_EC02_Granada", new Color(0.2f, 0.23f, 0.15f), log);
            Mesh grenadeMesh = context.Mesh("M_Granada");
            GameObject grenadeAsset = context.Prefab(GrenadePrefabPath, () => BuildGrenade(grenadeMesh, grenadeBody, trailMaterial, config));
            GrenadeProjectileView grenadePrefab = grenadeAsset.GetComponent<GrenadeProjectileView>();

            Mesh quad = context.Mesh("M_Quad");
            GameObject poolAsset = context.Prefab(PoolPrefabPath, () =>
            {
                var root = new GameObject("Ec02_GranadaIncendiaria_Charco");
                root.AddComponent<MeshFilter>().sharedMesh = quad;
                var renderer = root.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = poolMaterial;
                Quiet(renderer);
                root.AddComponent<FirePoolQuadView>().Configure(renderer);
                return root;
            });
            FirePoolQuadView poolPrefab = poolAsset.GetComponent<FirePoolQuadView>();

            context.Prefab(ViewPrefabPath, () =>
            {
                var root = new GameObject("Ec02_GranadaIncendiariaView");
                root.AddComponent<Ec02_GranadaIncendiariaView>().Configure(config, grenadePrefab, poolPrefab);
                return root;
            });

            // 6 · Estación.
            StationBuilder b = context.Station(EffectCode);
            try
            {
                var own = new OwnAssets(config, grenadePrefab, poolPrefab, shake, sounds, installer, lifecycle, scenario);
                BuildStation(context, b, own, log);
            }
            catch
            {
                b.Discard();
                throw;
            }
        }

        private static GameObject BuildGrenade(Mesh mesh, Material body, Material trailMaterial, Ec02_GranadaIncendiariaViewConfig config)
        {
            var root = new GameObject("Ec02_GranadaIncendiaria_Granada");
            var bodyObject = new GameObject("Cuerpo");
            bodyObject.transform.SetParent(root.transform, false);
            bodyObject.transform.localScale = Vector3.one * config.GrenadeScale;
            bodyObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            var bodyRenderer = bodyObject.AddComponent<MeshRenderer>();
            bodyRenderer.sharedMaterial = body;
            bodyRenderer.shadowCastingMode = ShadowCastingMode.On;

            var trail = root.AddComponent<TrailRenderer>();
            trail.sharedMaterial = trailMaterial;
            trail.time = config.TrailSeconds;
            trail.minVertexDistance = 0.04f;
            trail.widthMultiplier = config.TrailWidth;
            trail.widthCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.35f, 1.6f), new Keyframe(1f, 2.6f));
            var gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.7f, 0.4f), new GradientAlphaKey(0f, 1f) });
            trail.colorGradient = gradient;
            trail.textureMode = LineTextureMode.Stretch;
            trail.alignment = LineAlignment.View;
            trail.numCapVertices = 2;
            trail.numCornerVertices = 2;
            trail.autodestruct = false;
            trail.emitting = false;
            Quiet(trail);

            root.AddComponent<GrenadeProjectileView>().Configure(bodyObject.transform, bodyRenderer, trail);
            return root;
        }

        private static void BuildStation(IAssetBuildContext context, StationBuilder b, OwnAssets own, ILog log)
        {
            Vector3 o = b.ContentOrigin + new Vector3(0f, b.FloorHeight, 0f);
            b.CameraAnchor(b.ContentOrigin + CameraLocal, b.ContentOrigin + CameraTargetLocal);

            // Anclas del escenario.
            b.Anchor(Ec02_GranadaIncendiariaScenario.LauncherAnchor, o + LauncherLocal);
            b.Anchor(Ec02_GranadaIncendiariaScenario.TargetAnchor, o + TargetLocal);
            b.Anchor(Ec02_GranadaIncendiariaScenario.PlayerAnchor, o + PlayerLocal);
            b.Anchor(Ec02_GranadaIncendiariaScenario.SoldierAAnchor, o + AnchorLocal(Ec02_GranadaIncendiariaScenario.SoldierAAnchor));
            b.Anchor(Ec02_GranadaIncendiariaScenario.SoldierBAnchor, o + AnchorLocal(Ec02_GranadaIncendiariaScenario.SoldierBAnchor));

            // Materiales: los de los atómicos si están; si no, propios con su shader; si tampoco, liso.
            Material crate = Reuse(context, CrateMaterialPath)
                ?? Own(context, OwnCrateMaterialPath, CarbonizationGraph, m => m.SetFloat("_RadioMaximo", 1.3f))
                ?? ShowcaseBuildUtil.Lit("MAT_EC02_Cajon", new Color(0.5f, 0.36f, 0.22f), log);
            Material grass = Reuse(context, GrassMaterialPath)
                ?? Own(context, OwnGrassMaterialPath, VegetationGraph, null)
                ?? ShowcaseBuildUtil.Lit("MAT_EC02_Pasto", new Color(0.33f, 0.42f, 0.18f), log);
            Material bush = Reuse(context, BushMaterialPath)
                ?? Own(context, OwnBushMaterialPath, VegetationGraph, null)
                ?? ShowcaseBuildUtil.Lit("MAT_EC02_Arbusto", new Color(0.27f, 0.36f, 0.16f), log);
            Material soldier = Own(context, SoldierMaterialPath, DissolveGraph, null)
                ?? ShowcaseBuildUtil.Lit("MAT_EC02_Soldado", new Color(0.32f, 0.35f, 0.24f), log);
            Material embers = Own(context, EmberMaterialPath, EmberGraph, null)
                ?? ShowcaseBuildUtil.Lit("MAT_EC02_Brasas", new Color(0.12f, 0.1f, 0.09f), log);
            Material sand = ShowcaseBuildUtil.Lit("MAT_EC02_Sacos", new Color(0.52f, 0.46f, 0.34f), log);
            Material steel = ShowcaseBuildUtil.Lit("MAT_EC02_Barril", new Color(0.24f, 0.27f, 0.22f), log);
            Material scorch = ShowcaseBuildUtil.Lit("MAT_EC02_Tierra", new Color(0.3f, 0.26f, 0.21f), log);

            // Parche de tierra más oscura bajo la escena (encuadra la acción sobre la arena).
            b.Prop("Suelo_Campo", context.Mesh("M_Quad"), scorch, o + new Vector3(0f, 0.005f, 1.2f), new Vector3(90f, 0f, 0f),
                new Vector3(10.5f, 7.5f, 1f)).GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;

            // Cajones (inflamables, material de SH-OP-03) y sus lechos de brasas (SH-EL-02, misma clave de entidad).
            Mesh crateMesh = context.Mesh("M_Cajon");
            Mesh splinter = context.Mesh("M_Astilla_Madera");
            var crates = new List<GameObject>();
            var beds = new List<GameObject>();
            var plants = new List<GameObject>();
            for (int i = 0; i < Ec02_GranadaIncendiariaScenario.Flammables.Length; i++)
            {
                Ec02_GranadaIncendiariaScenario.FlammableSpec spec = Ec02_GranadaIncendiariaScenario.Flammables[i];
                b.Anchor(spec.Key, o + AnchorLocal(spec.Key));
                if (spec.IsVegetation)
                {
                    Vector3 basePos = PlantBase(spec.Key, out float yaw, out float scale, out bool isBush);
                    GameObject plant = b.Prop(spec.Key, context.Mesh(isBush ? "M_Arbusto" : "M_Pasto_Mata"), isBush ? bush : grass,
                        o + basePos, new Vector3(0f, yaw, 0f), Vector3.one * scale);
                    b.Entity(plant, spec.Key);
                    plants.Add(plant);
                    continue;
                }

                Vector3 cratePos = CrateBase(spec.Key, out float crateYaw);
                GameObject box = b.Prop(spec.Key, crateMesh, crate, o + cratePos, new Vector3(0f, crateYaw, 0f), Vector3.one * CrateScale);
                b.Entity(box, spec.Key);
                crates.Add(box);
                if (spec.Key != "Cajon_E")
                {
                    beds.Add(EmberBed(b, spec.Key, splinter, embers, o, cratePos, crateYaw));
                }
            }

            // Soldados (maniquí de 11 piezas con el material de SH-EL-03).
            GameObject soldierA = Mannequin(context, b, Ec02_GranadaIncendiariaScenario.SoldierAAnchor, soldier, o + SoldierAFeet, SoldierAYaw);
            GameObject soldierB = Mannequin(context, b, Ec02_GranadaIncendiariaScenario.SoldierBAnchor, soldier, o + SoldierBFeet, SoldierBYaw);

            // Utilería no inflamable: sacos del lanzador, parapeto del fondo y dos barriles de referencia.
            Mesh sack = context.Mesh("M_Saco_Arena");      // 0,6 x 0,155 x 0,34, pivote en el centro de la base
            for (int row = 0; row < 2; row++)
            {
                for (int i = 0; i < 3; i++)
                {
                    float z = -1.25f + i * 0.6f + (row % 2 == 0 ? 0f : 0.3f);
                    b.Prop("Saco_Lanzador_" + row + "_" + i, sack, sand, o + new Vector3(-4.25f, row * 0.155f, z), new Vector3(0f, 90f, 0f), Vector3.one);
                }
            }

            for (int row = 0; row < 3; row++)
            {
                for (int i = 0; i < 10; i++)
                {
                    float x = -2.85f + i * 0.62f + (row % 2 == 0 ? 0f : 0.31f);
                    b.Prop("Saco_Parapeto_" + row + "_" + i, sack, sand, o + new Vector3(x, row * 0.155f, 5.3f), Vector3.zero, Vector3.one);
                }
            }

            Mesh barrel = context.Mesh("M_Barril");
            b.Prop("Barril_1", barrel, steel, o + new Vector3(-2.9f, 0f, 4.6f), new Vector3(0f, 20f, 0f), Vector3.one);
            b.Prop("Barril_2", barrel, steel, o + new Vector3(-2.25f, 0f, 4.85f), new Vector3(0f, 70f, 0f), Vector3.one);

            // Vistas propias.
            Ec02_GranadaIncendiariaView view = b.View<Ec02_GranadaIncendiariaView>("GranadaIncendiaria", Vector3.zero);
            view.Configure(own.Config, own.GrenadePrefab, own.PoolPrefab);
            b.View<CameraShakeView>("Sacudida", Vector3.zero).SetConfig(own.Shake);
            b.View<SoundView>("Sonido", Vector3.zero).SetTable(own.Sounds);

            // Vistas de los atómicos (prefab reutilizable + objetivos) e instaladores.
            var installers = new List<InstallerAsset>
            {
                context.ModelInstaller<GrenadeModelInstaller>(),
                context.ModelInstaller<ExplosionModelInstaller>(),
                context.ModelInstaller<CombustionModelInstaller>(),
                context.ModelInstaller<VitalsModelInstaller>(),
                own.Lifecycle,
                own.Installer,
            };
            int composed = 0;
            for (int i = 0; i < ComposedSlugs.Length; i++)
            {
                string slug = ComposedSlugs[i];
                GameObject prefab = TryLoad<GameObject>(context, "Prefabs/Views/" + slug + "View.prefab");
                InstallerAsset atomic = TryLoad<InstallerAsset>(context, "Data/Installers/Effects/" + slug + "Installer.asset");
                if (prefab == null || atomic == null)
                {
                    log.Warn("EC-02: falta el prefab de vista o el instalador de " + slug + " (¿el atómico no está integrado?); se sigue sin él.");
                    continue;
                }

                installers.Add(atomic);
                GameObject instance = b.ViewPrefab(prefab, Vector3.zero);
                composed++;
                switch (slug)
                {
                    case ShOp03:
                        Target(b, instance, crates, log, slug);
                        Target(b, instance, soldierA, log, slug);
                        Target(b, instance, soldierB, log, slug);
                        break;
                    case ShTr01:
                        Target(b, instance, plants, log, slug);
                        break;
                    case ShEl02:
                        Target(b, instance, beds, log, slug);
                        break;
                    case ShEl03:
                        Target(b, instance, soldierA, log, slug);
                        Target(b, instance, soldierB, log, slug);
                        break;
                }
            }

            b.Installers(installers.ToArray());
            b.Scenario(own.Scenario);
            b.Ground(SurfaceKind.Dirt, b.FloorHeight);
            b.Save();
            log.Info("EC-02: estación lista (" + composed + " de " + ComposedSlugs.Length + " atómicos compuestos).");
        }

        /// <summary>Tres astillas en el suelo alrededor del cajón, con la misma clave de entidad (SH-EL-02 las enciende al consumirse).</summary>
        private static GameObject EmberBed(StationBuilder b, string key, Mesh splinter, Material material, Vector3 origin,
            Vector3 crateBase, float yaw)
        {
            var bed = new GameObject("Brasas_" + key);
            bed.transform.SetParent(b.Props, false);
            Vector3 ground = new Vector3(crateBase.x, 0f, crateBase.z);
            if (crateBase.y > 0.01f)
            {
                ground += new Vector3(-0.85f, 0f, -0.15f);   // el cajón de arriba deja sus brasas al costado de la pila
            }

            bed.transform.localPosition = origin + ground;
            bed.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            const float s = 2.2f;
            b.Prop("Astilla_1", splinter, material, new Vector3(0.62f, 0.03f, 0.22f), new Vector3(0f, 32f, 4f), Vector3.one * s, bed.transform);
            b.Prop("Astilla_2", splinter, material, new Vector3(-0.58f, 0.03f, 0.3f), new Vector3(0f, -58f, -3f), Vector3.one * s, bed.transform);
            b.Prop("Astilla_3", splinter, material, new Vector3(0.12f, 0.03f, -0.52f), new Vector3(0f, 98f, 5f), Vector3.one * s, bed.transform);
            b.Entity(bed, key);
            return bed;
        }

        /// <summary>
        /// Maniquí de pie (11 piezas de la forja con las medidas de MannequinLayout): raíz en los pies con el EntityLink,
        /// pelvis, torso, cabeza con casco, brazos y piernas de dos segmentos.
        /// </summary>
        private static GameObject Mannequin(IAssetBuildContext context, StationBuilder b, string key, Material material, Vector3 feet, float yaw)
        {
            var root = new GameObject(key);
            root.transform.SetParent(b.Props, false);
            root.transform.localPosition = feet;
            root.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);

            Transform pelvis = b.Prop("Pelvis", context.Mesh("M_Soldado_Maniqui_Pelvis"), material,
                new Vector3(0f, (float)MannequinLayout.HipHeight, 0f), Vector3.zero, Vector3.one, root.transform).transform;
            Transform torso = b.Prop("Torso", context.Mesh("M_Soldado_Maniqui_Torso"), material,
                new Vector3(0f, (float)MannequinLayout.WaistOffset, 0f), new Vector3(4f, 0f, 0f), Vector3.one, pelvis).transform;
            Transform head = b.Prop("Cabeza", context.Mesh("M_Soldado_Maniqui_Cabeza"), material,
                new Vector3(0f, (float)MannequinLayout.NeckOffset, 0f), new Vector3(-4f, 0f, 0f), Vector3.one, torso).transform;
            b.Prop("Casco", context.Mesh("M_Soldado_Maniqui_Casco"), material, Vector3.zero, Vector3.zero, Vector3.one, head);

            for (int side = -1; side <= 1; side += 2)
            {
                string suffix = side < 0 ? "_Izq" : "_Der";
                Transform arm = b.Prop("Brazo" + suffix, context.Mesh("M_Soldado_Maniqui_Brazo"), material,
                    new Vector3(side * (float)MannequinLayout.ShoulderX, (float)MannequinLayout.ShoulderY, 0f),
                    new Vector3(-6f, 0f, side * 9f), Vector3.one, torso).transform;
                b.Prop("Antebrazo" + suffix, context.Mesh("M_Soldado_Maniqui_Antebrazo"), material,
                    new Vector3(0f, -(float)MannequinLayout.UpperArmLength, 0f), new Vector3(-18f, 0f, 0f), Vector3.one, arm);
                Transform thigh = b.Prop("Muslo" + suffix, context.Mesh("M_Soldado_Maniqui_Muslo"), material,
                    new Vector3(side * (float)MannequinLayout.HipX, (float)MannequinLayout.HipOffsetY, 0f),
                    new Vector3(0f, 0f, side * 2f), Vector3.one, pelvis).transform;
                b.Prop("Pierna" + suffix, context.Mesh("M_Soldado_Maniqui_Pierna"), material,
                    new Vector3(0f, -(float)MannequinLayout.ThighLength, 0f), new Vector3(0f, 0f, -side * 2f), Vector3.one, thigh);
            }

            b.Entity(root, key);
            return root;
        }

        private static void Target(StationBuilder b, GameObject view, List<GameObject> targets, ILog log, string slug)
        {
            for (int i = 0; i < targets.Count; i++)
            {
                Target(b, view, targets[i], log, slug);
            }
        }

        /// <summary>
        /// Agrega el objetivo a las vistas dirigidas del prefab anidado (StationBuilder.AddTargets ya registra el override
        /// de la instancia, LECCIONES L9). Avisa si el prefab no tiene ninguna vista dirigida.
        /// </summary>
        private static void Target(StationBuilder b, GameObject view, GameObject target, ILog log, string slug)
        {
            if (b.AddTargets(view, target) == 0)
            {
                log.Warn("EC-02: el prefab de vista de " + slug + " no tiene vistas dirigidas (ITargetedView); '" + target.name + "' sin vista.");
            }
        }

        private static Material Reuse(IAssetBuildContext context, string path)
        {
            return TryLoad<Material>(context, path);
        }

        /// <summary>Material propio con el shader de otro grafo; null (con aviso) si ese grafo todavía no está generado.</summary>
        private static Material Own(IAssetBuildContext context, string path, string graph, Action<Material> setup)
        {
            try
            {
                return context.Material(path, graph, setup);
            }
            catch (InvalidOperationException e)
            {
                context.Log.Warn("EC-02: " + e.Message);
                return null;
            }
        }

        private static T TryLoad<T>(IAssetBuildContext context, string path) where T : Object
        {
            try
            {
                return context.Load<T>(path);
            }
            catch (InvalidOperationException)
            {
                return null;
            }
        }

        private static void Quiet(Renderer renderer)
        {
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
        }

        /// <summary>Assets propios que la estación necesita (para no pasar ocho parámetros).</summary>
        private sealed class OwnAssets
        {
            public readonly Ec02_GranadaIncendiariaViewConfig Config;
            public readonly GrenadeProjectileView GrenadePrefab;
            public readonly FirePoolQuadView PoolPrefab;
            public readonly CameraShakeConfig Shake;
            public readonly SoundTable Sounds;
            public readonly Ec02_GranadaIncendiariaInstaller Installer;
            public readonly SoldierLifecycleModelInstaller Lifecycle;
            public readonly Ec02_GranadaIncendiariaScenarioAsset Scenario;

            public OwnAssets(Ec02_GranadaIncendiariaViewConfig config, GrenadeProjectileView grenadePrefab, FirePoolQuadView poolPrefab,
                CameraShakeConfig shake, SoundTable sounds, Ec02_GranadaIncendiariaInstaller installer,
                SoldierLifecycleModelInstaller lifecycle, Ec02_GranadaIncendiariaScenarioAsset scenario)
            {
                Config = config;
                GrenadePrefab = grenadePrefab;
                PoolPrefab = poolPrefab;
                Shake = shake;
                Sounds = sounds;
                Installer = installer;
                Lifecycle = lifecycle;
                Scenario = scenario;
            }
        }
    }
}
