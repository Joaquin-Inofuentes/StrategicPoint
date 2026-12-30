using System;
using UnityEngine;

namespace SP.Mil.Piezas.Vista
{
    // Mascara + profundidad 64x64 de frente, perfil y planta, normalizadas a la dimension mayor (la escala no cuenta). Todo en CPU.
    public sealed class Descriptor
    {
        public const int Lado = 64;
        public const float IoUMaximo = 0.85f, ProfundidadMinima = 0.03f;
        public readonly float[][] Prof = { new float[Lado * Lado], new float[Lado * Lado], new float[Lado * Lado] };   // <0 = vacio
        public readonly int[] Cubiertos = new int[3];

        public static Descriptor De(PlanoDePieza p)
        {
            var d = new Descriptor();
            for (int k = 0; k < 3; k++) for (int i = 0; i < Lado * Lado; i++) d.Prof[k][i] = -1f;
            p.Limites(out var min, out var max);
            var t = max - min; float e = Mathf.Max(t.x, Mathf.Max(t.y, t.z)); if (e < 1e-5f) return d;
            var centro = (min + max) * 0.5f;
            foreach (var g in p.Grupos)
            {
                if (g.OcultoEnReposo) continue;
                foreach (var m in g.PorMaterial.Values)
                    for (int i = 0; i + 2 < m.T.Count; i += 3)
                    {
                        Vector3 a = (m.V[m.T[i]] - centro) / e, b = (m.V[m.T[i + 1]] - centro) / e, c = (m.V[m.T[i + 2]] - centro) / e;
                        d.Raster(0, a.x, a.y, a.z, b.x, b.y, b.z, c.x, c.y, c.z);   // frente
                        d.Raster(1, a.z, a.y, a.x, b.z, b.y, b.x, c.z, c.y, c.x);   // perfil
                        d.Raster(2, a.x, a.z, a.y, b.x, b.z, b.y, c.x, c.z, c.y);   // planta
                    }
            }
            for (int k = 0; k < 3; k++) for (int i = 0; i < Lado * Lado; i++) if (d.Prof[k][i] >= 0f) d.Cubiertos[k]++;
            return d;
        }

        void Raster(int k, float au, float av, float ad, float bu, float bv, float bd, float cu, float cv, float cd)
        {
            float s = Lado - 1;
            au = (au + 0.5f) * s; bu = (bu + 0.5f) * s; cu = (cu + 0.5f) * s; av = (av + 0.5f) * s; bv = (bv + 0.5f) * s; cv = (cv + 0.5f) * s;
            // puntos de los bordes (para no perder canos finos)
            Borde(k, au, av, ad, bu, bv, bd); Borde(k, bu, bv, bd, cu, cv, cd); Borde(k, cu, cv, cd, au, av, ad);
            float area = (bu - au) * (cv - av) - (bv - av) * (cu - au);
            if (Math.Abs(area) < 1e-6f) return;
            int u0 = Math.Max(0, (int)Math.Floor(Math.Min(au, Math.Min(bu, cu)))), u1 = Math.Min(Lado - 1, (int)Math.Ceiling(Math.Max(au, Math.Max(bu, cu))));
            int v0 = Math.Max(0, (int)Math.Floor(Math.Min(av, Math.Min(bv, cv)))), v1 = Math.Min(Lado - 1, (int)Math.Ceiling(Math.Max(av, Math.Max(bv, cv))));
            for (int y = v0; y <= v1; y++)
                for (int x = u0; x <= u1; x++)
                {
                    float w0 = ((bu - x) * (cv - y) - (bv - y) * (cu - x)) / area;
                    float w1 = ((cu - x) * (av - y) - (cv - y) * (au - x)) / area;
                    float w2 = 1f - w0 - w1;
                    if (w0 < 0f || w1 < 0f || w2 < 0f) continue;
                    Poner(k, y * Lado + x, w0 * ad + w1 * bd + w2 * cd);
                }
        }

        void Borde(int k, float au, float av, float ad, float bu, float bv, float bd)
        {
            int n = (int)Math.Ceiling(Math.Max(Math.Abs(bu - au), Math.Abs(bv - av))) + 1;
            for (int i = 0; i <= n; i++)
            {
                float t = i / (float)n;
                int x = (int)Math.Round(au + (bu - au) * t), y = (int)Math.Round(av + (bv - av) * t);
                if (x >= 0 && x < Lado && y >= 0 && y < Lado) Poner(k, y * Lado + x, ad + (bd - ad) * t);
            }
        }

        void Poner(int k, int i, float prof)
        {
            float v = Mathf.Clamp01(prof + 0.5f);
            if (Prof[k][i] < 0f || v < Prof[k][i]) Prof[k][i] = v;
        }

        // Verdadero si en las tres vistas las siluetas y la profundidad coinciden.
        public static bool SeConfunden(Descriptor a, Descriptor b)
        {
            for (int k = 0; k < 3; k++)
            {
                int menor = Math.Min(a.Cubiertos[k], b.Cubiertos[k]), mayor = Math.Max(a.Cubiertos[k], b.Cubiertos[k]);
                if (mayor > 0 && menor <= mayor * IoUMaximo) return false;
                int ambos = 0, alguno = 0; float dif = 0f;
                float[] pa = a.Prof[k], pb = b.Prof[k];
                for (int i = 0; i < pa.Length; i++)
                {
                    bool x = pa[i] >= 0f, y = pb[i] >= 0f;
                    if (x || y) alguno++;
                    if (x && y) { ambos++; dif += Math.Abs(pa[i] - pb[i]); }
                }
                if (alguno > 0 && ambos <= alguno * IoUMaximo) return false;
                if (ambos > 0 && dif / ambos >= ProfundidadMinima) return false;
            }
            return true;
        }
    }
}
