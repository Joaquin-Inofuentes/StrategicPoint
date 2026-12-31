using SP.Actors;
using SP.Ai;
using SP.Core;
using SP.Player;
using UnityEngine;

namespace SP.Dominio
{
    public enum ConductaDeTropa { Sola, Sigue, AlPunto }

    // Fase 4 (F): la tropa propia actua sola salvo orden. Una orden de ir a un punto se sostiene; [Q] mantenida sobre una
    // unidad la pone a seguir y repetirla la suelta. Cada ronda llega un fusilero solo y se compran los que se hayan elegido.
    public partial class MandoDeDominio
    {
        public const TipoDeCompra TropaBarata = TipoDeCompra.Fusilero;   // no el recluta: ese se pega a un veterano por su cuenta
        public const float SegundosPorRonda = 20f;
        public const int MaximoPorRonda = 5, LugaresLibresParaElegir = 2;

        // Lo prende el director de Captura de puestos; bandera y horda usan este mando con sus reglas de siempre.
        public bool Autonomas { get; set; }
        // Indice de bandera -> si es propia (el director lo sabe por su tablero).
        public System.Func<int, bool> EsPropia = _ => false;
        public int PorRonda { get; private set; }   // arranca en 0: no se gasta nada sin que lo pidan
        public int RecibidasSolas { get; private set; }
        float relojDeRonda;
        System.IDisposable ordenes_;

        public void ElegirPorRonda(int cuantas)
        {
            PorRonda = Mathf.Clamp(cuantas, 0, MaximoPorRonda);
            Avisar(PorRonda == 0 ? "NO SE COMPRAN FUSILEROS" : "CADA " + (int)SegundosPorRonda + " S: " + PorRonda + " FUSILERO" + (PorRonda > 1 ? "S" : ""));
        }

        void EscucharOrdenes()
        {
            ordenes_?.Dispose();
            ordenes_ = EventBus.Instance.Subscribe<MoveOrderIssuedEvent>(AlOrdenarIr);
            SP.Red.CoopDeCampana.OrdenCancelada += Soltar;
            if (Application.isPlaying) PlayerInputDriver.ManteniendoQSobre = AlternarSeguir;
        }

        void DejarDeEscuchar()
        {
            ordenes_?.Dispose(); ordenes_ = null;
            SP.Red.CoopDeCampana.OrdenCancelada -= Soltar;
            if (PlayerInputDriver.ManteniendoQSobre == (System.Func<Soldier, bool>)AlternarSeguir) PlayerInputDriver.ManteniendoQSobre = null;
        }

        // "Anda alli" del jugador (radial o vista tactica): la unidad va y se queda hasta otra orden.
        void AlOrdenarIr(MoveOrderIssuedEvent e)
        {
            if (!Autonomas || banderas == null) return;
            Leer();
            if (porId.ContainsKey(e.ActorId)) ordenes[e.ActorId] = new Orden { Punto = e.Destination };
        }

        void Soltar(Soldier s) { if (Autonomas && s != null) ordenes.Remove(s.Id); }

        public ConductaDeTropa ConductaDe(Soldier s)
        {
            if (s != null && s.Brain != null && s.Brain.FollowTarget != null) return ConductaDeTropa.Sigue;
            if (s == null || !ordenes.TryGetValue(s.Id, out var o)) return ConductaDeTropa.Sola;
            return o.Seguir ? ConductaDeTropa.Sigue : ConductaDeTropa.AlPunto;
        }

        // [Q] mantenida apuntando a una unidad. False: no es una unidad que se pueda mandar (sigue el menu de siempre).
        public bool AlternarSeguir(Soldier s)
        {
            if (!Autonomas || banderas == null || s == null || s.Team != Bando) return false;
            Leer();
            if (!porId.TryGetValue(s.Id, out var u) || !u.Libre) return false;
            conocidas.Add(s.Id);
            if (ConductaDe(s) == ConductaDeTropa.Sigue)
            {
                ordenes.Remove(s.Id);
                s.Brain?.CancelOrder();
                Avisar(OrderService.NombreCorto(s) + " ACTÚA SOLO");
            }
            else
            {
                Acompanar(u);
                // "Seguime" corta la pelea en la que estaba, igual que el "siganme" de [Q] dos veces.
                var jefe = lider();
                if (jefe != null) OrderService.IssueFollowOrder(s, jefe, Quaternion.Euler(0f, s.Id * 47f, 0f) * Vector3.back * 3f, PlayerInputDriver.SeguirForzadoSegundos, true);
                Avisar(OrderService.NombreCorto(s) + " TE SIGUE");
            }
            return true;
        }

        // A donde va sola una unidad: a la bandera que no es propia mas cercana (se reparten entre las dos primeras).
        public Vector3? ObjetivoDe(Vector3 desde, int id)
        {
            int primera = -1, segunda = -1; float d1 = float.MaxValue, d2 = float.MaxValue;
            for (int i = 0; i < banderas.Length; i++)
            {
                if (EsPropia(i)) continue;
                float d = (banderas[i] - desde).sqrMagnitude;
                if (d < d1) { segunda = primera; d2 = d1; primera = i; d1 = d; }
                else if (d < d2) { segunda = i; d2 = d; }
            }
            if (primera < 0) return null;
            int cual = segunda >= 0 && (id & 1) != 0 ? segunda : primera;
            return banderas[cual] + Quaternion.Euler(0f, id * 47f, 0f) * Vector3.forward * 3f;
        }

        void ActuarSolas()
        {
            if (!Autonomas) return;
            var jefe = lider();
            foreach (var par in porId)
            {
                if (ordenes.ContainsKey(par.Key)) continue;
                var u = par.Value;
                if (!u.Libre || !u.Ociosa || (jefe != null && par.Key == jefe.Id)) continue;
                var destino = ObjetivoDe(u.Posicion, par.Key);
                if (destino.HasValue && (u.Posicion - destino.Value).sqrMagnitude > DistanciaDeReenvio * DistanciaDeReenvio * 4f) u.MoverA(destino.Value);
            }
        }

        // La ronda: un fusilero que se crea solo (el anfitrion) y los que el jugador eligio comprar.
        public void TickDeRonda(float dt)
        {
            if (!Autonomas || banderas == null || tienda == null || dt <= 0f) return;
            relojDeRonda += dt;
            if (relojDeRonda < SegundosPorRonda) return;
            relojDeRonda -= SegundosPorRonda;
            if (!SP.Red.CampanaEnRed.SoyInvitado && tienda is TiendaDeUnidades t)
            {
                var c = t.Conteo(Bando, TropaBarata);
                int libres = CatalogoDeUnidades.TopeDeSoldadosCon(t.BanderasDe(Bando)) + c.TopeExtraDeSoldados - c.Soldados;
                if (libres > LugaresLibresParaElegir && t.Regalar(Bando, TropaBarata) != null) RecibidasSolas++;
            }
            for (int i = 0; i < PorRonda; i++)
                // Sin creditos o sin lugar se espera a la ronda siguiente, sin el aviso de compra rechazada.
                if (tienda is TiendaDeUnidades propia && !SP.Red.CampanaEnRed.SoyInvitado && propia.Validar(Bando, TropaBarata) != ResultadoDeCompra.Ok) break;
                else if (ComprarYEnviar(TropaBarata, -1) != ResultadoDeCompra.Ok) break;
        }
    }
}
