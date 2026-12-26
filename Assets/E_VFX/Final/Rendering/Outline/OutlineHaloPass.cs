// VFXFinal · WP-P2 · contrato v2-SP · origen WP-17 (contrato v1)
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
#if UNITY_6000_0_OR_NEWER
using UnityEngine.Rendering.RenderGraphModule;
#endif

namespace DaVinci.VFXFinal.Rendering
{
    /// <summary>
    /// P4 · Halo. Dibujo de pantalla completa (triángulo procedural, pasada 0 del Fullscreen Shader Graph) sobre el
    /// color de la cámara. El grafo lee <c>_VFX_OutlineMask</c> y los globals de grosor, pulso, fundido, relleno y
    /// paleta que fijó P1; la mezcla alfa la define el grafo.
    /// Unity 6: pasada raster del RenderGraph que declara la lectura de la máscara de P3 (recibida por
    /// <see cref="OutlineMaskPass.FrameMask"/>) y dibuja sobre el color activo. 2022.3: <c>Execute</c>, como en Fase 1.
    /// </summary>
    internal sealed class OutlineHaloPass : ScriptableRenderPass
    {
        private readonly ProfilingSampler _sampler = new ProfilingSampler("VFX Outline P4 Halo");
        private Material _material;
#if !UNITY_6000_0_OR_NEWER
        private RTHandle _mask;
#endif

        public OutlineHaloPass()
        {
            profilingSampler = _sampler;
#if UNITY_6000_0_OR_NEWER
            requiresIntermediateTexture = true;
#endif
        }

#if UNITY_6000_0_OR_NEWER
        public void Setup(RenderPassEvent passEvent, Material material)
        {
            renderPassEvent = passEvent;
            _material = material;
        }

        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
        {
            UniversalResourceData resources = frameData.Get<UniversalResourceData>();
            if (_material == null || !OutlinePassUtil.HasCameraTargets(resources) || !frameData.Contains<OutlineMaskPass.FrameMask>())
            {
                return;
            }

            TextureHandle mask = frameData.Get<OutlineMaskPass.FrameMask>().Texture;
            if (!mask.IsValid())
            {
                return;
            }

            using (IRasterRenderGraphBuilder builder = renderGraph.AddRasterRenderPass<PassData>(passName, out PassData passData, _sampler))
            {
                passData.Material = _material;

                // La máscara llega al shader como global (la publica P3); esto declara la dependencia y la mantiene viva.
                builder.UseTexture(mask, AccessFlags.Read);
                builder.SetRenderAttachment(resources.activeColorTexture, 0, AccessFlags.Write);
                builder.AllowPassCulling(false);
                builder.SetRenderFunc(static (PassData data, RasterGraphContext context) => Render(data, context));
            }
        }

        private static void Render(PassData data, RasterGraphContext context)
        {
            // Lo mismo que CoreUtils.DrawFullScreen en Fase 1: triángulo procedural de 3 vértices con la pasada 0
            // (DrawProcedural) del Fullscreen Shader Graph, sin bloque de propiedades.
            context.cmd.DrawProcedural(Matrix4x4.identity, data.Material, 0, MeshTopology.Triangles, 3, 1);
        }

        /// <summary>Datos de la pasada. El grafo los saca de un pool: se asignan en cada grabación.</summary>
        private sealed class PassData
        {
            public Material Material;
        }
#else
        public void Setup(RenderPassEvent passEvent, Material material, RTHandle mask)
        {
            renderPassEvent = passEvent;
            _material = material;
            _mask = mask;
        }

        public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
        {
            if (_material == null || _mask == null)
            {
                return;
            }

            CommandBuffer cmd = CommandBufferPool.Get();
            using (new ProfilingScope(cmd, _sampler))
            {
                cmd.SetGlobalTexture(OutlineShaderIds.Mask, _mask);
                OutlinePassUtil.BindCameraTargets(cmd, ref renderingData);
                CoreUtils.DrawFullScreen(cmd, _material, null, 0);
            }

            context.ExecuteCommandBuffer(cmd);
            CommandBufferPool.Release(cmd);
        }
#endif
    }
}
