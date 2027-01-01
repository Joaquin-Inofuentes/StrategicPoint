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
    // Subir, bajar, cambiar de asiento y tomar el asiento que da la red o la vista tactica.
    sealed class MandoVehiculoAsientos : MandoVehiculoContexto
    {
        internal MandoVehiculoAsientos(IMandoVehiculo mando, EstadoDelVehiculo estado) : base(mando, estado) { }

        void PedirMiraFija(VehicleSeatRole? rol) { miraDelCanonFijada = rol == VehicleSeatRole.Gunner && MiraFijaPorDefecto; }

        internal void EnterVehicle(Vehicle vehicle)
        {
            if (vehicle == null) return;
            if (!vehicle.PuedeAbordar(Brain.Current, out var motivoNoAbordable))   // ronda 13 (punto 12)
            {
                RejectOrder(motivoNoAbordable);
                return;
            }
            if (torretaActual != null) SalirDeTorreta();
            var role = vehicle.IsSeatFree(VehicleSeatRole.Driver) ? VehicleSeatRole.Driver : vehicle.FirstFreeSeat();
            if (role == null)
            {
                // Antes esto fallaba en silencio: se apretaba [E] y no
                // pasaba nada, sin ninguna pista de si era porque el
                // vehiculo estaba lleno o porque algo mas fallo.
                if (ModeToast != null) ModeToast.Show("VEHICULO LLENO", 1.2f);
                return;
            }

            var driverSoldier = Brain.Current;
            if (!vehicle.Mount(driverSoldier, role)) return;

            EnterPossessedVehicleSeat(role.Value);
            Feedback.Accion(SfxKind.SeatChange, "SUBISTE AL TANQUE", vehicle.transform.position, Feedback.Ok, aviso: false, pulso: true, volumen: 0.5f);

            // Antes los aliados cercanos subian SOLOS con vos. Pedido
            // explicito: "al subirme al auto los aliados se suben, deberian
            // esperar la orden". Subir a la camioneta es una decision de
            // cada uno, no un efecto secundario de la tuya -- si querias
            // dejar a dos cubriendo una posicion, acercarte al vehiculo te
            // los levantaba sin avisar y no habia forma de evitarlo.
            //
            // Ahora suben con orden: [U] uno por vez (el mas cercano que
            // todavia no va en camino) o la orden de montaje apuntandole al
            // vehiculo en RTS. [I] los baja a todos.
            int esperando = 0;
            if (Squad != null)
            {
                foreach (var s in Squad)
                {
                    if (s == null || s == driverSoldier || !s.Health.IsAlive || !s.gameObject.activeInHierarchy) continue;
                    if (vehicle.RoleOf(s) != null) continue;
                    if (Vector3.Distance(s.transform.position, vehicle.transform.position) <= autoMountRadius)
                        esperando++;
                }
            }
            // El cambio se avisa: sin esto, el que ya tenia la costumbre
            // arranca creyendo que los lleva atras y los deja tirados.
            if (esperando > 0 && ModeToast != null)
                ModeToast.Show(esperando == 1 ? "1 ALIADO ESPERA - [Q] RADIAL > TANQUE > SUBIR TODOS" : $"{esperando} ALIADOS ESPERAN - [Q] RADIAL > TANQUE > SUBIR TODOS", 2.5f);
        }

        // Toma control de un asiento en el que el soldado poseído YA está
        // montado -- sea porque acaba de subir (EnterVehicle) o porque ya
        // estaba adentro y el jugador recién ahora vuelve a esa vista con
        // [TAB] o [F] desde RTS. No llama a Vehicle.Mount: eso ya pasó.
        internal void EnterPossessedVehicleSeat(VehicleSeatRole role)
        {
            currentSeat = role;
            PedirMiraFija(role);
            Vehicle.PlayerAboard = true;
            var vb = Vehicle.GetComponent<VehicleBrain>();
            if (role == VehicleSeatRole.Driver) { vb.Stop(); autoConduccion = false; vb.IsPlayerDriving = true; }

            // La vista de vehiculo es siempre en 3ra persona, y
            // CameraRig.FollowThirdPerson ya converge sola cada frame hacia
            // la pose del vehiculo (ver UpdateVehicleCamera). BeginFollowBlend
            // le pide que esta vez tarde 1s en llegar en vez de su
            // seguimiento ajustado de siempre -- pedido explicito.
            Rig.BeginFollowBlend(VehicleBlendSeconds);
        }

        // Aim, en RTS, apuntando a un vehículo con gente adentro: toma
        // control del conductor (o del primer ocupante si no hay
        // conductor) y pasa a la vista de manejo en primera persona, con
        // su propia UI (velocímetro, vida del vehículo, artillero).
        internal void EnterVehicleViewFromRts(Vehicle vehicle)
        {
            if (vehicle == null || vehicle.OccupantCount == 0 || vehicle.Bando == TeamId.Enemy) return;   // ronda 13 (punto 12): no se posee a la tripulacion enemiga
            var occupant = vehicle.Driver ?? vehicle.Occupants[0];
            if (occupant == null) return;

            if (!occupant.Health.IsAlive)
            {
                if (DeadNotice != null) DeadNotice.Show($"{occupant.DisplayName} esta muerto: no se puede poseer");
                OrderService.PlayRejectSound();
                return;
            }

            PossessionService.Swap(Brain, occupant);
            var role = vehicle.RoleOf(occupant);
            if (role == null) return;

            Rig.SetMode(ControlMode.Fps);
            EnterPossessedVehicleSeat(role.Value);
        }

        internal void ClearVehicleSeatState()
        {
            SP.UI.CapasDeHud.ModoTanque(false);
            MiraDeTorreta.Ocultar();
            if (currentSeat.HasValue && Vehicle != null)
            {
                Vehicle.PlayerAboard = false;
                var vb = Vehicle.GetComponent<VehicleBrain>();
                if (vb != null && currentSeat == VehicleSeatRole.Driver) vb.IsPlayerDriving = false;
            }
            currentSeat = null; miraDelCanonFijada = false;
        }

        // En red el asiento lo da el anfitrion: recien cuando llega cambian la camara y los controles. rol null = me baje.
        internal void AsientoDeRed(Vehicle v, VehicleSeatRole? rol)
        {
            if (rol.HasValue && v != null)
            {
                if (torretaActual != null) SalirDeTorreta();
                if (currentSeat.HasValue) ClearVehicleSeatState();
                Vehicle = v;
                EnterPossessedVehicleSeat(rol.Value);
                if (rol != VehicleSeatRole.Driver) inclinacionArtillero = Mathf.Max(inclinacionArtillero, InclinacionInicialArtillero);
                return;
            }
            if (!currentSeat.HasValue) return;
            ClearVehicleSeatState();
            MirillaView.Instancia?.Ocultar();
            if (Brain.Current == null) return;
            if (Rig.Mode == ControlMode.Rts) Rig.SetRtsView(Brain.Current.transform.position);
            else Rig.FollowOverShoulder(Brain.Current.transform, heightOffset: Brain.Current.Motor.EyeHeightDropSuave);
        }

        internal void ExitVehicle()
        {
            if (Brain.Current == null) return;
            if (SP.Red.CampanaEnRed.SoyInvitado) { Vehicle.Dismount(Brain.Current); return; }
            Feedback.Accion(SfxKind.SeatChange, "BAJASTE DEL TANQUE", Vehicle.transform.position, Feedback.Info, aviso: true, pulso: false, volumen: 0.5f);
            Vehicle.Dismount(Brain.Current);
            var vb = Vehicle.GetComponent<VehicleBrain>();
            if (currentSeat == VehicleSeatRole.Driver) vb.IsPlayerDriving = false;
            Vehicle.PlayerAboard = false;
            currentSeat = null; miraDelCanonFijada = false;
            SP.UI.CapasDeHud.ModoTanque(false);   // sin esto el HUD de a pie quedaba en alfa 0 (modo tanque) al bajar con [E]
            // Bug #060: al bajar (fin del viaje) la mira del cañon y la mirilla quedaban pegadas en pantalla a pie.
            MirillaView.Instancia?.Ocultar();
            MiraDeTorreta.Ocultar();

            // Si venías viendo el vehículo desde arriba (RTS), bajarte no
            // debe dejar la cámara con una posición/rotación de FPS
            // colgada mientras el modo sigue en ortográfico: hay que
            // recentrar la vista RTS en vez de FollowFps.
            if (Rig.Mode == ControlMode.Rts) Rig.SetRtsView(Brain.Current.transform.position);
            else Rig.FollowOverShoulder(Brain.Current.transform, heightOffset: Brain.Current.Motor.EyeHeightDropSuave);
        }

        internal void SwitchSeat(VehicleSeatRole newRole)
        {
            var soldier = Brain.Current;
            if (soldier == null || Vehicle == null) return;
            if (Vehicle.IsMountAnimating(soldier)) return;
            if (Vehicle.RoleOf(soldier) == newRole) return;

            var vb = Vehicle.GetComponent<VehicleBrain>();

            var ocupante = Vehicle.SoldierInSeat(newRole);
            if (ocupante != null)
            {
                // Asiento ocupado por un aliado: intercambian. Antes esto se
                // rechazaba ("ASIENTO OCUPADO") o, mas abajo, Mount caia a
                // OTRO asiento distinto al pedido.
                if (ocupante.Health == null || !ocupante.Health.IsAlive || Vehicle.IsMountAnimating(ocupante)
                    || !Vehicle.SwapSeats(soldier, ocupante))
                {
                    RejectOrder("ASIENTO OCUPADO");
                    return;
                }
                if (ModeToast != null) ModeToast.Show($"CAMBIAS DE ASIENTO CON {ocupante.DisplayName.ToUpperInvariant()}", 1.2f);
            }
            else
            {
                // Libera el asiento actual sin reaparecer al soldado afuera.
                Vehicle.MoveToSeat(soldier, newRole);
            }

            autoConduccion = false;
            // #277: el artillero siempre empieza mirando hacia abajo (al terreno por delante), nunca al cielo ni al horizonte heredado del asiento anterior.
            if (newRole == VehicleSeatRole.Gunner || newRole == VehicleSeatRole.Passenger1) inclinacionArtillero = Mathf.Max(inclinacionArtillero, InclinacionInicialArtillero);
            if (currentSeat == VehicleSeatRole.Driver) vb.IsPlayerDriving = false;
            // Se lee el asiento REAL tras montar, no se asume newRole: si
            // alguna vez Mount vuelve a caer a un asiento distinto (otra
            // carrera, otro llamador que no valido antes), currentSeat
            // sigue reflejando la verdad en vez de mentir.
            currentSeat = Vehicle.RoleOf(soldier) ?? newRole;
            PedirMiraFija(currentSeat);
            if (currentSeat == VehicleSeatRole.Driver) vb.IsPlayerDriving = true;
            // BUG REAL que esto corrige: decia "se monto en la metralleta"
            // para el asiento del CAÑON (el que dispara obuses explosivos/
            // perforantes) -- confundia las dos armas del tanque entre si.
            // Ahora cada asiento nombra la suya.
            if (newRole == VehicleSeatRole.Gunner) GameLog.Line("Se montó en el cañón");
            if (newRole == VehicleSeatRole.Passenger1) GameLog.Line("Se montó en la metralleta");

            Feedback.Accion(SfxKind.SeatChange, ocupante != null ? "INTERCAMBIO DE ASIENTO" : "CAMBIO DE ASIENTO", Vehicle.transform.position,
                Feedback.Info, aviso: false, pulso: false, volumen: 0.5f);

            // La vista de vehiculo es siempre en 3ra persona orbitando el
            // chasis (Vehicle.transform): cambiar de asiento no mueve el
            // punto de origen de la camara, pero igual se pide 1s de lerp
            // -- es el mismo gesto que entrar por primera vez.
            Rig.BeginFollowBlend(VehicleBlendSeconds);
        }
    }
}
