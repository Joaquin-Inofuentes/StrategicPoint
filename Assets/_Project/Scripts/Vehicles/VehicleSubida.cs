using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Ai;
using SP.Combat;
using SP.Core;
using static SP.Vehicles.Vehicle;

namespace SP.Vehicles
{
    // Animacion de subir y el carrito del artillero de pie.
    internal sealed class VehicleSubida : VehicleContexto
    {
        readonly VehicleAbordaje abordaje;

        internal VehicleSubida(Vehicle m, VehicleEstado e, VehicleAbordaje abordaje) : base(m, e) { this.abordaje = abordaje; }

        Vector3 DismountOffsetFor(VehicleSeatRole role) => abordaje.DismountOffsetFor(role);

        const float MountAnimationSeconds = 0.35f;

        internal Vector3 MountOffsetFor(VehicleSeatRole role) => DismountOffsetFor(role) * 0.4f;

        internal IEnumerator PlayMountAnimation(Soldier soldier, VehicleSeatRole role)
        {
            var startPos = soldier.transform.position;
            var startScale = mountTrueScale[soldier];

            // Metralleta ("de arriba"): pedido explicito -- a diferencia
            // del conductor y el cañon (van ADENTRO del casco, por eso se
            // esconden), el artillero de la metralleta esta de pie,
            // visible, asomando por la escotilla. No se achica ni
            // desaparece: camina/sube hasta el punto de pie y se queda
            // ahi visible, colgado del CHASIS (transform, para seguir al
            // tanque al andar) y no de MetralletaPivot -- ese gira con la
            // punteria, y colgarlo de ahi lo haria inclinarse con el cañon
            // cada vez que alguien apunta.
            if (role == VehicleSeatRole.Passenger1)
            {
                // BUG REAL: SwitchSeat (PlayerInputDriver) desactiva el
                // GameObject del soldado ANTES de llamar a Mount, asumiendo
                // que esta rama lo va a reactivar como cualquier otro
                // asiento -- pero esta rama nunca toca SetActive porque
                // asume que el soldado YA esta visible (el caso normal:
                // caminar hasta el vehiculo estando activo). Sin esto, subir
                // a la metralleta desde OTRO asiento del mismo vehiculo
                // dejaba al artillero invisible para siempre.
                soldier.gameObject.SetActive(true);
                var standPoint = transform.Find("MetralletaStandPoint");
                var startRot = soldier.transform.rotation;
                float tMg = 0f;
                while (tMg < MountAnimationSeconds)
                {
                    if (soldier == null) yield break;
                    if (RoleOf(soldier) == null)
                    {
                        mountAnimations.Remove(soldier);
                        mountTrueScale.Remove(soldier);
                        yield break;
                    }
                    tMg += Time.deltaTime;
                    float kMg = Mathf.Clamp01(tMg / MountAnimationSeconds);
                    float easedMg = 1f - (1f - kMg) * (1f - kMg);
                    Vector3 targetPosMg = standPoint != null ? standPoint.position : transform.position + MountOffsetFor(role);
                    Quaternion targetRotMg = standPoint != null ? standPoint.rotation : transform.rotation;
                    soldier.transform.position = Vector3.Lerp(startPos, targetPosMg, easedMg);
                    soldier.transform.rotation = Quaternion.Slerp(startRot, targetRotMg, easedMg);
                    yield return null;
                }
                if (soldier == null) yield break;
                if (RoleOf(soldier) == null)
                {
                    mountAnimations.Remove(soldier);
                    mountTrueScale.Remove(soldier);
                    yield break;
                }
                // BUG REAL: colgarlo directo del chasis (transform) con una
                // simple contra-escala arreglaba el TAMAÑO en el instante de
                // subir, pero no el andar/girar despues -- el chasis tiene
                // escala NO uniforme (2.2/1.4/3.6), y con una rotacion local
                // no identidad (la de standPoint) entre medio, escala no
                // uniforme + rotacion no conmutan: el resultado es una
                // MATRIZ CON SHEAR, no un cuerpo rigido. Se nota poco en un
                // caño de cañon (simetrico) pero mucho en un cuerpo humano
                // (se ve estirado/retorcido en cuanto el tanque gira).
                // La solucion real es un "carrito" intermedio con escala
                // uniforme (1,1,1) colgado del chasis en la posicion del
                // punto de pie: shear y rotacion SI conmutan con escala
                // uniforme, asi que lo que cuelgue de el rota rigido.
                if (standPoint != null)
                {
                    var carrito = ObtenerOCrearCarritoDeParado(standPoint);
                    // Se recuerda de quien colgaba para devolverlo ahi al bajar
                    // (antes quedaba suelto en la raiz de la escena).
                    if (soldier.transform.parent != carrito) padreAnterior[soldier] = soldier.transform.parent;
                    soldier.transform.SetParent(carrito, false);
                    soldier.transform.localPosition = Vector3.zero;
                    soldier.transform.localRotation = Quaternion.identity;
                    soldier.transform.localScale = startScale;
                }
                // Bug #42 (14/12): "hay un soldado encima del tanque". El artillero de la metralleta quedaba de pie SOBRE el casco
                // (feet a 1,3 m del origen). En un TANQUE el tirador va dentro de la escotilla: se oculta el cuerpo (la metralleta y el
                // fuego siguen funcionando); en vehiculos abiertos (camioneta, todoterreno) se sigue viendo asomado como antes.
                if (EsTanque) soldier.SetBodyVisible(false);
                mountAnimations.Remove(soldier);
                mountTrueScale.Remove(soldier);
                yield break;
            }

            float t = 0f;
            while (t < MountAnimationSeconds)
            {
                // Si en el medio lo bajaron (Dismount, o el vehiculo se
                // destruyo y expulso a todos) cortar aca y devolverle la
                // escala real: RoleOf devuelve null apenas Dismount() lo
                // saca de seats, ANTES de reposicionarlo -- sin este
                // chequeo, la corutina seguiria de largo y le pisaria la
                // posicion que Dismount le puso, para terminar
                // desactivandolo (invisible) a alguien que se acababa de
                // bajar y deberia seguir de pie afuera.
                if (soldier == null) yield break;
                if (RoleOf(soldier) == null) 
                { 
                    soldier.transform.localScale = startScale; 
                    mountAnimations.Remove(soldier);
                    mountTrueScale.Remove(soldier);
                    yield break; 
                }
                Vector3 targetPos = transform.position + MountOffsetFor(role);
                t += Time.deltaTime;
                float k = Mathf.Clamp01(t / MountAnimationSeconds);
                // Ease-out: rapido al principio, se frena justo antes de
                // desaparecer -- un lerp lineal se sentia mecanico para
                // algo tan corto.
                float eased = 1f - (1f - k) * (1f - k);
                soldier.transform.position = Vector3.Lerp(startPos, targetPos, eased);
                soldier.transform.localScale = Vector3.Lerp(startScale, Vector3.zero, eased);
                yield return null;
            }

            if (soldier == null) yield break;
            // Restaura la escala ANTES de desactivar: Dismount() no la
            // toca, asi que si quedara en cero el soldado reapareceria
            // invisible la proxima vez que se baje.
            soldier.transform.localScale = startScale;
            var agentMount = soldier.GetComponent<UnityEngine.AI.NavMeshAgent>();
            if (agentMount != null && agentMount.isActiveAndEnabled && agentMount.isOnNavMesh)
            {
                agentMount.ResetPath();
                agentMount.enabled = false;
            }
            soldier.gameObject.SetActive(false);

            mountAnimations.Remove(soldier);
            mountTrueScale.Remove(soldier);
        }

