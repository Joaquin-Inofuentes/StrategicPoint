// VFXFinal · WP-14 · contrato v1
using DaVinci.VFXFinal.Rendering;
using UnityEngine;

namespace DaVinci.VFXFinal.View
{
    /// <summary>
    /// Cámaras del ámbito. Es una lista VIVA: el showcase la cambia (foco, "ver todos", monitor) sin reconstruir el
    /// ámbito, así que una vista no guarda las cámaras: las recorre cuando las necesita. Puede estar vacía.
    /// Una vista de post proceso escribe en <see cref="GlobalsOf"/> de cada cámara (nunca en <c>Shader.SetGlobal*</c>).
    /// </summary>
    public interface IViewCameras
    {
        /// <summary>La primera de la lista; null si la lista está vacía.</summary>
        Camera Primary { get; }

        int Count { get; }

        /// <summary>Cámara de esa posición (0..Count-1). Puede haber sido destruida: comparar con null.</summary>
        Camera Get(int index);

        /// <summary>El <see cref="CameraShaderGlobals"/> de esa cámara, o null si no lo tiene (nunca se agrega solo).</summary>
        CameraShaderGlobals GlobalsOf(Camera camera);

        /// <summary>El <see cref="OutlineCameraSettings"/> de esa cámara, o null si no lo tiene (nunca se agrega solo).</summary>
        OutlineCameraSettings OutlineOf(Camera camera);
    }
}
