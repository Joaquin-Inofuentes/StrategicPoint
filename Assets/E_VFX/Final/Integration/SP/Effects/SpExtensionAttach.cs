// VFXFinal · WP-25 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using UnityEngine.SceneManagement;

namespace DaVinci.VFXFinal.Integration.SP.Effects
{
    /// <summary>Lo que una extensión recibe después del armado: contexto del puente, raíz de composición y partes.</summary>
    public sealed class SpExtensionAttach
    {
        public SpExtensionAttach(SpBridgeContext context, SceneCompositionRoot root, SpBridgeParts parts, Scene scene)
        {
            Context = context ?? throw new ArgumentNullException(nameof(context));
            Root = root != null ? root : throw new ArgumentNullException(nameof(root));
            Parts = parts ?? throw new ArgumentNullException(nameof(parts));
            Scene = scene;
        }

        public SpBridgeContext Context { get; }

        public SceneCompositionRoot Root { get; }

        /// <summary>Partes del anfitrión: <c>Add</c> las muestrea, las vacía por cuadro, les avisa del sector y las suelta.</summary>
        public SpBridgeParts Parts { get; }

        public Scene Scene { get; }
    }
}
