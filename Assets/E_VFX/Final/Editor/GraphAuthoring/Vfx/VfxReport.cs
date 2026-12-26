// VFXFinal · WP-16 · contrato v1
using System;

namespace DaVinci.VFXFinal.GraphAuthoring
{
    /// <summary>Métricas de un VFX guardado (<c>VfxGraph.Save</c>) o leído (<c>Vfx.Inspect</c>).</summary>
    [Serializable]
    public sealed class VfxReport
    {
        public string AssetPath;
        public int Systems;
        public int Groups;
        public int StickyNotes;
        /// <summary>Subgraphs de VFX usados (bloques, operadores o contextos subgraph).</summary>
        public int Subgraphs;
        public int Contexts;
        public int Blocks;
        /// <summary>Errores de compilación: excepciones del compilador de VFX + mensajes de error de los shaders generados.</summary>
        public int Errors;
        public int Warnings;
        public string[] SystemNames = new string[0];
        public string[] Events = new string[0];
        public string[] ExposedProperties = new string[0];
        public string[] OutputsShaderGraphs = new string[0];
        public string[] BlockTypes = new string[0];
        public string[] GroupTitles = new string[0];
        public string[] NamingViolations = new string[0];
        public string[] ErrorMessages = new string[0];
        public string[] WarningMessages = new string[0];

        public string ToJson(bool pretty = true) { return UnityEngine.JsonUtility.ToJson(this, pretty); }

        public override string ToString()
        {
            return AssetPath + ": sistemas " + Systems + ", grupos " + Groups + ", notas " + StickyNotes + ", expuestas " + ExposedProperties.Length
                + ", salidas SG " + OutputsShaderGraphs.Length + ", errores " + Errors;
        }
    }
}
