using UnityEngine;

namespace SP.Zombis
{
    // Linea de vista entre dos puntos: solo tapa el escenario (no los cuerpos de supervivientes ni infectados).
    public static class Vision
    {
        static readonly RaycastHit[] golpes = new RaycastHit[24];

        public static bool Libre(Vector3 desde, Vector3 hasta)
        {
            Vector3 d = hasta - desde;
            float largo = d.magnitude;
            if (largo < 0.05f) return true;
            if (!SP.Vida.Plaga.CampoDeEfectos.Despejado(desde, hasta)) return false;   // [vida-zombis] el humo tapa
            int n = Physics.RaycastNonAlloc(desde, d / largo, golpes, largo, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
            {
                var c = golpes[i].collider;
                if (c is CharacterController || c.TryGetComponent<Infectado>(out _) || c.GetComponentInParent<SP.Actors.Soldier>() != null) continue;
                return false;
            }
            return true;
        }
    }
}
