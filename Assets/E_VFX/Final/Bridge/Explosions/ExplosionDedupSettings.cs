// VFXFinal · WP-12 · contrato v2-SP
namespace DaVinci.VFXFinal.Bridge
{
    /// <summary>Ventanas y distancias de ExplosionDeduper y EnvironmentHitCorrelator.</summary>
    public readonly struct ExplosionDedupSettings
    {
        /// <summary>Dos avisos a menos de este tiempo (s) y de <see cref="MergeDistance"/> son la misma explosión.</summary>
        public readonly float MergeWindow;

        /// <summary>Distancia (m) para unir dos avisos. Granada.cs explota a 0,15 m de donde avisa.</summary>
        public readonly float MergeDistance;

        /// <summary>
        /// Tiempo (s) que se recuerda una explosión publicada para reconocer su eco EnvironmentHitEvent(Ground), que
        /// puede llegar varios cuadros tarde cuando Projectile difiere los efectos por presupuesto (bug #80 del juego).
        /// </summary>
        public readonly float EchoWindow;

        /// <summary>Distancia (m) entre el punto del eco y el centro de la explosión. El juego usa el mismo punto.</summary>
        public readonly float EchoDistance;

        /// <summary>Radio (m) para una explosión de proyectil deducida del eco (el evento no trae radio).</summary>
        public readonly float InferredRadius;

        /// <summary>Fuerza (0..1) para una explosión de proyectil deducida del eco.</summary>
        public readonly float InferredPower01;

        /// <summary>Lugares reservados para avisos del cuadro y explosiones recientes (crecen si hace falta).</summary>
        public readonly int Capacity;

        public ExplosionDedupSettings(
            float mergeWindow, float mergeDistance, float echoWindow, float echoDistance, float inferredRadius,
            float inferredPower01, int capacity)
        {
            MergeWindow = mergeWindow;
            MergeDistance = mergeDistance;
            EchoWindow = echoWindow;
            EchoDistance = echoDistance;
            InferredRadius = inferredRadius;
            InferredPower01 = inferredPower01;
            Capacity = capacity;
        }

        /// <summary>Valores para StrategicPoint.</summary>
        public static ExplosionDedupSettings Standard()
        {
            return new ExplosionDedupSettings(0.25f, 2.0f, 1.5f, 0.75f, 4.5f, 0.7f, 32);
        }
    }
}
