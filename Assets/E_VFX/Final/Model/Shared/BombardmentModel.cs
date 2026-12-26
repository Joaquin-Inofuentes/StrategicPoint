// VFXFinal · WP-13B · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Events.Domain.Ports;
using UnityEngine;

namespace DaVinci.VFXFinal.Model
{
    /// <summary>Ajustes de <see cref="BombardmentModel"/>. Un campo en 0 (o el struct sin inicializar) toma el valor por defecto.</summary>
    [Serializable]
    public struct BombardmentSettings
    {
        [Tooltip("Segundos desde el pedido hasta el primer impacto (la bengala marca la zona mientras tanto).")]
        public float FirstImpactDelaySeconds;

        [Tooltip("Anticipación (s) del aviso ShellIncoming respecto del impacto (el silbido).")]
        public float WhistleLeadSeconds;

        [Tooltip("Radio de cada explosión (m).")]
        public float ShellRadius;

        [Tooltip("Potencia de cada explosión (0..1).")]
        [Range(0f, 1f)]
        public float ShellPower01;

        [Tooltip("Color de la bengala que marca la zona.")]
        public SignalColor FlareColor;

        [Tooltip("Segundos que la bengala sigue después del último impacto.")]
        public float FlareTailSeconds;

        [Tooltip("Proyectiles cuando el pedido trae 0 o menos.")]
        public int DefaultShells;

        [Tooltip("Radio del disco (m) cuando el pedido trae 0 o menos.")]
        public float DefaultRadius;

        public static BombardmentSettings CreateDefault()
        {
            return new BombardmentSettings
            {
                FirstImpactDelaySeconds = 2f,
                WhistleLeadSeconds = 1f,
                ShellRadius = 2.5f,
                ShellPower01 = 1f,
                FlareColor = SignalColor.Red,
                FlareTailSeconds = 3f,
                DefaultShells = 5,
                DefaultRadius = 4f,
            };
        }

        /// <summary>Copia con los campos en 0 (o inválidos) reemplazados por los valores por defecto.</summary>
        public BombardmentSettings WithDefaults()
        {
            BombardmentSettings d = CreateDefault();
            BombardmentSettings s = this;
            if (!(s.FirstImpactDelaySeconds > 0f)) s.FirstImpactDelaySeconds = d.FirstImpactDelaySeconds;
            if (!(s.WhistleLeadSeconds > 0f)) s.WhistleLeadSeconds = d.WhistleLeadSeconds;
            if (!(s.ShellRadius > 0f)) s.ShellRadius = d.ShellRadius;
            if (!(s.ShellPower01 > 0f)) s.ShellPower01 = d.ShellPower01;
            if (!(s.FlareTailSeconds > 0f)) s.FlareTailSeconds = d.FlareTailSeconds;
            if (s.DefaultShells <= 0) s.DefaultShells = d.DefaultShells;
            if (!(s.DefaultRadius > 0f)) s.DefaultRadius = d.DefaultRadius;
            s.ShellPower01 = Mathf.Clamp01(s.ShellPower01);
            return s;
        }
    }

    /// <summary>
    /// Bombardeo de zona. Reglas (anexo B, sección 5):
    /// <list type="bullet">
    /// <item>Al recibir <see cref="BombardmentRequested"/> publica primero <see cref="SignalFlareRequested"/> en el
    /// centro (a la altura del suelo), con duración hasta <c>FlareTailSeconds</c> después del último impacto.</item>
    /// <item>Los puntos de impacto salen de un <see cref="XorShiftRandom"/> propio creado con la semilla del pedido
    /// (misma semilla, mismos puntos, sin importar el azar del ámbito), uniformes dentro del disco.</item>
    /// <item>El impacto <c>i</c> (de N) cae a <c>FirstImpactDelay + i · Duration / (N - 1)</c> del pedido; su
    /// <see cref="ShellIncoming"/> sale <c>WhistleLeadSeconds</c> antes (o en el acto si no alcanza el tiempo).</item>
    /// <item><see cref="ExplosionOccurred"/> (tipo Shell) sobre el suelo: altura de
    /// <see cref="ISurfaceProbe.GroundHeightAt"/> y superficie de <see cref="ISurfaceProbe.SurfaceAt"/>, consultadas
    /// en el momento del impacto; normal hacia arriba.</item>
    /// <item><c>ShellIndex</c> crece en todo el ámbito (dos bombardeos superpuestos no repiten índice).</item>
    /// </list>
    /// Usa sólo el <see cref="IScheduler"/>; al liberarse cancela lo pendiente.
    /// </summary>
    public sealed class BombardmentModel : IDisposable
    {
        private readonly IDomainBus _domain;
        private readonly IScheduler _scheduler;
        private readonly ISurfaceProbe _surface;
        private readonly BombardmentSettings _settings;
        private readonly ISubscription _subscription;
        private readonly List<IScheduledCall> _calls = new List<IScheduledCall>();
        private int _nextShellIndex;
        private bool _disposed;

