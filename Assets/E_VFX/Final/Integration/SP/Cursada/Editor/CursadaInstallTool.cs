// VFXFinal · WP-28 · efectos de cursada (U-03) · herramienta del editor (Assembly-CSharp-Editor, sin asmdef)
using System;
using System.Collections.Generic;
using System.IO;
using DaVinci.VFXFinal.Cursada.Catalog;
using DaVinci.VFXFinal.Cursada.View;
using DaVinci.VFXFinal.Rendering;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.VFX;

namespace DaVinci.VFXFinal.Integration.SP.Cursada.Editor
{
    /// <summary>
    /// Paso de Unity de WP-28 (idempotente, manual): agrega las dos pasadas de pantalla completa de la cursada
    /// (Pixelado y Dither, inactivas) al renderer de efectos de los assets de URP del proyecto (G2b C-27) y escribe
    /// <c>Assets/E_VFX/Cursada/Resources/VFXF_CursadaBinding.asset</c> con las referencias a los assets portados.
    /// No corre solo: se invoca desde el menú <c>VFXFinal/Cursada/Instalar</c> o desde <see cref="Install"/>.
    /// </summary>
    public static class CursadaInstallTool
    {
        public const string BindingPath = CursadaCatalog.Root + "Resources/VFXF_CursadaBinding.asset";
        public const string WiperMaskPath = CursadaCatalog.Root + "Materials/VFXF_Cursada_WiperMask.mat";
        public const string PixelFeatureName = "VFXF_Cursada_Pixelado";
        public const string DitherFeatureName = "VFXF_Cursada_Dither";

        [MenuItem("VFXFinal/Cursada/Instalar")]
        public static void InstallMenu()
        {
            string report = Install();
            Debug.Log("[VFXFinal] Cursada instalada.\n" + report);
        }

        /// <summary>Corre el paso completo y devuelve un resumen de lo hecho.</summary>
        public static string Install()
        {
            var lines = new List<string>();
            EnsureFolder(CursadaCatalog.Root + "Resources");
            EnsureFolder(CursadaCatalog.Root + "Materials");

            CursadaBindingAsset binding = AssetDatabase.LoadAssetAtPath<CursadaBindingAsset>(BindingPath);
            if (binding == null)
            {
                binding = ScriptableObject.CreateInstance<CursadaBindingAsset>();
                AssetDatabase.CreateAsset(binding, BindingPath);
            }

            binding.PixelateMaterial = Load<Material>(CursadaCatalog.PathPixelateMaterial, lines);
            binding.DitherMaterial = Load<Material>(CursadaCatalog.PathDitherMaterial, lines);
            binding.SnowGround = Load<Material>(CursadaCatalog.PathSnowGround, lines);
            binding.SnowVehicle = Load<Material>(CursadaCatalog.PathSnowVehicle, lines);
            binding.Windshield = Load<Material>(CursadaCatalog.PathWindshield, lines);
            binding.PatrolLights = Load<Material>(CursadaCatalog.PathPatrolLights, lines);
            binding.FogOuter = Load<Material>(CursadaCatalog.PathFogOuter, lines);
            binding.FogInner = Load<Material>(CursadaCatalog.PathFogInner, lines);
            binding.Water = Load<Material>(CursadaCatalog.PathWater, lines);
            binding.OutlineGeometry = Load<Material>(CursadaCatalog.PathOutlineGeometry, lines);
            binding.OutlinePost = Load<Material>(CursadaCatalog.PathOutlinePost, lines);
            binding.SnowParticles = Load<Material>(CursadaCatalog.PathSnowParticles, lines);
            binding.TracksEffect = Load<VisualEffectAsset>(CursadaCatalog.PathTracksEffect, lines);
            binding.FogParticlesPrefab = Load<GameObject>(CursadaCatalog.PathFogParticles, lines);
            binding.FogDomeMesh = LoadMesh(CursadaCatalog.PathFogDome, lines);
            binding.WiperMask = EnsureWiperMask(lines);

            var datas = new List<ScriptableRendererData>();
            var pixels = new List<FullScreenPassRendererFeature>();
            var dithers = new List<FullScreenPassRendererFeature>();
            foreach (ScriptableRendererData data in CollectRendererDatas())
            {
                FullScreenPassRendererFeature pixel = EnsureFeature(data, PixelFeatureName, binding.PixelateMaterial);
                FullScreenPassRendererFeature dither = EnsureFeature(data, DitherFeatureName, binding.DitherMaterial);
                datas.Add(data);
                pixels.Add(pixel);
                dithers.Add(dither);
                lines.Add("renderer " + AssetDatabase.GetAssetPath(data) + ": pasadas listas (inactivas)");
            }

            if (datas.Count == 0)
            {
                lines.Add("FALTA: el renderer " + ProjectRenderingProfile.EffectsRendererName + " en los assets de URP (correr GenerateAll)");
            }

            binding.RendererDatas = datas.ToArray();
            binding.PixelateFeatures = pixels.ToArray();
            binding.DitherFeatures = dithers.ToArray();
            EditorUtility.SetDirty(binding);
            AssetDatabase.SaveAssets();
            lines.Add("binding: " + BindingPath);
            return string.Join("\n", lines);
        }

