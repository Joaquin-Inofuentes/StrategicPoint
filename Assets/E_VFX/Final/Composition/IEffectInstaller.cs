// VFXFinal · WP-10 · contrato v2-SP
namespace DaVinci.VFXFinal.Composition
{
    /// <summary>
    /// Instalador de un efecto que no es asset (pruebas sin Unity, composición por código): da el código que usa la
    /// compuerta. Los <see cref="EffectInstallerAsset"/> no lo necesitan: <see cref="ScopeBuilder"/> lee su
    /// <c>EffectCode</c> directamente.
    /// </summary>
    public interface IEffectInstaller : IInstaller
    {
        /// <summary>Código del efecto ("SH-OP-01", "LG-04").</summary>
        string EffectCode { get; }
    }
}
