// VFXFinal · WP-P4 · contrato v2-SP
using System;
using System.Collections.Generic;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
#if !UNITY_6000_0_OR_NEWER
using System.Reflection;
#endif

namespace DaVinci.VFXFinal.Rendering
{
    /// <summary>
    /// Resuelve el índice de un renderer POR NOMBRE en la lista de un asset de URP (anexo C, 2.2 A4). Reemplaza al
    /// índice "2" fijo de Fase 1: en la copia de StrategicPoint el renderer de efectos queda en el índice 1 de
    /// <c>PC_RPAsset</c> y de <c>Mobile_RPAsset</c>, y mañana puede quedar en otro sin tocar código.
    /// El núcleo (<see cref="Find(IReadOnlyList{string}, string)"/>) es puro y se prueba sin assets; las variantes con
    /// asset sólo leen la lista (nunca la cambian). Sin estado estático.
    /// </summary>
    public static class RendererIndexResolver
    {
        /// <summary>Busca <paramref name="rendererName"/> (comparación ordinal exacta) en una lista de nombres.</summary>
        public static RendererLookup Find(IReadOnlyList<string> rendererNames, string rendererName)
        {
            if (rendererNames == null)
            {
                return new RendererLookup(RendererLookup.NotFound, 0, 0);
            }

            if (string.IsNullOrEmpty(rendererName))
            {
                return new RendererLookup(RendererLookup.NotFound, 0, rendererNames.Count);
            }

            int first = RendererLookup.NotFound;
            int matches = 0;
            for (int i = 0; i < rendererNames.Count; i++)
            {
                if (string.Equals(rendererNames[i], rendererName, StringComparison.Ordinal))
                {
                    if (matches == 0)
                    {
                        first = i;
                    }

                    matches++;
                }
            }

            return new RendererLookup(first, matches, rendererNames.Count);
        }

        /// <summary>Busca el renderer por nombre en la lista de <paramref name="asset"/>.</summary>
        public static RendererLookup Find(UniversalRenderPipelineAsset asset, string rendererName)
        {
            return Find(RendererNames(asset), rendererName);
        }

        /// <summary>Busca el renderer por nombre en el asset de URP activo (el de la calidad actual).</summary>
        public static RendererLookup FindInActivePipeline(string rendererName)
        {
            return Find(GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset, rendererName);
        }

        /// <summary>
        /// Índice del renderer de efectos (<see cref="ProjectRenderingProfile.EffectsRendererName"/>) en el asset activo;
        /// <see cref="RendererLookup.NotFound"/> si no está o si está repetido.
        /// </summary>
        public static int ResolveEffectsRenderer()
        {
            return FindInActivePipeline(ProjectRenderingProfile.EffectsRendererName).IndexOr(RendererLookup.NotFound);
        }

        /// <summary>Índice del renderer <paramref name="rendererName"/> en el asset activo, o <paramref name="fallback"/>.</summary>
        public static int ResolveOrDefault(string rendererName, int fallback)
        {
            return FindInActivePipeline(rendererName).IndexOr(fallback);
        }

        /// <summary>
        /// Nombres de los renderers del asset, en orden (null para una entrada vacía). Lista vacía si no hay asset.
        /// URP 17 expone <c>rendererDataList</c>; URP 14 no, y ahí se lee el campo serializado por reflexión (sólo
        /// lectura, como hacía <c>CaptureRig</c> en Fase 1).
        /// </summary>
        public static string[] RendererNames(UniversalRenderPipelineAsset asset)
        {
            if (asset == null)
            {
                return Array.Empty<string>();
            }

#if UNITY_6000_0_OR_NEWER
            ReadOnlySpan<ScriptableRendererData> list = asset.rendererDataList;
            var names = new string[list.Length];
            for (int i = 0; i < list.Length; i++)
            {
                names[i] = list[i] != null ? list[i].name : null;
            }

            return names;
#else
            FieldInfo field = typeof(UniversalRenderPipelineAsset).GetField("m_RendererDataList", BindingFlags.Instance | BindingFlags.NonPublic);
            if (!(field?.GetValue(asset) is ScriptableRendererData[] list))
            {
                return Array.Empty<string>();
            }

            var names = new string[list.Length];
            for (int i = 0; i < list.Length; i++)
            {
                names[i] = list[i] != null ? list[i].name : null;
            }

            return names;
#endif
        }
    }
}
