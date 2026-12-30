using UnityEngine;

namespace SP.Zombis
{
    // Linea de vista entre dos puntos: solo tapa el escenario (no los cuerpos de supervivientes ni infectados).
    public static class Vision
    {
        static readonly RaycastHit[] golpes = new RaycastHit[24];

        // Todos los golpes del rayo. Si no entran en el arreglo fijo, el motor devuelve unos cualesquiera (cuales, depende de la historia
        // del proceso): una pared podia quedar afuera y la linea salir libre, distinto entre una corrida y su repeticion. En ese caso,
        // que solo se da con una horda en fila, se piden todos.
        public static int Golpes(Vector3 desde, Vector3 direccion, float largo, RaycastHit[] fijo, out RaycastHit[] donde)
        {
            int n = Physics.RaycastNonAlloc(desde, direccion, fijo, largo, ~0, QueryTriggerInteraction.Ignore);
            donde = fijo;
            if (n < fijo.Length) return n;
            donde = Physics.RaycastAll(desde, direccion, largo, ~0, QueryTriggerInteraction.Ignore);
            return donde.Length;
        }

        public static bool Libre(Vector3 desde, Vector3 hasta)
        {
            Vector3 d = hasta - desde;
            float largo = d.magnitude;
            if (largo < 0.05f) return true;
            if (!SP.Vida.Plaga.CampoDeEfectos.Despejado(desde, hasta)) return false;   // [vida-zombis] el humo tapa
            int n = Golpes(desde, d / largo, largo, golpes, out var vistos);
            for (int i = 0; i < n; i++)
            {
                var c = vistos[i].collider;
                if (c is CharacterController || c.TryGetComponent<Infectado>(out _) || c.GetComponentInParent<SP.Actors.Soldier>() != null) continue;
                return false;
            }
            return true;
        }
    }
}
