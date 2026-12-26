// VFXFinal · WP-29 · contrato v2-SP
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using DaVinci.VFXFinal.Integration.SP.Checks;
using DaVinci.VFXFinal.Integration.SP.Rendimiento;
using DaVinci.VFXFinal.Settings;
using DaVinci.VFXFinal.Settings.Performance;
using SP.Core;
using SP.Operacion;
using UnityEngine;

namespace SP.EditorTools
{
    // VFXFinal (WP-29): check de misión de rendimiento indicativo (anexo F SP, 4.4, Bug880a: "20 s en Bosque 1 y en Ciudad 5,
    // encendido y apagado; diferencia de p95 dentro del doble del presupuesto"). Se agrega la Ruta (objetivo 4) para cubrir los
    // tres tramos del presupuesto. Otro archivo de la misma clase parcial (no se edita ninguno de StrategicPoint ni de WP-18).
    //
    //   Bug880a = efectos encendidos (modo "todos" de WP-18): recorre Cuarteles, Ruta y Ciudad; en cada uno espera 8 s y mide 20 s
    //             con la carga determinista de LoadSchedule (mitad del estrés: 15 granadas y 100 disparos por tramo, en un
    //             anillo alrededor del jugador). Criterios: cuadros suficientes y cupos del perfil efectivo (Q1..Q4).
    //   Bug880b = la integración apagada (SpIntegrationSwitch.SetOverride(false) al empezar, igual que -vfxoff) con el MISMO
    //             recorrido y la misma carga; al final lee lo que dejó Bug880a y compara tramo a tramo con el presupuesto del
    //             Editor (tiempos al doble; basura y memoria informativas). FALLA si se pasa el presupuesto.
    //
    // Correr SIEMPRE juntos y en ese orden:  return SP.EditorTools.ChecksBugs065.CorrerLista("Bug880a,Bug880b");
    // o con el arrancador de WP-18:  correr_checks.ps1 -Lista Bug880a,Bug880b
    // Salida: D:\Temp\vfx\out\perf\editor\ (Bug880a_<tramo>.json/.csv/_cuadros.csv, Bug880b_..., Bug880_comparacion.json/.csv/.md).
    public static partial class ChecksBugs065
    {
        static readonly int[] VfxObjetivosDeRendimiento = { 1, 4, 5 };

        // Horas después de las cuales la medición de Bug880a se considera vieja para comparar (informativo).
        const double VfxHorasDeVigenciaDe880a = 6d;

        static IEnumerator Bug880a() { return VfxRendimiento("Bug880a", true); }

        static IEnumerator Bug880b() { return VfxRendimiento("Bug880b", false); }

        static IEnumerator VfxRendimiento(string check, bool encendido)
        {
            if (!Application.isPlaying) { Fin("FALLO el editor no esta en Play"); yield break; }
            var d = OperacionDirector.Instancia;
            if (d == null) { Fin("FALLO no hay OperacionDirector (SC_Operacion)"); yield break; }
            SubidaDeBug.Habilitada = false;
            VfxReiniciarContadores();
            var s = new VfxSesionDeCheck(check);
            vfxSesion = s;
            int errores0 = erroresDeConsola;
            if (!encendido) SpIntegrationSwitch.SetOverride(false);   // como -vfxoff: desarma el puente y no lo vuelve a armar
            float segundos = VfxRendimientoArchivos.SegundosDeMedicionEditor;
            var sampler = new SpFrameSampler(segundos + 5f, new SpVfxCounters());
            var corridas = new List<PerfRun>();
            bool enganchado = false;

            foreach (int objetivo in VfxObjetivosDeRendimiento)
            {
                MetricsArguments.TrySegment(objetivo.ToString(CultureInfo.InvariantCulture), out string tramo, out _);
                string r = OperacionPrueba.Arrancar(objetivo);
                if (r.StartsWith("ERROR", StringComparison.Ordinal))
                {
                    s.Agregar(new VfxCriterio("A-" + tramo, false, "Arrancar(" + objetivo + "): " + r));
                    continue;
                }

                ModoDios.Poner(true);
                if (d.Fase == FaseOperacion.Huir && !d.EnTanque) d.Embarcar();
                foreach (var x in VfxEsperar(VfxRendimientoArchivos.SegundosDeEspera)) yield return x;
                if (!enganchado)
                {
                    enganchado = true;
                    s.Enganchar();
                    s.MarcarBase();
                    VfxCriterioDeModo(s);
                }

                SpBridgeHost host = SpBridgeBootstrap.Host;
                sampler.Counters.SetRoot(host != null ? host.transform : null);
                var carga = new LoadSchedule(segundos, VfxRendimientoArchivos.CargaDeMedicion);
                int explosiones = 0, disparos = 0;
                float t0 = Time.realtimeSinceStartup;
                sampler.Begin(t0);
                while (Time.realtimeSinceStartup - t0 < segundos)
                {
                    float t = Time.realtimeSinceStartup - t0;
                    Vector3 c = VfxPosicionDelJugador();
                    for (int due = carga.ExplosionsDue(t); explosiones < due; explosiones++)
                    {
                        LoadSchedule.RingOffset(explosiones, 8f, 4f, out float ex, out float ez);
                        VfxGranadaSobre(c + new Vector3(ex, 0f, ez));
                    }

                    for (int due = carga.ShotsDue(t); disparos < due; disparos++)
                    {
                        LoadSchedule.RingOffset(disparos + 1000, 6f, 1.5f, out float sx, out float sz);
                        VfxDisparo(c + new Vector3(sx, 0f, sz));
                    }

                    VfxActualizar();
                    yield return null;
                    sampler.Frame(Time.unscaledDeltaTime, Time.realtimeSinceStartup);
                }

                PerfRun corrida = sampler.End(tramo, encendido ? PerfRun.ModeOn : PerfRun.ModeOff, PerfRun.SourceEditor, 1);
                corrida.Explosions = explosiones;
                corrida.Shots = disparos;
                corrida.Notes = "objetivo " + objetivo + "; fase " + d.Fase + (SpBridgeBootstrap.IsRunning ? "; puente armado" : "; puente apagado");
                corridas.Add(corrida);
                VfxRendimientoArchivos.EscribirCorrida(check, corrida, sampler.FramesCsv());
                s.Medir("p95_" + tramo, corrida.Frames.P95Ms);
                s.Medir("p99_" + tramo, corrida.Frames.P99Ms);
                s.Medir("particulasMax_" + tramo, corrida.OurParticlesMax);
                VfxCapturar();
            }

            sampler.Dispose();
            foreach (var x in VfxEsperar(VfxCriterios.SegundosDeCola)) yield return x;   // cola tranquila antes de medir la limpieza (como VfxMision)
            QualityProfile perfil = SpSettingsHub.Service != null ? SpSettingsHub.Service.EffectiveQuality : QualityProfile.High;
            QualityQuotas cupos = QualityQuotaTable.For(perfil);
            if (encendido)
            {
                foreach (PerfRun c in corridas)
                {
                    s.Agregar(new VfxCriterio("V1-" + c.Segment, c.Frames.Count >= PerformanceBudget.DefaultMinimumFrames,
                        c.Frames.Count + " cuadros medidos (mínimo " + PerformanceBudget.DefaultMinimumFrames + "); " + c.Frames));
                    var cuposDelTramo = new BudgetVerdict(c.Segment);
                    PerformanceBudgetEvaluator.AddQuotaChecks(cuposDelTramo, c.PeakUsage, cupos);
                    VfxCopiarCriterios(s, cuposDelTramo, "perfil " + perfil);
                }
            }
            else
            {
                SpIntegrationSwitch.ClearOverride();
                VfxCompararCon880a(s, corridas, cupos);
            }

            VfxMedirContadores(s);
            string titulo = encendido ? "rendimiento, efectos encendidos (3 tramos)" : "rendimiento, integración apagada y comparación con Bug880a";
            string linea = s.Cerrar(titulo, erroresDeConsola - errores0, encendido);
            s.Dispose(); vfxSesion = null;
            Fin(linea);
        }

