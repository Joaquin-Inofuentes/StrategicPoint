using System.IO;
using UnityEngine;

namespace SP.Core
{
    // Log de flujo de juego (menú, pausa, victoria/derrota, ordenes de alto
    // nivel) separado a propósito de TestLog: TestLog es para el test de
    // integración fase por fase, este es la narración de "qué hizo el
    // jugador" pedida aparte. Mismo mecanismo (Debug.Log) pero con su
    // propio prefijo y su propio archivo en disco, para poder mirarlo sin
    // mezclarse con el otro.
    public static class GameLog
    {
        // Bug #052: cada linea hacia Debug.Log CON pila (en el editor, ~1 ms por linea: ExtractStackTrace) y reescribia el
        // archivo entero. Ahora sin pila, y al archivo se le agrega solo lo nuevo (reescribirlo entero pedia cientos de KB cada
        // segundo); se baja a disco como mucho una vez por segundo.
        const int MaximoDeCaracteres = 400000;
        static StreamWriter salida;
        static int escritos;
        static float ultimaEscritura = -10f;
        static bool pendiente;

        public static void Line(string message)
        {
            Debug.LogFormat(LogType.Log, LogOption.NoStacktrace, null, "[FLUJO] {0}", message);
            try
            {
                // Con tope: pasado el maximo el archivo empieza de nuevo.
                if (salida == null || escritos > MaximoDeCaracteres) Abrir();
                salida.WriteLine(message);
                escritos += message != null ? message.Length : 0;
                pendiente = true;
                if (Time.realtimeSinceStartup - ultimaEscritura >= 1f) TryFlush();
            }
            catch { /* solo un log de conveniencia, no debe romper nada si falla */ }
        }

        public static void Clear()
        {
            try { Abrir(); }
            catch { /* idem */ }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void EngancharSalida() { Application.quitting -= AlSalir; Application.quitting += AlSalir; }   // la lambda anterior se acumulaba en cada Play sin recarga de dominio
        static void AlSalir() { if (pendiente) TryFlush(); }

        static string FilePath => Path.Combine(Application.dataPath, "..", "GameFlowLog.txt");

        static void Abrir()
        {
            salida?.Dispose();
            salida = null;
            escritos = 0;
            salida = new StreamWriter(new FileStream(FilePath, FileMode.Create, FileAccess.Write, FileShare.ReadWrite));
        }

        static void TryFlush()
        {
            ultimaEscritura = Time.realtimeSinceStartup;
            pendiente = false;
            try { salida?.Flush(); }
            catch { /* idem */ }
        }
    }
}
