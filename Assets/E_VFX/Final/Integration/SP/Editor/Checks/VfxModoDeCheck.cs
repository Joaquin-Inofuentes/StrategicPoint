// VFXFinal · WP-18 · contrato v2-SP
using System.Text.RegularExpressions;

namespace DaVinci.VFXFinal.Integration.SP.Checks
{
    /// <summary>
    /// En qué modo corre cada check, antes de entrar en Play. El modo viaja en <c>SessionState</c> (sobrevive a la
    /// recarga de dominio de entrar en Play y no deja nada en disco) y lo lee el arranque del puente bajo
    /// <c>#if UNITY_EDITOR</c> (pedidos PED-W18-02 y 03 a WP-13). Fuera de una corrida de checks las claves no existen y
    /// el juego arranca como siempre.
    /// <list type="table">
    /// <item><term><see cref="ClaveIntegracion"/></term><description><c>"apagada"</c>: el arranque se comporta como con
    /// <c>-vfxoff</c> (no crea nada). Vacío: normal.</description></item>
    /// <item><term><see cref="ClaveEfectos"/></term><description><c>"todos"</c>: todos los efectos encendidos con la
    /// compuerta armada (aunque no haya servicio de ajustes); <c>"ninguno"</c>: todos apagados; vacío: los ajustes del
    /// jugador.</description></item>
    /// </list>
    /// </summary>
    public static class VfxModoDeCheck
    {
        public const string ClaveIntegracion = "VFXF.Checks.Integracion";
        public const string ClaveEfectos = "VFXF.Checks.Efectos";
        public const string ClaveCheck = "VFXF.Checks.Nombre";

        /// <summary>Gate para el que se mide ("G2" o "G3"; lo pone el arrancador con <c>-vfxchecks-gate</c>). Cambia umbrales de Bug850a.</summary>
        public const string ClaveGate = "VFXF.Checks.Gate";

        public const string IntegracionApagada = "apagada";
        public const string EfectosTodos = "todos";
        public const string EfectosNinguno = "ninguno";

        private static readonly Regex Nuestro = new Regex(@"^Bug(8[5-7]\d|88[01])[a-z]$", RegexOptions.CultureInvariant);
        private static readonly Regex TodoApagado = new Regex(@"^Bug(85[1-9]|8[6-7]\d|88[01])b$", RegexOptions.CultureInvariant);

        /// <summary>true para los checks de este paquete (Bug850a a Bug879z y Bug881a..z) y para el de rendimiento de WP-29
        /// (Bug880a con efectos "todos", Bug880b con "ninguno"; lo pidió WP-29 en PED-W29-03 y lo agregó el Integrador, G3-07).</summary>
        public static bool EsNuestro(string check) => check != null && Nuestro.IsMatch(check);

        /// <summary>Valor de <see cref="ClaveIntegracion"/> para el check (vacío = normal).</summary>
        public static string Integracion(string check) => check == "Bug850b" ? IntegracionApagada : string.Empty;

        /// <summary>Valor de <see cref="ClaveEfectos"/> para el check (vacío = ajustes del jugador).</summary>
        public static string Efectos(string check)
        {
            if (!EsNuestro(check) || check == "Bug850b")
            {
                return string.Empty;
            }

            return TodoApagado.IsMatch(check) ? EfectosNinguno : EfectosTodos;
        }

        /// <summary>El nombre del método de una entrada de la cola de <c>ChecksBugs065</c> ("851|Bug851a").</summary>
        public static string NombreDeEntrada(string entrada)
        {
            if (string.IsNullOrEmpty(entrada))
            {
                return string.Empty;
            }

            int barra = entrada.IndexOf('|');
            return barra >= 0 ? entrada.Substring(barra + 1).Trim() : string.Empty;
        }
    }
}
