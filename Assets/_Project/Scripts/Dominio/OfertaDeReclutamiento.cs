using System;
using System.Collections.Generic;
using SP.Combat;
using SP.Tropa;

namespace SP.Dominio
{
    public enum SeccionDeTienda { Tropa, Escuadras, Vehiculos, Apoyo }

    // Hacia donde van los refuerzos elegidos: cambia que conviene ofrecer primero.
    public enum DestinoDeCompra { Conmigo, PuntoPropio, PuntoAjeno }

    // Que se ofrece segun lo seleccionado (seccion y destino). Pura: la usan el HUD, los pilotos y las pruebas.
    public static class OfertaDeReclutamiento
    {
        public static readonly SeccionDeTienda[] Secciones = (SeccionDeTienda[])Enum.GetValues(typeof(SeccionDeTienda));
        public static readonly string[] Nombres = { "TROPA", "ESCUADRAS", "VEHICULOS", "APOYO" };
        public const int MinimoPorSeccion = 4, Recomendados = 2;

        public static SeccionDeTienda SeccionDe(CategoriaDeCompra c) => c == CategoriaDeCompra.Escuadra ? SeccionDeTienda.Escuadras
            : c == CategoriaDeCompra.Vehiculo ? SeccionDeTienda.Vehiculos
            : c == CategoriaDeCompra.Apoyo || c == CategoriaDeCompra.Torreta ? SeccionDeTienda.Apoyo : SeccionDeTienda.Tropa;

        // Los primeros 'Recomendados' de cada fila encabezan la lista. Defender pide armas fijas; atacar, romper lineas; acompanar, equilibrio.
        static readonly TipoDeCompra[][] preferencias =
        {
            new[] { TipoDeCompra.Fusilero, TipoDeCompra.Medico, TipoDeCompra.EscuadraPatrulla, TipoDeCompra.EscuadraAsalto,
                TipoDeCompra.VehiculoLigero, TipoDeCompra.LigeroReforzado, TipoDeCompra.ApoyoHumo, TipoDeCompra.ApoyoBengala },
            new[] { TipoDeCompra.Ametrallador, TipoDeCompra.Francotirador, TipoDeCompra.EscuadraApoyo, TipoDeCompra.EscuadraCaza,
                TipoDeCompra.BlindadoPesado, TipoDeCompra.LigeroReforzado, TipoDeCompra.Torreta, TipoDeCompra.ApoyoBengala },
            new[] { TipoDeCompra.Asalto, TipoDeCompra.Escopetero, TipoDeCompra.EscuadraAsalto, TipoDeCompra.EscuadraPatrulla,
                TipoDeCompra.Blindado, TipoDeCompra.BlindadoPesado, TipoDeCompra.ApoyoMortero, TipoDeCompra.ApoyoHumo },
        };

        public static bool Recomendado(TipoDeCompra tipo, DestinoDeCompra destino) => Array.IndexOf(preferencias[(int)destino], tipo) >= 0;

        // La tropa se ofrece por familias (una pagina cada una); las demas secciones entran enteras.
        public static readonly FamiliaDeTropa[] Familias = (FamiliaDeTropa[])Enum.GetValues(typeof(FamiliaDeTropa));
        public static readonly string[] NombresDeFamilia = { "DE LINEA", "APOYO", "ASALTO", "RECONOCIMIENTO", "INGENIEROS", "SANIDAD", "MANDO", "ESPECIALES", "TRIPULACIONES", "IRREGULARES" };

        public static void Llenar(List<TipoDeCompra> salida, SeccionDeTienda seccion, DestinoDeCompra destino, TeamId bando, FamiliaDeTropa familia = FamiliaDeTropa.Linea)
        {
            salida.Clear();
            bool Va(TipoDeCompra t) => (seccion != SeccionDeTienda.Tropa || CatalogoDeUnidades.FamiliaDe(t) == familia) && SeccionDe(CatalogoDeUnidades.Item(t).Categoria) == seccion && CatalogoDeUnidades.DisponiblePara(t, bando);
            foreach (var t in preferencias[(int)destino]) if (Va(t)) salida.Add(t);
            foreach (var item in CatalogoDeUnidades.Todos)
                if (Va(item.Tipo) && !item.SoloEnemigo && !salida.Contains(item.Tipo)) salida.Add(item.Tipo);
        }
    }

    // Lo que el jugador tiene elegido en la tienda: seccion, destino y articulo. Sin pantalla ni teclado.
    public sealed class SelectorDeTienda
    {
        readonly List<TipoDeCompra> lista = new List<TipoDeCompra>(16);
        readonly Func<int, bool> esPropia;       // punto -> es del jugador
        readonly TeamId bando;
        DestinoDeCompra clase;

        public SeccionDeTienda Seccion { get; private set; }
        public FamiliaDeTropa Familia { get; private set; }   // solo cuenta en la seccion de tropa
        public int Destino { get; private set; } = -1;   // -1: siguen al jugador
        public int Cursor { get; private set; }
        public IReadOnlyList<TipoDeCompra> Lista => lista;
        public DestinoDeCompra Clase => clase;
        public TipoDeCompra Elegido => lista[Cursor];

        public SelectorDeTienda(TeamId bando, Func<int, bool> esPropia) { this.bando = bando; this.esPropia = esPropia; Rehacer(false); }

        public void ElegirSeccion(SeccionDeTienda s) { Seccion = s; Familia = FamiliaDeTropa.Linea; Cursor = 0; Rehacer(false); }
        public void PasarFamilia(int paso)
        {
            int n = OfertaDeReclutamiento.Familias.Length;
            Seccion = SeccionDeTienda.Tropa;
            Familia = (FamiliaDeTropa)(((int)Familia + paso + n) % n);
            Cursor = 0; Rehacer(false);
        }
        public void PasarSeccion(int paso)
        {
            int n = OfertaDeReclutamiento.Secciones.Length;
            ElegirSeccion((SeccionDeTienda)(((int)Seccion + paso + n) % n));
        }
        public void ElegirDestino(int punto) { Destino = punto; Cursor = 0; Rehacer(false); }
        public void Mover(int paso) => Cursor = (Cursor + paso + lista.Count) % lista.Count;

        // Un punto puede cambiar de duenio con la tienda abierta: se reordena sin perder el articulo elegido.
        public bool Actualizar() => Rehacer(true);

        bool Rehacer(bool soloSiCambia)
        {
            var ahora = Destino < 0 ? DestinoDeCompra.Conmigo : esPropia(Destino) ? DestinoDeCompra.PuntoPropio : DestinoDeCompra.PuntoAjeno;
            if (soloSiCambia && ahora == clase) return false;
            clase = ahora;
            var elegido = lista.Count > 0 && Cursor < lista.Count ? lista[Cursor] : (TipoDeCompra?)null;
            OfertaDeReclutamiento.Llenar(lista, Seccion, clase, bando, Familia);
            if (soloSiCambia && elegido.HasValue) Cursor = Math.Max(0, lista.IndexOf(elegido.Value));
            return true;
        }
    }
}
