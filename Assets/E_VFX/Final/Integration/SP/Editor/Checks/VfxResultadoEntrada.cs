// VFXFinal · WP-18 · contrato v2-SP
namespace DaVinci.VFXFinal.Integration.SP.Checks
{
    /// <summary>Resultado de un check leído del informe de <c>ChecksBugs065</c>.</summary>
    public struct VfxResultadoEntrada
    {
        /// <summary>Nombre del método ("Bug850a").</summary>
        public string Nombre;

        /// <summary>true si la línea empieza con OK y no trae errores de consola.</summary>
        public bool Ok;

        /// <summary>El resto de la línea.</summary>
        public string Texto;
    }
}
