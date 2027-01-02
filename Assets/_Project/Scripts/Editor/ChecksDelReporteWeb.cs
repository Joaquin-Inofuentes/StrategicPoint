using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace SP.EditorTools
{
    // Apretar U y confirmar colgaba la version web: HttpClient no existe en el navegador.
    public static class ChecksDelReporteWeb
    {
        [Coherencia("WEB-REPORTE-SINCOLGAR ningun codigo del juego llega a HttpClient en la version web y el reporte sale por el navegador")]
        static List<string> ReporteSinColgar()
        {
            var f = new List<string>();
            string raiz = Application.dataPath + "/_Project/Scripts";
            foreach (var ruta in Directory.GetFiles(raiz, "*.cs", SearchOption.AllDirectories))
            {
                if (ruta.Replace('\\', '/').Contains("/Editor/")) continue;
                bool fueraDeWeb = false, enWeb = false;
                foreach (var linea in File.ReadAllLines(ruta))
                {
                    string l = linea.Trim();
                    if (l.StartsWith("#if")) { enWeb = l == "#if UNITY_WEBGL && !UNITY_EDITOR"; fueraDeWeb = l == "#if !UNITY_WEBGL || UNITY_EDITOR"; }
                    else if (l == "#else") fueraDeWeb = enWeb;
                    else if (l.StartsWith("#endif")) fueraDeWeb = enWeb = false;
                    else if (!fueraDeWeb && !l.StartsWith("//") && (l.Contains("HttpClient ") || l.Contains("new HttpClient") || l.Contains("using System.Net.Http")))
                        f.Add(Path.GetFileName(ruta) + ": " + l);
                }
            }
            if (!File.ReadAllText(raiz + "/Core/SubidaDeBug.cs").Contains("EnvioDeReporte.Enviar(")) f.Add("SubidaDeBug no usa EnvioDeReporte en web");
            if (!File.ReadAllText(raiz + "/Core/EnvioDeReporte.cs").Contains("text/plain")) f.Add("el envio web no es text/plain: el navegador pediria permiso antes y Apps Script no contesta");
            return f;
        }
    }
}
