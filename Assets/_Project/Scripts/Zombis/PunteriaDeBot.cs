namespace SP.Zombis
{
    // Punteria de los bots de Sal Negra y de las olas (los companeros que maneja el juego y el piloto de las partidas automaticas).
    //
    // El defecto (se veia en el video v8 como un ir y venir entre dos infectados): el bot volvia a elegir blanco cada 0,25 s
    // quedandose con el de mejor puntaje, sin preferir al que ya tenia. Con dos infectados parejos cambiaba de uno a otro varias
    // veces por segundo y no terminaba de tirarle a ninguno. Ahora el blanco que se tiene solo se cambia por otro claramente mejor.
    //
    // Lo que NO se cambio: el error de punteria se sigue sorteando en cada cuadro (un temblor de +-Error grados). Se probo
    // sostenerlo 0,3 s y, aunque la amplitud era la misma, cambiaba el resultado de las partidas automaticas lo bastante como
    // para poner en rojo COH-BES-16 y TOT-DDA-ESTABLE; se volvio atras. Si hay que quitar ese temblor, es suavizando lo que se
    // ve (el giro del cuerpo o de la camara), no la punteria.
    public static class PunteriaDeBot
    {
        /// <summary>Otro blanco tiene que tener menos de esta fraccion del puntaje del actual para quitarle el lugar (menor puntaje = mejor).</summary>
        public const float VentajaParaCambiar = 0.7f;

        /// <summary>Puntaje que otro tiene que mejorar para desplazar al blanco actual. Los puntajes negativos son prioridades (una presa agarrada): no los desplaza un empate.</summary>
        public static float Umbral(float puntajeDelActual) => puntajeDelActual > 0f ? puntajeDelActual * VentajaParaCambiar : puntajeDelActual;

        /// <summary>¿Este candidato le quita el lugar al blanco actual?</summary>
        public static bool Desplaza(float puntajeDelCandidato, float puntajeDelActual) => puntajeDelCandidato < Umbral(puntajeDelActual);
    }
}
