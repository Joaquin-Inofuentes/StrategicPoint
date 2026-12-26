using SP.Core;
namespace SP.Niveles
{
    // Director de N5 LA ANTENA. Provisorio: una sola fase (llegar a la zona final); las fases reales las declara el paquete del nivel.
    public sealed class Nivel5_LaAntena : DirectorDeNivelBase
    {
        protected override string ClaveDeNivel => "N5";
        protected override int IdDeProgreso => ProgresoDeNiveles.IdNivel5;
        protected override void DefinirFases() => FaseLlegar("llegar", "LLEGA A LA ZONA", zonaFinal);
    }
}
