// VFXFinal · WP-P4 · contrato v2-SP (antes WP-17 · contrato v1)
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Rendering;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace DaVinci.VFXFinal.Editor.Rendering
{
    /// <summary>
    /// Toque declarado T-3 (anexo D, 8): agrega <c>VFXFinal_Renderer</c> AL FINAL de <c>m_RendererDataList</c> de cada
    /// asset de URP del <see cref="ProjectRenderingProfile"/> detectado (StrategicPoint: <c>PC_RPAsset</c> y
    /// <c>Mobile_RPAsset</c>; Fase 1: <c>URP-HighFidelity</c>), por SerializedObject. Nunca se edita el YAML a mano.
    /// <para>Garantías, verificadas después de guardar (si alguna falla, lanza):</para>
    /// <list type="bullet">
    /// <item>las entradas que ya estaban siguen en su lugar y con el mismo objeto (el índice 0 no cambia);</item>
    /// <item>la lista crece exactamente en uno, y la entrada nueva es el renderer de efectos;</item>
    /// <item><c>m_DefaultRendererIndex</c> y todos los demás campos serializados del asset quedan iguales;</item>
    /// <item>el renderer queda resoluble por nombre (una sola entrada con ese nombre).</item>
    /// </list>
    /// Idempotente: si el renderer ya está (una vez), no escribe nada. El índice NO es un número fijo: el que haga falta
    /// se pide a <see cref="RendererIndexResolver"/>. Reversión: quitar la última entrada de la lista de cada asset.
    /// </summary>
    public static class UrpAssetPatcher
    {
        public const string RendererListProperty = "m_RendererDataList";
        public const string DefaultRendererIndexProperty = "m_DefaultRendererIndex";

        /// <summary>
        /// Índice del renderer de efectos en el asset de URP ACTIVO, resuelto por nombre; -1 si todavía no está.
        /// Se conserva el nombre de Fase 1 (antes devolvía un 2 fijo) para no romper a quien lo lee.
        /// </summary>
        public static int RendererIndex => RendererIndexResolver.ResolveEffectsRenderer();

        /// <summary>Perfil del proyecto abierto según los assets de URP que existen; null si no se reconoce.</summary>
        public static ProjectRenderingProfile DetectProfile()
        {
            return ProjectRenderingProfile.Detect(path => AssetDatabase.LoadMainAssetAtPath(path) is UniversalRenderPipelineAsset);
        }

        /// <summary>Parchea todos los assets de URP del perfil detectado con el renderer de efectos del proyecto.</summary>
        public static void Apply(ILog log)
        {
            if (log == null)
            {
                throw new ArgumentNullException(nameof(log));
            }

            ProjectRenderingProfile profile = DetectProfile();
            if (profile == null)
            {
                Fail(log, "no se reconoce el proyecto: no están los assets de URP de ningún ProjectRenderingProfile "
                    + "(StrategicPoint: PC_RPAsset + Mobile_RPAsset; Fase 1: URP-HighFidelity).");
            }

            Apply(log, profile, RendererDataBuilder.AssetPath);
        }

        /// <summary>Parchea cada asset de <paramref name="profile"/>; devuelve el índice resuelto en cada uno.</summary>
        public static IReadOnlyList<int> Apply(ILog log, ProjectRenderingProfile profile, string rendererPath)
        {
            if (log == null)
            {
                throw new ArgumentNullException(nameof(log));
            }

            if (profile == null)
            {
                throw new ArgumentNullException(nameof(profile));
            }

            var indices = new List<int>(profile.Targets.Count);
            for (int i = 0; i < profile.Targets.Count; i++)
            {
                indices.Add(Apply(log, profile.Targets[i].AssetPath, rendererPath));
            }

            return indices;
        }

        /// <summary>
        /// Variante con rutas explícitas (los tests trabajan sobre copias). Devuelve el índice donde quedó el renderer,
        /// que es el largo que tenía la lista antes (o su posición actual si ya estaba).
        /// </summary>
        public static int Apply(ILog log, string urpAssetPath, string rendererPath)
        {
            if (log == null)
            {
                throw new ArgumentNullException(nameof(log));
            }

            var urp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(urpAssetPath);
            if (urp == null)
            {
                Fail(log, "no se encontró el asset de URP en " + urpAssetPath + ".");
            }

            var renderer = AssetDatabase.LoadAssetAtPath<ScriptableRendererData>(rendererPath);
            if (renderer == null)
            {
                Fail(log, "no se encontró el renderer en " + rendererPath + " (correr antes RendererDataBuilder.Build).");
            }

            var so = new SerializedObject(urp);
            SerializedProperty list = so.FindProperty(RendererListProperty);
            if (list == null || !list.isArray)
            {
                Fail(log, "el asset " + urpAssetPath + " no tiene " + RendererListProperty + ".");
            }

            UnityEngine.Object[] before = Entries(list);
            if (before.Length == 0 || before[0] == null)
            {
                Fail(log, urpAssetPath + " no tiene renderer en el índice 0; no se parchea un asset roto.");
            }

            int present = RendererLookup.NotFound;
            int occurrences = 0;
            for (int i = 0; i < before.Length; i++)
            {
                if (before[i] == renderer)
                {
                    present = occurrences == 0 ? i : present;
                    occurrences++;
                }
                else if (before[i] != null && before[i].name == renderer.name)
                {
                    Fail(log, "el índice " + i + " de " + urpAssetPath + " lo ocupa otro renderer llamado '" + renderer.name
                        + "'; la resolución por nombre sería ambigua (revisar a mano).");
                }
            }

            if (occurrences > 1)
            {
                Fail(log, "el renderer aparece " + occurrences + " veces en " + urpAssetPath + "; no se corrige solo (revisar a mano).");
            }

            if (occurrences == 1)
            {
                log.Info("UrpAssetPatcher: '" + renderer.name + "' ya está en el índice " + present + " de " + urpAssetPath + "; sin cambios.");
                return present;
            }

            int defaultIndexBefore = IntOf(so, DefaultRendererIndexProperty);
            string othersBefore = FingerprintExcept(so, RendererListProperty);
            int index = before.Length;

            list.arraySize = index + 1;
            list.GetArrayElementAtIndex(index).objectReferenceValue = renderer;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(urp);
            AssetDatabase.SaveAssetIfDirty(urp);

            Verify(log, urpAssetPath, urp, renderer, before, index, defaultIndexBefore, othersBefore);
            log.Info("UrpAssetPatcher: '" + renderer.name + "' agregado al final de " + urpAssetPath + " (índice " + index
                + ", resuelto por nombre).");
            return index;
        }

        /// <summary>Una línea por asset del perfil con el índice resuelto por nombre (para el reporte del pipeline).</summary>
        public static IReadOnlyList<string> Describe(ProjectRenderingProfile profile, string rendererName)
        {
            var lines = new List<string>();
            if (profile == null)
            {
                lines.Add("sin perfil de render reconocido");
                return lines;
            }

            for (int i = 0; i < profile.Targets.Count; i++)
            {
                UrpRendererTarget target = profile.Targets[i];
                var urp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(target.AssetPath);
                RendererLookup lookup = RendererIndexResolver.Find(urp, rendererName);
                lines.Add(target.AssetPath + ": '" + rendererName + "' "
                    + (lookup.IsUnique ? "en el índice " + lookup.Index : "NO resuelto (" + lookup + ")")
                    + " de " + lookup.Count + " (resuelto por nombre)");
            }

            return lines;
        }

        /// <summary>Renderer de la lista del asset de URP en <paramref name="index"/>; null si no existe. Para tests.</summary>
        public static ScriptableRendererData RendererAt(string urpAssetPath, int index)
        {
            SerializedProperty list = ListOf(urpAssetPath);
            if (list == null || index < 0 || index >= list.arraySize)
            {
                return null;
            }

            return list.GetArrayElementAtIndex(index).objectReferenceValue as ScriptableRendererData;
        }

        /// <summary>Cantidad de renderers del asset de URP; -1 si no se encuentra. Para tests.</summary>
        public static int RendererCount(string urpAssetPath)
        {
            SerializedProperty list = ListOf(urpAssetPath);
            return list != null ? list.arraySize : -1;
        }

        /// <summary>
        /// Huella textual de todos los campos serializados del objeto salvo <paramref name="excludedPath"/> (y sus
        /// hijos). Sirve para probar que el parche no tocó otro campo. Las referencias se escriben como GUID + id local.
        /// </summary>
        public static string FingerprintExcept(SerializedObject so, string excludedPath)
        {
            if (so == null)
            {
                throw new ArgumentNullException(nameof(so));
            }

            var text = new StringBuilder();
            SerializedProperty iterator = so.GetIterator();
            bool enterChildren = true;
            while (iterator.Next(enterChildren))
            {
                string path = iterator.propertyPath;
                if (path == excludedPath || path.StartsWith(excludedPath + ".", StringComparison.Ordinal))
                {
                    enterChildren = false;
                    continue;
                }

                enterChildren = true;
                text.Append(path).Append('=').Append(ValueOf(iterator)).Append('\n');
            }

            return text.ToString();
        }

        // ------------------------------------------------------------------ ayudas

        private static void Verify(ILog log, string urpAssetPath, UniversalRenderPipelineAsset urp, ScriptableRendererData renderer,
            UnityEngine.Object[] before, int index, int defaultIndexBefore, string othersBefore)
        {
            var check = new SerializedObject(urp);
            UnityEngine.Object[] after = Entries(check.FindProperty(RendererListProperty));
            if (after.Length != before.Length + 1)
            {
                Fail(log, "verificación fallida en " + urpAssetPath + ": la lista tiene " + after.Length + " entradas; se esperaban "
                    + (before.Length + 1) + ".");
            }

            for (int i = 0; i < before.Length; i++)
            {
                if (after[i] != before[i])
                {
                    Fail(log, "verificación fallida en " + urpAssetPath + ": cambió la entrada " + i + " (renderer propio del proyecto).");
                }
            }

            if (after[index] != renderer)
            {
                Fail(log, "verificación fallida en " + urpAssetPath + ": la entrada " + index + " no es '" + renderer.name + "'.");
            }

            if (IntOf(check, DefaultRendererIndexProperty) != defaultIndexBefore)
            {
                Fail(log, "verificación fallida en " + urpAssetPath + ": cambió " + DefaultRendererIndexProperty + ".");
            }

            if (FingerprintExcept(check, RendererListProperty) != othersBefore)
            {
                Fail(log, "verificación fallida en " + urpAssetPath + ": cambió otro campo además de " + RendererListProperty + ".");
            }

            RendererLookup lookup = RendererIndexResolver.Find(urp, renderer.name);
            if (!lookup.IsUnique || lookup.Index != index)
            {
                Fail(log, "verificación fallida en " + urpAssetPath + ": la búsqueda por nombre da " + lookup + ", se esperaba el índice "
                    + index + ".");
            }
        }

        private static UnityEngine.Object[] Entries(SerializedProperty list)
        {
            if (list == null)
            {
                return Array.Empty<UnityEngine.Object>();
            }

            var entries = new UnityEngine.Object[list.arraySize];
            for (int i = 0; i < entries.Length; i++)
            {
                entries[i] = list.GetArrayElementAtIndex(i).objectReferenceValue;
            }

            return entries;
        }

        private static SerializedProperty ListOf(string urpAssetPath)
        {
            var urp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(urpAssetPath);
            return urp != null ? new SerializedObject(urp).FindProperty(RendererListProperty) : null;
        }

        private static int IntOf(SerializedObject so, string path)
        {
            SerializedProperty property = so.FindProperty(path);
            return property != null ? property.intValue : int.MinValue;
        }

        private static string ValueOf(SerializedProperty property)
        {
            switch (property.propertyType)
            {
                case SerializedPropertyType.Integer:
                case SerializedPropertyType.ArraySize:
                case SerializedPropertyType.LayerMask:
                case SerializedPropertyType.Character:
                    return property.longValue.ToString(CultureInfo.InvariantCulture);
                case SerializedPropertyType.Enum:
                    return property.intValue.ToString(CultureInfo.InvariantCulture);
                case SerializedPropertyType.Boolean:
                    return property.boolValue ? "1" : "0";
                case SerializedPropertyType.Float:
                    return property.doubleValue.ToString("R", CultureInfo.InvariantCulture);
                case SerializedPropertyType.String:
                    return property.stringValue;
                case SerializedPropertyType.ObjectReference:
                    return Reference(property.objectReferenceValue);
                default:
                    return property.propertyType.ToString();
            }
        }

        private static string Reference(UnityEngine.Object target)
        {
            if (target == null)
            {
                return "null";
            }

            return AssetDatabase.TryGetGUIDAndLocalFileIdentifier(target, out string guid, out long localId)
                ? guid + ":" + localId.ToString(CultureInfo.InvariantCulture)
                : "sin-guid:" + target.name;
        }

        private static void Fail(ILog log, string message)
        {
            string full = "UrpAssetPatcher: " + message;
            log.Error(full);
            throw new InvalidOperationException(full);
        }
    }
}
