using System.Globalization;
using System.IO;
using UnityEngine;
using SP.Core;

namespace SP.Adaptativa
{
    // Lo unico que miran los modos de juego. Apagada (o en la suite en batch) todo vale 1 y la dificultad fija queda igual.
    public static class Adaptacion
    {
        public const string Clave = "sp_dificultad_adaptativa";
        public static readonly ControladorAdaptativo Controlador = new ControladorAdaptativo();
        // Para pruebas: simula una partida en batch.
        public static bool ForzadaEnBatch;

        // Las palancas se leen en cada disparo: PlayerPrefs se consulta una vez y se recuerda.
        static bool? ajuste;
        public static void OlvidarAjuste() => ajuste = null;
        public static bool Activada
        {
            get => ajuste ?? (ajuste = PlayerPrefs.GetInt(Clave, 0) != 0).Value;
            set
            {
                PlayerPrefs.SetInt(Clave, value ? 1 : 0); PlayerPrefs.Save(); ajuste = value;
                if (!Application.isBatchMode) DificultadAdaptativa.Habilitada = value;   // tambien el director de dano (bug #240)
                Reiniciar();
                GameLog.Line("[Adaptativa] " + (value ? "activada" : "desactivada: valen solo las dificultades fijas"));
            }
        }

        public static bool Rige => (!Application.isBatchMode || ForzadaEnBatch) && Activada;
        // Lo que cambia cuantos aparecen solo se toma entre encuentros, no en medio de una pelea.
        static float nivelDeCantidad;
        public static void EntreEncuentros() => nivelDeCantidad = Controlador.Nivel;
        public static void Reiniciar() { Controlador.Reiniciar(); nivelDeCantidad = 0f; }

        public static Factores Actual
        {
            get
            {
                if (!Rige) return Factores.Neutros;
                var f = ControladorAdaptativo.De(Controlador.Nivel);
                f.Cantidad = ControladorAdaptativo.De(nivelDeCantidad).Cantidad;
                return f;
            }
        }

        // 0 = lo pasa muy mal, 1 = le sobra todo.
        public static float Desempeno => 0.5f + 0.5f * Controlador.PuntajeSuavizado;

        public static float Dano => Actual.Dano;
        public static float Cantidad => Actual.Cantidad;
        public static float Agresividad => Actual.Agresividad;
        public static float Punteria => Actual.Punteria;
        public static float Ayuda => Actual.Ayuda;

        public static int Escalar(int cantidad) => cantidad <= 0 ? cantidad : Mathf.Max(1, Mathf.RoundToInt(cantidad * Cantidad));

        // Devuelve true si movio el nivel. Deja una linea ADAPT por evaluacion en el log de sesion y en Logs/adapt_<modo>.csv.
        public static bool Evaluar(string modo, in Muestra m)
        {
            float antes = Controlador.Nivel;
            bool cambio = !Mathf.Approximately(Controlador.Evaluar(m), 0f);
            var f = ControladorAdaptativo.De(Controlador.Nivel);
            string linea = $"ADAPT t={Time.realtimeSinceStartup:0} modo={modo} desempeno={Desempeno:0.00} nivel={antes:0.00}->{Controlador.Nivel:0.00} {f} " +
                $"(vida {m.Vida * 100f:0}%, caidas {m.Caidas}+{m.CaidasDeEscuadra}, punteria {m.Aciertos}/{m.Tiros}, sin dano {m.SegundosSinDano:0} s, " +
                $"dano/min {m.DanoPorMinuto:0.00}, botiquines {m.Botiquines}, objetivo {m.RitmoDeObjetivo:0.00})";
            GameLog.Line(linea);
            SesionLog.Evento(linea);
            Anotar(modo, f);
            return cambio;
        }

        public static string Carpeta => Application.isEditor ? "Logs" : Path.Combine(Application.persistentDataPath, "Logs");

        static void Anotar(string modo, Factores f)
        {
            try
            {
                Directory.CreateDirectory(Carpeta);
                string ruta = Path.Combine(Carpeta, $"adapt_{modo}.csv");
                if (!File.Exists(ruta)) File.WriteAllText(ruta, "segundos;desempeno;nivel;dano;cantidad;ritmo;punteria;ayuda\n");
                File.AppendAllText(ruta, string.Format(CultureInfo.InvariantCulture, "{0:0};{1:0.00};{2:0.00};{3:0.00};{4:0.00};{5:0.00};{6:0.00};{7:0.00}\n",
                    Time.realtimeSinceStartup, Desempeno, Controlador.Nivel, f.Dano, f.Cantidad, f.Agresividad, f.Punteria, f.Ayuda));
            }
            catch (System.Exception e) when (e is IOException || e is System.UnauthorizedAccessException) { }   // el registro nunca corta la partida
        }
    }
}
