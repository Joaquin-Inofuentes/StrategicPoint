// VFXFinal · WP-P2 · contrato v2-SP · origen WP-17 (contrato v1)
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
#if UNITY_6000_0_OR_NEWER
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
#endif

namespace DaVinci.VFXFinal.Rendering
{
    /// <summary>
    /// P3 · Máscara de silueta. Dibuja los objetivos en <c>_VFX_OutlineMask</c> (RGBA8, sin profundidad, sin MSAA,
    /// alto máximo <c>MaskMaxHeight</c>), limpia a 0, con ZTest Always y mezcla Max; una pasada por categoría
    /// fijando antes <c>_VFX_OutlineIndex</c>. El grafo escribe R = fundido por distancia y B = índice / 8, así que
    /// donde se superponen gana el índice mayor (la prioridad). No depende del orden.
    /// Unity 6: la máscara es una textura del RenderGraph creada en cada cuadro (el grafo la presta del pool y la limpia);
    /// al terminar la pasada queda publicada como global <c>_VFX_OutlineMask</c> (la lee el grafo del halo) y su handle
    /// pasa a P4 por <see cref="FrameMask"/>. 2022.3: <c>Execute</c> sobre el RTHandle de la feature, como en Fase 1.
    /// </summary>
    internal sealed class OutlineMaskPass : ScriptableRenderPass
    {
        private readonly List<ShaderTagId> _tags = OutlinePassUtil.CreateShaderTags();
        private readonly ProfilingSampler _sampler = new ProfilingSampler("VFX Outline P3 Mascara");
        private FilteringSettings _filtering;
        private RenderStateBlock _state;
        private Material _material;
#if UNITY_6000_0_OR_NEWER
        // _AmbientOcclusionParam de URP (SSAOUtils.ShaderConstants, interno). Con (0, 0, 0, 0) el factor de oclusión da 1.
        private static readonly int AmbientOcclusionParam = Shader.PropertyToID("_AmbientOcclusionParam");
        private int _width;
        private int _height;
#else
        private RTHandle _mask;
#endif

        public OutlineMaskPass()
        {
            profilingSampler = _sampler;
#if UNITY_6000_0_OR_NEWER
            requiresIntermediateTexture = true;
#endif
            _filtering = new FilteringSettings(RenderQueueRange.all, layerMask: -1, renderingLayerMask: OutlineCameraSettings.AllCategoriesMask);
            _state = new RenderStateBlock(RenderStateMask.Depth | RenderStateMask.Blend)
            {
                depthState = new DepthState(writeEnabled: false, compareFunction: CompareFunction.Always),
                blendState = new BlendState(separateMRTBlend: false, alphaToMask: false)
                {
                    blendState0 = new RenderTargetBlendState(
                        writeMask: ColorWriteMask.All,
                        sourceColorBlendMode: BlendMode.One,
                        destinationColorBlendMode: BlendMode.One,
                        sourceAlphaBlendMode: BlendMode.One,
                        destinationAlphaBlendMode: BlendMode.One,
                        colorBlendOperation: BlendOp.Max,
                        alphaBlendOperation: BlendOp.Max),
                },
            };
        }

#if UNITY_6000_0_OR_NEWER
        public void Setup(RenderPassEvent passEvent, Material material, int width, int height)
        {
            renderPassEvent = passEvent;
            _material = material;
            _width = Mathf.Max(1, width);
            _height = Mathf.Max(1, height);
        }

        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
        {
            // Primero se invalida: si esta pasada no se graba, P4 no debe leer la máscara de otra cámara o de otro cuadro.
            FrameMask shared = frameData.GetOrCreate<FrameMask>();
            shared.Texture = TextureHandle.nullHandle;

            UniversalResourceData resources = frameData.Get<UniversalResourceData>();
            if (_material == null || !OutlinePassUtil.HasCameraTargets(resources))
            {
                return;
            }

            UniversalRenderingData renderingData = frameData.Get<UniversalRenderingData>();
            UniversalCameraData cameraData = frameData.Get<UniversalCameraData>();
            UniversalLightData lightData = frameData.Get<UniversalLightData>();

            // Descriptor propio a propósito (no el del color de la cámara): RGBA8 UNorm sin MSAA, sin profundidad, sin
            // mips y con alto tope, igual que el RTHandle de Fase 1. Limpia a (0, 0, 0, 0) en su primer uso del cuadro.
            var desc = new TextureDesc(_width, _height)
            {
                name = OutlineShaderIds.MaskName,
                format = GraphicsFormat.R8G8B8A8_UNorm,
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                msaaSamples = MSAASamples.None,
                useMipMap = false,
                autoGenerateMips = false,
                clearBuffer = true,
                clearColor = Color.clear,
            };
            TextureHandle mask = renderGraph.CreateTexture(desc);

            using (IRasterRenderGraphBuilder builder = renderGraph.AddRasterRenderPass<PassData>(passName, out PassData passData, _sampler))
            {
                DrawingSettings drawing = OutlinePassUtil.OverrideDrawing(_tags, renderingData, cameraData, lightData, _material);
                for (int k = 1; k <= OutlineCameraSettings.CategoryCount; k++)
                {
                    _filtering.renderingLayerMask = OutlineCameraSettings.LayerMaskOf(k);
                    RendererListHandle renderers = OutlinePassUtil.CreateRendererList(renderGraph, renderingData.cullResults, drawing, _filtering, _state);
                    passData.Renderers[k - 1] = renderers;
                    builder.UseRendererList(renderers);
                }

                builder.SetRenderAttachment(mask, 0, AccessFlags.Write);
                // El grafo del halo (P4) muestrea la global _VFX_OutlineMask, igual que en Fase 1.
                builder.SetGlobalTextureAfterPass(mask, OutlineShaderIds.Mask);
                builder.AllowPassCulling(false);
                builder.AllowGlobalStateModification(true);
                builder.SetRenderFunc(static (PassData data, RasterGraphContext context) => Render(data, context));
            }

            shared.Texture = mask;
        }

