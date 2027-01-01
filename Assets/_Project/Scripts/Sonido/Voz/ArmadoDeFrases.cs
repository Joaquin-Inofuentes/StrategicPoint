using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace SP.Sonido.Voz
{
    // Modelo (C# puro): de un texto a la lista de clips que lo dicen entero. 1) clip propio de la frase; 2) plantilla del texto
    // armado: sus trozos fijos, y cada hueco resuelto de nuevo (nombre, frase o numero); 3) numeros. Lo que no se puede decir
    // entero no se dice a medias: devuelve null.
    public sealed class ArmadoDeFrases
    {
        public const string Voces = "Audio/Voces/";

        readonly Func<string, bool> existe;
        readonly List<(Regex patron, string[] trozos, int peso)> plantillas = new List<(Regex, string[], int)>();

        // plantillas: una por linea, trozos fijos separados por tabulador (entre cada par hay un hueco).
        public ArmadoDeFrases(Func<string, bool> existe, string texto = null)
        {
            this.existe = existe;
            foreach (var cruda in (texto ?? "").Split('\n'))
            {
                var t = cruda.TrimEnd('\r').Split('\t');
                if (t.Length < 2) continue;
                var patron = "^" + string.Join("(.*?)", t.Select(x => Regex.Escape(SinTildes(x.Trim())).Replace("\\ ", "\\s*"))) + "$";
                plantillas.Add((new Regex(patron, RegexOptions.IgnoreCase), t, t.Sum(x => x.Count(char.IsLetterOrDigit))));
            }
            plantillas.Sort((a, b) => b.peso.CompareTo(a.peso));   // la plantilla mas especifica primero
        }

        public static string SinTildes(string t)
        {
            var c = t.ToCharArray();
            for (int i = 0; i < c.Length; i++)
            {
                int k = "áéíóúüÁÉÍÓÚÜ".IndexOf(c[i]);
                if (k >= 0) c[i] = "aeiouuAEIOUU"[k];
            }
            return new string(c);
        }

        // FNV-1a de 32 bits sobre letras y numeros en minuscula (igual que clave() del generador): la puntuacion no importa.
        public static string Clave(string texto)
        {
            uint h = 2166136261;
            var util = new StringBuilder();
            foreach (char c in SinTildes(texto.ToLowerInvariant())) if (char.IsLetterOrDigit(c)) util.Append(c);
            foreach (byte b in Encoding.UTF8.GetBytes(util.ToString())) h = (h ^ b) * 16777619;
            return "v_" + h.ToString("x8");
        }

        public static string Normalizar(string t)
        {
            t = Regex.Replace(t ?? "", "<[^>]+>", "");
            t = SP.UI.NombresVisibles.Limpiar(t).Replace('_', ' ');   // "SOLDADO_2_KES" se dice "Kes"
            return Regex.Replace(t, @"\s+", " ").Trim();
        }

        public List<string> Resolver(string texto)
        {
            var r = new List<string>();
            return Armar(SinTildes(Normalizar(texto)), r, 0) && r.Count > 0 ? r : null;
        }

        bool Armar(string t, List<string> r, int hondo)
        {
            t = t.Trim();
            if (!t.Any(char.IsLetterOrDigit)) return true;
            var ruta = Voces + Clave(t);
            if (existe(ruta)) { r.Add(ruta); return true; }
            if (hondo > 4) return false;
            if (Regex.IsMatch(t, @"^[\d\s/:\-+%().,·]+$")) return Numeros(t, r);
            int hasta = r.Count;
            foreach (var (patron, trozos, _) in plantillas)
            {
                var m = patron.Match(t);
                if (!m.Success) continue;
                bool bien = true;
                for (int i = 0; i < trozos.Length && bien; i++)
                {
                    bien = Armar(trozos[i], r, hondo + 1);
                    if (bien && i + 1 < trozos.Length) { var hueco = m.Groups[i + 1].Value; if (hueco.Trim() != t) bien = Armar(hueco, r, hondo + 1); else bien = false; }
                }
                if (bien) return true;
                r.RemoveRange(hasta, r.Count - hasta);
            }
            var dos = t.IndexOf(": ", StringComparison.Ordinal);
            if (dos > 0 && dos + 2 < t.Length)
            {
                if (Armar(t.Substring(0, dos), r, hondo + 1) && Armar(t.Substring(dos + 2), r, hondo + 1)) return true;
                r.RemoveRange(hasta, r.Count - hasta);
            }
            // varias oraciones o columnas pegadas con separadores
            var partes = Regex.Split(t, @"\s*(?:·|\||(?<=[.!?:])\s|\s-\s|\(|\))\s*").Where(x => x.Length > 0).ToArray();
            if (partes.Length > 1)
            {
                foreach (var p in partes) if (!Armar(p, r, hondo + 1)) { r.RemoveRange(hasta, r.Count - hasta); return false; }
                return true;
            }
            // nombre o numero pegado a una palabra: se parte en el primer numero
            var n = Regex.Match(t, @"\d+");
            if (n.Success && t.Length > n.Length)
            {
                if (Armar(t.Substring(0, n.Index), r, hondo + 1) && Numeros(n.Value, r) && Armar(t.Substring(n.Index + n.Length), r, hondo + 1)) return true;
                r.RemoveRange(hasta, r.Count - hasta);
            }
            return false;
        }

        bool Palabra(string p, List<string> r)
        {
            var ruta = Voces + Clave(p);
            if (!existe(ruta)) return false;
            r.Add(ruta);
            return true;
        }

        bool Numeros(string t, List<string> r)
        {
            foreach (Match m in Regex.Matches(t, @"\d+|/|:|%|-|\+"))
            {
                switch (m.Value)
                {
                    case "/": if (!Palabra("de", r)) return false; break;
                    case "-": if (!Palabra("a", r)) return false; break;
                    case "+": if (!Palabra("más", r)) return false; break;
                    case "%": if (!Palabra("por ciento", r)) return false; break;
                    case ":": break;
                    default:
                        foreach (var p in EnPartes(long.TryParse(m.Value, out var v) ? v : 0)) if (!Palabra(p, r)) return false;
                        break;
                }
            }
            return true;
        }

        // 0..999999 en piezas grabadas: 0..99 sueltos, "ciento", las centenas, "cien" y "mil".
        public static IEnumerable<string> EnPartes(long n)
        {
            n = Math.Max(0, Math.Min(999999, n));
            if (n >= 1000)
            {
                if (n / 1000 > 1) foreach (var p in EnPartes(n / 1000)) yield return p;
                yield return "mil";
                n %= 1000;
                if (n == 0) yield break;
            }
            if (n >= 100)
            {
                long c = n / 100, resto = n % 100;
                if (c == 1) yield return resto == 0 ? "cien" : "ciento";
                else yield return (c * 100).ToString();
                if (resto == 0) yield break;
                n = resto;
            }
            yield return n.ToString();
        }
    }
}
