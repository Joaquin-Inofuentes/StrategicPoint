using System.Globalization;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace SP.EditorTools
{
    // TOT-DDA-CAMBIO usa una sola semilla (100). Esto repite la misma partida en 20 semillas para saber cuantas veces la adaptativa sigue
    // el cambio de jugador: Docs/FASE_TOTAL/dda_cambio_semillas.tsv (8 de 20 el 29/12). No es una comprobacion: es una medicion.
    //   Tools/Linux/unity_cola.sh dda -nographics -executeMethod SP.EditorTools.ChecksCoherencia.MedirCambioDeJugador
    public static partial class ChecksCoherencia
    {
        public static void MedirCambioDeJugador()
        {
            var t = new StringBuilder("semilla\tal_cambiar\tfinal\tolas\tpasa\n");
            int pasan = 0;
            for (int semilla = 100; semilla < 120; semilla++)
            {
                var p = JugarOlas(Habilidades[2], true, semilla, Habilidades[0], 6);
                bool pasa = p.NivelAlCambiar >= 0.4f && p.NivelFinal <= -0.2f;
                if (pasa) pasan++;
                t.Append(semilla).Append('\t').Append(p.NivelAlCambiar.ToString("0.00", CultureInfo.InvariantCulture)).Append('\t')
                 .Append(p.NivelFinal.ToString("0.00", CultureInfo.InvariantCulture)).Append('\t').Append(p.Superadas).Append('\t').Append(pasa ? "si" : "no").Append('\n');
            }
            t.Append("# pasan: ").Append(pasan).Append(" de 20\n");
            Directory.CreateDirectory("Logs");
            File.WriteAllText("Logs/dda_cambio_semillas.tsv", t.ToString());
            Debug.Log("[Adaptativa] cambio de jugador en 20 semillas: pasan " + pasan + " de 20 (Logs/dda_cambio_semillas.tsv)");
            if (Application.isBatchMode) EditorApplication.Exit(0);
        }
    }
}
