// VFXFinal · WP-25 · contrato v2-SP
namespace DaVinci.VFXFinal.Bridge.Levels
{
    /// <summary>Para qué se le cambia el material a un objeto del nivel (anexo B SP, 6).</summary>
    public enum PrefabSwapRole
    {
        None = 0,

        /// <summary>Árboles y arbustos de Cuarteles: viento y quemado del follaje (SH-TR-01).</summary>
        Vegetation = 1,

        /// <summary>Destruibles de la lista blanca: degradación (SH-OP-01).</summary>
        Destructible = 2,

        /// <summary>Barriles: quemado y carbonización (SH-OP-03).</summary>
        Flammable = 3,
    }
}
