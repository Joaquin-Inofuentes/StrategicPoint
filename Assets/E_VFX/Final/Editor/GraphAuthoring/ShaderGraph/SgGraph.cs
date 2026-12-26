// VFXFinal · WP-P3 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Graphing;
using UnityEditor.Graphing.Util;
using UnityEditor.Rendering;
using UnityEditor.ShaderGraph;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

namespace DaVinci.VFXFinal.GraphAuthoring
{
    /// <summary>
    /// Un Shader Graph (o Sub Graph) en construcción. Se obtiene con <c>Sg.NewGraph</c> / <c>Sg.NewSubGraph</c>,
    /// se llena y se termina con <see cref="Save"/>. Todo nodo debe crearse dentro de un <see cref="Group"/>.
    /// </summary>
    public sealed class SgGraph
    {
        internal readonly GraphData Data;
        internal readonly string AssetPath;
        internal readonly bool IsSubGraph;
        internal readonly SgTarget Spec;
        internal readonly List<GroupData> GroupOrder = new List<GroupData>();
        internal readonly Dictionary<GroupData, List<StickyNoteData>> Notes = new Dictionary<GroupData, List<StickyNoteData>>();
        internal readonly Dictionary<AbstractMaterialNode, int> CreationOrder = new Dictionary<AbstractMaterialNode, int>();

        readonly List<string> m_Violations = new List<string>();
        readonly List<string> m_TargetNotes = new List<string>();
        readonly List<SgProperty> m_Properties = new List<SgProperty>();
        readonly List<string> m_Outputs = new List<string>();
        readonly SubGraphOutputNode m_OutputNode;
        readonly CategoryData m_DefaultCategory;
        GroupData m_CurrentGroup;
        CategoryData m_CurrentCategory;
        bool m_Saved;

        internal SgGraph(string assetPath, SgTarget spec)
        {
            AssetPath = assetPath;
            Spec = spec;
            IsSubGraph = spec.Kind == SgTargetKind.SubGraph;
            if (IsSubGraph)
            {
                Data = new GraphData { isSubGraph = true };
                Data.messageManager = new MessageManager();
                m_OutputNode = new SubGraphOutputNode();
                Data.AddNode(m_OutputNode);
                Data.outputNode = m_OutputNode;
            }
            else
            {
                Data = new GraphData();
                Data.messageManager = new MessageManager();
                Data.AddContexts();
                var target = SgInternals.CreateTarget(spec, m_TargetNotes);
                Data.InitializeOutputs(new[] { target }, DefaultBlocks(spec.Kind));
                Data.AddRemoveBlocksFromActiveList(Data.GetActiveBlocksForAllActiveTargets());
                Data.UpdateActiveBlocks(Data.GetActiveBlocksForAllActiveTargets());
            }
            Data.path = "VFXFinal";
            m_DefaultCategory = CategoryData.DefaultCategory();
            Data.AddCategory(m_DefaultCategory);
            Vertex = new SgStage(this, true);
            Fragment = new SgStage(this, false);
        }

        static BlockFieldDescriptor[] DefaultBlocks(SgTargetKind kind)
        {
            var list = new List<BlockFieldDescriptor>();
            void Add(string tag, string name) { var d = SgInternals.Block(tag, name); if (d != null) list.Add(d); }
            const string v = "VertexDescription", f = "SurfaceDescription";
            switch (kind)
            {
                case SgTargetKind.Lit:
                    Add(v, "Position"); Add(v, "Normal"); Add(v, "Tangent");
                    Add(f, "BaseColor"); Add(f, "NormalTS"); Add(f, "Metallic"); Add(f, "Smoothness"); Add(f, "Emission"); Add(f, "Occlusion");
                    break;
                case SgTargetKind.Unlit:
                    Add(v, "Position"); Add(v, "Normal"); Add(v, "Tangent"); Add(f, "BaseColor");
                    break;
                case SgTargetKind.Decal:
                    Add(f, "BaseColor"); Add(f, "Alpha"); Add(f, "NormalTS"); Add(f, "NormalAlpha");
                    Add(f, "Metallic"); Add(f, "Occlusion"); Add(f, "Smoothness"); Add(f, "MAOSAlpha");
                    break;
                case SgTargetKind.Fullscreen:
                    Add(f, "BaseColor"); Add(f, "Alpha");
                    break;
            }
            return list.ToArray();
        }

