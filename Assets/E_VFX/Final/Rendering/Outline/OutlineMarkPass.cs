// VFXFinal · WP-P2 · contrato v2-SP · origen WP-17 (contrato v1)
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
#if UNITY_6000_0_OR_NEWER
using UnityEngine.Rendering.RenderGraphModule;
#endif

namespace DaVinci.VFXFinal.Rendering
{
    /// <summary>
    /// P1 · Marca de lo visible. Dibuja todos los objetivos (las 6 categorías juntas) sobre color y profundidad de la
    /// cámara con ZTest LEqual, ZWrite apagado, offset -1/-1 y sin escribir color; el stencil escribe el bit 0x08
    /// donde el objeto se ve. También fija los globals de estilo del cuadro.
    /// Unity 6: una pasada raster del RenderGraph con una lista de renderers, sobre el color y la profundidad activos de
    /// la cámara. 2022.3: <c>Execute</c> con <c>DrawRenderers</c>, como en Fase 1.
    /// </summary>
    internal sealed class OutlineMarkPass : ScriptableRenderPass
    {
        private readonly List<ShaderTagId> _tags = OutlinePassUtil.CreateShaderTags();
        private readonly ProfilingSampler _sampler = new ProfilingSampler("VFX Outline P1 Marca");
        private FilteringSettings _filtering;
        private RenderStateBlock _state;
        private Material _material;
        private OutlineFrameData _data;
        private Vector4 _texel;

        public OutlineMarkPass()
        {
            profilingSampler = _sampler;
#if UNITY_6000_0_OR_NEWER
            // Como en Fase 1: siempre sobre la textura intermedia (origen de UV abajo a la izquierda en las cuatro pasadas).
            requiresIntermediateTexture = true;
#endif
            _filtering = new FilteringSettings(RenderQueueRange.all, layerMask: -1, renderingLayerMask: OutlineCameraSettings.AllCategoriesMask | OutlineCameraSettings.ExcludedLayerMask);
            _state = new RenderStateBlock(RenderStateMask.Depth | RenderStateMask.Stencil | RenderStateMask.Raster | RenderStateMask.Blend)
            {
                depthState = new DepthState(writeEnabled: false, compareFunction: CompareFunction.LessEqual),
                rasterState = new RasterState(cullingMode: CullMode.Back, offsetUnits: -1, offsetFactor: -1f),
                blendState = new BlendState(separateMRTBlend: false, alphaToMask: false) { blendState0 = new RenderTargetBlendState(writeMask: (ColorWriteMask)0) },
                stencilReference = SilhouetteOutlineFeature.StencilVisibleBit,
                stencilState = new StencilState(
                    enabled: true,
                    readMask: 0xFF,
                    writeMask: (byte)SilhouetteOutlineFeature.StencilVisibleBit,
                    compareFunction: CompareFunction.Always,
                    passOperation: StencilOp.Replace,
                    failOperation: StencilOp.Keep,
                    zFailOperation: StencilOp.Keep),
            };
        }

        public void Setup(RenderPassEvent passEvent, Material material, in OutlineFrameData data, Vector4 texel)
        {
            renderPassEvent = passEvent;
            _material = material;
            _data = data;
            _texel = texel;
        }

#if UNITY_6000_0_OR_NEWER
        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
        {
            UniversalResourceData resources = frameData.Get<UniversalResourceData>();
            if (_material == null || !OutlinePassUtil.HasCameraTargets(resources))
            {
                return;
            }

            UniversalRenderingData renderingData = frameData.Get<UniversalRenderingData>();
            UniversalCameraData cameraData = frameData.Get<UniversalCameraData>();
            UniversalLightData lightData = frameData.Get<UniversalLightData>();

            using (IRasterRenderGraphBuilder builder = renderGraph.AddRasterRenderPass<PassData>(passName, out PassData passData, _sampler))
            {
                DrawingSettings drawing = OutlinePassUtil.OverrideDrawing(_tags, renderingData, cameraData, lightData, _material);
                passData.Renderers = OutlinePassUtil.CreateRendererList(renderGraph, renderingData.cullResults, drawing, _filtering, _state);
                passData.Data = _data;
                passData.Texel = _texel;

                builder.UseRendererList(passData.Renderers);
                builder.SetRenderAttachment(resources.activeColorTexture, 0, AccessFlags.Write);
                builder.SetRenderAttachmentDepth(resources.activeDepthTexture, AccessFlags.ReadWrite);
                builder.AllowPassCulling(false);
                builder.AllowGlobalStateModification(true);
                builder.SetRenderFunc(static (PassData data, RasterGraphContext context) => Render(data, context));
            }
        }

        private static void Render(PassData data, RasterGraphContext context)
        {
            OutlinePassUtil.PushFrameGlobals(context.cmd, in data.Data, data.Texel);
            context.cmd.DrawRendererList(data.Renderers);
        }

        /// <summary>Datos de la pasada. El grafo los saca de un pool: se asignan todos en cada grabación.</summary>
        private sealed class PassData
        {
            public RendererListHandle Renderers;
            public OutlineFrameData Data;
            public Vector4 Texel;
        }
#else
        public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
        {
            if (_material == null)
            {
                return;
            }

            CommandBuffer cmd = CommandBufferPool.Get();
            using (new ProfilingScope(cmd, _sampler))
            {
                OutlinePassUtil.PushFrameGlobals(cmd, in _data, _texel);
                OutlinePassUtil.BindCameraTargets(cmd, ref renderingData);
                context.ExecuteCommandBuffer(cmd);
                cmd.Clear();

                DrawingSettings drawing = OutlinePassUtil.OverrideDrawing(this, _tags, ref renderingData, _material);
                context.DrawRenderers(renderingData.cullResults, ref drawing, ref _filtering, ref _state);
            }

            context.ExecuteCommandBuffer(cmd);
            CommandBufferPool.Release(cmd);
        }
#endif
    }
}
