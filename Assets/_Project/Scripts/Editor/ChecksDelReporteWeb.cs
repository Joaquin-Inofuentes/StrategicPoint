using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace SP.EditorTools
{
    // Apretar U y confirmar colgaba la version web: HttpClient no existe en el navegador.
    public static class ChecksDelReporteWeb
    {
        [Coherencia("F8-REPORTE-COPIA el pedido de la tecla U sale tambien por el bus con texto, build y equipo, y su numero no se repite entre visitas web")]
        static List<string> CopiaPorElBus()
        {
            var f = new List<string>();
            var vistos = new List<SP.Mensajeria.ReporteDelJugador>();
            using (SP.Core.EventBus.Instance.Subscribe<SP.Mensajeria.ReporteDelJugador>(r => vistos.Add(r)))
            {
                var e = new SP.Core.EstadoDeSesion { escena = "SC_RTS", nota = "PRUEBA quiero que haya mas cuarteles", numero = 7 };
                var cols = SP.Core.ContextoDeBug.Columnas(e, 1);
                foreach (var k in new[] { "Bug_id", "Build", "Plataforma", "Equipo", "Resolucion", "Memoria_MB", "FPS_5s", "Estado", "Prioridad", "Clase", "Commit_fix" })
                    if (!cols.Exists(c => c.Key == k)) f.Add("a la planilla no viaja la columna " + k);
                SP.Core.FichaDeReporte.Publicar(e, cols);
            }
            if (vistos.Count == 0) f.Add("el reporte no salio por el bus");
            else if (vistos[0].Texto != "PRUEBA quiero que haya mas cuarteles" || vistos[0].Clase != "Pedido" || vistos[0].Escena != "SC_RTS") f.Add("el reporte salio con otros datos");
            string a = SP.Core.FichaDeReporte.Id(1, true, false);
            if (!a.StartsWith("WEB-") || a.Length < 16 || a.Contains(System.Environment.MachineName)) f.Add("el numero web no es unico por visita: " + a);
            string largo = new string('x', 96) + "fin";
            if (SP.Metricas.SuscriptorDeAnalytics.Parte(largo, 1) != "fin" || SP.Metricas.SuscriptorDeAnalytics.Parte(largo, 2) != "") f.Add("el texto largo no se parte bien");
            if (!File.ReadAllText(Application.dataPath + "/_Project/Scripts/Core/SesionLog.cs").Contains("FichaDeReporte.Publicar(")) f.Add("SesionLog no publica la copia");
            return f;
        }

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
