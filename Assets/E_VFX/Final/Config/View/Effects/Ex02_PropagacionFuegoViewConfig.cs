// VFXFinal · A3 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>Parámetros de la vista de EX-02 (arcos de chispas del contagio) y de cada arco del pool.</summary>
    [CreateAssetMenu(menuName = "VFXFinal/Vistas/EX-02 Fuego que se propaga", fileName = "Ex02_PropagacionFuegoViewConfig")]
    public sealed class Ex02_PropagacionFuegoViewConfig : ScriptableObject
    {
        [Header("Arco")]
        [Tooltip("Segundos que tarda la cabeza del arco en ir del origen al destino (ficha 25: 0,6).")]
        [Min(0.05f)]
        public float ArcSeconds = 0.6f;

        [Tooltip("Altura (m) de la parábola sobre la recta origen-destino, a mitad de camino (ficha 25: 1,5).")]
        [Min(0f)]
        public float ArcHeight = 1.5f;

        [Tooltip("Segundos que el arco sigue alquilado después de llegar, para que la estela se apague.")]
        [Min(0f)]
        public float TailSeconds = 0.9f;

        [Header("Chispas")]
        [Tooltip("Chispas de la estela por metro recorrido por la cabeza.")]
        [Min(0f)]
        public float SparksPerMeter = 14f;

        [Tooltip("Chispas de la ráfaga al salir del origen.")]
        [Min(0)]
        public int LaunchBurst = 10;

        [Tooltip("Chispas de la ráfaga al caer en el destino.")]
        [Min(0)]
        public int ImpactBurst = 16;

        [Tooltip("Vida (s) de las chispas: mínimo y máximo.")]
        public Vector2 SparkLifetime = new Vector2(0.35f, 0.75f);

        [Tooltip("Tamaño (m) de las chispas: mínimo y máximo (LECCIONES L3: que se lean a 13 m).")]
        public Vector2 SparkSize = new Vector2(0.09f, 0.16f);

        [Tooltip("Velocidad (m/s) de las chispas de las ráfagas: mínimo y máximo.")]
        public Vector2 BurstSpeed = new Vector2(1.2f, 3f);

        [Tooltip("Velocidad (m/s) al azar que se suma a las chispas de la estela.")]
        [Min(0f)]
        public float TrailJitter = 0.6f;

        [Tooltip("Fracción de la velocidad de la cabeza que heredan las chispas de la estela.")]
        [Range(0f, 1f)]
        public float InheritVelocity = 0.15f;

        [Tooltip("Paso (s) de la simulación de partículas con el reloj del ámbito.")]
        [Min(0.005f)]
        public float SimulationStep = 1f / 30f;

        [Tooltip("Tope de sub-pasos por cuadro (un cuadro larguísimo descarta el atraso).")]
        [Min(1)]
        public int MaxSubsteps = 8;

        [Header("Pool de arcos")]
        [Tooltip("Arcos creados al iniciar el ámbito.")]
        [Min(0)]
        public int PoolPrewarm = 4;

        [Tooltip("Tope de arcos a la vez (ficha 25: 8). Lleno, se recicla el más viejo.")]
        [Min(1)]
        public int PoolMax = 8;

        [Tooltip("Vida máxima (s) de un arco alquilado (red de seguridad del pool).")]
        [Min(0f)]
        public float PoolMaxLifetime = 3f;

        /// <summary>Ajustes del pool.</summary>
        public PoolSettings Pool => new PoolSettings(PoolPrewarm, PoolMax, OverflowPolicy.RecycleOldest, PoolMaxLifetime);

        /// <summary>Segundos totales de un arco (viaje + estela).</summary>
        public float TotalSeconds => ArcSeconds + TailSeconds;
    }
}
