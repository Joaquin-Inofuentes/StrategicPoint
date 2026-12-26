// VFXFinal · WP-18 · contrato v2-SP
using System;
using UnityEditor;

namespace DaVinci.VFXFinal.Integration.SP.Checks
{
    /// <summary>
    /// Deja el modo del próximo check en <c>SessionState</c> justo antes de entrar en Play (<c>ExitingEditMode</c>, antes
    /// de la recarga de dominio y de la carga de la escena), y lo borra al volver a edición. Sólo actúa mientras corre
    /// una pasada aislada de <c>ChecksBugs065</c> (<c>CorrerLista</c>): un Play a mano nunca ve las claves.
    /// Lee el estado de la pasada de las claves de sesión de <c>ChecksBugs065</c> ("SPChecks.estado", "SPChecks.cola",
    /// "SPChecks.idx"): si StrategicPoint las renombrara, los checks lo detectan (<c>ModoCorrecto</c> falso) y fallan
    /// con ese motivo.
    /// </summary>
    public static class VfxPreparadorDeModo
    {
        private const string EstadoDeLaPasada = "SPChecks.estado";
        private const string ColaDeLaPasada = "SPChecks.cola";
        private const string IndiceDeLaPasada = "SPChecks.idx";

        [InitializeOnLoadMethod]
        private static void Enganchar()
        {
            EditorApplication.playModeStateChanged -= AlCambiarDeModo;
            EditorApplication.playModeStateChanged += AlCambiarDeModo;
        }

        private static void AlCambiarDeModo(PlayModeStateChange cambio)
        {
            if (cambio == PlayModeStateChange.ExitingEditMode)
            {
                Preparar();
            }
            else if (cambio == PlayModeStateChange.EnteredEditMode)
            {
                Limpiar();
            }
        }

        /// <summary>El check que la pasada en curso va a correr en el próximo Play ("" si no hay pasada).</summary>
        public static string ProximoCheck()
        {
            if (SessionState.GetString(EstadoDeLaPasada, "inactivo") != "corriendo")
            {
                return string.Empty;
            }

            string[] cola = SessionState.GetString(ColaDeLaPasada, string.Empty).Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
            int indice = SessionState.GetInt(IndiceDeLaPasada, 0);
            return indice >= 0 && indice < cola.Length ? VfxModoDeCheck.NombreDeEntrada(cola[indice]) : string.Empty;
        }

        private static void Preparar()
        {
            string check = ProximoCheck();
            Escribir(VfxModoDeCheck.ClaveCheck, check);
            Escribir(VfxModoDeCheck.ClaveIntegracion, VfxModoDeCheck.Integracion(check));
            Escribir(VfxModoDeCheck.ClaveEfectos, VfxModoDeCheck.Efectos(check));
        }

        private static void Limpiar()
        {
            SessionState.EraseString(VfxModoDeCheck.ClaveCheck);
            SessionState.EraseString(VfxModoDeCheck.ClaveIntegracion);
            SessionState.EraseString(VfxModoDeCheck.ClaveEfectos);
        }

        private static void Escribir(string clave, string valor)
        {
            if (string.IsNullOrEmpty(valor))
            {
                SessionState.EraseString(clave);
            }
            else
            {
                SessionState.SetString(clave, valor);
            }
        }
    }
}
