using SP.Core;
namespace SP.Niveles
{
    // Director de N4 REFINERIA EN LLAMAS. Provisorio: una sola fase (llegar a la zona final); las fases reales las declara el paquete del nivel.
    public sealed class Nivel4_RefineriaEnLlamas : DirectorDeNivelBase
    {
        protected override string ClaveDeNivel => "N4";
        protected override int IdDeProgreso => ProgresoDeNiveles.IdNivel4;
        protected override void DefinirFases() => FaseLlegar("llegar", "LLEGA A LA ZONA", zonaFinal);
    }
}
