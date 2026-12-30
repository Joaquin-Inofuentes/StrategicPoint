using System.Collections.Generic;
using UnityEngine;
using SP.Presentation;

namespace SP.EditorTools
{
    // Comprobaciones del paquete P2.17 (audio lote A).
    public static partial class ChecksCoherencia
    {
        // COH-AUD-A: cada SfxKind del lote A devuelve un clip > 0,1 s, pico <= 0,95 y sin componente continua; los lazos cierran.
        [Coherencia("COH-AUD-A")]
        public static List<string> AudioLoteA()
        {
            var fallas = new List<string>();
            for (var kind = SfxKind.OrugaBarro; kind <= SfxKind.ChispasDeRoce; kind++)
            {
                var clip = SfxSinteticoDeCampo.Generar(kind);
                if (clip == null || GenericSfx.Get(kind) == null) { fallas.Add(kind + ": sin clip"); continue; }
                if (clip.length <= 0.1f) fallas.Add($"{kind}: dura {clip.length:F3} s");
                var d = new float[clip.samples * clip.channels];
                clip.GetData(d, 0);
                float pico = 0f;
                double suma = 0;
                foreach (var v in d)
                {
                    if (float.IsNaN(v) || float.IsInfinity(v)) { fallas.Add(kind + ": muestras no finitas"); break; }
                    pico = Mathf.Max(pico, Mathf.Abs(v));
                    suma += v;
                }
                if (pico > 0.95f || pico < 0.2f) fallas.Add($"{kind}: pico {pico:F3}");
                double media = suma / d.Length;
                if (System.Math.Abs(media) > 0.005) fallas.Add($"{kind}: componente continua {media:F4}");
                bool lazo = kind == SfxKind.OrugaBarro || kind == SfxKind.OrugaAsfalto || kind == SfxKind.RotorCercano;
                float salto = Mathf.Abs(d[0] - d[d.Length - 1]);
                if (lazo && salto > 0.25f) fallas.Add($"{kind}: salto en la costura del lazo {salto:F3}");
            }
            return fallas;
        }
    }
}
