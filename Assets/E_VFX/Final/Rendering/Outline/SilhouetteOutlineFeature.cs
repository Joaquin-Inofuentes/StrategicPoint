// VFXFinal · WP-P2 · contrato v2-SP · origen WP-17 (contrato v1)
using System.Collections.Generic;
using UnityEngine;
#if !UNITY_6000_0_OR_NEWER
using UnityEngine.Experimental.Rendering;
#endif
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
#if UNITY_6000_0_OR_NEWER
using Unity.Collections;
using UnityEngine.Rendering.RenderGraphModule;
#endif

namespace DaVinci.VFXFinal.Rendering
{
    /// <summary>
    /// Outline estilo Left 4 Dead 2 (plan, sección 9.3). Cuatro pasadas en el mismo evento y en este orden: P1 marca de
    /// lo visible (stencil 0x08), P2 relleno de lo oculto (stencil 0x04, una vez por categoría de mayor a menor
    /// prioridad), P3 máscara de silueta en <c>_VFX_OutlineMask</c> (mezcla Max, una vez por categoría) y P4 halo de
    /// pantalla completa.
    /// Doble compatibilidad (WP-P2, anexo C): en Unity 6 (URP 17, <c>UNITY_6000_0_OR_NEWER</c>) cada pasada se graba en
    /// el RenderGraph (<c>RecordRenderGraph</c>, listas de renderers, máscara creada por el grafo en cada cuadro); en
    /// 2022.3 (URP 14) corre <c>Execute</c> igual que en Fase 1.
    /// Costo cero en reposo: sin <see cref="OutlineCameraSettings"/> habilitado en la cámara, sin objetivos reportados
    /// para el cuadro, con algún material faltante o en cámaras de escena, preview o reflexión, no encola nada.
    /// </summary>
    public sealed class SilhouetteOutlineFeature : ScriptableRendererFeature
    {
        /// <summary>Bit de stencil "el objeto se ve en este píxel" (lo escribe P1).</summary>
        public const int StencilVisibleBit = 0x08;

        /// <summary>Bit de stencil "este píxel ya tiene relleno de oculto" (lo escribe P2).</summary>
        public const int StencilFilledBit = 0x04;

        /// <summary>Pasadas que encola la feature cuando hay objetivos.</summary>
        public const int PassCount = 4;

        /// <summary>
        /// Máximo de RT de máscara en caché (una por cámara); al pasarlo se liberan todas. Sólo en URP 14: en Unity 6 la
        /// máscara es un recurso del RenderGraph (el grafo la presta y la recupera en cada cuadro) y no hay caché propia.
        /// </summary>
        public const int MaxCachedMasks = 8;

        [SerializeField] private Material markMaterial;
        [SerializeField] private Material fillMaterial;
        [SerializeField] private Material maskMaterial;
        [SerializeField] private Material haloMaterial;
        [SerializeField] private RenderPassEvent passEvent = RenderPassEvent.BeforeRenderingPostProcessing;

        private OutlineMarkPass _markPass;
        private OutlineHiddenFillPass _fillPass;
        private OutlineMaskPass _maskPass;
        private OutlineHaloPass _haloPass;
#if !UNITY_6000_0_OR_NEWER
        private readonly Dictionary<int, RTHandle> _masks = new Dictionary<int, RTHandle>();
#endif

        /// <summary>P1: <c>SH-EL-01_Outline_Marca</c> (Unlit opaco, trivial).</summary>
        public Material MarkMaterial { get => markMaterial; set => markMaterial = value; }

        /// <summary>P2: <c>SH-EL-01_Outline_Relleno</c> (Unlit transparente, ZTest Greater, ZWrite apagado).</summary>
        public Material FillMaterial { get => fillMaterial; set => fillMaterial = value; }

        /// <summary>P3: <c>SH-EL-01_Outline_Mascara</c> (Unlit, ZTest Always).</summary>
        public Material MaskMaterial { get => maskMaterial; set => maskMaterial = value; }

        /// <summary>P4: <c>SH-EL-01_Outline_Halo</c> (Fullscreen Shader Graph, mezcla alfa, pasada 0).</summary>
        public Material HaloMaterial { get => haloMaterial; set => haloMaterial = value; }

