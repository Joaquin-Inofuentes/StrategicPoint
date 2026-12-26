// VFXFinal · visibilidad en el juego · contrato v2-SP
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace DaVinci.VFXFinal.Integration.SP.Effects
{
    /// <summary>
    /// Material propio del juego para un pase de pantalla. El renderer de efectos es el mismo que usa el showcase, así que la
    /// copia de juego se pone mientras vive la vista (va en el prefab <c>_SP</c> del efecto) y al salir se repone el original.
    /// Lo llena <c>SpVisibilityBuilder</c>.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SpPassMaterialOverride : MonoBehaviour
    {
        [SerializeField] private ScriptableRendererData rendererData;
        [SerializeField] private string featureName;
        [SerializeField] private Material material;

        private FullScreenPassRendererFeature _feature;
        private Material _original;

        public string FeatureName => featureName;

        public Material Material => material;

        public void Configure(ScriptableRendererData data, string passFeatureName, Material gameMaterial)
        {
            rendererData = data;
            featureName = passFeatureName;
            material = gameMaterial;
        }

        private void OnEnable()
        {
            if (rendererData == null || material == null)
            {
                return;
            }

            for (int i = 0; i < rendererData.rendererFeatures.Count; i++)
            {
                if (rendererData.rendererFeatures[i] is FullScreenPassRendererFeature feature && feature.name == featureName)
                {
                    if (feature.passMaterial != material)
                    {
                        _feature = feature;
                        _original = feature.passMaterial;
                        feature.passMaterial = material;
                    }

                    return;
                }
            }

            Debug.LogWarning("[VFXFinal] " + name + ": no está el pase '" + featureName + "' en " + rendererData.name + ".");
        }

        private void OnDisable()
        {
            if (_feature != null && _feature.passMaterial == material)
            {
                _feature.passMaterial = _original;
            }

            _feature = null;
            _original = null;
        }
    }
}
