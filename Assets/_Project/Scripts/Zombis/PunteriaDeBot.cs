namespace SP.Zombis
{
    // Punteria de los bots de Sal Negra y de las olas (los companeros que maneja el juego y el piloto de las partidas automaticas).
    //
    // Dos defectos que se veian en el video v8 como un temblor de camara y un ir y venir entre dos infectados:
    //  1. El bot volvia a elegir blanco cada 0,25 s quedandose con el de mejor puntaje, sin preferir al que ya tenia. Con dos
    //     infectados parejos cambiaba de uno a otro varias veces por segundo y no terminaba de tirarle a ninguno.
    //  2. El error de punteria se sorteaba de nuevo en CADA cuadro: el cuerpo (y la camara, cuando el bot lleva al jugador)
    //     temblaba +-Error grados cuadro a cuadro.
    // Ahora el blanco que se tiene solo se cambia por otro claramente mejor, y el error se sostiene 0,3 s (la misma amplitud y
    // el mismo sorteo por cuadro, para no alterar el resto de lo que el bot decide al azar).
    public static class PunteriaDeBot
    {
        /// <summary>Otro blanco tiene que tener menos de esta fraccion del puntaje del actual para quitarle el lugar (menor puntaje = mejor).</summary>
        public const float VentajaParaCambiar = 0.7f;
        /// <summary>Segundos que se sostiene un mismo error de punteria.</summary>
        public const float CadaCuanto = 0.3f;

        /// <summary>Puntaje que otro tiene que mejorar para desplazar al blanco actual. Los puntajes negativos son prioridades (una presa agarrada): no los desplaza un empate.</summary>
        public static float Umbral(float puntajeDelActual) => puntajeDelActual > 0f ? puntajeDelActual * VentajaParaCambiar : puntajeDelActual;

        /// <summary>¿Este candidato le quita el lugar al blanco actual?</summary>
        public static bool Desplaza(float puntajeDelCandidato, float puntajeDelActual) => puntajeDelCandidato < Umbral(puntajeDelActual);

        public struct Error
        {
            float valor, resta;
            /// <summary><paramref name="sorteo"/> es el azar de este cuadro en [0,1); solo se usa cuando toca renovar el error.</summary>
            public float Dar(double sorteo, float amplitud, float dt)
            {
                resta -= dt;
                if (resta <= 0f) { valor = (float)(sorteo * 2.0 - 1.0); resta = CadaCuanto; }
                return valor * amplitud;
            }
        }
    }
}
