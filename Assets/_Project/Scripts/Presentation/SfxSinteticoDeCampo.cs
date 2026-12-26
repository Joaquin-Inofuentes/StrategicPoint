using UnityEngine;

namespace SP.Presentation
{
    // Generadores sinteticos y deterministas de los SfxKind de la Fase Coherencia (7.I). ESQUELETO: cada lote devuelve un
    // tono corto provisorio (sin recorte ni componente continua) para que nada quede mudo. P2.17 (A), P3.15 (B),
    // P4.11 (C) y P5.10 (D) reemplazan su metodo de lote.
    public static class SfxSinteticoDeCampo
    {
        const int SR = 44100;

        public static AudioClip Generar(SfxKind kind)
        {
            if (kind <= SfxKind.ChispasDeRoce) return LoteA(kind);
            if (kind <= SfxKind.BengalaSilbido) return LoteB(kind);
            if (kind <= SfxKind.AlarmaIndustrial) return LoteC(kind);
            return LoteD(kind);
        }

        // Lote A: vehiculos y combate.
        static AudioClip LoteA(SfxKind kind) => Provisorio(kind, 180f);

        // Lote B: enemigos nuevos, mortero, lanzallamas, rebotes, trueno y sirena.
        static AudioClip LoteB(SfxKind kind) => Provisorio(kind, 320f);

        // Lote C: ambientes de bioma, vapor, voladura y alarma.
        static AudioClip LoteC(SfxKind kind) => Provisorio(kind, 120f);

        // Lote D: avisos de Dominio.
        static AudioClip LoteD(SfxKind kind) => Provisorio(kind, 520f);

        static AudioClip Provisorio(SfxKind kind, float baseHz)
        {
            int n = SR / 5;
            float hz = baseHz + 7f * ((int)kind - (int)SfxKind.OrugaBarro);
            var datos = new float[n];
            for (int i = 0; i < n; i++)
            {
                float k = (float)i / n;
                datos[i] = Mathf.Sin(2f * Mathf.PI * hz * i / SR) * Mathf.Sin(Mathf.PI * k) * 0.25f;
            }
            var clip = AudioClip.Create(kind.ToString(), n, 1, SR, false);
            clip.SetData(datos, 0);
            return clip;
        }
    }
}
