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
    // Recarga, gatillo, cambio de arma y cuchillo.
    sealed class MandoAPieDisparo : MandoAPieContexto
    {
        internal MandoAPieDisparo(IMandoAPie mando) : base(mando) { }

        float emptyClickCooldown;
        float disparoPedidoHasta;

        internal void HudYRecarga()
        {
            if (WeaponStatus != null) WeaponStatus.UpdateFrom(Brain.Current.Weapon);
            if (AimUiRef != null) AimUiRef.UpdateAmmoWarning(Brain.Current.Weapon);
            if (AimUiRef != null) AimUiRef.UpdateReloadCircle(Brain.Current.Weapon);
            if (KeyBindings.WasPressed(KeyBindings.Recargar) || MandoFps.Recargar)
            {
                bool yaRecargaba = Brain.Current.Weapon.IsReloading;
                Brain.Current.Weapon.Reload();
                if (!yaRecargaba && Brain.Current.Weapon.IsReloading)
                    Feedback.Visual("RECARGANDO", Brain.Current.transform.position, Feedback.Warn, aviso: false, pulso: false);   // el sonido lo pone WeaponHolder.StartReload
                else if (!yaRecargaba)
                {
                    // Recarga rechazada: antes no pasaba nada y parecia que la tecla no respondia.
                    var wh = Brain.Current.Weapon;
                    OrderService.PlayRejectSound();
                    Feedback.Visual(wh.CurrentAmmo >= wh.MagazineSize ? "CARGADOR LLENO" : "SIN MUNICION DE RESERVA", Brain.Current.transform.position, Feedback.Warn, aviso: false, pulso: false);
                }
            }
            // La vida del poseido vive SOLO en el roster (abajo a la izquierda):
            // el panel "VIDA" de la esquina derecha repetia el mismo dato.
            if (PlayerHealth != null) PlayerHealth.gameObject.SetActive(false);
        }

        internal void Gatillo(Mouse mouse, Ray ray)
        {
            // isPressed (no wasPressedThisFrame): antes habia que
            // clickear una vez por bala incluso con un rifle. Ahora
            // mantener el boton dispara a la cadencia real del arma
            // (fireCooldown), que ya es distinta por WeaponKind.
            // Con dedos en la pantalla el boton del mouse no dispara (hay navegadores que inventan un clic despues de cada toque).
            bool mouseDispara = mouse != null && !MandoTactil.IgnorarMouse;
            if (mouseDispara && mouse.leftButton.wasPressedThisFrame) disparoPedidoHasta = Time.time + MemoriaDeDisparo;
            if (((mouseDispara && mouse.leftButton.isPressed) || MandoFps.Disparar || Time.time < disparoPedidoHasta) && !ReviviendoActivo)
            {
                bool emptyBeforeFire = Brain.Current.Weapon.CurrentAmmo <= 0 && !Brain.Current.Weapon.IsReloading;
                // El mismo punto que ya muestra la mira (result.Point): si
                // no golpeo nada (apuntando al cielo) se usa un punto lejano
                // sobre el mismo rayo de camara, nunca Vector3.zero.
                Vector3 aimPoint = Aim.PuntoDeTiro(ray, Brain.Current);   // el solido real bajo la cruz (no el punto de cobertura ni el cuerpo de un aliado)
                bool fired = Brain.Fire(aimPoint);
                if (fired) disparoPedidoHasta = 0f;
                // Clic seco de gatillo vacio: solo si de verdad no
                // disparo por falta de municion (no por estar en
                // cooldown normal entre tiros, que no deberia sonar
                // como un fallo).
                if (!fired && emptyBeforeFire && emptyClickCooldown <= 0f)
                {
                    emptyClickCooldown = 0.3f;
                    Brain.Current.Weapon.SonarGatilloVacio();

                    // Sin municion de verdad (ni cargador ni reservas): aviso
                    // en pantalla + log, y cambio solo a la primera arma del
                    // loadout que si tenga con que disparar.
                    if (Brain.Current.Weapon.SinMunicionTotal)
                    {
                        Debug.Log("SIN MUNICION");
                        Feedback.Visual("SIN MUNICION", Brain.Current.transform.position, Feedback.Bad, aviso: true, pulso: false);
                        Brain.Current.Weapon.CambiarASiguienteConMunicion();
                    }
                }
            }
            emptyClickCooldown = Mathf.Max(0f, emptyClickCooldown - Time.deltaTime);
        }

        internal void CambiarDeArmaYCuchillo(Keyboard kb, Mouse mouse)
        {
            // BUG REAL: wasPressedThisFrame no "consume" la tecla -- el
            // mismo apretar de [1]/[2]/[3] para elegir una orden del menu
            // ([Q] sostenido, ver ResolverGestoDeQ) tambien llegaba ACA en
            // el mismo frame y re-equipaba el arma correspondiente sin que
            // el jugador lo pidiera. Mientras el menu esta abierto, estas
            // teclas son suyas.
            bool menuDeOrdenesAbierto = OrdenesMenu != null && OrdenesMenu.Abierto;
            if (!menuDeOrdenesAbierto)
            {
                // Las teclas 1/2/3 son las RANURAS del loadout de la clase que se maneja
                // (asalto: fusil/pistola/lanzacohetes; flanqueador: metralleta/pistola/escopeta...).
                TickReordenarEscuadra(kb);
                TickArsenal(kb);
                if (kb.digit1Key.wasPressedThisFrame) EquipSlot(0);
                if (kb.digit2Key.wasPressedThisFrame) EquipSlot(1);
                if (kb.digit3Key.wasPressedThisFrame) EquipSlot(2);
            }

            // 206: cambiar de arma con la rueda, la convencion del genero.
            // No colisiona con el zoom RTS por construccion: esta rama solo
            // se alcanza con Rig.Mode == Fps y sin asiento de vehiculo, y
            // los dos lectores de rueda para zoom viven en ramas de RTS.
            if (mouse != null)
            {
                float wheel = mouse.scroll.ReadValue().y;
                if (Mathf.Abs(wheel) > 0.01f) CycleWeapon(wheel > 0f ? +1 : -1);
            }
            if (MandoFps.ArmaSiguiente) CycleWeapon(+1);
            if (MandoFps.ArmaAnterior) CycleWeapon(-1);

            // Pedido explicito: "con V quiero q sea el ataque de cuchillo
            // rapido". No pasa por Brain.Fire() ni depende del arma a
            // distancia equipada -- es una accion aparte con su propio
            // enfriamiento (ver WeaponHolder.TryMelee), asi que funciona
            // igual sin importar si llevas rifle, pistola o pesada.
            // G1 (#75, 2026-12-15): "cuando apunto a un aliado y aprieto F cambio a el: quiero que solo sea con Q". [F] es SIEMPRE el cuchillo (tambien con la mira
            // sobre un aliado o su rombo); cambiar de soldado es solo del toque de [Q] (ResolverGestoDeQ -> POSEER) y de [F1]-[F3]/radial.
            if (KeyBindings.WasPressed(KeyBindings.AtaqueCuchillo) && !(OrdenesMenu != null && OrdenesMenu.Abierto))
                Brain.Current.Weapon.TryMelee();
        }
    }
}
