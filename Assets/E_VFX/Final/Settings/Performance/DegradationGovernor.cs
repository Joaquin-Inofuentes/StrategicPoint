// VFXFinal · WP-29 · contrato v2-SP
using System;

namespace DaVinci.VFXFinal.Settings.Performance
{
    /// <summary>
    /// Degradación escalonada automática, pura (sin reloj de Unity): recibe el tiempo de cada cuadro y, de vez en cuando,
    /// el uso de lo nuestro; cada <see cref="DegradationGovernorSettings.WindowSeconds"/> evalúa la ventana:
    /// <list type="bullet">
    /// <item><b>sobre el presupuesto</b> si el p95 de la ventana pasa <c>FrameBudgetMs</c> o el uso pasa algún cupo por más
    /// de <c>QuotaOverflowRatio</c>: con <c>WindowsToDegrade</c> seguidas sube un nivel;</item>
    /// <item><b>holgada</b> si el p95 queda debajo de presupuesto × <c>RecoverRatio</c> y el uso entra en los cupos: con
    /// <c>WindowsToRecover</c> seguidas baja un nivel;</item>
    /// <item>entre dos cambios espera <c>CooldownSeconds</c> (histéresis: no oscila).</item>
    /// </list>
    /// No asigna memoria por cuadro (los arreglos se crean una vez). Si una ventana trae más cuadros que el arreglo, los de
    /// más cuentan para el tiempo pero no para el p95 (con 2048 cuadros por ventana de 1 s alcanza hasta 2000 cps).
    /// </summary>
    public sealed class DegradationGovernor
    {
        public const int WindowCapacity = 2048;

        private readonly float[] _window = new float[WindowCapacity];
        private readonly float[] _scratch = new float[WindowCapacity];
        private int _count;
        private float _elapsed;
        private int _over;
        private int _under;
        private float _cooldown;
        private QuotaUsage _windowUsage;
        private QualityQuotas _baseQuotas;

        public DegradationGovernor(DegradationGovernorSettings settings, in QualityQuotas baseQuotas)
        {
            Settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _baseQuotas = baseQuotas;
        }

        /// <summary>Cambió el nivel (nuevo nivel).</summary>
        public event Action<int> LevelChanged;

        public DegradationGovernorSettings Settings { get; private set; }

        /// <summary>Nivel actual (0 = sin degradar).</summary>
        public int Level { get; private set; }

        /// <summary>Nivel más alto alcanzado desde el último <see cref="Reset"/>.</summary>
        public int PeakLevel { get; private set; }

        public DegradationStep Step => DegradationLadder.At(Level);

        /// <summary>p95 de la última ventana evaluada (0 si todavía ninguna).</summary>
        public float LastWindowP95Ms { get; private set; }

        /// <summary>Uso máximo de la última ventana evaluada.</summary>
        public QuotaUsage LastWindowUsage { get; private set; }

        /// <summary>Ventanas evaluadas desde el último <see cref="Reset"/>.</summary>
        public int WindowsEvaluated { get; private set; }

        /// <summary>Cupos del perfil sin degradar.</summary>
        public QualityQuotas BaseQuotas => _baseQuotas;

        /// <summary>Cupos con el nivel actual aplicado.</summary>
        public QualityQuotas EffectiveQuotas => _baseQuotas.Scaled(Step);

        /// <summary>Cambió el perfil o los ajustes del jugador: nuevos cupos base (el nivel se conserva).</summary>
        public void SetBaseQuotas(in QualityQuotas quotas)
        {
            _baseQuotas = quotas;
        }

        /// <summary>Nuevos parámetros (por ejemplo, otro perfil). La ventana en curso se descarta.</summary>
        public void SetSettings(DegradationGovernorSettings settings)
        {
            Settings = settings ?? throw new ArgumentNullException(nameof(settings));
            ClearWindow();
        }

        /// <summary>Un cuadro más (ms, sin escala). Valores no finitos o no positivos se ignoran.</summary>
        public void AddFrame(float frameMs)
        {
            if (float.IsNaN(frameMs) || float.IsInfinity(frameMs) || frameMs <= 0f)
            {
                return;
            }

            if (_count < WindowCapacity)
            {
                _window[_count++] = frameMs;
            }

            _elapsed += frameMs * 0.001f;
            if (_elapsed >= Settings.WindowSeconds)
            {
                EvaluateWindow();
            }
        }

        /// <summary>Uso medido de lo nuestro (se toma el máximo de la ventana).</summary>
        public void ObserveUsage(in QuotaUsage usage)
        {
            _windowUsage = _windowUsage.Max(usage);
        }

        /// <summary>Vuelve a nivel 0 sin avisar (al armar un ámbito nuevo).</summary>
        public void Reset()
        {
            Level = 0;
            PeakLevel = 0;
            _over = 0;
            _under = 0;
            _cooldown = 0f;
            WindowsEvaluated = 0;
            LastWindowP95Ms = 0f;
            LastWindowUsage = default;
            ClearWindow();
        }

        private void EvaluateWindow()
        {
            float seconds = _elapsed;
            float p95 = 0f;
            if (_count > 0)
            {
                Array.Copy(_window, _scratch, _count);
                Array.Sort(_scratch, 0, _count);
                p95 = FrameStatsCalculator.Percentile(_scratch, _count, 0.95f);
            }

            LastWindowP95Ms = p95;
            LastWindowUsage = _windowUsage;
            WindowsEvaluated++;
            // Contra los cupos BASE (el techo del plan), no los degradados: si no, cada escalón achicaría el cupo, el
            // mismo uso lo desbordaría y la escalera se dispararía sola hasta el mínimo.
            float ratio = _windowUsage.WorstRatio(_baseQuotas);
            ClearWindow();

            _cooldown = Math.Max(0f, _cooldown - seconds);
            bool over = p95 > Settings.FrameBudgetMs || ratio > Settings.QuotaOverflowRatio;
            bool relaxed = p95 < Settings.FrameBudgetMs * Settings.RecoverRatio && ratio <= 1f;
            if (over)
            {
                _over++;
                _under = 0;
                if (_over >= Settings.WindowsToDegrade && _cooldown <= 0f && Level < DegradationLadder.MaxLevel)
                {
                    ChangeLevel(Level + 1);
                }
            }
            else if (relaxed)
            {
                _under++;
                _over = 0;
                if (_under >= Settings.WindowsToRecover && _cooldown <= 0f && Level > 0)
                {
                    ChangeLevel(Level - 1);
                }
            }
            else
            {
                _over = 0;
                _under = 0;
            }
        }

        private void ChangeLevel(int level)
        {
            Level = level;
            if (level > PeakLevel)
            {
                PeakLevel = level;
            }

            _over = 0;
            _under = 0;
            _cooldown = Settings.CooldownSeconds;
            LevelChanged?.Invoke(level);
        }

        private void ClearWindow()
        {
            _count = 0;
            _elapsed = 0f;
            _windowUsage = default;
        }
    }
}
