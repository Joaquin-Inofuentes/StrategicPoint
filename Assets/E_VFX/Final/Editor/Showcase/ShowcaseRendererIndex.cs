// VFXFinal · WP-P5 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Rendering;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace DaVinci.VFXFinal.Editor.Showcase
{
    /// <summary>
    /// Índice del renderer de efectos (<c>VFXFinal_Renderer</c>) dentro de la lista de renderers del asset de URP activo,
    /// buscado POR NOMBRE. En Fase 1 era el 2 escrito a mano (tercero de <c>URP-HighFidelity</c>); en StrategicPoint los
    /// assets de calidad (<c>PC_RPAsset</c>, <c>Mobile_RPAsset</c>) tienen otra cantidad de renderers y el índice depende
    /// de cuál esté activo. Las cámaras del showcase usan este valor con <c>SetRenderer</c>. La búsqueda es la de WP-P4
    /// (<c>RendererIndexResolver</c>); este archivo sólo agrega el aviso si los assets de calidad no coinciden.
    /// </summary>
    internal static class ShowcaseRendererIndex
    {
        /// <summary>
        /// Índice del renderer de efectos en el asset activo, o -1 si no hay asset de URP o todavía no lo tiene (las
        /// cámaras usan el de por defecto). Avisa si los assets de calidad del proyecto no coinciden en el índice.
        /// </summary>
        public static int Resolve(ILog log)
        {
            var active = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            if (active == null)
            {
                log.Warn("Showcase: no hay un asset de URP activo; las cámaras usan el renderer por defecto.");
                return -1;
            }

            int index = IndexOf(active);
            if (index < 0)
            {
                log.Warn("Showcase: el renderer " + ProjectRenderingProfile.EffectsRendererName + " todavía no está en " + active.name + "; las cámaras usan el de por defecto.");
                return -1;
            }

            WarnIfQualityAssetsDisagree(active, index, log);
            return index;
        }

        /// <summary>Posición del renderer de efectos en la lista del asset (por nombre, vía WP-P4), o -1 si no está o está repetido.</summary>
        public static int IndexOf(UniversalRenderPipelineAsset asset)
        {
            return asset == null ? -1 : RendererIndexResolver.Find(asset, ProjectRenderingProfile.EffectsRendererName).IndexOr(-1);
        }

        private static void WarnIfQualityAssetsDisagree(UniversalRenderPipelineAsset active, int index, ILog log)
        {
            var seen = new HashSet<UniversalRenderPipelineAsset> { active };
            for (int level = 0; level < QualitySettings.names.Length; level++)
            {
                var asset = QualitySettings.GetRenderPipelineAssetAt(level) as UniversalRenderPipelineAsset;
                if (asset == null || !seen.Add(asset))
                {
                    continue;
                }

                int other = IndexOf(asset);
                if (other != index)
                {
                    log.Warn("Showcase: " + asset.name + " tiene el renderer " + ProjectRenderingProfile.EffectsRendererName + " en el índice " + other + " y "
                        + active.name + " en el " + index + "; con la calidad de " + asset.name + " la cámara usaría otro renderer.");
                }
            }
        }
    }
}
