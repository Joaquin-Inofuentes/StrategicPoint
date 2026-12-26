// VFXFinal · WP-13 · contrato v2-SP
using System;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Materials
{
    /// <summary>
    /// <c>MaterialSwapTable</c> del anexo B SP, 6 y anexo E SP, 3.1: pares "original → nuestro" de un sector. Los
    /// materiales nuestros se generan por herramienta (no los crea el puente) y referencian las texturas del juego. Si
    /// <see cref="EffectCode"/> no está vacío, la tabla sólo se aplica con ese efecto encendido (viento SH-TR-01,
    /// degradación SH-OP-01, quemado SH-OP-03) y se restaura al apagarlo. Las tablas reales son de WP-25; WP-13 entrega
    /// sólo la mínima de prueba.
    /// </summary>
    [CreateAssetMenu(fileName = "VFXF_MaterialSwap", menuName = "VFXFinal/StrategicPoint/Tabla de materiales")]
    public sealed class MaterialSwapTable : ScriptableObject
    {
        [Tooltip("Escena del sector (SC_Operacion_Cuarteles, SC_Operacion_Ruta, SC_Operacion_Ciudad) o escena principal.")]
        [SerializeField] private string sectorScene = string.Empty;

        [Tooltip("Código del efecto que la necesita (vacío = siempre que la integración esté encendida).")]
        [SerializeField] private string effectCode = string.Empty;

        [Tooltip("Pares original → nuestro.")]
        [SerializeField] private MaterialSwapPair[] pairs = Array.Empty<MaterialSwapPair>();

        public string SectorScene => sectorScene ?? string.Empty;

        public string EffectCode => effectCode ?? string.Empty;

        public int Count => pairs != null ? pairs.Length : 0;

        public MaterialSwapPair PairAt(int index) => pairs[index];

        /// <summary>true si la tabla corresponde a <paramref name="sceneName"/>.</summary>
        public bool AppliesTo(string sceneName)
        {
            return string.Equals(SectorScene, sceneName, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Para builders y pruebas: reemplaza los datos.</summary>
        public void Configure(string sector, string effect, MaterialSwapPair[] newPairs)
        {
            sectorScene = sector ?? string.Empty;
            effectCode = effect ?? string.Empty;
            pairs = newPairs ?? Array.Empty<MaterialSwapPair>();
        }
    }
}