        /// <summary>Contexto de vértice (Position, Normal, Tangent). No existe en subgraphs.</summary>
        public SgStage Vertex { get; }

        /// <summary>Contexto de fragmento (BaseColor, NormalTS, Metallic, Smoothness, Emission, Occlusion, Alpha, AlphaClipThreshold).</summary>
        public SgStage Fragment { get; }

        /// <summary>Ruta del asset ("Assets/E_VFX/Final/Shaders/...").</summary>
        public string Path => AssetPath;

        // ================================================================== propiedades
        /// <summary>Float expuesto.</summary>
        public SgProperty Float(string displayName, string reference, float value)
        {
            var p = new Vector1ShaderProperty { value = value, floatType = FloatType.Default };
            return AddProperty(p, displayName, reference, true);
        }

        /// <summary>Float expuesto con slider [min, max].</summary>
        public SgProperty Range(string displayName, string reference, float value, float min, float max)
        {
            var p = new Vector1ShaderProperty { value = value, floatType = FloatType.Slider, rangeValues = new Vector2(min, max) };
            return AddProperty(p, displayName, reference, true);
        }

        /// <summary>Color expuesto (HDR si <paramref name="hdr"/>).</summary>
        public SgProperty Color(string displayName, string reference, Color value, bool hdr)
        {
            var p = new ColorShaderProperty { value = value, colorMode = hdr ? ColorMode.HDR : ColorMode.Default };
            return AddProperty(p, displayName, reference, true);
        }

        /// <summary>Vector4 expuesto.</summary>
        public SgProperty Vector(string displayName, string reference, Vector4 value)
        {
            var p = new Vector4ShaderProperty { value = value };
            return AddProperty(p, displayName, reference, true);
        }

        /// <summary>Texture2D expuesta (null = blanca). Las texturas deben vivir bajo Assets/E_VFX/Final/.</summary>
        public SgProperty Texture(string displayName, string reference, Texture2D value)
        {
            var p = new Texture2DShaderProperty();
            p.value.texture = value;
            return AddProperty(p, displayName, reference, true);
        }

        /// <summary>
        /// PED-W25-01 (WP-25b): textura principal expuesta con "Use Tiling and Offset" (declara <c>&lt;ref&gt;_ST</c>; el Sample
        /// Texture 2D lo aplica solo) y marcada [MainTexture] (<c>Material.mainTexture</c> la encuentra). Para materiales que
        /// reemplazan a los de URP Lit y copian su <c>_BaseMap</c> con escala y desplazamiento.
        /// </summary>
        public SgProperty MainTexture(string displayName, string reference, Texture2D value)
        {
            var p = new Texture2DShaderProperty();
            p.value.texture = value;
            p.useTilingAndOffset = true;
            p.isMainTexture = true;
            return AddProperty(p, displayName, reference, true);
        }

        /// <summary>
        /// PED-W25-01 (WP-25b): mapa de normales expuesto: valor por defecto "bump" (plano) y atributo [Normal]. Sin textura
        /// asignada la normal queda plana (con <see cref="Texture"/> el defecto es blanco y la normal sale torcida).
        /// </summary>
        public SgProperty NormalMap(string displayName, string reference)
        {
            var p = new Texture2DShaderProperty { defaultType = Texture2DShaderProperty.DefaultType.NormalMap };
            return AddProperty(p, displayName, reference, true);
        }

        /// <summary>Booleano expuesto (toggle de material).</summary>
        public SgProperty Boolean(string displayName, string reference, bool value)
        {
            var p = new BooleanShaderProperty { value = value };
            return AddProperty(p, displayName, reference, true);
        }

