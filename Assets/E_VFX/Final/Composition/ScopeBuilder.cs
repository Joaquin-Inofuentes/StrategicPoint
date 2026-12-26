// VFXFinal · WP-15 · contrato v1 · compuerta por efecto: WP-10 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Composition
{
    /// <summary>
    /// Arma un <see cref="Scope"/> (plan, 4.4; anexo B, 8):
    /// <list type="number">
    /// <item>crea buses, reloj, planificador y azar con la semilla;</item>
    /// <item>registra los puertos del proveedor (si hay);</item>
    /// <item>descarta los instaladores null (aviso) y los de clave repetida (gana el primero de la lista; aviso si son
    /// assets distintos); una clave vacía es un error;</item>
    /// <item>los ejecuta por <c>Order</c> y después por <c>Key</c> (ordinal).</item>
    /// </list>
    /// Si un instalador (o el proveedor de puertos) lanza, libera lo ya armado y lanza
    /// <see cref="InvalidOperationException"/> con el nombre del instalador y la excepción original adentro. Un puerto
    /// que falta (<c>context.Port&lt;T&gt;()</c>) termina así.
    /// <para>
    /// Compuerta por efecto (contrato v2-SP): si el proveedor registró un <see cref="IEffectTuning"/>, cada instalador
    /// de efecto (<see cref="EffectInstallerAsset"/> o <see cref="IEffectInstaller"/>) recibe un contexto cuyo
    /// <c>Cues</c> es una <see cref="GatedCueBus"/> atada a su código, con el <see cref="ICueScalers"/> y el
    /// <see cref="ICueGateObserver"/> del ámbito si están. Sin <see cref="IEffectTuning"/> (showcase y pruebas de
    /// Fase 1) no se crea nada nuevo: todo queda exactamente como en Fase 1.
    /// </para>
    /// </summary>
    public static class ScopeBuilder
    {
        public static Scope Build(IReadOnlyList<InstallerAsset> installers, PortsProviderBehaviour ports, int seed, ILog log)
        {
            IPortSource source = ports != null ? ports : null;   // un componente destruido cuenta como "sin puertos"
            return Build(installers, source, seed, log);
        }

        public static Scope Build(IReadOnlyList<InstallerAsset> installers, IPortSource ports, int seed, ILog log)
        {
            if (log == null)
            {
                throw new ArgumentNullException(nameof(log));
            }

            var list = new List<IInstaller>(installers != null ? installers.Count : 0);
            if (installers != null)
            {
                for (int i = 0; i < installers.Count; i++)
                {
                    InstallerAsset asset = installers[i];
                    if (asset == null)
                    {
                        log.Warn("ScopeBuilder: el instalador de la posición " + i + " está vacío; se ignora.");
                        continue;
                    }

                    list.Add(asset);
                }
            }

            return Build(list, ports, seed, log);
        }

        /// <summary>Lo mismo con instaladores que no son assets (tests sin Unity, composición por código). Aditivo de WP-15.</summary>
        public static Scope Build(IReadOnlyList<IInstaller> installers, IPortSource ports, int seed, ILog log)
        {
            if (log == null)
            {
                throw new ArgumentNullException(nameof(log));
            }

            var registry = new PortRegistry();
            var scope = new Scope(seed, log, registry);
            try
            {
                if (ports != null)
                {
                    try
                    {
                        ports.Register(registry);
                    }
                    catch (Exception exception)
                    {
                        throw new InvalidOperationException("ScopeBuilder: el proveedor de puertos " + ports.GetType().Name
                            + " lanzó al registrar: " + exception.Message, exception);
                    }
                }

                // Compuerta (v2-SP): sólo si hay ajustes por efecto registrados.
                registry.TryGet(out IEffectTuning tuning);
                ICueScalers scalers = null;
                ICueGateObserver gateObserver = null;
                if (tuning != null)
                {
                    registry.TryGet(out scalers);
                    registry.TryGet(out gateObserver);
                }

                List<IInstaller> ordered = Ordered(installers, log);
                var context = new InstallContext(scope);
                ICueVariator variator = null; // Fase Coherencia (7.D): el primer instalador que traiga variantes.
                for (int i = 0; i < ordered.Count && variator == null; i++)
                {
                    variator = (ordered[i] as ICueVariatorSource)?.Variator;
                }

                for (int i = 0; i < ordered.Count; i++)
                {
                    IInstaller installer = ordered[i];
                    string key = installer.Key;
                    IInstallContext installContext = context;
                    if (tuning != null)
                    {
                        string effectCode = EffectCodeOf(installer);
                        if (!string.IsNullOrEmpty(effectCode))
                        {
                            installContext = new GatedInstallContext(context,
                                new GatedCueBus(scope.Cues, effectCode, tuning, scalers, gateObserver, variator));
                        }
                    }

                    try
                    {
                        installer.Install(installContext);
                    }
                    catch (Exception exception)
                    {
                        throw new InvalidOperationException("ScopeBuilder: falló el instalador '" + key + "' (" + Describe(installer)
                            + "): " + exception.Message, exception);
                    }

                    scope.RecordInstalled(key);
                }

                return scope;
            }
            catch
            {
                scope.Dispose();
                throw;
            }
        }

        /// <summary>
        /// Código de efecto de un instalador, o null si no es de efecto. <see cref="IEffectInstaller"/> primero (pruebas);
        /// después <see cref="EffectInstallerAsset"/> (sólo se lee su propiedad: no toca código nativo).
        /// </summary>
        internal static string EffectCodeOf(IInstaller installer)
        {
            if (installer is IEffectInstaller effect)
            {
                return effect.EffectCode;
            }

            return installer is EffectInstallerAsset asset ? asset.EffectCode : null;
        }

        /// <summary>Sin nulos ni claves repetidas, por Order y Key. No asigna más que la lista resultado.</summary>
        private static List<IInstaller> Ordered(IReadOnlyList<IInstaller> installers, ILog log)
        {
            var result = new List<IInstaller>();
            if (installers == null)
            {
                return result;
            }

            var seen = new Dictionary<string, IInstaller>(StringComparer.Ordinal);
            for (int i = 0; i < installers.Count; i++)
            {
                IInstaller installer = installers[i];
                if (installer == null)
                {
                    log.Warn("ScopeBuilder: el instalador de la posición " + i + " es null; se ignora.");
                    continue;
                }

                string key = installer.Key;
                if (string.IsNullOrEmpty(key))
                {
                    throw new InvalidOperationException("ScopeBuilder: el instalador " + Describe(installer) + " no tiene Key.");
                }

                if (seen.TryGetValue(key, out IInstaller first))
                {
                    if (!ReferenceEquals(first, installer))
                    {
                        log.Warn("ScopeBuilder: dos instaladores con la clave '" + key + "': se usa " + Describe(first)
                            + " y se ignora " + Describe(installer) + ".");
                    }

                    continue;
                }

                seen.Add(key, installer);
                result.Add(installer);
            }

            result.Sort(CompareInstallers);
            return result;
        }

        private static int CompareInstallers(IInstaller a, IInstaller b)
        {
            int byOrder = a.Order.CompareTo(b.Order);
            return byOrder != 0 ? byOrder : string.CompareOrdinal(a.Key, b.Key);
        }

        private static string Describe(IInstaller installer)
        {
            return installer is UnityEngine.Object unityObject ? AssetName(unityObject) : installer.GetType().Name;
        }

        /// <summary>
        /// Aislado (sin inlining): <c>Object.name</c> es nativo, y un método que lo llama no compila fuera de Unity
        /// aunque no se ejecute (los tests de ScopeBuilder corren también sin Unity).
        /// </summary>
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static string AssetName(UnityEngine.Object unityObject)
        {
            return unityObject != null ? unityObject.name + " (" + unityObject.GetType().Name + ")" : unityObject.GetType().Name;
        }
    }
}
