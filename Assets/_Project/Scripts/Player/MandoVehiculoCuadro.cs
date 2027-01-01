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
    // Un cuadro arriba del vehiculo.
    sealed class MandoVehiculoCuadro : MandoVehiculoContexto
    {
        readonly MandoVehiculoAsientos asientos;
        readonly MandoVehiculoCamara camara;
        readonly MandoVehiculoOrden orden;
        readonly MandoVehiculoPuestos puestos;
        internal MandoVehiculoCuadro(IMandoVehiculo mando, EstadoDelVehiculo estado, MandoVehiculoAsientos asientos, MandoVehiculoCamara camara, MandoVehiculoOrden orden, MandoVehiculoPuestos puestos) : base(mando, estado) { this.asientos = asientos; this.camara = camara; this.orden = orden; this.puestos = puestos; }

        void ClearVehicleSeatState() => asientos.ClearVehicleSeatState();
        void ExitVehicle() => asientos.ExitVehicle();
        void SwitchSeat(VehicleSeatRole newRole) => asientos.SwitchSeat(newRole);
        void UpdateVehicleCamera() => camara.UpdateVehicleCamera();
        void OrdenDeVehiculoConT(Keyboard kb) => orden.OrdenDeVehiculoConT(kb);

        // El zoom se decide durante el cuadro (zoomDeseadoEnVehiculo) y se le pide al rig UNA sola vez al final. Antes se llamaba
        // SetZoomed(false) al principio y SetZoomed(true) mas abajo: cada llamada cambiaba el valor y REINICIABA la transicion del FOV,
        // que quedaba clavada en el primer cuadro (zoom lentisimo).
        internal void UpdateInVehicle(Keyboard kb, Mouse mouse)
        {
            zoomDeseadoEnVehiculo = false;
            UpdateInVehicleCuerpo(kb, mouse);
            Rig.SetZoomed(zoomDeseadoEnVehiculo);
        }

        void UpdateInVehicleCuerpo(Keyboard kb, Mouse mouse)
        {
            // El balanceo es solo de caminar en primera persona: sin
            // apagarlo aca seguiria oscilando la camara en RTS y dentro
            // del vehiculo, donde no hay pisadas que representar.
            Rig.SetWalking(false);
            // El zoom arranca apagado cada frame; solo la rama de
            // artillero lo vuelve a prender (ver mas abajo). Conducir o ir
            // de pasajero no tiene mira que acercar.
            bool modoTanque = Vehicle != null && !Vehicle.IsDestroyed && Brain.Current != null && Vehicle.RoleOf(Brain.Current) != null;
            SP.UI.CapasDeHud.ModoTanque(modoTanque);
            if (modoTanque && !SP.UI.HudDeTanqueSimple.Visible) SP.UI.HudDeTanqueSimple.Mostrar(Vehicle);   // bug #374: vida + recarga fina, abajo al centro
            if (WeaponStatus != null) WeaponStatus.gameObject.SetActive(false);
            if (weaponViewmodel != null) weaponViewmodel.SetActive(false);
            if (AimUiRef != null) AimUiRef.SetVisible(false);
            if (PlayerHealth != null) PlayerHealth.gameObject.SetActive(false);
            bool puestoDeTiro = currentSeat == VehicleSeatRole.Gunner || currentSeat == VehicleSeatRole.Passenger1;
            if (!puestoDeTiro || Rig.Mode != ControlMode.Fps) { MirillaView.Instancia?.Ocultar(); MiraDeTorreta.Ocultar(); }
            if (SelectionCount != null) SelectionCount.SetModeVisible(false);
            HideFpsOnlyIndicators();
            InteractHintView.Mostrar(null);   // el cartel de "MANTENÉ [E] PARA DEMOLER" quedaba pegado de cuando se iba a pie
            if (bodyHiddenFor != null) { bodyHiddenFor.SetBodyVisible(true); bodyHiddenFor.Motor.SetCrouching(false); bodyHiddenFor = null; }
            if (Vehicle == null || Brain.Current == null) { currentSeat = null; miraDelCanonFijada = false; return; }
            if (Vehicle.RoleOf(Brain.Current) == null)
            {
                // Una orden lo bajo del tanque (RTS): el estado de asiento quedo colgado.
                ClearVehicleSeatState();
                if (Rig.Mode == ControlMode.Fps) Rig.FollowOverShoulder(Brain.Current.transform, heightOffset: Brain.Current.Motor.EyeHeightDropSuave);
                return;
            }

            // El tanque se destruye y Vehicle.OnDestroyed() ya expulsa a
            // todo el mundo (Dismount reactiva el GameObject y lo
            // reposiciona) -- pero currentSeat es estado propio de este
            // componente, Vehicle no tiene forma de avisarle que ya no
            // hay que seguir tratando esto como "estoy adentro". Sin este
            // corte, la cámara se queda pegada a una carcasa quemada.
            if (Vehicle.IsDestroyed)
            {
                ClearVehicleSeatState();
                if (VehicleStatus != null) VehicleStatus.gameObject.SetActive(false);
                if (TurretAim != null) TurretAim.SetVisible(false);
                Rig.FollowOverShoulder(Brain.Current.transform, heightOffset: Brain.Current.Motor.EyeHeightDropSuave);
                return;
            }

            bool radialAbierto = OrdenesMenu != null && OrdenesMenu.Abierto;
            if (radialAbierto && mouse != null) OrdenesMenu.MoverSeleccion(mouse.delta.ReadValue());

            var motor = Vehicle.GetComponent<VehicleMotor>();
            // El freno solo es una accion real cuando quien maneja es el
            // jugador (currentSeat==Driver) y esta apretando [G] -- para
            // un pasajero o el conductor IA esto no aplica.
            bool isBraking = currentSeat == VehicleSeatRole.Driver && KeyBindings.IsPressed(KeyBindings.Frenar);
            if (VehicleStatus != null)
            {
                VehicleStatus.UpdateFrom(Vehicle, motor, isBraking);
                VehicleStatus.SetSeat(currentSeat);
            }

            if (KeyBindings.WasPressed(KeyBindings.SubirBajarVehiculo)
                || KeyBindings.WasPressed(KeyBindings.Interactuar))
            {
                if (!BloqueaAtajo("USÁ EL RADIAL: [Q] → TANQUE → BAJARME YO")) { ExitVehicle(); return; }
            }

            // Pedido explicito: "si estoy adentro, como digo que entren
            // los que esten cerca?" -- [U] no vivia aca, solo en
            // UpdateFps (a pie), asi que manejando o de artillero no
            // hacia nada. Mismo camino de a uno por apretada.
            if (AtajosDeTecladoHeredados && kb.uKey.wasPressedThisFrame)
            {
                var vehicleToFill = FindTheVehicle();
                if (vehicleToFill != null && !vehicleToFill.IsDestroyed && vehicleToFill.HasAnyRoom)
                {
                    var next = FindNextSquadmateToBoard(vehicleToFill);
                    if (next != null) OrderService.IssueMountOrder(next, vehicleToFill);
                    else RejectOrder("NO HAY MAS ALIADOS PARA SUBIR");
                }
            }

            // [G] todos suben, [I] todos bajan (menos vos): funcionan desde
            // cualquier asiento y desde la vista RTS del tanque. El panel de
            // teclas los muestra junto a los asientos.
            ActualizarPanelDeTeclas(kb != null && kb.tabKey.isPressed);
            if (AtajosDeTecladoHeredados && kb.gKey.wasPressedThisFrame) SubirATodos(Vehicle);
            if (AtajosDeTecladoHeredados && kb.iKey.wasPressedThisFrame) BajarATodos(Vehicle);
            if (panelDeTeclas != null)
            {
                if (kb.uKey.wasPressedThisFrame) panelDeTeclas.Destellar("U");
                if (kb.tKey.wasPressedThisFrame) panelDeTeclas.Destellar("T");
                if (kb.digit1Key.wasPressedThisFrame) panelDeTeclas.Destellar("1");
                if (kb.digit2Key.wasPressedThisFrame) panelDeTeclas.Destellar("2");
                if (kb.digit3Key.wasPressedThisFrame) panelDeTeclas.Destellar("3");
                if (kb.digit4Key.wasPressedThisFrame) panelDeTeclas.Destellar("4");
                if (kb.spaceKey.wasPressedThisFrame) panelDeTeclas.Destellar("Espacio");
            }

            // En RTS, adentro del vehículo: solo cámara top-down + la UI
            // del tanque, nada de manejar/artillar (eso es de la vista
            // FPS). [TAB] -- ya manejado en Update() -- es la puerta para

            if (Rig.Mode == ControlMode.Rts)
            {
                puestos.VistaTactica(kb, mouse);
                return;
            }

            var vb = Vehicle.GetComponent<VehicleBrain>();
            // BUG REAL que esto corrige: GetComponentInChildren<TurretWeapon>()
            // devolvia CUALQUIERA de los dos TurretWeapon del tanque (el del
            // cañon en "TurretPivot" y, desde que existe, el de la
            // metralleta en "MetralletaPivot") segun el orden de la
            // jerarquia -- ambiguo apenas se agrego un segundo. Cada asiento
            // busca el suyo por nombre, sin adivinar.
            var turret = Vehicle.TorretaCanon;
            var mgTurret = Vehicle.TorretaMetralleta;
            // El HUD de torreta es solo de quien esta apuntando un arma
            // montada: conduciendo no aporta nada y taparia la vista.
            if (TurretAim != null && currentSeat != VehicleSeatRole.Gunner && currentSeat != VehicleSeatRole.Passenger1) TurretAim.SetVisible(false);

            // Cambio de asiento con [1] conducir, [2] cañon, [3] metralleta,
            // [4] pasajero -- desde CUALQUIER asiento y hacia cualquiera:
            // libre (te mueves) u ocupado por un aliado (intercambian).
            // Antes solo funcionaba hacia un asiento LIBRE y con uno
            // ocupado la tecla no hacia nada, ni un aviso.
            VehicleSeatRole? asientoPedido = null;
            if (kb.digit1Key.wasPressedThisFrame) asientoPedido = VehicleSeatRole.Driver;
            else if (kb.digit2Key.wasPressedThisFrame) asientoPedido = VehicleSeatRole.Gunner;
            else if (kb.digit3Key.wasPressedThisFrame) { if (mgTurret != null) asientoPedido = VehicleSeatRole.Passenger1; else RejectOrder("ESTE VEHICULO NO TIENE METRALLETA"); }
            else if (kb.digit4Key.wasPressedThisFrame) asientoPedido = VehicleSeatRole.Passenger2;
            if (asientoPedido.HasValue && asientoPedido != currentSeat)
            {
                SwitchSeat(asientoPedido.Value);
                return;
            }

            // [T] manda el vehiculo adonde apunta la camara, sea cual sea
            // el asiento (conductor, cañon, metralleta o pasajero).
            OrdenDeVehiculoConT(kb);

            if (currentSeat == VehicleSeatRole.Driver) puestos.Conducir(kb, motor, vb);
            else if (currentSeat == VehicleSeatRole.Gunner) puestos.ApuntarCanon(mouse, turret, radialAbierto);
            else if (currentSeat == VehicleSeatRole.Passenger1) puestos.ApuntarMetralleta(mouse, mgTurret, radialAbierto);
            else UpdateVehicleCamera();

            // Pedido: se saco la linea larga de controles del vehiculo ("[Mouse] apuntar · [Click] disparar · ... [1] conducir · ... [E] bajar"),
            // tapaba el menu y repetia lo que ya dice la tabla de controles.
            SetInstructionText("");
        }
    }
}
