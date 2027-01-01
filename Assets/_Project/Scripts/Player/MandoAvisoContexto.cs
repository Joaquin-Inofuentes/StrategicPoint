using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Ai;
using SP.Combat;
using SP.CameraSystem;
using SP.Core;
using SP.UI;
using SP.Vehicles;
using SP.Presentation;
using SP.Interaction;

namespace SP.Player
{
    // Lo unico del mando que usan las partes de avisos. Lo implementa un adaptador anidado en PlayerInputDriver.Contextual.cs.
    interface IMandoAviso
    {
        PlayerInputDriver Mando { get; }
        PlayerBrain Brain { get; }
        CameraRig Rig { get; }
        MenuDeOrdenes OrdenesMenu { get; }
        SelectionController Selection { get; }
        Vehicle Vehicle { get; }
        float interactRadius { get; }
        VehicleSeatRole? currentSeat { get; }
        SP.Vehicles.TorretaFija torretaActual { get; }
        bool MovimientoTrabadoPorRevivir { get; }
        AimResult UltimaMira { get; }
        AimResult ultimoResultadoDeMira { get; }
        AimResult? aimCongelado { get; }
        string UltimaAccionRapida { get; set; }

        void RejectOrder(string reason);
        List<Soldier> DestinatariosPorSub(int sub, out string aviso);
        void Avisar(string texto);
        bool EjecutarOrdenRadial(int categoria, int sub = 0);
        List<Soldier> DestinatariosDeOrden();
        bool TryPossess(Soldier s);
        int SeguirTodosSiOSi();
        Soldier SoldadoDeEscuadra(int n);
        IOrdenableAAliados OrdenableEnLaMira(AimResult aim);
        string AccionContextualDeQ(AimResult aim);
    }

    // Base de las partes: los mismos nombres que tenian dentro de PlayerInputDriver, para mover sin reescribir.
    abstract class MandoAvisoContexto
    {
        protected const float SegundosConAyudaDelRadial = PlayerInputDriver.SegundosConAyudaDelRadial;
        protected const float VentanaDobleToque = PlayerInputDriver.VentanaDobleToque;
        protected const float MargenDeQ = PlayerInputDriver.MargenDeQ;
        protected static Color[] ColorDeCategoria => PlayerInputDriver.ColorDeCategoria;
        protected static bool Herido(Soldier s) => PlayerInputDriver.Herido(s);

        private protected readonly IMandoAviso m;
        private protected MandoAvisoContexto(IMandoAviso mando) { m = mando; }

        protected PlayerInputDriver Mando => m.Mando;
        protected PlayerBrain Brain => m.Brain;
        protected CameraRig Rig => m.Rig;
        protected MenuDeOrdenes OrdenesMenu => m.OrdenesMenu;
        protected SelectionController Selection => m.Selection;
        protected Vehicle Vehicle => m.Vehicle;
        protected float interactRadius => m.interactRadius;
        protected VehicleSeatRole? currentSeat => m.currentSeat;
        protected SP.Vehicles.TorretaFija torretaActual => m.torretaActual;
        protected bool MovimientoTrabadoPorRevivir => m.MovimientoTrabadoPorRevivir;
        protected AimResult UltimaMira => m.UltimaMira;
        protected AimResult ultimoResultadoDeMira => m.ultimoResultadoDeMira;
        protected AimResult? aimCongelado => m.aimCongelado;
        protected string UltimaAccionRapida { get => m.UltimaAccionRapida; set => m.UltimaAccionRapida = value; }

        protected void RejectOrder(string reason) => m.RejectOrder(reason);
        protected List<Soldier> DestinatariosPorSub(int sub, out string aviso) => m.DestinatariosPorSub(sub, out aviso);
        protected void Avisar(string texto) => m.Avisar(texto);
        protected bool EjecutarOrdenRadial(int categoria, int sub = 0) => m.EjecutarOrdenRadial(categoria, sub);
        protected List<Soldier> DestinatariosDeOrden() => m.DestinatariosDeOrden();
        protected bool TryPossess(Soldier s) => m.TryPossess(s);
        protected int SeguirTodosSiOSi() => m.SeguirTodosSiOSi();
        protected Soldier SoldadoDeEscuadra(int n) => m.SoldadoDeEscuadra(n);
    }
}
