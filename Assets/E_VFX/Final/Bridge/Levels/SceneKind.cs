// VFXFinal · WP-25 · contrato v2-SP
namespace DaVinci.VFXFinal.Bridge.Levels
{
    /// <summary>
    /// Clase de escena principal (anexo B SP, 1 y 7): <c>Operacion</c> (con sus tres sectores), <c>Gameplay</c> (Nivel 1,
    /// "Aldea"), <c>Tutorial</c>; <c>None</c> para menús, carga y escenas de prueba (no se crea nada).
    /// </summary>
    public enum SceneKind
    {
        None = 0,
        Operacion = 1,
        Gameplay = 2,
        Tutorial = 3,
    }
}
