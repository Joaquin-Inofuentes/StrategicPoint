// VFXFinal · WP-P3 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.ShaderGraph.Internal;
using UnityEditor.VFX;
using UnityEngine;

namespace DaVinci.VFXFinal.GraphAuthoring
{
    /// <summary>Acceso a los internos de VFX Graph 14.0.8 y 17.6 (InternalsVisibleTo). Nada de esto sale en firmas públicas.
    /// Lo que difiere entre las dos versiones está en <see cref="VfxCompat"/>. Sin estado estático: la lista de bloques sale
    /// de <c>TypeCache</c>, que ya la guarda Unity.</summary>
    internal static class VfxInternals
    {
        const BindingFlags AnyInstance = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        /// <summary>Clase de bloque por nombre simple, sin distinguir mayúsculas (la primera que da TypeCache).</summary>
        internal static Type BlockType(string name)
        {
            foreach (var t in TypeCache.GetTypesDerivedFrom<VFXBlock>())
                if (!t.IsAbstract && !t.IsGenericType && string.Equals(t.Name, name, StringComparison.OrdinalIgnoreCase)) return t;
            return null;
        }

        internal static IEnumerable<Type> AllBlockTypes()
        {
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var list = new List<Type>();
            foreach (var t in TypeCache.GetTypesDerivedFrom<VFXBlock>())
                if (!t.IsAbstract && !t.IsGenericType && seen.Add(t.Name)) list.Add(t);
            return list;
        }

        /// <summary>Fija un setting (campo [VFXSetting]) por nombre, sin distinguir mayúsculas; convierte texto a enum.
        /// Si el campo no está en la clase del modelo se busca entre los settings que el modelo declara por
        /// <c>GetSettings</c>: en VFX Graph 17.6 la salida compuesta guarda parte de los suyos en sus rasgos (topología y
        /// shading: "primitiveType", "MeshCount", "shaderGraph"...).</summary>
        internal static void ApplySetting(VFXModel model, string name, object value)
        {
            FieldInfo field = null;
            for (var t = model.GetType(); t != null && field == null; t = t.BaseType)
                field = t.GetFields(AnyInstance | BindingFlags.DeclaredOnly).FirstOrDefault(f => string.Equals(f.Name, name, StringComparison.OrdinalIgnoreCase));
            if (field == null)
                foreach (var s in model.GetSettings(true))
                    if (s.valid && string.Equals(s.field.Name, name, StringComparison.OrdinalIgnoreCase)) { field = s.field; break; }
            if (field == null || !field.IsDefined(typeof(VFXSettingAttribute), true))
                throw new InvalidOperationException(model.GetType().Name + " no tiene el setting \"" + name + "\". Settings: " + string.Join(", ", SettingNames(model)));
            model.SetSettingValue(field.Name, ConvertSetting(value, field.FieldType, model.GetType().Name + "." + field.Name));
        }

        internal static IEnumerable<string> SettingNames(Type type)
        {
            var list = new List<string>();
            for (var t = type; t != null && t != typeof(VFXModel); t = t.BaseType)
                foreach (var f in t.GetFields(AnyInstance | BindingFlags.DeclaredOnly))
                    if (f.IsDefined(typeof(VFXSettingAttribute), true))
                        list.Add(Describe(f));
            return list;
        }

        /// <summary>Como <see cref="SettingNames(Type)"/> más los settings que el modelo declara por <c>GetSettings</c>
        /// (los de los rasgos de una salida compuesta de 17.6).</summary>
        internal static IEnumerable<string> SettingNames(VFXModel model)
        {
            var list = SettingNames(model.GetType()).ToList();
            foreach (var s in model.GetSettings(true))
                if (s.valid && !list.Contains(Describe(s.field))) list.Add(Describe(s.field));
            return list;
        }

        static string Describe(FieldInfo f)
        {
            return f.Name + ":" + (f.FieldType.IsEnum ? f.FieldType.Name + "{" + string.Join("|", Enum.GetNames(f.FieldType)) + "}" : f.FieldType.Name);
        }

        internal static IEnumerable<string> SettingValues(VFXModel model)
        {
            var list = new List<string>();
            for (var t = model.GetType(); t != null && t != typeof(VFXModel); t = t.BaseType)
                foreach (var f in t.GetFields(AnyInstance | BindingFlags.DeclaredOnly))
                    if (f.IsDefined(typeof(VFXSettingAttribute), true))
                    {
                        object v = f.GetValue(model);
                        list.Add(f.Name + "=" + (v is UnityEngine.Object o ? (o != null ? o.name : "null") : v?.ToString() ?? "null"));
                    }
            return list;
        }

        static object ConvertSetting(object value, Type target, string where)
        {
            if (value == null) return null;
            if (target.IsInstanceOfType(value)) return value;
            if (target.IsEnum)
            {
                if (value is string s)
                {
                    foreach (var n in Enum.GetNames(target))
                        if (string.Equals(n, s, StringComparison.OrdinalIgnoreCase)) return Enum.Parse(target, n);
                    throw new InvalidOperationException(where + ": \"" + s + "\" no es " + target.Name + " (" + string.Join(", ", Enum.GetNames(target)) + ")");
                }
                return Enum.ToObject(target, System.Convert.ToInt32(value));
            }
            if (target == typeof(uint)) return System.Convert.ToUInt32(value);
            if (target == typeof(int)) return System.Convert.ToInt32(value);
            if (target == typeof(float)) return System.Convert.ToSingle(value);
            if (target == typeof(bool)) return System.Convert.ToBoolean(value);
            if (target == typeof(string)) return value.ToString();
            throw new InvalidOperationException(where + ": no se puede convertir " + value.GetType().Name + " a " + target.Name);
        }

