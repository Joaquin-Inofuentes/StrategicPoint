namespace SP.Rts
{
    public enum TipoDeCursor { Normal, Mover, Atacar, Cubrir, Entrar, Patrullar, Reunion, NoSePuede }

    public struct ContextoDeCursor
    {
        public bool HayUnidades, HayInfanteria, SobreElHud, Enemigo, PuedeEntrar, SobreRoca, FueraDelMapa, PuedeConstruir;
        public ModoDeClic Modo;
    }

    // Que dice el cursor segun lo elegido y lo que hay debajo. Sin Unity.
    public static class CursorPorObjetivo
    {
        public static TipoDeCursor De(in ContextoDeCursor x)
        {
            if (x.SobreElHud) return TipoDeCursor.Normal;
            if (x.Modo == ModoDeClic.Reunion) return TipoDeCursor.Reunion;
            if (!x.HayUnidades) return TipoDeCursor.Normal;
            if (x.Modo == ModoDeClic.Construir) return x.PuedeConstruir ? TipoDeCursor.Mover : TipoDeCursor.NoSePuede;
            if (x.FueraDelMapa) return TipoDeCursor.NoSePuede;
            if (x.Modo == ModoDeClic.Patrullar) return x.SobreRoca ? TipoDeCursor.NoSePuede : TipoDeCursor.Patrullar;
            if (x.Modo == ModoDeClic.AtacarMover || x.Enemigo) return TipoDeCursor.Atacar;
            if (x.PuedeEntrar) return TipoDeCursor.Entrar;
            if (x.SobreRoca) return x.HayInfanteria ? TipoDeCursor.Cubrir : TipoDeCursor.NoSePuede;
            return TipoDeCursor.Mover;
        }
    }
}
