// VFXFinal · WP-17 · contrato v1 · WP-P4: compatibilidad 2022/6000 (useNativeRenderPass)
using System;
using System.Collections.Generic;
using System.IO;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Rendering;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace DaVinci.VFXFinal.Editor.Rendering
{
    /// <summary>
    /// Crea o actualiza <c>Data/Rendering/VFXFinal_Renderer.asset</c> (plan, 10.1; contrato v1.1, sección E):
    /// renderer Forward+ y SSAO como el del juego (G4, PED-G3-11, D5), textura intermedia siempre, copia de profundidad después de opacos y las 5 features en el
    /// orden del contrato, cada una como sub-asset con nombre legible y con <c>m_RendererFeatureMap</c> coherente
    /// (la misma receta que <c>ScriptableRendererDataEditor.AddComponent</c> de URP 14).
    /// G2b C-16 (PED-W22-01): después de las 5 del contrato va una sexta, "LG-04 Aura".
    /// Idempotente: conserva el GUID del asset y de cada feature ya creada; si falta un material la feature queda
    /// creada pero desactivada.
    /// </summary>
    public static class RendererDataBuilder
    {
        public const string AssetPath = "Assets/E_VFX/Final/Data/Rendering/VFXFinal_Renderer.asset";
        public const string MaterialsFolder = "Assets/E_VFX/Final/Materials";
        public const string DefaultPostProcessDataPath = "Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.asset";

        public const string DecalFeatureName = "Decal";
        public const string AtmosferaFeatureName = "PP-02 Atmosfera";
        public const string OutlineFeatureName = "SH-EL-01 Outline";
        public const string ShockFeatureName = "PP-01 Shock";
        public const string VinetaFeatureName = "PP-03 Vineta";

        /// <summary>G2b C-16 (PED-W22-01): pasada de pantalla completa del aura de racha de LG-04 (el mismo nombre que
        /// <c>Lg04_RachaBajasAssets.FeatureName</c>). Va después de las 5 del contrato E.</summary>
        public const string AuraRachaFeatureName = "LG-04 Aura";

        public const string AtmosferaMaterial = "PP-02_Atmosfera.mat";
        public const string ShockMaterial = "PP-01_Shock.mat";
        public const string VinetaMaterial = "PP-03_Vineta.mat";
        public const string AuraRachaMaterial = "LG-04_AuraRacha.mat";
        public const string OutlineMarkMaterial = "SH-EL-01_Outline_Marca.mat";
        public const string OutlineFillMaterial = "SH-EL-01_Outline_Relleno.mat";
        public const string OutlineMaskMaterial = "SH-EL-01_Outline_Mascara.mat";
        public const string OutlineHaloMaterial = "SH-EL-01_Outline_Halo.mat";

        /// <summary>G4 (PED-G3-11): el SSAO del renderer del juego, copiado al final de la lista.</summary>
        public const string SsaoFeatureName = "ScreenSpaceAmbientOcclusion";
        public const string SsaoFeatureTypeName = "UnityEngine.Rendering.Universal.ScreenSpaceAmbientOcclusion";
        public const string GameRendererPath = "Assets/Settings/PC_Renderer.asset";

        /// <summary>Tipo interno de URP 14 (no es público: se crea por nombre).</summary>
        public const string DecalFeatureTypeName = "UnityEngine.Rendering.Universal.DecalRendererFeature";

        /// <summary>Valor de <c>DecalTechniqueOption.ScreenSpace</c> (Automatic = 0, DBuffer = 1, ScreenSpace = 2).</summary>
        public const int DecalTechniqueScreenSpace = 2;

        /// <summary>Nombres de las features en el orden del contrato E (y LG-04 Aura al final).</summary>
        public static string[] ExpectedFeatureNames()
        {
            return new[] { DecalFeatureName, AtmosferaFeatureName, OutlineFeatureName, ShockFeatureName, VinetaFeatureName, AuraRachaFeatureName, SsaoFeatureName };
        }

        /// <summary>Tipos de las features en el orden del contrato E (y LG-04 Aura al final).</summary>
        public static Type[] ExpectedFeatureTypes()
        {
            return new[]
            {
                DecalFeatureType(),
                typeof(FullScreenPassRendererFeature),
                typeof(SilhouetteOutlineFeature),
                typeof(FullScreenPassRendererFeature),
                typeof(FullScreenPassRendererFeature),
                typeof(FullScreenPassRendererFeature),
                SsaoFeatureType(),
            };
        }

        /// <summary>Tipo interno de URP de la oclusión ambiental.</summary>
        public static Type SsaoFeatureType()
        {
            Type type = typeof(UniversalRendererData).Assembly.GetType(SsaoFeatureTypeName, false);
            if (type == null)
            {
                throw new InvalidOperationException("No se encontró " + SsaoFeatureTypeName + " en URP.");
            }

            return type;
        }

        public static UniversalRendererData Build(ILog log)
        {
            return Build(log, AssetPath, MaterialsFolder);
        }

        /// <summary>Variante con rutas explícitas (los tests trabajan sobre una copia descartable).</summary>
        public static UniversalRendererData Build(ILog log, string assetPath, string materialsFolder)
        {
            if (log == null)
            {
                throw new ArgumentNullException(nameof(log));
            }

            if (string.IsNullOrEmpty(assetPath) || !assetPath.StartsWith("Assets/", StringComparison.Ordinal))
            {
                throw new ArgumentException("La ruta del renderer debe empezar con Assets/: " + assetPath, nameof(assetPath));
            }

            EnsureFolder(ParentOf(assetPath));
            UniversalRendererData data = LoadOrCreate(assetPath, log);
            ConfigureRenderer(data, log);

            List<ScriptableRendererFeature> pool = CollectFeatureSubAssets(assetPath);
            var ordered = new List<ScriptableRendererFeature>(5);
            var specs = CreateSpecs();
            for (int i = 0; i < specs.Length; i++)
            {
                FeatureSpec spec = specs[i];
                ScriptableRendererFeature feature = TakeMatching(pool, spec.Type, spec.Name);
                if (feature == null)
                {
                    feature = (ScriptableRendererFeature)ScriptableObject.CreateInstance(spec.Type);
                    feature.name = spec.Name;
                    AssetDatabase.AddObjectToAsset(feature, data);
                    log.Info("RendererDataBuilder: feature creada '" + spec.Name + "'.");
                }

                spec.Configure(feature, materialsFolder, log);
                EditorUtility.SetDirty(feature);
                ordered.Add(feature);
            }

            // Features ajenas que alguien agregó a mano: se conservan al final (no se borra trabajo de otros).
            foreach (ScriptableRendererFeature extra in data.rendererFeatures)
            {
                if (extra != null && !ordered.Contains(extra))
                {
                    ordered.Add(extra);
                    pool.Remove(extra);
                    log.Warn("RendererDataBuilder: se conserva al final una feature fuera del contrato: '" + extra.name + "'.");
                }
            }

            // Duplicados o huérfanos de corridas anteriores que no quedan en la lista: se quitan del asset.
            foreach (ScriptableRendererFeature orphan in pool)
            {
                log.Warn("RendererDataBuilder: se quita el sub-asset huérfano '" + orphan.name + "'.");
                AssetDatabase.RemoveObjectFromAsset(orphan);
                UnityEngine.Object.DestroyImmediate(orphan, true);
            }

            WriteFeatureList(data, ordered);
            EditorUtility.SetDirty(data);
            AssetDatabase.SaveAssetIfDirty(data);
            data.SetDirty();
            log.Info("RendererDataBuilder: " + assetPath + " listo con " + ordered.Count + " features.");
            return data;
        }

        /// <summary>Técnica configurada en una DecalRendererFeature (lectura por SerializedObject); -1 si no aplica.</summary>
        public static int DecalTechniqueOf(ScriptableRendererFeature feature)
        {
            if (feature == null || feature.GetType() != DecalFeatureType())
            {
                return -1;
            }

            var so = new SerializedObject(feature);
            SerializedProperty technique = so.FindProperty("m_Settings.technique");
            return technique != null ? technique.intValue : -1;
        }

        /// <summary>Tipo interno <c>DecalRendererFeature</c> de URP 14.</summary>
        public static Type DecalFeatureType()
        {
            Type type = typeof(UniversalRendererData).Assembly.GetType(DecalFeatureTypeName, false);
            if (type == null || !typeof(ScriptableRendererFeature).IsAssignableFrom(type))
            {
                throw new InvalidOperationException("No se encontró " + DecalFeatureTypeName + " en URP: ¿cambió la versión del paquete?");
            }

            return type;
        }

        // ------------------------------------------------------------------ renderer

        private static UniversalRendererData LoadOrCreate(string assetPath, ILog log)
        {
            var data = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(assetPath);
            if (data != null)
            {
                return data;
            }

            if (AssetDatabase.LoadMainAssetAtPath(assetPath) != null)
            {
                string message = "RendererDataBuilder: " + assetPath + " existe pero no es un UniversalRendererData; no se pisa.";
                log.Error(message);
                throw new InvalidOperationException(message);
            }

            // Igual que UniversalRenderPipelineAsset.CreateRendererAsset (interno en URP 14).
            data = ScriptableObject.CreateInstance<UniversalRendererData>();
            data.postProcessData = LoadDefaultPostProcessData(log);
            AssetDatabase.CreateAsset(data, assetPath);
            ResourceReloader.ReloadAllNullIn(data, UniversalRenderPipelineAsset.packagePath);
            log.Info("RendererDataBuilder: renderer creado en " + assetPath + ".");
            return data;
        }

        private static void ConfigureRenderer(UniversalRendererData data, ILog log)
        {
            if (data.renderingMode != RenderingMode.ForwardPlus)
            {
                data.renderingMode = RenderingMode.ForwardPlus;
            }

            if (data.intermediateTextureMode != IntermediateTextureMode.Always)
            {
                data.intermediateTextureMode = IntermediateTextureMode.Always;
            }

            if (data.copyDepthMode != CopyDepthMode.AfterOpaques)
            {
                data.copyDepthMode = CopyDepthMode.AfterOpaques;
            }

            if (data.depthPrimingMode != DepthPrimingMode.Disabled)
            {
                data.depthPrimingMode = DepthPrimingMode.Disabled;
            }

#if !UNITY_6000_0_OR_NEWER
            // WP-P4: en URP 17 la propiedad es obsoleta y no hace nada (RenderGraph decide el Native Render Pass).
            if (data.useNativeRenderPass)
            {
                data.useNativeRenderPass = false;
            }
#endif

            if (data.postProcessData == null)
            {
                data.postProcessData = LoadDefaultPostProcessData(log);
            }

            (bool _, bool notReady) = ResourceReloader.TryReloadAllNullIn(data, UniversalRenderPipelineAsset.packagePath);
            if (notReady)
            {
                log.Warn("RendererDataBuilder: el AssetDatabase no estaba listo para recargar los shaders de URP; reintentar.");
            }

            EditorUtility.SetDirty(data);
        }

        private static PostProcessData LoadDefaultPostProcessData(ILog log)
        {
            var post = AssetDatabase.LoadAssetAtPath<PostProcessData>(DefaultPostProcessDataPath);
            if (post == null)
            {
                log.Warn("RendererDataBuilder: no se encontró " + DefaultPostProcessDataPath + "; el renderer queda sin postProcessData.");
            }

            return post;
        }

        // ------------------------------------------------------------------ features

        private sealed class FeatureSpec
        {
            public readonly string Name;
            public readonly Type Type;
            public readonly Action<ScriptableRendererFeature, string, ILog> Configure;

            public FeatureSpec(string name, Type type, Action<ScriptableRendererFeature, string, ILog> configure)
            {
                Name = name;
                Type = type;
                Configure = configure;
            }
        }

        private static FeatureSpec[] CreateSpecs()
        {
            return new[]
            {
                new FeatureSpec(DecalFeatureName, DecalFeatureType(), (f, folder, log) => ConfigureDecal(f, log)),
                new FeatureSpec(AtmosferaFeatureName, typeof(FullScreenPassRendererFeature),
                    (f, folder, log) => ConfigureFullScreen((FullScreenPassRendererFeature)f, folder, AtmosferaMaterial, ScriptableRenderPassInput.Depth, log)),
                new FeatureSpec(OutlineFeatureName, typeof(SilhouetteOutlineFeature),
                    (f, folder, log) => ConfigureOutline((SilhouetteOutlineFeature)f, folder, log)),
                new FeatureSpec(ShockFeatureName, typeof(FullScreenPassRendererFeature),
                    (f, folder, log) => ConfigureFullScreen((FullScreenPassRendererFeature)f, folder, ShockMaterial, ScriptableRenderPassInput.Color, log)),
                new FeatureSpec(VinetaFeatureName, typeof(FullScreenPassRendererFeature),
                    (f, folder, log) => ConfigureFullScreen((FullScreenPassRendererFeature)f, folder, VinetaMaterial, ScriptableRenderPassInput.None, log)),
                // G2b C-16 (PED-W22-01): el grafo del aura no lee el color de la cámara.
                new FeatureSpec(AuraRachaFeatureName, typeof(FullScreenPassRendererFeature),
                    (f, folder, log) => ConfigureFullScreen((FullScreenPassRendererFeature)f, folder, AuraRachaMaterial, ScriptableRenderPassInput.None, log)),
                new FeatureSpec(SsaoFeatureName, SsaoFeatureType(), (f, folder, log) => ConfigureSsao(f, log)),
            };
        }

        private static void ConfigureDecal(ScriptableRendererFeature feature, ILog log)
        {
            var so = new SerializedObject(feature);
            SetEnum(so, "m_Settings.technique", DecalTechniqueScreenSpace, log);
            SetEnum(so, "m_Settings.screenSpaceSettings.normalBlend", 0, log);
            SerializedProperty layers = so.FindProperty("m_Settings.decalLayers");
            if (layers != null)
            {
                layers.boolValue = false;
            }

            so.ApplyModifiedPropertiesWithoutUndo();
            ResourceReloader.TryReloadAllNullIn(feature, UniversalRenderPipelineAsset.packagePath);
            feature.SetActive(true);
        }

        /// <summary>Mismos ajustes que la oclusión del renderer del juego; si no la encuentra, queda con los de fábrica.</summary>
        private static void ConfigureSsao(ScriptableRendererFeature feature, ILog log)
        {
            var game = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(GameRendererPath);
            ScriptableRendererFeature source = null;
            if (game != null)
            {
                foreach (ScriptableRendererFeature candidate in game.rendererFeatures)
                {
                    if (candidate != null && candidate.GetType() == feature.GetType())
                    {
                        source = candidate;
                    }
                }
            }

            if (source != null)
            {
                EditorUtility.CopySerialized(source, feature);
                feature.name = SsaoFeatureName;
            }
            else
            {
                log.Warn("RendererDataBuilder: no hay SSAO en " + GameRendererPath + "; '" + SsaoFeatureName + "' queda de fábrica.");
            }

            ResourceReloader.TryReloadAllNullIn(feature, UniversalRenderPipelineAsset.packagePath);
            feature.SetActive(source == null || source.isActive);
        }

        private static void SetEnum(SerializedObject so, string path, int value, ILog log)
        {
            SerializedProperty property = so.FindProperty(path);
            if (property == null)
            {
                string message = "RendererDataBuilder: no existe la propiedad '" + path + "' en " + so.targetObject.GetType().Name + ".";
                log.Error(message);
                throw new InvalidOperationException(message);
            }

            property.intValue = value;
        }

        private static void ConfigureFullScreen(FullScreenPassRendererFeature feature, string folder, string materialFile,
            ScriptableRenderPassInput requirements, ILog log)
        {
            Material material = LoadMaterial(folder, materialFile);
            feature.passMaterial = material;
            feature.injectionPoint = FullScreenPassRendererFeature.InjectionPoint.BeforeRenderingPostProcessing;
            feature.requirements = requirements;
            feature.passIndex = 0;
            feature.SetActive(material != null);
            if (material == null)
            {
                log.Warn("RendererDataBuilder: falta " + folder + "/" + materialFile + "; '" + feature.name + "' queda desactivada.");
            }
        }

        private static void ConfigureOutline(SilhouetteOutlineFeature feature, string folder, ILog log)
        {
            feature.MarkMaterial = LoadMaterial(folder, OutlineMarkMaterial);
            feature.FillMaterial = LoadMaterial(folder, OutlineFillMaterial);
            feature.MaskMaterial = LoadMaterial(folder, OutlineMaskMaterial);
            feature.HaloMaterial = LoadMaterial(folder, OutlineHaloMaterial);
            feature.PassEvent = RenderPassEvent.BeforeRenderingPostProcessing;
            feature.SetActive(feature.MaterialsReady);
            if (!feature.MaterialsReady)
            {
                log.Warn("RendererDataBuilder: faltan materiales del outline en " + folder + "; '" + feature.name + "' queda desactivada.");
            }
        }

        private static Material LoadMaterial(string folder, string file)
        {
            return AssetDatabase.LoadAssetAtPath<Material>(folder.TrimEnd('/') + "/" + file);
        }

        private static List<ScriptableRendererFeature> CollectFeatureSubAssets(string assetPath)
        {
            var result = new List<ScriptableRendererFeature>();
            foreach (UnityEngine.Object asset in AssetDatabase.LoadAllAssetsAtPath(assetPath))
            {
                if (asset is ScriptableRendererFeature feature && !AssetDatabase.IsMainAsset(asset))
                {
                    result.Add(feature);
                }
            }

            return result;
        }

        private static ScriptableRendererFeature TakeMatching(List<ScriptableRendererFeature> pool, Type type, string name)
        {
            for (int i = 0; i < pool.Count; i++)
            {
                ScriptableRendererFeature candidate = pool[i];
                if (candidate.GetType() == type && candidate.name == name)
                {
                    pool.RemoveAt(i);
                    return candidate;
                }
            }

            return null;
        }

        private static void WriteFeatureList(UniversalRendererData data, List<ScriptableRendererFeature> ordered)
        {
            var so = new SerializedObject(data);
            SerializedProperty features = so.FindProperty("m_RendererFeatures");
            SerializedProperty map = so.FindProperty("m_RendererFeatureMap");
            if (features == null || map == null)
            {
                throw new InvalidOperationException("RendererDataBuilder: no se encontraron m_RendererFeatures / m_RendererFeatureMap.");
            }

            features.arraySize = ordered.Count;
            map.arraySize = ordered.Count;
            for (int i = 0; i < ordered.Count; i++)
            {
                features.GetArrayElementAtIndex(i).objectReferenceValue = ordered[i];
                AssetDatabase.TryGetGUIDAndLocalFileIdentifier(ordered[i], out string _, out long localId);
                map.GetArrayElementAtIndex(i).longValue = localId;
            }

            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // ------------------------------------------------------------------ carpetas

        private static string ParentOf(string assetPath)
        {
            return Path.GetDirectoryName(assetPath).Replace('\\', '/');
        }

        /// <summary>Crea la cadena de carpetas (bajo Assets/) que falte.</summary>
        internal static void EnsureFolder(string folder)
        {
            folder = folder.TrimEnd('/');
            if (AssetDatabase.IsValidFolder(folder))
            {
                return;
            }

            string parent = ParentOf(folder);
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(folder));
        }
    }
}
