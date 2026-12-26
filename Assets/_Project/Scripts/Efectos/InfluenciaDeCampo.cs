using UnityEngine;

namespace SP.Efectos
{
    public enum TipoDeInfluencia { Humo, Fuego, Barro, Charco, Aceite, Luz, Ruido, Supresion, Peligro }

    // Zonas que cambian la jugabilidad (D6). El kit solo las guarda y responde; los enganches con IA, movimiento y dano
    // son de P2.10. Zonas esfericas en un arreglo fijo: nada se asigna al agregar o consultar.
    public static class InfluenciaDeCampo
    {
        public const int Maximo = 256;

        struct Zona
        {
            public int Id;
            public TipoDeInfluencia Tipo;
            public Vector3 Centro;
            public float Radio, Resta;
            public bool Permanente;
        }

        static readonly Zona[] zonas = new Zona[Maximo];
        static int cantidad, proximoId;

        // Con false ninguna consulta encuentra nada: el juego se comporta como sin efectos.
        public static bool Activa { get; set; } = true;
        public static int Total => cantidad;

        // segundos <= 0: dura hasta Quitar. Devuelve un id (> 0). Con el arreglo lleno reemplaza la zona que antes vence.
        public static int Agregar(TipoDeInfluencia tipo, Vector3 centro, float radio, float segundos)
        {
            int i = cantidad < Maximo ? cantidad++ : LaQueAntesVence();
            zonas[i] = new Zona { Id = ++proximoId, Tipo = tipo, Centro = centro, Radio = radio, Resta = segundos, Permanente = segundos <= 0f };
            return proximoId;
        }

        public static bool Mover(int id, Vector3 centro, float radio)
        {
            int i = Indice(id);
            if (i < 0) return false;
            zonas[i].Centro = centro;
            zonas[i].Radio = radio;
            return true;
        }

        public static bool Quitar(int id)
        {
            int i = Indice(id);
            if (i < 0) return false;
            zonas[i] = zonas[--cantidad];
            return true;
        }

        public static bool Consultar(TipoDeInfluencia tipo, Vector3 punto)
        {
            if (!Activa) return false;
            for (int i = 0; i < cantidad; i++)
                if (zonas[i].Tipo == tipo && (zonas[i].Centro - punto).sqrMagnitude <= zonas[i].Radio * zonas[i].Radio) return true;
            return false;
        }

        // true si el segmento desde-hasta pasa por alguna zona de ese tipo (vision a traves del humo).
        public static bool Cruza(TipoDeInfluencia tipo, Vector3 desde, Vector3 hasta)
        {
            if (!Activa) return false;
            Vector3 d = hasta - desde;
            float largo2 = d.sqrMagnitude;
            for (int i = 0; i < cantidad; i++)
            {
                if (zonas[i].Tipo != tipo) continue;
                float t = largo2 > 0f ? Mathf.Clamp01(Vector3.Dot(zonas[i].Centro - desde, d) / largo2) : 0f;
                if ((desde + d * t - zonas[i].Centro).sqrMagnitude <= zonas[i].Radio * zonas[i].Radio) return true;
            }
            return false;
        }

        public static void Tick(float dt)
        {
            for (int i = cantidad - 1; i >= 0; i--)
            {
                if (zonas[i].Permanente) continue;
                zonas[i].Resta -= dt;
                if (zonas[i].Resta <= 0f) zonas[i] = zonas[--cantidad];
            }
        }

        public static void Limpiar() => cantidad = 0;

        static int Indice(int id)
        {
            for (int i = 0; i < cantidad; i++)
                if (zonas[i].Id == id) return i;
            return -1;
        }

        static int LaQueAntesVence()
        {
            int mejor = 0;
            float menor = float.MaxValue;
            for (int i = 0; i < cantidad; i++)
                if (!zonas[i].Permanente && zonas[i].Resta < menor) { menor = zonas[i].Resta; mejor = i; }
            return mejor;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar()
        {
            cantidad = 0;
            proximoId = 0;
            Activa = true;
        }
    }
}
