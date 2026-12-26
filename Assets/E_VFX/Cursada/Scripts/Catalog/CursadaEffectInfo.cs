// VFXFinal · WP-28 · efectos de cursada (U-03)
using System;

namespace DaVinci.VFXFinal.Cursada.Catalog
{
    /// <summary>Un efecto de cursada portado: identidad, categoría, assets principales y dónde se ve en la Operación.</summary>
    public sealed class CursadaEffectInfo
    {
        public CursadaEffectInfo(
            string id, string name, CursadaEffectKind kind, bool primary, string[] assetPaths, string where)
        {
            Id = id ?? throw new ArgumentNullException(nameof(id));
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Kind = kind;
            Primary = primary;
            AssetPaths = assetPaths ?? throw new ArgumentNullException(nameof(assetPaths));
            Where = where ?? string.Empty;
        }

        /// <summary>"CU-01".."CU-10" para los diez de la consigna; "CX-xx" para los extras portados.</summary>
        public string Id { get; }

        public string Name { get; }

        public CursadaEffectKind Kind { get; }

        /// <summary>true si cuenta entre los diez de la consigna.</summary>
        public bool Primary { get; }

        /// <summary>Rutas bajo <see cref="CursadaCatalog.Root"/> (sin la raíz) de los assets que lo componen.</summary>
        public string[] AssetPaths { get; }

        /// <summary>Dónde se ve en la partida.</summary>
        public string Where { get; }
    }
}
