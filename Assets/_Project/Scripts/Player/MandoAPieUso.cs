using System;
using System.Collections;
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
using SP.Interaction;

namespace SP.Player
{
    // [E] a pie: ametralladora fija, revivir, subir al vehiculo, equipar y el cartel de lo que haria.
    sealed class MandoAPieUso : MandoAPieContexto
    {
        readonly MandoAPieRevivir revivir;
        internal MandoAPieUso(IMandoAPie mando, MandoAPieRevivir revivirParte) : base(mando) { revivir = revivirParte; }
        Soldier FindNearestDownedAlly() => revivir.FindNearestDownedAlly();
        void DetenerAnimacionDeRevivir() => revivir.DetenerAnimacionDeRevivir();
        void UpdateRevivalHold(Soldier caido) => revivir.UpdateRevivalHold(caido);
        CirculoDeProgreso circuloRevivir => revivir.circuloRevivir;

        // true = la ametralladora se quedo con este cuadro.
        internal bool Torreta(AimResult result)
        {
            // Ametralladora fija: [E] la ocupa (apuntandole o parado junto a ella) y [E] la deja.
            if (TorretaFijaActiva)
            {
                if (eToque || KeyBindings.WasPressed(KeyBindings.SubirBajarVehiculo))
                { if (!BloqueaAtajo("USÁ EL RADIAL: [Q] → TORRETA FIJA → SALIR")) SalirDeTorreta(); }
                else SetInstructionText("[Mouse] apuntar (arco limitado) · [Click] disparar · [Click der.] mirar por la mira · [R] recargar · [E] salir de la torreta · [TAB] vista RTS");
                if (TorretaFijaActiva) return true;
            }
            else if (eToque)
            {
                var t = result.Type == AimTargetType.Torreta ? result.Torreta : TorretaFija.MasCercana(Brain.Current.transform.position, TorretaFija.AlcanceDeUso);
                if (t != null && FindNearestPickup(Brain.Current.transform.position) == null && !(Vehicle != null && Vector3.Distance(Brain.Current.transform.position, Vehicle.transform.position) <= interactRadius))
                {
                    if (BloqueaAtajo("USÁ EL RADIAL: [Q] → TORRETA FIJA → USAR")) return true;
                    UsarTorreta(t); return true;
                }
            }
            return false;
        }

        internal void Cercania(AimResult result, Ray ray)
        {
            // A4: revivir a un caido tiene prioridad sobre subir al vehiculo
            // o equipar un arma -- si hay un compañero caido al alcance,
            // sostener [E] es lo unico que [E] hace ese frame.
            var caidoCercano = FindNearestDownedAlly();
            if (caidoCercano != null)
            {
                UpdateRevivalHold(caidoCercano);
                return;
            }
            DetenerAnimacionDeRevivir();
            EngranajeDeRevivir.Ocultar();
            if (circuloRevivir != null && !DemolicionEnCurso) circuloRevivir.SetVisible(false);

            // Interacción por cercanía (no por puntería): subir al vehículo
            // o equipar un arma tirada en el piso.
            var nearVehicle = Vehicle != null && !Vehicle.IsDestroyed && Vector3.Distance(Brain.Current.transform.position, Vehicle.transform.position) <= interactRadius
                ? Vehicle : null;
            var nearPickup = FindNearestPickup(Brain.Current.transform.position);

            // 201: antes [E] hacia las dos cosas y el vehiculo ganaba
            // siempre, asi que parado al lado de un vehiculo Y de un arma
            // tirada, el arma era INALCANZABLE. Ahora [X] es subir/bajar y
            // [E] queda como interactuar puro, prefiriendo el pickup. [E]
            // sobre el vehiculo se conserva como alias heredado para no
            // romper la memoria muscular de golpe.
            if (KeyBindings.WasPressed(KeyBindings.SubirBajarVehiculo) && nearVehicle != null)
            {
                if (!BloqueaAtajo("USÁ EL RADIAL: [Q] → TANQUE → SUBIRME YO")) EnterVehicle(nearVehicle);
            }
            else if (eToque)
            {
                if (nearPickup != null) nearPickup.EquipOn(Brain.Current.Weapon, Brain.Current.Id);
                else if (nearVehicle != null && !BloqueaAtajo("USÁ EL RADIAL: [Q] → TANQUE → SUBIRME YO")) EnterVehicle(nearVehicle);
            }

            var torretaCerca = TorretaFija.MasCercana(Brain.Current.transform.position, TorretaFija.AlcanceDeUso);
            // Un IInteractable en la mira o pegado al jugador manda sobre el resto del
            // cartel: es lo que un TAP de [Q] va a disparar (ver TryInteractuarConMira),
            // asi que el jugador tiene que poder leer ANTES de tocar la tecla que hay
            // algo interactuable y que hace.
            // Bug #083/#084: [E] frente a un muro sin poder demolerlo (rol equivocado o indestructible) dice por que.
            if (nearVehicle == null && nearPickup == null && !(torretaCerca != null && torretaCerca.Libre) && !currentSeat.HasValue)
                Demolicion.AvisarSiNoSePuede(Brain.Current, result, ray, KeyBindings.WasPressed(KeyBindings.Interactuar));
            var promptInteraccion = PromptDeInteraccion();
            var radial = SufijoDelRadial(promptInteraccion != null || nearVehicle != null || (torretaCerca != null && torretaCerca.Libre));
            SetInstructionText(promptInteraccion != null ? promptInteraccion + radial
                : nearVehicle != null ? "[E] Subir al vehículo" + radial
                : nearPickup != null ? $"[E] Equipar {nearPickup.Kind}"
                : torretaCerca != null && torretaCerca.Libre ? "[E] Usar la ametralladora fija" + radial
                : BuildFpsInstruction(result));
        }
    }
}
