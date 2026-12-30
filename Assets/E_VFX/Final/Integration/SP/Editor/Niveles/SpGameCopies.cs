// VFXFinal · visibilidad en el juego · contrato v2-SP
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.Integration.SP.Niveles
{
    /// <summary>
    /// Copias "de juego" de assets compartidos con el showcase: copia el original (conservando el GUID de la copia si ya
    /// existe), le aplica los valores del juego y arma los prefabs cuyas referencias apuntan a las copias (incluidos los
    /// prefabs que un prefab referencia). El original no se toca. No sabe de efectos: eso es <see cref="SpVisibilityBuilder"/>.
    /// </summary>
    public sealed class SpGameCopies
    {
        public const string Suffix = "_SP";

        private readonly SpNivelesReport _report;
        private readonly Dictionary<Object, Object> _remap = new Dictionary<Object, Object>();
        private readonly Dictionary<string, GameObject> _prefabs = new Dictionary<string, GameObject>(StringComparer.Ordinal);

        public SpGameCopies(SpNivelesReport report)
        {
            _report = report ?? throw new ArgumentNullException(nameof(report));
        }

        /// <summary>Copia de un ScriptableObject en <paramref name="folder"/>; null si no está el original.</summary>
        public T Asset<T>(string sourcePath, string folder, Action<T> apply) where T : ScriptableObject
        {
            var source = AssetDatabase.LoadAssetAtPath<T>(sourcePath);
            if (source == null)
            {
                _report.Miss("copia de juego: no existe " + sourcePath);
                return null;
            }

            string name = Path.GetFileNameWithoutExtension(sourcePath) + Suffix;
            string path = folder + "/" + name + ".asset";
            var copy = AssetDatabase.LoadAssetAtPath<T>(path);
            if (copy == null)
            {
                SpNivelesAssets.EnsureFolder(folder);
                copy = ScriptableObject.CreateInstance<T>();
                EditorUtility.CopySerialized(source, copy);
                copy.name = name;
                AssetDatabase.CreateAsset(copy, path);
            }
            else
            {
                EditorUtility.CopySerialized(source, copy);
                copy.name = name;
            }

            apply?.Invoke(copy);
            EditorUtility.SetDirty(copy);
            _remap[source] = copy;
            _report.Line("copia de juego " + path);
            return copy;
        }

        /// <summary>Copia de un material en <paramref name="folder"/> con el prefijo VFXF_; null si no está el original.</summary>
        public Material Material(string sourcePath, string folder, Action<Material> apply)
        {
            var source = AssetDatabase.LoadAssetAtPath<Material>(sourcePath);
            if (source == null)
            {
                _report.Miss("copia de juego: no existe " + sourcePath);
                return null;
            }

            string stem = Path.GetFileNameWithoutExtension(sourcePath);
            string name = (stem.StartsWith("VFXF_", StringComparison.Ordinal) ? stem : "VFXF_" + stem) + Suffix;
            string path = folder + "/" + name + ".mat";
            var copy = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (copy == null)
            {
                SpNivelesAssets.EnsureFolder(folder);
                copy = new Material(source) { name = name };
                AssetDatabase.CreateAsset(copy, path);
            }
            else
            {
                copy.shader = source.shader;
                copy.CopyPropertiesFromMaterial(source);
            }

            apply?.Invoke(copy);
            // CopyPropertiesFromMaterial no lleva la cola: sin esto un transparente queda como opaco y la atmósfera lo recorta.
            copy.renderQueue = source.renderQueue;
            EditorUtility.SetDirty(copy);
            _remap[source] = copy;
            _report.Line("copia de juego " + path);
            return copy;
        }

        /// <summary>
        /// Prefab <c>&lt;nombre&gt;_SP</c> con las referencias cambiadas a las copias; <paramref name="extra"/> ajusta lo que no
        /// es una referencia (antes de guardar). Siempre lo escribe, haya o no referencias que cambiar.
        /// </summary>
        public GameObject Prefab(string sourcePath, string folder, Action<GameObject> extra = null)
        {
            if (_prefabs.TryGetValue(sourcePath, out GameObject done))
            {
                return done;
            }

            if (AssetDatabase.LoadAssetAtPath<GameObject>(sourcePath) == null)
            {
                _report.Miss("copia de juego: no existe " + sourcePath);
                return null;
            }

            _prefabs[sourcePath] = null;   // corta ciclos
            string path = folder + "/" + Path.GetFileNameWithoutExtension(sourcePath) + Suffix + ".prefab";
            SpNivelesAssets.EnsureFolder(folder);
            GameObject root = PrefabUtility.LoadPrefabContents(sourcePath);
            try
            {
                foreach (Component component in root.GetComponentsInChildren<Component>(true))
                {
                    if (component != null && !(component is Transform))
                    {
                        Remap(component, sourcePath, folder);
                    }
                }

                extra?.Invoke(root);
                GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, path);
                _prefabs[sourcePath] = saved;
                _report.Line("prefab de juego " + path);
                return saved;
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private void Remap(Component component, string sourcePath, string folder)
        {
            var serialized = new SerializedObject(component);
            SerializedProperty property = serialized.GetIterator();
            bool changed = false;
            while (property.Next(true))
            {
                if (property.propertyType != SerializedPropertyType.ObjectReference || property.name == "m_Script"
                    || property.name == "m_GameObject")
                {
                    continue;
                }

                Object value = property.objectReferenceValue;
                if (value == null)
                {
                    continue;
                }

                Object replacement = Replacement(value, sourcePath, folder);
                if (replacement != null)
                {
                    property.objectReferenceValue = replacement;
                    changed = true;
                }
            }

            if (changed)
            {
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private Object Replacement(Object value, string sourcePath, string folder)
        {
            if (_remap.TryGetValue(value, out Object copy))
            {
                return copy;
            }

            string path = AssetDatabase.GetAssetPath(value);
            if (string.IsNullOrEmpty(path) || path == sourcePath || !path.StartsWith(SpNivelesAssets.ViewPrefabsFolder + "/", StringComparison.Ordinal)
                || !path.EndsWith(".prefab", StringComparison.Ordinal) || !DependsOnCopies(path))
            {
                return null;
            }

            GameObject variant = Prefab(path, folder);
            if (variant == null)
            {
                return null;
            }

            if (value is GameObject)
            {
                return variant;
            }

            return value is Component component ? variant.GetComponent(component.GetType()) : null;
        }

        private bool DependsOnCopies(string prefabPath)
        {
            foreach (string dependency in AssetDatabase.GetDependencies(prefabPath, true))
            {
                foreach (Object source in _remap.Keys)
                {
                    if (AssetDatabase.GetAssetPath(source) == dependency)
                    {
                        return true;
                    }
                }
            }

            return false;
        }
    }
}
