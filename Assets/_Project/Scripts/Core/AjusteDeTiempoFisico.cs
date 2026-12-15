using UnityEngine;

namespace SP.Core
{
    // Pedido "picos de ms con muchos cohetes": Unity recupera el tiempo perdido de un frame lento ejecutando varios pasos de fisica juntos (hasta
    // Time.maximumDeltaTime / fixedDeltaTime). Con el tope por defecto (0,33 s) un frame de 300 ms corria 15 pasos de fisica seguidos: el paso 15 tambien
    // era caro y el siguiente frame salia aun mas lento (espiral de tirones). Con 0,1 s el maximo son 5 pasos por frame: si la maquina no llega, el juego
    // va un poco mas lento en vez de congelarse. En juego normal (frames de 16-33 ms) no cambia nada.
    public static class AjusteDeTiempoFisico
    {
        public const float MaximoDeltaTime = 0.1f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Aplicar() { Time.maximumDeltaTime = MaximoDeltaTime; }
    }
}
