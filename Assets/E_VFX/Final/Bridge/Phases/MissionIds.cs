// VFXFinal · WP-12 · contrato v2-SP
namespace DaVinci.VFXFinal.Bridge
{
    /// <summary>
    /// Números de misión que pone el puente en <c>ObjectivePhaseObserved.MissionId</c>. En la Operación una misión es
    /// un tramo (anexo B SP, 1): Bosque 1, Ruta 2, Ciudad 3. La aldea (Nivel 1) es la 11 y el tutorial la 21.
    /// </summary>
    public static class MissionIds
    {
        public const int OperationForest = 1;
        public const int OperationRoad = 2;
        public const int OperationCity = 3;
        public const int Village = 11;
        public const int Tutorial = 21;
        public const int Campaign = 31;
    }
}
