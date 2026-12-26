// VFXFinal · WP-18 · contrato v2-SP
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Integration.SP.Checks
{
    /// <summary>
    /// Evidencia de un check en JSON (<c>Logs/vfx_checks/&lt;check&gt;.json</c>, anexo F SP, 4.3 punto 4): modo, criterios,
    /// conteos por efecto y por tramo con primer y último segundo, cues y mensajes de dominio por tipo, medidas y
    /// capturas. Sin Unity: lo arma con lo que recibe.
    /// </summary>
    public static class VfxInformeJson
    {
        public static string Armar(string check, string integracion, string efectos, double segundos, List<VfxCriterio> criterios,
            CueRecorder r, IList<KeyValuePair<string, double>> medidas, IList<string> capturas)
        {
            var sb = new StringBuilder(4096);
            sb.Append("{\n");
            Campo(sb, "check", check).Append(",\n");
            Campo(sb, "ok", VfxEvaluacion.TodoOk(criterios)).Append(",\n");
            sb.Append("  \"modo\": {\"integracion\": ").Append(VfxMiniJson.Quote(Vacio(integracion, "normal")))
                .Append(", \"efectos\": ").Append(VfxMiniJson.Quote(Vacio(efectos, "ajustes del jugador"))).Append("},\n");
            sb.Append("  \"segundos\": ").Append(Num(segundos)).Append(",\n");

            sb.Append("  \"criterios\": [");
            for (int i = 0; i < criterios.Count; i++)
            {
                VfxCriterio c = criterios[i];
                sb.Append(i == 0 ? "\n" : ",\n").Append("    {\"id\": ").Append(VfxMiniJson.Quote(c.Id))
                    .Append(", \"ok\": ").Append(c.Ok ? "true" : "false")
                    .Append(", \"informativo\": ").Append(c.Informativo ? "true" : "false")
                    .Append(", \"detalle\": ").Append(VfxMiniJson.Quote(c.Detalle)).Append('}');
            }

            sb.Append(criterios.Count > 0 ? "\n  ],\n" : "],\n");

            sb.Append("  \"compuerta\": {\"vista\": ").Append(r.CompuertaVista ? "true" : "false")
                .Append(", \"pasaron\": ").Append(r.TotalPasaron.ToString(CultureInfo.InvariantCulture))
                .Append(", \"bloqueadas\": ").Append(r.TotalBloqueadas.ToString(CultureInfo.InvariantCulture))
                .Append(", \"reinicios\": ").Append(r.TotalReinicios.ToString(CultureInfo.InvariantCulture))
                .Append(", \"codigosDesconocidos\": ").Append(r.CodigosDesconocidos.ToString(CultureInfo.InvariantCulture))
                .Append(", \"tiposDesbordados\": ").Append(r.TiposDesbordados.ToString(CultureInfo.InvariantCulture))
                .Append("},\n");

            sb.Append("  \"efectos\": [");
            bool primero = true;
            for (int i = 0; i < EffectRoster.Count; i++)
            {
                EffectRosterEntry e = EffectRoster.At(i);
                if (r.Pasaron(e.Number) == 0 && r.Bloqueadas(e.Number) == 0)
                {
                    continue;
                }

                sb.Append(primero ? "\n" : ",\n").Append("    {\"numero\": ").Append(e.Number.ToString(CultureInfo.InvariantCulture))
                    .Append(", \"codigo\": ").Append(VfxMiniJson.Quote(e.Code)).Append(", \"tramos\": {");
                primero = false;
                bool primerTramo = true;
                for (int t = 0; t < CueRecorder.Tramos; t++)
                {
                    var tramo = (VfxTramo)t;
                    int pasaron = r.Pasaron(e.Number, tramo);
                    int bloqueadas = r.Bloqueadas(e.Number, tramo);
                    if (pasaron == 0 && bloqueadas == 0)
                    {
                        continue;
                    }

                    sb.Append(primerTramo ? string.Empty : ", ").Append(VfxMiniJson.Quote(tramo.ToString()))
                        .Append(": {\"pasaron\": ").Append(pasaron.ToString(CultureInfo.InvariantCulture))
                        .Append(", \"bloqueadas\": ").Append(bloqueadas.ToString(CultureInfo.InvariantCulture))
                        .Append(", \"primero\": ").Append(Num(r.Primero(e.Number, tramo)))
                        .Append(", \"ultimo\": ").Append(Num(r.Ultimo(e.Number, tramo))).Append('}');
                    primerTramo = false;
                }

                sb.Append("}}");
            }

            sb.Append(primero ? "],\n" : "\n  ],\n");
            Conteo(sb, "cuesPorTipo", r.ConteoDeCues()).Append(",\n");
            Conteo(sb, "dominioPorTipo", r.ConteoDeDominio()).Append(",\n");

            sb.Append("  \"medidas\": {");
            if (medidas != null)
            {
                for (int i = 0; i < medidas.Count; i++)
                {
                    sb.Append(i == 0 ? string.Empty : ", ").Append(VfxMiniJson.Quote(medidas[i].Key)).Append(": ").Append(Num(medidas[i].Value));
                }
            }

            sb.Append("},\n");
            sb.Append("  \"capturas\": [");
            if (capturas != null)
            {
                for (int i = 0; i < capturas.Count; i++)
                {
                    sb.Append(i == 0 ? string.Empty : ", ").Append(VfxMiniJson.Quote(capturas[i]));
                }
            }

            sb.Append("]\n}\n");
            return sb.ToString();
        }

        private static StringBuilder Campo(StringBuilder sb, string nombre, string valor) =>
            sb.Append("  ").Append(VfxMiniJson.Quote(nombre)).Append(": ").Append(VfxMiniJson.Quote(valor));

        private static StringBuilder Campo(StringBuilder sb, string nombre, bool valor) =>
            sb.Append("  ").Append(VfxMiniJson.Quote(nombre)).Append(": ").Append(valor ? "true" : "false");

        private static StringBuilder Conteo(StringBuilder sb, string nombre, List<KeyValuePair<string, int>> conteo)
        {
            sb.Append("  ").Append(VfxMiniJson.Quote(nombre)).Append(": {");
            for (int i = 0; i < conteo.Count; i++)
            {
                sb.Append(i == 0 ? string.Empty : ", ").Append(VfxMiniJson.Quote(conteo[i].Key)).Append(": ")
                    .Append(conteo[i].Value.ToString(CultureInfo.InvariantCulture));
            }

            return sb.Append('}');
        }

        private static string Num(double v)
        {
            if (double.IsNaN(v) || double.IsInfinity(v))
            {
                return "null";
            }

            return v.ToString("0.###", CultureInfo.InvariantCulture);
        }

        private static string Vacio(string s, string siVacio) => string.IsNullOrEmpty(s) ? siVacio : s;
    }
}
