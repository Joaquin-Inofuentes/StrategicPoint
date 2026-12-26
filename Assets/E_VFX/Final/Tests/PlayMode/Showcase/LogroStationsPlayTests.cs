// VFXFinal · WP-27 · contrato v2-SP
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using DaVinci.VFXFinal.Catalog;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Showcase;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace DaVinci.VFXFinal.Tests.PlayMode
{
    /// <summary>
    /// WP-27: las estaciones de logro disparan los modelos REALES con comandos. Dirigida por el catálogo: toma las
    /// estaciones de las filas 7 y 8 de la escena generada que ya tienen su rebanada integrada (no PENDIENTES), escucha
    /// en el bus de cues del ámbito de cada una los cues que su semilla declara en <c>listens</c> (salvo los de
    /// servicio: <c>ResetCue</c> y <c>EffectTuningCue</c>) y corre una vuelta entera del loop: el escenario publica
    /// comandos, los modelos publican hechos, el controller del efecto publica cues. Exige al menos uno por estación y
    /// ningún error en la consola. Cuando llega una rebanada nueva y se regenera la escena, la prueba la incluye sola.
    /// </summary>
    [TestFixture]
    [Category("Showcase")]
    public sealed class LogroStationsPlayTests
    {
        private const string ScenePath = "Assets/E_VFX/Final/Scenes/VFX_Showcase.unity";
        private const float StepSeconds = 1f / 60f;

        private static readonly string[] ServiceCues = { "ResetCue", "EffectTuningCue" };

        private ShowcaseDirector _director;

        [UnitySetUp]
        public IEnumerator LoadShowcase()
        {
#if UNITY_EDITOR
            Assert.That(System.IO.File.Exists(ScenePath), Is.True, "Falta " + ScenePath + ": correr GenerateAll antes de los tests.");
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
#else
            Assert.Ignore("LogroStationsPlayTests carga la escena con EditorSceneManager: sólo corre en el editor.");
#endif
            yield return null;
            yield return null;
#if UNITY_6000_0_OR_NEWER
            _director = UnityEngine.Object.FindAnyObjectByType<ShowcaseDirector>();
#else
            _director = UnityEngine.Object.FindObjectOfType<ShowcaseDirector>();
#endif
            Assert.That(_director, Is.Not.Null, "La escena no tiene ShowcaseDirector.");
        }

        [UnityTest]
        public IEnumerator IntegratedLogroStations_PublishTheirCuesInOneLoop()
        {
            _director.AutoStep = false;
            _director.Paused = false;
            yield return null;
            _director.SetMode(ShowcaseMode.Single);

            var report = new List<string>();
            var missing = new List<string>();
            int tested = 0;
            IReadOnlyList<StationRoot> stations = _director.Stations;
            for (int i = 0; i < stations.Count; i++)
            {
                StationRoot station = stations[i];
                if (!LogroShowcase.IsLogroCode(station.EffectCode))
                {
                    continue;
                }

                if (station.IsPlaceholder)
                {
                    report.Add(station.EffectCode + ": PENDIENTE (sin rebanada integrada)");
                    continue;
                }

                List<Type> cueTypes = CueTypesOf(station.Definition, out List<string> unknown);
                if (unknown.Count > 0)
                {
                    missing.Add(station.EffectCode + ": cues desconocidos en 'listens': " + string.Join(", ", unknown));
                }

                // G2b (Integrador, C-07): RestartLoop (y el cierre de cada vuelta) desarma el ámbito y arma uno nuevo. Hay
                // que suscribirse DESPUÉS, al bus del ámbito que corre la vuelta, y soltar antes del cierre: suscripto antes,
                // el contador quedaba en el bus del ámbito descartado (0 cues y "Scope: quedaron 1 suscripciones vivas").
                _director.Focus(i);
                station.RestartLoop();
                var counter = new CueCounter();
                var subscriptions = new List<ISubscription>();
                for (int c = 0; c < cueTypes.Count; c++)
                {
                    subscriptions.Add(Subscribe(station.Composition.Scope.Cues, cueTypes[c], counter));
                }

                float elapsed = 0f;
                int steps = 0;
                int startLoops = station.LoopCount;
                float stopAt = station.LoopSeconds - 2f * StepSeconds;
                while (station.LoopCount == startLoops && elapsed < stopAt)
                {
                    _director.Step(StepSeconds);
                    elapsed += StepSeconds;
                    if (++steps % 30 == 0)
                    {
                        yield return null;
                    }
                }

                for (int s = 0; s < subscriptions.Count; s++)
                {
                    subscriptions[s].Dispose();
                }

                tested++;
                string line = station.EffectCode + ": " + counter.Total + " cues (" + counter.Describe() + ") en " + station.LoopSeconds.ToString("0.0") + " s";
                report.Add(line);
                if (cueTypes.Count == 0)
                {
                    missing.Add(station.EffectCode + ": 'listens' no declara ningún cue propio");
                }
                else if (counter.Total == 0)
                {
                    missing.Add(station.EffectCode + ": ningún cue en una vuelta entera (el guion no llegó a los modelos o el controller no publicó)");
                }
            }

            // G2b (Integrador, C-07): NoUnexpectedReceived cuenta también los Debug.Log; se comprueba ANTES del informe
            // propio (puesto al final, el mismo informe hacía fallar la prueba en cuanto había una estación integrada).
            LogAssert.NoUnexpectedReceived();
            Debug.Log("[VFXFinal] Estaciones de logro:\n  " + string.Join("\n  ", report));
            if (tested == 0)
            {
                Assert.Ignore("Las 10 estaciones de logro siguen PENDIENTES: todavía no hay nada que probar.");
            }

            Assert.That(missing, Is.Empty, "Estaciones de logro sin actividad:\n" + string.Join("\n", missing));
        }

        [UnityTest]
        public IEnumerator PendingLogroStations_AreListedAndStillRun()
        {
            _director.AutoStep = false;
            yield return null;
            int logros = 0;
            for (int i = 0; i < _director.Stations.Count; i++)
            {
                StationRoot station = _director.Stations[i];
                if (!LogroShowcase.IsLogroCode(station.EffectCode))
                {
                    continue;
                }

                logros++;
                Assert.That(station.Composition.IsBuilt, Is.True, station.EffectCode + " sin ámbito");
                Assert.That(station.Ficha, Is.Not.Null, station.EffectCode + " sin ficha");
                if (station.IsPlaceholder)
                {
                    Assert.That(station.Definition != null && !station.Definition.Integrated, Is.True,
                        station.EffectCode + ": PENDIENTE pero el catálogo dice integrado");
                }
            }

            Assert.That(logros, Is.EqualTo(LogroShowcase.LogroStations), "las 10 estaciones de logro están en la escena");
            _director.Step(0.5f);
            LogAssert.NoUnexpectedReceived();
        }

        // ------------------------------------------------------------------ cues por nombre

        private static List<Type> CueTypesOf(EffectDefinition definition, out List<string> unknown)
        {
            var types = new List<Type>();
            unknown = new List<string>();
            string[] listens = definition != null && definition.Listens != null ? definition.Listens : new string[0];
            Type[] all = typeof(HitMarkerCue).Assembly.GetTypes();
            for (int i = 0; i < listens.Length; i++)
            {
                if (Array.IndexOf(ServiceCues, listens[i]) >= 0)
                {
                    continue;
                }

                Type found = null;
                for (int t = 0; t < all.Length; t++)
                {
                    if (all[t].Name == listens[i] && all[t].IsValueType && typeof(ICue).IsAssignableFrom(all[t]))
                    {
                        found = all[t];
                        break;
                    }
                }

                if (found != null)
                {
                    types.Add(found);
                }
                else
                {
                    unknown.Add(listens[i]);
                }
            }

            return types;
        }

        private static ISubscription Subscribe(ICueBus bus, Type cueType, CueCounter counter)
        {
            MethodInfo method = typeof(LogroStationsPlayTests).GetMethod(nameof(SubscribeTyped), BindingFlags.NonPublic | BindingFlags.Static);
            return (ISubscription)method.MakeGenericMethod(cueType).Invoke(null, new object[] { bus, counter });
        }

        private static ISubscription SubscribeTyped<T>(ICueBus bus, CueCounter counter) where T : struct, ICue
        {
            string name = typeof(T).Name;
            return bus.Subscribe<T>((in T cue) => counter.Add(name));
        }

        private sealed class CueCounter
        {
            private readonly Dictionary<string, int> _counts = new Dictionary<string, int>();

            public int Total { get; private set; }

            public void Add(string name)
            {
                Total++;
                _counts.TryGetValue(name, out int value);
                _counts[name] = value + 1;
            }

            public string Describe()
            {
                var parts = new List<string>();
                foreach (KeyValuePair<string, int> pair in _counts)
                {
                    parts.Add(pair.Key + " x" + pair.Value);
                }

                return string.Join(", ", parts);
            }
        }
    }
}
