using System.Collections.Generic;
using UnityEngine;
using SP.Efectos;
using SP.Presentation;

namespace SP.EditorTools
{
    // Comprobaciones del paquete P3.15 (audio lote B y conexion del lote A).
    public static partial class ChecksCoherencia
    {
        // COH-AUD-B: cada SfxKind del lote B devuelve un clip > 0,1 s, pico <= 0,95 y sin componente continua; los lazos
        // cierran. Ademas, los efectos CB no pasan de su cupo de voces.
        [Coherencia("COH-AUD-B")]
        public static List<string> AudioLoteB()
        {
            var fallas = new List<string>();
            for (var kind = SfxKind.DronZumbido; kind <= SfxKind.BengalaSilbido; kind++)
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
                bool lazo = kind == SfxKind.DronZumbido || kind == SfxKind.LanzallamasChorro || kind == SfxKind.MulaMotor;
                float salto = Mathf.Abs(d[0] - d[d.Length - 1]);
                if (lazo && salto > 0.25f) fallas.Add($"{kind}: salto en la costura del lazo {salto:F3}");
            }

            var voces = new VocesDeCampo();
            for (int i = 0; i < 20; i++)
            {
                float t = i * 0.31f;
                int v = voces.Libre(SfxKind.RotorCercano, true, t);
                if (v >= 0) voces.Ocupar(v, SfxKind.RotorCercano, true, t, 100f);
            }
            if (voces.Ocupadas(7f) != VocesDeCampo.MaximoDeLazos) fallas.Add($"voces: {voces.Ocupadas(7f)} lazos a la vez");
            for (int i = 0; i < 20; i++)
            {
                float t = 10f + i * 2.5f;
                int v = voces.Libre(SfxKind.MunicionEstalla, false, t);
                if (v >= 0) voces.Ocupar(v, SfxKind.MunicionEstalla, false, t, 100f);
            }
            if (voces.Ocupadas(60f) != VocesDeCampo.Maximo) fallas.Add($"voces: {voces.Ocupadas(60f)} ocupadas, tope {VocesDeCampo.Maximo}");
            if (voces.Libre(SfxKind.ChispasDeRoce, false, 60f) >= 0) fallas.Add("voces: concede una septima");
            return fallas;
        }
    }
}
