using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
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
        static readonly Collider[] choques = new Collider[4096];
        static readonly HashSet<Health> vistos = new HashSet<Health>(256);
        static readonly RaycastHit[] golpes = new RaycastHit[32];
        const float MargenDePared = 0.4f;   // el centro no se acerca mas que esto a una pared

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

        // Solo importa en modo edicion (pruebas): cambiar el `center` de un CharacterController recien creado deja a los rayos sin
        // verlo (medido en 6000.6.2f1; `height` y `radius` solos no, y en Play no pasa). Apagarlo y prenderlo rehace la forma.
        public static void Refrescar(CharacterController c) { c.enabled = false; c.enabled = true; }

        public static Vector3 CentroDe(Health h)
        {
            var c = h.GetComponent<Collider>();
            return c != null ? c.bounds.center : h.transform.position + Vector3.up;
        }

        // Sobre el NavMesh visto desde arriba (levantado sigue valiendo) y nunca por debajo de el.
        public static bool SobreLaMalla(Vector3 p)
        {
            if (!NavMesh.SamplePosition(p, out var h, 4f, NavMesh.AllAreas)) return false;
            var d = p - h.position;
            return d.x * d.x + d.z * d.z <= 0.35f * 0.35f && d.y > -0.25f;
        }

        // A08-07: con mas de 8 cuerpos, los que no tienen CharacterController (infectados, soldados) consultan paredes y NavMesh
        // de a tandas, una por paso, por todo el tramo hasta su proximo turno; y lo recorren de a un poco en cada paso (sin saltos).
        public const int CuerposPorPaso = 8;
        public static int Tandas(int cuerpos) => Mathf.Max(1, (cuerpos + CuerposPorPaso - 1) / CuerposPorPaso);

        public static bool LeToca(Health h, int paso, int tandas) => (int)((uint)(h.ActorId + paso) % (uint)tandas) == 0;

        // Devuelve los metros movidos en este paso. 'tramos' guarda el avance por paso ya validado de cada cuerpo.
        public static float Arrastrar(Health h, Vector3 porPaso, int paso, int tandas, Dictionary<Health, Vector3> tramos)
        {
            if (tandas <= 1 || h.TryGetComponent<CharacterController>(out _)) return Mover(h, porPaso) ? porPaso.magnitude : 0f;
            if (LeToca(h, paso, tandas))
            {
                if (PuedeDesplazar(h, porPaso * tandas)) tramos[h] = porPaso; else tramos.Remove(h);
            }
            if (!tramos.TryGetValue(h, out var tramo)) return 0f;
            h.transform.position += tramo;
            return tramo.magnitude;
        }

        static bool EsCuerpo(Collider c) => c.TryGetComponent<Health>(out _) || c.GetComponentInParent<Health>() != null;

        // Empuja o arrastra sin atravesar paredes ni sacar del NavMesh a quien estaba sobre el. Los vehiculos no se mueven.
        public static bool Mover(Health h, Vector3 delta)
        {
            if (h == null || !SP.Red.Sesion.TengoAutoridad) return false;
            var antes = h.transform.position;
            bool enMalla = SobreLaMalla(antes);
            if (h.TryGetComponent<CharacterController>(out var cc) && cc.enabled)
            {
                cc.Move(delta);
                if (!enMalla || SobreLaMalla(h.transform.position)) return true;
                cc.enabled = false; h.transform.position = antes; cc.enabled = true;
                return false;
            }
            if (h.TryGetComponent<SP.Vehicles.Vehicle>(out _)) return false;
            if (!PuedeDesplazar(h, delta, enMalla)) return false;
            h.transform.position += delta;
            return true;
        }

        // Para cuerpos sin CharacterController: hay pared o borde de la malla en el tramo?
        static bool PuedeDesplazar(Health h, Vector3 delta) => h != null && SP.Red.Sesion.TengoAutoridad
            && !h.TryGetComponent<SP.Vehicles.Vehicle>(out _) && PuedeDesplazar(h, delta, SobreLaMalla(h.transform.position));

        static bool PuedeDesplazar(Health h, Vector3 delta, bool enMalla)
        {
            var antes = h.transform.position;
            float largo = delta.magnitude;
            if (largo < 0.0001f) return false;
            // Un rayo y no una esfera: con la gente apelotonada en el tornado cada esfera tocaba a sus vecinos (A08-07, medido).
            int n = Physics.RaycastNonAlloc(CentroDe(h), delta / largo, golpes, largo + MargenDePared, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
                if (!EsCuerpo(golpes[i].collider)) return false;
            if (enMalla && !SobreLaMalla(antes + delta)) return false;
            return true;
        }
    }
}
