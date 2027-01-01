using UnityEngine;
using SP.Actors;
using static SP.CameraSystem.CameraRig;

namespace SP.CameraSystem
{
    // Seguimiento del soldado o del vehiculo.
    internal sealed class CameraRigSeguimiento : CameraRigContexto
    {
        readonly CameraRigTransicion transicion;
        readonly CameraRigCuadro cuadro;

        internal CameraRigSeguimiento(CameraRig m, CameraRigTransicion transicion, CameraRigCuadro cuadro) : base(m)
        { this.transicion = transicion; this.cuadro = cuadro; }

        float BlendEased() => transicion.BlendEased();
        Quaternion BlendLookThenFrame(Vector3 lookAtPoint, Quaternion finalFrameRot, float eased) => transicion.BlendLookThenFrame(lookAtPoint, finalFrameRot, eased);
        void QuitarOffsetPrevio() => cuadro.QuitarOffsetPrevio();

        internal void FollowFps(Soldier soldier)
        {
            if (soldier == null || IsTransitioning) return;
            Transform eye = soldier.EyeAnchor != null ? soldier.EyeAnchor : soldier.transform;
            transform.position = eye.position;
            transform.rotation = eye.rotation * Quaternion.Euler(-(pitch + recoilPitch), 0f, 0f);
        }

        // puede mostrar ni el cuerpo ni la espalda de quien la lleva. Por
        // encima del hombro, a diferencia de FollowThirdPerson (pensado
        // para vehiculos, que no cabecean): acá el pitch del mouse SI
        // mueve la camara -- si no, apuntar arriba/abajo a pie dejaria de
        // funcionar apenas se dejo de mirar desde el ojo.
        // Altura 10% mas baja que antes (1.7 -> 1.53): pedido explicito
        // ("que la camara este un 10% abajo"), medido sobre esta vista
        // por encima del hombro, que es la que el jugador tiene puesta la
        // mayor parte del tiempo a pie.
        // heightOffset: cuanto restarle a la altura fija del pivote -- lo
        // usa el agachado (ver SoldierMotor.EyeHeightDrop) para que la
        // camara baje junto con el cuerpo en vez de quedarse flotando a la
        // altura de pie de siempre. 0 = sin cambios, comportamiento previo.
        //
        // Pedido explicito: "la camara estara con el soldado actual
        // encuadrado a la izquierda". Antes la camara vivia justo detras
        // del pivote mirando derecho adelante: el soldado quedaba
        // perfectamente centrado (tapando su propio punto de mira). El
        // desplazamiento lateral mueve la CAMARA hacia la derecha del
        // cuerpo sin reapuntarla hacia el (misma rotacion "look" de
        // siempre) -- eso es justo lo que hace que el soldado se vea
        // correrse al lado izquierdo de la pantalla, como en cualquier
        // shooter en tercera persona por encima del hombro.
        // Pedido de seguimiento: "mas a la derecha, como un Resident
        // Evil" -- 0.55 dejaba el cuerpo mas cerca del centro que el
        // encuadre clasico RE4/RE6 (personaje pegado al borde izquierdo).
        // Subido a 1.0 sobre la misma distancia (4 m) para un angulo
        // notoriamente mayor sin exagerar tanto que el punto de mira
        // quede desalineado del centro de pantalla.

        // Bug #233: la camara por encima del hombro no tenia colision y al retroceder contra un muro quedaba DENTRO de el
        // (se veia el interior del cubo y el soldado desaparecia). Se lanza una esfera desde el pivote hacia la posicion
        // deseada y, si choca con geometria fija, la camara se acerca a ese punto: siempre mira al soldado.
        // No cuentan los soldados/vehiculos ni los escombros chicos (no tienen que empujar la camara).
        static readonly RaycastHit[] bufCamara = new RaycastHit[16];

