// VFXFinal · WP-26 · contrato v2-SP
namespace DaVinci.VFXFinal.Game.UI
{
    /// <summary>Resultado de pedir la prueba de un efecto.</summary>
    public enum PreviewResult
    {
        /// <summary>Se disparó delante de la cámara.</summary>
        Fired = 0,

        /// <summary>Ese efecto no tiene prueba (se ve sólo jugando) o no hay cámara.</summary>
        NotAvailable = 1,
    }

    /// <summary>
    /// "Probar" de cada efecto. En el juego lo implementa <c>Integration/SP/UI/SpEffectPreview</c> (dispara con tiempo
    /// sin escala, delante de la cámara); sin juego no hay ninguno y el botón queda apagado.
    /// </summary>
    public interface IEffectPreview
    {
        /// <summary>true si el efecto tiene prueba. Se consulta al pintar la fila: no debe hacer nada costoso.</summary>
        bool CanPreview(string effectCode);

        PreviewResult Preview(string effectCode);
    }

    /// <summary>Sin pruebas disponibles.</summary>
    public sealed class NullEffectPreview : IEffectPreview
    {
        public bool CanPreview(string effectCode)
        {
            return false;
        }

        public PreviewResult Preview(string effectCode)
        {
            return PreviewResult.NotAvailable;
        }
    }
}
