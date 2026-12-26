// VFXFinal · WP-18 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace DaVinci.VFXFinal.Integration.SP.Checks
{
    /// <summary>
    /// Arma <c>Logs/vfx_checks/resultado.json</c> a partir del informe de <c>ChecksBugs065</c> (una línea por check:
    /// "#850a OK ..." o "#850a FALLO ... [errores de consola: N]") y de la lista pedida. Sin Unity.
    /// </summary>
    public static class VfxResultado
    {
        private static readonly Regex Linea = new Regex(@"^#(?<n>\d{3})(?<l>[a-z]?) (?<r>.*)$", RegexOptions.CultureInvariant);

        /// <summary>Lee las líneas del informe (las que no tienen la forma de un check se ignoran).</summary>
        public static List<VfxResultadoEntrada> LeerInforme(string informe)
        {
            var salida = new List<VfxResultadoEntrada>();
            if (string.IsNullOrEmpty(informe))
            {
                return salida;
            }

            foreach (string cruda in informe.Split('\n'))
            {
                Match m = Linea.Match(cruda.TrimEnd('\r'));
                if (!m.Success)
                {
                    continue;
                }

                string texto = m.Groups["r"].Value;
                salida.Add(new VfxResultadoEntrada
                {
                    Nombre = "Bug" + m.Groups["n"].Value + m.Groups["l"].Value,
                    Ok = texto.StartsWith("OK", StringComparison.Ordinal) && texto.IndexOf("[errores de consola:", StringComparison.Ordinal) < 0,
                    Texto = texto,
                });
            }

            return salida;
        }

        /// <summary>
        /// Código de salida del arrancador: 0 todos OK; 1 alguno falló o faltó; 2 corrida cortada (tiempo agotado o error
        /// del arnés). Los rechazos previos (3 y 4) los decide el arrancador antes de correr.
        /// </summary>
        public static int Codigo(List<string> pedidos, List<VfxResultadoEntrada> entradas, bool cortada)
        {
            if (cortada)
            {
                return 2;
            }

            var restantes = new List<string>(pedidos);
            foreach (VfxResultadoEntrada e in entradas)
            {
                if (!e.Ok)
                {
                    return 1;
                }

                restantes.Remove(e.Nombre);
            }

            return restantes.Count == 0 ? 0 : 1;
        }

        public static string Json(string proyecto, DateTime inicioUtc, DateTime finUtc, List<string> pedidos, List<VfxResultadoEntrada> entradas,
            int codigo, string motivo, Func<string, bool> hayEvidencia, IList<KeyValuePair<string, string>> comparaciones)
        {
            var sb = new StringBuilder(2048);
            sb.Append("{\n");
            sb.Append("  \"proyecto\": ").Append(VfxMiniJson.Quote(proyecto)).Append(",\n");
            sb.Append("  \"inicioUtc\": ").Append(VfxMiniJson.Quote(inicioUtc.ToString("o", CultureInfo.InvariantCulture))).Append(",\n");
            sb.Append("  \"finUtc\": ").Append(VfxMiniJson.Quote(finUtc.ToString("o", CultureInfo.InvariantCulture))).Append(",\n");
            sb.Append("  \"codigo\": ").Append(codigo.ToString(CultureInfo.InvariantCulture)).Append(",\n");
            sb.Append("  \"ok\": ").Append(codigo == 0 ? "true" : "false").Append(",\n");
            sb.Append("  \"motivo\": ").Append(VfxMiniJson.Quote(motivo ?? string.Empty)).Append(",\n");
            sb.Append("  \"pedidos\": [");
            for (int i = 0; i < pedidos.Count; i++)
            {
                sb.Append(i == 0 ? string.Empty : ", ").Append(VfxMiniJson.Quote(pedidos[i]));
            }

            sb.Append("],\n  \"checks\": [");
            for (int i = 0; i < entradas.Count; i++)
            {
                VfxResultadoEntrada e = entradas[i];
                string evidencia = hayEvidencia != null && hayEvidencia(e.Nombre) ? "Logs/vfx_checks/" + e.Nombre + ".json" : null;   // G2b: Logs/, ver VfxEscena
                sb.Append(i == 0 ? "\n" : ",\n").Append("    {\"nombre\": ").Append(VfxMiniJson.Quote(e.Nombre))
                    .Append(", \"ok\": ").Append(e.Ok ? "true" : "false")
                    .Append(", \"evidencia\": ").Append(VfxMiniJson.Quote(evidencia))
                    .Append(", \"linea\": ").Append(VfxMiniJson.Quote(e.Texto)).Append('}');
            }

            sb.Append(entradas.Count > 0 ? "\n  ],\n" : "],\n");
            var faltan = new List<string>(pedidos);
            foreach (VfxResultadoEntrada e in entradas)
            {
                faltan.Remove(e.Nombre);
            }

            sb.Append("  \"sinResultado\": [");
            for (int i = 0; i < faltan.Count; i++)
            {
                sb.Append(i == 0 ? string.Empty : ", ").Append(VfxMiniJson.Quote(faltan[i]));
            }

            sb.Append("],\n  \"comparaciones\": {");
            if (comparaciones != null)
            {
                for (int i = 0; i < comparaciones.Count; i++)
                {
                    sb.Append(i == 0 ? string.Empty : ", ").Append(VfxMiniJson.Quote(comparaciones[i].Key)).Append(": ")
                        .Append(VfxMiniJson.Quote(comparaciones[i].Value));
                }
            }

            sb.Append("}\n}\n");
            return sb.ToString();
        }
    }
}
