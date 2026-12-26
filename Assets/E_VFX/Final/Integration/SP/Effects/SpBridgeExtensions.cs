// VFXFinal · WP-25 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Bridge;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Effects
{
    /// <summary>
    /// Lo que llama <c>SpRootFactory</c> (parche PED-W25-02): busca las extensiones del prefab y las recorre con aviso
    /// por cada una que falle, para que una extensión rota no tire la integración.
    /// </summary>
    public static class SpBridgeExtensions
    {
        /// <summary>Componentes del prefab que implementan <see cref="ISpBridgeExtension"/> (vacío si no hay).</summary>
        public static ISpBridgeExtension[] Find(GameObject root)
        {
            return root != null ? root.GetComponentsInChildren<ISpBridgeExtension>(true) : Array.Empty<ISpBridgeExtension>();
        }

        /// <summary>El primer clasificador que dé una extensión, o null.</summary>
        public static SurfaceClassifier SurfaceClassifierOf(ISpBridgeExtension[] extensions)
        {
            if (extensions == null)
            {
                return null;
            }

            for (int i = 0; i < extensions.Length; i++)
            {
                try
                {
                    SurfaceClassifier classifier = extensions[i].CreateSurfaceClassifier();
                    if (classifier != null)
                    {
                        return classifier;
                    }
                }
                catch (Exception exception)
                {
                    Warn(extensions[i], "CreateSurfaceClassifier", exception);
                }
            }

            return null;
        }

        /// <summary>El ajuste envuelto por todas las extensiones, en orden.</summary>
        public static IEffectTuning DecorateTuning(ISpBridgeExtension[] extensions, IEffectTuning tuning, SpCheckEffectsMode mode,
            string sceneName)
        {
            IEffectTuning current = tuning;
            if (extensions == null)
            {
                return current;
            }

            for (int i = 0; i < extensions.Length; i++)
            {
                try
                {
                    current = extensions[i].DecorateTuning(current, mode, sceneName);
                }
                catch (Exception exception)
                {
                    Warn(extensions[i], "DecorateTuning", exception);
                }
            }

            return current;
        }

        public static void BeforeBuild(ISpBridgeExtension[] extensions, SpExtensionBuild build)
        {
            if (extensions == null)
            {
                return;
            }

            for (int i = 0; i < extensions.Length; i++)
            {
                try
                {
                    extensions[i].BeforeBuild(build);
                }
                catch (Exception exception)
                {
                    Warn(extensions[i], "BeforeBuild", exception);
                }
            }
        }

        public static void AfterBuild(ISpBridgeExtension[] extensions, SpExtensionAttach attach)
        {
            if (extensions == null)
            {
                return;
            }

            for (int i = 0; i < extensions.Length; i++)
            {
                try
                {
                    extensions[i].AfterBuild(attach);
                }
                catch (Exception exception)
                {
                    Warn(extensions[i], "AfterBuild", exception);
                }
            }
        }

        private static void Warn(ISpBridgeExtension extension, string step, Exception exception)
        {
            Debug.LogWarning("[VFXFinal] La extensión " + (extension != null ? extension.GetType().Name : "(nula)") + " falló en "
                + step + " y se saltea: " + exception);
        }
    }
}