        Vector3 DespejarDeObstaculos(Vector3 pivot, Vector3 deseada)
        {
            Vector3 d = deseada - pivot;
            float dist = d.magnitude;
            if (dist < 0.05f) return deseada;
            d /= dist;
            int n = Physics.SphereCastNonAlloc(pivot, RadioDeCamara, d, bufCamara, dist, ~0, QueryTriggerInteraction.Ignore);
            float libre = dist;
            for (int i = 0; i < n; i++)
            {
                var h = bufCamara[i];
                var c = h.collider;
                if (c == null || h.distance <= 0.0001f) continue;   // arranca adentro de otro collider: no cuenta
                if (c.GetComponentInParent<Soldier>() != null || c.GetComponentInParent<SP.Vehicles.Vehicle>() != null) continue;
                if (c.bounds.size.sqrMagnitude < 1.2f) continue;     // escombro / casquillo / prop chico
                if (h.distance < libre) libre = h.distance;
            }
            if (libre >= dist) return deseada;
            return pivot + d * Mathf.Max(0.35f, libre);
        }

        internal void FollowOverShoulder(Transform target, float distance = 4f, float height = 1.53f, float heightOffset = 0f, Vector3? ojo = null)
        {
            if (target == null || IsTransitioning) return;
            Vector3 pivot = target.position + Vector3.up * (height - heightOffset);
            Quaternion look = target.rotation * Quaternion.Euler(-(pitch + recoilPitch), 0f, 0f);
            Vector3 desired = pivot - (look * Vector3.forward) * distance + (look * Vector3.right) * shoulderSideOffset;
            desired = DespejarDeObstaculos(pivot, desired);

            // Apuntando: la camara viaja al ojo (misma rotacion, sin lag) y desde ahi se ve
            // por la mira del arma, no por encima del hombro.
            if (ojo.HasValue && adsBlend > 0.001f && !blendActive)
            {
                float e = SmoothStep01(adsBlend);
                Vector3 ojoPos = ojo.Value + (look * Vector3.forward) * 0.12f;
                float kf = Mathf.Clamp01(Time.deltaTime * normalFollowSpeed);
                Vector3 basePos = Vector3.Lerp(transform.position, desired, kf);
                transform.position = Vector3.Lerp(basePos, ojoPos, e);
                transform.rotation = Quaternion.Slerp(Quaternion.Slerp(transform.rotation, look, kf), look, e);
                return;
            }

            if (blendActive)
            {
                float eased = BlendEased();
                transform.position = Vector3.Lerp(blendStartPos, desired, eased);
                transform.rotation = BlendLookThenFrame(pivot, look, eased);
                return;
            }

            float k = Mathf.Clamp01(Time.deltaTime * normalFollowSpeed);
            transform.position = DespejarDeObstaculos(pivot, Vector3.Lerp(transform.position, desired, k));
            transform.rotation = Quaternion.Slerp(transform.rotation, look, k);
        }

        // Primera persona genérica: sirve para el ojo de un soldado o el
        // asiento de un vehículo, cualquier ancla con posición y rotación.
        internal void FollowAnchor(Transform anchor)
        {
            if (anchor == null || IsTransitioning) return;
            transform.position = anchor.position;
            transform.rotation = anchor.rotation * Quaternion.Euler(-(pitch + recoilPitch), 0f, 0f);
        }

        // Tercera persona: orbita detrás y arriba del objetivo, mirándolo.
        // Antes esto pisaba transform.position/rotation de golpe cada
        // frame: entrar a un vehiculo (viniendo de la vista a pie) o
        // cambiar de asiento se sentia como un corte de camara, no una
        // transicion. Ahora converge con un Lerp/Slerp hacia la pose
        // deseada -- la primera vez que se llama (recien subido al
        // vehiculo) la camara arranca lejos de "desired" y se desliza
        // hasta ahi sola, sin que nadie tenga que orquestar un
        // BeginTransition aparte para este caso.
        // Ronda 12: la posicion ya no es un Lerp hacia un punto que se mueve con el vehiculo (a 12 m/s dejaba la camara
        // 1 m atras y la balanceaba en cada giro y cada frenada). Ahora la camara va RIGIDA a la distancia pedida sobre el
        // vehiculo, y lo unico que se suaviza es el YAW con el que lo mira (SmoothDampAngle): al girar el tanque la camara
        // lo sigue con un retraso corto y sin oscilar, y al chocar o deslizar contra un muro la camara no tiembla.

