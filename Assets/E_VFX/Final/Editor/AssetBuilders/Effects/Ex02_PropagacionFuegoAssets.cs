// VFXFinal · A3 · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Composition;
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
    /// EX-02 · assets del complejo (Order 200: después de todos los atómicos): materiales del arco de chispas (sobre el
    /// <c>PS_Fuego</c> de PS-03), config, instalador, copia del instalador de PP-02 con menos niebla, escenario, prefab del
    /// arco (Shuriken + SparkArcView, instancia de pool), prefab de vista y la estación en la arena doble: 30 nodos
    /// inflamables (14 coníferas, 8 arbustos y 8 matas de pasto) en la grilla de <see cref="Ex02_PropagacionFuegoScenario"/>,
    /// cada uno con su ancla y su EntityLink "Nodo_NN"; al pie de cada árbol, una pila de astillas que queda en brasas.
    /// <para>Compone por prefab y por ruta (nunca duplica grafos): SH-TR-01 (follaje que se mece y se quema: todas las
    /// plantas), SH-OP-03 (troncos que se carbonizan: el tronco de cada conífera lleva su material y la vista lo tiene de
    /// objetivo), SH-EL-02 (brasas de las pilas), SH-TR-03 (llamas), PS-03 (fuego y chispas), SH-EL-04 (distorsión) y
    /// PP-02 (atmósfera de bosque). Lo que falte se saltea con un aviso: la estación se arma igual con lo que haya.</para>
    /// <para>Ola 5 (W5_H1): los troncos usan su propio material sobre el grafo de SH-OP-03 (<see cref="TrunkMaterialPath"/>,
    /// Radio Maximo a la medida del tronco: con el del cajón, 1,3, la mitad de arriba nunca se carbonizaba y quedaba parda)
    /// y la niebla de bosque de la arena baja a <see cref="ForestDensity"/> = 0,08 (con 0,3 lavaba los árboles).</para>
    /// </summary>
    public sealed class Ex02_PropagacionFuegoAssets : IEffectAssetBuilder
    {
        public const string SparkMaterialPath = "Materials/EX-02_ArcoChispa.mat";
        public const string TrailMaterialPath = "Materials/EX-02_ArcoEstela.mat";

        /// <summary>Tronco de las coníferas: material propio sobre <c>Shaders/SH-OP-03_Carbonizacion.shadergraph</c>.</summary>
        public const string TrunkMaterialPath = "Materials/EX-02_Tronco.mat";
        public const string ConfigPath = "Data/ViewConfigs/Ex02_PropagacionFuegoViewConfig.asset";
        public const string InstallerPath = "Data/Installers/Effects/Ex02_PropagacionFuegoInstaller.asset";
        public const string AtmospherePath = "Data/Installers/Effects/Ex02_PropagacionFuego_Pp02.asset";
        public const string ScenarioPath = "Data/Scenarios/Ex02_PropagacionFuegoScenario.asset";
        public const string ArcPrefabPath = "Prefabs/Views/Ex02_PropagacionFuego_Arco.prefab";
        public const string ViewPrefabPath = "Prefabs/Views/Ex02_PropagacionFuegoView.prefab";

        /// <summary>Instalador de PS-03 (su builder lo crea con esta ruta literal).</summary>
        public const string FireSparksInstallerPath = "Data/Installers/Effects/Ps03_FuegoChispasInstaller.asset";

        /// <summary>
        /// Densidad de la niebla de bosque en la arena (PP-02 trae 0,55, pensada para su corredor; LECCIONES L5). Ola 5:
        /// 0,3 -> 0,08. Con Escala Densidad 0,25 de PP-02 son 0,02 por metro: ~13 % de niebla en la primera fila de árboles
        /// (10 m), ~23 % en la última (16 m) y ~50 % a 40 m; con 0,3 eran 41 %, 62 % y el tope de 75 %, y el bosque se veía
        /// a través de una cortina verdosa (REV-B §25). La viñeta de PP-02 queda en 0,24 de su fuerza (Densidad x 3).
        /// </summary>
        public const float ForestDensity = 0.08f;

        /// <summary>
        /// Radio Maximo del frente de SH-OP-03 en el tronco, en unidades de la malla (la conífera mide 2,4 de alto, pivote
        /// en la base). El origen es el punto de encendido: la base, o hasta NodeRadius 0,6 m / escala (~0,5) de costado,
        /// así que el punto más lejano del tronco está a ~2,46; más ruido (Irregularidad 0,4) y ancho del frente (0,25)
        /// piden 3,1 para que con Quemado 1 todo el tronco sea carbón. Con el material del cajón (1,3) el frente no
        /// pasaba de ~1,3-1,7 y el resto del tronco quedaba de color madera o tostado: pardo.
        /// </summary>
        public const float TrunkMaxRadius = 3.4f;

        /// <summary>Grietas de brasa en el tronco (UV del torno: 8 celdas alrededor por 8 a lo alto se leen como corteza).</summary>
        public const float TrunkCrackDensity = 10f;

        public string EffectCode => "EX-02";

        public int Order => 200;

        public void Build(IAssetBuildContext context)
        {
            ILog log = context.Log;

            // 1 · Materiales del arco (el shader de partículas de PS-03: edad en UV0.z y color de vértice).
            Material spark = context.Material(SparkMaterialPath, Ps03_FuegoChispasGraphs.FirePath, m =>
            {
                m.SetColor("_ColorFuego", new Color(1f, 0.82f, 0.5f, 1f));
                m.SetFloat("_IntensidadEmision", 1.2f);   // sin bloom: arriba de 1,2 se recorta a blanco (LECCIONES L2)
                m.SetFloat("_SuavidadBorde", 0.5f);
                m.SetFloat("_Irregularidad", 0.05f);
                m.SetFloat("_EscalaRuido", 2f);
                m.SetFloat("_ModoEstela", 0f);
                m.SetFloat("_AmplitudOndulacion", 0f);
            });
            Material trail = context.Material(TrailMaterialPath, Ps03_FuegoChispasGraphs.FirePath, m =>
            {
                m.SetColor("_ColorFuego", new Color(1f, 0.6f, 0.25f, 1f));
                m.SetFloat("_IntensidadEmision", 1.1f);
                m.SetFloat("_SuavidadBorde", 0.5f);
                m.SetFloat("_Irregularidad", 0f);
                m.SetFloat("_EscalaRuido", 2f);
                m.SetFloat("_ModoEstela", 1f);
                m.SetFloat("_AmplitudOndulacion", 0f);
            });

            // 2 · Config de la vista (valores de la ficha 25).
            Ex02_PropagacionFuegoViewConfig config = context.Data<Ex02_PropagacionFuegoViewConfig>(ConfigPath, c =>
            {
                c.ArcSeconds = 0.6f;
                c.ArcHeight = 1.5f;
                c.TailSeconds = 0.9f;
                c.PoolPrewarm = 4;
                c.PoolMax = 8;
                // INT-3: chispas algo más grandes y densas (el arco solo cambiaba 0,47 % del cuadro, bajo el 0,5 %).
                c.SparksPerMeter = 18;
                c.SparkSize = new Vector2(0.12f, 0.2f);
            });

            // 3 · Instaladores: el del efecto y una copia del de PP-02 con la niebla de bosque más baja para la arena.
            Ex02_PropagacionFuegoInstaller installer = context.Data<Ex02_PropagacionFuegoInstaller>(InstallerPath, i =>
            {
                i.Settings = Ex02_PropagacionFuegoControllerSettings.CreateDefault();
            });
            Pp02_AtmosferaGuerraInstaller atmosphere = context.Data<Pp02_AtmosferaGuerraInstaller>(AtmospherePath, i =>
            {
                Pp02_AtmosferaGuerraControllerSettings settings = Pp02_AtmosferaGuerraControllerSettings.CreateDefault();
                settings.ForestDensity = ForestDensity;
                i.Settings = settings;
            });

            // 4 · Escenario.
            Ex02_PropagacionFuegoScenarioAsset scenario = context.Data<Ex02_PropagacionFuegoScenarioAsset>(ScenarioPath, null);

            // 5 · Prefabs: el arco (pool) y la vista propia.
            GameObject arcAsset = context.Prefab(ArcPrefabPath, () => BuildArc(config, spark, trail));
            SparkArcView arcPrefab = arcAsset != null ? arcAsset.GetComponent<SparkArcView>() : null;
            GameObject viewPrefab = context.Prefab(ViewPrefabPath, () =>
            {
                var root = new GameObject("Ex02_PropagacionFuegoView");
                root.AddComponent<Ex02_PropagacionFuegoView>().Configure(config, arcPrefab);
                return root;
            });

            // 6 · Lo compuesto (por ruta; lo que falte se avisa y se saltea). El tronco: material propio sobre el grafo de
            //     SH-OP-03; si no se puede crear, el del cajón como antes.
            Material charredTrunk = TryTrunkMaterial(context);
            var parts = new Parts
            {
                Foliage = TryLoad<Material>(context, ShTr01_VegetacionVientoAssets.FoliageMaterialPath),
                TreeTrunk = charredTrunk != null ? charredTrunk : TryLoad<Material>(context, ShOp03_CarbonizacionAssets.CrateMaterialPath),
                FallbackTrunk = TryLoad<Material>(context, ShTr01_VegetacionVientoAssets.TrunkMaterialPath),
                Bush = TryLoad<Material>(context, ShTr01_VegetacionVientoAssets.BushMaterialPath),
                Grass = TryLoad<Material>(context, ShTr01_VegetacionVientoAssets.GrassMaterialPath),
                Embers = TryLoad<Material>(context, ShEl02_BrasasAssets.MaterialPath),
                VegetationView = TryLoad<GameObject>(context, ShTr01_VegetacionVientoAssets.ViewPrefabPath),
                CharringView = TryLoad<GameObject>(context, ShOp03_CarbonizacionAssets.ViewPrefabPath),
                EmbersView = TryLoad<GameObject>(context, ShEl02_BrasasAssets.ViewPrefabPath),
                FlamesView = TryLoad<GameObject>(context, ShTr03_LlamasAssets.ViewPrefabPath),
                FireSparksView = TryLoad<GameObject>(context, Ps03_FuegoChispasAssets.ViewPrefabPath),
                HazeView = TryLoad<GameObject>(context, ShEl04_DistorsionCalorAssets.ViewPrefabPath),
                AtmosphereView = TryLoad<GameObject>(context, Pp02_AtmosferaGuerraAssets.ViewPrefabPath),
            };

            var installers = new List<InstallerAsset>
            {
                context.ModelInstaller<CombustionModelInstaller>(),
                context.ModelInstaller<WindModelInstaller>(),
                context.ModelInstaller<WeatherModelInstaller>(),
            };
            AddInstaller(context, installers, parts.VegetationView, ShTr01_VegetacionVientoAssets.InstallerPath);
            AddInstaller(context, installers, parts.CharringView, ShOp03_CarbonizacionAssets.InstallerPath);
            AddInstaller(context, installers, parts.EmbersView, ShEl02_BrasasAssets.InstallerPath);
            AddInstaller(context, installers, parts.FlamesView, ShTr03_LlamasAssets.InstallerPath);
            AddInstaller(context, installers, parts.FireSparksView, FireSparksInstallerPath);
            AddInstaller(context, installers, parts.HazeView, ShEl04_DistorsionCalorAssets.InstallerPath);
            if (parts.AtmosphereView != null)
            {
                installers.Add(atmosphere);
            }

            installers.Add(installer);

            // 7 · Estación (arena doble).
            StationBuilder station = context.Station(EffectCode);
            try
            {
                int composed = BuildStation(context, station, viewPrefab, parts);
                station.Installers(installers.ToArray());
                station.Scenario(scenario);
                station.Ground(SurfaceKind.Grass, station.FloorHeight);
                station.Save();
                log.Info("EX-02: estación lista (" + Ex02_PropagacionFuegoScenario.NodeCount + " nodos, " + composed
                    + " de 7 vistas compuestas, " + installers.Count + " instaladores propios y de modelo).");
            }
            catch
            {
                station.Discard();
                throw;
            }
        }

        /// <summary>
        /// Material del tronco sobre el grafo de SH-OP-03 (por ruta, sin duplicarlo): los colores de SH-OP-03 y el Radio
        /// Maximo a la medida del tronco (<see cref="TrunkMaxRadius"/>). Los valores dinámicos (Quemado, Calor, Origen) los
        /// escribe la vista de SH-OP-03 por renderer; acá quedan en 0. Null (con aviso) si el shader no está.
        /// </summary>
        private static Material TryTrunkMaterial(IAssetBuildContext context)
        {
            try
            {
                return context.Material(TrunkMaterialPath, ShOp03_CarbonizacionGraphs.GraphPath, m =>
                {
                    m.SetColor("_ColorBase", ShOp03_CarbonizacionGraphs.DefaultBaseColor);
                    m.SetColor("_ColorTostado", ShOp03_CarbonizacionGraphs.DefaultToastColor);
                    m.SetColor("_ColorCarbon", ShOp03_CarbonizacionGraphs.DefaultCharcoalColor);
                    m.SetColor("_ColorBrasa", ShOp03_CarbonizacionGraphs.DefaultEmberColor);
                    m.SetFloat("_RadioMaximo", TrunkMaxRadius);
                    m.SetFloat("_AnchoFrente", 0.25f);
                    m.SetFloat("_Irregularidad", 0.4f);
                    m.SetFloat("_DensidadGrietas", TrunkCrackDensity);
                    m.SetFloat("_Quemado", 0f);
                    m.SetFloat("_Calor", 0f);
                    m.SetVector("_OrigenQuemado", Vector4.zero);
                });
            }
            catch (Exception exception)
            {
                context.Log.Warn("EX-02: no se pudo crear " + TrunkMaterialPath + " (" + exception.Message
                    + "); los troncos usan el material del cajón de SH-OP-03.");
                return null;
            }
        }

        private static T TryLoad<T>(IAssetBuildContext context, string path) where T : UnityEngine.Object
        {
            try
            {
                return context.Load<T>(path);
            }
            catch (Exception exception)
            {
                context.Log.Warn("EX-02: no se pudo cargar " + path + " (" + exception.Message + "); la estación sigue sin esa parte.");
                return null;
            }
        }

        /// <summary>Suma el instalador del atómico sólo si su vista está (sin vista, el controller publicaría cues sin oyente).</summary>
        private static void AddInstaller(IAssetBuildContext context, List<InstallerAsset> installers, GameObject view, string path)
        {
            if (view == null)
            {
                return;
            }

            InstallerAsset asset = TryLoad<InstallerAsset>(context, path);
            if (asset != null)
            {
                installers.Add(asset);
            }
        }

        // ------------------------------------------------------------------ estación

        private static int BuildStation(IAssetBuildContext context, StationBuilder station, GameObject viewPrefab, Parts parts)
        {
            float floor = station.FloorHeight;
            Vector3 origin = station.ContentOrigin + new Vector3(0f, floor, 0f);
            ILog log = context.Log;

            // Suelo de bosque: tierra oscura con hojarasca sobre la arena.
            Material soil = ShowcaseBuildUtil.Lit("MAT_EX-02_Suelo", new Color(0.2f, 0.17f, 0.11f), log);
            station.Prop("Suelo_Bosque", context.Mesh("M_Quad"), soil, origin + new Vector3(0f, 0.004f, 0f), new Vector3(90f, 0f, 0f),
                new Vector3(23.4f, 11.4f, 1f));

            Material foliage = parts.Foliage != null ? parts.Foliage : ShowcaseBuildUtil.Lit("MAT_EX-02_Follaje", new Color(0.1f, 0.25f, 0.1f), log);
            Material trunk = parts.TreeTrunk != null ? parts.TreeTrunk
                : parts.FallbackTrunk != null ? parts.FallbackTrunk : ShowcaseBuildUtil.Lit("MAT_EX-02_Tronco", new Color(0.25f, 0.16f, 0.09f), log);
            Material bush = parts.Bush != null ? parts.Bush : ShowcaseBuildUtil.Lit("MAT_EX-02_Arbusto", new Color(0.18f, 0.3f, 0.1f), log);
            Material grass = parts.Grass != null ? parts.Grass : ShowcaseBuildUtil.Lit("MAT_EX-02_Pasto", new Color(0.35f, 0.45f, 0.15f), log);
            Mesh treeMesh = context.Mesh("M_Arbol_Conifera");
            Mesh bushMesh = context.Mesh("M_Arbusto");
            Mesh grassMesh = context.Mesh("M_Pasto_Mata");
            Mesh splinter = context.Mesh("M_Astilla_Madera");

            var plants = new List<GameObject>();
            var trees = new List<GameObject>();
            var piles = new List<GameObject>();
            for (int i = 0; i < Ex02_PropagacionFuegoScenario.NodeCount; i++)
            {
                string key = Ex02_PropagacionFuegoScenario.KeyOf(i);
                Vector3 node = origin + Ex02_PropagacionFuegoScenario.NodeLocal(i);
                station.Anchor(key, node);
                float yaw = (i * 47) % 360;
                float variation = ((i * 13) % 7) / 6f;   // 0..1 fijo por nodo

                GameObject plant;
                switch (Ex02_PropagacionFuegoScenario.KindOf(i))
                {
                    case Ex02_PropagacionFuegoScenario.NodeKind.Tree:
                    {
                        // Conífera: submesh 0 follaje (SH-TR-01), submesh 1 tronco (SH-OP-03).
                        plant = station.Prop("Arbol_" + i.ToString("00"), treeMesh, foliage, node, new Vector3(0f, yaw, 0f),
                            Vector3.one * Mathf.Lerp(1.15f, 1.4f, variation));
                        plant.GetComponent<MeshRenderer>().sharedMaterials = new[] { foliage, trunk };
                        trees.Add(plant);
                        if (parts.Embers != null)
                        {
                            piles.Add(EmberPile(station, splinter, parts.Embers, key, node, yaw));
                        }

                        break;
                    }

                    case Ex02_PropagacionFuegoScenario.NodeKind.Bush:
                        plant = station.Prop("Arbusto_" + i.ToString("00"), bushMesh, bush, node, new Vector3(0f, yaw, 0f),
                            Vector3.one * Mathf.Lerp(0.95f, 1.2f, variation));
                        break;

                    default:
                        plant = GrassPatch(station, grassMesh, grass, i, node, yaw);
                        break;
                }

                foreach (MeshRenderer renderer in plant.GetComponentsInChildren<MeshRenderer>(true))
                {
                    renderer.shadowCastingMode = ShadowCastingMode.On;
                }

                station.Entity(plant, key);
                plants.Add(plant);
            }

            // Vistas: la propia y las de los atómicos (por prefab; las dirigidas reciben sus objetivos).
            int composed = 0;
            station.ViewPrefab(viewPrefab, Vector3.zero);
            composed += Targeted(station, log, parts.VegetationView, plants, "SH-TR-01");
            composed += Targeted(station, log, parts.CharringView, trees, "SH-OP-03");
            composed += Targeted(station, log, parts.EmbersView, piles, "SH-EL-02");
            composed += Positional(station, parts.FlamesView);
            composed += Positional(station, parts.FireSparksView);
            composed += Positional(station, parts.HazeView);
            composed += Positional(station, parts.AtmosphereView);
            return composed;
        }

        /// <summary>Mata de pasto: tres matas juntas bajo un padre (la entidad es el padre; las vistas toman sus hijos).</summary>
        private static GameObject GrassPatch(StationBuilder station, Mesh mesh, Material material, int index, Vector3 node, float yaw)
        {
            var root = new GameObject("Pasto_" + index.ToString("00"));
            root.transform.SetParent(station.Props, false);
            root.transform.localPosition = node;
            root.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            Vector3[] offsets = { new Vector3(-0.3f, 0f, -0.1f), new Vector3(0.28f, 0f, -0.18f), new Vector3(0.02f, 0f, 0.3f) };
            for (int k = 0; k < offsets.Length; k++)
            {
                station.Prop("Mata_" + k, mesh, material, offsets[k], new Vector3(0f, 110f * k, 0f), Vector3.one * (1.1f + 0.15f * k), root.transform);
            }

            return root;
        }

        /// <summary>Tres astillas al pie del árbol con el material de SH-EL-02: quedan al rojo cuando el árbol se consume.</summary>
        private static GameObject EmberPile(StationBuilder station, Mesh splinter, Material embers, string key, Vector3 node, float yaw)
        {
            var root = new GameObject("Brasas_" + key);
            root.transform.SetParent(station.Props, false);
            root.transform.localPosition = node;
            root.transform.localRotation = Quaternion.Euler(0f, yaw + 30f, 0f);
            for (int k = 0; k < 3; k++)
            {
                float angle = k * 120f;
                Vector3 offset = Quaternion.Euler(0f, angle, 0f) * new Vector3(0.42f, 0.03f, 0f);
                station.Prop("Astilla_" + k, splinter, embers, offset, new Vector3(0f, angle + 80f, 8f), new Vector3(2.4f, 2.4f, 2.4f), root.transform);
            }

            station.Entity(root, key);   // misma Key que el árbol: el MockWorld les da el mismo Id
            return root;
        }

        private static int Targeted(StationBuilder station, ILog log, GameObject prefab, List<GameObject> targets, string code)
        {
            if (prefab == null)
            {
                return 0;
            }

            GameObject view = station.ViewPrefab(prefab, Vector3.zero);
            for (int i = 0; i < targets.Count; i++)
            {
                if (station.AddTargets(view, targets[i]) == 0)
                {
                    log.Warn("EX-02: el prefab de vista de " + code + " no tiene vistas dirigidas.");
                    break;
                }
            }

            return 1;
        }

        private static int Positional(StationBuilder station, GameObject prefab)
        {
            if (prefab == null)
            {
                return 0;
            }

            station.ViewPrefab(prefab, Vector3.zero);
            return 1;
        }

        // ------------------------------------------------------------------ arco Shuriken

        /// <summary>
        /// Prefab del arco: raíz con <see cref="SparkArcView"/> y un hijo "Chispas" con un ParticleSystem en espacio de
        /// mundo, sin emisión ni forma (las chispas las emite la vista), sin playOnAwake (lo simula la vista con el reloj
        /// del ámbito), con gravedad, color y tamaño por vida, estela por partícula y streams Position, Color, UV y
        /// AgePercent (lo que lee <c>PS_Fuego</c>).
        /// </summary>
        private static GameObject BuildArc(Ex02_PropagacionFuegoViewConfig config, Material spark, Material trail)
        {
            var root = new GameObject("Ex02_PropagacionFuego_Arco");
            SparkArcView view = root.AddComponent<SparkArcView>();

            var go = new GameObject("Chispas");
            go.transform.SetParent(root.transform, false);
            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ps.useAutoRandomSeed = false;
            ps.randomSeed = 25u;

            ParticleSystem.MainModule main = ps.main;
            main.playOnAwake = false;
            main.loop = true;
            main.duration = 1f;
            main.startColor = new ParticleSystem.MinMaxGradient(Color.white);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0f);
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.6f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.12f);
            main.gravityModifier = new ParticleSystem.MinMaxCurve(0.55f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            main.maxParticles = 160;

            ParticleSystem.EmissionModule emission = ps.emission;
            emission.enabled = false;
            emission.rateOverTime = new ParticleSystem.MinMaxCurve(0f);
            ParticleSystem.ShapeModule shape = ps.shape;
            shape.enabled = false;

            ParticleSystem.ColorOverLifetimeModule color = ps.colorOverLifetime;
            color.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(
                new[]
                {
                    new GradientColorKey(new Color(1f, 0.95f, 0.75f), 0f),
                    new GradientColorKey(new Color(1f, 0.55f, 0.15f), 0.45f),
                    new GradientColorKey(new Color(0.75f, 0.2f, 0.05f), 1f),
                },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.6f), new GradientAlphaKey(0f, 1f) });
            color.color = new ParticleSystem.MinMaxGradient(gradient);

            ParticleSystem.SizeOverLifetimeModule size = ps.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 0.25f)));

            ParticleSystem.TrailModule trails = ps.trails;
            trails.enabled = true;
            trails.mode = ParticleSystemTrailMode.PerParticle;
            trails.ratio = 0.5f;
            trails.lifetime = new ParticleSystem.MinMaxCurve(0.2f);
            trails.minVertexDistance = 0.04f;
            trails.dieWithParticles = true;
            trails.inheritParticleColor = true;
            trails.textureMode = ParticleSystemTrailTextureMode.Stretch;
            trails.widthOverTrail = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));

            ParticleSystemRenderer renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Stretch;
            renderer.velocityScale = 0.05f;
            renderer.lengthScale = 1.4f;
            renderer.sharedMaterial = spark;
            renderer.trailMaterial = trail;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.SetActiveVertexStreams(new List<ParticleSystemVertexStream>
            {
                ParticleSystemVertexStream.Position,
                ParticleSystemVertexStream.Color,
                ParticleSystemVertexStream.UV,
                ParticleSystemVertexStream.AgePercent,
            });

            view.Configure(config, ps);
            return root;
        }

        /// <summary>Assets de los atómicos compuestos (null = no está, se saltea).</summary>
        private sealed class Parts
        {
            public Material Foliage;
            public Material TreeTrunk;
            public Material FallbackTrunk;
            public Material Bush;
            public Material Grass;
            public Material Embers;
            public GameObject VegetationView;
            public GameObject CharringView;
            public GameObject EmbersView;
            public GameObject FlamesView;
            public GameObject FireSparksView;
            public GameObject HazeView;
            public GameObject AtmosphereView;
        }
    }
}
