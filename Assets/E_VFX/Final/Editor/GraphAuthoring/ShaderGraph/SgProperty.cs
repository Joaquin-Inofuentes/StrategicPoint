// VFXFinal · WP-16 · contrato v1
using UnityEditor.ShaderGraph;
using UnityEditor.ShaderGraph.Internal;

namespace DaVinci.VFXFinal.GraphAuthoring
{
    /// <summary>
    /// Propiedad del blackboard (expuesta o global) o entrada de un subgraph.
    /// Cada lectura de <see cref="Port"/> crea un nodo de propiedad NUEVO en el grupo actual (regla "un nodo por uso").
    /// </summary>
    public sealed class SgProperty
    {
        internal readonly SgGraph Graph;
        internal readonly AbstractShaderProperty Inner;

        internal SgProperty(SgGraph graph, AbstractShaderProperty inner)
        {
            Graph = graph;
            Inner = inner;
        }

        /// <summary>Crea un nodo Property en el grupo actual y devuelve su salida.</summary>
        public SgPort Port
        {
            get
            {
                var node = new PropertyNode();
                node.property = Inner;
                var wrapped = Graph.AddInnerNode(node);
                return new SgPort(wrapped, PropertyNode.OutputSlotId);
            }
        }

        public string DisplayName => Inner.displayName;

        public string Reference => Inner.referenceName;

        public bool Exposed => Inner.generatePropertyBlock;

        public override string ToString() { return DisplayName + " (" + Reference + ")"; }
    }
}
