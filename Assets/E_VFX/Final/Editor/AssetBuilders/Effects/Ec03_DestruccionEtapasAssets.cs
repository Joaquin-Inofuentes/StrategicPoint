// VFXFinal · A4 · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Showcase;
using DaVinci.VFXFinal.Model;
using DaVinci.VFXFinal.Showcase.Scenarios;
using DaVinci.VFXFinal.View;
using DaVinci.VFXFinal.View.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// EC-03 · assets (orden 200, después de los atómicos): config, instalador (150), copia del Destructible con
    /// PublishOnEveryHit, escenario, prefab de vista reutilizable y la estación en la arena: el muro prefracturado de la forja
    /// (24 piezas hijas, datos del JSON <c>Meshes/M_Muro_Prefracturado_Piezas.json</c>) con el material de SH-OP-01, una
    /// columna de madera con el de SH-OP-03, una ventana con el de SH-TR-02 y una pila de escombros calientes (SH-EL-02)
    /// oculta hasta el quemado. Reutiliza por ruta los prefabs de vista y los instaladores de los atómicos (sin depender
    /// de sus clases) y les agrega objetivos con <see cref="StationBuilder.AddTargets"/>.
    /// </summary>
    public sealed class Ec03_DestruccionEtapasAssets : IEffectAssetBuilder
    {
        public const string ConfigPath = "Data/ViewConfigs/Ec03_DestruccionEtapasViewConfig.asset";
        public const string ShakeConfigPath = "Data/ViewConfigs/Ec03_DestruccionEtapas_Sacudida.asset";
        public const string InstallerPath = "Data/Installers/Effects/Ec03_DestruccionEtapasInstaller.asset";
        public const string DestructiblePath = "Data/Installers/Effects/Ec03_DestruccionEtapas_Destructible.asset";
        public const string ScenarioPath = "Data/Scenarios/Ec03_DestruccionEtapasScenario.asset";
        public const string ViewPrefabPath = "Prefabs/Views/Ec03_DestruccionEtapasView.prefab";
        public const string EmberMaterialPath = "Materials/EC-03_Brasas.mat";
        public const string WallDataPath = "Meshes/M_Muro_Prefracturado_Piezas.json";

        // Rutas de los atómicos que compone (convención del brief: no se depende de sus clases).
        public const string WallMaterialPath = "Materials/SH-OP-01_Degradacion.mat";
        public const string ColumnMaterialPath = "Materials/SH-OP-03_Cajon.mat";
        public const string GlassMaterialPath = "Materials/SH-TR-02_VidrioRoto.mat";
        public const string EmberGraphPath = "Shaders/SH-EL-02_Brasas.shadergraph";
        public const string DegradationViewPath = "Prefabs/Views/ShOp01_DegradacionView.prefab";
        public const string CharringViewPath = "Prefabs/Views/ShOp03_CarbonizacionView.prefab";
        public const string GlassViewPath = "Prefabs/Views/ShTr02_VidrioRotoView.prefab";
        public const string DebrisViewPath = "Prefabs/Views/Ps02_EscombrosView.prefab";
        public const string EmberViewPath = "Prefabs/Views/ShEl02_BrasasView.prefab";
        public const string DegradationInstallerPath = "Data/Installers/Effects/ShOp01_DegradacionInstaller.asset";
        public const string CharringInstallerPath = "Data/Installers/Effects/ShOp03_CarbonizacionInstaller.asset";
        public const string GlassInstallerPath = "Data/Installers/Effects/ShTr02_VidrioRotoInstaller.asset";
        public const string DebrisInstallerPath = "Data/Installers/Effects/Ps02_EscombrosInstaller.asset";
        public const string EmberInstallerPath = "Data/Installers/Effects/ShEl02_BrasasInstaller.asset";

        /// <summary>Centro de la base del muro (local de la estación; la arena tiene piso 0).</summary>
        public static readonly Vector3 WallBase = new Vector3(-1.2f, 0f, 0.6f);

        /// <summary>Centro de la base de la columna.</summary>
        public static readonly Vector3 ColumnBase = new Vector3(1.5f, 0f, 0.6f);

        /// <summary>Centro del paño de la ventana.</summary>
        public static readonly Vector3 WindowCenter = new Vector3(3.3f, 1.5f, 0.6f);

        public const float WindowScale = 0.5f;
        public const float ColumnWidth = 0.4f;
        public const float ColumnHeight = 3.2f;

        public string EffectCode => "EC-03";

        public int Order => 200;

        public void Build(IAssetBuildContext context)
        {
            // 1 · Config, sacudida, instalador, copia del Destructible y escenario.
            Ec03_DestruccionEtapasViewConfig config = context.Data<Ec03_DestruccionEtapasViewConfig>(ConfigPath, c =>
            {
                c.Bounce = 0.25f;
                c.RubbleLingerSeconds = 2.5f;
            });
            CameraShakeConfig shake = context.Data<CameraShakeConfig>(ShakeConfigPath, c => c.Settings = CameraShakeSettings.CreateDefault());
            Ec03_DestruccionEtapasInstaller installer = context.Data<Ec03_DestruccionEtapasInstaller>(InstallerPath, i =>
            {
                i.Settings = Controller.Effects.Ec03_DestruccionEtapasControllerSettings.CreateDefault();
            });
            // PublishOnEveryHit: cada bala deja marca en el muro (SH-OP-01), escombros chicos (PS-02) y agrieta la ventana
            // aunque no cambie la etapa (SH-TR-02). La etapa de EC-03 igual sólo sube con DestructibleStageChanged reales.
            DestructibleModelInstaller destructible = context.Data<DestructibleModelInstaller>(DestructiblePath, i =>
            {
                DestructibleSettings settings = DestructibleSettings.CreateDefault();
                settings.PublishOnEveryHit = true;
                i.SettingsAsset = null;
                i.Settings = settings;
            });
            Ec03_DestruccionEtapasScenarioAsset scenario = context.Data<Ec03_DestruccionEtapasScenarioAsset>(ScenarioPath, null);

            // 2 · Prefab de vista reutilizable (sin objetivos).
            context.Prefab(ViewPrefabPath, () =>
            {
                var root = new GameObject("Ec03_DestruccionEtapasView");
                root.AddComponent<Ec03_DestruccionEtapasView>().Configure(config);
                return root;
            });

            // 3 · Lo que viene de los atómicos (por ruta).
            Material wallMaterial = context.Load<Material>(WallMaterialPath);
            Material columnMaterial = context.Load<Material>(ColumnMaterialPath);
            Material glassMaterial = context.Load<Material>(GlassMaterialPath);
            Material emberMaterial = EmberMaterial(context);
            WallData wallData = LoadWallData(context);

            var installers = new List<InstallerAsset>
            {
                destructible,
                context.ModelInstaller<CombustionModelInstaller>(),
                context.Load<EffectInstallerAsset>(DegradationInstallerPath),
                context.Load<EffectInstallerAsset>(CharringInstallerPath),
                context.Load<EffectInstallerAsset>(GlassInstallerPath),
                context.Load<EffectInstallerAsset>(DebrisInstallerPath),
            };
            EffectInstallerAsset emberInstaller = TryLoad<EffectInstallerAsset>(context, EmberInstallerPath);
            if (emberInstaller != null)
            {
                installers.Add(emberInstaller);
            }

            installers.Add(installer);

            // 4 · Estación.
            StationBuilder station = context.Station(EffectCode);
            try
            {
                Built built = BuildProps(context, station, wallData, wallMaterial, columnMaterial, glassMaterial, emberMaterial);
                BuildViews(context, station, built, config, shake);
                station.Installers(installers.ToArray());
                station.Scenario(scenario);
                station.Ground(SurfaceKind.Concrete, station.FloorHeight);
                station.Save();
            }
            catch
            {
                station.Discard();
                throw;
            }

            context.Log.Info("EC-03: estación lista (muro de " + wallData.pieces.Length + " piezas, columna, ventana, restos"
                + (emberInstaller != null ? ", SH-EL-02" : ", SIN SH-EL-02") + ").");
        }

        // ------------------------------------------------------------------ utilería

        private static Built BuildProps(IAssetBuildContext context, StationBuilder station, WallData data, Material wallMaterial,
            Material columnMaterial, Material glassMaterial, Material emberMaterial)
        {
            float floor = station.FloorHeight;
            Vector3 origin = station.ContentOrigin + new Vector3(0f, floor, 0f);
            var built = new Built();

            // Muro: raíz con EntityLink y las piezas como hijos en sus centroides (pivote de cada malla).
            Vector3 wallBase = origin + WallBase;
            var wallRoot = new GameObject("Muro");
            wallRoot.transform.SetParent(station.Props, false);
            wallRoot.transform.localPosition = wallBase;
            float front = -data.thickness * 0.5f - 0.01f;
            for (int i = 0; i < data.pieces.Length; i++)
            {
                WallPieceDto piece = data.pieces[i];
                station.Prop(piece.name, context.Mesh(piece.name), wallMaterial, new Vector3(piece.cx, piece.cy, piece.cz),
                    Vector3.zero, Vector3.one, wallRoot.transform);
            }

            station.Entity(wallRoot, Ec03_DestruccionEtapasScenario.WallKey);
            station.Anchor(Ec03_DestruccionEtapasScenario.WallKey, wallBase + new Vector3(0f, data.height * 0.5f, 0f));
            station.Anchor(Ec03_DestruccionEtapasScenario.ProjectileAnchor, wallBase + new Vector3(0.1f, data.height * 0.45f, front));
            station.Anchor(Ec03_DestruccionEtapasScenario.FireAnchor, wallBase + new Vector3(-0.4f, 0.2f, front - 0.2f));
            // Las balas pegan sobre las piezas de la etapa 1 (las primeras del JSON): ahí se sueltan.
            for (int i = 0; i < Ec03_DestruccionEtapasScenario.BulletCount; i++)
            {
                WallPieceDto piece = data.pieces[Mathf.Min(i, data.pieces.Length - 1)];
                station.Anchor(Ec03_DestruccionEtapasScenario.ImpactAnchor(i), wallBase + new Vector3(piece.cx, piece.cy, front));
            }

            built.Wall = wallRoot;

            // Columna de madera (M_Cajon: 0,7 x 0,5 x 0,5, pivote en el centro de la base).
            Mesh box = context.Mesh("M_Cajon");
            Vector3 boxSize = box.bounds.size;
            Vector3 columnBase = origin + ColumnBase;
            GameObject column = station.Prop("Columna", box, columnMaterial, columnBase, Vector3.zero,
                new Vector3(ColumnWidth / boxSize.x, ColumnHeight / boxSize.y, ColumnWidth / boxSize.z));
            station.Entity(column, Ec03_DestruccionEtapasScenario.ColumnKey);
            station.Anchor(Ec03_DestruccionEtapasScenario.ColumnKey, columnBase + new Vector3(0f, ColumnHeight * 0.5f, 0f));
            built.Column = column;

            // Ventana: marco oscuro + paño de M_Vidrio_Esquirlas a escala (el shader trabaja en espacio objeto).
            Vector3 window = origin + WindowCenter;
            GameObject pane = station.Prop("Ventana", context.Mesh("M_Vidrio_Esquirlas"), glassMaterial, window, Vector3.zero,
                Vector3.one * WindowScale);
            pane.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            station.Entity(pane, Ec03_DestruccionEtapasScenario.WindowKey);
            station.Anchor(Ec03_DestruccionEtapasScenario.WindowKey, window);
            station.Anchor(Ec03_DestruccionEtapasScenario.WindowImpactAnchor, window + new Vector3(0.15f, 0.1f, 0f));
            BuildWindowFrame(context, station, box, window, origin.y);
            built.Pane = pane;

            // Restos calientes: pila de escombros al pie del muro, oculta hasta el quemado. Comparte la clave del muro: el
            // HeatGlowCue de SH-EL-02 (dirigido al muro) la hace brillar.
            var rubbleRoot = new GameObject("Restos");
            rubbleRoot.transform.SetParent(station.Props, false);
            rubbleRoot.transform.localPosition = wallBase + new Vector3(0f, 0f, -0.7f);
            string[] chunks = { "M_Escombro_Concreto_A", "M_Escombro_Concreto_B", "M_Escombro_Concreto_C" };
            var rubble = new List<Renderer>();
            for (int i = 0; i < 9; i++)
            {
                float u = FallingPieceMath.Hash01(2203, i, 0);
                float v = FallingPieceMath.Hash01(2203, i, 1);
                float s = 1.3f + 0.7f * FallingPieceMath.Hash01(2203, i, 2);
                var local = new Vector3(-1.6f + 3.2f * (i + 0.5f) / 9f + 0.2f * (u - 0.5f), 0.08f * s, -0.4f + 0.8f * v);
                GameObject chunk = station.Prop("Resto_" + i, context.Mesh(chunks[i % chunks.Length]), emberMaterial, local,
                    new Vector3(360f * u, 360f * v, 0f), Vector3.one * s, rubbleRoot.transform);
                Renderer renderer = chunk.GetComponent<Renderer>();
                renderer.enabled = false;
                rubble.Add(renderer);
            }

            station.Entity(rubbleRoot, Ec03_DestruccionEtapasScenario.WallKey);
            built.Rubble = rubbleRoot;
            built.RubbleRenderers = rubble.ToArray();
            return built;
        }

        private static void BuildWindowFrame(IAssetBuildContext context, StationBuilder station, Mesh box, Vector3 window, float floor)
        {
            Material frame = ShowcaseBuildUtil.Lit("MAT_EC-03_Marco", new Color(0.2f, 0.14f, 0.1f), context.Log);
            Vector3 size = box.bounds.size;
            const float bar = 0.07f;
            const float depth = 0.12f;
            float halfW = 1f * WindowScale;
            float halfH = 0.75f * WindowScale;
            float legHeight = window.y + halfH + bar - floor;
            var side = new Vector3(bar / size.x, legHeight / size.y, depth / size.z);
            var top = new Vector3((halfW * 2f + bar * 2f) / size.x, bar / size.y, depth / size.z);
            station.Prop("Marco_Izquierdo", box, frame, new Vector3(window.x - halfW - bar * 0.5f, floor, window.z), Vector3.zero, side);
            station.Prop("Marco_Derecho", box, frame, new Vector3(window.x + halfW + bar * 0.5f, floor, window.z), Vector3.zero, side);
            station.Prop("Marco_Superior", box, frame, new Vector3(window.x, window.y + halfH, window.z), Vector3.zero, top);
            station.Prop("Marco_Inferior", box, frame, new Vector3(window.x, window.y - halfH - bar, window.z), Vector3.zero, top);
        }

        // ------------------------------------------------------------------ vistas

        private static void BuildViews(IAssetBuildContext context, StationBuilder station, Built built,
            Ec03_DestruccionEtapasViewConfig config, CameraShakeConfig shake)
        {
            Vector3 floorPoint = station.ContentOrigin + new Vector3(0f, station.FloorHeight, 0f);

            // Atómicos reutilizados por prefab (vistas dirigidas: se les agregan los objetivos de esta estación).
            Target(context, station, context.Load<GameObject>(DegradationViewPath), built.Wall, "SH-OP-01");
            Target(context, station, context.Load<GameObject>(CharringViewPath), built.Column, "SH-OP-03");
            Target(context, station, context.Load<GameObject>(GlassViewPath), built.Pane, "SH-TR-02");
            station.ViewPrefab(context.Load<GameObject>(DebrisViewPath), floorPoint);   // posicional: su Y es el piso
            GameObject emberView = TryLoad<GameObject>(context, EmberViewPath);
            if (emberView != null)
            {
                Target(context, station, emberView, built.Rubble, "SH-EL-02");
            }

            // Vista propia: piezas del muro y restos.
            Ec03_DestruccionEtapasView view = station.View<Ec03_DestruccionEtapasView>("Destruccion", floorPoint);
            view.Configure(config);
            view.ClearTargets();
            view.AddTarget(built.Wall);
            view.SetRubble(built.RubbleRenderers);

            // Sacudida de cámara del colapso.
            station.View<CameraShakeView>("Sacudida", Vector3.zero).SetConfig(shake);
        }

        private static void Target(IAssetBuildContext context, StationBuilder station, GameObject prefab, GameObject target, string code)
        {
            GameObject instance = station.ViewPrefab(prefab, Vector3.zero);
            if (station.AddTargets(instance, target) == 0)
            {
                context.Log.Warn("EC-03: el prefab de vista de " + code + " no tiene vistas dirigidas (ITargetedView).");
            }
        }

        // ------------------------------------------------------------------ apoyo

        /// <summary>Material propio con el shader de SH-EL-02; sin ese grafo, un Lit oscuro (y aviso).</summary>
        private static Material EmberMaterial(IAssetBuildContext context)
        {
            try
            {
                return context.Material(EmberMaterialPath, EmberGraphPath, m =>
                {
                    if (m.HasProperty("_Calor"))
                    {
                        m.SetFloat("_Calor", 0f);
                    }
                });
            }
            catch (Exception exception)
            {
                context.Log.Warn("EC-03: sin " + EmberGraphPath + " (SH-EL-02 sin integrar): los restos usan un Lit oscuro. " + exception.Message);
                return ShowcaseBuildUtil.Lit("MAT_EC-03_Restos", new Color(0.18f, 0.17f, 0.16f), context.Log);
            }
        }

        private static T TryLoad<T>(IAssetBuildContext context, string path) where T : UnityEngine.Object
        {
            try
            {
                return context.Load<T>(path);
            }
            catch (InvalidOperationException)
            {
                context.Log.Warn("EC-03: no está " + path + " (SH-EL-02 sin integrar); la estación sigue sin esa parte.");
                return null;
            }
        }

        private static WallData LoadWallData(IAssetBuildContext context)
        {
            TextAsset text = context.Load<TextAsset>(WallDataPath);
            WallData data = JsonUtility.FromJson<WallData>(text.text);
            if (data == null || data.pieces == null || data.pieces.Length == 0)
            {
                throw new InvalidOperationException("EC-03: " + WallDataPath + " no tiene piezas.");
            }

            return data;
        }

        private sealed class Built
        {
            public GameObject Wall;
            public GameObject Column;
            public GameObject Pane;
            public GameObject Rubble;
            public Renderer[] RubbleRenderers = new Renderer[0];
        }

        /// <summary>Formato de <c>M_Muro_Prefracturado_Piezas.json</c> (forja WP-16c).</summary>
        [Serializable]
        public sealed class WallData
        {
            public float width;
            public float height;
            public float thickness;
            public WallPieceDto[] pieces;
        }

        [Serializable]
        public sealed class WallPieceDto
        {
            public string name;
            public int index;
            public int stage;
            public float cx;
            public float cy;
            public float cz;
            public float sx;
            public float sy;
            public float area;
            public int vertexCount;
        }
    }
}
