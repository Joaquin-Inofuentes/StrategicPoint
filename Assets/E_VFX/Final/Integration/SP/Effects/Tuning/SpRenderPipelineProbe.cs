// VFXFinal · WP-25 · contrato v2-SP
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace DaVinci.VFXFinal.Integration.SP.Effects
{
    /// <summary>
    /// Mira el pipeline activo (el de la calidad actual o el por defecto): sin textura de profundidad u opaca es la calidad
    /// Mobile de StrategicPoint (<c>Mobile_RPAsset</c>, S01 N-8). Sólo lee: no cambia el asset.
    /// </summary>
    public static class SpRenderPipelineProbe
    {
        /// <summary>true si al pipeline activo le falta la textura de profundidad o la opaca.</summary>
        public static bool LacksSceneTextures()
        {
            var asset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            if (asset == null)
            {
                return false;
            }

            return !asset.supportsCameraDepthTexture || !asset.supportsCameraOpaqueTexture;
        }
    }
}
