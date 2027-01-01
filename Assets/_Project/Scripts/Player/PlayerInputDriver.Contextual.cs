using System.Collections.Generic;
using UnityEngine;
using SP.CameraSystem;
using SP.Vehicles;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Interaction;
using SP.UI;

namespace SP.Player
{
    // PlayerInputDriver (parte): la orden CONTEXTUAL de un toque de [Q] y el envio de aliados a interactuar.
    //
    // Pedido explicito: "Q sola: si es terreno que te sigan, si es enemigo atacar, si es aliado herido curar, si es destruible
    // destruir, etc., y solo apuntarle al interactuable y apretar Q y que haga el resto".
    public partial class PlayerInputDriver
    {
        // Las partes de avisos y textos contextuales (MandoAviso*).
        MandoAvisoPartes partesDeAvisos;
        MandoAvisoPartes PartesDeAvisos => partesDeAvisos ?? (partesDeAvisos = new MandoAvisoPartes(new AdaptadorDeAvisos(this)));

        // Lo unico que las partes de avisos ven del mando.
        sealed class AdaptadorDeAvisos : IMandoAviso
        {
            readonly PlayerInputDriver d;
            internal AdaptadorDeAvisos(PlayerInputDriver mando) { d = mando; }

            public PlayerInputDriver Mando => d;
            public PlayerBrain Brain => d.Brain;
            public CameraRig Rig => d.Rig;
            public MenuDeOrdenes OrdenesMenu => d.OrdenesMenu;
            public SelectionController Selection => d.Selection;
            public Vehicle Vehicle => d.Vehicle;
            public float interactRadius => d.interactRadius;
            public VehicleSeatRole? currentSeat => d.currentSeat;
            public SP.Vehicles.TorretaFija torretaActual => d.torretaActual;
            public bool MovimientoTrabadoPorRevivir => d.MovimientoTrabadoPorRevivir;
            public AimResult UltimaMira => d.UltimaMira;
            public AimResult ultimoResultadoDeMira => d.ultimoResultadoDeMira;
            public AimResult? aimCongelado => d.aimCongelado;
            public string UltimaAccionRapida { get => d.UltimaAccionRapida; set => d.UltimaAccionRapida = value; }

            public void RejectOrder(string reason) => d.RejectOrder(reason);
            public List<Soldier> DestinatariosPorSub(int sub, out string aviso) => d.DestinatariosPorSub(sub, out aviso);
            public void Avisar(string texto) => d.Avisar(texto);
            public bool EjecutarOrdenRadial(int categoria, int sub = 0) => d.EjecutarOrdenRadial(categoria, sub);
            public List<Soldier> DestinatariosDeOrden() => d.DestinatariosDeOrden();
            public bool TryPossess(Soldier s) => d.TryPossess(s);
            public int SeguirTodosSiOSi() => d.SeguirTodosSiOSi();
            public Soldier SoldadoDeEscuadra(int n) => d.SoldadoDeEscuadra(n);
            public IOrdenableAAliados OrdenableEnLaMira(AimResult aim) => d.OrdenableEnLaMira(aim);
            public string AccionContextualDeQ(AimResult aim) => d.AccionContextualDeQ(aim);
        }

        public IOrdenableAAliados OrdenableEnLaMira(AimResult aim) => PartesDeAvisos.Ordenes.OrdenableEnLaMira(aim);
        public bool EnviarAInteractuar(IOrdenableAAliados o, int sub) => PartesDeAvisos.Ordenes.EnviarAInteractuar(o, sub);
        public IOrdenableAAliados OrdenableBajoRayoRts(Ray ray) => PartesDeAvisos.Ordenes.OrdenableBajoRayoRts(ray);
        public int MontarDesdeRts(AimResult result) => PartesDeAvisos.Ordenes.MontarDesdeRts(result);
        public bool DemolerDesdeRts(AimResult r) => PartesDeAvisos.Ordenes.DemolerDesdeRts(r);
        public bool EnviarAInteractuarDesdeRts(IOrdenableAAliados o) => PartesDeAvisos.Ordenes.EnviarAInteractuarDesdeRts(o);
        public bool NecesitaCuracion(Soldier s) => PartesDeAvisos.Ordenes.NecesitaCuracion(s);
        public bool EnviarACurarDesdeRts(Soldier herido) => PartesDeAvisos.Ordenes.EnviarACurarDesdeRts(herido);
        public string AccionContextualDeQ(AimResult aim) => PartesDeAvisos.Ordenes.AccionContextualDeQ(aim);
        void Feedback_OrdenConfirmada(Vector3 donde) => PartesDeAvisos.Ordenes.Feedback_OrdenConfirmada(donde);
    }
}
