using System;
using System.Collections;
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
    // Lo unico del mando que usan las partes del radial de [Q]. Lo implementa un adaptador anidado en PlayerInputDriver.Radial.cs.
    interface IMandoRadial
    {
        PlayerBrain Brain { get; }
        CameraRig Rig { get; }
        MenuDeOrdenes OrdenesMenu { get; }
        SelectionController Selection { get; }
        ModeToastView ModeToast { get; }
        List<Soldier> Squad { get; }
        Transform transform { get; }
        AimResult UltimaMira { get; }
        VehicleSeatRole? currentSeat { get; }
        float interactRadius { get; }
        bool autoConduccion { set; }
        TorretaFija torretaActual { get; set; }
        TorretaFija torretaPendiente { get; set; }
        Vector3? destinoAuto { get; set; }

        Coroutine StartCoroutine(IEnumerator rutina);
        void Avisar(string texto);
        void RejectOrder(string motivo);
        void AccionRapidaDeQ();
        void NotificarOrdenRadial(int categoria, int sub);
        ContextoRadial ConstruirContextoRadial(AimResult aim);
        int PrimeraOpcionVisible(int categoria);
        IOrdenableAAliados OrdenableEnLaMira(AimResult aim);
        bool EnviarAInteractuar(IOrdenableAAliados o, int sub);
        bool TryPossess(Soldier s);
        AimResult ConMargenDeQ(AimResult aim, bool consumir);
        bool TryResolverCobertura(AimResult r, out Vector3 punto, out Collider dueno);
        Vehicle FindTheVehicle();
        bool TryGroundPointBehindVehicle(Ray rayo, out Vector3 punto);
        bool TryIssueVehicleMoveOrder(Vector3 punto, Vehicle vehiculo);
        void EnterVehicle(Vehicle vehiculo);
        void ExitVehicle();
    }

    // Lo que el radial recuerda entre cuadros.
    sealed class EstadoDelRadial
    {
        internal  float radialAbiertoDesde;
        internal  bool qUsada;

        // Punto al que apuntaba el jugador cuando abrio el radial: el mouse se usa para
        // elegir en el menu, asi que "alli" no puede ser donde termina el cursor.
        internal AimResult? aimCongelado;
    }

    // Base de las partes: los mismos nombres que tenian dentro de PlayerInputDriver, para mover sin reescribir.
    abstract class MandoRadialContexto
    {
        protected const float SostenerParaMenu = PlayerInputDriver.SostenerParaMenu;
        protected const float ToqueMaximoParaSeguir = PlayerInputDriver.ToqueMaximoParaSeguir;
        protected const float SeguirForzadoSegundos = PlayerInputDriver.SeguirForzadoSegundos;
        protected const float RadioDeSeguirme = PlayerInputDriver.RadioDeSeguirme;
        protected static Color[] ColorDeCategoria => PlayerInputDriver.ColorDeCategoria;
        protected static Func<Soldier, bool> ManteniendoQSobre => PlayerInputDriver.ManteniendoQSobre;

        private protected readonly IMandoRadial m;
        private protected readonly EstadoDelRadial e;
        private protected MandoRadialContexto(IMandoRadial mando, EstadoDelRadial estado) { m = mando; e = estado; }

        private protected ref float radialAbiertoDesde => ref e.radialAbiertoDesde;
        private protected ref bool qUsada => ref e.qUsada;
        private protected ref AimResult? aimCongelado => ref e.aimCongelado;

        protected PlayerBrain Brain => m.Brain;
        protected CameraRig Rig => m.Rig;
        protected MenuDeOrdenes OrdenesMenu => m.OrdenesMenu;
        protected SelectionController Selection => m.Selection;
        protected ModeToastView ModeToast => m.ModeToast;
        protected List<Soldier> Squad => m.Squad;
        protected Transform transform => m.transform;
        protected AimResult ultimoResultadoDeMira => m.UltimaMira;
        protected VehicleSeatRole? currentSeat => m.currentSeat;
        protected float interactRadius => m.interactRadius;
        protected bool autoConduccion { set => m.autoConduccion = value; }
        protected TorretaFija torretaActual { get => m.torretaActual; set => m.torretaActual = value; }
        protected TorretaFija torretaPendiente { get => m.torretaPendiente; set => m.torretaPendiente = value; }
        protected Vector3? destinoAuto { get => m.destinoAuto; set => m.destinoAuto = value; }

        protected Coroutine StartCoroutine(IEnumerator rutina) => m.StartCoroutine(rutina);
        protected void Avisar(string texto) => m.Avisar(texto);
        protected void RejectOrder(string motivo) => m.RejectOrder(motivo);
        protected void AccionRapidaDeQ() => m.AccionRapidaDeQ();
        protected void NotificarOrdenRadial(int categoria, int sub) => m.NotificarOrdenRadial(categoria, sub);
        protected ContextoRadial ConstruirContextoRadial(AimResult aim) => m.ConstruirContextoRadial(aim);
        protected int PrimeraOpcionVisible(int categoria) => m.PrimeraOpcionVisible(categoria);
        protected IOrdenableAAliados OrdenableEnLaMira(AimResult aim) => m.OrdenableEnLaMira(aim);
        protected bool EnviarAInteractuar(IOrdenableAAliados o, int sub) => m.EnviarAInteractuar(o, sub);
        protected bool TryPossess(Soldier s) => m.TryPossess(s);
        protected AimResult ConMargenDeQ(AimResult aim, bool consumir) => m.ConMargenDeQ(aim, consumir);
        protected bool TryResolverCobertura(AimResult r, out Vector3 punto, out Collider dueno) => m.TryResolverCobertura(r, out punto, out dueno);
        protected Vehicle FindTheVehicle() => m.FindTheVehicle();
        protected bool TryGroundPointBehindVehicle(Ray rayo, out Vector3 punto) => m.TryGroundPointBehindVehicle(rayo, out punto);
        protected bool TryIssueVehicleMoveOrder(Vector3 punto, Vehicle vehiculo) => m.TryIssueVehicleMoveOrder(punto, vehiculo);
        protected void EnterVehicle(Vehicle vehiculo) => m.EnterVehicle(vehiculo);
        protected void ExitVehicle() => m.ExitVehicle();
    }
}
