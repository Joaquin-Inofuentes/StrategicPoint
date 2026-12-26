// VFXFinal · WP-25 · contrato v2-SP
namespace DaVinci.VFXFinal.Bridge.Levels
{
    /// <summary>
    /// Lo que el adaptador sabe de un objeto del nivel además de su nombre (sale de los componentes del juego:
    /// <c>ArbolDeTerreno</c>/<c>MatorralDeTerreno</c>, <c>ObstacleMarker.EsDestruible</c>/<c>EsExplosivo</c>,
    /// <c>TorreDestruible</c>). Puro: así las reglas se prueban sin Unity.
    /// </summary>
    public readonly struct PrefabFacts
    {
        public readonly bool IsVegetation;
        public readonly bool IsDestructible;
        public readonly bool IsExplosive;
        public readonly bool IsTower;

        public PrefabFacts(bool isVegetation, bool isDestructible, bool isExplosive, bool isTower)
        {
            IsVegetation = isVegetation;
            IsDestructible = isDestructible;
            IsExplosive = isExplosive;
            IsTower = isTower;
        }
    }
}
