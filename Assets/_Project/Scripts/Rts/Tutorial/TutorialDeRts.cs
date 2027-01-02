using SP.UI.Modos;

namespace SP.Rts
{
    // Como se entra: la lista de mapas del RTS en el menu, con TUTORIAL primero, y la marca de que se pidio.
    public static class TutorialDeRts
    {
        public const string IdDeMapa = "tutorial", Nombre = "TUTORIAL";

        // Queda puesta para que REINICIAR repita el tutorial; cualquier otro mapa la apaga.
        public static bool Pedido;
        // En red nunca: la sala entra a la escena sin pasar por la lista y podria heredar la marca.
        public static bool Para(RtsControles c) => Pedido && !((SP.Presentation.IAnfitrionDePausa)c).EnRed;

        public static Mapa[] MapasDelMenu()
        {
            var lista = new Mapa[RtsMapa.Nombres.Length + 1];
            lista[0] = Ficha(IdDeMapa, Nombre, 0, true);
            for (int i = 0; i < RtsMapa.Nombres.Length; i++)
                lista[i + 1] = Ficha(CatalogoDeModos.Id(RtsMapa.Nombres[i]), CatalogoDeModos.Tildes(RtsMapa.Nombres[i]), i, false);
            return lista;
        }

        static Mapa Ficha(string id, string nombre, int mapa, bool tutorial)
            => new Mapa { Id = id, Nombre = nombre, Escena = RtsDirector.Escena, Preparar = () => { Pedido = tutorial; RtsAjustes.Mapa = mapa; } };
    }
}