        public BombardmentModel(IDomainBus domain, IScheduler scheduler, ISurfaceProbe surface, BombardmentSettings settings)
        {
            _domain = domain ?? throw new ArgumentNullException(nameof(domain));
            _scheduler = scheduler ?? throw new ArgumentNullException(nameof(scheduler));
            _surface = surface ?? throw new ArgumentNullException(nameof(surface));
            _settings = settings.WithDefaults();
            _subscription = _domain.Subscribe<BombardmentRequested>(OnBombardmentRequested);
        }

        public BombardmentSettings Settings => _settings;

        /// <summary>Llamadas agendadas que todavía no corrieron (avisos y explosiones).</summary>
        public int PendingCount
        {
            get
            {
                int pending = 0;
                for (int i = 0; i < _calls.Count; i++)
                {
                    if (_calls[i].IsPending)
                    {
                        pending++;
                    }
                }

                return pending;
            }
        }

        /// <summary>
        /// Puntos de impacto (XZ; Y = centro) de un pedido: los mismos que usa el modelo. Determinista por semilla.
        /// </summary>
        public static void ImpactPoints(Vector3 center, float radius, int shells, int seed, List<Vector3> output)
        {
            if (output == null)
            {
                throw new ArgumentNullException(nameof(output));
            }

            output.Clear();
            var random = new XorShiftRandom(seed);
            for (int i = 0; i < shells; i++)
            {
                float r = radius * Mathf.Sqrt(random.Value01());
                float angle = random.Value01() * 2f * Mathf.PI;
                output.Add(new Vector3(center.x + Mathf.Cos(angle) * r, center.y, center.z + Mathf.Sin(angle) * r));
            }
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _subscription.Dispose();
            for (int i = 0; i < _calls.Count; i++)
            {
                _calls[i].Cancel();
            }

            _calls.Clear();
        }

        private void OnBombardmentRequested(in BombardmentRequested request)
        {
            if (_disposed)
            {
                return;
            }

            PruneFinishedCalls();
            int shells = request.Shells > 0 ? request.Shells : _settings.DefaultShells;
            float radius = request.Radius > 0f ? request.Radius : _settings.DefaultRadius;
            float duration = request.DurationSeconds > 0f ? request.DurationSeconds : 0f;
            float spacing = shells > 1 ? duration / (shells - 1) : 0f;
            float lastImpact = _settings.FirstImpactDelaySeconds + spacing * (shells - 1);

            Vector3 center = request.Center;
            Vector3 flarePosition = new Vector3(center.x, _surface.GroundHeightAt(center), center.z);
            _domain.Publish(new SignalFlareRequested(flarePosition, _settings.FlareColor, lastImpact + _settings.FlareTailSeconds));

            var points = new List<Vector3>(shells);
            ImpactPoints(center, radius, shells, request.Seed, points);
            for (int i = 0; i < shells; i++)
            {
                float impactAt = _settings.FirstImpactDelaySeconds + spacing * i;
                var shell = new Shell(this, _nextShellIndex++, points[i], impactAt);
                float warnAt = impactAt - _settings.WhistleLeadSeconds;
                _calls.Add(_scheduler.After(warnAt > 0f ? warnAt : 0f, shell.Warn));
                _calls.Add(_scheduler.After(impactAt, shell.Impact));
            }
        }

        private void PruneFinishedCalls()
        {
            for (int i = _calls.Count - 1; i >= 0; i--)
            {
                if (!_calls[i].IsPending)
                {
                    _calls.RemoveAt(i);
                }
            }
        }

        private Vector3 OnGround(Vector3 point)
        {
            return new Vector3(point.x, _surface.GroundHeightAt(point), point.z);
        }

        /// <summary>Un proyectil: guarda sus datos para los dos llamados agendados (aviso e impacto).</summary>
        private sealed class Shell
        {
            private readonly BombardmentModel _owner;
            private readonly int _index;
            private readonly Vector3 _point;
            private readonly float _impactAt;
            private float _warnedAt = -1f;

            internal Shell(BombardmentModel owner, int index, Vector3 point, float impactAt)
            {
                _owner = owner;
                _index = index;
                _point = point;
                _impactAt = impactAt;
                Warn = OnWarn;
                Impact = OnImpact;
            }

            internal Action Warn { get; }

            internal Action Impact { get; }

            private void OnWarn()
            {
                float lead = _owner._settings.WhistleLeadSeconds;
                _warnedAt = _impactAt - lead > 0f ? _impactAt - lead : 0f;
                float secondsToImpact = _impactAt - _warnedAt;
                _owner._domain.Publish(new ShellIncoming(_index, _owner.OnGround(_point), secondsToImpact,
                    _owner._settings.ShellRadius));
            }

            private void OnImpact()
            {
                Vector3 ground = _owner.OnGround(_point);
                SurfaceKind surface = _owner._surface.SurfaceAt(ground);
                _owner._domain.Publish(new ExplosionOccurred(ExplosionKind.Shell, ground, Vector3.up,
                    _owner._settings.ShellRadius, _owner._settings.ShellPower01, surface));
            }
        }
    }
}
