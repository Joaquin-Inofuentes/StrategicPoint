using System;
using UnityEngine;

namespace SP.Core
{
    // Niveles sobre Unity Terrain (no sobre el piso plano de y=0). Va en el objeto del nivel y contesta, sin fisica ni busquedas:
    // a que altura esta el piso (terreno o tablero de puente) y si un punto se puede pisar (dentro del mapa y no en agua honda).
    // Los motores de soldado y vehiculo lo consultan; en los niveles planos Activo es null y nada cambia.
    [ExecuteAlways]
    public sealed class SueloDeTerreno : MonoBehaviour
    {
        [Serializable]
        public struct Puente
        {
            public Vector3 centro;   // y = altura del tablero
            public Vector2 eje;      // direccion del largo en el plano (x,z), normalizada
            public float largo, ancho;

            public bool Cubre(float x, float z)
            {
                float dx = x - centro.x, dz = z - centro.z;
                float u = dx * eje.x + dz * eje.y, v = dx * eje.y - dz * eje.x;
                return Mathf.Abs(u) <= largo * 0.5f && Mathf.Abs(v) <= ancho * 0.5f;
            }
        }

        public const float VadoMaximo = 0.15f;   // cuanto bajo el agua se puede pisar todavia (la orilla)

        public Terrain terreno;
        public float nivelDelAgua;
        public float mitadJugable = 200f;        // el mapa jugable es un cuadrado centrado en el origen
        public float mitadJugableZ;              // mapas rectangulares: 0 = cuadrado (mitadJugable)
        public Puente[] puentes = Array.Empty<Puente>();

        static SueloDeTerreno activo;
        public static SueloDeTerreno Activo => activo != null && activo.terreno != null ? activo : null;

        void OnEnable() => activo = this;
        void OnDisable() { if (activo == this) activo = null; }

        public float AlturaDelTerreno(Vector3 p) => terreno.SampleHeight(p) + terreno.transform.position.y;

        public bool SobrePuente(Vector3 p, out float altura)
        {
            if (puentes != null)
                foreach (var q in puentes)
                    if (q.Cubre(p.x, p.z)) { altura = q.centro.y; return true; }
            altura = 0f;
            return false;
        }

        public float Altura(Vector3 p)
        {
            float t = AlturaDelTerreno(p);
            return SobrePuente(p, out float tablero) ? Mathf.Max(tablero, t) : t;
        }

        public bool Transitable(Vector3 p)
        {
            if (Mathf.Abs(p.x) > mitadJugable || Mathf.Abs(p.z) > (mitadJugableZ > 0f ? mitadJugableZ : mitadJugable)) return false;
            return Altura(p) >= nivelDelAgua - VadoMaximo;
        }

        // Recorta un paso: si el destino no se puede pisar, intenta deslizar por un solo eje.
        public Vector3 Limitar(Vector3 desde, Vector3 paso)
        {
            var hasta = desde + paso;
            if (Transitable(hasta) || !Transitable(desde)) return paso;   // ya estaba mal: que pueda salir
            if (Transitable(new Vector3(hasta.x, desde.y, desde.z))) return new Vector3(paso.x, paso.y, 0f);
            if (Transitable(new Vector3(desde.x, desde.y, hasta.z))) return new Vector3(0f, paso.y, paso.z);
            return new Vector3(0f, paso.y, 0f);
        }

        // El punto apoyado en el piso del nivel activo ("sobre" metros arriba); sin nivel de terreno, el punto igual.
        public static Vector3 Apoyado(Vector3 p, float sobre = 0f)
        {
            var s = Activo;
            if (s != null) p.y = s.Altura(p) + sobre;
            return p;
        }
    }
}
