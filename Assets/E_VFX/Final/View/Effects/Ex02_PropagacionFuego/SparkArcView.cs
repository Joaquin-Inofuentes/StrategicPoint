// VFXFinal · A3 · contrato v1
using DaVinci.VFXFinal.Config.View;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// Un arco de chispas del pool de EX-02: un ParticleSystem (Shuriken) cuya "cabeza" viaja por una parábola del nodo
    /// origen al destino en <c>ArcSeconds</c>, soltando chispas por metro recorrido (la estela) y con una ráfaga al
    /// salir y otra al caer. Lo alquila <see cref="Ex02_PropagacionFuegoView"/> y lo lanza con <see cref="Launch"/>.
    /// <list type="bullet">
    /// <item>Todo avanza con el reloj del ámbito: la cabeza por el tiempo acumulado y las partículas con
    /// <c>ParticleSystem.Simulate</c> en sub-pasos fijos (nada de tiempo de Unity: se pausa con la estación y se repite
    /// igual con la misma semilla). Las chispas se emiten a mano (<c>Emit</c>) con el azar del ámbito.</item>
    /// <item>Después de llegar sigue <c>TailSeconds</c> para que la estela se apague; recién ahí
    /// <see cref="IsFinished"/> lo devuelve al pool. <c>ResetCue</c> lo termina ya y borra las partículas.</item>
    /// </list>
    /// </summary>
    public sealed class SparkArcView : CueViewBehaviour, IPooledView
    {
        [SerializeField] private Ex02_PropagacionFuegoViewConfig config = null;
        [Tooltip("Sistema de chispas (espacio de mundo, sin emisión propia: las emite esta vista).")]
        [SerializeField] private ParticleSystem sparks = null;

        private bool _rented;
        private bool _launched;
        private bool _arrived;
        private bool _finished;
        private float _elapsed;
        private float _emitCarry;
        private Vector3 _from;
        private Vector3 _to;
        private Vector3 _head;

        /// <summary>Sube en cada alquiler: el manager detecta que un arco reciclado ya no es el suyo.</summary>
        public int Generation { get; private set; }

        /// <summary>Posición actual de la cabeza del arco (mundo).</summary>
        public Vector3 HeadPosition => _head;

        /// <summary>Avance de la cabeza (0 al salir, 1 al llegar).</summary>
        public float Progress01 => config != null ? Mathf.Clamp01(_elapsed / config.ArcSeconds) : 0f;

        /// <summary>true desde que la cabeza llegó al destino.</summary>
        public bool HasArrived => _arrived;

        /// <summary>true mientras el arco está lanzado y no terminó (viaje + estela).</summary>
        public bool IsFlying => _rented && _launched && !_finished;

        /// <summary>Chispas emitidas en este lanzamiento (estela + ráfagas).</summary>
        public int EmittedCount { get; private set; }

        /// <summary>Chispas vivas ahora.</summary>
        public int AliveCount => sparks != null ? sparks.particleCount : 0;

        public bool IsFinished => _finished || !_rented;

        /// <summary>Config asignada.</summary>
        public Ex02_PropagacionFuegoViewConfig Config => config;

        /// <summary>Para builders.</summary>
        public void Configure(Ex02_PropagacionFuegoViewConfig viewConfig, ParticleSystem system)
        {
            config = viewConfig;
            sparks = system;
        }

        /// <summary>Punto de la parábola: recta de <paramref name="from"/> a <paramref name="to"/> más una panza de
        /// <paramref name="height"/> metros a mitad de camino (4·h·t·(1-t)).</summary>
        public static Vector3 ArcPoint(Vector3 from, Vector3 to, float height, float t01)
        {
            float t = Mathf.Clamp01(t01);
            return Vector3.Lerp(from, to, t) + new Vector3(0f, 4f * height * t * (1f - t), 0f);
        }

        protected override void OnBind()
        {
            if (sparks == null)
            {
                sparks = GetComponentInChildren<ParticleSystem>(true);
            }

            if (config == null || sparks == null)
            {
                Context.Log.Error(name + ": SparkArcView sin config o sin ParticleSystem.");
            }

            ResetSystem();
        }

        protected override void OnReset()
        {
            // ResetCue: el arco se termina ya (sin estela) y el pool lo recoge en el próximo Tick.
            if (_rented)
            {
                _finished = true;
            }

            ResetSystem();
        }

        protected override void OnUnbind()
        {
            ResetSystem();
        }

        public void OnRent()
        {
            Generation++;
            _rented = true;
            _launched = false;
            _arrived = false;
            _finished = false;
            _elapsed = 0f;
            _emitCarry = 0f;
            EmittedCount = 0;
            ResetSystem();
        }

        public void OnReturn()
        {
            // Puede llegar con la vista desenlazada (cierre del ámbito): sin Context.
            _rented = false;
            _launched = false;
            _arrived = false;
            _finished = false;
            ResetSystem();
        }

        /// <summary>Lanza el arco alquilado de <paramref name="from"/> a <paramref name="to"/> (mundo).</summary>
        public void Launch(Vector3 from, Vector3 to)
        {
            if (!_rented || config == null)
            {
                return;
            }

            _from = from;
            _to = to;
            _head = from;
            _elapsed = 0f;
            _emitCarry = 0f;
            _launched = true;
            _arrived = false;
            _finished = false;
            transform.position = from;
            Burst(from, config.LaunchBurst, (to - from).normalized);
        }

        private void Update()
        {
            if (!IsBound)
            {
                return;
            }

            Advance(Context.Clock.DeltaTime);
        }

        /// <summary>Avanza cabeza, estela y partículas <paramref name="deltaTime"/> segundos del ámbito (Update; público para tests).</summary>
        public void Advance(float deltaTime)
        {
            if (!IsFlying || config == null || !(deltaTime > 0f))
            {
                return;
            }

            float step = Mathf.Max(0.005f, config.SimulationStep);
            int steps = Mathf.CeilToInt(deltaTime / step - 1e-4f);
            steps = Mathf.Clamp(steps, 1, Mathf.Max(1, config.MaxSubsteps));
            float sub = deltaTime / steps;
            for (int i = 0; i < steps && !_finished; i++)
            {
                StepOnce(sub);
            }
        }

        private void StepOnce(float dt)
        {
            _elapsed += dt;
            float t = Mathf.Clamp01(_elapsed / config.ArcSeconds);
            Vector3 previous = _head;
            if (!_arrived)
            {
                _head = ArcPoint(_from, _to, config.ArcHeight, t);
                transform.position = _head;
                EmitTrail(previous, _head, dt);
                if (t >= 1f)
                {
                    _arrived = true;
                    Burst(_to, config.ImpactBurst, Vector3.up);
                }
            }

            if (sparks != null)
            {
                sparks.Simulate(dt, false, false, false);
            }

            if (_elapsed >= config.TotalSeconds)
            {
                _finished = true;
                ResetSystem();
            }
        }

        private void EmitTrail(Vector3 a, Vector3 b, float dt)
        {
            float distance = Vector3.Distance(a, b);
            if (!(distance > 0f) || !IsBound)
            {
                return;
            }

            _emitCarry += distance * config.SparksPerMeter;
            int count = Mathf.FloorToInt(_emitCarry);
            _emitCarry -= count;
            Vector3 headVelocity = (b - a) / Mathf.Max(dt, 1e-4f);
            for (int k = 0; k < count; k++)
            {
                Vector3 position = Vector3.Lerp(a, b, (k + 1f) / count);
                Vector3 velocity = headVelocity * config.InheritVelocity + RandomDirection() * config.TrailJitter;
                Emit(position, velocity);
            }
        }

        private void Burst(Vector3 position, int count, Vector3 bias)
        {
            if (!IsBound)
            {
                return;
            }

            for (int i = 0; i < count; i++)
            {
                Vector3 direction = (RandomDirection() + bias * 0.6f + Vector3.up * 0.4f).normalized;
                float speed = Context.Random.Range(config.BurstSpeed.x, config.BurstSpeed.y);
                Emit(position, direction * speed);
            }
        }

        private void Emit(Vector3 position, Vector3 velocity)
        {
            EmittedCount++;
            if (sparks == null)
            {
                return;
            }

            var emit = new ParticleSystem.EmitParams
            {
                position = position,
                velocity = velocity,
                startLifetime = Context.Random.Range(config.SparkLifetime.x, config.SparkLifetime.y),
                startSize = Context.Random.Range(config.SparkSize.x, config.SparkSize.y),
                applyShapeToPosition = false,
            };
            sparks.Emit(emit, 1);
        }

        private Vector3 RandomDirection()
        {
            // Dirección al azar del ámbito (determinista); evita el vector nulo.
            var v = new Vector3(Context.Random.Range(-1f, 1f), Context.Random.Range(-1f, 1f), Context.Random.Range(-1f, 1f));
            return v.sqrMagnitude > 1e-6f ? v.normalized : Vector3.up;
        }

        private void ResetSystem()
        {
            if (sparks == null)
            {
                return;
            }

            sparks.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            sparks.Clear(false);
            sparks.Simulate(0f, false, true, false);   // t = 0 y en pausa: lo avanza StepOnce
        }
    }
}
