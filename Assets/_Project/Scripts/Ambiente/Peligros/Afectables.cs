using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Combat;

namespace SP.Ambiente
{
    public enum Bando { Neutral, Aliado, Enemigo }
    public interface IConBando { Bando Bando { get; } }

    // A quien toca un peligro del ambiente: cualquier cosa con Health y collider (soldado, superviviente, infectado, jugador de demo).
    // Consulta por fisica: sin registros propios ni busquedas de escena, asi funciona en cualquier nivel.
    public static class Afectables
    {
        static readonly Collider[] choques = new Collider[1024];
        static readonly HashSet<Health> vistos = new HashSet<Health>();
        static readonly RaycastHit[] golpes = new RaycastHit[32];

        public static List<Health> EnRadio(Vector3 centro, float radio, List<Health> salida)
        {
            int n = Physics.OverlapCapsuleNonAlloc(centro + Vector3.down * 3f, centro + Vector3.up * 20f, radio, choques, ~0, QueryTriggerInteraction.Ignore);
            return Juntar(n, salida);
        }

        public static List<Health> EnCaja(Vector3 centro, Vector3 medio, Quaternion giro, List<Health> salida)
        {
            int n = Physics.OverlapBoxNonAlloc(centro, medio, choques, giro, ~0, QueryTriggerInteraction.Ignore);
            return Juntar(n, salida);
        }

        static List<Health> Juntar(int n, List<Health> salida)
        {
            salida.Clear(); vistos.Clear();
            for (int i = 0; i < n; i++)
            {
                var h = choques[i].GetComponentInParent<Health>();
                if (h != null && h.IsAlive && vistos.Add(h)) salida.Add(h);
            }
            return salida;
        }

        public static Bando BandoDe(Health h)
        {
            if (h == null) return Bando.Neutral;
            if (h.TryGetComponent<IConBando>(out var b)) return b.Bando;
            if (h.TryGetComponent<Soldier>(out var s)) return s.Team == TeamId.Player ? Bando.Aliado : s.Team == TeamId.Enemy ? Bando.Enemigo : Bando.Neutral;
            if (h.TryGetComponent<SP.Zombis.SupervivienteZombi>(out _)) return Bando.Aliado;
            if (h.TryGetComponent<SP.Zombis.Infectado>(out _)) return Bando.Enemigo;
            return Bando.Neutral;
        }

        // Nada solido del escenario entre los dos puntos (los actores no tapan).
        public static bool Despejado(Vector3 desde, Vector3 hasta, Transform propio = null)
        {
            var d = hasta - desde; float largo = d.magnitude;
            if (largo < 0.05f) return true;
            int n = Physics.RaycastNonAlloc(desde, d / largo, golpes, largo, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
            {
                var c = golpes[i].collider;
                if (propio != null && c.transform.IsChildOf(propio)) continue;
                if (c.GetComponentInParent<Health>() == null) return false;
            }
            return true;
        }

        // Cambiar alto/radio/centro de un CharacterController recien creado no actualiza su forma para los rayos (medido en
        // 6000.6.2f1: OverlapSphere lo encontraba y Raycast no, ni Collider.Raycast). Apagarlo y prenderlo la rehace.
        public static void Refrescar(CharacterController c) { c.enabled = false; c.enabled = true; }

        public static Vector3 CentroDe(Health h)
        {
            var c = h.GetComponent<Collider>();
            return c != null ? c.bounds.center : h.transform.position + Vector3.up;
        }

        // Empuja o arrastra sin atravesar paredes. Los vehiculos no se mueven.
        public static bool Mover(Health h, Vector3 delta)
        {
            if (h == null || !SP.Red.Sesion.TengoAutoridad) return false;
            if (h.TryGetComponent<CharacterController>(out var cc) && cc.enabled) { cc.Move(delta); return true; }
            if (h.TryGetComponent<SP.Vehicles.Vehicle>(out _)) return false;
            float largo = delta.magnitude;
            if (largo < 0.0001f) return false;
            int n = Physics.SphereCastNonAlloc(CentroDe(h), 0.25f, delta / largo, golpes, largo + 0.15f, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
                if (golpes[i].distance > 0f && golpes[i].collider.GetComponentInParent<Health>() == null) return false;
            h.transform.position += delta;
            return true;
        }
    }
}
