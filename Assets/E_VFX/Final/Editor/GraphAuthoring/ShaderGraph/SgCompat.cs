// VFXFinal · WP-P3 · contrato v2-SP
using System.Collections.Generic;
#if UNITY_6000_0_OR_NEWER
using System.Reflection;
#endif
using UnityEditor.ShaderGraph;

namespace DaVinci.VFXFinal.GraphAuthoring
{
    /// <summary>
    /// Lo que cambia entre Shader Graph 14.0.8 (Unity 2022.3.5f1) y 17.6 (Unity 6000.6.2f1) para el DSL (anexo C, 9). El resto
    /// de los internos que usa el DSL (GraphData, nodos, slots, bloques, targets de URP, MultiJson, FileUtilities) compila y
    /// se comporta igual en las dos versiones: ver el INFORME de WP-P3.
    /// </summary>
    internal static class SgCompat
    {
        /// <summary>
        /// Agrega un nodo con la vista previa cerrada. 17.6: <c>GraphData.AddNode(node, usePreviewPref = true)</c> abre la vista
        /// previa según la preferencia del usuario "Expand Node Preview on Node creation" (activa por defecto) y pisaría el
        /// <c>previewExpanded = false</c> del DSL; con <c>usePreviewPref = false</c> lo respeta. 14.0.8 no tiene el parámetro.
        /// </summary>
        internal static void AddNodeCollapsed(GraphData data, AbstractMaterialNode node)
        {
            node.previewExpanded = false;
#if UNITY_6000_0_OR_NEWER
            data.AddNode(node, false);
#else
            data.AddNode(node);
#endif
        }

        /// <summary>
        /// Opciones que URP 17.6 agregó al subtarget Unlit, encendidas por defecto (<c>UniversalUnlitSubTarget.cs:23</c> y
        /// <c>:26</c>): "Default Decal Blending" mezcla las calcomanías DBuffer en el color y "Default SSAO" multiplica el color
        /// de lo opaco por la oclusión (<c>Editor/ShaderGraph/Includes/UnlitPass.hlsl</c>). Se fijan sólo si el constructor del
        /// efecto las pidió (<see cref="SgSurface.DefaultDecalBlending"/>, <see cref="SgSurface.DefaultSsao"/>). El target de
        /// URP se maneja por reflexión, como en <c>SgInternals.CreateTarget</c>. En URP 14 no existen (el Unlit siempre aplica
        /// calcomanías y SSAO) y no se hace nada: el grafo queda como en Fase 1.
        /// </summary>
        internal static void ApplyUnlitOptions(object unlitSubTarget, SgSurface surface, List<string> notes)
        {
#if UNITY_6000_0_OR_NEWER
            SetOptionalBool(unlitSubTarget, "m_DefaultDecalBlending", surface.UnlitDecalBlending, "Default Decal Blending", notes);
            SetOptionalBool(unlitSubTarget, "m_DefaultSSAO", surface.UnlitSsao, "Default SSAO", notes);
#endif
        }

#if UNITY_6000_0_OR_NEWER
        static void SetOptionalBool(object owner, string field, bool? value, string label, List<string> notes)
        {
            if (!value.HasValue) return;
            FieldInfo info = owner?.GetType().GetField(field, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (info == null || info.FieldType != typeof(bool))
            {
                notes.Add("El subtarget Unlit de esta versión de URP no tiene \"" + label + "\" (" + field + "): queda el valor del paquete.");
                return;
            }

            info.SetValue(owner, value.Value);
        }
#endif
    }
}
