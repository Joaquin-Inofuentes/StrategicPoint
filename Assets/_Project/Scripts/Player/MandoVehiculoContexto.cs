using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using SP.Actors;
using SP.Ai;
using SP.Combat;
using SP.CameraSystem;
using SP.Core;
using SP.UI;
using SP.Vehicles;
using SP.Presentation;

namespace SP.Player
{
    // Lo unico del mando que usan las partes del vehiculo. Lo implementa un adaptador anidado en PlayerInputDriver.Vehiculo.cs.
    interface IMandoVehiculo
    {
        PlayerBrain Brain { get; }
        CameraRig Rig { get; }
        Vehicle Vehicle { get; set; }
        MenuDeOrdenes OrdenesMenu { get; }
        ModeToastView ModeToast { get; }
        DeadNoticeView DeadNotice { get; }
        List<Soldier> Squad { get; }
        AimTargeting Aim { get; }
        WeaponStatusView WeaponStatus { get; }
        GameObject weaponViewmodel { get; }
        AimUI AimUiRef { get; }
        PlayerHealthView PlayerHealth { get; }
        SelectionCountView SelectionCount { get; }
        VehicleStatusView VehicleStatus { get; }
        TurretAimView TurretAim { get; }
        DamageVignetteView DamageVignette { get; }
        VehicleKeysPanel panelDeTeclas { get; }
        Soldier bodyHiddenFor { get; set; }
        VehicleSeatRole? currentSeat { get; set; }
        float inclinacionArtillero { get; set; }
        float autoMountRadius { get; }
        float rtsPanSpeed { get; }
        float turretSensitivity { get; }
        float VehicleBlendSeconds { get; }
        bool AtajosDeTecladoHeredados { get; }
        TorretaFija torretaActual { get; }

        void RejectOrder(string motivo);
        void SalirDeTorreta();
        void HideFpsOnlyIndicators();
        void SetInstructionText(string texto);
        bool BloqueaAtajo(string pista);
        Vehicle FindTheVehicle();
        Soldier FindNextSquadmateToBoard(Vehicle vehiculo);
        void ActualizarPanelDeTeclas(bool mantenerTab);
        int SubirATodos(Vehicle v);
        int BajarATodos(Vehicle v);
        bool TryIssueVehicleMoveOrder(Vector3 punto);
    }

    // Lo que el manejo de vehiculos recuerda entre cuadros.
    sealed class EstadoDelVehiculo
    {
        // Ronda 13 (T4): mira del canon FIJA por defecto en el asiento de artillero de la Operacion (D6); el clic derecho la alterna.
        // Fuera de la Operacion (tutorial, nivel 1) sigue siendo "mantener". Publico para los checks.
        internal bool miraDelCanonFijada;

        internal  bool zoomDeseadoEnVehiculo;

        // Conduccion automatica pedida por el CONDUCTOR con [T]: la orden
        // vive en el VehicleBrain y esto solo recuerda que el jugador la
        // pidio para no pisarla con Drive(0,0) cada frame.
        internal bool autoConduccion;
    }

    // Base de las partes: los mismos nombres que tenian dentro de PlayerInputDriver, para mover sin reescribir.
    abstract class MandoVehiculoContexto
    {
        protected const float rtsZoomSpeed = PlayerInputDriver.rtsZoomSpeed;
        protected const float InclinacionMinArtillero = PlayerInputDriver.InclinacionMinArtillero;
        protected const float InclinacionMaxArtillero = PlayerInputDriver.InclinacionMaxArtillero;
        protected const float InclinacionInicialArtillero = PlayerInputDriver.InclinacionInicialArtillero;
        protected const float PuntoDeMiraSuavizado = PlayerInputDriver.PuntoDeMiraSuavizado;
        protected const float DistanciaMinimaDeMira = PlayerInputDriver.DistanciaMinimaDeMira;
        protected const float RadioDeCoberturaIgnorada = PlayerInputDriver.RadioDeCoberturaIgnorada;
        protected const float AlturaDeCoberturaBaja = PlayerInputDriver.AlturaDeCoberturaBaja;
        protected const float TamanoMaximoDeCobertura = PlayerInputDriver.TamanoMaximoDeCobertura;
        protected static bool MiraFijaPorDefecto => SP.Operacion.OperacionDirector.Activo;