        const string NombreCarritoDeParado = "MetralletaStandCarrier";
        // Carrito con escala uniforme (1,1,1) colgado del chasis en la
        // posicion/rotacion del punto de pie: ver el comentario en
        // PlayMountAnimation sobre por que hace falta (shear al girar).
        // Idempotente: se crea una sola vez y se reutiliza.
        Transform ObtenerOCrearCarritoDeParado(Transform standPoint)
        {
            if (carritoDeParado != null) return carritoDeParado;
            var existente = transform.Find(NombreCarritoDeParado);
            if (existente != null) { carritoDeParado = existente; return carritoDeParado; }

            var go = new GameObject(NombreCarritoDeParado);
            go.transform.SetParent(transform, false);
            go.transform.localPosition = standPoint.localPosition;
            go.transform.localRotation = standPoint.localRotation;
            var chassisScale = transform.localScale;
            go.transform.localScale = new Vector3(
                1f / (Mathf.Abs(chassisScale.x) > 0.0001f ? chassisScale.x : 1f),
                1f / (Mathf.Abs(chassisScale.y) > 0.0001f ? chassisScale.y : 1f),
                1f / (Mathf.Abs(chassisScale.z) > 0.0001f ? chassisScale.z : 1f));
            carritoDeParado = go.transform;
            return carritoDeParado;
        }
    }
}
