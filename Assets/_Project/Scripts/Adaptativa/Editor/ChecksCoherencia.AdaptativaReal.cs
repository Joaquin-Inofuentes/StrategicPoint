using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using SP.Adaptativa;

namespace SP.EditorTools
{
    // CONVERGE, CAMBIO y CALMA sobre partidas de olas de verdad (A06-04). Mismos criterios que las versiones sobre modelo (TOT-DDA-MODELO-*).
    public static partial class ChecksCoherencia
    {
        [Coherencia("TOT-DDA-CONVERGE")]
        static string DificultadAdaptativaConvergeEnOlas()
        {
            var fallas = "";
            var finales = new float[3];
            for (int k = 0; k < Habilidades.Length; k++)
            {
                var l = Diez(Habilidades[k], true);
                float peor = 0f;
                foreach (var p in l)
                {
                    // Ultimo tercio de la partida: el nivel ya no deberia andar de un lado a otro.
                    float desde = p.Segundos * 2f / 3f;
                    float antes = p.Niveles.Where(x => x.x < desde).Select(x => x.y).LastOrDefault(), min = antes, max = antes;
                    foreach (var x in p.Niveles.Where(x => x.x >= desde)) { min = Mathf.Min(min, x.y); max = Mathf.Max(max, x.y); }
                    peor = Mathf.Max(peor, max - min);
                }
                finales[k] = l.Average(x => x.NivelFinal);
                Debug.Log($"[Adaptativa] convergencia {Habilidades[k].Nombre}: nivel final medio {finales[k]:0.00}, mayor vaiven en el ultimo tercio {peor:0.00}");
                if (peor > 0.3f) fallas += $"{Habilidades[k].Nombre}: en el ultimo tercio se mueve {peor:0.00}; ";
            }
            if (finales[1] < finales[0] - 0.05f || finales[2] < finales[1] - 0.05f) fallas += $"a mas habilidad menos nivel ({finales[0]:0.00}, {finales[1]:0.00}, {finales[2]:0.00}); ";
            if (finales[0] > -0.2f) fallas += $"al jugador flojo no le baja ({finales[0]:0.00}); ";
            if (finales[2] < 0.5f) fallas += $"al jugador fuerte no le sube ({finales[2]:0.00}); ";
            return fallas;
        }

        [Coherencia("TOT-DDA-CAMBIO")]
        static string DificultadAdaptativaCambioEnOlas()
        {
            var p = JugarOlas(Habilidades[2], true, 100, Habilidades[0], 6);
            var despues = p.Niveles.SkipWhile(x => x.x >= 0f).Skip(1).ToList();
            float fuerte = p.NivelAlCambiar, fin = p.NivelFinal;
            Debug.Log($"[Adaptativa] cambio de jugador en la ola 6: nivel {fuerte:0.00} -> {fin:0.00} (olas {p.Superadas})");
            var fallas = "";
            if (fuerte < 0.4f || fin > -0.2f) fallas += $"no sigue el cambio: {fuerte:0.00} -> {fin:0.00}; ";
            if (despues.Count > 1 && despues[1].y < fuerte - 2f * ControladorAdaptativo.PasoMaximo - 1e-4f) fallas += $"salto brusco al cambiar: {fuerte:0.00} -> {despues[1].y:0.00}; ";
            return fallas;
        }

        [Coherencia("TOT-DDA-CALMA")]
        static string DificultadAdaptativaCalmaEnOlas()
        {
            var todas = new List<ResultadoDeBot>();
            foreach (var h in Habilidades) todas.AddRange(Diez(h, true));
            int enPelea = todas.Sum(x => x.CantidadEnPlenaOla), movidas = todas.Count(x => x.Niveles.Count > 0);
            if (movidas == 0) return "en ninguna partida se movio el nivel";
            return enPelea == 0 ? null : $"la cantidad cambio {enPelea} veces en plena ola";
        }
    }
}
