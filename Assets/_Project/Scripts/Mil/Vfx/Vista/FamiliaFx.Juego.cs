using SP.Mil.Fx.Modelo;
using SP.Vfx;

namespace SP.Mil.Fx.Vista
{
    // fase: 0..1 dentro de la Duracion del paso; se llama una vez por tajada (ver FamiliaFx.Tajadas).
    public interface IReproductorFx { void Paso(VfxNucleo n, FichaFx f, PasoFx p, in PedidoFx pedido, float fase); }

    // La unica parte de la familia que necesita el motor (el arnes sin Unity no la compila).
    public abstract partial class FamiliaFx : IReproductorFx
    {
        public void Paso(VfxNucleo n, FichaFx f, PasoFx p, in PedidoFx pedido, float fase) => Pintar(LienzoNucleo.De(n), f, p, pedido, fase);
    }
}
