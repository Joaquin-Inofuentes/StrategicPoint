// VFXFinal · WP-P4 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Editor.Pipeline;
using DaVinci.VFXFinal.Rendering;
using UnityEditor;

namespace DaVinci.VFXFinal.Editor.Rendering
{
    /// <summary>
    /// Herramienta de editor para el toque T-3 sin correr todo el pipeline: genera <c>VFXFinal_Renderer</c> y lo agrega
    /// al final de la lista de cada asset de URP del perfil detectado (en la copia de StrategicPoint: <c>PC_RPAsset</c> y
    /// <c>Mobile_RPAsset</c>). Es lo mismo que hace el paso "07 Renderer y asset de URP" de <c>GenerateAll</c>.
    /// <para>Batch (sólo el Integrador, sólo sobre la copia):
    /// <c>-batchmode -quit -executeMethod DaVinci.VFXFinal.Editor.Rendering.UrpAssetPatcherEntry.ApplyBatch</c>.
    /// Sale con 0 si quedó bien y con 1 si algo falló (el motivo va al log con el prefijo <c>[VFXFinal]</c>).</para>
    /// <para>Para sólo mirar, sin escribir: <c>ReportBatch</c>.</para>
    /// </summary>
    public static class UrpAssetPatcherEntry
    {
        public const string MenuApply = "VFXFinal/Render/Agregar renderer de efectos a los assets de URP";
        public const string MenuReport = "VFXFinal/Render/Informar índice del renderer de efectos";

        [MenuItem(MenuApply)]
        public static void ApplyFromMenu()
        {
            Run(new PipelineLog());
        }

        [MenuItem(MenuReport)]
        public static void ReportFromMenu()
        {
            Report(new PipelineLog());
        }

        public static void ApplyBatch()
        {
            var log = new PipelineLog();
            bool ok = Run(log);
            Report(log);
            EditorApplication.Exit(ok ? 0 : 1);
        }

        public static void ReportBatch()
        {
            var log = new PipelineLog();
            bool ok = Report(log);
            EditorApplication.Exit(ok ? 0 : 1);
        }

        private static bool Run(PipelineLog log)
        {
            try
            {
                RendererDataBuilder.Build(log);
                UrpAssetPatcher.Apply(log);
                AssetDatabase.SaveAssets();
                return log.Errors.Count == 0;
            }
            catch (Exception exception)
            {
                log.Error("UrpAssetPatcherEntry: " + exception.Message);
                return false;
            }
        }

        private static bool Report(PipelineLog log)
        {
            ProjectRenderingProfile profile = UrpAssetPatcher.DetectProfile();
            bool ok = profile != null;
            foreach (string line in UrpAssetPatcher.Describe(profile, ProjectRenderingProfile.EffectsRendererName))
            {
                log.Info("Renderer de efectos: " + line);
                ok &= line.IndexOf("NO resuelto", StringComparison.Ordinal) < 0;
            }

            log.Info("Renderer de efectos en el asset activo: índice " + RendererIndexResolver.ResolveEffectsRenderer() + " (resuelto por nombre).");
            return ok;
        }
    }
}
