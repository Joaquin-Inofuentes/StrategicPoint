// VFXFinal · WP-P3 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.Graphing;
using UnityEditor.Rendering.Fullscreen.ShaderGraph;
using UnityEditor.ShaderGraph;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

namespace DaVinci.VFXFinal.GraphAuthoring
{
    /// <summary>
    /// Todo lo que toca tipos internos de Shader Graph o de URP Editor. Los de Shader Graph se usan directo
    /// (InternalsVisibleTo); los de URP Editor (UniversalTarget y subtargets) por reflexión.
    /// </summary>
    internal static class SgInternals
    {
        const BindingFlags AnyInstance = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        static readonly Dictionary<string, Type> NodeTypes = new Dictionary<string, Type>(StringComparer.OrdinalIgnoreCase);
        static readonly Dictionary<string, BlockFieldDescriptor> Blocks = new Dictionary<string, BlockFieldDescriptor>(StringComparer.OrdinalIgnoreCase);

        // ------------------------------------------------------------------ tipos
        internal static Type FindType(string simpleName, string assemblyHint)
        {
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (assemblyHint != null && asm.GetName().Name != assemblyHint) continue;
                Type[] types;
                try { types = asm.GetTypes(); }
                catch (ReflectionTypeLoadException e) { types = e.Types.Where(t => t != null).ToArray(); }
                foreach (var t in types)
                    if (t.Name == simpleName) return t;
            }
            return null;
        }

        internal static Type NodeType(string name)
        {
            lock (NodeTypes)
            {
                if (NodeTypes.Count == 0)
                {
                    foreach (var t in TypeCache.GetTypesDerivedFrom<AbstractMaterialNode>())
                    {
                        if (t.IsAbstract || t.IsGenericType || !t.IsClass) continue;
                        if (!NodeTypes.ContainsKey(t.Name)) NodeTypes.Add(t.Name, t);
                    }
                }
                if (NodeTypes.TryGetValue(name, out var found)) return found;
                if (NodeTypes.TryGetValue(name + "Node", out found)) return found;
                var compact = name.Replace(" ", "");
                if (NodeTypes.TryGetValue(compact, out found)) return found;
                if (NodeTypes.TryGetValue(compact + "Node", out found)) return found;
                return null;
            }
        }

        internal static IEnumerable<Type> AllNodeTypes()
        {
            NodeType("MultiplyNode");
            lock (NodeTypes) return NodeTypes.Values.ToList();
        }

