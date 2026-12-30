using System.Collections.Generic;
using UnityEngine;
using SP.Presentation;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        // Auditoria de rendimiento y audio: el limitador no deja pasar nada sobre el techo y no toca lo que esta por debajo.
        [Coherencia("COH-REND-LIM")]
        public static List<string> Rend_Limitador()
        {
            var fallas = new List<string>();
            var n = new LimitadorDeMezcla.Nucleo(48000);
            int cola = n.Anticipo;
            var datos = new float[48000 * 2];
            var azar = new System.Random(7);
            for (int i = 0; i < datos.Length; i++) datos[i] = (float)(azar.NextDouble() * 2.0 - 1.0) * (i < datos.Length / 2 ? 2.5f : 0.3f);
            var original = (float[])datos.Clone();
            n.Procesar(datos, 2);
            float pico = 0f;
            foreach (var v in datos) pico = Mathf.Max(pico, Mathf.Abs(v));
            if (pico > LimitadorDeMezcla.Techo + 1e-4f) fallas.Add($"pico {pico:F3} sobre el techo");
            float antes = 0f, despues = 0f;   // el ultimo decimo: ya recuperado
            for (int i = datos.Length * 9 / 10; i < datos.Length; i++) { antes += Mathf.Abs(original[i - cola * 2]); despues += Mathf.Abs(datos[i]); }
            if (despues < antes * 0.98f) fallas.Add($"no recupera la ganancia ({despues / antes:F2})");
            return fallas;
        }
    }
}
