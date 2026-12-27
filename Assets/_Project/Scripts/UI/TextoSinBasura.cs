using System.Collections.Generic;
using System.Text;
using UnityEngine.UI;

namespace SP.UI
{
    // HUDs que se refrescan cada cuadro sin pedir memoria: se arma en un StringBuilder que se reusa, con los numeros
    // escritos digito a digito, y la cadena solo se crea cuando lo que hay en pantalla cambia.
    public static class TextoSinBasura
    {
        static readonly Dictionary<string, string> mayusculas = new Dictionary<string, string>();

        public static void Poner(Text texto, StringBuilder sb)
        {
            string actual = texto.text;
            if (actual.Length == sb.Length)
            {
                int i = 0;
                while (i < actual.Length && actual[i] == sb[i]) i++;
                if (i == actual.Length) return;
            }
            texto.text = sb.ToString();
        }

        // Entero sin pasar por ToString; "cifras" rellena con ceros a la izquierda.
        public static StringBuilder Num(this StringBuilder sb, int valor, int cifras = 1)
        {
            long v = valor;
            if (v < 0) { sb.Append('-'); v = -v; }
            long tope = 1; int n = 1;
            while (tope * 10 <= v) { tope *= 10; n++; }
            for (; n < cifras; n++) sb.Append('0');
            for (; tope > 0; tope /= 10) sb.Append((char)('0' + v / tope % 10));
            return sb;
        }

        public static string Mayus(string s)
        {
            if (!mayusculas.TryGetValue(s, out var m)) mayusculas[s] = m = s.ToUpperInvariant();
            return m;
        }
    }
}