        // ------------------------------------------------------------------ bloques
        internal static BlockFieldDescriptor Block(string stageTag, string name)
        {
            lock (Blocks)
            {
                if (Blocks.Count == 0)
                {
                    foreach (var type in TypeCache.GetTypesWithAttribute<GenerateBlocksAttribute>())
                    {
                        foreach (var nested in new[] { type }.Concat(type.GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic)))
                        {
                            foreach (var f in nested.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static))
                            {
                                if (!(f.GetValue(null) is BlockFieldDescriptor d)) continue;
                                var key = d.tag + "." + d.name;
                                if (!Blocks.ContainsKey(key)) Blocks.Add(key, d);
                            }
                        }
                    }
                }
                Blocks.TryGetValue(stageTag + "." + name, out var found);
                return found;
            }
        }

        // ------------------------------------------------------------------ targets
        internal static Target CreateTarget(SgTarget spec, List<string> notes)
        {
            const string urpEditor = "Unity.RenderPipelines.Universal.Editor";
            var targetType = FindType("UniversalTarget", urpEditor);
            if (targetType == null) throw new InvalidOperationException("No se encontró UniversalTarget (URP Editor).");
            string subName;
            switch (spec.Kind)
            {
                case SgTargetKind.Lit: subName = "UniversalLitSubTarget"; break;
                case SgTargetKind.Unlit: subName = "UniversalUnlitSubTarget"; break;
                case SgTargetKind.Decal: subName = "UniversalDecalSubTarget"; break;
                case SgTargetKind.Fullscreen: subName = "UniversalFullscreenSubTarget"; break;
                default: throw new InvalidOperationException("Un subgraph no tiene target.");
            }
            var subType = FindType(subName, urpEditor);
            if (subType == null) throw new InvalidOperationException("No se encontró " + subName + " (URP Editor).");

            var target = (Target)Activator.CreateInstance(targetType);
            var trySet = targetType.GetMethod("TrySetActiveSubTarget", AnyInstance);
            if (trySet == null || !(bool)trySet.Invoke(target, new object[] { subType }))
                throw new InvalidOperationException("No se pudo activar el subtarget " + subName + ".");

            if (spec.Kind == SgTargetKind.Lit || spec.Kind == SgTargetKind.Unlit)
            {
                var s = spec.Surface;
                SetEnum(target, "m_SurfaceType", s.IsTransparent ? 1 : 0);
                SetEnum(target, "m_AlphaMode", (int)s.BlendMode);
                SetEnum(target, "m_RenderFace", s.IsTwoSided ? 0 : 2);
                SetEnum(target, "m_ZTestMode", (int)s.DepthTest);
                SetEnum(target, "m_ZWriteControl", (int)s.DepthWrite);
                SetField(target, "m_AlphaClip", s.IsAlphaClip);
                SetField(target, "m_CastShadows", s.IsCastShadows);
                SetField(target, "m_ReceiveShadows", s.IsReceiveShadows);
                SetField(target, "m_SupportVFX", s.IsSupportVfx);
                SetField(target, "m_AllowMaterialOverride", s.IsAllowMaterialOverride);   // PED-W25-01 (WP-25b)
                if (s.IsSupportVfx)
                {
                    var can = targetType.GetMethod("CanSupportVFX", AnyInstance);
                    if (can != null && !(bool)can.Invoke(target, null))
                        notes.Add("El target no admite VFX Graph con esta configuración (CanSupportVFX = false).");
                }
                if (spec.Kind == SgTargetKind.Unlit)
                    SgCompat.ApplyUnlitOptions(targetType.GetProperty("activeSubTarget", AnyInstance)?.GetValue(target), s, notes);
            }
            else if (spec.Kind == SgTargetKind.Fullscreen)
            {
                var sub = (SubTarget)targetType.GetProperty("activeSubTarget", AnyInstance).GetValue(target);
                if (!(sub is IRequiresData<FullscreenData> rd) || rd.data == null)
                    throw new InvalidOperationException("El subtarget Fullscreen no tiene FullscreenData.");
                FullscreenBlendMode mode;
                switch (spec.Fullscreen)
                {
                    case SgFullscreenBlend.Alpha: mode = FullscreenBlendMode.Alpha; break;
                    case SgFullscreenBlend.Premultiply: mode = FullscreenBlendMode.Premultiply; break;
                    case SgFullscreenBlend.Additive: mode = FullscreenBlendMode.Additive; break;
                    case SgFullscreenBlend.Multiply: mode = FullscreenBlendMode.Multiply; break;
                    default: mode = FullscreenBlendMode.Disabled; break;
                }
                rd.data.blendMode = mode;
            }
            else if (spec.Kind == SgTargetKind.Decal)
            {
                var sub = targetType.GetProperty("activeSubTarget", AnyInstance).GetValue(target);
                var f = sub.GetType().GetField("m_DecalData", AnyInstance);
                if (f == null) throw new InvalidOperationException("UniversalDecalSubTarget sin m_DecalData.");
                var data = f.GetValue(sub);
                if (data == null) { data = Activator.CreateInstance(f.FieldType); f.SetValue(sub, data); }
                SetField(data, "affectsAlbedo", spec.DecalBaseColor);
                SetField(data, "affectsNormal", spec.DecalNormal);
                SetField(data, "affectsNormalBlend", spec.DecalNormal);
                SetField(data, "affectsMAOS", spec.DecalMaos);
                SetField(data, "affectsEmission", spec.DecalEmission);
            }
            return target;
        }

        internal static void SetEnum(object obj, string field, int value)
        {
            var f = obj.GetType().GetField(field, AnyInstance);
            if (f == null) throw new InvalidOperationException("No existe el campo " + field + " en " + obj.GetType().Name);
            f.SetValue(obj, Enum.ToObject(f.FieldType, value));
        }

        internal static void SetField(object obj, string field, object value)
        {
            var f = obj.GetType().GetField(field, AnyInstance);
            if (f == null) throw new InvalidOperationException("No existe el campo " + field + " en " + obj.GetType().Name);
            f.SetValue(obj, value);
        }

        internal static object GetField(object obj, string field)
        {
            var f = obj.GetType().GetField(field, AnyInstance);
            return f?.GetValue(obj);
        }

        internal static bool SupportsVfx(GraphData graph)
        {
            foreach (var t in graph.activeTargets)
            {
                var f = t.GetType().GetField("m_SupportVFX", AnyInstance);
                if (f != null && (bool)f.GetValue(t)) return true;
            }
            return false;
        }

        // ------------------------------------------------------------------ slots
        internal static string Norm(string s)
        {
            return (s ?? "").Replace(" ", "").Replace("_", "").ToLowerInvariant();
        }

        internal static MaterialSlot FindSlot(AbstractMaterialNode node, string name, bool input)
        {
            var slots = new List<MaterialSlot>();
            if (input) node.GetInputSlots(slots); else node.GetOutputSlots(slots);
            foreach (var s in slots) if (string.Equals(s.RawDisplayName(), name, StringComparison.OrdinalIgnoreCase)) return s;
            var n = Norm(name);
            foreach (var s in slots) if (Norm(s.RawDisplayName()) == n) return s;
            foreach (var s in slots) if (Norm(s.shaderOutputName) == n) return s;
            return null;
        }

        internal static string SlotList(AbstractMaterialNode node, bool input)
        {
            var slots = new List<MaterialSlot>();
            if (input) node.GetInputSlots(slots); else node.GetOutputSlots(slots);
            return slots.Count == 0 ? "(ninguno)" : string.Join(", ", slots.Select(s => "\"" + s.RawDisplayName() + "\""));
        }

        /// <summary>INT-3: puerto cuyo tamaño resuelve Shader Graph según lo conectado (Add, Multiply, Lerp...).</summary>
        internal static bool IsDynamicSlot(MaterialSlot slot)
        {
            return slot is DynamicVectorMaterialSlot || slot is DynamicValueMaterialSlot;
        }

        /// <summary>INT-3: true si las primeras <paramref name="dims"/> componentes son iguales (un escalar promovido).</summary>
        internal static bool IsUniform(Vector4 v, int dims)
        {
            for (int i = 1; i < dims && i < 4; i++)
            {
                if (!Mathf.Approximately(v[i], v.x))
                {
                    return false;
                }
            }

            return true;
        }

        internal static void SetLiteral(MaterialSlot slot, Vector4 v, int dims, string where)
        {
            switch (slot)
            {
                case Vector1MaterialSlot s1: s1.value = v.x; return;
                case Vector2MaterialSlot s2: s2.value = new Vector2(v.x, v.y); return;
                case ColorRGBMaterialSlot sc3: sc3.value = new Vector3(v.x, v.y, v.z); return;
                case Vector3MaterialSlot s3: s3.value = new Vector3(v.x, v.y, v.z); return;
                case ColorRGBAMaterialSlot sc4: sc4.value = v; return;
                case Vector4MaterialSlot s4: s4.value = v; return;
                case DynamicVectorMaterialSlot dv: dv.value = dims == 1 ? new Vector4(v.x, v.x, v.x, v.x) : v; return;
                case DynamicValueMaterialSlot dval:
                {
                    var vv = dims == 1 ? new Vector4(v.x, v.x, v.x, v.x) : v;
                    var m = new Matrix4x4();
                    m.m00 = vv.x; m.m01 = vv.y; m.m02 = vv.z; m.m03 = vv.w;
                    dval.value = m;
                    return;
                }
                case BooleanMaterialSlot b: b.value = Mathf.Abs(v.x) > 0.5f; return;
            }
            throw new InvalidOperationException(where + ": el puerto \"" + slot.RawDisplayName() + "\" (" + slot.GetType().Name
                + ") no acepta una constante; conectá un nodo (por ejemplo UV o Position).");
        }

        // ------------------------------------------------------------------ miembros configurables por Set
        internal static void SetMember(AbstractMaterialNode node, string member, object value)
        {
            var type = node.GetType();
            if (!SetOn(node, member, value, type.Name))
                throw new InvalidOperationException(type.Name + " no tiene un campo o propiedad \"" + member + "\". Configurables: "
                    + string.Join(", ", SettableMembers(type)));
            node.Dirty(ModificationScope.Topological);
        }

        /// <summary>Fija un miembro (propiedad con setter, o campo; acepta el nombre sin "m_"). Admite rutas con punto
        /// para structs: "conversion.from" lee el struct, cambia el campo y lo vuelve a escribir.</summary>
        static bool SetOn(object target, string member, object value, string where)
        {
            var type = target.GetType();
            int dot = member.IndexOf('.');
            string head = dot < 0 ? member : member.Substring(0, dot);
            PropertyInfo prop = null;
            for (var t = type; t != null && prop == null; t = t.BaseType)
                prop = t.GetProperties(AnyInstance | BindingFlags.DeclaredOnly)
                    .FirstOrDefault(p => p.CanWrite && p.CanRead && p.GetIndexParameters().Length == 0 && string.Equals(p.Name, head, StringComparison.OrdinalIgnoreCase));
            FieldInfo field = null;
            if (prop == null)
                for (var t = type; t != null && field == null; t = t.BaseType)
                    field = t.GetFields(AnyInstance | BindingFlags.DeclaredOnly)
                        .FirstOrDefault(f => string.Equals(f.Name, head, StringComparison.OrdinalIgnoreCase)
                                          || string.Equals(f.Name, "m_" + head, StringComparison.OrdinalIgnoreCase));
            if (prop == null && field == null) return false;
            var memberType = prop != null ? prop.PropertyType : field.FieldType;
            object newValue;
            if (dot < 0)
            {
                newValue = Convert(value, memberType, where + "." + head);
            }
            else
            {
                var inner = prop != null ? prop.GetValue(target) : field.GetValue(target);   // struct: copia en caja
                if (inner == null) return false;
                if (!SetOn(inner, member.Substring(dot + 1), value, where + "." + head)) return false;
                newValue = inner;
            }
            if (prop != null) prop.SetValue(target, newValue); else field.SetValue(target, newValue);
            return true;
        }

        internal static IEnumerable<string> SettableMembers(Type type)
        {
            var names = new List<string>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (var t = type; t != null && t != typeof(AbstractMaterialNode) && t != typeof(object); t = t.BaseType)
            {
                foreach (var p in t.GetProperties(AnyInstance | BindingFlags.DeclaredOnly))
                {
                    if (!p.CanWrite || p.GetIndexParameters().Length != 0) continue;
                    if (IsSimple(p.PropertyType))
                    {
                        if (seen.Add(p.Name)) names.Add(p.Name + ":" + Describe(p.PropertyType));
                    }
                    else if (p.PropertyType.IsValueType && !p.PropertyType.IsPrimitive)
                    {
                        foreach (var sf in p.PropertyType.GetFields(BindingFlags.Instance | BindingFlags.Public))
                            if (IsSimple(sf.FieldType) && seen.Add(p.Name + "." + sf.Name))
                                names.Add(p.Name + "." + sf.Name + ":" + Describe(sf.FieldType));
                    }
                }
                foreach (var f in t.GetFields(AnyInstance | BindingFlags.DeclaredOnly))
                {
                    if (!f.IsDefined(typeof(SerializeField), false) || !IsSimple(f.FieldType)) continue;
                    var n = f.Name.StartsWith("m_") ? f.Name.Substring(2) : f.Name;
                    if (seen.Add(n)) names.Add(n + ":" + Describe(f.FieldType));
                }
            }
            return names;
        }

        static bool IsSimple(Type t)
        {
            return t.IsEnum || t == typeof(bool) || t == typeof(float) || t == typeof(int) || t == typeof(string)
                || t == typeof(Vector2) || t == typeof(Vector3) || t == typeof(Vector4) || t == typeof(Color);
        }

        static string Describe(Type t)
        {
            if (!t.IsEnum) return t.Name;
            return t.Name + "{" + string.Join("|", Enum.GetNames(t)) + "}";
        }

        static object Convert(object value, Type target, string where)
        {
            if (value == null) return null;
            if (target.IsInstanceOfType(value)) return value;
            if (target.IsEnum)
            {
                if (value is string s)
                {
                    foreach (var n in Enum.GetNames(target))
                        if (string.Equals(n, s, StringComparison.OrdinalIgnoreCase)) return Enum.Parse(target, n);
                    throw new InvalidOperationException(where + ": \"" + s + "\" no es un valor de " + target.Name + " ("
                        + string.Join(", ", Enum.GetNames(target)) + ")");
                }
                if (value is Enum e) return Enum.ToObject(target, System.Convert.ToInt32(e));
                return Enum.ToObject(target, System.Convert.ToInt32(value));
            }
            if (target == typeof(float)) return System.Convert.ToSingle(value);
            if (target == typeof(int)) return System.Convert.ToInt32(value);
            if (target == typeof(bool)) return System.Convert.ToBoolean(value);
            if (target == typeof(string)) return value.ToString();
            if (target == typeof(Vector4) && value is Color c) return (Vector4)c;
            if (target == typeof(Color) && value is Vector4 v4) return (Color)v4;
            throw new InvalidOperationException(where + ": no se puede convertir " + value.GetType().Name + " a " + target.Name);
        }

        // ------------------------------------------------------------------ propiedades
        internal static AbstractShaderProperty CreateProperty(SgType type)
        {
            switch (type)
            {
                case SgType.Float: return new Vector1ShaderProperty();
                case SgType.Vector2: return new Vector2ShaderProperty();
                case SgType.Vector3: return new Vector3ShaderProperty();
                case SgType.Vector4: return new Vector4ShaderProperty();
                case SgType.Color: return new ColorShaderProperty { colorMode = ColorMode.HDR };
                case SgType.Texture2D: return new Texture2DShaderProperty();
                case SgType.Boolean: return new BooleanShaderProperty();
            }
            throw new ArgumentOutOfRangeException(nameof(type));
        }

        internal static ConcreteSlotValueType ToConcrete(SgType type)
        {
            switch (type)
            {
                case SgType.Float: return ConcreteSlotValueType.Vector1;
                case SgType.Vector2: return ConcreteSlotValueType.Vector2;
                case SgType.Vector3: return ConcreteSlotValueType.Vector3;
                case SgType.Vector4: return ConcreteSlotValueType.Vector4;
                case SgType.Color: return ConcreteSlotValueType.Vector4;
                case SgType.Boolean: return ConcreteSlotValueType.Boolean;
                case SgType.Texture2D: return ConcreteSlotValueType.Texture2D;
            }
            return ConcreteSlotValueType.Vector4;
        }

        internal static string HlslSafe(string name)
        {
            return NodeUtils.ConvertToValidHLSLIdentifier(name);
        }
    }
}
