using UnityEngine;

namespace SP.Presentation
{
    // #61: "ese cartel quedo flotando". El Polvorin (4 barriles explosivos) lleva un mastil y un cartel amarillo "PELIGRO / EXPLOSIVOS" a 2,75 m, que
    // son adornos sueltos: al estallar los barriles el cartel (que esta muy por encima de ellos) quedaba en el aire. Cuando cae el ULTIMO barril del
    // grupo, el mastil y los carteles caen con el (se apagan y sueltan unos trozos chicos).
    public static class PolvorinSinCartelFlotante
    {
        public static int CartelesRetirados { get; private set; }
        static bool suscripto;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { CartelesRetirados = 0; suscripto = false; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Instalar()
        {
            if (suscripto) return;
            suscripto = true;
            ObstacleMarker.Derrumbado += AlDerrumbarse;
        }

        static void AlDerrumbarse(ObstacleMarker m)
        {
            if (m == null || m.name != "Barril_Explosivo" || m.transform.parent == null) return;
            var grupo = m.transform.parent;
            foreach (Transform hijo in grupo)
            {
                if (hijo.name != "Barril_Explosivo") continue;
                var otro = hijo.GetComponent<ObstacleMarker>();
                if (otro != null && !otro.IsCollapsed && hijo.gameObject.activeSelf) return;   // todavia queda uno en pie
            }
            foreach (Transform hijo in grupo)
            {
                if (hijo.name != "Mastil" && hijo.name != "Cartel") continue;
                if (!hijo.gameObject.activeSelf) continue;
                var c = hijo.position;
                for (int i = 0; i < 3; i++)
                    DebrisPool.Spawn(c + Random.insideUnitSphere * 0.2f, (Random.insideUnitSphere + Vector3.up) * 2f, new Color(0.9f, 0.75f, 0.1f), Random.Range(0.05f, 0.09f), 1.2f);
                hijo.gameObject.SetActive(false);
                CartelesRetirados++;
            }
        }
    }
}
