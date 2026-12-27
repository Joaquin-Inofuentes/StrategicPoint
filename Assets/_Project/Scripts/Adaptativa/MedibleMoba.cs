using UnityEngine;
using SP.Moba;

namespace SP.Adaptativa
{
    // Unico punto que sabe como es la partida MOBA: la lee para el medidor y le pasa las palancas. El MOBA no conoce el controlador.
    public sealed class MedibleMoba : IPartidaMedible
    {
        readonly SimMoba sim;
        readonly System.Func<UnidadHeroe> quien;
        UnidadHeroe yo;
        float vidaPrevia, dano;
        int muertesMias, muertesDelBando, misCaidas, caidasAliadas;

        MedibleMoba(SimMoba sim, System.Func<UnidadHeroe> quien) { this.sim = sim; this.quien = quien; Tomar(quien()); }

        // Lo llama EngancheMoba cuando hay una partida nueva.
        public static MedibleMoba Enganchar(SimMoba sim, System.Func<UnidadHeroe> quien)
        {
            sim.Palancas = new PalancasAdaptativas();
            var m = new MedibleMoba(sim, quien);
            MedidorDeDesempeno.Anotar(m);
            return m;
        }

        // Al relevar, las muertes y la vida del nuevo heroe cuentan desde ahora.
        void Tomar(UnidadHeroe h) { yo = h; vidaPrevia = h.Fraccion; muertesMias = h.Muertes; muertesDelBando = MuertesDelBando(); }

        int MuertesDelBando()
        {
            int n = 0;
            foreach (var h in sim.Heroes) if (h.Bando == yo.Bando) n += h.Muertes;
            return n;
        }

        public string Modo => "moba";

        public bool Leer(out Lectura l)
        {
            l = default;
            if (sim.Ganador.HasValue) return false;
            var actual = quien();
            if (actual != yo) Tomar(actual);
            float vida = yo.Viva ? Mathf.Clamp01(yo.Fraccion) : 0f;
            dano += Mathf.Max(0f, vidaPrevia - vida);   // neto entre muestras: alcanza para saber cuanto castigo recibe
            vidaPrevia = vida;
            int mias = yo.Muertes - muertesMias, delBando = MuertesDelBando();
            misCaidas += mias; caidasAliadas += delBando - muertesDelBando - mias;
            muertesMias = yo.Muertes; muertesDelBando = delBando;
            l = new Lectura { Vida = vida, Recursos = -1f, Caidas = misCaidas, CaidasDeEscuadra = caidasAliadas, DanoRecibido = dano };
            return true;
        }
    }
}
