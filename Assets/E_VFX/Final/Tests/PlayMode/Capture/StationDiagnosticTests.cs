// VFXFinal · INT-3 · contrato v1
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Showcase;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace DaVinci.VFXFinal.Tests.PlayMode
{
    /// <summary>
    /// INT-3 (herramienta de integración, categoría "Diag"): corre una vuelta de cada estación de <c>-vfxStations</c> en
    /// la escena del showcase y anota, con el tiempo del loop, cada hecho de dominio y cada cue despachado en su ámbito,
    /// más las vistas enlazadas. Escribe <c>&lt;vfxOut&gt;\diag_&lt;código&gt;.txt</c>. No falla salvo que no haya estaciones.
    /// </summary>
    [Category("Diag")]
    public sealed class StationDiagnosticTests
    {
        [UnityTest]
        [Timeout(900000)]
        public IEnumerator Diagnose_SelectedStations()
        {
            List<string> only = ShowcaseRun.StationFilter();
            if (only.Count == 0)
            {
                Assert.Ignore("Sin -vfxStations: nada que diagnosticar.");
            }

            string output = ShowcaseRun.OutputDirectory(@"D:\Temp\vfx\out\capturas\int");
            Directory.CreateDirectory(output);
            using (var run = new ShowcaseRun(30))
            {
                yield return run.LoadScene();
                ShowcaseDirector director = run.Director;
                Assert.That(director, Is.Not.Null);
                int done = 0;
                for (int i = 0; i < director.Stations.Count; i++)
                {
                    StationRoot station = director.Stations[i];
                    if (!only.Contains(station.EffectCode ?? string.Empty))
                    {
                        continue;
                    }

                    done++;
                    var text = new StringBuilder();
                    director.SetMode(ShowcaseMode.Single);
                    director.Focus(i);
                    yield return null;
                    station.RestartLoop();
                    Scope scope = station.Composition != null ? station.Composition.Scope : null;
                    text.AppendLine("Estación " + station.EffectCode + " loop " + station.LoopSeconds + " s; escenario "
                        + (station.Scenario != null ? station.Scenario.GetType().Name : "NINGUNO") + "; ámbito "
                        + (scope != null ? "construido" : "NULL") + "; cámaras " + station.ActiveCameras.Count);
                    if (scope != null)
                    {
                        text.AppendLine("Instaladores: " + string.Join(", ", scope.InstalledKeys));
                        scope.DomainDiagnostics.Published += t => text.AppendLine(station.LoopTime.ToString("0.00") + " D " + t.Name);
                        scope.CueDiagnostics.Published += t => text.AppendLine(station.LoopTime.ToString("0.00") + " C " + t.Name);
                    }

                    var views = station.Views != null ? station.Views.GetComponentsInChildren<View.CueViewBehaviour>(true) : new View.CueViewBehaviour[0];
                    for (int v = 0; v < views.Length; v++)
                    {
                        text.AppendLine("Vista " + views[v].GetType().Name + " en " + views[v].name + " activa=" + views[v].isActiveAndEnabled);
                    }

                    int guard = 0;
                    float end = station.LoopSeconds - 0.1f;
                    bool dumped = false;
                    float hero = station.Definition != null ? station.Definition.CaptureAtSeconds : end;
                    while (station.LoopTime < end && guard++ < 2000)
                    {
                        yield return null;
                        run.StepIfManual(director);
                        ShowcaseCaptureTests.TickRender(director.MainCamera, station);
                        if (!dumped && station.LoopTime >= hero)
                        {
                            dumped = true;
                            // INT-3: estado de cada VFX Graph de la estación en el héroe (así se ven los que no simulan).
                            foreach (UnityEngine.VFX.VisualEffect fx in station.GetComponentsInChildren<UnityEngine.VFX.VisualEffect>(true))
                            {
                                text.AppendLine(station.LoopTime.ToString("0.00") + " VFX " + fx.name + " activo=" + fx.isActiveAndEnabled
                                    + " pausa=" + fx.pause + " vivas=" + fx.aliveParticleCount + " culled=" + fx.culled
                                    + " pos=" + fx.transform.position + " asset=" + (fx.visualEffectAsset != null ? fx.visualEffectAsset.name : "null"));
                            }
                        }
                    }

                    text.AppendLine("Errores de consola: " + run.Errors.Count);
                    for (int e = 0; e < run.Errors.Count; e++)
                    {
                        text.AppendLine("  " + run.Errors[e]);
                    }

                    File.WriteAllText(Path.Combine(output, "diag_" + station.EffectCode + ".txt"), text.ToString(), new UTF8Encoding(false));
                }

                Assert.That(done, Is.GreaterThan(0), "Ninguna estación coincide con -vfxStations.");
            }
        }
    }
}
