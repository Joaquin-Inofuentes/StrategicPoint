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

        public static bool Activada
        {
            get => PlayerPrefs.GetInt(Clave, 1) != 0;
            set
            {
                PlayerPrefs.SetInt(Clave, value ? 1 : 0); PlayerPrefs.Save();
                if (!Application.isBatchMode) DificultadAdaptativa.Habilitada = value;   // tambien el director de dano (bug #240)
                Controlador.Reiniciar();
                GameLog.Line("[Adaptativa] " + (value ? "activada" : "desactivada: valen solo las dificultades fijas"));
            }
        }

        public static bool Rige => (!Application.isBatchMode || ForzadaEnBatch) && Activada;
        public static Factores Actual => Rige ? ControladorAdaptativo.De(Controlador.Nivel) : Factores.Neutros;

        public static float Cantidad => Actual.Cantidad;
        public static float Agresividad => Actual.Agresividad;
        public static float Punteria => Actual.Punteria;
        public static float Ayuda => Actual.Ayuda;

        public static int Escalar(int cantidad) => cantidad <= 0 ? cantidad : Mathf.Max(1, Mathf.RoundToInt(cantidad * Cantidad));

        public static bool Evaluar(string modo, in Muestra m)
        {
            float antes = Controlador.Nivel;
            if (Mathf.Approximately(Controlador.Evaluar(m), 0f)) return false;
            string linea = $"[Adaptativa] {modo}: nivel {antes:+0.00;-0.00;0.00} -> {Controlador.Nivel:+0.00;-0.00;0.00} " +
                $"(puntaje {Controlador.PuntajeSuavizado:0.00}; vida {m.Vida * 100f:0}%, caidas {m.Caidas}+{m.CaidasDeEscuadra}, punteria {m.Aciertos}/{m.Tiros}, " +
                $"{m.SegundosSinDano:0} s sin dano, recursos {(m.Recursos < 0f ? "-" : (m.Recursos * 100f).ToString("0") + "%")}) {ControladorAdaptativo.De(Controlador.Nivel)}";
            GameLog.Line(linea);
            SesionLog.Evento(linea);
            return true;
        }
    }
}
