// VFXFinal · WP-15 · contrato v1
using UnityEngine;

namespace DaVinci.VFXFinal.Composition
{
    /// <summary>
    /// Instalador como asset (uno por modelo, uno por efecto, y los compartidos). La escena los referencia por asset;
    /// <see cref="ScopeBuilder"/> los ordena por <see cref="Order"/> y después por <see cref="Key"/> e ignora claves
    /// repetidas.
    /// </summary>
    public abstract class InstallerAsset : ScriptableObject, IInstaller
    {
        /// <summary>Único; para modelos, el nombre del modelo ("Combustion").</summary>
        public abstract string Key { get; }

        /// <summary>Modelos 0..99, efectos 100..199.</summary>
        public abstract int Order { get; }

        public abstract void Install(IInstallContext context);
    }

    /// <summary>
    /// Instalador de un modelo compartido (WP-13). Empieza con <c>if (!context.TryMarkInstalled(Key)) return;</c>,
    /// crea el modelo, lo entrega con <c>Own</c> y, si avanza en el tiempo, con <c>AddTickable</c>.
    /// </summary>
    public abstract class ModelInstallerAsset : InstallerAsset
    {
    }

    /// <summary>
    /// Instalador de un efecto (rebanada): crea su controller con los ajustes serializados en el propio instalador.
    /// No crea modelos: el modelo viene por su <see cref="ModelInstallerAsset"/> en la lista.
    /// </summary>
    public abstract class EffectInstallerAsset : InstallerAsset
    {
        /// <summary>Código del efecto ("SH-OP-01").</summary>
        public abstract string EffectCode { get; }
    }
}
