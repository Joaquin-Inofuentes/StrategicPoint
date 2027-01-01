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
    // Lo que hace cada puesto en un cuadro: vista tactica, conductor, canon y metralleta.
    sealed class MandoVehiculoPuestos : MandoVehiculoContexto
    {
        readonly MandoVehiculoCamara camara;
        readonly MandoVehiculoPunteria punteria;
        internal MandoVehiculoPuestos(IMandoVehiculo mando, EstadoDelVehiculo estado, MandoVehiculoCamara camara, MandoVehiculoPunteria punteria) : base(mando, estado) { this.camara = camara; this.punteria = punteria; }

        void UpdateVehicleCamera() => camara.UpdateVehicleCamera();
        void UpdateVehicleCameraAimed(Transform aimSource, TurretWeapon arma = null, ReticleStyle reticula = ReticleStyle.Artillero, bool conMira = true) => camara.UpdateVehicleCameraAimed(aimSource, arma, reticula, conMira);
        void ApuntarConLaCamara(TurretWeapon arma, float deltaY) => punteria.ApuntarConLaCamara(arma, deltaY);

        internal void VistaTactica(Keyboard kb, Mouse mouse)
        {
            Vector3 pan = Vector3.zero;
            if (kb.wKey.isPressed) pan += Vector3.forward;
            if (kb.sKey.isPressed) pan += Vector3.back;
            if (kb.dKey.isPressed) pan += Vector3.right;
            if (kb.aKey.isPressed) pan += Vector3.left;
            if (pan.sqrMagnitude > 0.0001f) Rig.Pan(pan.normalized * rtsPanSpeed * Time.deltaTime);

            if (mouse != null)
            {
                float scroll = mouse.scroll.ReadValue().y;
                if (Mathf.Abs(scroll) > 0.01f) Rig.ZoomHaciaCursor(scroll * rtsZoomSpeed * Time.deltaTime, mouse.position.ReadValue());
            }

            if (TurretAim != null) TurretAim.SetVisible(false);
            SetInstructionText("[TAB] volver a manejar en primera persona   ·   [Rueda] zoom hacia el cursor   ·   [Q] radial   ·   [E] bajar");
        }

        internal void Conducir(Keyboard kb, VehicleMotor motor, VehicleBrain vb)
        {
            float throttle = (kb.wKey.isPressed ? 1f : 0f) + (kb.sKey.isPressed ? -1f : 0f);
            float steer = (kb.dKey.isPressed ? 1f : 0f) + (kb.aKey.isPressed ? -1f : 0f);
            // Mando y pantalla tactil: el stick izquierdo maneja (antes el mando no llegaba al vehiculo).
            var mandoManejar = MandoFps.Mover;
            if (mandoManejar.sqrMagnitude > 0f) { throttle = Mathf.Clamp(throttle + mandoManejar.y, -1f, 1f); steer = Mathf.Clamp(steer + mandoManejar.x, -1f, 1f); }
            bool frenando = KeyBindings.IsPressed(KeyBindings.Frenar);

            // Conduccion automatica: se activa con [T] (ver
            // OrdenDeVehiculoConT). Mientras la orden siga viva el
            // VehicleBrain maneja solo, y el jugador recupera el volante
            // apenas toca WASD o el freno -- ahi se cancela la orden.
            if (autoConduccion)
            {
                if (!vb.HasOrder) autoConduccion = false;
                else if (Mathf.Abs(throttle) > 0.01f || Mathf.Abs(steer) > 0.01f || frenando)
                {
                    vb.Stop();
                    autoConduccion = false;
                }
            }

            if (autoConduccion)
            {
                vb.IsPlayerDriving = false;
            }
            else
            {
                vb.IsPlayerDriving = true;
                if (frenando) motor.Brake(Time.deltaTime);
                else motor.Drive(throttle, steer, Time.deltaTime);
            }

            UpdateVehicleCamera();
        }

        internal void ApuntarCanon(Mouse mouse, TurretWeapon turret, bool radialAbierto)
        {
            if (mouse != null && turret != null)
            {
                // El mouse ya no gira el cañon directo: mueve el
                // angulo OBJETIVO, y el cañon lo persigue a velocidad
                // limitada. Es lo que le da peso a la torreta -- y lo
                // que hace que el reticulo de "ya llegue / todavia
                // girando" tenga algo que informar.
                var delta = radialAbierto ? Vector2.zero : MiraDelMouse.Delta(mouse);
                if (Rig.EstaConZoom) delta /= Mathf.Pow(Mathf.Max(1f, Rig.ZoomFactor), 0.75f);   // mira mas fina con zoom, como a pie
                turret.AddDesiredYaw(delta.x * turretSensitivity);
                // Bug #047: el mouse vertical inclina la CAMARA (se puede mirar el suelo o levantar la vista) y el cañon
                // eleva solo, con el arco balistico, para que el obus caiga donde esta la mira. Antes movia el tubo pero la
                // camara quedaba fija: no se veia a donde iba el tiro.
                ApuntarConLaCamara(turret, delta.y);
                turret.TickPlayerAim(Time.deltaTime);
                if (mouse.leftButton.wasPressedThisFrame && !turret.TryFire()) RejectOrder("CANON RECARGANDO");   // antes el clic en cooldown no daba ninguna respuesta

                // El artillero usaba el mismo FOV que caminando, asi
                // que apuntar a distancia era adivinar. El zoom de
                // mirilla existia a pie pero se desactivaba adrede en
                // vehiculo; con el arco balistico hace mas falta aca.
                // R14 (#7): "menos zoom, alejado el doble": la mira del canon pasa de x3,5 a x1,75 (antes FOV ~18, ahora ~34).
                Rig.SetZoomFactor(1.75f);
                if (MiraFijaPorDefecto)
                {
                    if (!radialAbierto && mouse.rightButton.wasPressedThisFrame) miraDelCanonFijada = !miraDelCanonFijada;
                    zoomDeseadoEnVehiculo = miraDelCanonFijada;
                }
                else zoomDeseadoEnVehiculo = mouse.rightButton.isPressed;

                // [R] alterna municion: explosiva de area o
                // perforante de daño concentrado.
                if (KeyBindings.WasPressed(KeyBindings.Recargar))
                {
                    turret.CycleAmmo();
                    if (ModeToast != null)
                        ModeToast.Show(turret.Ammo == TurretWeapon.AmmoType.Explosive ? "MUNICION EXPLOSIVA" : "MUNICION PERFORANTE", 1.1f);
                }
            }
            if (TurretAim != null) TurretAim.UpdateFrom(turret);

            UpdateVehicleCameraAimed(turret != null ? turret.transform : null, turret, ReticleStyle.Artillero);
        }

        // Pedido explicito: "ahora es cañon y metralleta y conductor" --
        // un tercer puesto operable de verdad, no un pasajero mudo.
        // Mismo patron que el artillero del cañon (mouse apunta, click
        // dispara) pero sobre mgTurret -- su propio TurretWeapon,
        // independiente del cañon (ver MetralletaPivot).
        internal void ApuntarMetralleta(Mouse mouse, TurretWeapon mgTurret, bool radialAbierto)
        {
            if (mouse != null && mgTurret != null)
            {
                var delta = radialAbierto ? Vector2.zero : MiraDelMouse.Delta(mouse);
                if (Rig.EstaConZoom) delta /= Mathf.Pow(Mathf.Max(1f, Rig.ZoomFactor), 0.75f);   // mira mas fina con zoom, como a pie
                mgTurret.AddDesiredYaw(delta.x * turretSensitivity);
                ApuntarConLaCamara(mgTurret, delta.y);
                mgTurret.TickPlayerAim(Time.deltaTime);
                if (mouse.leftButton.isPressed) mgTurret.TryFire();
                // Ronda 12: la metralleta del tanque se apunta con la mirilla NORMAL (la misma que la torreta fija):
                // sin zoom ni optica, el clic derecho no hace nada aca.
                zoomDeseadoEnVehiculo = false;
            }
            if (TurretAim != null) TurretAim.UpdateFrom(mgTurret);

            UpdateVehicleCameraAimed(mgTurret != null ? mgTurret.transform : null, mgTurret, ReticleStyle.Anillo, conMira: false);
        }
    }
}
