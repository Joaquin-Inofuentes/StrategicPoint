using UnityEngine;
using System.Collections;
using SP.Actors;
using static SP.CameraSystem.CameraRig;

namespace SP.CameraSystem
{
    // Transiciones de camara y la ventana de mezcla al cambiar de asiento o de soldado.
    internal sealed class CameraRigTransicion : CameraRigContexto
    {
        internal CameraRigTransicion(CameraRig m) : base(m) { }

        internal void CancelTransition()
        {
            if (transitionRoutine != null)
            {
                StopCoroutine(transitionRoutine);
                transitionRoutine = null;
            }
            IsTransitioning = false;
        }

        // Lerp corto de posición/rotación hacia un ancla (usado al poseer un
        // aliado con F o al subir a un vehículo con E), en vez del salto
        // instantáneo de antes.
        internal void BeginTransition(Transform target, float duration = 0.35f)
        {
            if (target == null) return;
            CancelTransition();
            transitionRoutine = StartCoroutine(TransitionRoutine(target, duration));
        }

        IEnumerator TransitionRoutine(Transform target, float duration)
        {
            IsTransitioning = true;
            Vector3 fromPos = transform.position;
            Quaternion fromRot = transform.rotation;
            float t = 0f;
            while (t < duration)
            {
                if (target == null)
                {
                    transform.position = fromPos;
                    transform.rotation = fromRot;
                    IsTransitioning = false;
                    transitionRoutine = null;
                    yield break;
                }
                t += Time.deltaTime;
                float k = t / duration;
                transform.position = Vector3.Lerp(fromPos, target.position, k);
                transform.rotation = Quaternion.Slerp(fromRot, target.rotation, k);
                yield return null;
            }
            if (target != null)
            {
                transform.position = target.position;
                transform.rotation = target.rotation;
            }
            IsTransitioning = false;
            transitionRoutine = null;
        }

        // Pedido explicito: "que cambiar de camara (poseer otro soldado,
        // subir a un vehiculo/asiento) sea con un lerp de 1 o 2 segundos".
        // FollowThirdPerson/FollowOverShoulder ya convergen solas hacia el
        // objetivo cada frame (no son un salto instantaneo), pero antes lo
        // hacian siempre a la MISMA velocidad fija -- no habia forma de
        // pedir "esta vez que tarde mas". BeginFollowBlend marca una
        // ventana de tiempo real durante la cual esas dos usan una
        // velocidad de convergencia mas lenta (derivada de la duracion
        // pedida); pasada la ventana, vuelven solas a su seguimiento
        // ajustado de siempre. Sigue trackeando un objetivo que se mueve
        // durante la transicion (a diferencia de BeginTransition, que
        // lerpea hacia la posicion FIJA que un Transform tenia al arrancar).

        // BUG REAL corregido aca: la ventana de blend antes solo cambiaba
        // la VELOCIDAD de un lerp exponencial de toda la vida (nunca llega
        // del todo al objetivo, solo se acerca). Al cumplirse la duracion
        // pedida, la velocidad saltaba de golpe a normalFollowSpeed (mucho
        // mas rapida) para terminar de cerrar el resto que habia quedado
        // sin converger -- ese salto de velocidad, justo en el ultimo
        // tramo de la transicion, se leia como un tiron/glitch. Pedido
        // explicito: "en el ultimo segundo se ve raro, quiero que sea
        // fluido". Ahora la ventana interpola por FRACCION DE TIEMPO
        // (0 a 1, suavizada), asi que al llegar a `seconds` la camara ya
        // esta EXACTAMENTE en la pose deseada -- no queda ningun resto que
        // la velocidad normal tenga que compensar de un salto.

        internal void BeginFollowBlend(float seconds)
        {
            blendDurationActual = Mathf.Max(0.05f, seconds);
            blendStartRealtime = Time.unscaledTime;
            blendStartPos = transform.position;
            blendStartRot = transform.rotation;
            blendActive = true;
        }

        // Fraccion 0..1 de la ventana de blend actual, ya suavizada. Marca
        // la ventana como terminada al llegar a 1 (una sola vez, el mismo
        // frame en que se aplica la pose final exacta) para que el
        // proximo Follow* vuelva solo a su convergencia de siempre sin
        // ningun resto pendiente.
        internal float BlendEased()
        {
            float f = Mathf.Clamp01((Time.unscaledTime - blendStartRealtime) / blendDurationActual);
            if (f >= 1f) blendActive = false;
            return SmoothStep01(f);
        }

        // Pedido explicito: "al comienzo que mire hacia donde esta el
        // soldado de manera disimulada hasta que encuadre bien". Un solo
        // salto de rotacion (la de siempre -> la del encuadre final) se
        // sentia brusco cuando el nuevo soldado no estaba ya casi de
        // frente a la camara vieja. Se parte en dos tramos: el primer 40%
        // de la ventana gira SUAVEMENTE desde la rotacion de arranque
        // hacia un simple mirar-al-soldado (orientacion, no encuadre); el
        // 60% restante converge desde ese mirar-al-soldado hacia la
        // rotacion final de encuadre (hombro/vehiculo). El punto de mira
        // se calcula una sola vez con la posicion de arranque, no cada
        // frame, para no perseguir un objetivo que ya se esta moviendo.
        const float LookAtPortion = 0.4f;

        internal Quaternion BlendLookThenFrame(Vector3 lookAtPoint, Quaternion finalFrameRot, float eased)
        {
            Quaternion lookAtObjetivo = Quaternion.LookRotation((lookAtPoint - blendStartPos).normalized, Vector3.up);
            float haciaMirada = SmoothStep01(Mathf.Clamp01(eased / LookAtPortion));
            float haciaEncuadre = SmoothStep01(Mathf.Clamp01((eased - LookAtPortion) / (1f - LookAtPortion)));
            Quaternion trasMirada = Quaternion.Slerp(blendStartRot, lookAtObjetivo, haciaMirada);
            return Quaternion.Slerp(trasMirada, finalFrameRot, haciaEncuadre);
        }
    }
}
