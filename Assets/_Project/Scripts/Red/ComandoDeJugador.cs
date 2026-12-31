using UnityEngine;

namespace SP.Red
{
    // Lo que un jugador QUIERE hacer en un instante (PLAN_FASE_ZOMBIS 5.2). La entrada local lo llena y la simulacion lo lee: no hay teclas,
    // camaras ni referencias a objetos, para que la misma estructura pueda viajar por la red. Mirar va en angulos absolutos (grados).
    public struct ComandoDeJugador
    {
        public Vector2 Mover;     // x = derecha, y = adelante, relativo al rumbo
        public float Rumbo;       // yaw
        public float Elevacion;   // pitch, positivo = arriba
        public bool Disparar, Recargar, Usar, Habilidad, Empujar;
        public byte Pulsos;       // contador de pulsaciones de forcejeo (agarrado por un zombi): la autoridad cuenta cuanto subio, modulo 4
        public bool SinLuz;       // linterna apagada (estado, no un pulso): la autoridad la necesita para los Faroleros
    }
}
