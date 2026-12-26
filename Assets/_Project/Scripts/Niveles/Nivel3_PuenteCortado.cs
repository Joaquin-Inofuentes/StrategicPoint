using SP.Core;
namespace SP.Niveles
{
    // Director de N3 PUENTE CORTADO. Provisorio: una sola fase (llegar a la zona final); las fases reales las declara el paquete del nivel.
    public sealed class Nivel3_PuenteCortado : DirectorDeNivelBase
    {
        protected override string ClaveDeNivel => "N3";
        protected override int IdDeProgreso => ProgresoDeNiveles.IdNivel3;
        protected override void DefinirFases() => FaseLlegar("llegar", "LLEGA A LA ZONA", zonaFinal);
    }
}