        /// <summary>Global no expuesto que fija el código (<c>Shader.SetGlobal*</c>); referencia <c>_VFX_PascalCase</c>.
        /// El nombre visible se deriva de la referencia ("_VFX_CentroOnda" -> "VFX Centro Onda").</summary>
        public SgProperty Global(string reference, SgType type)
        {
            return Global(SgNaming.DisplayFromReference(reference), reference, type);
        }

        /// <summary>Global no expuesto con nombre visible explícito.</summary>
        public SgProperty Global(string displayName, string reference, SgType type)
        {
            if (IsSubGraph) m_Violations.Add("Global \"" + reference + "\": un subgraph no declara globals; pasalo como entrada");
            var p = SgInternals.CreateProperty(type);
            p.generatePropertyBlock = false;
            return AddProperty(p, displayName, reference, false);
        }

        SgProperty AddProperty(AbstractShaderProperty p, string displayName, string reference, bool exposed)
        {
            ThrowIfSaved();
            var dn = SgNaming.CheckDisplayName(displayName);
            if (dn != null) m_Violations.Add("Propiedad: " + dn);
            var rn = exposed ? SgNaming.CheckExposedReference(reference) : SgNaming.CheckGlobalReference(reference);
            if (rn != null) m_Violations.Add("Propiedad \"" + displayName + "\": " + rn);

            p.displayName = displayName;
            Data.AddGraphInput(p);
            p.SetReferenceNameAndSanitizeForGraph(Data, reference);
            if (p.displayName != displayName) m_Violations.Add("Propiedad \"" + displayName + "\": nombre visible duplicado (quedó \"" + p.displayName + "\")");
            if (p.referenceName != reference) m_Violations.Add("Propiedad \"" + displayName + "\": referencia \"" + reference + "\" duplicada o inválida (quedó \"" + p.referenceName + "\")");

            var cat = m_CurrentCategory ?? m_DefaultCategory;
            Data.InsertItemIntoCategory(cat.categoryGuid, p);
            var sp = new SgProperty(this, p);
            m_Properties.Add(sp);
            return sp;
        }

        // ================================================================== organización
        /// <summary>Categoría del blackboard ("Superficie", "Animación", "Dinámico (código)"). Las propiedades creadas dentro van ahí.</summary>
        public IDisposable Category(string name)
        {
            ThrowIfSaved();
            var cat = Data.categories.FirstOrDefault(c => c.name == name);
            if (cat == null)
            {
                cat = new CategoryData(name);
                Data.AddCategory(cat);
            }
            var prev = m_CurrentCategory;
            m_CurrentCategory = cat;
            return new Scope(() => m_CurrentCategory = prev);
        }

        /// <summary>Grupo con título numerado ("1 · Máscara de daño"). Todo nodo creado dentro pertenece al grupo.
        /// Los grupos se acomodan en bandas horizontales en el orden declarado. No se anidan.</summary>
        public IDisposable Group(string numberedTitle)
        {
            ThrowIfSaved();
            if (m_CurrentGroup != null) throw new InvalidOperationException("Los grupos no se anidan: cerrá \"" + m_CurrentGroup.title + "\" antes de abrir \"" + numberedTitle + "\".");
            var gt = SgNaming.CheckGroupTitle(numberedTitle);
            if (gt != null) m_Violations.Add("Grupo: " + gt);
            var g = new GroupData(numberedTitle, Vector2.zero);
            Data.CreateGroup(g);
            GroupOrder.Add(g);
            Notes[g] = new List<StickyNoteData>();
            m_CurrentGroup = g;
            return new Scope(() => m_CurrentGroup = null);
        }

        /// <summary>Sticky note en castellano sobre el grupo actual (se ubica arriba del grupo). Para nodos no vistos en cursada,
        /// el cuerpo debe tener 80 caracteres o más.</summary>
        public void Sticky(string title, string body)
        {
            ThrowIfSaved();
            if (m_CurrentGroup == null) throw new InvalidOperationException("Sticky(\"" + title + "\") fuera de un grupo: abrí un Group primero.");
            var note = new StickyNoteData(title, body, new Rect(0, 0, 560, 160));
            note.group = m_CurrentGroup;
            Data.AddStickyNote(note);
            Notes[m_CurrentGroup].Add(note);
        }

