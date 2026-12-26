// VFXFinal · WP-P3 · contrato v2-SP
using System;
using System.Linq;

namespace DaVinci.VFXFinal.GraphAuthoring
{
    /// <summary>
    /// Traducción de un nombre de bloque de VFX Graph 14.0.8 a su equivalente de 17.6 (anexo C, 9). En 17.6 las formas de
    /// posición, colisión y muerte dejaron de ser bloques propios: son el setting <c>shape</c> de <c>PositionShape</c> o de
    /// <c>CollisionShape</c>. La traducción repite lo que hace la migración del propio paquete al abrir un grafo viejo
    /// (<c>SanitizeHelper.MigrateBlockPositionToComposed</c> y <c>MigrateBlockCollisionShapeToComposed</c>): así un efecto
    /// regenerado con el DSL queda igual al mismo efecto de Fase 1 actualizado por importación. La arma <see cref="VfxCompat"/>.
    /// </summary>
    internal readonly struct VfxBlockAlias
    {
        internal VfxBlockAlias(string legacyName, string typeName, (string name, object value)[] settings, (string path, object value)[] slots)
        {
            LegacyName = legacyName;
            TypeName = typeName;
            Settings = settings ?? Array.Empty<(string, object)>();
            Slots = slots ?? Array.Empty<(string, object)>();
        }

        /// <summary>Nombre que pidió el constructor del efecto ("PositionSphere").</summary>
        internal string LegacyName { get; }

        /// <summary>Clase del paquete que se instancia ("PositionShape").</summary>
        internal string TypeName { get; }

        /// <summary>Settings implícitos, en orden. Van antes que los del constructor, que pueden pisarlos.</summary>
        internal (string name, object value)[] Settings { get; }

        /// <summary>Valores implícitos de slots. Van antes que los del constructor y sólo si el slot existe.</summary>
        internal (string path, object value)[] Slots { get; }

        public override string ToString()
        {
            var parts = Settings.Select(s => s.name + "=" + s.value).Concat(Slots.Select(s => s.path + "=" + s.value));
            return LegacyName + " -> " + TypeName + " (" + string.Join(", ", parts) + ")";
        }
    }
}
