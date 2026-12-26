// VFXFinal · A2 · contrato v1
using DaVinci.VFXFinal.GraphAuthoring;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// EC-04 no tiene grafos propios (el seed declara <c>graphs: []</c>): se arma con los grafos de los efectos que compone
    /// (VFX de PS-04, SH-OP-04 + SGS_CapaSangre, SH-TR-04, SH-EL-03 y los cuatro de SH-EL-01), que generan sus propios
    /// builders. Este builder sólo deja constancia en el registro.
    /// </summary>
    public sealed class Ec04_MuerteSoldadoGraphs : IEffectGraphBuilder
    {
        public string EffectCode => "EC-04";

        public void Build(IGraphBuildContext context)
        {
            context.Log.Info("EC-04: sin grafos propios; compone PS-04, SH-OP-04, SH-TR-04, SH-EL-03 y SH-EL-01.");
        }
    }
}