        // Lee las corridas de Bug880a, compara tramo a tramo con el presupuesto del Editor y escribe Bug880_comparacion.*.
        static void VfxCompararCon880a(VfxSesionDeCheck s, List<PerfRun> apagadas, QualityQuotas cupos)
        {
            List<PerfRun> encendidas = VfxRendimientoArchivos.Leer(VfxRendimientoArchivos.Carpeta("editor"), "Bug880a_", out List<string> problemas);
            if (encendidas.Count == 0)
            {
                s.Agregar(new VfxCriterio("C0", false, "no hay mediciones de Bug880a para comparar (correr \"Bug880a,Bug880b\" en ese orden)"
                    + (problemas.Count > 0 ? ": " + string.Join("; ", problemas) : string.Empty)));
                return;
            }

            PerformanceBudget presupuesto = PerformanceBudget.ForEditor();
            var veredictos = new List<BudgetVerdict>();
            var todas = new List<PerfRun>();
            foreach (PerfRun off in apagadas)
            {
                PerfRun on = PerfConsolidation.Find(encendidas, off.Segment, PerfRun.ModeOn);
                double horas = VfxRendimientoArchivos.HorasDesde("Bug880a", off.Segment);
                s.Agregar(new VfxCriterio("E-" + off.Segment, horas <= VfxHorasDeVigenciaDe880a,
                    "medición encendida de hace " + (double.IsInfinity(horas) ? "∞" : horas.ToString("0.0", CultureInfo.InvariantCulture)) + " h (vigencia "
                    + VfxHorasDeVigenciaDe880a + " h)", true));
                BudgetVerdict v = PerformanceBudgetEvaluator.Compare(on, off, presupuesto, cupos);
                veredictos.Add(v);
                if (on != null) todas.Add(on);
                todas.Add(off);
                VfxCopiarCriterios(s, v, "presupuesto del Editor");
            }

            string md = VfxRendimientoArchivos.EscribirInforme(VfxRendimientoArchivos.Carpeta("editor"), "Bug880_comparacion",
                "Rendimiento indicativo en el Editor (Bug880a contra Bug880b)", presupuesto, todas, veredictos, cupos);
            s.Medir("tramosComparados", veredictos.Count);
            if (md != null) Debug.Log("[VFXFinal] Comparación de rendimiento: " + md);
        }

        // Pasa los criterios del presupuesto a los del check, con el tramo en el identificador (P1-Ciudad, Q2-Ruta...).
        static void VfxCopiarCriterios(VfxSesionDeCheck s, BudgetVerdict v, string contexto)
        {
            foreach (BudgetCheck c in v.Checks)
            {
                s.Agregar(new VfxCriterio(c.Id + "-" + v.Segment, c.Ok, c.Detail + " [" + contexto + "]", c.Informative));
            }
        }
    }
}
