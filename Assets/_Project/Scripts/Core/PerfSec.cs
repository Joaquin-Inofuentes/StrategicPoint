using System.Diagnostics;

namespace SP.Core
{
    // 2026-12-15 (pedido "picos de ms con muchos cohetes"): cronometros por SECCION que funcionan tambien en la build (no solo en el Editor).
    // Cada seccion acumula los milisegundos de CADA frame; el banco (BancoDeRafagas) los lee al final del frame y atribuye cada pico a una causa.
    // Sin banco activo cuestan una comparacion por llamada (T() devuelve 0 y F() sale en seguida). Las secciones son INCLUSIVAS (una contiene a otras).
    //   long t = PerfSec.T();  ...trabajo...  PerfSec.F(S_Algo, t);      con   static readonly int S_Algo = PerfSec.Id("Grupo.Algo");
    public static class PerfSec
    {
        public const int Max = 64;
        public static volatile bool Activo;
        static readonly string[] nombres = new string[Max];
        static readonly long[] ticks = new long[Max];
        static readonly int[] veces = new int[Max];
        static int cuenta;
        static readonly double aMs = 1000.0 / Stopwatch.Frequency;

        public static int Id(string nombre)
        {
            lock (nombres)
            {
                for (int i = 0; i < cuenta; i++) if (nombres[i] == nombre) return i;
                if (cuenta >= Max) return Max - 1;
                nombres[cuenta] = nombre;
                return cuenta++;
            }
        }

        public static int Cantidad => cuenta;
        public static string Nombre(int i) => nombres[i];

        public static long T() => Activo ? Stopwatch.GetTimestamp() : 0L;
        public static void F(int id, long t0) { if (t0 == 0L) return; ticks[id] += Stopwatch.GetTimestamp() - t0; veces[id]++; }

        // Copia lo acumulado en este frame (ms y cantidad de llamadas) y lo pone a cero.
        public static void SacarFrame(float[] ms, int[] n)
        {
            for (int i = 0; i < cuenta; i++)
            {
                if (ms != null) ms[i] = (float)(ticks[i] * aMs);
                if (n != null) n[i] = veces[i];
                ticks[i] = 0; veces[i] = 0;
            }
        }

        public static void Limpiar() { for (int i = 0; i < Max; i++) { ticks[i] = 0; veces[i] = 0; } }
    }
}
