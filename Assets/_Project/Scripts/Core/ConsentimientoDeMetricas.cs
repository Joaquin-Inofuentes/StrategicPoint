using System;
using UnityEngine;

namespace SP.Core
{
    // Interruptor de las estadisticas anonimas. Contrato de la fase 3: la pausa y CONFIGURACIONES lo muestran y lo cambian;
    // el proxy de metricas lo respeta (apagado = no sale ningun evento). Encendido de fabrica, con el aviso a la vista.
    public static class ConsentimientoDeMetricas
    {
        public const string Clave = "metricas.activas";
        public const string Rotulo = "ESTADÍSTICAS ANÓNIMAS";
        public const string Aviso = "El juego guarda estadísticas anónimas de uso para mejorarlo. No guarda datos personales. Se apagan en CONFIGURACIONES.";

        public static event Action<bool> Cambio;

        public static bool Activo
        {
            get => PlayerPrefs.GetInt(Clave, 1) != 0;
            set
            {
                if (value == Activo) return;
                PlayerPrefs.SetInt(Clave, value ? 1 : 0);
                PlayerPrefs.Save();
                try { Cambio?.Invoke(value); } catch (Exception e) { Debug.LogException(e); }
            }
        }
    }
}
