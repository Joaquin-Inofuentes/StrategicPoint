// VFXFinal · WP-25 · contrato v2-SP
using DaVinci.VFXFinal.Bridge;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;

namespace DaVinci.VFXFinal.Integration.SP.Effects
{
    /// <summary>
    /// Punto de extensión del armado de la integración (parche de WP-25 a <c>SpRootFactory</c>, PED-W25-02): un componente
    /// del prefab <c>VFXF_SpRoot</c> que lo implementa participa del armado sin que <c>Bootstrap/</c> conozca los efectos.
    /// Orden de llamadas, una vez por armado:
    /// <list type="number">
    /// <item><see cref="CreateSurfaceClassifier"/>: clasificador de superficies desde datos (PED-W12-05); null = el de código.</item>
    /// <item><see cref="DecorateTuning"/>: envuelve el <c>IEffectTuning</c> que se registra como puerto (capa de tramo).</item>
    /// <item><see cref="BeforeBuild"/>: agrega instaladores y vistas antes de <c>SceneCompositionRoot.Build</c>.</item>
    /// <item><see cref="AfterBuild"/>: agrega partes (adaptadores, sondas, oyentes) al <c>SpBridgeParts</c> del anfitrión.</item>
    /// </list>
    /// Una extensión que falla se saltea con aviso; el resto del armado sigue.
    /// </summary>
    public interface ISpBridgeExtension
    {
        SurfaceClassifier CreateSurfaceClassifier();

        IEffectTuning DecorateTuning(IEffectTuning inner, SpCheckEffectsMode mode, string sceneName);

        void BeforeBuild(SpExtensionBuild build);

        void AfterBuild(SpExtensionAttach attach);
    }
}
