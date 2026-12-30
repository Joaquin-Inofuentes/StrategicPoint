using UnityEngine;

namespace SP.Dominio
{
    // CRUCE DE CAMINOS (7.H): medidas del mapa. Simetrico por giro de 180 grados. Las usan el plano (Editor), la
    // simulacion IA contra IA y las comprobaciones.
    public static class MapaDeDominio
    {
        public const float Lado = 160f;
        public const float ZDeCuartel = 68f;      // aliado al sur (-z), enemigo al norte (+z)

        // En el orden de ReglasDeDominio: A, B, C, D, E.
        static readonly Vector3[] banderas =
        {
            new Vector3(0f, 0f, -38f), new Vector3(-48f, 0f, 0f), new Vector3(0f, 0f, 0f), new Vector3(48f, 0f, 0f), new Vector3(0f, 0f, 38f)
        };

        // Otra escena de Dominio trae sus propias posiciones: el director las declara al prepararse y las retira al liberarse.
        static Vector3[] deEscena;
        static Vector3 cuartelAliado, cuartelEnemigo;

        public static void Usar(Vector3[] posiciones, Vector3 aliado, Vector3 enemigo) { deEscena = posiciones; cuartelAliado = aliado; cuartelEnemigo = enemigo; }
        public static void Restaurar() => deEscena = null;

        public static Vector3 Bandera(int id) => deEscena != null ? deEscena[id] : banderas[id];
        public static Vector3 Cuartel(SP.Combat.TeamId bando) => deEscena != null ? (bando == SP.Combat.TeamId.Player ? cuartelAliado : cuartelEnemigo)
            : new Vector3(0f, 0f, bando == SP.Combat.TeamId.Player ? -ZDeCuartel : ZDeCuartel);
        public static Vector3 Espejo(Vector3 p) => new Vector3(-p.x, p.y, -p.z);
    }
}