        /// <summary>Evento de las cuatro pasadas (por defecto <c>BeforeRenderingPostProcessing</c>: después de la niebla PP-02, plan 10.1).</summary>
        public RenderPassEvent PassEvent { get => passEvent; set => passEvent = value; }

        /// <summary>true si los cuatro materiales están asignados.</summary>
        public bool MaterialsReady => markMaterial != null && fillMaterial != null && maskMaterial != null && haloMaterial != null;

        /// <summary>Pasadas encoladas en el último <see cref="AddRenderPasses"/> (0 o <see cref="PassCount"/>). Para tests.</summary>
        public int EnqueuedPassCount { get; private set; }

        public override void Create()
        {
            _markPass = new OutlineMarkPass();
            _fillPass = new OutlineHiddenFillPass();
            _maskPass = new OutlineMaskPass();
            _haloPass = new OutlineHaloPass();
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            EnqueuedPassCount = 0;
            ref CameraData cameraData = ref renderingData.cameraData;
            Camera camera = cameraData.camera;

            OutlineCameraSettings settings = null;
            bool hasSettings = camera != null && camera.TryGetComponent(out settings) && settings.isActiveAndEnabled;
            int activeTargets = hasSettings ? settings.ActiveTargetsFor(Time.frameCount) : 0;
            if (!ShouldEnqueue(cameraData.cameraType, hasSettings, activeTargets, MaterialsReady))
            {
                return;
            }

            if (_markPass == null)
            {
                Create();
            }

            OutlineFrameData data = settings.Data.Sanitized();
            RenderTextureDescriptor target = cameraData.cameraTargetDescriptor;
            ComputeMaskSize(target.width, target.height, data.MaskMaxHeight, out int maskWidth, out int maskHeight);
#if !UNITY_6000_0_OR_NEWER
            RTHandle mask = MaskFor(camera, maskWidth, maskHeight);
#endif
            Vector4 texel = RadiusToUv(data.ThicknessPx, data.EdgeSoftnessPx, target.width, target.height);

            _markPass.Setup(passEvent, markMaterial, in data, texel);
            _fillPass.Setup(passEvent, fillMaterial, in data);
#if UNITY_6000_0_OR_NEWER
            // La máscara la crea P3 dentro del grafo con este tamaño; P4 la recibe por el contenedor del cuadro.
            _maskPass.Setup(passEvent, maskMaterial, maskWidth, maskHeight);
            _haloPass.Setup(passEvent, haloMaterial);
#else
            _maskPass.Setup(passEvent, maskMaterial, mask);
            _haloPass.Setup(passEvent, haloMaterial, mask);
#endif

            renderer.EnqueuePass(_markPass);
            renderer.EnqueuePass(_fillPass);
            renderer.EnqueuePass(_maskPass);
            renderer.EnqueuePass(_haloPass);
            EnqueuedPassCount = PassCount;
        }

#if !UNITY_6000_0_OR_NEWER
        protected override void Dispose(bool disposing)
        {
            ReleaseMasks();
        }
#endif

        /// <summary>
        /// Decisión de encolar (pura, sin estado): no en cámaras de escena, preview ni reflexión; sí sólo si la cámara
        /// tiene <see cref="OutlineCameraSettings"/> habilitado, hay objetivos para el cuadro y están los 4 materiales.
        /// </summary>
        public static bool ShouldEnqueue(CameraType cameraType, bool hasSettings, int activeTargets, bool materialsReady)
        {
            if (cameraType == CameraType.SceneView || cameraType == CameraType.Preview || cameraType == CameraType.Reflection)
            {
                return false;
            }

            return hasSettings && activeTargets > 0 && materialsReady;
        }

        /// <summary>
        /// Convierte el grosor y el borde suave (píxeles a 1080p) a UV de la cámara: y = px / 1080 (fracción del alto),
        /// x = y * alto / ancho. Así el grosor es el mismo en pantalla con cualquier resolución y render scale.
        /// Devuelve (radioU, radioV, bordeU, bordeV).
        /// </summary>
        public static Vector4 RadiusToUv(float thicknessPx, float edgeSoftnessPx, int targetWidth, int targetHeight)
        {
            float aspect = targetWidth > 0 && targetHeight > 0 ? (float)targetHeight / targetWidth : 1f;
            float radiusV = Mathf.Max(0f, thicknessPx) / OutlineFrameData.ReferenceHeightPx;
            float softV = Mathf.Max(0f, edgeSoftnessPx) / OutlineFrameData.ReferenceHeightPx;
            return new Vector4(radiusV * aspect, radiusV, softV * aspect, softV);
        }

