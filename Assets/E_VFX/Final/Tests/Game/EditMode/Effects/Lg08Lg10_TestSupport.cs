// VFXFinal · WP-24 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using NUnit.Framework;
using UnityEngine;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Effects
{
    /// <summary>Ajustes falsos por efecto (encendido e intensidad) para probar la compuerta de LG-08 y LG-10.</summary>
    public sealed class Lg08Lg10_FakeTuning : IEffectTuning
    {
        private readonly Dictionary<string, bool> _enabled = new Dictionary<string, bool>(StringComparer.Ordinal);
        private readonly Dictionary<string, float> _intensity = new Dictionary<string, float>(StringComparer.Ordinal);

        public Lg08Lg10_FakeTuning Set(string code, bool enabled, float intensity)
        {
            _enabled[code] = enabled;
            _intensity[code] = intensity;
            return this;
        }

        public bool IsEnabled(string effectCode)
        {
            return !_enabled.TryGetValue(effectCode, out bool on) || on;
        }

        public float Intensity(string effectCode)
        {
            return _intensity.TryGetValue(effectCode, out float value) ? value : 1f;
        }
    }

    /// <summary>Fuente de puertos que registra lo que le pasa la prueba.</summary>
    public sealed class Lg08Lg10_Ports : IPortSource
    {
        private readonly Action<IPortRegistry> _register;

        public Lg08Lg10_Ports(Action<IPortRegistry> register = null)
        {
            _register = register;
        }

        public void Register(IPortRegistry registry)
        {
            _register?.Invoke(registry);
        }
    }

    /// <summary>Junta los cues de un tipo, con el segundo del reloj en que llegaron.</summary>
    public sealed class Lg08Lg10_CueLog<T> : IDisposable where T : struct, ICue
    {
        private readonly ISubscription _subscription;
        private readonly IClock _clock;

        public Lg08Lg10_CueLog(ICueBus bus, IClock clock)
        {
            _clock = clock;
            _subscription = bus.Subscribe<T>(Add);
        }

        public List<T> Items { get; } = new List<T>();

        public List<float> Times { get; } = new List<float>();

        public int Count => Items.Count;

        public void Dispose()
        {
            _subscription.Dispose();
        }

        private void Add(in T cue)
        {
            Items.Add(cue);
            Times.Add(_clock != null ? _clock.Time : 0f);
        }
    }

    /// <summary>
    /// Fases del guion del juego como las publica el puente de WP-12 (<see cref="ObjectivePhaseObserved"/>) y lugar de
    /// los archivos fuente para las pruebas estáticas.
    /// </summary>
    public static class Lg08Lg10_Script
    {
        public const int Forest = 1;
        public const int Road = 2;
        public const int Extract = 3;

        /// <summary>Una fase de la Operación (mismo orden de parámetros que el puente).</summary>
        public static ObjectivePhaseObserved Phase(int phase, int previous, int mission, int objective, PhaseOutcome outcome,
            Vector3 position, int kills = 0, int headshots = 0, float seconds = 0f, bool jumpBack = false, bool hasPosition = true)
        {
            return new ObjectivePhaseObserved(MissionTrack.Operation, phase, previous, mission, objective, ObjectiveKind.Reach, outcome,
                LevelTheme.Forest, jumpBack, position, hasPosition, kills, headshots, seconds);
        }

        /// <summary>
        /// Assets/E_VFX/Final (o <c>VFXFINAL_ARCH_ROOT</c> fuera de Unity, como ArchitectureTests); inconclusa si no hay.
        /// </summary>
        public static string Root()
        {
            string overrideRoot = Environment.GetEnvironmentVariable("VFXFINAL_ARCH_ROOT");
            if (!string.IsNullOrEmpty(overrideRoot) && Directory.Exists(overrideRoot))
            {
                return overrideRoot;
            }

            try
            {
                string fromUnity = Path.Combine(UnityDataPath(), "E_VFX/Final");
                if (Directory.Exists(fromUnity))
                {
                    return fromUnity;
                }
            }
            catch (Exception)
            {
                // fuera de Unity Application.dataPath no existe
            }

            Assert.Inconclusive("No hay carpeta Final: definir VFXFINAL_ARCH_ROOT.");
            return null;
        }

        /// <summary>Texto de un archivo de la rebanada (ruta relativa a Final).</summary>
        public static string Source(string relativePath)
        {
            string path = Path.Combine(Root(), relativePath);
            Assert.That(File.Exists(path), Is.True, "Falta " + relativePath);
            return File.ReadAllText(path);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static string UnityDataPath()
        {
            return Application.dataPath;
        }
    }

    /// <summary>
    /// Objetos de Unity en pruebas de edición: fuera de Unity (VfxTestRunner) crear un ScriptableObject es nativo y lanza
    /// <see cref="System.Security.SecurityException"/>; la prueba queda inconclusa en vez de fallar.
    /// </summary>
    public static class Lg08Lg10_Unity
    {
        public static T Create<T>() where T : ScriptableObject
        {
            try
            {
                return CreateNative<T>();
            }
            catch (System.Security.SecurityException)
            {
                Assert.Inconclusive("Necesita Unity (ScriptableObject es nativo).");
                return null;
            }
        }

        public static void Destroy(UnityEngine.Object target)
        {
            if (target == null)
            {
                return;
            }

            try
            {
                DestroyNative(target);
            }
            catch (System.Security.SecurityException)
            {
                // fuera de Unity no hay nada que destruir
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static T CreateNative<T>() where T : ScriptableObject
        {
            return ScriptableObject.CreateInstance<T>();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void DestroyNative(UnityEngine.Object target)
        {
            UnityEngine.Object.DestroyImmediate(target);
        }
    }
}
