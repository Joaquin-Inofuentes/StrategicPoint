using System;
using System.Globalization;

namespace SP.Mil.Piezas.Modelo
{
    // Vector de comportamiento de una pieza (plan, seccion 3): dos piezas se confunden solo si la forma se confunde Y menos de 2 casillas difieren.
    public static class Comportamiento
    {
        public static string[] Vector(FichaDePieza f)
        {
            switch (f.Clase)
            {
                case ClaseDePieza.Arma:
                {
                    var a = DatosDeArma.Desde(f);
                    return new[] { N(a.Cadencia), N(a.Perdigones), N(a.Alcance), N(a.Radio), N(a.Gravedad), a.Modo };
                }
                case ClaseDePieza.Vehiculo:
                {
                    var v = DatosDeVehiculo.Desde(f);
                    return new[] { N(v.Asientos), N(v.VelMax), N(v.Giro), v.Armas, v.Traccion };
                }
                default:
                {
                    var i = DatosDeInteraccion.Desde(f);
                    if (!f.Tiene("dano")) return new[] { i.Accion, N(i.Estados), i.Efecto };
                    var t = DatosDeArma.Desde(f);   // emplazamientos armados: tambien cuenta como disparan
                    return new[] { i.Accion, N(i.Estados), i.Efecto, N(t.Cadencia), N(t.Alcance), N(t.Radio), t.Modo };
                }
            }
        }

        static string N(float x) => x.ToString("0.###", CultureInfo.InvariantCulture);

        public static int Diferencias(string[] a, string[] b)
        {
            int n = 0, largo = Math.Max(a.Length, b.Length);
            for (int i = 0; i < largo; i++)
            {
                if (i >= a.Length || i >= b.Length) { n++; continue; }
                if (a[i] == b[i]) continue;
                if (float.TryParse(a[i], NumberStyles.Float, CultureInfo.InvariantCulture, out var x) && float.TryParse(b[i], NumberStyles.Float, CultureInfo.InvariantCulture, out var y))
                {
                    if (Math.Abs(x - y) > 0.25f * Math.Max(Math.Abs(x), Math.Abs(y))) n++;
                }
                else n++;
            }
            return n;
        }
    }
}
