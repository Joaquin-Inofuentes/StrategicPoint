// VFXFinal · WP-17 · contrato v1 · WP-P4: parche por perfil y renderer resuelto por nombre
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Rendering;
using DaVinci.VFXFinal.Rendering;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>
    /// WP-17: renderer del examen (orden de features del contrato E, idempotencia, features apagadas sin material),
    /// parche de los assets de URP del perfil (WP-P4: al final de la lista, entradas propias intactas, índice resuelto
    /// por nombre) y funciones puras del outline.
    /// Los builders se prueban sobre copias descartables en <see cref="TempFolder"/>; los assets reales de URP sólo se leen.
    /// </summary>
    public sealed class RendererDataTests
    {
        private const string TempFolder = "Assets/E_VFX/Final/Data/Rendering/_TestsWP17";
        private const string TempRenderer = TempFolder + "/VFXFinal_Renderer_Test.asset";
        private const string TempMaterials = TempFolder + "/Materials";
        private const string MissingMaterials = TempFolder + "/SinMateriales";
        private const string TempUrpPrefix = TempFolder + "/URP_Test_";

        private ListLog _log;
        private readonly List<GameObject> _objects = new List<GameObject>();

        [SetUp]
        public void SetUp()
        {
            _log = new ListLog();
            DeleteTemp();
        }

        [TearDown]
        public void TearDown()
        {
            for (int i = 0; i < _objects.Count; i++)
            {
                if (_objects[i] != null)
                {
                    UnityEngine.Object.DestroyImmediate(_objects[i]);
                }
            }

            _objects.Clear();
            DeleteTemp();
        }

        // ------------------------------------------------------------------ RendererDataBuilder

        [Test]
        public void Build_FeaturesInContractOrder()
        {
            UniversalRendererData data = RendererDataBuilder.Build(_log, TempRenderer, MissingMaterials);

            string[] names = RendererDataBuilder.ExpectedFeatureNames();
            Type[] types = RendererDataBuilder.ExpectedFeatureTypes();
            Assert.AreEqual(names.Length, data.rendererFeatures.Count);   // G2b C-16: 5 del contrato E + LG-04 Aura
            for (int i = 0; i < names.Length; i++)
            {
                Assert.IsNotNull(data.rendererFeatures[i], "feature " + i);
                Assert.AreEqual(names[i], data.rendererFeatures[i].name, "nombre de la feature " + i);
                Assert.AreEqual(types[i], data.rendererFeatures[i].GetType(), "tipo de la feature " + i);
            }

            Assert.AreEqual(RendererDataBuilder.DecalTechniqueScreenSpace, RendererDataBuilder.DecalTechniqueOf(data.rendererFeatures[0]));
        }

        [Test]
        public void Build_RendererSettings()
        {
            UniversalRendererData data = RendererDataBuilder.Build(_log, TempRenderer, MissingMaterials);

            Assert.AreEqual(RenderingMode.ForwardPlus, data.renderingMode);
            Assert.AreEqual(IntermediateTextureMode.Always, data.intermediateTextureMode);
            Assert.AreEqual(CopyDepthMode.AfterOpaques, data.copyDepthMode);
            Assert.IsNotNull(data.postProcessData, "postProcessData por defecto del paquete");
#if !UNITY_6000_0_OR_NEWER
            // WP-P4: en URP 17 useNativeRenderPass es obsoleta (siempre true, la decide RenderGraph) y los shaders del
            // renderer pasaron a los ajustes globales del pipeline (UniversalRenderPipelineRuntimeShaders): no existe
            // UniversalRendererData.shaders. Estas tres comprobaciones sólo tienen sentido en URP 14.
            Assert.IsFalse(data.useNativeRenderPass);
            Assert.IsNotNull(data.shaders, "recursos de shaders de URP");
            Assert.IsNotNull(data.shaders.blitPS, "blitPS recargado por ResourceReloader");
            Assert.IsNotNull(data.shaders.copyDepthPS, "copyDepthPS recargado por ResourceReloader");
#endif
        }

        [Test]
        public void Build_TwiceDoesNotDuplicate_AndKeepsGuidAndSubAssets()
        {
            UniversalRendererData first = RendererDataBuilder.Build(_log, TempRenderer, MissingMaterials);
            string guid = AssetDatabase.AssetPathToGUID(TempRenderer);
            var firstIds = new List<long>();
            foreach (ScriptableRendererFeature feature in first.rendererFeatures)
            {
                firstIds.Add(LocalId(feature));
            }

            UniversalRendererData second = RendererDataBuilder.Build(_log, TempRenderer, MissingMaterials);

            Assert.AreSame(first, second);
            Assert.AreEqual(guid, AssetDatabase.AssetPathToGUID(TempRenderer), "el GUID se conserva");
            int expected = RendererDataBuilder.ExpectedFeatureNames().Length;
            Assert.AreEqual(expected, second.rendererFeatures.Count);
            Assert.AreEqual(expected, CountFeatureSubAssets(TempRenderer), "sin sub-assets duplicados");
            for (int i = 0; i < second.rendererFeatures.Count; i++)
            {
                Assert.AreEqual(firstIds[i], LocalId(second.rendererFeatures[i]), "la feature " + i + " es la misma");
            }

            AssertFeatureMapConsistent(second);
        }

        [Test]
        public void Build_MissingMaterials_FeaturesCreatedButInactive()
        {
            UniversalRendererData data = RendererDataBuilder.Build(_log, TempRenderer, MissingMaterials);

            Assert.IsTrue(data.rendererFeatures[0].isActive, "Decal no necesita material");
            for (int i = 1; i < data.rendererFeatures.Count; i++)
            {
                if (data.rendererFeatures[i].name == RendererDataBuilder.SsaoFeatureName)
                {
                    continue;   // G4: el SSAO no usa materiales propios
                }

                Assert.IsFalse(data.rendererFeatures[i].isActive, data.rendererFeatures[i].name + " sin material debe quedar apagada");
            }

            Assert.IsTrue(_log.Warnings.Count >= data.rendererFeatures.Count - 2, "avisa una vez por feature sin material");
        }

        [Test]
        public void Build_WithMaterials_FeaturesActiveAndWired()
        {
            CreateTempMaterials();

            UniversalRendererData data = RendererDataBuilder.Build(_log, TempRenderer, TempMaterials);

            var atmosfera = (FullScreenPassRendererFeature)data.rendererFeatures[1];
            var outline = (SilhouetteOutlineFeature)data.rendererFeatures[2];
            var shock = (FullScreenPassRendererFeature)data.rendererFeatures[3];
            var vineta = (FullScreenPassRendererFeature)data.rendererFeatures[4];
            var aura = (FullScreenPassRendererFeature)data.rendererFeatures[5];

            AssertFullScreen(atmosfera, RendererDataBuilder.AtmosferaMaterial, ScriptableRenderPassInput.Depth);
            AssertFullScreen(shock, RendererDataBuilder.ShockMaterial, ScriptableRenderPassInput.Color);
            AssertFullScreen(vineta, RendererDataBuilder.VinetaMaterial, ScriptableRenderPassInput.None);
            AssertFullScreen(aura, RendererDataBuilder.AuraRachaMaterial, ScriptableRenderPassInput.None);

            Assert.IsTrue(outline.isActive);
            Assert.IsTrue(outline.MaterialsReady);
            Assert.AreEqual(RenderPassEvent.BeforeRenderingPostProcessing, outline.PassEvent);
            Assert.AreEqual(TempMaterials + "/" + RendererDataBuilder.OutlineMarkMaterial, AssetDatabase.GetAssetPath(outline.MarkMaterial));
            Assert.AreEqual(TempMaterials + "/" + RendererDataBuilder.OutlineFillMaterial, AssetDatabase.GetAssetPath(outline.FillMaterial));
            Assert.AreEqual(TempMaterials + "/" + RendererDataBuilder.OutlineMaskMaterial, AssetDatabase.GetAssetPath(outline.MaskMaterial));
            Assert.AreEqual(TempMaterials + "/" + RendererDataBuilder.OutlineHaloMaterial, AssetDatabase.GetAssetPath(outline.HaloMaterial));

            // Una segunda corrida sin materiales vuelve a apagar (y no duplica).
            UniversalRendererData again = RendererDataBuilder.Build(_log, TempRenderer, MissingMaterials);
            Assert.AreEqual(RendererDataBuilder.ExpectedFeatureNames().Length, again.rendererFeatures.Count);
            Assert.IsFalse(again.rendererFeatures[1].isActive);
            Assert.IsFalse(again.rendererFeatures[2].isActive);
        }

        // ------------------------------------------------------------------ UrpAssetPatcher

        // WP-P4: los dos nombres de Fase 1 se conservan (G1 compara la lista de nombres con comparar_listas.py), pero ya
        // no prueban "índice 2": prueban "al final de la lista, entradas propias intactas, resuelto por nombre", sobre
        // CADA asset de URP del perfil detectado (StrategicPoint: PC_RPAsset y Mobile_RPAsset; Fase 1: URP-HighFidelity).

        [Test]
        public void Patcher_AddsRendererAtIndex2_KeepsIndices0And1_Idempotent()
        {
            ProjectRenderingProfile profile = ProfileOrInconclusive();
            RendererDataBuilder.Build(_log, TempRenderer, MissingMaterials);
            var renderer = AssetDatabase.LoadAssetAtPath<ScriptableRendererData>(TempRenderer);

            for (int t = 0; t < profile.Targets.Count; t++)
            {
                UrpRendererTarget target = profile.Targets[t];
                string copy = TempUrpPrefix + t + ".asset";
                Assert.IsTrue(AssetDatabase.CopyAsset(target.AssetPath, copy), "copia de " + target.AssetPath);
                RemoveRenderersNamed(copy, ProjectRenderingProfile.EffectsRendererName); // el real puede ya estar parcheado
                ScriptableRendererData[] before = Renderers(copy);
                Assert.AreEqual(target.LegacyRendererCount, before.Length, target.AssetPath + ": renderers propios");
                Assert.AreEqual(target.BaseRendererName, before[0].name, target.AssetPath + ": renderer base en el 0");
                int defaultBefore = IntProperty(copy, UrpAssetPatcher.DefaultRendererIndexProperty);

                int first = UrpAssetPatcher.Apply(_log, copy, TempRenderer);
                int second = UrpAssetPatcher.Apply(_log, copy, TempRenderer);

                Assert.AreEqual(before.Length, first, target.AssetPath + ": va al final de la lista");
                Assert.AreEqual(first, second, target.AssetPath + ": idempotente");
                Assert.AreEqual(before.Length + 1, UrpAssetPatcher.RendererCount(copy), target.AssetPath + ": una sola entrada nueva");
                for (int i = 0; i < before.Length; i++)
                {
                    Assert.AreSame(before[i], UrpAssetPatcher.RendererAt(copy, i), target.AssetPath + ": índice " + i + " intacto");
                }

                RendererLookup lookup = RendererIndexResolver.Find(LoadUrp(copy), renderer.name);
                Assert.IsTrue(lookup.IsUnique, target.AssetPath + ": " + lookup);
                Assert.AreEqual(first, lookup.Index, target.AssetPath + ": el índice sale del nombre");
                Assert.AreSame(renderer, UrpAssetPatcher.RendererAt(copy, lookup.Index));
                Assert.AreEqual(defaultBefore, IntProperty(copy, UrpAssetPatcher.DefaultRendererIndexProperty), "m_DefaultRendererIndex intacto");
            }

            Assert.AreEqual(0, _log.Errors.Count);
        }

        [Test]
        public void Patcher_RealAsset_HasRendererAtIndex2()
        {
            ProjectRenderingProfile profile = ProfileOrInconclusive();
            var renderer = AssetDatabase.LoadAssetAtPath<ScriptableRendererData>(RendererDataBuilder.AssetPath);
            if (renderer == null || UrpAssetPatcher.RendererCount(profile.Targets[0].AssetPath) <= profile.Targets[0].LegacyRendererCount)
            {
                Assert.Inconclusive("Todavía no corrió GenerateAll (RendererDataBuilder.Build + UrpAssetPatcher.Apply).");
            }

            Assert.AreEqual(ProjectRenderingProfile.EffectsRendererName, renderer.name);
            foreach (UrpRendererTarget target in profile.Targets)
            {
                RendererLookup lookup = RendererIndexResolver.Find(LoadUrp(target.AssetPath), ProjectRenderingProfile.EffectsRendererName);
                Assert.IsTrue(lookup.IsUnique, target.AssetPath + ": " + lookup);
                Assert.AreSame(renderer, UrpAssetPatcher.RendererAt(target.AssetPath, lookup.Index), target.AssetPath);
                Assert.AreEqual(target.LegacyRendererCount, lookup.Index, target.AssetPath + ": queda después de los renderers propios");
                Assert.AreEqual(target.LegacyRendererCount + 1, lookup.Count, target.AssetPath + ": una sola entrada agregada");
                Assert.AreEqual(target.BaseRendererName, UrpAssetPatcher.RendererAt(target.AssetPath, 0).name, target.AssetPath + ": índice 0 intacto");
            }
        }

        [Test]
        public void Patcher_IndexDependsOnListLength_NotOnAFixedNumber()
        {
            RendererDataBuilder.Build(_log, TempRenderer, MissingMaterials);
            var renderer = AssetDatabase.LoadAssetAtPath<ScriptableRendererData>(TempRenderer);

            for (int legacy = 1; legacy <= 4; legacy++)
            {
                string urpPath = TempUrpPrefix + "largo" + legacy + ".asset";
                CreateUrpWithDummyRenderers(urpPath, legacy);

                int index = UrpAssetPatcher.Apply(_log, urpPath, TempRenderer);

                Assert.AreEqual(legacy, index, "con " + legacy + " renderer(s) propios va al índice " + legacy);
                Assert.AreEqual(legacy, RendererIndexResolver.Find(LoadUrp(urpPath), renderer.name).IndexOr(-1));
                Assert.AreEqual("Base_0", UrpAssetPatcher.RendererAt(urpPath, 0).name);
            }

            Assert.AreEqual(0, _log.Errors.Count);
        }

        [Test]
        public void Patcher_RefusesAnotherRendererWithTheSameName_AndLeavesTheAssetAsIs()
        {
            RendererDataBuilder.Build(_log, TempRenderer, MissingMaterials);
            string urpPath = TempUrpPrefix + "homonimo.asset";
            CreateUrpWithDummyRenderers(urpPath, 1);
            string impostorPath = TempFolder + "/Impostor/" + System.IO.Path.GetFileName(TempRenderer);
            EnsureFolder(TempFolder + "/Impostor");
            AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<UniversalRendererData>(), impostorPath);
            AppendRenderer(urpPath, AssetDatabase.LoadAssetAtPath<ScriptableRendererData>(impostorPath));
            string before = System.IO.File.ReadAllText(urpPath);

            Assert.Throws<InvalidOperationException>(() => UrpAssetPatcher.Apply(_log, urpPath, TempRenderer));

            Assert.AreEqual(before, System.IO.File.ReadAllText(urpPath), "no se escribió nada");
            Assert.AreEqual(1, _log.Errors.Count);
        }

        [Test]
        public void Patcher_RealAssets_ProfileDetected()
        {
            ProjectRenderingProfile profile = UrpAssetPatcher.DetectProfile();
            Assert.IsNotNull(profile, "el proyecto tiene que tener los assets de URP de algún perfil");
            foreach (UrpRendererTarget target in profile.Targets)
            {
                Assert.IsNotNull(LoadUrp(target.AssetPath), target.AssetPath);
                Assert.AreEqual(target.BaseRendererName, UrpAssetPatcher.RendererAt(target.AssetPath, 0)?.name, target.AssetPath + ": renderer base");
            }
        }

        // ------------------------------------------------------------------ OutlineCameraSettings (puras)

        [Test]
        public void LayerMaskOf_MapsCategoriesToBits8To13()
        {
            for (int k = 1; k <= OutlineCameraSettings.CategoryCount; k++)
            {
                Assert.AreEqual(1u << (7 + k), OutlineCameraSettings.LayerMaskOf(k), "categoría " + k);
            }

            Assert.AreEqual(0u, OutlineCameraSettings.LayerMaskOf(0));
            Assert.AreEqual(0u, OutlineCameraSettings.LayerMaskOf(7));
            Assert.AreEqual(0u, OutlineCameraSettings.LayerMaskOf(-1));
        }

        [Test]
        public void AllCategoriesMask_IsBits8To13()
        {
            uint union = 0u;
            for (int k = 1; k <= OutlineCameraSettings.CategoryCount; k++)
            {
                union |= OutlineCameraSettings.LayerMaskOf(k);
            }

            Assert.AreEqual(0x3F00u, OutlineCameraSettings.AllCategoriesMask);
            Assert.AreEqual(union, OutlineCameraSettings.AllCategoriesMask);
        }

        [Test]
        public void ActiveTargetsFor_ThisOrPreviousFrameOnly_AndSumsWithinFrame()
        {
            OutlineCameraSettings settings = NewSettings();
            OutlineFrameData data = OutlineFrameData.CreateDefault();

            Assert.AreEqual(0, settings.ActiveTargetsFor(10), "sin reportes");

            settings.Report(10, 3, in data);
            settings.Report(10, 2, in data);
            Assert.AreEqual(5, settings.ActiveTargetsFor(10), "dos vistas en el mismo cuadro suman");
            Assert.AreEqual(5, settings.ActiveTargetsFor(11), "vale para el cuadro siguiente");
            Assert.AreEqual(0, settings.ActiveTargetsFor(12), "vencido");
            Assert.AreEqual(0, settings.ActiveTargetsFor(9), "no vale hacia atrás");

            settings.Report(11, 1, in data);
            Assert.AreEqual(1, settings.ActiveTargetsFor(11), "un cuadro nuevo reemplaza la cuenta");

            settings.Report(12, -4, in data);
            Assert.AreEqual(0, settings.ActiveTargetsFor(12), "negativos cuentan como 0");

            settings.Report(13, 2, in data);
            settings.ClearReport();
            Assert.AreEqual(0, settings.ActiveTargetsFor(13));
        }

        // ------------------------------------------------------------------ SilhouetteOutlineFeature (puras)

        [Test]
        public void Feature_NoPassesWhenIdle()
        {
            Assert.IsFalse(SilhouetteOutlineFeature.ShouldEnqueue(CameraType.Game, false, 5, true), "sin OutlineCameraSettings");
            Assert.IsFalse(SilhouetteOutlineFeature.ShouldEnqueue(CameraType.Game, true, 0, true), "0 objetivos (OUT-8)");
            Assert.IsFalse(SilhouetteOutlineFeature.ShouldEnqueue(CameraType.Game, true, 5, false), "falta un material");
            Assert.IsFalse(SilhouetteOutlineFeature.ShouldEnqueue(CameraType.SceneView, true, 5, true), "cámara de escena");
            Assert.IsFalse(SilhouetteOutlineFeature.ShouldEnqueue(CameraType.Preview, true, 5, true), "preview");
            Assert.IsFalse(SilhouetteOutlineFeature.ShouldEnqueue(CameraType.Reflection, true, 5, true), "reflexión");
            Assert.IsTrue(SilhouetteOutlineFeature.ShouldEnqueue(CameraType.Game, true, 1, true));

            var feature = ScriptableObject.CreateInstance<SilhouetteOutlineFeature>();
            try
            {
                Assert.IsFalse(feature.MaterialsReady);
                Assert.AreEqual(0, feature.EnqueuedPassCount);
                Assert.AreEqual(RenderPassEvent.BeforeRenderingPostProcessing, feature.PassEvent);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(feature);
            }
        }

        [Test]
        public void RadiusToUv_IsConstantFractionOfScreenHeight()
        {
            Vector4 at1080 = SilhouetteOutlineFeature.RadiusToUv(3f, 1f, 1920, 1080);
            Vector4 scaled = SilhouetteOutlineFeature.RadiusToUv(3f, 1f, 3412, 1919);   // render scale 1,777
            Assert.AreEqual(3f / 1080f, at1080.y, 1e-6f);
            Assert.AreEqual(3f / 1080f * 1080f / 1920f, at1080.x, 1e-6f);
            Assert.AreEqual(1f / 1080f, at1080.w, 1e-6f);
            Assert.AreEqual(at1080.y, scaled.y, 1e-6f, "mismo grosor en pantalla con render scale");
            Assert.AreEqual(scaled.y * 1919f / 3412f, scaled.x, 1e-6f, "x corrige por el aspecto");

            // El mismo radio en píxeles de la cámara: 3 px a 1080p son 3 * 1919 / 1080 px con render scale.
            Assert.AreEqual(3f * 1919f / 1080f, scaled.y * 1919f, 1e-3f);
        }

        [Test]
        public void ComputeMaskSize_CapsHeightKeepingAspect()
        {
            SilhouetteOutlineFeature.ComputeMaskSize(3412, 1919, 1080, out int w, out int h);
            Assert.AreEqual(1080, h);
            Assert.AreEqual(Mathf.RoundToInt(3412f * 1080f / 1919f), w);

            SilhouetteOutlineFeature.ComputeMaskSize(960, 540, 1080, out w, out h);
            Assert.AreEqual(960, w);
            Assert.AreEqual(540, h);
        }

        [Test]
        public void FrameData_SanitizedFillsDefaults()
        {
            OutlineFrameData empty = default(OutlineFrameData);
            OutlineFrameData sane = empty.Sanitized();
            Assert.AreEqual(OutlineFrameData.DefaultThicknessPx, sane.ThicknessPx);
            Assert.AreEqual(1f, sane.Pulse);
            Assert.AreEqual(OutlineFrameData.DefaultMaskMaxHeight, sane.MaskMaxHeight);
            Assert.AreEqual(OutlineFrameData.DefaultCategoryColor(5), sane.Category5);

            OutlineFrameData custom = OutlineFrameData.CreateDefault();
            custom.Pulse = 0f;
            custom.FadeEndMeters = 10f;
            OutlineFrameData fixedUp = custom.Sanitized();
            Assert.AreEqual(1f, fixedUp.Pulse);
            Assert.AreEqual(OutlineFrameData.DefaultFadeStartMeters, fixedUp.FadeStartMeters);
            Assert.AreEqual(OutlineFrameData.DefaultFadeEndMeters, fixedUp.FadeEndMeters);
        }

        // ------------------------------------------------------------------ ayudas

        private OutlineCameraSettings NewSettings()
        {
            var go = new GameObject("WP17_OutlineCameraSettings_Test");
            _objects.Add(go);
            return go.AddComponent<OutlineCameraSettings>();
        }

        private static void AssertFullScreen(FullScreenPassRendererFeature feature, string material, ScriptableRenderPassInput requirements)
        {
            Assert.IsTrue(feature.isActive, feature.name);
            Assert.AreEqual(TempMaterials + "/" + material, AssetDatabase.GetAssetPath(feature.passMaterial), feature.name);
            Assert.AreEqual(FullScreenPassRendererFeature.InjectionPoint.BeforeRenderingPostProcessing, feature.injectionPoint, feature.name);
            Assert.AreEqual(550, (int)feature.injectionPoint);
            Assert.AreEqual(requirements, feature.requirements, feature.name);
            Assert.AreEqual(0, feature.passIndex, feature.name);
        }

        private static void AssertFeatureMapConsistent(ScriptableRendererData data)
        {
            SerializedProperty map = new SerializedObject(data).FindProperty("m_RendererFeatureMap");
            Assert.IsNotNull(map);
            Assert.AreEqual(data.rendererFeatures.Count, map.arraySize, "m_RendererFeatureMap del mismo largo");
            for (int i = 0; i < map.arraySize; i++)
            {
                Assert.AreEqual(LocalId(data.rendererFeatures[i]), map.GetArrayElementAtIndex(i).longValue, "mapa de la feature " + i);
            }
        }

        private static long LocalId(UnityEngine.Object asset)
        {
            Assert.IsTrue(AssetDatabase.TryGetGUIDAndLocalFileIdentifier(asset, out string _, out long localId));
            return localId;
        }

        private static int CountFeatureSubAssets(string path)
        {
            int count = 0;
            foreach (UnityEngine.Object asset in AssetDatabase.LoadAllAssetsAtPath(path))
            {
                if (asset is ScriptableRendererFeature)
                {
                    count++;
                }
            }

            return count;
        }

        private static void CreateTempMaterials()
        {
            EnsureFolder(TempMaterials);

            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            Assert.IsNotNull(shader, "shader Unlit de URP");
            string[] files =
            {
                RendererDataBuilder.AtmosferaMaterial,
                RendererDataBuilder.ShockMaterial,
                RendererDataBuilder.VinetaMaterial,
                RendererDataBuilder.AuraRachaMaterial,
                RendererDataBuilder.OutlineMarkMaterial,
                RendererDataBuilder.OutlineFillMaterial,
                RendererDataBuilder.OutlineMaskMaterial,
                RendererDataBuilder.OutlineHaloMaterial,
            };
            for (int i = 0; i < files.Length; i++)
            {
                AssetDatabase.CreateAsset(new Material(shader), TempMaterials + "/" + files[i]);
            }
        }

        private static ProjectRenderingProfile ProfileOrInconclusive()
        {
            ProjectRenderingProfile profile = UrpAssetPatcher.DetectProfile();
            if (profile == null)
            {
                Assert.Inconclusive("No están los assets de URP de ningún ProjectRenderingProfile en este proyecto.");
            }

            return profile;
        }

        private static UniversalRenderPipelineAsset LoadUrp(string urpPath)
        {
            return AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(urpPath);
        }

        private static ScriptableRendererData[] Renderers(string urpPath)
        {
            int count = UrpAssetPatcher.RendererCount(urpPath);
            var result = new ScriptableRendererData[Math.Max(count, 0)];
            for (int i = 0; i < result.Length; i++)
            {
                result[i] = UrpAssetPatcher.RendererAt(urpPath, i);
            }

            return result;
        }

        private static int IntProperty(string urpPath, string property)
        {
            return new SerializedObject(AssetDatabase.LoadMainAssetAtPath(urpPath)).FindProperty(property).intValue;
        }

        /// <summary>Quita de una COPIA del asset de URP las entradas con ese nombre (el asset real puede ya estar parcheado).</summary>
        private static void RemoveRenderersNamed(string urpPath, string rendererName)
        {
            var serialized = new SerializedObject(AssetDatabase.LoadMainAssetAtPath(urpPath));
            SerializedProperty list = serialized.FindProperty(UrpAssetPatcher.RendererListProperty);
            bool changed = false;
            for (int i = list.arraySize - 1; i >= 0; i--)
            {
                UnityEngine.Object entry = list.GetArrayElementAtIndex(i).objectReferenceValue;
                if (entry != null && entry.name == rendererName)
                {
                    list.GetArrayElementAtIndex(i).objectReferenceValue = null;
                    list.DeleteArrayElementAtIndex(i);
                    changed = true;
                }
            }

            if (changed)
            {
                serialized.ApplyModifiedPropertiesWithoutUndo();
                AssetDatabase.SaveAssets();
            }
        }

        /// <summary>Asset de URP descartable con <paramref name="count"/> renderers propios llamados Base_0..Base_n.</summary>
        private static void CreateUrpWithDummyRenderers(string urpPath, int count)
        {
            string folder = TempFolder + "/Dummies_" + System.IO.Path.GetFileNameWithoutExtension(urpPath);
            EnsureFolder(folder);
            var renderers = new ScriptableRendererData[count];
            for (int i = 0; i < count; i++)
            {
                string path = folder + "/Base_" + i + ".asset";
                AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<UniversalRendererData>(), path);
                renderers[i] = AssetDatabase.LoadAssetAtPath<ScriptableRendererData>(path);
            }

            UniversalRenderPipelineAsset urp = UniversalRenderPipelineAsset.Create(renderers[0]);
            AssetDatabase.CreateAsset(urp, urpPath);
            for (int i = 1; i < count; i++)
            {
                AppendRenderer(urpPath, renderers[i]);
            }

            Assert.AreEqual(count, UrpAssetPatcher.RendererCount(urpPath), "asset de prueba armado");
        }

        private static void AppendRenderer(string urpPath, ScriptableRendererData renderer)
        {
            UnityEngine.Object asset = AssetDatabase.LoadMainAssetAtPath(urpPath);
            var serialized = new SerializedObject(asset);
            SerializedProperty list = serialized.FindProperty(UrpAssetPatcher.RendererListProperty);
            int index = list.arraySize;
            list.arraySize = index + 1;
            list.GetArrayElementAtIndex(index).objectReferenceValue = renderer;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssetIfDirty(asset);
        }

        private static void EnsureFolder(string folder)
        {
            if (AssetDatabase.IsValidFolder(folder))
            {
                return;
            }

            int slash = folder.LastIndexOf('/');
            string parent = folder.Substring(0, slash);
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, folder.Substring(slash + 1));
        }

        private static void DeleteTemp()
        {
            if (AssetDatabase.IsValidFolder(TempFolder))
            {
                AssetDatabase.DeleteAsset(TempFolder);
            }
        }
    }
}
