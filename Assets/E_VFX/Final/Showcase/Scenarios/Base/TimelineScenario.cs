// VFXFinal · WP-18 · contrato v1
using System;
using System.Collections.Generic;

namespace DaVinci.VFXFinal.Showcase
{
    /// <summary>
    /// Escenario declarado como línea de tiempo: en <see cref="Build"/> se registran las entidades y se llama a
    /// <see cref="At"/> por cada acción. Reglas:
    /// <list type="bullet">
    /// <item><see cref="At"/> sólo vale dentro de <see cref="Build"/> (si no, InvalidOperationException).</item>
    /// <item>Las acciones corren en orden de tiempo; a igual tiempo, en el orden en que se declararon.</item>
    /// <item><see cref="Tick"/> dispara, una sola vez por vuelta, todo lo que venció (segundos &lt;= loopTime).</item>
    /// <item><see cref="End"/> descarta lo pendiente; <see cref="Begin"/> vuelve a llamar a <see cref="Build"/> con el
    /// contexto nuevo (cada vuelta del loop arranca de cero).</item>
    /// <item><see cref="LastCueSeconds"/> tiene que ser menor que LoopSeconds (lo verifica el test de cada rebanada).</item>
    /// </list>
    /// </summary>
    public abstract class TimelineScenario : IShowcaseScenario
    {
        private static readonly Comparison<TimedAction> ByTime = CompareTimed;

        private readonly List<TimedAction> _actions = new List<TimedAction>();
        private int _next;
        private int _sequence;
        private bool _building;
        private bool _running;

        /// <summary>Contexto de la vuelta en curso (null antes del primer Begin).</summary>
        protected IScenarioContext Context { get; private set; }

        /// <summary>Tiempo de la última acción declarada (0 si no hay ninguna).</summary>
        public float LastCueSeconds { get; private set; }

        /// <summary>Cantidad de acciones declaradas en la vuelta en curso.</summary>
        public int CueCount => _actions.Count;

        /// <summary>Acciones ya disparadas en la vuelta en curso.</summary>
        public int FiredCount => _next;

        /// <summary>Entre Begin y End.</summary>
        public bool IsRunning => _running;

        /// <summary>true si la última acción cae antes del final del loop (false sin contexto).</summary>
        public bool FitsInLoop => Context != null && LastCueSeconds < Context.LoopSeconds;

        /// <summary>Tiempo de la acción número <paramref name="index"/> (ya ordenadas).</summary>
        public float CueSeconds(int index)
        {
            return _actions[index].Seconds;
        }

        public void Begin(IScenarioContext context)
        {
            if (context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            if (_running)
            {
                End();
            }

            Context = context;
            _actions.Clear();
            _next = 0;
            _sequence = 0;
            LastCueSeconds = 0f;

            _building = true;
            try
            {
                Build();
            }
            finally
            {
                _building = false;
            }

            _actions.Sort(ByTime);
            LastCueSeconds = _actions.Count > 0 ? _actions[_actions.Count - 1].Seconds : 0f;
            _running = true;
        }

        public void Tick(float loopTime, float deltaTime)
        {
            if (!_running)
            {
                return;
            }

            while (_next < _actions.Count && _actions[_next].Seconds <= loopTime)
            {
                TimedAction due = _actions[_next];
                _next++;   // antes de ejecutar: si la acción lanza, no se repite
                due.Action();
                if (!_running)
                {
                    return;   // la acción terminó el escenario
                }
            }

            OnTick(loopTime, deltaTime);
        }

        public void TriggerInteraction()
        {
            if (_running)
            {
                OnInteraction();
            }
        }

        public void End()
        {
            if (!_running)
            {
                return;
            }

            _running = false;
            _next = _actions.Count;
            OnEnd();
        }

        /// <summary>Agenda <paramref name="action"/> a los <paramref name="seconds"/> segundos de la vuelta. Sólo dentro de Build.</summary>
        protected void At(float seconds, Action action)
        {
            if (!_building)
            {
                throw new InvalidOperationException(GetType().Name + ": At sólo se puede llamar dentro de Build().");
            }

            if (action == null)
            {
                throw new ArgumentNullException(nameof(action));
            }

            if (float.IsNaN(seconds) || float.IsInfinity(seconds) || seconds < 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(seconds), seconds, "El tiempo de At tiene que ser finito y mayor o igual que 0.");
            }

            _actions.Add(new TimedAction(seconds, _sequence++, action));
        }

        /// <summary>Declara la vuelta: entidades (Context.World) y acciones (<see cref="At"/>).</summary>
        protected abstract void Build();

        /// <summary>Tecla E o clic. Por defecto no hace nada.</summary>
        protected virtual void OnInteraction()
        {
        }

        /// <summary>Cada paso, después de disparar lo vencido (para escenarios con movimiento continuo).</summary>
        protected virtual void OnTick(float loopTime, float deltaTime)
        {
        }

        /// <summary>Al terminar la vuelta (o al reiniciarla).</summary>
        protected virtual void OnEnd()
        {
        }

        private static int CompareTimed(TimedAction a, TimedAction b)
        {
            int byTime = a.Seconds.CompareTo(b.Seconds);
            return byTime != 0 ? byTime : a.Sequence.CompareTo(b.Sequence);
        }

        private readonly struct TimedAction
        {
            public readonly float Seconds;
            public readonly int Sequence;
            public readonly Action Action;

            public TimedAction(float seconds, int sequence, Action action)
            {
                Seconds = seconds;
                Sequence = sequence;
                Action = action;
            }
        }
    }
}
