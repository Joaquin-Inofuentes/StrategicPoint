// VFXFinal · WP-25 · contrato v2-SP
using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.Integration.SP.Niveles
{
    /// <summary>
    /// Rutas y ayudas de assets de la herramienta de niveles (WP-25). Escribe sólo en carpetas de WP-25
    /// (<c>Data/Game/Profiles/LevelEffectProfile_*</c>, <c>Data/Game/Bridge/**</c>); el prefab raíz de WP-13 se toca sólo
    /// desde <see cref="SpRootWiring"/>, con su propio menú (PED-W25-03). Los assets que ya existen se actualizan en el lugar
    /// (conservan el GUID).
    /// </summary>
    public static class SpNivelesAssets
    {
        public const string FinalRoot = "Assets/E_VFX/Final";
        public const string ProfilesFolder = FinalRoot + "/Data/Game/Profiles";
        public const string BridgeFolder = FinalRoot + "/Data/Game/Bridge";
        public const string SwapMaterialsFolder = BridgeFolder + "/Materials";
        public const string SurfaceRulesPath = BridgeFolder + "/VFXF_SurfaceRules_SP.asset";
        public const string SwapTablePath = BridgeFolder + "/VFXF_PrefabSwap_SP.asset";
        public const string SpRootPrefabPath = FinalRoot + "/Integration/SP/Resources/VFXFinal/SpRoot.prefab";
        public const string InstallersFolder = FinalRoot + "/Data/Installers";
        public const string ViewPrefabsFolder = FinalRoot + "/Prefabs";
        public const string ShadersFolder = FinalRoot + "/Shaders";
        public const string GamePrefabsFolder = "Assets/_Project/Prefabs";
        public const string ProfilePrefix = "LevelEffectProfile_";

        /// <summary>Crea la carpeta (y las de arriba) si falta.</summary>
        public static void EnsureFolder(string folder)
        {
            string[] parts = folder.Replace('\\', '/').Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, parts[i]);
                }

                current = next;
            }
        }

        /// <summary>El asset de esa ruta, o uno nuevo creado ahí.</summary>
        public static T LoadOrCreate<T>(string path, out bool created) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            created = asset == null;
            if (!created)
            {
                return asset;
            }

            EnsureFolder(Path.GetDirectoryName(path));
            asset = ScriptableObject.CreateInstance<T>();
            asset.name = Path.GetFileNameWithoutExtension(path);
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        /// <summary>
        /// El asset de tipo <typeparamref name="T"/> cuyo archivo se llama exactamente <paramref name="assetName"/> (sin
        /// extensión) dentro de <paramref name="searchFolder"/>; si hay varios, el que está bajo
        /// <paramref name="preferredFolder"/>. null si no hay ninguno.
        /// </summary>
        public static T FindByExactName<T>(string assetName, string searchFolder, string preferredFolder) where T : Object
        {
            if (string.IsNullOrEmpty(assetName) || !AssetDatabase.IsValidFolder(searchFolder))
            {
                return null;
            }

            T found = null;
            foreach (string guid in AssetDatabase.FindAssets(assetName, new[] { searchFolder }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!string.Equals(Path.GetFileNameWithoutExtension(path), assetName, StringComparison.Ordinal))
                {
                    continue;
                }

                var asset = AssetDatabase.LoadAssetAtPath<T>(path);
                if (asset == null)
                {
                    continue;
                }

                if (preferredFolder != null && path.StartsWith(preferredFolder + "/", StringComparison.Ordinal))
                {
                    return asset;
                }

                found = found != null ? found : asset;
            }

            return found;
        }
    }
}
