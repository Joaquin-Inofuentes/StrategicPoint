// VFXFinal · WP-16 · contrato v1
using System;

namespace DaVinci.VFXFinal.GraphAuthoring
{
    /// <summary>Métricas de un grafo guardado (<c>SgGraph.Save</c>) o leído (<c>Sg.Inspect</c>).</summary>
    [Serializable]
    public sealed class SgReport
    {
        public string AssetPath;
        public bool IsSubGraph;
        public string Target;
        public bool SupportsVfx;

        /// <summary>Nodos de autor (sin contar bloques de contexto ni el nodo Output del subgraph).</summary>
        public int Nodes;
        public int Groups;
        public int StickyNotes;
        /// <summary>Cantidad de nodos SubGraph usados.</summary>
        public int SubGraphs;
        /// <summary>Errores: de compilación del shader importado (ShaderUtil.GetShaderMessages) + validación del grafo.</summary>
        public int Errors;
        public int Warnings;
        public bool VertexPositionConnected;

        /// <summary>Clases de nodo distintas usadas (ej. "MultiplyNode").</summary>
        public string[] NodeTypes = new string[0];
        /// <summary>Nombres visibles distintos de los nodos (ej. "Multiply", "Sub Graph").</summary>
        public string[] NodeNames = new string[0];
        /// <summary>Nombres visibles de las propiedades (y entradas de subgraph).</summary>
        public string[] PropertyNames = new string[0];
        public string[] PropertyReferences = new string[0];
        /// <summary>Referencias de las propiedades no expuestas (globals _VFX_*).</summary>
        public string[] GlobalReferences = new string[0];
        /// <summary>Salidas del subgraph (sólo subgraphs).</summary>
        public string[] Outputs = new string[0];
        /// <summary>Rutas de los .shadersubgraph referenciados.</summary>
        public string[] SubGraphPaths = new string[0];
        /// <summary>Títulos de los grupos en orden.</summary>
        public string[] GroupTitles = new string[0];
        /// <summary>Nodos fuera de la lista "vista en cursada" cuyo grupo no tiene sticky note de 80+ caracteres ("Nombre @ Grupo").</summary>
        public string[] NonCursadaNodesWithoutNote = new string[0];
        /// <summary>Nodos fuera de la lista "vista en cursada" (todos, con o sin nota).</summary>
        public string[] NonCursadaNodes = new string[0];
        /// <summary>Nombres de propiedades que violan la convención (plan 11.3).</summary>
        public string[] NamingViolations = new string[0];
        public string[] ErrorMessages = new string[0];
        public string[] WarningMessages = new string[0];

        public string ToJson(bool pretty = true) { return UnityEngine.JsonUtility.ToJson(this, pretty); }

        public override string ToString()
        {
            return AssetPath + ": nodos " + Nodes + ", grupos " + Groups + ", notas " + StickyNotes + ", subgraphs " + SubGraphs
                + ", errores " + Errors + (VertexPositionConnected ? ", vértices conectados" : "");
        }
    }
}