        /// <summary>Tamaño de la máscara: el de la cámara, reducido (manteniendo el aspecto) si pasa <paramref name="maxHeight"/>.</summary>
        public static void ComputeMaskSize(int targetWidth, int targetHeight, int maxHeight, out int width, out int height)
        {
            width = Mathf.Max(1, targetWidth);
            height = Mathf.Max(1, targetHeight);
            if (maxHeight > 0 && height > maxHeight)
            {
                width = Mathf.Max(1, Mathf.RoundToInt(width * ((float)maxHeight / height)));
                height = maxHeight;
            }
        }

#if !UNITY_6000_0_OR_NEWER
        private RTHandle MaskFor(Camera camera, int width, int height)
        {
            int key = camera.GetInstanceID();
            if (!_masks.TryGetValue(key, out RTHandle handle) && _masks.Count >= MaxCachedMasks)
            {
                ReleaseMasks();
            }

            var descriptor = new RenderTextureDescriptor(width, height, GraphicsFormat.R8G8B8A8_UNorm, 0)
            {
                msaaSamples = 1,
                useMipMap = false,
                autoGenerateMips = false,
                dimension = TextureDimension.Tex2D,
            };
            RenderingUtils.ReAllocateIfNeeded(ref handle, descriptor, FilterMode.Bilinear, TextureWrapMode.Clamp, name: OutlineShaderIds.MaskName);
            _masks[key] = handle;
            return handle;
        }

        private void ReleaseMasks()
        {
            foreach (KeyValuePair<int, RTHandle> entry in _masks)
            {
                entry.Value?.Release();
            }

            _masks.Clear();
        }
#endif
    }

    /// <summary>Ayudas compartidas por las cuatro pasadas del outline.</summary>
    internal static class OutlinePassUtil
    {
#if !UNITY_6000_0_OR_NEWER
        /// <summary>
        /// Enlaza color y profundidad de la cámara de forma explícita. Las pasadas de pantalla completa de URP 14
        /// (FullScreenPassRendererFeature) enlazan sólo color por fuera del estado que recuerda el renderer; si una de
        /// ellas corre antes en el mismo evento, sin esto P1 y P2 dibujarían sin buffer de profundidad.
        /// En Unity 6 no hace falta: cada pasada del grafo declara sus propios adjuntos.
        /// </summary>
        public static void BindCameraTargets(CommandBuffer cmd, ref RenderingData renderingData)
        {
            ScriptableRenderer renderer = renderingData.cameraData.renderer;
            CoreUtils.SetRenderTarget(cmd, renderer.cameraColorTargetHandle, renderer.cameraDepthTargetHandle);
        }
#endif

        /// <summary>Etiquetas de pasada habituales de URP para elegir qué renderers se dibujan.</summary>
        public static List<ShaderTagId> CreateShaderTags()
        {
            return new List<ShaderTagId>
            {
                new ShaderTagId("UniversalForward"),
                new ShaderTagId("UniversalForwardOnly"),
                new ShaderTagId("SRPDefaultUnlit"),
            };
        }

#if UNITY_6000_0_OR_NEWER
        /// <summary>Globals de estilo comunes a todo el cuadro (los fija P1, antes que nada). Versión RenderGraph.</summary>
        public static void PushFrameGlobals(RasterCommandBuffer cmd, in OutlineFrameData data, Vector4 texel)
#else
        /// <summary>Globals de estilo comunes a todo el cuadro (los fija P1, antes que nada).</summary>
        public static void PushFrameGlobals(CommandBuffer cmd, in OutlineFrameData data, Vector4 texel)
#endif
        {
            cmd.SetGlobalVector(OutlineShaderIds.Texel, texel);
            cmd.SetGlobalVector(OutlineShaderIds.Fade, new Vector4(data.FadeStartMeters, data.FadeEndMeters, 0f, 0f));
            cmd.SetGlobalVector(OutlineShaderIds.Fill, new Vector4(data.HiddenFillAlpha, data.VisibleFillAlpha, 0f, 0f));
            cmd.SetGlobalFloat(OutlineShaderIds.Pulse, data.Pulse);
            for (int k = 1; k <= OutlineCameraSettings.CategoryCount; k++)
            {
                cmd.SetGlobalVector(OutlineShaderIds.PaletteColorOf(k), ShaderColor(data.CategoryColor(k)));
            }
        }