        /// <summary>
        /// El renderer de efectos (<see cref="ProjectRenderingProfile.EffectsRendererName"/>) de los assets de URP de la
        /// configuración gráfica y de cada nivel de calidad, sin repetir. G2b C-27: sólo ése, que es el que
        /// <c>SpCameraBinder</c> pone en la cámara del juego; los renderers del legado (<c>PC_Renderer</c>,
        /// <c>Mobile_Renderer</c>) no se tocan: su huella la vigila <c>UrpLegacyTouchTests</c> (toque declarado T-3) y
        /// <c>RendererDataBuilder</c> conserva al final las features ajenas al regenerar el de efectos.
        /// </summary>
        public static List<ScriptableRendererData> CollectRendererDatas()
        {
            var result = new List<ScriptableRendererData>();
            var seen = new HashSet<UnityEngine.Object>();
            var assets = new List<RenderPipelineAsset> { GraphicsSettings.defaultRenderPipeline };
            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                assets.Add(QualitySettings.GetRenderPipelineAssetAt(i));
            }

            foreach (RenderPipelineAsset asset in assets)
            {
                if (!(asset is UniversalRenderPipelineAsset urp) || !seen.Add(urp))
                {
                    continue;
                }

                var so = new SerializedObject(urp);
                SerializedProperty list = so.FindProperty("m_RendererDataList");
                for (int i = 0; list != null && i < list.arraySize; i++)
                {
                    var data = list.GetArrayElementAtIndex(i).objectReferenceValue as ScriptableRendererData;
                    if (data != null && data.name == ProjectRenderingProfile.EffectsRendererName && seen.Add(data))
                    {
                        result.Add(data);
                    }
                }
            }

            return result;
        }

        /// <summary>Agrega (o devuelve, si ya está) una FullScreenPassRendererFeature inactiva al final del renderer.</summary>
        public static FullScreenPassRendererFeature EnsureFeature(ScriptableRendererData data, string name, Material material)
        {
            FullScreenPassRendererFeature feature = null;
            foreach (ScriptableRendererFeature existing in data.rendererFeatures)
            {
                if (existing is FullScreenPassRendererFeature found && found.name == name)
                {
                    feature = found;
                    break;
                }
            }

            if (feature == null)
            {
                feature = ScriptableObject.CreateInstance<FullScreenPassRendererFeature>();
                feature.name = name;
                AssetDatabase.AddObjectToAsset(feature, data);
                AppendFeature(data, feature);
            }

            feature.passMaterial = material;
            feature.passIndex = 0;
            feature.injectionPoint = FullScreenPassRendererFeature.InjectionPoint.AfterRenderingPostProcessing;
            feature.fetchColorBuffer = true;
            feature.requirements = ScriptableRenderPassInput.Color;
            feature.SetActive(false);
            EditorUtility.SetDirty(feature);
            EditorUtility.SetDirty(data);
            AssetDatabase.SaveAssetIfDirty(data);
            return feature;
        }

        private static void AppendFeature(ScriptableRendererData data, ScriptableRendererFeature feature)
        {
            var so = new SerializedObject(data);
            SerializedProperty features = so.FindProperty("m_RendererFeatures");
            SerializedProperty map = so.FindProperty("m_RendererFeatureMap");
            if (features == null || map == null)
            {
                throw new InvalidOperationException("CursadaInstallTool: no se encontraron m_RendererFeatures / m_RendererFeatureMap.");
            }

            AssetDatabase.TryGetGUIDAndLocalFileIdentifier(feature, out string _, out long localId);
            int index = features.arraySize;
            features.arraySize = index + 1;
            map.arraySize = index + 1;
            features.GetArrayElementAtIndex(index).objectReferenceValue = feature;
            map.GetArrayElementAtIndex(index).longValue = localId;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Material EnsureWiperMask(List<string> lines)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(WiperMaskPath);
            if (mat != null)
            {
                return mat;
            }

            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null)
            {
                lines.Add("AVISO: no se encontró Universal Render Pipeline/Unlit; el brazo del limpiaparabrisas no tendrá material.");
                return null;
            }

            mat = new Material(shader) { name = "VFXF_Cursada_WiperMask" };
            mat.SetColor("_BaseColor", Color.white);
            AssetDatabase.CreateAsset(mat, WiperMaskPath);
            return mat;
        }

        private static T Load<T>(string path, List<string> lines) where T : UnityEngine.Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                lines.Add("FALTA: " + path);
            }

            return asset;
        }

        private static Mesh LoadMesh(string path, List<string> lines)
        {
            foreach (UnityEngine.Object sub in AssetDatabase.LoadAllAssetsAtPath(path))
            {
                if (sub is Mesh mesh)
                {
                    return mesh;
                }
            }

            lines.Add("FALTA (malla): " + path);
            return null;
        }

        private static void EnsureFolder(string folder)
        {
            folder = folder.TrimEnd('/');
            if (AssetDatabase.IsValidFolder(folder))
            {
                return;
            }

            string parent = Path.GetDirectoryName(folder).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(folder));
        }
    }
}
