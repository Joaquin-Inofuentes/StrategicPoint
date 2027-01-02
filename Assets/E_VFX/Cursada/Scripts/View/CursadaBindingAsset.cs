// VFXFinal · WP-28 · efectos de cursada (U-03)
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.VFX;

namespace DaVinci.VFXFinal.Cursada.View
{
    /// <summary>
    /// Referencias a los assets portados de la cursada (materiales, prefab, VFX) y a las dos features de pantalla
    /// completa agregadas al renderer del juego. Lo crea y lo llena la herramienta del editor
    /// (<c>VFXFinal/Cursada/Instalar</c>) en <c>Assets/E_VFX/Cursada/Resources/VFXF_CursadaBinding.asset</c>; en tiempo de
    /// ejecución se carga con <see cref="Load"/>. Así nada nuestro se guarda en escenas y el código no usa rutas.
    /// </summary>
    public sealed class CursadaBindingAsset : ScriptableObject
    {
        public const string ResourceName = "VFXF_CursadaBinding";

        [Header("Renderer (pasadas de pantalla completa)")]
        [Tooltip("Renderers a los que se agregaron las pasadas (uno por perfil de calidad distinto).")]
        public ScriptableRendererData[] RendererDatas;
        public FullScreenPassRendererFeature[] PixelateFeatures;
        public FullScreenPassRendererFeature[] DitherFeatures;
        public Material PixelateMaterial;
        public Material DitherMaterial;

        [Header("Opacos")]
        public Material SnowGround;
        public Material SnowVehicle;

        [Header("Transparentes")]
        public Material Windshield;
        public Material PatrolLights;
        public Material FogOuter;
        public Material FogInner;
        public Mesh FogDomeMesh;
        public Material Water;

        [Header("Interactivos")]
        public Material OutlineGeometry;
        public Material OutlinePost;
        public Material TracksMaskPreview;
        public VisualEffectAsset TracksEffect;
        public Material WiperMask;

        [Header("Partículas")]
        public Material SnowParticles;
        public GameObject FogParticlesPrefab;

        public static CursadaBindingAsset Load()
        {
            return CursadaRecursos.Cargar<CursadaBindingAsset>(ResourceName);
        }
    }
}
