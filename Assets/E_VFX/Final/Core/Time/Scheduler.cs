// VFXFinal · WP-10 · contrato v1
using System;
using System.Collections.Generic;

namespace DaVinci.VFXFinal.Core
{
    /// <summary>
    /// Planificador sobre un <see cref="IClock"/> (anexo B, 2.2). Reglas:
    /// <list type="bullet">
    /// <item><see cref="Tick"/> ejecuta las acciones vencidas (vencimiento &lt;= <c>clock.Time</c>) en orden de
    /// vencimiento; a igual vencimiento, en orden de alta.</item>
    /// <item>Una acción agendada durante un Tick (por otra acción) no se ejecuta en ese mismo Tick, salvo que ya
    /// esté vencida por más de un cuadro (vencimiento &lt; <c>clock.Time - deltaTime</c>). Así un <c>After(0)</c>
    /// dentro de una acción corre en el cuadro siguiente (nunca en bucle) y una cadena atrasada se pone al día.</item>
    /// <item>Lo que se agenda desde una acción en curso toma como base el vencimiento de esa acción (tiempo virtual),
    /// no el reloj: las cadenas de <c>After</c> no acumulan deriva aunque el cuadro llegue tarde. Fuera de una
    /// acción, la base es <c>clock.Time</c>.</item>
    /// <item><c>Every</c> se reprograma desde su vencimiento anterior (sin deriva).</item>
    /// <item>Una excepción en una acción se registra con <c>ILog.Error</c> y no corta a las demás.</item>
    /// <item>Tope de seguridad: 10000 ejecuciones por Tick; si se supera, <c>ILog.Error</c> y el resto queda para
    /// el Tick siguiente.</item>
    /// </list>
    /// El ámbito llama primero al reloj y después a <see cref="Tick"/>, con el mismo delta.
    /// </summary>
    public sealed class Scheduler : IScheduler, ITickable
    {
        private const int MaxCallsPerTick = 10000;

        private readonly IClock _clock;
        private readonly ILog _log;
        private readonly List<Call> _calls = new List<Call>();   // ordenada por (Due, Sequence)
        private long _nextSequence;
        private int _tickId;
        private bool _ticking;
        private Call _executing;

        public Scheduler(IClock clock, ILog log)
        {
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _log = log ?? throw new ArgumentNullException(nameof(log));
        }

        /// <summary>Llamadas pendientes (incluye un <c>Every</c> que se esté ejecutando y no se haya cancelado).</summary>
        public int PendingCount => _calls.Count + (_executing != null && _executing.IsPending ? 1 : 0);

        public IScheduledCall After(float seconds, Action action)
        {
            return Schedule(seconds, 0d, action, nameof(seconds));
        }

        public IScheduledCall Every(float intervalSeconds, Action action)
        {
            if (!(intervalSeconds > 0f) || float.IsInfinity(intervalSeconds))
            {
                throw new ArgumentOutOfRangeException(nameof(intervalSeconds), intervalSeconds,
                    "Every necesita un intervalo finito y mayor que 0.");
            }

            return Schedule(intervalSeconds, intervalSeconds, action, nameof(intervalSeconds));
        }

        public void CancelAll()
        {
            for (int i = 0; i < _calls.Count; i++)
            {
                _calls[i].MarkFinished();
            }

            _calls.Clear();
            _executing?.MarkFinished();
        }

        public void Tick(float deltaTime)
        {
            if (_ticking)
            {
                _log.Error("Scheduler: se llamó a Tick desde una acción agendada; se ignora esa llamada.");
                return;
            }

            _ticking = true;
            _tickId++;
            double now = _clock.Time;
            double frame = deltaTime > 0f ? deltaTime : 0d;   // NaN o negativo: 0
            int executed = 0;
            try
            {
                while (true)
                {
                    int index = FindNextDue(now, now - frame);
                    if (index < 0)
                    {
                        break;
                    }

                    if (executed == MaxCallsPerTick)
                    {
                        _log.Error("Scheduler: se ejecutaron " + MaxCallsPerTick
                            + " acciones en un solo Tick; el resto queda para el próximo (¿una acción que se reagenda sin pausa?).");
                        break;
                    }

                    executed++;
                    Call call = _calls[index];
                    _calls.RemoveAt(index);
                    Run(call);
                }
            }
            finally
            {
                _ticking = false;
                _executing = null;
            }
        }

        private int FindNextDue(double now, double lateLimit)
        {
            for (int i = 0; i < _calls.Count; i++)
            {
                Call call = _calls[i];
                if (call.Due > now)
                {
                    return -1;   // la lista está ordenada: no hay más vencidas
                }

                // Lo agendado en este mismo Tick espera al siguiente, salvo que esté atrasado más de un cuadro.
                if (call.ScheduledTick != _tickId || call.Due < lateLimit)
                {
                    return i;
                }
            }

            return -1;
        }

        private void Run(Call call)
        {
            bool repeating = call.Interval > 0d;
            if (!repeating)
            {
                call.MarkFinished();
            }

            _executing = call;
            try
            {
                call.Action();
            }
            catch (Exception exception)
            {
                _log.Error("Scheduler: una acción agendada lanzó una excepción; se sigue con las demás. " + exception);
            }
            finally
            {
                _executing = null;
            }

            if (repeating && call.IsPending)
            {
                call.Due += call.Interval;
                call.Sequence = _nextSequence++;
                call.ScheduledTick = _tickId;
                Insert(call);
            }
        }

        private Call Schedule(float delay, double interval, Action action, string parameterName)
        {
            if (action == null)
            {
                throw new ArgumentNullException(nameof(action));
            }

            if (float.IsNaN(delay) || float.IsInfinity(delay))
            {
                throw new ArgumentOutOfRangeException(parameterName, delay, "El tiempo debe ser un número finito.");
            }

            if (delay < 0f)
            {
                delay = 0f;
            }

            double baseTime = _executing != null ? _executing.Due : _clock.Time;
            var call = new Call(this, action, baseTime + delay, interval, _nextSequence++, _ticking ? _tickId : -1);
            Insert(call);
            return call;
        }

        private void Insert(Call call)
        {
            int low = 0;
            int high = _calls.Count;
            while (low < high)
            {
                int middle = (low + high) >> 1;
                Call other = _calls[middle];
                if (other.Due < call.Due || (other.Due == call.Due && other.Sequence < call.Sequence))
                {
                    low = middle + 1;
                }
                else
                {
                    high = middle;
                }
            }

            _calls.Insert(low, call);
        }

        private void Remove(Call call)
        {
            int index = _calls.IndexOf(call);
            if (index >= 0)
            {
                _calls.RemoveAt(index);
            }
        }

        private sealed class Call : IScheduledCall
        {
            internal readonly Action Action;
            internal readonly double Interval;
            internal double Due;
            internal long Sequence;
            internal int ScheduledTick;

            private readonly Scheduler _owner;
            private bool _pending = true;

            internal Call(Scheduler owner, Action action, double due, double interval, long sequence, int scheduledTick)
            {
                _owner = owner;
                Action = action;
                Due = due;
                Interval = interval;
                Sequence = sequence;
                ScheduledTick = scheduledTick;
            }

            public bool IsPending => _pending;

            public void Cancel()
            {
                if (!_pending)
                {
                    return;
                }

                _pending = false;
                _owner.Remove(this);
            }

            internal void MarkFinished()
            {
                _pending = false;
            }
        }
    }
}
