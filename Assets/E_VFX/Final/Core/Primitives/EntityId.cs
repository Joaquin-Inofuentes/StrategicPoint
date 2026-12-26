// VFXFinal · WP-10 · contrato v1
using System;
using System.Globalization;

namespace DaVinci.VFXFinal.Core
{
    /// <summary>
    /// Identificador de una entidad de juego dentro de un ámbito. El valor 0 es <see cref="None"/> ("ninguna"):
    /// por ejemplo, <c>IgniteRequested</c> con objetivo None enciende por zona.
    /// </summary>
    public readonly struct EntityId : IEquatable<EntityId>
    {
        public readonly int Value;

        public EntityId(int value)
        {
            Value = value;
        }

        /// <summary>true si es "ninguna entidad" (Value == 0).</summary>
        public bool IsNone => Value == 0;

        public static EntityId None => default;

        public bool Equals(EntityId other)
        {
            return Value == other.Value;
        }

        public override bool Equals(object obj)
        {
            return obj is EntityId other && Value == other.Value;
        }

        public override int GetHashCode()
        {
            return Value;
        }

        public static bool operator ==(EntityId left, EntityId right)
        {
            return left.Value == right.Value;
        }

        public static bool operator !=(EntityId left, EntityId right)
        {
            return left.Value != right.Value;
        }

        public override string ToString()
        {
            return IsNone ? "EntityId(None)" : "EntityId(" + Value.ToString(CultureInfo.InvariantCulture) + ")";
        }
    }
}
