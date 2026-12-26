// VFXFinal · WP-12 · contrato v2-SP
namespace DaVinci.VFXFinal.Tests.Game.EditMode
{
    /// <summary>Una fila de <c>materiales_por_sector.csv</c> (WP-S01), reducida a lo que usan las pruebas del clasificador.</summary>
    internal readonly struct MaterialRow
    {
        public readonly string Sector;
        public readonly string Material;
        public readonly string MainPrefab;
        public readonly int Uses;

        public MaterialRow(string sector, string material, string mainPrefab, int uses)
        {
            Sector = sector;
            Material = material;
            MainPrefab = mainPrefab;
            Uses = uses;
        }
    }
}