        // ================================================================== nodos
        /// <summary>Crea un nodo por nombre de clase de Shader Graph ("MultiplyNode"; también acepta "Multiply").</summary>
        public SgNode Node(string nodeType)
        {
            ThrowIfSaved();
            var t = SgInternals.NodeType(nodeType);
            if (t == null) throw new InvalidOperationException("No existe el nodo \"" + nodeType + "\" (usá el nombre de clase, ej. \"MultiplyNode\").");
            if (t == typeof(PropertyNode)) throw new InvalidOperationException("PropertyNode: usá SgProperty.Port.");
            if (t == typeof(SubGraphNode)) throw new InvalidOperationException("SubGraphNode: usá SgGraph.SubGraph(...) o SubGraphNode(...).");
            if (typeof(BlockNode).IsAssignableFrom(t) || t == typeof(SubGraphOutputNode))
                throw new InvalidOperationException(t.Name + ": usá Vertex/Fragment (o Output en subgraphs).");
            var node = (AbstractMaterialNode)Activator.CreateInstance(t);
            return AddInnerNode(node);
        }

        internal SgNode AddInnerNode(AbstractMaterialNode node)
        {
            ThrowIfSaved();
            node.group = m_CurrentGroup;
            SgCompat.AddNodeCollapsed(Data, node);   // Shader Graph 17.6 abriría la vista previa según la preferencia del usuario
            if (!Data.ContainsNode(node))
                throw new InvalidOperationException(node.GetType().Name + " no se puede usar en " + (IsSubGraph ? "un subgraph" : "este grafo") + ".");
            CreationOrder[node] = CreationOrder.Count;
            return new SgNode(this, node);
        }

        /// <summary>Nodo SubGraph que referencia un .shadersubgraph por ruta; devuelve su primera salida.
        /// Las entradas se nombran con el nombre visible de la propiedad del subgraph.</summary>
        public SgPort SubGraph(string assetPath, params (string input, SgPort value)[] inputs)
        {
            return SubGraphNode(assetPath, inputs).Out();
        }

        /// <summary>Igual que <see cref="SubGraph"/> pero devuelve el nodo, para leer varias salidas por nombre.</summary>
        public SgNode SubGraphNode(string assetPath, params (string input, SgPort value)[] inputs)
        {
            ThrowIfSaved();
            var asset = AssetDatabase.LoadAssetAtPath<SubGraphAsset>(assetPath);
            if (asset == null)
            {
                AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport);
                asset = AssetDatabase.LoadAssetAtPath<SubGraphAsset>(assetPath);
            }
            if (asset == null) throw new InvalidOperationException("No se encontró el subgraph \"" + assetPath + "\" (¿se guardó antes?).");
            if (!asset.isValid) throw new InvalidOperationException("El subgraph \"" + assetPath + "\" tiene errores.");
            var node = new SubGraphNode();
            node.asset = asset;
            var wrapped = AddInnerNode(node);
            if (inputs != null)
                foreach (var (input, value) in inputs)
                    Connect(value, wrapped, input);
            return wrapped;
        }

        /// <summary>Constante escalar (no crea nodo: se escribe en el puerto destino).</summary>
        public SgPort Constant(float value) { return new SgPort(new Vector4(value, value, value, value), 1); }

        /// <summary>Constante vectorial (no crea nodo).</summary>
        public SgPort Constant(Vector4 value) { return new SgPort(value, 4); }

        /// <summary>Conecta <paramref name="from"/> a la entrada <paramref name="inputName"/> de <paramref name="to"/>.</summary>
        public void Connect(SgPort from, SgNode to, string inputName)
        {
            ThrowIfSaved();
            if (from == null) throw new ArgumentNullException(nameof(from), "Connect hacia " + to + "." + inputName + ": valor null");
            if (to == null) throw new ArgumentNullException(nameof(to));
            if (to.Graph != this || (!from.IsLiteral && from.Owner.Graph != this)) throw new InvalidOperationException("Puertos de otro grafo.");
            var slot = SgInternals.FindSlot(to.Inner, inputName, true);
            if (slot == null)
                throw new InvalidOperationException(to.TypeName + " no tiene la entrada \"" + inputName + "\". Entradas: " + SgInternals.SlotList(to.Inner, true));
            ConnectSlot(from, to.Inner, slot, to.TypeName + "." + inputName);
        }