        private protected readonly IMandoVehiculo m;
        private protected readonly EstadoDelVehiculo e;
        private protected MandoVehiculoContexto(IMandoVehiculo mando, EstadoDelVehiculo estado) { m = mando; e = estado; }

        private protected ref bool miraDelCanonFijada => ref e.miraDelCanonFijada;
        private protected ref bool zoomDeseadoEnVehiculo => ref e.zoomDeseadoEnVehiculo;
        private protected ref bool autoConduccion => ref e.autoConduccion;

        protected PlayerBrain Brain => m.Brain;
        protected CameraRig Rig => m.Rig;
        protected Vehicle Vehicle { get => m.Vehicle; set => m.Vehicle = value; }
        protected MenuDeOrdenes OrdenesMenu => m.OrdenesMenu;
        protected ModeToastView ModeToast => m.ModeToast;
        protected DeadNoticeView DeadNotice => m.DeadNotice;
        protected List<Soldier> Squad => m.Squad;
        protected AimTargeting Aim => m.Aim;
        protected WeaponStatusView WeaponStatus => m.WeaponStatus;
        protected GameObject weaponViewmodel => m.weaponViewmodel;
        protected AimUI AimUiRef => m.AimUiRef;
        protected PlayerHealthView PlayerHealth => m.PlayerHealth;
        protected SelectionCountView SelectionCount => m.SelectionCount;
        protected VehicleStatusView VehicleStatus => m.VehicleStatus;
        protected TurretAimView TurretAim => m.TurretAim;
        protected DamageVignetteView DamageVignette => m.DamageVignette;
        protected VehicleKeysPanel panelDeTeclas => m.panelDeTeclas;
        protected Soldier bodyHiddenFor { get => m.bodyHiddenFor; set => m.bodyHiddenFor = value; }
        protected VehicleSeatRole? currentSeat { get => m.currentSeat; set => m.currentSeat = value; }
        protected float inclinacionArtillero { get => m.inclinacionArtillero; set => m.inclinacionArtillero = value; }
        protected float autoMountRadius => m.autoMountRadius;
        protected float rtsPanSpeed => m.rtsPanSpeed;
        protected float turretSensitivity => m.turretSensitivity;
        protected float VehicleBlendSeconds => m.VehicleBlendSeconds;
        protected bool AtajosDeTecladoHeredados => m.AtajosDeTecladoHeredados;
        protected TorretaFija torretaActual => m.torretaActual;

        protected void RejectOrder(string motivo) => m.RejectOrder(motivo);
        protected void SalirDeTorreta() => m.SalirDeTorreta();
        protected void HideFpsOnlyIndicators() => m.HideFpsOnlyIndicators();
        protected void SetInstructionText(string texto) => m.SetInstructionText(texto);
        protected bool BloqueaAtajo(string pista) => m.BloqueaAtajo(pista);
        protected Vehicle FindTheVehicle() => m.FindTheVehicle();
        protected Soldier FindNextSquadmateToBoard(Vehicle vehiculo) => m.FindNextSquadmateToBoard(vehiculo);
        protected void ActualizarPanelDeTeclas(bool mantenerTab) => m.ActualizarPanelDeTeclas(mantenerTab);
        protected int SubirATodos(Vehicle v) => m.SubirATodos(v);
        protected int BajarATodos(Vehicle v) => m.BajarATodos(v);
        protected bool TryIssueVehicleMoveOrder(Vector3 punto) => m.TryIssueVehicleMoveOrder(punto);
    }
}
