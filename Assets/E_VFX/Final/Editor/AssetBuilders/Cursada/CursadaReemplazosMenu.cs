// VFXFinal · WP-28b · menú y entrada por línea de comandos de la herramienta de reemplazos de cursada.
// Único archivo del paquete que usa UnityEditor; la lógica está en CursadaReemplazos (sin Unity).
using System.IO;
using UnityEditor;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Cursada
{
    public static class CursadaReemplazosMenu
    {
        public const string Menu = "VFXFinal/Cursada/Generar reemplazos propios";

        [MenuItem(Menu)]
        public static void Generar()
        {
            ResultadoReemplazos r = Ejecutar();
            Debug.Log("VFXF Cursada reemplazos propios: escritos " + r.Escritos + ", errores " + r.Errores + ".");
        }

        /// <summary>-executeMethod DaVinci.VFXFinal.Editor.Cursada.CursadaReemplazosMenu.GenerarBatch ; sale con 1 si hubo errores.</summary>
        public static void GenerarBatch()
        {
            ResultadoReemplazos r = Ejecutar();
            Debug.Log("VFXF Cursada reemplazos propios: escritos " + r.Escritos + ", errores " + r.Errores + ".");
            EditorApplication.Exit(r.Errores == 0 ? 0 : 1);
        }

        private static ResultadoReemplazos Ejecutar()
        {
            string proyecto = Path.GetDirectoryName(Application.dataPath);
            string raiz = Path.Combine(proyecto, "Assets", "E_VFX", "Cursada");
            ResultadoReemplazos r = CursadaReemplazos.Aplicar(raiz, true, s => Debug.Log("VFXF Cursada: " + s));
            foreach (ResultadoReemplazo it in r.Items)
            {
                if (it.Estado == EstadoReemplazo.Escrito || it.Estado == EstadoReemplazo.OriginalReemplazado)
                {
                    AssetDatabase.ImportAsset(CursadaReemplazosCatalogo.RaizAssets + it.Ruta, ImportAssetOptions.ForceUpdate);
                }
                else if (it.Estado != EstadoReemplazo.SinCambios)
                {
                    Debug.LogError("VFXF Cursada: " + it.Ruta + " -> " + it.Estado + " " + it.Detalle);
                }
            }

            AssetDatabase.Refresh();
            return r;
        }
    }
}