        private static void Render(PassData data, RasterGraphContext context)
        {
            // La máscara son datos (R = fundido, B = índice / 8), no color: el SSAO no la puede oscurecer. El Unlit de
            // Shader Graph aplica SSAO a lo opaco (UNLIT_DEFAULT_SSAO) si el renderer tiene SSAO, y la palabra clave
            // sigue encendida hasta el fin de la cámara. Con el parámetro en cero el factor vale 1; es el mismo valor
            // que URP deja al terminar cada cámara (ScriptableRenderer.ClearRenderingState).
            context.cmd.SetGlobalVector(AmbientOcclusionParam, Vector4.zero);
            for (int k = 1; k <= OutlineCameraSettings.CategoryCount; k++)
            {
                context.cmd.SetGlobalFloat(OutlineShaderIds.Index, k);
                context.cmd.DrawRendererList(data.Renderers[k - 1]);
            }
        }

        /// <summary>
        /// Máscara del cuadro de la cámara que se está grabando, compartida con P4 por el contenedor del cuadro (en
        /// Fase 1 era el RTHandle de la feature). Inválida si P3 no se grabó.
        /// </summary>
        internal sealed class FrameMask : ContextItem
        {
            public TextureHandle Texture;

            public override void Reset()
            {
                Texture = TextureHandle.nullHandle;
            }
        }

        /// <summary>
        /// Listas por categoría - 1. El grafo saca estos datos de un pool: el arreglo se crea una vez por objeto del pool
        /// y sus seis elementos se reescriben en cada grabación.
        /// </summary>
        private sealed class PassData
        {
            public readonly RendererListHandle[] Renderers = new RendererListHandle[OutlineCameraSettings.CategoryCount];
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
                CoreUtils.SetRenderTarget(cmd, _mask, ClearFlag.Color, Color.clear);
                DrawingSettings drawing = OutlinePassUtil.OverrideDrawing(this, _tags, ref renderingData, _material);
                for (int k = 1; k <= OutlineCameraSettings.CategoryCount; k++)
                {
                    cmd.SetGlobalFloat(OutlineShaderIds.Index, k);
                    context.ExecuteCommandBuffer(cmd);
                    cmd.Clear();

                    _filtering.renderingLayerMask = OutlineCameraSettings.LayerMaskOf(k);
                    context.DrawRenderers(renderingData.cullResults, ref drawing, ref _filtering, ref _state);
                }

                // Nada posterior debe dibujar en la máscara por accidente: se vuelve a la cámara.
                OutlinePassUtil.BindCameraTargets(cmd, ref renderingData);
            }

            context.ExecuteCommandBuffer(cmd);
            CommandBufferPool.Release(cmd);
        }
#endif
    }
}
