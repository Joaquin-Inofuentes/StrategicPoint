using SP.Core;
namespace SP.Niveles
{
    // Director de una sola fase (llegar a la zona final). Lo usa el plano provisorio de Dominio hasta que exista DominioDirector.
    public sealed class DirectorDeZonaSimple : DirectorDeNivelBase
    {
        protected override string ClaveDeNivel => "DOMINIO";
        protected override int IdDeProgreso => ProgresoDeNiveles.IdDominio;
        protected override void DefinirFases() => FaseLlegar("llegar", "LLEGÁ A LA ZONA", zonaFinal);
    }
}
