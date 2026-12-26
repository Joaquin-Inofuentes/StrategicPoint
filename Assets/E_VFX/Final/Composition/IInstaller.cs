// VFXFinal · WP-15 · contrato v1
namespace DaVinci.VFXFinal.Composition
{
    /// <summary>
    /// Lo mínimo de un instalador. Lo implementa <see cref="InstallerAsset"/>; existe para que
    /// <see cref="ScopeBuilder"/> se pueda usar (y probar sin Unity) con instaladores que no son assets.
    /// Agregado de WP-15 sobre el anexo B (aditivo).
    /// </summary>
    public interface IInstaller
    {
        /// <summary>Único dentro del ámbito; para modelos, el nombre del modelo ("Combustion").</summary>
        string Key { get; }

        /// <summary>Modelos 0..99, efectos 100..199. Se instala por Order y después por Key.</summary>
        int Order { get; }

        void Install(IInstallContext context);
    }
}
