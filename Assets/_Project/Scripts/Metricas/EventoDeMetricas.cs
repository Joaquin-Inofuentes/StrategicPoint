using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SP.Metricas
{
    // Un evento ya armado por el controlador: nombre de catalogo y parametros con el tipo exacto del catalogo
    // (string, long, double o bool). Es lo unico que ve un proveedor: no sabe nada del juego.
    public sealed class EventoDeMetricas
    {
        public readonly string Nombre;
        public readonly DateTime Momento;   // UTC
        readonly List<KeyValuePair<string, object>> datos = new List<KeyValuePair<string, object>>(20);

        public EventoDeMetricas(string nombre, DateTime momentoUtc) { Nombre = nombre; Momento = momentoUtc; }

        public IReadOnlyList<KeyValuePair<string, object>> Datos => datos;

        public void Poner(string clave, object valor)
        {
            for (int i = 0; i < datos.Count; i++)
                if (datos[i].Key == clave) { datos[i] = new KeyValuePair<string, object>(clave, valor); return; }
            datos.Add(new KeyValuePair<string, object>(clave, valor));
        }

        public bool Tomar(string clave, out object valor)
        {
            for (int i = 0; i < datos.Count; i++) if (datos[i].Key == clave) { valor = datos[i].Value; return true; }
            valor = null;
            return false;
        }

        public object this[string clave] => Tomar(clave, out var v) ? v : null;

        // Una linea JSON: {"evento":"partida_fin","momento":"2026-12-31T06:00:00Z","datos":{...}}
        public string AJson()
        {
            var sb = new StringBuilder(256);
            sb.Append("{\"evento\":"); Texto(sb, Nombre);
            sb.Append(",\"momento\":\"").Append(Momento.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture)).Append("\",\"datos\":{");
            for (int i = 0; i < datos.Count; i++)
            {
                if (i > 0) sb.Append(',');
                Texto(sb, datos[i].Key); sb.Append(':');
                switch (datos[i].Value)
                {
                    case string s: Texto(sb, s); break;
                    case bool b: sb.Append(b ? "true" : "false"); break;
                    case long l: sb.Append(l.ToString(CultureInfo.InvariantCulture)); break;
                    case double d: sb.Append(d.ToString("0.###", CultureInfo.InvariantCulture)); break;
                    default: sb.Append("null"); break;
                }
            }
            return sb.Append("}}").ToString();
        }

        static void Texto(StringBuilder sb, string s)
        {
            sb.Append('"');
            foreach (char c in s ?? "")
            {
                if (c == '"' || c == '\\') sb.Append('\\').Append(c);
                else if (c < ' ') sb.Append(' ');
                else sb.Append(c);
            }
            sb.Append('"');
        }
    }
}
