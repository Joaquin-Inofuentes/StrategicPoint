// VFXFinal · WP-17 · contrato v2-SP
// Datos puros del dígito de siete segmentos (sin Unity): qué barras se prenden para cada cifra y dónde cae cada barra dentro
// de la celda 0..1. SGS_SieteSegmentos arma el grafo con estas mismas tablas y los tests las comprueban.
using System;

namespace DaVinci.VFXFinal.Editor.F2
{
    public static class F2SegmentTable
    {
        /// <summary>Barras en el orden clásico: a (arriba), b (arriba derecha), c (abajo derecha), d (abajo), e (abajo izquierda), f (arriba izquierda), g (medio).</summary>
        public const string SegmentNames = "abcdefg";

        /// <summary>Máscara de bits por cifra 0 a 9: bit 0 = a, bit 1 = b, ... bit 6 = g.</summary>
        public static readonly int[] DigitMasks =
        {
            0x3F, // 0: abcdef
            0x06, // 1: bc
            0x5B, // 2: abdeg
            0x4F, // 3: abcdg
            0x66, // 4: bcfg
            0x6D, // 5: acdfg
            0x7D, // 6: acdefg
            0x07, // 7: abc
            0x7F, // 8: todas
            0x6F, // 9: abcdfg
        };

        /// <summary>true si la barra <paramref name="segment"/> (0 = a ... 6 = g) está prendida en la cifra <paramref name="digit"/> (0 a 9).</summary>
        public static bool IsOn(int digit, int segment)
        {
            if (digit < 0 || digit > 9) throw new ArgumentOutOfRangeException(nameof(digit));
            if (segment < 0 || segment > 6) throw new ArgumentOutOfRangeException(nameof(segment));
            return (DigitMasks[digit] & (1 << segment)) != 0;
        }

        /// <summary>Las cifras que prenden una barra, de menor a mayor.</summary>
        public static int[] DigitsWithSegment(int segment)
        {
            var list = new System.Collections.Generic.List<int>();
            for (int d = 0; d <= 9; d++)
            {
                if (IsOn(d, segment)) list.Add(d);
            }

            return list.ToArray();
        }

        /// <summary>Una barra: centro y semiejes en coordenadas de celda (u hacia la derecha, v hacia arriba).</summary>
        public readonly struct Bar
        {
            public readonly double Cx;
            public readonly double Cy;
            public readonly double Hx;
            public readonly double Hy;

            public Bar(double cx, double cy, double hx, double hy)
            {
                Cx = cx;
                Cy = cy;
                Hx = hx;
                Hy = hy;
            }
        }

        public const double CellLeft = 0.2;
        public const double CellRight = 0.8;
        public const double CellBottom = 0.08;
        public const double CellTop = 0.92;
        public const double Gap = 0.012;

        /// <summary>
        /// Las siete barras para un grosor dado (las mismas cuentas que hace el subgrafo con nodos): las verticales y las
        /// horizontales quedan separadas por <see cref="Gap"/> y todo cae dentro de la celda.
        /// </summary>
        public static Bar[] Geometry(double thickness)
        {
            double hh = thickness * 0.5;
            double xl = CellLeft + hh;
            double xr = CellRight - hh;
            double yt = CellTop - hh;
            double yb = CellBottom + hh;
            const double ym = 0.5;
            double yu = (yt + ym) * 0.5;
            double yl = (yb + ym) * 0.5;
            double hv = ((yt - ym) * 0.5) - hh - Gap;
            double hz = ((xr - xl) * 0.5) - hh - Gap;
            return new[]
            {
                new Bar(0.5, yt, hz, hh), // a
                new Bar(xr, yu, hh, hv),  // b
                new Bar(xr, yl, hh, hv),  // c
                new Bar(0.5, yb, hz, hh), // d
                new Bar(xl, yl, hh, hv),  // e
                new Bar(xl, yu, hh, hv),  // f
                new Bar(0.5, ym, hz, hh), // g
            };
        }
    }
}
