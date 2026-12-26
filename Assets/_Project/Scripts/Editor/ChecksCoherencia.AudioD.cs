using System.Collections.Generic;
using UnityEngine;
using SP.Presentation;

namespace SP.EditorTools
{
    // Comprobaciones del paquete P5.10 (audio lote D).
    public static partial class ChecksCoherencia
    {
        // COH-AUD-D: cada SfxKind del lote D devuelve un clip > 0,1 s, pico <= 0,95 y sin componente continua.
        [Coherencia("COH-AUD-D")]
        public static List<string> AudioLoteD()
        {
            var fallas = new List<string>();
            var largos = new HashSet<int>();
            for (var kind = SfxKind.BanderaCapturada; kind <= SfxKind.VictoriaDominio; kind++)
            {
                var clip = SfxSinteticoDeCampo.Generar(kind);
                if (clip == null || GenericSfx.Get(kind) == null) { fallas.Add(kind + ": sin clip"); continue; }
                if (clip.length <= 0.1f) fallas.Add($"{kind}: dura {clip.length:F3} s");
                largos.Add(clip.samples);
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
            }
            if (largos.Count < 5) fallas.Add("quedan avisos sin generador propio");
            return fallas;
        }
    }
}
