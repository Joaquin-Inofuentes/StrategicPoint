// VFXFinal · A2 · contrato v1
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

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// Assets de EC-04 (complejo, Order 200): config y prefab de la vista de poses, instalador, copias propias de los
    /// instaladores de SH-TR-04 (crece en 3 s) y SH-EL-03 (se disuelve en la dirección de la muerte), escenario y la
    /// estación en arena. Compone por prefab (<c>Prefabs/Views/&lt;S&gt;View.prefab</c> + <c>StationBuilder.AddTargets</c>) e
    /// instalador (<c>Data/Installers/Effects/&lt;S&gt;Installer.asset</c>) los atómicos PS-04, SH-OP-04, SH-TR-04, SH-EL-03 y
    /// SH-EL-01, sin depender de clases de otros agentes (PS-04 y SH-EL-01 se cargan como tipos base). Si falta un atómico
    /// de otro agente, avisa y arma la estación sin él.
    /// </summary>
    public sealed class Ec04_MuerteSoldadoAssets : IEffectAssetBuilder
    {
        public const string ViewConfigPath = "Data/ViewConfigs/Ec04_MuerteSoldadoViewConfig.asset";
        public const string InstallerPath = "Data/Installers/Effects/Ec04_MuerteSoldadoInstaller.asset";
        public const string PoolInstallerPath = "Data/Installers/Effects/Ec04_MuerteSoldado_ShTr04.asset";
        public const string DissolveInstallerPath = "Data/Installers/Effects/Ec04_MuerteSoldado_ShEl03.asset";
        public const string ScenarioPath = "Data/Scenarios/Ec04_MuerteSoldadoScenario.asset";
        public const string ViewPrefabPath = "Prefabs/Views/Ec04_MuerteSoldadoView.prefab";

        public const string Ps04ViewPrefabPath = "Prefabs/Views/Ps04_SalpicaduraSangreView.prefab";
        public const string Ps04InstallerPath = "Data/Installers/Effects/Ps04_SalpicaduraSangreInstaller.asset";
        public const string ShEl01ViewPrefabPath = "Prefabs/Views/ShEl01_OutlineView.prefab";
        public const string ShEl01InstallerPath = "Data/Installers/Effects/ShEl01_OutlineInstaller.asset";

        /// <summary>Segundos de crecimiento del charco en EC-04 (cabe antes de la disolución, que empieza 3,4 s después).</summary>
        public const float PoolGrowSeconds = 3f;

        public string EffectCode => "EC-04";

        public int Order => 200;

        public void Build(IAssetBuildContext context)
        {
            // 1 · Datos propios.
            Ec04_MuerteSoldadoViewConfig config = context.Data<Ec04_MuerteSoldadoViewConfig>(ViewConfigPath, c =>
            {
                c.Poses = Ec04_SoldierPoseSet.CreateDefault();
                c.BurnSeconds = 1.5f;
            });
            Ec04_MuerteSoldadoInstaller installer = context.Data<Ec04_MuerteSoldadoInstaller>(InstallerPath, null);
            ShTr04_CharcoSangreInstaller pool = context.Data<ShTr04_CharcoSangreInstaller>(PoolInstallerPath, i =>
            {
                ShTr04_CharcoSangreControllerSettings s = ShTr04_CharcoSangreControllerSettings.CreateDefault();
                s.GrowSeconds = PoolGrowSeconds;
                i.Settings = s;
            });
            ShEl03_DisolucionInstaller dissolve = context.Data<ShEl03_DisolucionInstaller>(DissolveInstallerPath, i =>
            {
                ShEl03_DisolucionControllerSettings s = ShEl03_DisolucionControllerSettings.CreateDefault();
                s.UseDeathDirection = true;
                i.Settings = s;
            });
            Ec04_MuerteSoldadoScenarioAsset scenario = context.Data<Ec04_MuerteSoldadoScenarioAsset>(ScenarioPath, null);
            GameObject viewPrefab = context.Prefab(ViewPrefabPath, () =>
            {
                var root = new GameObject("Ec04_MuerteSoldadoView");
                root.AddComponent<Ec04_MuerteSoldadoView>().Configure(config);
                return root;
            });

            // 2 · Atómicos propios (A2, mismos builders de Order 100: ya existen).
            Material soldierMaterial = context.Load<Material>(ShEl03_DisolucionAssets.SoldierMaterialPath);
            Material wallMaterial = context.Load<Material>(ShOp04_SangreEscurridaAssets.WallMaterialPath);
            GameObject dripView = context.Load<GameObject>(ShOp04_SangreEscurridaAssets.ViewPrefabPath);
            GameObject dissolveView = context.Load<GameObject>(ShEl03_DisolucionAssets.ViewPrefabPath);
            GameObject poolView = context.Load<GameObject>(ShTr04_CharcoSangreAssets.ViewPrefabPath);
            InstallerAsset dripInstaller = context.Load<InstallerAsset>(ShOp04_SangreEscurridaAssets.InstallerPath);

            // 3 · Atómicos de otros agentes (por ruta y tipo base; tolerante si faltan).
            GameObject splatterView = TryLoad<GameObject>(context, Ps04ViewPrefabPath, "PS-04");
            InstallerAsset splatterInstaller = TryLoad<InstallerAsset>(context, Ps04InstallerPath, "PS-04");
            GameObject outlineView = TryLoad<GameObject>(context, ShEl01ViewPrefabPath, "SH-EL-01");
            InstallerAsset outlineInstaller = TryLoad<InstallerAsset>(context, ShEl01InstallerPath, "SH-EL-01");

            // 4 · Estación (arena: piso en 0).
            StationBuilder b = context.Station(EffectCode);
            try
            {
                float floor = b.FloorHeight;
                Vector3 origin = b.ContentOrigin;

                Vector3 feetA = origin + new Vector3(0f, floor, 0.4f);
                Vector3 feetB = origin + new Vector3(-1.7f, floor, 1.4f);
                GameObject a = AddSoldier(context, b, soldierMaterial, feetA, 180f, Ec04_MuerteSoldadoScenario.SoldierAAnchor,
                    Ec04_MuerteSoldadoScenario.ChestAAnchor, out Vector3 chestA);
                GameObject bSoldier = AddSoldier(context, b, soldierMaterial, feetB, 160f, Ec04_MuerteSoldadoScenario.SoldierBAnchor,
                    Ec04_MuerteSoldadoScenario.ChestBAnchor, out _);

                const float wallZ = 2.9f;
                GameObject wall = b.Prop("Pared", context.Mesh("M_Muro_Panel"), wallMaterial, origin + new Vector3(0.3f, floor, wallZ),
                    Vector3.zero, Vector3.one);
                b.Entity(wall, Ec04_MuerteSoldadoScenario.WallAnchor);
                var impact = new Vector3(chestA.x, chestA.y, origin.z + wallZ);
                b.Anchor(Ec04_MuerteSoldadoScenario.WallAnchor,
                    ShOp04_SangreEscurridaAssets.SphereBehind(chestA, impact, Ec04_MuerteSoldadoScenario.WallRadius));

                // Vistas: poses (propia) + las de los atómicos por prefab, dirigidas a los dos soldados (y a la pared).
                GameObject poses = b.ViewPrefab(viewPrefab, Vector3.zero);
                b.AddTargets(poses, a);
                b.AddTargets(poses, bSoldier);
                GameObject drip = b.ViewPrefab(dripView, Vector3.zero);
                b.AddTargets(drip, a);
                b.AddTargets(drip, bSoldier);
                b.AddTargets(drip, wall);
                GameObject dissolveInstance = b.ViewPrefab(dissolveView, Vector3.zero);
                b.AddTargets(dissolveInstance, a);
                b.AddTargets(dissolveInstance, bSoldier);
                b.ViewPrefab(poolView, Vector3.zero);
                if (splatterView != null)
                {
                    b.ViewPrefab(splatterView, new Vector3(origin.x, floor, origin.z));   // PS-04 toma el piso de su altura
                }

                if (outlineView != null)
                {
                    GameObject outline = b.ViewPrefab(outlineView, Vector3.zero);
                    b.AddTargets(outline, a);
                    b.AddTargets(outline, bSoldier);
                }

                var installers = new List<InstallerAsset>
                {
                    context.ModelInstaller<VitalsModelInstaller>(),
                    context.ModelInstaller<SoldierLifecycleModelInstaller>(),
                    context.ModelInstaller<OutlineModelInstaller>(),
                    installer,
                    dripInstaller,
                    pool,
                    dissolve,
                };
                if (splatterInstaller != null)
                {
                    installers.Add(splatterInstaller);
                }

                if (outlineInstaller != null)
                {
                    installers.Add(outlineInstaller);
                }

                b.Installers(installers.ToArray());
                b.CameraAnchor(origin + new Vector3(0.4f, floor + 2.3f, -4.0f), origin + new Vector3(0.1f, floor + 0.6f, 1.2f));
                b.Scenario(scenario);
                b.Ground(SurfaceKind.Concrete, floor);
                b.Save();
            }
            catch
            {
                b.Discard();
                throw;
            }

            context.Log.Info("EC-04: estación lista (PS-04 " + (splatterView != null ? "sí" : "NO") + ", SH-EL-01 "
                + (outlineView != null ? "sí" : "NO") + ").");
        }

        private static GameObject AddSoldier(IAssetBuildContext context, StationBuilder b, Material material, Vector3 feet, float yaw,
            string bodyAnchor, string chestAnchor, out Vector3 chestFront)
        {
            Quaternion rotation = Quaternion.Euler(0f, yaw, 0f);
            GameObject soldier = ShOp04_SangreEscurridaAssets.BuildMannequin(context, b, bodyAnchor, material, feet, rotation, null, null);
            b.Entity(soldier, bodyAnchor);
            Vector3 chestCenter = feet + new Vector3(0f, ShOp04_SangreEscurridaAssets.ChestHeight, 0f);
            chestFront = chestCenter + rotation * new Vector3(0.03f, 0.02f, ShOp04_SangreEscurridaAssets.ChestHalfDepth);
            b.Anchor(bodyAnchor, chestCenter);
            b.Anchor(chestAnchor, chestFront);
            return soldier;
        }

        private static T TryLoad<T>(IAssetBuildContext context, string path, string code) where T : UnityEngine.Object
        {
            try
            {
                return context.Load<T>(path);
            }
            catch (Exception e)
            {
                context.Log.Warn("EC-04: falta el atómico " + code + " (" + path + "): " + e.Message + ". La estación se arma sin él.");
                return null;
            }
        }
    }
}
