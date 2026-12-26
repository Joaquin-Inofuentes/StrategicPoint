// VFXFinal · WP-26 · contrato v2-SP
namespace DaVinci.VFXFinal.Game.UI
{
    /// <summary>Clase de fila del panel.</summary>
    public enum OptionRowKind
    {
        /// <summary>Título de grupo (sin control).</summary>
        Header = 0,

        /// <summary>Interruptor.</summary>
        Toggle = 1,

        /// <summary>Deslizador por pasos.</summary>
        Slider = 2,

        /// <summary>Lista corta que se recorre con flechas.</summary>
        Choice = 3,

        /// <summary>Botón.</summary>
        Action = 4,

        /// <summary>Texto de sólo lectura (estado de un logro).</summary>
        Info = 5,

        /// <summary>Un efecto: interruptor + intensidad + "Probar" + "Restablecer".</summary>
        Effect = 6,
    }
}
