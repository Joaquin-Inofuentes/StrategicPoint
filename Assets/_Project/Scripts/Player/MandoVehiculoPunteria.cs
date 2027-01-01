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
    // A donde apunta el artillero: inclinacion de la camara y punto bajo la mira.
    sealed class MandoVehiculoPunteria : MandoVehiculoContexto
    {
        internal MandoVehiculoPunteria(IMandoVehiculo mando, EstadoDelVehiculo estado) : base(mando, estado) { }

        readonly RaycastHit[] golpesDeMira = new RaycastHit[24];

        Vector3 puntoDeMiraSuave; bool puntoDeMiraInit; float puntoDeMiraT;

        internal void ApuntarConLaCamara(TurretWeapon arma, float deltaY)
        {
            inclinacionArtillero = Mathf.Clamp(inclinacionArtillero - deltaY * turretSensitivity, InclinacionMinArtillero, InclinacionMaxArtillero);
            // Pedido 2026-11-07 ("snapeo raro al apuntar, se snapea a la ruta"): el rayo de la mira salta entre un obstaculo cercano (Jersey, calzada) y un
            // punto lejano, y la elevacion con arco balistico pegaba un salto en cada cambio. Se persigue el punto con suavizado exponencial.
            if (arma != null && PuntoBajoLaMira(out var punto))
            {
                float dtMira = Time.unscaledDeltaTime;
                if (!puntoDeMiraInit || Time.unscaledTime - puntoDeMiraT > 0.4f) puntoDeMiraSuave = punto;
                else puntoDeMiraSuave = Vector3.Lerp(puntoDeMiraSuave, punto, 1f - Mathf.Exp(-PuntoDeMiraSuavizado * dtMira));
                puntoDeMiraInit = true; puntoDeMiraT = Time.unscaledTime;
                arma.ElevarHacia(puntoDeMiraSuave);
            }
        }

        static bool EsBlancoVivo(Collider c) => c.GetComponentInParent<SP.Actors.Soldier>() != null || c.GetComponentInParent<SP.Vehicles.Vehicle>() != null;
        // Cobertura baja y chica (no el suelo ni un muro grande): se atraviesa para apuntar. Un enemigo (soldado o vehiculo) nunca cuenta como cobertura.
        static bool EsCoberturaBaja(Collider c)
        {
            if (EsBlancoVivo(c)) return false;
            var e = c.bounds.size;
            return e.y < AlturaDeCoberturaBaja && Mathf.Max(e.x, e.z) < TamanoMaximoDeCobertura;
        }

        // Primer obstaculo real bajo el centro de la camara (sin el propio vehiculo ni triggers); si no hay nada, un punto lejano.
        internal bool PuntoBajoLaMira(out Vector3 punto)
        {
            punto = default;
            if (Rig == null || Rig.Cam == null) return false;
            var ray = Rig.GetForwardRay();
            const float alcance = 350f;
            int n = Physics.RaycastNonAlloc(ray, golpesDeMira, alcance, ~0, QueryTriggerInteraction.Ignore);
            float mejor = float.MaxValue;
            // #397 ("aqui snapea porque solapa contra el obstaculo, no me deja apuntar bien"): la camara del artillero esta unos 8 m atras del tanque, asi que una
            // barrera o un bulto pegado al casco era "lo primero que toca el rayo" y el canon bajaba de golpe hacia ese punto. Se sigue de largo por los impactos
            // que quedan pegados al vehiculo y por la cobertura baja y chica (valla, jersey, caja) cercana; el suelo, las paredes grandes y los enemigos si cuentan.
            float minimo = Vehicle != null ? Vector3.Distance(ray.origin, Vehicle.transform.position) + DistanciaMinimaDeMira : 0f;
            for (int i = 0; i < n; i++)
            {
                var h = golpesDeMira[i];
                if (h.distance >= mejor || h.collider == null) continue;
                if (Vehicle != null && h.collider.transform.IsChildOf(Vehicle.transform)) continue;
                if (Brain != null && Brain.Current != null && h.collider.transform.IsChildOf(Brain.Current.transform)) continue;
                if (h.distance < minimo && !EsBlancoVivo(h.collider)) continue;
                if (Vehicle != null && EsCoberturaBaja(h.collider) && Vector3.Distance(h.point, Vehicle.transform.position) < RadioDeCoberturaIgnorada) continue;
                mejor = h.distance;
                punto = h.point;
            }
            if (mejor == float.MaxValue)
            {
                // Mirando al cielo: un punto lejano en esa direccion (el tubo sube al maximo que permite).
                punto = ray.origin + ray.direction * alcance;
            }
            return true;
        }
    }
}
