// VFXFinal · WP-25 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Bridge.Levels;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Integration.SP.Effects;
using UnityEditor;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Niveles
{
    /// <summary>
    /// Agrega y llena <see cref="SpLevelEffects"/> en <c>Resources/VFXFinal/SpRoot.prefab</c> (archivo de WP-13: lo corre el
    /// Integrador, PED-W25-03). Perfil de cada escena desde <see cref="ScenePlan"/>: instaladores
    /// (<c>&lt;Slug&gt;Installer</c>, buscados por nombre exacto en <c>Data/Installers</c>, prefiriendo <c>Effects/</c>) y
    /// prefabs de vista (<c>VFXF_&lt;Slug&gt;View</c> o <c>&lt;Slug&gt;View</c> en <c>Prefabs/</c>); las tres vistas dirigidas
    /// van aparte. No toca <c>SpRootProfile</c> (escenas, tablas de prueba ni banco de sonido): eso sigue siendo de WP-13.
    /// Lo que no encuentra queda en <c>SpLevelSceneEntry.Missing</c> y en la consola.
    /// </summary>
    public static class SpRootWiring
    {
        private static readonly SceneKind[] Kinds = { SceneKind.Operacion, SceneKind.Gameplay, SceneKind.Tutorial };

        public static bool Wire(SpNivelesReport report)
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(SpNivelesAssets.SpRootPrefabPath) == null)
            {
                report.Miss("no existe " + SpNivelesAssets.SpRootPrefabPath + " (lo entrega WP-13)");
                return false;
            }

            SpVisibilityBuilder.Build(report);   // copias _SP de visibilidad: se conectan en lugar de las del showcase
            LevelEffectProfile[] profiles = SpLevelDataAssets.LoadProfiles(report);
            var surfaces = AssetDatabase.LoadAssetAtPath<SurfaceRuleSet>(SpNivelesAssets.SurfaceRulesPath);
            var swaps = AssetDatabase.LoadAssetAtPath<PrefabSwapRuleSet>(SpNivelesAssets.SwapTablePath);
            if (surfaces == null || swaps == null)
            {
                report.Miss("tabla de superficies o de intercambio sin armar (correr primero \"Armar perfiles de nivel\")");
            }

            SpLevelSceneEntry[] scenes = SceneEntries(report);
            SpTargetedViewEntry[] targeted = TargetedEntries(report);
            GameObject root = PrefabUtility.LoadPrefabContents(SpNivelesAssets.SpRootPrefabPath);
            try
            {
                SpLevelEffects effects = root.GetComponent<SpLevelEffects>();
                bool added = effects == null;
                if (added)
                {
                    effects = root.AddComponent<SpLevelEffects>();
                }

                effects.Configure(scenes, targeted, profiles, swaps, surfaces);
                effects.ConfigureDressing(DressingMaterials(report));
                PrefabUtility.SaveAsPrefabAsset(root, SpNivelesAssets.SpRootPrefabPath);
                report.Line((added ? "agregado " : "actualizado ") + "SpLevelEffects en " + SpNivelesAssets.SpRootPrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }

            return true;
        }

        private static SpDressingMaterials DressingMaterials(SpNivelesReport report)
        {
            return new SpDressingMaterials
            {
                Terrain = Load("SH-OP-02_TerrenoBosque", report),
                BloodWall = Load("SH-OP-04_Pared", report),
                Glass = AssetDatabase.LoadAssetAtPath<Material>(SpNivelesAssets.SwapMaterialsFolder + "/VFXF_SH-TR-02_VidrioRoto"
                    + SpGameCopies.Suffix + ".mat"),
                GlassShards = AssetDatabase.LoadAssetAtPath<Mesh>(SpNivelesAssets.FinalRoot + "/Meshes/M_Vidrio_Esquirlas.asset"),
                Body = Load("SH-EL-03_Soldado", report),
            };
        }

        private static Material Load(string name, SpNivelesReport report)
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>("Assets/E_VFX/Final/Materials/" + name + ".mat");
            if (material == null)
            {
                report.Miss("material de vestuario " + name);
            }

            return material;
        }

        /// <summary>Un perfil por escena principal, con lo que se encontró y lo que falta.</summary>
        public static SpLevelSceneEntry[] SceneEntries(SpNivelesReport report)
        {
            var entries = new List<SpLevelSceneEntry>(Kinds.Length);
            foreach (SceneKind kind in Kinds)
            {
                string scene = SceneName(kind);
                var installers = new List<InstallerAsset>();
                var views = new List<GameObject>();
                var missing = new List<string>();
                foreach (string code in ScenePlan.CodesFor(kind))
                {
                    InstallerAsset installer = FindInstaller(code);
                    if (installer != null)
                    {
                        installers.Add(installer);
                    }
                    else
                    {
                        missing.Add(code + ": instalador " + ScenePlan.InstallerAssetName(code));
                    }

                    if (ScenePlan.IsTargeted(code))
                    {
                        continue;
                    }

                    GameObject view = FindViewPrefab(code);
                    if (view != null)
                    {
                        views.Add(view);
                    }
                    else
                    {
                        missing.Add(code + ": vista " + string.Join(" o ", ScenePlan.ViewPrefabNames(code)));
                    }
                }

                entries.Add(new SpLevelSceneEntry
                {
                    SceneName = scene,
                    Installers = installers.ToArray(),
                    ViewPrefabs = views.ToArray(),
                    Missing = missing.ToArray(),
                });
                report.Line(scene + ": " + installers.Count + " instaladores, " + views.Count + " vistas, " + missing.Count + " faltantes");
                foreach (string item in missing)
                {
                    report.Miss(scene + " · " + item);
                }
            }

            return entries.ToArray();
        }

        /// <summary>Las vistas dirigidas (SH-OP-01, SH-OP-03, SH-TR-01) que se instancian por sector con sus objetivos.</summary>
        public static SpTargetedViewEntry[] TargetedEntries(SpNivelesReport report)
        {
            var entries = new List<SpTargetedViewEntry>(3);
            foreach (LevelEffectRow row in LevelEffectTable.All)
            {
                if (!ScenePlan.IsTargeted(row.Code) || !ScenePlan.Installs(SceneKind.Operacion, in row))
                {
                    continue;
                }

                GameObject view = FindViewPrefab(row.Code);
                if (view == null)
                {
                    report.Miss("vista dirigida de " + row.Code + ": " + string.Join(" o ", ScenePlan.ViewPrefabNames(row.Code)));
                    continue;
                }

                entries.Add(new SpTargetedViewEntry { EffectCode = row.Code, ViewPrefab = view });
            }

            return entries.ToArray();
        }

        private static InstallerAsset FindInstaller(string code)
        {
            string name = ScenePlan.InstallerAssetName(code);
            InstallerAsset game = SpNivelesAssets.FindByExactName<InstallerAsset>(name + SpGameCopies.Suffix,
                SpVisibilityBuilder.InstallersFolder, null);
            return game != null ? game : SpNivelesAssets.FindByExactName<InstallerAsset>(name, SpNivelesAssets.InstallersFolder,
                SpNivelesAssets.InstallersFolder + "/Effects");
        }

        private static GameObject FindViewPrefab(string code)
        {
            foreach (string name in ScenePlan.ViewPrefabNames(code))
            {
                GameObject game = SpNivelesAssets.FindByExactName<GameObject>(name + SpGameCopies.Suffix,
                    SpVisibilityBuilder.PrefabsFolder, null);
                if (game != null)
                {
                    return game;
                }

                GameObject prefab = SpNivelesAssets.FindByExactName<GameObject>(name, SpNivelesAssets.ViewPrefabsFolder,
                    SpNivelesAssets.ViewPrefabsFolder + "/Views");
                if (prefab != null)
                {
                    return prefab;
                }
            }

            return null;
        }

        private static string SceneName(SceneKind kind)
        {
            switch (kind)
            {
                case SceneKind.Operacion: return ScenePlan.OperacionScene;
                case SceneKind.Gameplay: return ScenePlan.GameplayScene;
                case SceneKind.Tutorial: return ScenePlan.TutorialScene;
                default: throw new ArgumentOutOfRangeException(nameof(kind));
            }
        }
    }
}
