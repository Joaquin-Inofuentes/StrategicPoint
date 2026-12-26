// VFXFinal · WP-29 · contrato v2-SP
#if !VFXF_SIN_METRICAS
using System;
using System.IO;
using DaVinci.VFXFinal.Settings.Performance;
using global::SP.Actors;
using global::SP.Combat;
using global::SP.Core;
using global::SP.Operacion;
using global::SP.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DaVinci.VFXFinal.Integration.SP.Bootstrap
{
    /// <summary>
    /// El recorrido determinista del arnés <c>-vfxmetrics</c> (anexo F SP, 6.1), como máquina de estados sin bucle propio
    /// (I-7: la avanza <see cref="SpMetricsHarness"/> una vez por cuadro):
    /// <list type="number">
    /// <item>espera 2 s y carga <c>SC_Operacion</c> por el mismo camino que el menú (<c>SceneLoader.Cargar</c>), midiendo
    /// cuánto tarda en aparecer el director (incluye el armado del puente si está encendido);</item>
    /// <item>asienta: modo prueba de partidas, modo dios sin velocidad ×2, cinemáticas cortadas, salto al objetivo del tramo
    /// (1 Cuarteles, 4 Ruta embarcado en el tanque, 5 Ciudad), sin vsync ni tope de cuadros;</item>
    /// <item>calienta <c>-vfxmetrics-espera</c> s (8 por defecto);</item>
    /// <item>mide <c>-vfxmetrics-seg</c> s (30) mientras provoca la carga fija de <see cref="LoadSchedule"/> en un anillo
    /// alrededor del jugador;</item>
    /// <item>escribe <c>vfxmetrics_&lt;tramo&gt;_&lt;modo&gt;_r&lt;n&gt;.json</c>, <c>.csv</c> y <c>_cuadros.csv</c> y termina.</item>
    /// </list>
    /// <para><b>Cambia el estado del juego a propósito</b> (salta de objetivo, dispara, tira granadas): por eso sólo existe con
    /// el argumento y nunca en el puente. La regla I-4 lo excluye por nombre (parche PED-W29-01 a
    /// <c>ArchitectureTests.Integracion.cs</c>). Se puede sacar del build definiendo <c>VFXF_SIN_METRICAS</c>.</para>
    /// </summary>
    public sealed class SpMetricsRoute : IDisposable
    {
        public const string OperationScene = "SC_Operacion";

        private const float BootSeconds = 2f;
        private const float LoadTimeoutSeconds = 150f;
        private const float SeatSeconds = 1.5f;

        private readonly MetricsArguments _args;
        private readonly LoadSchedule _load;
        private readonly SpFrameSampler _sampler;
        private Phase _phase = Phase.Boot;
        private float _phaseStart = float.NaN;
        private float _loadStart;
        private double _loadSeconds = -1d;
        private int _explosions;
        private int _shots;
        private int _degradationPeak;

        public SpMetricsRoute(MetricsArguments args)
        {
            _args = args ?? throw new ArgumentNullException(nameof(args));
            _load = new LoadSchedule(args.MeasureSeconds, args.LoadScale);
            _sampler = new SpFrameSampler(args.MeasureSeconds + 5f, new SpVfxCounters());
        }

        private enum Phase
        {
            Boot,
            Loading,
            Seat,
            Warmup,
            Measure,
            Done,
        }

        /// <summary>Qué está haciendo (para el log).</summary>
        public string Status { get; private set; } = "esperando";

        /// <summary>true cuando terminó (bien o con error): el arnés cierra el juego.</summary>
        public bool Finished => _phase == Phase.Done;

        /// <summary>Carpeta donde escribió (o va a escribir).</summary>
        public string OutputDirectory => string.IsNullOrEmpty(_args.OutputDirectory)
            ? Path.Combine(Application.persistentDataPath, "vfxmetrics")
            : _args.OutputDirectory;

        /// <summary>Un paso por cuadro. <paramref name="now"/>: <c>Time.realtimeSinceStartup</c>.</summary>
        public void Tick(float now, float unscaledDeltaSeconds)
        {
            if (float.IsNaN(_phaseStart))
            {
                _phaseStart = now;
            }

            float t = now - _phaseStart;
            switch (_phase)
            {
                case Phase.Boot:
                    if (t >= BootSeconds)
                    {
                        _loadStart = now;
                        if (SceneManager.GetActiveScene().name != OperationScene)
                        {
                            SceneLoader.Cargar(OperationScene);
                        }

                        Enter(Phase.Loading, now, "cargando " + OperationScene);
                    }

                    break;
                case Phase.Loading:
                    if (OperacionDirector.Instancia != null && SceneManager.GetActiveScene().name == OperationScene)
                    {
                        _loadSeconds = now - _loadStart;
                        Seat();
                        Enter(Phase.Seat, now, "asentando en el objetivo " + _args.Objective);
                    }
                    else if (now - _loadStart > LoadTimeoutSeconds)
                    {
                        Finish("ERROR: " + OperationScene + " no cargó en " + LoadTimeoutSeconds + " s");
                    }

                    break;
                case Phase.Seat:
                    SkipCinematics();
                    if (t >= SeatSeconds)
                    {
                        Enter(Phase.Warmup, now, "calentando " + _args.WarmupSeconds + " s");
                    }

                    break;
                case Phase.Warmup:
                    SkipCinematics();
                    if (t >= _args.WarmupSeconds)
                    {
                        SpBridgeHost host = SpBridgeBootstrap.Host;
                        _sampler.Counters.SetRoot(host != null ? host.transform : null);
                        _sampler.Begin(now);
                        Enter(Phase.Measure, now, "midiendo " + _args.MeasureSeconds + " s");
                    }

                    break;
                case Phase.Measure:
                    Provoke(t);
                    _sampler.Frame(unscaledDeltaSeconds, now);
                    ReportDegradationLevel(BridgeDegradationLevel());
                    if (t >= _args.MeasureSeconds)
                    {
                        Write();
                        Finish("listo");
                    }

                    break;
            }
        }

        /// <summary>Nivel de degradación más alto visto (lo informa quien tenga el gobernador; 0 si no hay).</summary>
        public void ReportDegradationLevel(int level)
        {
            if (level > _degradationPeak)
            {
                _degradationPeak = level;
            }
        }

        /// <summary>Nivel actual del gobernador del puente mientras se mide (PED-W29-02, G3-08); 0 sin puente o sin gobernador.</summary>
        private static int BridgeDegradationLevel()
        {
            SpBridgeHost host = SpBridgeBootstrap.Host;
            SpPerformanceGovernor performance = host != null && host.Parts != null ? host.Parts.Performance : null;
            return performance != null ? performance.Governor.Level : 0;
        }

        public void Dispose()
        {
            _sampler.Dispose();
        }

        private void Enter(Phase phase, float now, string status)
        {
            _phase = phase;
            _phaseStart = now;
            Status = status;
            Debug.Log("[VFXMETRICS] " + _args.Segment + " " + _args.Mode + ": " + status);
        }

        private void Finish(string status)
        {
            _phase = Phase.Done;
            Status = status;
            Debug.Log("[VFXMETRICS] " + _args.Segment + " " + _args.Mode + ": " + status);
        }

        private void Seat()
        {
            OperacionDirector d = OperacionDirector.Instancia;
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;   // sin tope: se mide el costo real de cada cuadro (como MetricasDeBuild)
            PartidaGuardada.ModoPrueba = true;
            ModoDios.VelocidadActiva = false;
            ModoDios.Poner(true);
            SkipCinematics();
            int index = Mathf.Clamp(_args.Objective, 1, OperacionDirector.Orden.Length) - 1;
            d.SaltarA(OperacionDirector.Orden[index], true, 0);
            if (OperacionDirector.Orden[index] == FaseOperacion.Huir && !d.EnTanque)
            {
                d.Embarcar();
            }
        }

        private static void SkipCinematics()
        {
            if (CinematicaDeRapel.Activa)
            {
                CinematicaDeRapel.Saltar();
            }

            if (CinematicaDeOperacion.Activa)
            {
                CinematicaDeOperacion.Saltar();
            }
        }

        private void Provoke(float t)
        {
            PlayerInputDriver driver = PlayerInputDriver.Activo;
            Soldier me = driver != null && driver.Brain != null ? driver.Brain.Current : null;
            if (me == null)
            {
                return;
            }

            Vector3 center = me.transform.position;
            int explosionsDue = _load.ExplosionsDue(t);
            while (_explosions < explosionsDue)
            {
                LoadSchedule.RingOffset(_explosions, 8f, 4f, out float x, out float z);
                Granada.Lanzar(center + new Vector3(x, 2.5f, z), Vector3.down * 1.5f, me);
                _explosions++;
            }

            int shotsDue = _load.ShotsDue(t);
            while (_shots < shotsDue)
            {
                LoadSchedule.RingOffset(_shots + 1000, 6f, 1.5f, out float x, out float z);
                Vector3 target = center + new Vector3(x, 0f, z);
                Vector3 eyes = center + Vector3.up * 1.5f;
                Vector3 dir = target - eyes;
                if (dir.sqrMagnitude < 0.01f)
                {
                    dir = me.transform.forward;
                }

                dir.Normalize();
                Vector3 muzzle = target - dir * 3f;
                if (me.Weapon != null)
                {
                    me.Weapon.TryFire(muzzle, dir, 0f, muzzle);
                }

                _shots++;
            }
        }

        private void Write()
        {
            PerfRun run = _sampler.End(_args.Segment, _args.Mode, PerfRun.SourceBuild, _args.Repetition);
            run.LoadSeconds = _loadSeconds;
            run.Explosions = _explosions;
            run.Shots = _shots;
            run.DegradationLevelMax = _degradationPeak;
            run.Notes = "objetivo " + _args.Objective + "; carga " + _args.LoadScale.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)
                + (SpBridgeBootstrap.IsRunning ? "; puente armado" : "; puente apagado");
            string dir = OutputDirectory;
            string stem = "vfxmetrics_" + _args.Segment.ToLowerInvariant() + "_" + _args.Mode + "_r" + _args.Repetition;
            try
            {
                Directory.CreateDirectory(dir);
                File.WriteAllText(Path.Combine(dir, stem + ".json"), PerfReportFormat.RunToJson(run) + "\n");
                File.WriteAllText(Path.Combine(dir, stem + ".csv"), PerfReportFormat.CsvHeader + "\n" + PerfReportFormat.ToCsvRow(run) + "\n");
                File.WriteAllText(Path.Combine(dir, stem + "_cuadros.csv"), _sampler.FramesCsv());
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[VFXMETRICS] no se pudo escribir en " + dir + ": " + exception.Message);
            }

            Debug.Log("[VFXMETRICS] " + PerfReportFormat.CsvHeader + "\n[VFXMETRICS] " + PerfReportFormat.ToCsvRow(run));
        }
    }
}
#endif