        void ConnectSlot(SgPort from, AbstractMaterialNode toNode, MaterialSlot slot, string where)
        {
            if (from.IsLiteral)
            {
                // INT-3: en un puerto DINÁMICO (Add, Multiply, Lerp...) Shader Graph resuelve el tamaño sólo con lo
                // CONECTADO y trunca los valores sueltos: Lerp(negro, rojo, T escalar) daba un escalar (gris). Un vector
                // literal no uniforme entra por un Combine (nodo de cursada) para que cuente en la resolución.
                if (from.LiteralDims > 1 && SgInternals.IsDynamicSlot(slot) && !SgInternals.IsUniform(from.Literal, from.LiteralDims))
                {
                    Vector4 v = from.Literal;
                    SgNode combine = Node("CombineNode").In("R", v.x).In("G", v.y).In("B", v.z).In("A", v.w);
                    string port = from.LiteralDims == 2 ? "RG" : from.LiteralDims == 3 ? "RGB" : "RGBA";
                    ConnectSlot(combine.Out(port), toNode, slot, where);
                    return;
                }

                SgInternals.SetLiteral(slot, from.Literal, from.LiteralDims, where);
                return;
            }
            var edge = Data.Connect(from.Owner.Inner.GetSlotReference(from.SlotId), toNode.GetSlotReference(slot.id));
            if (edge == null) throw new InvalidOperationException("No se pudo conectar " + from + " -> " + where + " (¿ciclo?).");
        }

        internal void ConnectBlock(bool vertex, string blockName, SgPort value)
        {
            ThrowIfSaved();
            if (IsSubGraph) throw new InvalidOperationException("Un subgraph no tiene Vertex/Fragment: usá Output(nombre, valor).");
            if (value == null) throw new ArgumentNullException(nameof(value), "Bloque " + blockName + ": valor null");
            var ctx = vertex ? Data.vertexContext : Data.fragmentContext;
            BlockNode found = null;
            var n = SgInternals.Norm(blockName);
            foreach (var b in ctx.blocks)
            {
                var bn = b.value;
                if (bn == null) continue;
                if (SgInternals.Norm(bn.descriptor.name) == n || SgInternals.Norm(bn.descriptor.displayName) == n) { found = bn; break; }
            }
            if (found == null || !found.isActive)
            {
                var names = string.Join(", ", ctx.blocks.Select(b => b.value).Where(b => b != null && b.isActive).Select(b => b.descriptor.name));
                throw new InvalidOperationException("El bloque " + (vertex ? "Vertex." : "Fragment.") + blockName + " no está activo en " + Spec.Describe()
                    + ". Activos: " + names + " (Alpha necesita Transparent o AlphaClip; AlphaClipThreshold necesita AlphaClip).");
            }
            var slot = found.FindSlot<MaterialSlot>(0);
            ConnectSlot(value, found, slot, (vertex ? "Vertex." : "Fragment.") + blockName);
        }

        /// <summary>Salida de un subgraph (nombre PascalCase en castellano, sin espacios: "UvDesplazado"). El tipo se infiere del puerto.</summary>
        public void Output(string name, SgPort value)
        {
            Output(name, value, InferType(value));
        }

