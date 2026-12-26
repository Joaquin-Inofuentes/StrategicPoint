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
    /// P2 · Relleno de lo oculto. Una pasada por categoría, de mayor a menor prioridad (6 a 1), fijando antes
    /// <c>_VFX_OutlineColor</c>. ZTest Greater (sólo donde el objeto está tapado), ZWrite apagado; stencil Equal con
    /// referencia 0 sobre la máscara de lectura 0x0C (ni visible ni ya rellenado) e Invert sobre 0x04: cada píxel se
    /// pinta una sola vez y gana la categoría de mayor prioridad.
    /// Unity 6: una sola pasada raster del RenderGraph con seis listas de renderers (una por categoría, en el mismo
    /// orden). 2022.3: <c>Execute</c> con <c>DrawRenderers</c>, como en Fase 1.
    /// </summary>
    internal sealed class OutlineHiddenFillPass : ScriptableRenderPass
    {
        private const byte ReadMask = SilhouetteOutlineFeature.StencilVisibleBit | SilhouetteOutlineFeature.StencilFilledBit;

        private readonly List<ShaderTagId> _tags = OutlinePassUtil.CreateShaderTags();
        private readonly ProfilingSampler _sampler = new ProfilingSampler("VFX Outline P2 Relleno");
        private FilteringSettings _filtering;
        private RenderStateBlock _state;
        private Material _material;
        private OutlineFrameData _data;

        public OutlineHiddenFillPass()
        {
            profilingSampler = _sampler;
#if UNITY_6000_0_OR_NEWER
            requiresIntermediateTexture = true;
#endif
            _filtering = new FilteringSettings(RenderQueueRange.all, layerMask: -1, renderingLayerMask: OutlineCameraSettings.AllCategoriesMask);
            _state = new RenderStateBlock(RenderStateMask.Depth | RenderStateMask.Stencil)
            {
                depthState = new DepthState(writeEnabled: false, compareFunction: CompareFunction.Greater),
                stencilReference = 0,
                stencilState = new StencilState(
                    enabled: true,
                    readMask: ReadMask,
                    writeMask: (byte)SilhouetteOutlineFeature.StencilFilledBit,
                    compareFunction: CompareFunction.Equal,
                    passOperation: StencilOp.Invert,
                    failOperation: StencilOp.Keep,
                    zFailOperation: StencilOp.Keep),
            };
        }

        public void Setup(RenderPassEvent passEvent, Material material, in OutlineFrameData data)
        {
            renderPassEvent = passEvent;
            _material = material;
            _data = data;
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
                for (int k = OutlineCameraSettings.CategoryCount; k >= 1; k--)
                {
                    _filtering.renderingLayerMask = OutlineCameraSettings.LayerMaskOf(k);
                    RendererListHandle renderers = OutlinePassUtil.CreateRendererList(renderGraph, renderingData.cullResults, drawing, _filtering, _state);
                    passData.Renderers[k - 1] = renderers;
                    passData.Colors[k - 1] = OutlinePassUtil.ShaderColor(_data.CategoryColor(k));   // INT-4: en lineal (OUT-5)
                    builder.UseRendererList(renderers);
                }

                builder.SetRenderAttachment(resources.activeColorTexture, 0, AccessFlags.Write);
                builder.SetRenderAttachmentDepth(resources.activeDepthTexture, AccessFlags.ReadWrite);
                builder.AllowPassCulling(false);
                builder.AllowGlobalStateModification(true);
                builder.SetRenderFunc(static (PassData data, RasterGraphContext context) => Render(data, context));
            }
        }

        private static void Render(PassData data, RasterGraphContext context)
        {
            for (int k = OutlineCameraSettings.CategoryCount; k >= 1; k--)
            {
                context.cmd.SetGlobalVector(OutlineShaderIds.Color, data.Colors[k - 1]);
                context.cmd.DrawRendererList(data.Renderers[k - 1]);
            }
        }

        /// <summary>
        /// Datos de la pasada, indexados por categoría - 1. El grafo los saca de un pool: los arreglos se crean una vez
        /// por objeto del pool y sus seis elementos se reescriben en cada grabación.
        /// </summary>
        private sealed class PassData
        {
            public readonly RendererListHandle[] Renderers = new RendererListHandle[OutlineCameraSettings.CategoryCount];
            public readonly Vector4[] Colors = new Vector4[OutlineCameraSettings.CategoryCount];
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
                OutlinePassUtil.BindCameraTargets(cmd, ref renderingData);
                DrawingSettings drawing = OutlinePassUtil.OverrideDrawing(this, _tags, ref renderingData, _material);
                for (int k = OutlineCameraSettings.CategoryCount; k >= 1; k--)
                {
                    cmd.SetGlobalVector(OutlineShaderIds.Color, OutlinePassUtil.ShaderColor(_data.CategoryColor(k)));   // INT-4: en lineal (OUT-5)
                    context.ExecuteCommandBuffer(cmd);
                    cmd.Clear();

                    _filtering.renderingLayerMask = OutlineCameraSettings.LayerMaskOf(k);
                    context.DrawRenderers(renderingData.cullResults, ref drawing, ref _filtering, ref _state);
                }
            }

            context.ExecuteCommandBuffer(cmd);
            CommandBufferPool.Release(cmd);
        }
#endif
    }
}
