// VFXFinal · A8 · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Showcase;
using DaVinci.VFXFinal.Model;
using DaVinci.VFXFinal.Showcase.Scenarios;
using DaVinci.VFXFinal.View;
using DaVinci.VFXFinal.View.Effects;
using UnityEngine;
using UnityEngine.Rendering;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// Assets de EC-01 (complejo, arena): el material de la marca, la config de vista, la config de sacudida, el
    /// instalador, el escenario, los prefabs en pool (marca y proyectil), el prefab de la vista de conjunto y la estación.
    /// La estación compone los atómicos por prefab (<c>Prefabs/Views/&lt;S&gt;View.prefab</c>) y por instalador
    /// (<c>Data/Installers/Effects/&lt;S&gt;Installer.asset</c>) sin usar sus clases; a los dirigidos (SH-OP-01 muros,
    /// SH-TR-01 arbustos) les agrega los objetivos con <c>StationBuilder.AddTargets</c>. Un atómico que todavía no está
    /// integrado se saltea con un aviso (la estación se arma igual, con menos capas).
    /// </summary>
    public sealed class Ec01_BombardeoAereoAssets : IEffectAssetBuilder
    {
        public const string MarkerMaterialPath = "Materials/EC-01_MarcadorPiso.mat";
        public const string ConfigPath = "Data/ViewConfigs/Ec01_BombardeoAereoViewConfig.asset";
        public const string ShakeConfigPath = "Data/ViewConfigs/Ec01_BombardeoAereo_CameraShakeConfig.asset";
        public const string InstallerPath = "Data/Installers/Effects/Ec01_BombardeoAereoInstaller.asset";
        public const string ScenarioPath = "Data/Scenarios/Ec01_BombardeoAereoScenario.asset";
        public const string BombardmentInstallerPath = "Data/Installers/Effects/Ec01_BombardeoAereo_Bombardment.asset";
        public const string MarkerPrefabPath = "Prefabs/Views/Ec01_BombardeoAereo_Marcador.prefab";
        public const string StreakPrefabPath = "Prefabs/Views/Ec01_BombardeoAereo_Proyectil.prefab";
        public const string ViewPrefabPath = "Prefabs/Views/Ec01_BombardeoAereoView.prefab";

        /// <summary>Muros (SH-OP-01): posición local de la base, giro en Y y escala del panel de 3 x 2,2 m.</summary>
        public static readonly Vector3 LeftWallBase = new Vector3(-3f, 0f, 2.3f);
        public static readonly Vector3 RightWallBase = new Vector3(4.2f, 0f, 3f);
        public const float LeftWallYaw = 0f;
        public const float RightWallYaw = 90f;
        public const float WallScale = 0.8f;
        public const float WallHeight = 2.2f;

        /// <summary>Arbustos (SH-TR-01), posiciones locales en el orden de <c>Ec01_BombardeoAereoScenario.BushKeys</c>.</summary>
        public static readonly Vector3[] BushPositions =
        {
            new Vector3(-2.4f, 0f, -1.2f),
            new Vector3(1.6f, 0f, 0.6f),
            new Vector3(-0.8f, 0f, 4.4f),
            new Vector3(4.8f, 0f, 0.2f),
        };

        /// <summary>Punto de la interacción (bombardeo chico), local.</summary>
        public static readonly Vector3 InteractionPoint = new Vector3(1f, 0f, 0.5f);

        /// <summary>Atómicos que compone (slug); los dos primeros reciben objetivos.</summary>
        private static readonly string[] ComposedSlugs =
        {
            "ShOp01_Degradacion", "ShTr01_VegetacionViento", "Ex01_HumoBengala", "Ps01_ExplosionBombardeo",
            "Pp01_ShockExplosion", "Pp02_AtmosferaGuerra", "Ps02_Escombros", "Ex05_Crateres", "ShEl04_DistorsionCalor",
        };

        private const string WallMaterialPath = "Materials/SH-OP-01_Degradacion.mat";
        private const string BushMaterialPath = "Materials/SH-TR-01_Arbusto.mat";

        public string EffectCode => "EC-01";

        public int Order => 200;

        public void Build(IAssetBuildContext context)
        {
            // 1 · Material de la marca (el shader sale del grafo del paso 03).
            Material markerMaterial = context.Material(MarkerMaterialPath, Ec01_BombardeoAereoGraphs.MarkerPath, m =>
            {
                m.SetFloat("_Progreso", 0f);
                m.SetFloat("_Opacidad", 1f);
                m.SetColor("_ColorMarca", new Color(1f, 0.38f, 0.08f, 1f));
                m.SetFloat("_SegmentosBorde", 16f);
                m.SetFloat("_GrosorAnillo", 0.06f);
                m.SetFloat("_VelocidadPulso", 7f);
                m.SetFloat("_DistanciaFundido", 0.05f);
            });

            // 2 · Configs: vista propia y sacudida (sin atenuar por distancia: el controller ya lo hizo con el observador).
            Ec01_BombardeoAereoViewConfig config = context.Data<Ec01_BombardeoAereoViewConfig>(ConfigPath, c =>
            {
                c.MarkerPool = new PoolSettings(5, 12, OverflowPolicy.RecycleOldest, 15f);
                c.MarkerColor = new Color(1f, 0.38f, 0.08f, 1f);
                c.MarkerFadeOutSeconds = 0.3f;
                c.MarkerLift = 0.03f;
                c.StreakPool = new PoolSettings(3, 8, OverflowPolicy.RecycleOldest, 3f);
                c.StreakSeconds = 0.4f;
                c.StreakOrigin = new Vector3(-3f, 24f, 7f);
                c.StreakStretch = 3f;
            });
            CameraShakeConfig shakeConfig = context.Data<CameraShakeConfig>(ShakeConfigPath, c =>
            {
                c.Settings = new CameraShakeSettings(1f, 60f, 80f, 1f, 1f, 0.02f);
            });

            // 3 · Instalador y escenario.
            Ec01_BombardeoAereoInstaller installer = context.Data<Ec01_BombardeoAereoInstaller>(InstallerPath, i =>
            {
                i.Settings = Ec01_BombardeoAereoControllerSettings.CreateDefault();
            });
            Ec01_BombardeoAereoScenarioAsset scenario = context.Data<Ec01_BombardeoAereoScenarioAsset>(ScenarioPath, null);

            // Copia del instalador del BombardmentModel con el aviso de 2 s (misma Key: el ámbito instala uno solo).
            BombardmentModelInstaller bombardment = context.Data<BombardmentModelInstaller>(BombardmentInstallerPath, i =>
            {
                BombardmentSettings s = BombardmentSettings.CreateDefault();
                s.WhistleLeadSeconds = Ec01_BombardeoAereoScenario.WhistleLeadSeconds;
                i.Settings = s;
            });

            // 4 · Piezas en pool y vista de conjunto.
            GameObject markerAsset = context.Prefab(MarkerPrefabPath, () => BuildMarker(context, markerMaterial));
            Material shellMaterial = ShowcaseBuildUtil.Lit("MAT_EC-01_Proyectil", new Color(0.22f, 0.24f, 0.2f), context.Log);
            GameObject streakAsset = context.Prefab(StreakPrefabPath, () => BuildStreak(context, shellMaterial));
            GroundMarkerView markerPrefab = markerAsset.GetComponent<GroundMarkerView>();
            ShellStreakView streakPrefab = streakAsset.GetComponent<ShellStreakView>();
            GameObject viewAsset = context.Prefab(ViewPrefabPath, () =>
            {
                var root = new GameObject("Ec01_BombardeoAereoView");
                root.AddComponent<Ec01_BombardeoAereoView>().Configure(config, markerPrefab, streakPrefab);
                return root;
            });

            // 5 · Estación.
            BuildStation(context, viewAsset, shakeConfig, bombardment, installer, scenario);
        }

        private static GameObject BuildMarker(IAssetBuildContext context, Material material)
        {
            var root = new GameObject("Ec01_BombardeoAereo_Marcador");
            GroundMarkerView view = root.AddComponent<GroundMarkerView>();
            var quad = new GameObject("Quad");
            quad.transform.SetParent(root.transform, false);
            quad.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);   // M_Quad mira a -Z: tendido, mira hacia arriba
            quad.AddComponent<MeshFilter>().sharedMesh = context.Mesh("M_Quad");
            var renderer = quad.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            view.Configure(renderer);
            return root;
        }

        private static GameObject BuildStreak(IAssetBuildContext context, Material material)
        {
            var root = new GameObject("Ec01_BombardeoAereo_Proyectil");
            root.AddComponent<ShellStreakView>();
            var body = new GameObject("Cuerpo");
            body.transform.SetParent(root.transform, false);
            body.AddComponent<MeshFilter>().sharedMesh = context.Mesh("M_Proyectil");
            var renderer = body.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            return root;
        }

        private static void BuildStation(IAssetBuildContext context, GameObject viewAsset, CameraShakeConfig shakeConfig,
            BombardmentModelInstaller bombardment, Ec01_BombardeoAereoInstaller installer, Ec01_BombardeoAereoScenarioAsset scenario)
        {
            StationBuilder b = context.Station("EC-01");
            try
            {
                float floor = b.FloorHeight;
                Vector3 origin = b.ContentOrigin + new Vector3(0f, floor, 0f);
                Mesh panel = context.Mesh("M_Muro_Panel");
                Mesh bush = context.Mesh("M_Arbusto");
                Mesh sandbag = context.Mesh("M_Saco_Arena");
                Material wallMaterial = TryLoad<Material>(context, WallMaterialPath);
                Material bushMaterial = TryLoad<Material>(context, BushMaterialPath);

                // 5.1 · Muros destructibles (SH-OP-01): uno al lado del 3.er impacto y otro de costado junto al 4.º.
                GameObject leftWall = b.Prop(Ec01_BombardeoAereoScenario.LeftWallKey, panel, wallMaterial, origin + LeftWallBase,
                    new Vector3(0f, LeftWallYaw, 0f), Vector3.one * WallScale);
                GameObject rightWall = b.Prop(Ec01_BombardeoAereoScenario.RightWallKey, panel, wallMaterial, origin + RightWallBase,
                    new Vector3(0f, RightWallYaw, 0f), Vector3.one * WallScale);
                var walls = new[] { leftWall, rightWall };
                for (int i = 0; i < walls.Length; i++)
                {
                    b.Entity(walls[i], walls[i].name);
                    b.Anchor(walls[i].name, b.Root.transform.InverseTransformPoint(walls[i].transform.position) + Vector3.up * (WallHeight * WallScale * 0.5f));
                }

                // 5.2 · Arbustos (SH-TR-01).
                var bushes = new GameObject[BushPositions.Length];
                for (int i = 0; i < BushPositions.Length; i++)
                {
                    string key = Ec01_BombardeoAereoScenario.BushKeys[i];
                    bushes[i] = b.Prop(key, bush, bushMaterial, origin + BushPositions[i], new Vector3(0f, 37f * i, 0f), Vector3.one * 1.2f);
                    b.Entity(bushes[i], key);
                    b.Anchor(key, b.Root.transform.InverseTransformPoint(bushes[i].transform.position) + Vector3.up * 0.5f);
                }

                // 5.3 · Utilería: una trinchera de sacos al fondo (escala de guerra, no participa).
                var bags = new GameObject("Sacos").transform;
                bags.SetParent(b.Props, false);
                for (int row = 0; row < 2; row++)
                {
                    for (int i = 0; i < 6; i++)
                    {
                        float x = -1.6f + 0.62f * i + (row == 1 ? 0.31f : 0f);
                        b.Prop("Saco" + row + i, sandbag, null, origin + new Vector3(x, 0.155f * row, 5.3f), new Vector3(0f, (i % 2) * 6f - 3f, 0f), Vector3.one, bags);
                    }
                }

                b.Anchor(Ec01_BombardeoAereoScenario.InteractionAnchor, origin + InteractionPoint);

                // 5.4 · Vistas: la propia, la sacudida compartida y las de los atómicos por prefab.
                b.ViewPrefab(viewAsset, Vector3.zero);
                CameraShakeView shake = b.View<CameraShakeView>("SacudidaCamara", Vector3.zero);
                shake.SetConfig(shakeConfig);

                var installers = new List<InstallerAsset>
                {
                    bombardment,
                    context.ModelInstaller<ExplosionModelInstaller>(),
                    context.ModelInstaller<SignalSmokeModelInstaller>(),
                    context.ModelInstaller<DestructibleModelInstaller>(),
                    context.ModelInstaller<CraterModelInstaller>(),
                    context.ModelInstaller<WindModelInstaller>(),
                };

                int composed = 0;
                for (int i = 0; i < ComposedSlugs.Length; i++)
                {
                    string slug = ComposedSlugs[i];
                    GameObject prefab = TryLoad<GameObject>(context, "Prefabs/Views/" + slug + "View.prefab");
                    InstallerAsset effectInstaller = TryLoad<InstallerAsset>(context, "Data/Installers/Effects/" + slug + "Installer.asset");
                    if (prefab == null || effectInstaller == null)
                    {
                        context.Log.Warn("EC-01: falta el atómico " + slug + " (prefab de vista o instalador); la estación se arma sin esa capa.");
                        continue;
                    }

                    GameObject instance = b.ViewPrefab(prefab, Vector3.zero);
                    if (slug == "ShOp01_Degradacion")
                    {
                        AddTargets(b, instance, walls, context.Log);
                    }
                    else if (slug == "ShTr01_VegetacionViento")
                    {
                        AddTargets(b, instance, bushes, context.Log);
                    }

                    installers.Add(effectInstaller);
                    composed++;
                }

                installers.Add(installer);
                b.Installers(installers.ToArray());
                b.Scenario(scenario);
                b.Ground(SurfaceKind.Dirt, floor);
                b.Save();
                context.Log.Info("EC-01: estación lista; " + composed + " de " + ComposedSlugs.Length + " atómicos compuestos.");
            }
            catch
            {
                b.Discard();
                throw;
            }
        }

        private static void AddTargets(StationBuilder b, GameObject viewRoot, GameObject[] targets, ILog log)
        {
            // StationBuilder.AddTargets ya deja la lista como override de la instancia del prefab anidado (LECCIONES L9).
            int views = 0;
            for (int i = 0; i < targets.Length; i++)
            {
                views = b.AddTargets(viewRoot, targets[i]);
            }

            if (views == 0)
            {
                log.Warn("EC-01: " + viewRoot.name + " no tiene vistas dirigidas (ITargetedView); los objetivos no se agregaron.");
            }
        }

        /// <summary><see cref="IAssetBuildContext.Load{T}"/> sin excepción: null si el asset no existe (atómico sin integrar).</summary>
        private static T TryLoad<T>(IAssetBuildContext context, string relativePath) where T : UnityEngine.Object
        {
            try
            {
                return context.Load<T>(relativePath);
            }
            catch (InvalidOperationException)
            {
                return null;
            }
        }
    }
}