        // ------------------------------------------------------------------ slots
        static string Norm(string s) { return (s ?? "").Replace(" ", "").TrimStart('_').ToLowerInvariant(); }

        /// <summary>Busca un slot de entrada por ruta con puntos ("arcSphere.sphere.radius"); el primer tramo admite el nombre con o sin "_"
        /// (VFX Graph, en 14.0.8 y en 17.6, llama "_Lifetime" al slot de valor de un Set Attribute de lifetime).</summary>
        internal static VFXSlot FindSlot(IVFXSlotContainer owner, string path)
        {
            var parts = path.Split('.');
            VFXSlot slot = owner.inputSlots.FirstOrDefault(s => string.Equals(s.name, parts[0], StringComparison.OrdinalIgnoreCase))
                        ?? owner.inputSlots.FirstOrDefault(s => Norm(s.name) == Norm(parts[0]));
            for (int i = 1; slot != null && i < parts.Length; i++)
            {
                var p = parts[i];
                slot = slot.children.FirstOrDefault(c => string.Equals(c.name, p, StringComparison.OrdinalIgnoreCase));
            }
            return slot;
        }

        internal static string SlotList(IVFXSlotContainer owner)
        {
            var names = new List<string>();
            void Walk(VFXSlot s, string prefix, int depth)
            {
                var n = prefix + s.name;
                names.Add(n + ":" + s.property.type.Name);
                if (depth < 3) foreach (var c in s.children) Walk(c, n + ".", depth + 1);
            }
            foreach (var s in owner.inputSlots) Walk(s, "", 0);
            return names.Count == 0 ? "(ninguno)" : string.Join(", ", names);
        }

        internal static void SetSlot(VFXSlot slot, VfxValue v, string where)
        {
            if (v == null) throw new ArgumentNullException(where);
            if (v.Property != null)
            {
                var output = v.Property.Inner.outputSlots[0];
                if (!slot.Link(output))
                    throw new InvalidOperationException(where + ": no se pudo conectar la propiedad \"" + v.Property.Name + "\" (" + output.property.type.Name
                        + ") al slot " + slot.name + " (" + slot.property.type.Name + ")");
                return;
            }
            slot.value = ConvertSlotValue(v.Literal, slot.property.type, where);
        }

        internal static object ConvertSlotValue(object value, Type type, string where)
        {
            if (value == null) return null;
            if (type.IsInstanceOfType(value)) return value;
            if (value is Color c)
            {
                if (type == typeof(Vector4)) return (Vector4)c;
                if (type == typeof(Vector3)) return new Vector3(c.r, c.g, c.b);
            }
            if (value is int i && type == typeof(uint)) return (uint)Math.Max(0, i);
            if (value is float f && type == typeof(uint)) return (uint)Math.Max(0f, f);
            if (value is int i2 && type == typeof(float)) return (float)i2;
            if (value is float f2 && type == typeof(int)) return (int)f2;
            foreach (var m in type.GetMethods(BindingFlags.Public | BindingFlags.Static))
            {
                if (m.Name != "op_Implicit" || m.ReturnType != type) continue;
                var p = m.GetParameters();
                if (p.Length == 1 && p[0].ParameterType.IsInstanceOfType(value)) return m.Invoke(null, new[] { value });
            }
            try
            {
                var converted = VFXConverter.ConvertTo(value, type);
                if (converted != null) return converted;
            }
            catch (Exception) { /* sigue al error de abajo */ }
            throw new InvalidOperationException(where + ": no se puede convertir " + value.GetType().Name + " a " + type.Name
                + " (usá una ruta con punto para los campos, ej. \"arcSphere.sphere.radius\")");
        }

        // ------------------------------------------------------------------ parámetros
        internal static Type ParameterType(VfxType t)
        {
            switch (t)
            {
                case VfxType.Float: return typeof(float);
                case VfxType.Int: return typeof(int);
                case VfxType.Bool: return typeof(bool);
                case VfxType.Vector2: return typeof(Vector2);
                case VfxType.Vector3: return typeof(Vector3);
                case VfxType.Vector4: return typeof(Vector4);
                case VfxType.Color: return typeof(Color);
                case VfxType.Texture2D: return typeof(Texture2D);
                case VfxType.Mesh: return typeof(Mesh);
            }
            throw new ArgumentOutOfRangeException(nameof(t));
        }

        internal static VFXParameter CreateParameter(VfxType type, string name, object defaultValue, string tooltip)
        {
            var t = ParameterType(type);
            var desc = VFXLibrary.GetParameters().FirstOrDefault(d => d.model.type == t);
            if (desc == null) throw new InvalidOperationException("VFXLibrary no tiene parámetros de tipo " + t.Name);
            var p = desc.CreateInstance();
            p.SetSettingValue("m_ExposedName", name);
            p.SetSettingValue("m_Exposed", true);
            if (defaultValue != null) p.value = ConvertSlotValue(defaultValue, t, "Exposed(" + name + ")");
            if (!string.IsNullOrEmpty(tooltip)) p.tooltip = tooltip;
            return p;
        }

        /// <summary>El sub-asset ShaderGraphVfxAsset de un .shadergraph (existe sólo con Support VFX Graph activo).</summary>
        internal static ShaderGraphVfxAsset LoadVfxShaderGraph(string sgPath)
        {
            ShaderGraphVfxAsset Find() => AssetDatabase.LoadAllAssetsAtPath(sgPath).OfType<ShaderGraphVfxAsset>().FirstOrDefault();
            var asset = Find();
            if (asset == null)
            {
                AssetDatabase.ImportAsset(sgPath, ImportAssetOptions.ForceSynchronousImport);
                asset = Find();
            }
            return asset;
        }
    }
}
