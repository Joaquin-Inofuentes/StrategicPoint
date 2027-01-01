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
    // La camara de 3ra persona del vehiculo, la mira del arma y la sensacion de velocidad.
    sealed class MandoVehiculoCamara : MandoVehiculoContexto
    {
        internal MandoVehiculoCamara(IMandoVehiculo mando, EstadoDelVehiculo estado) : base(mando, estado) { }

        // La vista de vehiculo -- manejando o de artillero -- es siempre en
        // 3ra persona. Pedido explicito: antes el conductor veia en
        // primera persona (el ancla "DriverEye") y solo el artillero (o
        // con [V]) pasaba a 3ra, una inconsistencia entre asientos que
        // ademas hacia mas dificil ver el vehiculo entero al manejar.
        // BUG REAL (cosmetico, no de gameplay): el parametro "anchor" no se
        // usaba para nada -- FollowThirdPerson siempre orbita
        // Vehicle.transform sin importar que ancla se le pase. Los tres
        // llamadores (conductor, cañon, metralleta) calculaban
        // DriverEye/GunnerEye/MetralletaEye y los pasaban para nada, lo que
        // hacia parecer que "faltaba" un ancla propia por asiento cuando en
        // realidad NINGUNO se usaba jamas: la vista de vehiculo es a
        // proposito la misma orbita de 3ra persona sobre el chasis para
        // cualquier asiento (pedido explicito de una sesion anterior). Se
        // saca el parametro muerto en vez de dejarlo prometiendo algo que
        // no hace.
        internal void UpdateVehicleCamera()
        {
            Rig.FollowThirdPerson(Vehicle.transform, 8f, 3.5f);
            ApplyVehicleCameraFeel();
            ApplyVehicleSpeedFx();
        }

        // Pedido explicito: "quiero q cuando este usando la torreta la
        // camara rote mirando hacia donde apunto". Cañon y metralleta
        // llaman a esta en vez de UpdateVehicleCamera: la camara orbita
        // el forward del ARMA (gira con el mouse), no el del casco.
        // Mantener click derecho: la camara pasa a la MIRA del arma (primera persona sobre el canon
        // o la metralleta), con zoom y una reticula de optica. Sin apuntar, sigue en tercera persona.
        internal void UpdateVehicleCameraAimed(Transform aimSource, TurretWeapon arma = null, ReticleStyle reticula = ReticleStyle.Artillero, bool conMira = true)
        {
            if (aimSource != null)
            {
                // El canon mira por un periscopio sobre el techo de la torreta (0,7 m sobre el pivote, un poco
                // adelantado: se ve el tubo abajo); la metralleta, desde detras y arriba del arma.
                bool esCanon = conMira;
                // Con el cañon inclinado, 'up' de la torreta se tumba y el periscopio quedaba enterrado en el casco (pantalla marron):
                // la altura se mide en vertical de mundo y el adelanto en horizontal.
                Vector3 planoFwd = Vector3.ProjectOnPlane(aimSource.forward, Vector3.up);
                planoFwd = planoFwd.sqrMagnitude > 1e-4f ? planoFwd.normalized : Vehicle.transform.forward;
                Vector3 miraPos = aimSource.position + Vector3.up * (esCanon ? 1.15f : 0.28f) + (esCanon ? planoFwd * 0.15f : -aimSource.forward * 0.4f);
                // La camara (y la mira del periscopio) usan la inclinacion del jugador, no la del tubo: el tubo agrega el arco
                // balistico encima, y si la mira siguiera al tubo se realimentaria (cada frame apuntaria un poco mas arriba).
                var miraRot = Quaternion.Euler(inclinacionArtillero, Quaternion.LookRotation(planoFwd, Vector3.up).eulerAngles.y, 0f);
                Rig.FollowThirdPersonAimed(Vehicle.transform.position + Vector3.up * 1f, aimSource.forward, 8f, 3.5f,
                    miraPos, miraRot, inclinacionArtillero);
            }
            else
                Rig.FollowThirdPerson(Vehicle.transform, 8f, 3.5f);

            var canvasRoot = AimUiRef != null ? AimUiRef.transform.parent : null;
            var mirilla = MirillaView.Asegurar(canvasRoot);
            if (mirilla != null)
                mirilla.Actualizar(conMira && Rig.EstaConZoom && Rig.AdsBlend > 0.55f, reticula,
                    arma != null && arma.IsOnTarget() ? new Color(0.45f, 1f, 0.55f) : new Color(1f, 0.9f, 0.5f));
            bool periscopio = conMira && Rig.EstaConZoom && Rig.AdsBlend > 0.55f;
            if (TurretAim != null && periscopio) TurretAim.SetVisible(false);
            // Mira propia del artillero: cruceta + anillo de vida del enemigo + anillo de recarga + rombo de impacto (ver MiraDeTorreta).
            MiraDeTorreta.Actualizar(canvasRoot, Rig.Cam, arma, Vehicle != null ? Vehicle.transform : null, conMira, periscopio);
            ApplyVehicleCameraFeel();
            ApplyVehicleSpeedFx();
        }

        // Sin esto la camara del vehiculo esta rigidamente pegada al
        // ancla frame a frame: un tanque de varias toneladas se sentia
        // igual de liviano que una camara flotando. Se suma DESPUES de
        // posicionar la camara (Rig.FollowAnchor/FollowThirdPerson ya
        // corrieron), como un empujon extra, sin que CameraRig tenga que
        // saber nada de vehiculos.
        float vehiclePrevSpeed;

        // 178 desenfoque de movimiento y 182 viñeta de velocidad: manejar
        // a fondo se veia igual que estar detenido salvo por el numerito
        // del velocimetro. Los dos leen la MISMA fraccion de velocidad,
        // asi que se calculan una sola vez y en un solo lugar.
        void ApplyVehicleSpeedFx()
        {
            if (Vehicle == null) return;
            var motor = Vehicle.GetComponent<VehicleMotor>();
            if (motor == null) return;

            float speedFrac = Mathf.Clamp01(Mathf.Abs(motor.CurrentSpeed) / Mathf.Max(0.01f, motor.MaxSpeed));
            var postFx = SP.Presentation.PostFxDirector.Instance;
            if (postFx != null) postFx.SetSpeedBlur(speedFrac);
            if (DamageVignette != null) DamageVignette.SetSpeedFraction(speedFrac);
        }

        void ApplyVehicleCameraFeel()
        {
            if (Rig.IsTransitioning || Vehicle == null) return;
            var motor = Vehicle.GetComponent<VehicleMotor>();
            if (motor == null) return;

            // Inercia: empuje en sentido contrario a como cambio la
            // velocidad este frame (acelerar empuja hacia atras, frenar
            // empuja hacia adelante), no a la velocidad en si.
            float speedDelta = motor.CurrentSpeed - vehiclePrevSpeed;
            vehiclePrevSpeed = motor.CurrentSpeed;
            Vector3 inertiaOffset = -Vehicle.transform.forward * Mathf.Clamp(speedDelta * 0.12f, -0.25f, 0.25f);

            // Sacudida proporcional a la velocidad actual: sin fisica
            // real, el desplazamiento del VehicleMotor es perfectamente
            // liso, como deslizarse sobre hielo. Ruido Perlin en vez de
            // Random puro para que no tiemble a los saltos entre frames.
            float speedFrac = Mathf.Abs(motor.CurrentSpeed) / Mathf.Max(0.01f, motor.MaxSpeed);
            float shakeAmount = speedFrac * 0.035f;
            Vector3 shakeOffset = new Vector3(
                (Mathf.PerlinNoise(Time.time * 18f, 0.37f) - 0.5f) * shakeAmount,
                (Mathf.PerlinNoise(0.71f, Time.time * 18f) - 0.5f) * shakeAmount,
                0f);

            // Antes esto escribia transform.position directo, saltandose el
            // presupuesto de sacudida del rig: la inercia del vehiculo se
            // sumaba encima de cualquier otra sacudida sin tope alguno.
            // AddFrameOffset la mete por el canal continuo, que si esta
            // acotado y respeta el interruptor de efectos de camara.
            Rig.AddFrameOffset(inertiaOffset + shakeOffset);
        }
    }
}
