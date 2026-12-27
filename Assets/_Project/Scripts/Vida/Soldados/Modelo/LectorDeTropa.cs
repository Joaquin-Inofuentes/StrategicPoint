using System;
using System.Collections.Generic;
using System.Globalization;

namespace SP.Vida.Tropa
{
    // Lee las fichas de una familia. Una fila por tipo, campos separados por '|'; lineas vacias o con '#' se ignoran:
    // id|codigo|nombre|indicativo|semilla|arma+distancia+tactica+habilidad+debilidad|m0,...,m7 (multiplicadores del cuerpo base)|clip|vida|alcance|aviso|RRGGBB|malla|rasgo|contra|etiqueta,etiqueta
    public static class LectorDeTropa
    {
        public const int Campos = 16;

        public static List<FichaDeSoldado> Leer(string familia, string texto, List<string> errores = null)
        {
            var salida = new List<FichaDeSoldado>();
            if (texto == null) return salida;
            int n = 0;
            foreach (var cruda in texto.Split('\n'))
            {
                n++;
                var linea = cruda.Trim().TrimStart('\uFEFF');
                if (linea.Length == 0 || linea[0] == '#') continue;
                try { salida.Add(LeerFila(familia, linea)); }
                catch (Exception e) { errores?.Add(familia + " linea " + n + ": " + e.Message); }
            }
            return salida;
        }

        static FichaDeSoldado LeerFila(string familia, string linea)
        {
            var c = linea.Split('|');
            if (c.Length != Campos) throw new FormatException("se esperaban " + Campos + " campos y hay " + c.Length);
            for (int i = 0; i < c.Length; i++) c[i] = c[i].Trim();
            var casillas = c[5].Split('+');
            if (casillas.Length != 5) throw new FormatException("la firma necesita 5 casillas");
            var partes = c[6].Split(',');
            if (partes.Length != FichaDeSoldado.CantidadDeProporciones) throw new FormatException("se esperaban 8 proporciones");
            var prop = new float[partes.Length];
            for (int i = 0; i < prop.Length; i++) prop[i] = Num(partes[i]) * CuerpoBase.Valor(i);   // multiplicadores sobre el cuerpo base
            return new FichaDeSoldado(c[0], c[1], c[2], c[3], familia, int.Parse(c[4], CultureInfo.InvariantCulture), casillas, prop, c[7],
                int.Parse(c[8], CultureInfo.InvariantCulture), Num(c[9]), Num(c[10]), uint.Parse(c[11], NumberStyles.HexNumber), c[12], c[13], c[14],
                c[15].Length == 0 ? new string[0] : c[15].Split(','));
        }

        static float Num(string s) => float.Parse(s, NumberStyles.Float, CultureInfo.InvariantCulture);
    }
}