        /// <summary>Salida de un subgraph con tipo explícito.</summary>
        public void Output(string name, SgPort value, SgType type)
        {
            ThrowIfSaved();
            if (!IsSubGraph) throw new InvalidOperationException("Output(...) es sólo para subgraphs: en un grafo usá Vertex/Fragment.");
            if (value == null) throw new ArgumentNullException(nameof(value));
            var chk = SgNaming.CheckOutputName(name);
            if (chk != null) m_Violations.Add("Salida: " + chk);
            if (m_Outputs.Contains(name)) m_Violations.Add("Salida \"" + name + "\" repetida");
            m_Outputs.Add(name);
            var index = m_OutputNode.GetInputSlots<MaterialSlot>().Count() + 1;
            var safe = SgInternals.HlslSafe(name);
            var slot = MaterialSlot.CreateMaterialSlot(SgInternals.ToConcrete(type).ToSlotValueType(), index, safe, safe, SlotType.Input, Vector4.zero);
            m_OutputNode.AddSlot(slot);
            ConnectSlot(value, m_OutputNode, m_OutputNode.FindSlot<MaterialSlot>(index), "Output." + name);
        }

        SgType InferType(SgPort value)
        {
            if (value == null) return SgType.Float;
            if (value.IsLiteral) return value.LiteralDims == 1 ? SgType.Float : SgType.Vector4;
            Data.ValidateGraph();
            var slot = value.Owner.Inner.FindSlot<MaterialSlot>(value.SlotId);
            switch (slot.concreteValueType)
            {
                case ConcreteSlotValueType.Vector1: return SgType.Float;
                case ConcreteSlotValueType.Vector2: return SgType.Vector2;
                case ConcreteSlotValueType.Vector3: return SgType.Vector3;
                case ConcreteSlotValueType.Boolean: return SgType.Boolean;
                case ConcreteSlotValueType.Texture2D: return SgType.Texture2D;
                default: return SgType.Vector4;
            }
        }

        // ================================================================== guardar
        /// <summary>
        /// Valida (todo nodo en un grupo, nombres según la convención, títulos de grupo, salidas del subgraph), acomoda,
        /// escribe con FileUtilities.WriteShaderGraphToDisk (mismo path = mismo .meta = mismo GUID), reimporta
        /// y devuelve el reporte. Si la validación falla lanza InvalidOperationException con todos los motivos y NO escribe.
        /// </summary>
        public SgReport Save()
        {
            ThrowIfSaved();
            var problems = new List<string>(m_Violations);
            foreach (var node in Data.GetNodes<AbstractMaterialNode>())
            {
                if (node is BlockNode || node is SubGraphOutputNode) continue;
                if (node.group == null) problems.Add("Nodo fuera de grupo: " + node.name + " (" + node.GetType().Name + ")");
            }
            if (IsSubGraph && m_Outputs.Count == 0) problems.Add("El subgraph no tiene salidas (Output).");
            if (problems.Count > 0)
                throw new InvalidOperationException("Save(" + AssetPath + ") rechazado:\n - " + string.Join("\n - ", problems));

            Data.ValidateGraph();
            SgLayout.Apply(this);
            EnsureFolder(System.IO.Path.GetDirectoryName(AssetPath).Replace('\\', '/'));
            if (FileUtilities.WriteShaderGraphToDisk(AssetPath, Data) == null)
                throw new IOException("No se pudo escribir " + AssetPath);
            AssetDatabase.ImportAsset(AssetPath, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
            m_Saved = true;
            var report = SgInspector.Build(Data, AssetPath, Spec.Describe());
            if (m_TargetNotes.Count > 0)
            {
                report.WarningMessages = report.WarningMessages.Concat(m_TargetNotes).ToArray();
                report.Warnings = report.WarningMessages.Length;
            }
            return report;
        }

        internal static void EnsureFolder(string folder)
        {
            if (string.IsNullOrEmpty(folder) || AssetDatabase.IsValidFolder(folder)) return;
            var parent = System.IO.Path.GetDirectoryName(folder).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, System.IO.Path.GetFileName(folder));
        }

        void ThrowIfSaved()
        {
            if (m_Saved) throw new InvalidOperationException("El grafo " + AssetPath + " ya se guardó; creá otro con Sg.NewGraph.");
        }

        sealed class Scope : IDisposable
        {
            Action m_OnDispose;
            public Scope(Action onDispose) { m_OnDispose = onDispose; }
            public void Dispose() { m_OnDispose?.Invoke(); m_OnDispose = null; }
        }
    }
}
