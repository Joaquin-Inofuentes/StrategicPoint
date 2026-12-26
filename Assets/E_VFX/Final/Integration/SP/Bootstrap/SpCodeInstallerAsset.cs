// VFXFinal · WP-13 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Composition;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Bootstrap
{
    /// <summary>
    /// Envuelve un instalador por código (<see cref="IInstaller"/>, por ejemplo los de <c>GameInstallers</c> de WP-11)
    /// en un <see cref="ModelInstallerAsset"/>, porque <c>SceneCompositionRoot.Configure</c> sólo acepta assets. Es de
    /// modelo: la compuerta por efecto no lo toca (contrato v2-SP, 5). Se crea en memoria al armar el puente
    /// (<c>HideFlags.DontSave</c>, nunca se guarda) y se destruye al desarmarlo.
    /// </summary>
    public sealed class SpCodeInstallerAsset : ModelInstallerAsset
    {
        private IInstaller _inner;

        /// <summary>El instalador envuelto.</summary>
        public IInstaller Inner => _inner;

        public override string Key => _inner != null ? _inner.Key : "VFXF_SinInstalador";

        public override int Order => _inner != null ? _inner.Order : int.MaxValue;

        /// <summary>Crea la envoltura en memoria.</summary>
        public static SpCodeInstallerAsset Wrap(IInstaller inner)
        {
            if (inner == null)
            {
                throw new ArgumentNullException(nameof(inner));
            }

            var asset = CreateInstance<SpCodeInstallerAsset>();
            asset._inner = inner;
            asset.hideFlags = HideFlags.DontSave;
            asset.name = "VFXF_Instalador_" + inner.Key;
            return asset;
        }

        public override void Install(IInstallContext context)
        {
            if (_inner != null)
            {
                _inner.Install(context);
            }
        }
    }
}