        /// <summary>
        /// INT-4 (OUT-5): color de la paleta (sRGB, tabla 9.2) en el espacio de color de los shaders. <c>CommandBuffer.SetGlobalColor</c>
        /// NO lo pasa a lineal: en el proyecto (Linear) el halo salía lavado (#4CFF6A se veía #94FFAD, 72/255 de error). Se manda
        /// como vector ya convertido, que no se vuelve a convertir.
        /// </summary>
        public static Vector4 ShaderColor(Color color)
        {
            return QualitySettings.activeColorSpace == ColorSpace.Linear ? (Vector4)color.linear : (Vector4)color;
        }

#if UNITY_6000_0_OR_NEWER
        /// <summary>
        /// true si el grafo tiene color y profundidad de cámara donde dibujar. Una cámara que sólo renderiza profundidad
        /// a una textura no tiene color activo: ahí ninguna de las cuatro pasadas se graba.
        /// </summary>
        public static bool HasCameraTargets(UniversalResourceData resources)
        {
            return resources != null && resources.activeColorTexture.IsValid() && resources.activeDepthTexture.IsValid();
        }

        /// <summary>
        /// Igual que en Fase 1: material de reemplazo en su pasada 0 y orden de opacos de la cámara. Además apaga el LOD
        /// cross-fade por stencil de URP en estos dibujos (como hace <c>DepthOnlyPass</c>): el stencil lo fija la pasada.
        /// </summary>
        public static DrawingSettings OverrideDrawing(List<ShaderTagId> tags, UniversalRenderingData renderingData,
            UniversalCameraData cameraData, UniversalLightData lightData, Material material)
        {
            DrawingSettings drawing = RenderingUtils.CreateDrawingSettings(tags, renderingData, cameraData, lightData, cameraData.defaultOpaqueSortFlags);
            drawing.overrideMaterial = material;
            drawing.overrideMaterialPassIndex = 0;
            drawing.lodCrossFadeStencilMask = 0;
            return drawing;
        }

        /// <summary>
        /// Lista de renderers con el estado de la pasada: reemplaza a <c>ScriptableRenderContext.DrawRenderers</c>
        /// (obsoleto en Unity 6). Hace lo mismo que <c>RenderingUtils.CreateRendererListWithRenderStateBlock</c> de URP 17
        /// (interna): un solo bloque de estado para todos los objetos (etiqueta vacía). Los NativeArray van con
        /// <c>Allocator.Temp</c> y sin liberar a mano, como en URP: el grafo crea la lista recién al compilarse, en el
        /// mismo cuadro, y la memoria temporal se recupera sola al terminar el cuadro.
        /// </summary>
        public static RendererListHandle CreateRendererList(RenderGraph renderGraph, in CullingResults cullResults,
            in DrawingSettings drawing, in FilteringSettings filtering, in RenderStateBlock state)
        {
            var tagValues = new NativeArray<ShaderTagId>(1, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
            tagValues[0] = ShaderTagId.none;
            var stateBlocks = new NativeArray<RenderStateBlock>(1, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
            stateBlocks[0] = state;
            var param = new RendererListParams(cullResults, drawing, filtering)
            {
                tagValues = tagValues,
                stateBlocks = stateBlocks,
                isPassTagName = false,
            };
            return renderGraph.CreateRendererList(param);
        }
#else
        public static DrawingSettings OverrideDrawing(ScriptableRenderPass pass, List<ShaderTagId> tags, ref RenderingData renderingData, Material material)
        {
            DrawingSettings drawing = pass.CreateDrawingSettings(tags, ref renderingData, renderingData.cameraData.defaultOpaqueSortFlags);
            drawing.overrideMaterial = material;
            drawing.overrideMaterialPassIndex = 0;
            return drawing;
        }
#endif
    }
}
