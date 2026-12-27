using UnityEngine;
using SP.Moba;

namespace SP.Adaptativa
{
    // Unico punto que sabe como es la partida MOBA: la lee para el medidor y le pasa las palancas. El MOBA no conoce el controlador.
    public sealed class MedibleMoba : IPartidaMedible
    {
        readonly SimMoba sim;
        readonly UnidadHeroe yo;
        float vidaPrevia, dano;

        MedibleMoba(SimMoba sim, UnidadHeroe yo) { this.sim = sim; this.yo = yo; vidaPrevia = yo.Fraccion; }

        // Lo llama JuegoMoba al armar la partida.
        public static MedibleMoba Enganchar(SimMoba sim, UnidadHeroe yo)
        {
            sim.Palancas = new PalancasAdaptativas();
            var m = new MedibleMoba(sim, yo);
            MedidorDeDesempeno.Anotar(m);
            return m;
        }

        public string Modo => "moba";

        public bool Leer(out Lectura l)
        {
            l = default;
            if (sim.Ganador.HasValue) return false;
            float vida = yo.Viva ? Mathf.Clamp01(yo.Fraccion) : 0f;
            dano += Mathf.Max(0f, vidaPrevia - vida);   // neto entre muestras: alcanza para saber cuanto castigo recibe
            vidaPrevia = vida;
            int aliadas = 0;
            foreach (var h in sim.Heroes) if (h != yo && h.Bando == yo.Bando) aliadas += h.Muertes;
            l = new Lectura { Vida = vida, Recursos = -1f, Caidas = yo.Muertes, CaidasDeEscuadra = aliadas, DanoRecibido = dano };
            return true;
        }
    }
}
