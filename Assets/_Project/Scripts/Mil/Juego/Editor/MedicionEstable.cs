using System;
using System.Collections.Generic;

namespace SP.EditorTools
{
    // Tiempos de las pruebas MIL-*-COSTO sin depender de como quedo la maquina: la misma muestra y el mismo tope, con calentamiento
    // (compilado en el momento y materiales ya creados), recoleccion de basura antes de cada tanda y la mediana de 5 tandas.
    public static class MedicionEstable
    {
        public const int Tandas = 5;

        // 'tanda' mide toda la muestra y devuelve un tiempo por elemento; 'mediana' de cada tanda y mediana de las medianas.
        public static double Mediana(Action calentar, Func<List<double>> tanda, out string detalle)
        {
            calentar?.Invoke();
            var medianas = new List<double>();
            for (int i = 0; i < Tandas; i++)
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
                var t = tanda();
                t.Sort();
                medianas.Add(t.Count > 0 ? t[t.Count / 2] : 0.0);
            }
            detalle = "tandas " + string.Join(" / ", medianas.ConvertAll(x => x.ToString("0.000")));
            medianas.Sort();
            return medianas[medianas.Count / 2];
        }
    }
}
