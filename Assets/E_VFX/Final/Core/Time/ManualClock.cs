// VFXFinal · WP-10 · contrato v1
using System;

namespace DaVinci.VFXFinal.Core
{
    /// <summary>
    /// Reloj que avanza sólo cuando se lo pide. Lo usan los tests y el loop de cada estación (el ámbito lo avanza
    /// con el delta del cuadro y puede pausarlo). El tiempo se acumula en doble precisión para que un loop largo
    /// no acumule error de redondeo.
    /// </summary>
    public sealed class ManualClock : IClock
    {
        private double _elapsed;

        public float Time { get; private set; }

        public float DeltaTime { get; private set; }

        public int Frame { get; private set; }

        /// <summary>Avanza <paramref name="deltaTime"/> segundos (finito y &gt;= 0; 0 es un cuadro en pausa) y suma un cuadro.</summary>
        public void Advance(float deltaTime)
        {
            if (float.IsNaN(deltaTime) || float.IsInfinity(deltaTime) || deltaTime < 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(deltaTime), deltaTime,
                    "ManualClock.Advance necesita un delta finito y mayor o igual que 0.");
            }

            _elapsed += deltaTime;
            Time = (float)_elapsed;
            DeltaTime = deltaTime;
            Frame++;
        }

        /// <summary>Vuelve a tiempo 0, delta 0 y cuadro 0.</summary>
        public void Reset()
        {
            _elapsed = 0d;
            Time = 0f;
            DeltaTime = 0f;
            Frame = 0;
        }
    }
}
