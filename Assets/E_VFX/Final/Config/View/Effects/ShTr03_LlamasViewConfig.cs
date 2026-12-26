// VFXFinal · A3 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>Parámetros de la vista de SH-TR-03 (llamas en tarjetas cruzadas) y de cada tarjeta del pool.</summary>
    [CreateAssetMenu(menuName = "VFXFinal/Vistas/SH-TR-03 Llamas", fileName = "ShTr03_LlamasViewConfig")]
    public sealed class ShTr03_LlamasViewConfig : ScriptableObject
    {
        [Header("Pool de tarjetas")]
        [Tooltip("Tarjetas creadas al iniciar el ámbito.")]
        [Min(0)]
        public int PoolPrewarm = 8;

        [Tooltip("Tope de tarjetas (ficha: 32). Lleno, se recicla la más vieja.")]
        [Min(1)]
        public int PoolMax = 32;

        [Tooltip("Vida máxima de un alquiler (s); 0 = sin tope (las llamas de nodos pueden durar todo el loop).")]
        [Min(0f)]
        public float PoolMaxLifetimeSeconds = 0f;

        [Header("Llama")]
        [Tooltip("Segundos que tarda una llama en aparecer.")]
        [Min(0.01f)]
        public float FadeInSeconds = 0.4f;

        [Tooltip("Segundos que tarda una llama en apagarse.")]
        [Min(0.01f)]
        public float FadeOutSeconds = 0.8f;

        [Tooltip("Constante de tiempo (s) con la que la intensidad dibujada sigue a la del último FlameCue.")]
        [Min(0.01f)]
        public float IntensitySmoothSeconds = 0.25f;

        [Tooltip("Escala de la tarjeta (M_Llama_Cruz mide 1 m de alto) por metro del Size del cue.")]
        [Min(0.01f)]
        public float ScalePerSize = 1f;

        [Tooltip("Alto mínimo (m) de una llama, aunque el cue pida menos.")]
        [Min(0.01f)]
        public float MinSize = 0.25f;

        [Header("Viento")]
        [Tooltip("true: la vista escribe _VFX_Viento* en cada tarjeta (showcase). false: los pone WindGlobalsView.")]
        public bool WindPerRenderer = true;

        [Tooltip("Constante de tiempo (s) con la que el viento dibujado sigue al último WindCue.")]
        [Min(0.01f)]
        public float WindSmoothSeconds = 0.5f;

        [Tooltip("Cambio mínimo de un valor para volver a escribir la tarjeta.")]
        [Min(0f)]
        public float MinWriteStep = 0.002f;

        /// <summary>Ajustes del pool a partir de los campos de arriba.</summary>
        public PoolSettings Pool => new PoolSettings(PoolPrewarm, PoolMax, OverflowPolicy.RecycleOldest, PoolMaxLifetimeSeconds);
    }
}
