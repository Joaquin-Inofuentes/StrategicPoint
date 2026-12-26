// VFXFinal · A3 · contrato v1 · ola 5 (W5_H2): fuerza 0,03, 24 franjas, cámara más cerca, cola Transparent-1
using System;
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
    /// SH-EL-04 · assets: material de refracción, config, instalador, copia del GrenadeModel (incendiaria de radio 0,7 y
    /// 4,5 s), escenario, prefab del cuadro (M_Quad + BillboardY + HeatHazeQuadView), prefab de vista reutilizable y
    /// estación (bidón cortado con fuego delante de un fondo a franjas de alto contraste). Si SH-TR-03 ya se generó, la
    /// estación suma sus llamas (prefab de vista + instalador) para que el fuego se vea; si no, sólo la distorsión.
    /// Order 110: corre después de los atómicos de orden 100 (SH-TR-03 incluido).
    /// </summary>
    public sealed class ShEl04_DistorsionCalorAssets : IEffectAssetBuilder
    {
        public const string MaterialPath = "Materials/SH-EL-04_DistorsionCalor.mat";
        public const string ConfigPath = "Data/ViewConfigs/ShEl04_DistorsionCalorViewConfig.asset";
        public const string InstallerPath = "Data/Installers/Effects/ShEl04_DistorsionCalorInstaller.asset";
        public const string GrenadePath = "Data/Installers/Effects/ShEl04_DistorsionCalor_Grenade.asset";
        public const string ScenarioPath = "Data/Scenarios/ShEl04_DistorsionCalorScenario.asset";
        public const string QuadPrefabPath = "Prefabs/Views/ShEl04_DistorsionCalor_Cuadro.prefab";
        public const string ViewPrefabPath = "Prefabs/Views/ShEl04_DistorsionCalorView.prefab";

        /// <summary>Radio del área de fuego del bidón.</summary>
        public const float FireRadius = 0.7f;

        /// <summary>Duración del área (ficha: de 0,5 a 5,0 s).</summary>
        public const float FireSeconds = 4.5f;

        /// <summary>Franjas del tablero de fondo (ola 5: 24 de 13,3 cm; el tablero sigue midiendo 3,2 m).</summary>
        public const int StripeCount = 24;

        /// <summary>Ancho de cada franja (m).</summary>
        public const float StripeWidth = 3.2f / StripeCount;

        /// <summary>Centro del bidón sobre el piso de la tarima.</summary>
        private static readonly Vector3 BarrelAboveFloor = new Vector3(0f, 0f, 0.2f);

        public string EffectCode => "SH-EL-04";

        public int Order => 110;

        public void Build(IAssetBuildContext context)
        {
            // 1 · Material (intensidad 0 por defecto: un cuadro recién alquilado no distorsiona hasta que la vista escribe).
            // INT-3 había subido la fuerza a 0,14 (fuera del rango 0..0,1) para pasar el 1 %: las franjas se derretían.
            // Ola 5: fuerza 0,03 y ruido 12 (temblor fino); el cambio de la captura sale de más bordes (24 franjas, cámara
            // más cerca) y de una máscara que cubre todo el tablero (Radio Mascara 0,85 en vez de la constante 0,5, que
            // dejaba la distorsión llena sólo a 0,1 del centro del cuadro).
            Material haze = context.Material(MaterialPath, ShEl04_DistorsionCalorGraphs.GraphPath, m =>
            {
                m.SetFloat("_FuerzaDistorsion", 0.03f);
                m.SetFloat("_EscalaRuido", 12f);
                m.SetFloat("_VelocidadAscenso", 1.2f);
                m.SetFloat("_SuavidadBorde", 0.45f);
                m.SetFloat("_RadioMascara", 0.85f);
                // La fuerza vale tal cual para un cuadro a 3,5 m; a 5,2 m (esta estación) el corrimiento es 0,67 de la
                // fuerza (~6 px de media a 1080p) y en los complejos, más lejos, menos: el temblor mide lo mismo en el mundo.
                m.SetFloat("_DistanciaReferencia", 3.5f);
                m.SetFloat("_Intensidad", 0f);
                // Cola Transparent-1: el cuadro se dibuja ANTES que las llamas y el humo (cola 3000). Ordenado por distancia,
                // el cuadro quedaba más cerca de la cámara que las llamas del bidón y las tapaba con la escena opaca (que no
                // las tiene): por eso el fuego se veía cortado a la altura de la boca. El Scene Color no cambia (es la
                // Opaque Texture, tomada antes de los transparentes).
                // INT-5: la cola explícita sola no alcanza. URP valida los materiales de Shader Graph con _QueueControl en
                // Auto y les recalcula la cola (la de la superficie + _QueueOffset, BaseShaderGUI): en la primera corrida
                // volvió a 3000 y las llamas seguían cortadas. Con _QueueOffset -1 la cola automática también es 2999.
                m.SetFloat("_QueueOffset", -1f);
                m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent - 1;
            });

            // 2 · Config.
            ShEl04_DistorsionCalorViewConfig config = context.Data<ShEl04_DistorsionCalorViewConfig>(ConfigPath, c =>
            {
                c.PoolMax = 8;
                c.FadeSeconds = 0.5f;
                c.HeightOffset = 1.2f;
                c.WidthPerRadius = 4.6f;    // INT-3: el cuadro de 1,4 m tapaba una franja y media; 3,2 m cruza el tablero
                c.HeightPerRadius = 4f;
                c.MaxSize = 3.6f;           // INT-3: tope para fuentes grandes (explosión de EC-01)
            });

            // 3 · Instaladores.
            ShEl04_DistorsionCalorInstaller installer = context.Data<ShEl04_DistorsionCalorInstaller>(InstallerPath, i =>
            {
                i.Settings = Controller.Effects.ShEl04_DistorsionCalorControllerSettings.CreateDefault();
            });
            GrenadeModelInstaller grenade = context.Data<GrenadeModelInstaller>(GrenadePath, i =>
            {
                GrenadeSettings settings = GrenadeSettings.CreateDefault();
                settings.FireRadius = FireRadius;
                settings.FireSeconds = FireSeconds;
                i.SettingsAsset = null;
                i.Settings = settings;
            });
            CombustionModelInstaller combustion = context.ModelInstaller<CombustionModelInstaller>();

            // 4 · Escenario.
            ShEl04_DistorsionCalorScenarioAsset scenario = context.Data<ShEl04_DistorsionCalorScenarioAsset>(ScenarioPath, null);

            // 5 · Prefabs: cuadro del pool y vista reutilizable.
            Mesh quadMesh = context.Mesh("M_Quad");
            GameObject quadAsset = context.Prefab(QuadPrefabPath, () =>
            {
                var root = new GameObject("ShEl04_DistorsionCalor_Cuadro");
                root.AddComponent<MeshFilter>().sharedMesh = quadMesh;
                MeshRenderer renderer = root.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = haze;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                root.AddComponent<BillboardY>();
                root.AddComponent<HeatHazeQuadView>().Configure(config, renderer);
                return root;
            });
            HeatHazeQuadView quad = quadAsset != null ? quadAsset.GetComponent<HeatHazeQuadView>() : null;
            GameObject viewPrefab = context.Prefab(ViewPrefabPath, () =>
            {
                var root = new GameObject("ShEl04_DistorsionCalorView");
                root.AddComponent<ShEl04_DistorsionCalorView>().Configure(config, quad);
                return root;
            });

            // 6 · Llamas de SH-TR-03 (opcionales: el mismo agente, ya integrado).
            GameObject flamesView = TryLoad<GameObject>(context, ShTr03_LlamasAssets.ViewPrefabPath);
            ShTr03_LlamasInstaller flamesInstaller = TryLoad<ShTr03_LlamasInstaller>(context, ShTr03_LlamasAssets.InstallerPath);

            // 7 · Estación.
            StationBuilder station = context.Station(EffectCode);
            try
            {
                BuildStation(context, station, viewPrefab, flamesView);
                if (flamesView != null && flamesInstaller != null)
                {
                    station.Installers(combustion, grenade, flamesInstaller, installer);
                }
                else
                {
                    station.Installers(combustion, grenade, installer);
                }

                station.Scenario(scenario);
                station.Ground(SurfaceKind.Concrete, station.FloorHeight);
                station.Save();
            }
            catch
            {
                station.Discard();
                throw;
            }

            context.Log.Info("SH-EL-04: estación lista" + (flamesView != null ? " (con llamas de SH-TR-03)." : " (sin llamas: falta SH-TR-03)."));
        }

        private static T TryLoad<T>(IAssetBuildContext context, string path) where T : UnityEngine.Object
        {
            try
            {
                return context.Load<T>(path);
            }
            catch (Exception exception)
            {
                context.Log.Warn("SH-EL-04: no se pudo cargar " + path + " (" + exception.Message + "); la estación sigue sin ese asset.");
                return null;
            }
        }

        private static void BuildStation(IAssetBuildContext context, StationBuilder station, GameObject viewPrefab, GameObject flamesView)
        {
            float floor = station.FloorHeight;
            Vector3 barrel = station.ContentOrigin + new Vector3(0f, floor, 0f) + BarrelAboveFloor;
            station.Anchor(ShEl04_DistorsionCalorScenario.FireAnchor, barrel + new Vector3(0f, 0.05f, 0f));

            // Bidón cortado (M_Barril a media altura) y brasas oscuras alrededor.
            Material rust = ShowcaseBuildUtil.Lit("MAT_SH-EL-04_Bidon", new Color(0.36f, 0.2f, 0.12f), context.Log);
            station.Prop("Bidon", context.Mesh("M_Barril"), rust, barrel, Vector3.zero, new Vector3(1f, 0.5f, 1f));
            Material soot = ShowcaseBuildUtil.Lit("MAT_SH-EL-04_Hollin", new Color(0.12f, 0.11f, 0.1f), context.Log);
            station.Prop("Hollin", context.Mesh("M_Quad"), soot, barrel + new Vector3(0f, 0.004f, 0f), new Vector3(90f, 0f, 0f),
                new Vector3(1.8f, 1.8f, 1f));

            // Fondo a franjas verticales de alto contraste (la distorsión corre sus bordes). Ola 5: 24 franjas de 13,3 cm
            // en el mismo tablero de 3,2 m (antes 8 de 40 cm): con fuerza sutil, más bordes = más píxeles que tiemblan. Los
            // 8 colores (y sus 8 materiales) se repiten tres veces.
            Mesh quad = context.Mesh("M_Quad");
            Color[] stripes =
            {
                new Color(0.05f, 0.05f, 0.05f), new Color(0.95f, 0.95f, 0.92f), new Color(0.8f, 0.15f, 0.1f), new Color(0.95f, 0.95f, 0.92f),
                new Color(0.1f, 0.25f, 0.7f), new Color(0.95f, 0.95f, 0.92f), new Color(0.05f, 0.05f, 0.05f), new Color(0.95f, 0.8f, 0.15f),
            };
            var stripeMaterials = new Material[stripes.Length];
            for (int c = 0; c < stripes.Length; c++)
            {
                stripeMaterials[c] = ShowcaseBuildUtil.Lit("MAT_SH-EL-04_Franja" + c, stripes[c], context.Log);
            }

            for (int i = 0; i < StripeCount; i++)
            {
                float x = (i - (StripeCount - 1) * 0.5f) * StripeWidth;
                station.Prop("Franja_" + i, quad, stripeMaterials[i % stripes.Length],
                    station.ContentOrigin + new Vector3(x, floor + 1.5f, 2.2f), Vector3.zero, new Vector3(StripeWidth, 2.6f, 1f));
            }

            // Cámara más cerca que la estándar (z -7): el tablero y el fuego ocupan más cuadro y las franjas finas se leen.
            // El cuadro de bruma sigue entrando entero a lo ancho y no toca la ficha.
            station.CameraAnchor(station.ContentOrigin + new Vector3(0f, 1.6f, -5f), station.ContentOrigin + new Vector3(0f, 1.35f, 0.5f));

            // Vistas: la distorsión (no dirigida) y, si están, las llamas de SH-TR-03.
            station.ViewPrefab(viewPrefab, Vector3.zero);
            if (flamesView != null)
            {
                station.ViewPrefab(flamesView, Vector3.zero);
            }
        }
    }
}