        internal void FollowThirdPerson(Transform target, float distance = 7f, float height = 3f)
        {
            if (target == null || IsTransitioning) return;
            QuitarOffsetPrevio();
            float yawReal = target.eulerAngles.y;
            if (yawObjetivo != target) { yawObjetivo = target; yawSuave = yawReal; yawVel = 0f; }
            yawSuave = Mathf.SmoothDampAngle(yawSuave, yawReal, ref yawVel, TiempoDeYawDeVehiculo);
            Vector3 atras = Quaternion.Euler(0f, yawSuave, 0f) * Vector3.forward;
            Vector3 desired = target.position - atras * distance + Vector3.up * height;
            Quaternion desiredRot = Quaternion.LookRotation((target.position + Vector3.up * 1.2f - desired).normalized);

            if (blendActive)
            {
                float eased = BlendEased();
                transform.position = Vector3.Lerp(blendStartPos, desired, eased);
                transform.rotation = Quaternion.Slerp(blendStartRot, desiredRot, eased);
                return;
            }

            transform.position = desired;
            transform.rotation = desiredRot;
        }

        // Tercera persona QUE SIGUE LA PUNTERIA -- pedido explicito:
        // "cuando este usando la torreta la camara rote mirando hacia
        // donde apunto". FollowThirdPerson (arriba) orbita el FORWARD DEL
        // CASCO, que solo cambia si el conductor gira el vehiculo entero
        // -- apuntar con el cañon o la metralleta no lo movia un grado.
        // Esta en cambio orbita el forward del ARMA (el que el jugador
        // gira con el mouse), asi que la camara barre junto con la
        // punteria, como estar mirando por encima del hombro de quien
        // apunta.
        //
        // Solo yaw: se aplana aimForward a horizontal para que la camara
        // no cabecee con la elevacion del cañon (apuntar al cielo o al
        // piso giraria la camara entera, mareador). Velocidad propia
        // (mas rapida que CurrentFollowSpeed, pensada para transiciones
        // de 1-2s entre asientos) porque esto responde al mouse cuadro a
        // cuadro -- con la misma velocidad lenta de siempre la camara se
        // quedaria visiblemente atras de hacia donde ya esta apuntando.
        const float AimFollowSpeed = 6f;

        internal void FollowThirdPersonAimed(Vector3 pivotPos, Vector3 aimForward, float distance = 7f, float height = 3f,
            Vector3? miraPos = null, Quaternion? miraRot = null, float? inclinacion = null)
        {
            if (IsTransitioning) return;
            QuitarOffsetPrevio();
            var flat = new Vector3(aimForward.x, 0f, aimForward.z);
            if (flat.sqrMagnitude < 0.0001f) flat = Vector3.forward;
            flat.Normalize();
            Vector3 desired = pivotPos - flat * distance + Vector3.up * height;
            Quaternion desiredRot = Quaternion.LookRotation((pivotPos + Vector3.up * 1.2f - desired).normalized);
            // Bug #047: con 'inclinacion' (grados, + = hacia abajo) la camara la usa en vez de mirar siempre al pivote con el
            // mismo angulo: el artillero puede mirar el suelo cerca del tanque o levantar la vista.
            if (inclinacion.HasValue) desiredRot = Quaternion.Euler(inclinacion.Value, Quaternion.LookRotation(flat).eulerAngles.y, 0f);
            float k = Mathf.Clamp01(Time.deltaTime * AimFollowSpeed);
            Vector3 basePos = Vector3.Lerp(transform.position, desired, k);
            Quaternion baseRot = Quaternion.Slerp(transform.rotation, desiredRot, k);

            // Mirando por la mira del canon / la metralleta: primera persona sobre el arma.
            if (miraPos.HasValue && miraRot.HasValue && adsBlend > 0.001f)
            {
                float e = SmoothStep01(adsBlend);
                transform.position = Vector3.Lerp(basePos, miraPos.Value, e);
                transform.rotation = Quaternion.Slerp(baseRot, miraRot.Value, e);
                return;
            }
            transform.position = basePos;
            transform.rotation = baseRot;
        }
    }
}
