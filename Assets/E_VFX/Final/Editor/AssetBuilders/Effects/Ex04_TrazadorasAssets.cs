// VFXFinal · A9 · contrato v1
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Config.View;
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
    /// EX-04 · Assets: material de la trazadora, config de la vista, instalador (+ copia del instalador de Ballistics
    /// en Hitscan con TracerEvery = 1), escenario, prefab del trazo (instancia de pool), prefab de la vista y la
    /// estación (tarima con un carril de tiro en diagonal: el arma a la izquierda adelante y la placa a la derecha al
    /// fondo, para que los trazos crucen el cuadro de lado a lado).
    /// </summary>
    public sealed class Ex04_TrazadorasAssets : IEffectAssetBuilder
    {
        public const string MaterialPath = "Materials/EX-04_Trazadora.mat";
        public const string ConfigPath = "Data/ViewConfigs/Ex04_TrazadorasViewConfig.asset";
        public const string InstallerPath = "Data/Installers/Effects/Ex04_TrazadorasInstaller.asset";
        public const string BallisticsPath = "Data/Installers/Effects/Ex04_Trazadoras_Ballistics.asset";
        public const string ScenarioPath = "Data/Scenarios/Ex04_TrazadorasScenario.asset";
        public const string StreakPrefabPath = "Prefabs/Views/Ex04_Trazadoras_Trazo.prefab";
        public const string ViewPrefabPath = "Prefabs/Views/Ex04_TrazadorasView.prefab";

        /// <summary>Boca del arma (local de la estación; la tarima tiene el tope en 0,3).</summary>
        public static readonly Vector3 MuzzleLocal = new Vector3(-2.55f, 1.45f, -2.2f);

        /// <summary>Centro de la esfera de la placa en el MockWorld (local).</summary>
        public static readonly Vector3 PlateCenterLocal = new Vector3(2.6f, 1.35f, 2.2f);

        public string EffectCode => "EX-04";

        public int Order => 100;

        public void Build(IAssetBuildContext context)
        {
            ILog log = context.Log;

            // 1 · Material del trazo (el shader sale del grafo del paso 03).
            Material tracer = context.Material(MaterialPath, Ex04_TrazadorasGraphs.GraphPath, m =>
            {
                // INT-3: sin bloom ni tonemapping, el HDR (4; 1,5; 0,3) se recortaba a amarillo-blanco pálido. Colores en
                // rango para que la cola se lea naranja-rojo y la cabeza blanco cálido; halo más presente.
                m.SetColor("_ColorTrazadora", new Color(1f, 0.32f, 0.04f, 1f));
                m.SetColor("_ColorCabeza", new Color(1.2f, 0.95f, 0.6f, 1f));
                m.SetFloat("_AnchoNucleo", 0.35f);
                m.SetFloat("_BrilloHalo", 0.6f);
                m.SetFloat("_CaidaCola", 2.5f);
                m.SetFloat("_VelocidadParpadeo", 25f);
                m.SetFloat("_LargoCabeza", 0.3f);
                m.SetFloat("_Largo", 1f);
                m.SetFloat("_Intensidad", 1f);
                m.SetFloat("_Semilla", 0f);
            });

            // 2 · Config de la vista. La ficha propone MaxLength 6 m pensando en balas reales; en la cámara lenta del
            // showcase (32 m/s) un trazo de 6 m se lee como un rayo continuo: 2,5 m deja ver cada bala por separado.
            Ex04_TrazadorasViewConfig config = context.Data<Ex04_TrazadorasViewConfig>(ConfigPath, c =>
            {
                c.Pool = new PoolSettings(16, 32, OverflowPolicy.DropNew, 4f);
                c.MaxLength = 3.2f;
                c.TailRetractSeconds = 0.05f;
                c.WidthScale = 3.5f;   // INT-3: 1,5 -> 3,5, a 7 m el trazo era un hilo
                c.MinVisibleLength = 0.05f;
                c.MinScaleLength = 0.01f;
                c.SeedRange = 100f;
            });

            // 3 · Instaladores: el del efecto y una copia de Ballistics para esta estación (Hitscan, una trazadora por
            // disparo, alcance corto para que un disparo errado no dibuje 200 m de trazo).
            Ex04_TrazadorasInstaller installer = context.Data<Ex04_TrazadorasInstaller>(InstallerPath, i =>
            {
                i.Settings = DaVinci.VFXFinal.Controller.Effects.Ex04_TrazadorasControllerSettings.CreateDefault();
            });
            BallisticsModelInstaller ballistics = context.Data<BallisticsModelInstaller>(BallisticsPath, i =>
            {
                BallisticsSettings settings = BallisticsSettings.CreateDefault();
                settings.Mode = BallisticsMode.Hitscan;
                settings.TracerEvery = 1;
                settings.MaxDistance = 30f;
                i.SettingsAsset = null;
                i.Settings = settings;
            });

            // 4 · Escenario.
            Ex04_TrazadorasScenarioAsset scenario = context.Data<Ex04_TrazadorasScenarioAsset>(ScenarioPath, null);

            // 5 · Prefabs: el trazo (pool) y la vista reutilizable.
            Mesh tracerMesh = context.Mesh("M_Trazadora");
            GameObject streakAsset = context.Prefab(StreakPrefabPath, () =>
            {
                var root = new GameObject("Ex04_Trazadoras_Trazo");
                root.AddComponent<MeshFilter>().sharedMesh = tracerMesh;
                var renderer = root.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = tracer;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                renderer.lightProbeUsage = LightProbeUsage.Off;
                renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
                root.AddComponent<TracerStreakView>().Configure(renderer);
                return root;
            });
            TracerStreakView streakPrefab = streakAsset.GetComponent<TracerStreakView>();

            context.Prefab(ViewPrefabPath, () =>
            {
                var root = new GameObject("Ex04_TrazadorasView");
                root.AddComponent<Ex04_TrazadorasView>().Configure(config, streakPrefab);
                return root;
            });

            // 6 · Estación.
            StationBuilder b = context.Station(EffectCode);
            try
            {
                BuildStation(context, b, config, streakPrefab, installer, ballistics, scenario, log);
            }
            catch
            {
                b.Discard();
                throw;
            }
        }

        private static void BuildStation(IAssetBuildContext context, StationBuilder b, Ex04_TrazadorasViewConfig config,
            TracerStreakView streakPrefab, Ex04_TrazadorasInstaller installer, BallisticsModelInstaller ballistics,
            Ex04_TrazadorasScenarioAsset scenario, ILog log)
        {
            float floor = b.FloorHeight;
            Vector3 muzzle = b.ContentOrigin + MuzzleLocal;
            Vector3 plate = b.ContentOrigin + PlateCenterLocal;
            Vector3 lane = plate - muzzle;
            Vector3 laneDir = lane.normalized;
            Vector3 laneFlat = new Vector3(lane.x, 0f, lane.z).normalized;
            Vector3 laneEuler = Quaternion.LookRotation(laneDir, Vector3.up).eulerAngles;
            Vector3 flatEuler = Quaternion.LookRotation(laneFlat, Vector3.up).eulerAngles;

            b.Anchor(Ex04_TrazadorasScenario.MuzzleAnchor, muzzle);
            b.Anchor(Ex04_TrazadorasScenario.PlateAnchor, plate);

            Material dark = ShowcaseBuildUtil.Lit("MAT_EX04_Arma", new Color(0.09f, 0.09f, 0.1f), log);
            Material steel = ShowcaseBuildUtil.Lit("MAT_EX04_Placa", new Color(0.36f, 0.37f, 0.38f), log);
            Material asphalt = ShowcaseBuildUtil.Lit("MAT_EX04_Carril", new Color(0.17f, 0.17f, 0.18f), log);
            Material sand = ShowcaseBuildUtil.Lit("MAT_EX04_Sacos", new Color(0.52f, 0.46f, 0.34f), log);
            Mesh crate = context.Mesh("M_Cajon");          // 0,7 x 0,5 x 0,5, pivote en el centro de la base
            Mesh plaque = context.Mesh("M_Placa");         // 1,6 x 1,0 x 0,05, frente a -Z
            Mesh sack = context.Mesh("M_Saco_Arena");      // 0,6 x 0,155 x 0,34, pivote en el centro de la base

            // Carril: una franja oscura sobre la tarima, del arma a la placa.
            Vector3 laneMid = new Vector3((muzzle.x + plate.x) * 0.5f, floor, (muzzle.z + plate.z) * 0.5f);
            float laneLength = new Vector3(lane.x, 0f, lane.z).magnitude;
            b.Prop("Carril", crate, asphalt, laneMid, flatEuler, new Vector3(0.7f / 0.7f, 0.01f / 0.5f, laneLength / 0.5f));

            // Puesto de tiro: poste, arma (la boca queda en el ancla) y una pared baja de sacos adelante.
            Vector3 postBase = new Vector3(muzzle.x - laneFlat.x * 0.35f, floor, muzzle.z - laneFlat.z * 0.35f);
            float postHeight = muzzle.y - 0.08f - floor;
            b.Prop("Poste Arma", crate, dark, postBase, flatEuler, new Vector3(0.06f / 0.7f, postHeight / 0.5f, 0.06f / 0.5f));
            Vector3 gunBase = muzzle - laneDir * 0.35f - Vector3.up * 0.06f;
            b.Prop("Arma", crate, dark, gunBase, laneEuler, new Vector3(0.11f / 0.7f, 0.12f / 0.5f, 0.7f / 0.5f));
            for (int i = 0; i < 3; i++)
            {
                Vector3 offset = Quaternion.Euler(0f, flatEuler.y, 0f) * new Vector3((i - 1) * 0.62f, 0f, 0.45f);
                b.Prop("Saco Puesto " + i, sack, sand, postBase + offset, flatEuler, Vector3.one);
                if (i < 2)
                {
                    Vector3 upper = Quaternion.Euler(0f, flatEuler.y, 0f) * new Vector3((i - 0.5f) * 0.62f, 0.155f, 0.45f);
                    b.Prop("Saco Puesto Alto " + i, sack, sand, postBase + upper, flatEuler, Vector3.one);
                }
            }

            // Placa: su cara frontal mira al arma; los impactos (borde de la esfera de radio 0,6) quedan dentro de su
            // espesor, así ningún trazo asoma detrás de la placa.
            Vector3 plateFace = plate - laneDir * 0.6f;
            b.Prop("Placa", plaque, steel, plateFace, laneEuler, new Vector3(0.55f, 0.8f, 1f));
            float standHeight = plateFace.y - 0.4f - floor;
            b.Prop("Pie Placa", crate, dark, new Vector3(plateFace.x, floor, plateFace.z), flatEuler,
                new Vector3(0.08f / 0.7f, standHeight / 0.5f, 0.08f / 0.5f));

            // Parapeto de sacos detrás de la placa.
            Vector3 berm = new Vector3(plate.x + laneFlat.x * 0.3f, floor, plate.z + laneFlat.z * 0.3f);
            for (int row = 0; row < 4; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    float shift = (row % 2 == 0 ? 0f : 0.31f) + (col - 1) * 0.62f;
                    Vector3 offset = Quaternion.Euler(0f, flatEuler.y, 0f) * new Vector3(shift, row * 0.155f, 0f);
                    b.Prop("Saco Parapeto " + row + "_" + col, sack, sand, berm + offset, flatEuler, Vector3.one);
                }
            }

            Ex04_TrazadorasView view = b.View<Ex04_TrazadorasView>("Trazadoras", Vector3.zero);
            view.Configure(config, streakPrefab);

            b.Installers(ballistics, installer);
            b.Scenario(scenario);
            b.Ground(SurfaceKind.Concrete, floor);
            b.Save();
            log.Info("EX-04: estación lista (carril de " + lane.magnitude.ToString("0.0") + " m).");
        }
    }
}
