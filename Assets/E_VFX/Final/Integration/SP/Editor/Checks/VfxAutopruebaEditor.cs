// VFXFinal · WP-18 · contrato v2-SP
using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Checks
{
    /// <summary>
    /// <see cref="VfxAutoprueba"/> dentro del Editor, con el <c>uso_en_juego.json</c> real del proyecto. En batch:
    /// <code>-batchmode -quit -executeMethod DaVinci.VFXFinal.Integration.SP.Checks.VfxAutopruebaEditor.CorrerDesdeLineaDeComandos</code>
    /// escribe <c>Logs/vfx_checks/autoprueba.txt</c> y sale con 0 (todo OK) o 1. No entra en Play ni toca escenas.
    /// </summary>
    public static class VfxAutopruebaEditor
    {
        public static string Correr()
        {
            string uso = null;
            string ruta = Path.Combine(VfxEscena.Proyecto, UsoEnJuego.RutaRelativa.Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(ruta))
            {
                uso = File.ReadAllText(ruta);
            }

            VfxAutoprueba.Correr(out string informe, uso);
            return informe;
        }

        public static void CorrerDesdeLineaDeComandos()
        {
            int codigo = 1;
            try
            {
                bool ok = VfxAutoprueba.Correr(out string informe, LeerUso());
                Directory.CreateDirectory(VfxEscena.CarpetaDeEvidencia);
                File.WriteAllText(Path.Combine(VfxEscena.CarpetaDeEvidencia, "autoprueba.txt"), informe);
                Debug.Log("[VFXF checks] autoprueba\n" + informe);
                codigo = ok ? 0 : 1;
            }
            catch (Exception e)
            {
                Debug.LogError("[VFXF checks] la autoprueba lanzó: " + e);
            }

            if (Application.isBatchMode)
            {
                EditorApplication.Exit(codigo);
            }
        }

        private static string LeerUso()
        {
            string ruta = Path.Combine(VfxEscena.Proyecto, UsoEnJuego.RutaRelativa.Replace('/', Path.DirectorySeparatorChar));
            return File.Exists(ruta) ? File.ReadAllText(ruta) : null;
        }
    }
}
