using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using SP.Actors;
using SP.Combat;
using SP.CameraSystem;
using SP.Core;
using SP.UI;
using SP.Vehicles;
using SP.Presentation;

namespace SP.Player
{
    // PlayerInputDriver (parte): manejo de vehiculos (entrar, asientos, camara, ordenes con [T]).
    public partial class PlayerInputDriver
    {
        // -----------------------------------------------------------
        // Adentro del vehículo (conductor o artillero)
        // -----------------------------------------------------------
        // La logica vive en las clases MandoVehiculo*; aca quedan los datos publicos, las delegaciones y el adaptador.
        MandoVehiculoPartes partesDelVehiculo;
        MandoVehiculoPartes PartesDelVehiculo => partesDelVehiculo ?? (partesDelVehiculo = new MandoVehiculoPartes(new AdaptadorDelVehiculo(this)));

        // Público para que el runner de demo automático (AutoDemoRunner)
        // pueda ejecutar los mismos pasos que dispararía una tecla real.
        public VehicleSeatRole? CurrentSeat => currentSeat;

        public void EnterVehicle(Vehicle vehicle) => PartesDelVehiculo.Asientos.EnterVehicle(vehicle);
        void EnterPossessedVehicleSeat(VehicleSeatRole role) => PartesDelVehiculo.Asientos.EnterPossessedVehicleSeat(role);
        void EnterVehicleViewFromRts(Vehicle vehicle) => PartesDelVehiculo.Asientos.EnterVehicleViewFromRts(vehicle);
        void ClearVehicleSeatState() => PartesDelVehiculo.Asientos.ClearVehicleSeatState();
        // En red el asiento lo da el anfitrion: recien cuando llega cambian la camara y los controles. rol null = me baje.
        public void AsientoDeRed(Vehicle v, VehicleSeatRole? rol) => PartesDelVehiculo.Asientos.AsientoDeRed(v, rol);
        public void ExitVehicle() => PartesDelVehiculo.Asientos.ExitVehicle();
        public void SwitchSeat(VehicleSeatRole newRole) => PartesDelVehiculo.Asientos.SwitchSeat(newRole);

        // Ronda 13 (T4): mira del canon FIJA por defecto en el asiento de artillero de la Operacion (D6); el clic derecho la alterna.
        // Fuera de la Operacion (tutorial, nivel 1) sigue siendo "mantener". Publico para los checks.
        public bool MiraDelCanonFijada => PartesDelVehiculo.Estado.miraDelCanonFijada;
        bool autoConduccion { set => PartesDelVehiculo.Estado.autoConduccion = value; }

        void UpdateInVehicle(Keyboard kb, Mouse mouse) => PartesDelVehiculo.Cuadro.UpdateInVehicle(kb, mouse);
        bool TryGroundPointBehindVehicle(Ray ray, out Vector3 punto) => PartesDelVehiculo.Orden.TryGroundPointBehindVehicle(ray, out punto);

        // Bug #047: inclinacion de la camara del artillero (grados, + = hacia abajo). Abajo llega a ver el suelo a pocos
        // metros del tanque; arriba, un poco sobre el horizonte.
        public const float InclinacionMinArtillero = -15f, InclinacionMaxArtillero = 38f;
        public const float InclinacionInicialArtillero = 3f;   // R15 ("mira del tanque desde abajo"): antes 10 grados hacia abajo; la mira arrancaba mirando el piso. Ahora arranca casi al horizonte
        float inclinacionArtillero = InclinacionInicialArtillero;
        public float InclinacionArtillero => inclinacionArtillero;
        public const float PuntoDeMiraSuavizado = 9f;
        public const float DistanciaMinimaDeMira = 2f, RadioDeCoberturaIgnorada = 15f, AlturaDeCoberturaBaja = 1.6f, TamanoMaximoDeCobertura = 12f;
        public bool PuntoBajoLaMira(out Vector3 punto) => PartesDelVehiculo.Punteria.PuntoBajoLaMira(out punto);

        // Lo unico que las partes del vehiculo ven del mando.
        sealed class AdaptadorDelVehiculo : IMandoVehiculo
        {
            readonly PlayerInputDriver d;
            internal AdaptadorDelVehiculo(PlayerInputDriver mando) { d = mando; }

            public PlayerBrain Brain => d.Brain;
            public CameraRig Rig => d.Rig;
            public Vehicle Vehicle { get => d.Vehicle; set => d.Vehicle = value; }
            public MenuDeOrdenes OrdenesMenu => d.OrdenesMenu;
            public ModeToastView ModeToast => d.ModeToast;
            public DeadNoticeView DeadNotice => d.DeadNotice;
            public List<Soldier> Squad => d.Squad;
            public AimTargeting Aim => d.Aim;
            public WeaponStatusView WeaponStatus => d.WeaponStatus;
            public GameObject weaponViewmodel => d.weaponViewmodel;
            public AimUI AimUiRef => d.AimUiRef;
            public PlayerHealthView PlayerHealth => d.PlayerHealth;
            public SelectionCountView SelectionCount => d.SelectionCount;
            public VehicleStatusView VehicleStatus => d.VehicleStatus;
            public TurretAimView TurretAim => d.TurretAim;
            public DamageVignetteView DamageVignette => d.DamageVignette;
            public VehicleKeysPanel panelDeTeclas => d.panelDeTeclas;
            public Soldier bodyHiddenFor { get => d.bodyHiddenFor; set => d.bodyHiddenFor = value; }
            public VehicleSeatRole? currentSeat { get => d.currentSeat; set => d.currentSeat = value; }
            public float inclinacionArtillero { get => d.inclinacionArtillero; set => d.inclinacionArtillero = value; }
            public float autoMountRadius => d.autoMountRadius;
            public float rtsPanSpeed => d.rtsPanSpeed;
            public float turretSensitivity => d.turretSensitivity;
            public float VehicleBlendSeconds => PlayerInputDriver.VehicleBlendSeconds;
            public bool AtajosDeTecladoHeredados => d.AtajosDeTecladoHeredados;
            public TorretaFija torretaActual => d.torretaActual;

            public void RejectOrder(string motivo) => d.RejectOrder(motivo);
            public void SalirDeTorreta() => d.SalirDeTorreta();
            public void HideFpsOnlyIndicators() => d.HideFpsOnlyIndicators();
            public void SetInstructionText(string texto) => d.SetInstructionText(texto);
            public bool BloqueaAtajo(string pista) => d.BloqueaAtajo(pista);
            public Vehicle FindTheVehicle() => d.FindTheVehicle();
            public Soldier FindNextSquadmateToBoard(Vehicle vehiculo) => d.FindNextSquadmateToBoard(vehiculo);
            public void ActualizarPanelDeTeclas(bool mantenerTab) => d.ActualizarPanelDeTeclas(mantenerTab);
            public int SubirATodos(Vehicle v) => d.SubirATodos(v);
            public int BajarATodos(Vehicle v) => d.BajarATodos(v);
            public bool TryIssueVehicleMoveOrder(Vector3 punto) => d.TryIssueVehicleMoveOrder(punto);
        }
    }
}
