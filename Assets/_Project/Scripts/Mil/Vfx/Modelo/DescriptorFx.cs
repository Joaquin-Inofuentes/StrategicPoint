using System;
using System.Collections.Generic;

// Descriptor de un efecto medido en CPU y regla de confusion. Umbrales congelados en F1: no se aflojan.
namespace SP.Mil.Fx.Modelo
{
    public struct MuestraFx
    {
        public float X, Y, Z, Peso;     // posicion relativa al punto de lanzamiento (dividida por la escala) y tamano x alfa
        public MuestraFx(float x, float y, float z, float peso) { X = x; Y = y; Z = z; Peso = peso; }
    }

    public sealed class InstanteFx
    {
        public readonly List<MuestraFx> Muestras = new List<MuestraFx>(512);
        public int Particulas, Figuras, Rayos, Luces;
    }

    public sealed class DescriptorFx
    {
        public const int Lado = 32, Instantes = 3, Semillas = 3;
        public const float Correlacion = 0.85f, Tolerancia = 0.2f;
        public static readonly float[] Momentos = { 0.1f, 0.4f, 0.8f };

        public string Id, FirmaDePasos;
        public readonly float[][] Histograma = new float[Instantes][];   // frente (x,y) seguido de planta (x,z), sin media y de norma 1
        public readonly bool[] Vacio = new bool[Instantes];
        public readonly float[,] Conteo = new float[Instantes, 4];
        public float Extension;

        // porSemilla[s][i]: instante i de la corrida con la semilla s. Se promedian: el azar no cuenta como diferencia.
        public static DescriptorFx De(string id, string firmaDePasos, IReadOnlyList<InstanteFx[]> porSemilla)
        {
            var d = new DescriptorFx { Id = id, FirmaDePasos = firmaDePasos };
            // La ventana es la extension propia del efecto (percentil 97): la escala no cuenta como diferencia.
            var radios = new List<float>();
            foreach (var corrida in porSemilla)
                foreach (var i in corrida)
                    foreach (var m in i.Muestras)
                        radios.Add(Math.Max(Math.Abs(m.X), Math.Max(Math.Abs(m.Y), Math.Abs(m.Z))));
            radios.Sort();
            float ext = radios.Count == 0 ? 1f : Math.Max(0.05f, radios[(int)((radios.Count - 1) * 0.97f)]);
            d.Extension = ext;
            for (int i = 0; i < Instantes; i++)
            {
                var h = new float[Lado * Lado * 2];
                foreach (var corrida in porSemilla)
                {
                    var ins = corrida[i];
                    foreach (var m in ins.Muestras)
                    {
                        if (!(m.Peso > 0f)) continue;
                        Sumar(h, 0, m.X / ext, m.Y / ext, m.Peso);
                        Sumar(h, Lado * Lado, m.X / ext, m.Z / ext, m.Peso);
                    }
                    d.Conteo[i, 0] += ins.Particulas / (float)porSemilla.Count;
                    d.Conteo[i, 1] += ins.Figuras / (float)porSemilla.Count;
                    d.Conteo[i, 2] += ins.Rayos / (float)porSemilla.Count;
                    d.Conteo[i, 3] += ins.Luces / (float)porSemilla.Count;
                }
                Desenfocar(h, 0);
                Desenfocar(h, Lado * Lado);
                double media = 0;
                foreach (var v in h) media += v;
                d.Vacio[i] = media <= 1e-6;
                media /= h.Length;
                double norma = 0;
                for (int k = 0; k < h.Length; k++) { h[k] -= (float)media; norma += h[k] * (double)h[k]; }
                norma = Math.Sqrt(norma);
                if (norma > 1e-9) for (int k = 0; k < h.Length; k++) h[k] = (float)(h[k] / norma);
                d.Histograma[i] = h;
            }
            return d;
        }

        static void Sumar(float[] h, int desde, float u, float v, float peso)
        {
            float x = (u * 0.5f + 0.5f) * (Lado - 1), y = (v * 0.5f + 0.5f) * (Lado - 1);
            x = x < 0f ? 0f : x > Lado - 1 ? Lado - 1 : x;
            y = y < 0f ? 0f : y > Lado - 1 ? Lado - 1 : y;
            int x0 = (int)x, y0 = (int)y, x1 = Math.Min(x0 + 1, Lado - 1), y1 = Math.Min(y0 + 1, Lado - 1);
            float fx = x - x0, fy = y - y0;
            h[desde + y0 * Lado + x0] += peso * (1f - fx) * (1f - fy);
            h[desde + y0 * Lado + x1] += peso * fx * (1f - fy);
            h[desde + y1 * Lado + x0] += peso * (1f - fx) * fy;
            h[desde + y1 * Lado + x1] += peso * fx * fy;
        }

        static void Desenfocar(float[] h, int desde)
        {
            var t = new float[Lado * Lado];
            for (int y = 0; y < Lado; y++)
                for (int x = 0; x < Lado; x++)
                    t[y * Lado + x] = 0.25f * (x > 0 ? h[desde + y * Lado + x - 1] : 0f) + 0.5f * h[desde + y * Lado + x] + 0.25f * (x < Lado - 1 ? h[desde + y * Lado + x + 1] : 0f);
            for (int y = 0; y < Lado; y++)
                for (int x = 0; x < Lado; x++)
                    h[desde + y * Lado + x] = 0.25f * (y > 0 ? t[(y - 1) * Lado + x] : 0f) + 0.5f * t[y * Lado + x] + 0.25f * (y < Lado - 1 ? t[(y + 1) * Lado + x] : 0f);
        }

        public float Parecido(DescriptorFx o, int i)
        {
            if (Vacio[i] || o.Vacio[i]) return Vacio[i] && o.Vacio[i] ? 1f : 0f;
            var a = Histograma[i];
            var b = o.Histograma[i];
            double s = 0;
            for (int k = 0; k < a.Length; k++) s += a[k] * (double)b[k];
            return (float)s;
        }

        // porForma: ignora los conteos (densidad). Es el numero estricto que se informa junto al del plan.
        public bool SeConfundeCon(DescriptorFx o, bool porForma = false)
        {
            if (FirmaDePasos == o.FirmaDePasos) return true;
            for (int i = 0; i < Instantes; i++)
            {
                for (int c = porForma ? 1 : 0; c < 4; c++)
                {
                    float a = Conteo[i, c], b = o.Conteo[i, c];
                    if (Math.Abs(a - b) > Tolerancia * Math.Max(a, b) + 0.01f) return false;
                }
                if (Parecido(o, i) <= Correlacion) return false;
            }
            return true;
        }

        // En orden de catalogo: el que se confunde con uno anterior que si cuenta es variante. Devuelve id -> con quien.
        public static Dictionary<string, string> Variantes(IReadOnlyList<DescriptorFx> en, bool porForma = false)
        {
            var v = new Dictionary<string, string>(StringComparer.Ordinal);
            var cuentan = new List<DescriptorFx>(en.Count);
            foreach (var d in en)
            {
                string con = null;
                foreach (var o in cuentan)
                    if (d.SeConfundeCon(o, porForma)) { con = o.Id; break; }
                if (con != null) v[d.Id] = con;
                else cuentan.Add(d);
            }
            return v;
        }
    }
}
