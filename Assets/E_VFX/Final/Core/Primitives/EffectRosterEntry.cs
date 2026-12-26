// VFXFinal · WP-10 · contrato v2-SP
namespace DaVinci.VFXFinal.Core
{
    /// <summary>Un efecto de <see cref="EffectRoster"/>: identidad, nombre de ficha y cómo se configura.</summary>
    public readonly struct EffectRosterEntry
    {
        /// <summary>Número global (1 a 39).</summary>
        public readonly int Number;

        /// <summary>Código de ficha ("SH-OP-01", "LG-04").</summary>
        public readonly string Code;

        /// <summary>Identificador C# y de carpetas ("ShOp01_Degradacion").</summary>
        public readonly string Slug;

        /// <summary>Nombre de la ficha, en español (32 caracteres como máximo).</summary>
        public readonly string DisplayName;

        /// <summary>Clase de control: evento, permanente o pantalla.</summary>
        public readonly EffectControlKind Control;

        /// <summary>true si el panel avisa al apagarlo (su ausencia cambia lo que se entiende del juego).</summary>
        public readonly bool WarnWhenDisabled;

        public EffectRosterEntry(int number, string code, string slug, string displayName, EffectControlKind control,
            bool warnWhenDisabled)
        {
            Number = number;
            Code = code;
            Slug = slug;
            DisplayName = displayName;
            Control = control;
            WarnWhenDisabled = warnWhenDisabled;
        }

        /// <summary>true para los diez efectos de logro (LG-01 a LG-10).</summary>
        public bool IsLogro => Number >= EffectRoster.FirstLogroNumber;
    }
}
