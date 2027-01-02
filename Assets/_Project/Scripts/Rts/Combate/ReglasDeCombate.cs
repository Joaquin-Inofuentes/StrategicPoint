namespace SP.Rts
{
    // Las decisiones del combate del RTS, sin escena (los numeros, en RtsCatalogo).
    public static class ReglasDeCombate
    {
        // Solo se cambia de puesto si lo flanquean o se queda sin tiro, y nunca recien llegado.
        public static bool DebeReubicarse(float flanqueado, float sinTiro, float enElPuesto)
            => enElPuesto >= RtsCatalogo.MinimoEnElPuesto && (flanqueado >= RtsCatalogo.SegundosFlanqueado || sinTiro >= RtsCatalogo.SegundosSinTiro);

        // Una sola retirada, con muy poca vida y sin una orden que lo obligue a estar ahi.
        public static bool DebeRetirarse(int vida, int maximo, bool yaSeRetiro, Orden orden)
            => !yaSeRetiro && vida > 0 && vida < maximo * RtsCatalogo.VidaDeRetirada
               && (orden == Orden.Quieto || orden == Orden.AtacarMover || orden == Orden.Patrullar);

        public static bool PuedeGranada(float ahora, float proximaDelBando, float proximaDeLaUnidad, float distancia, int juntos, bool aCubierto, int propiosEnElRadio, int granadas)
            => granadas > 0 && propiosEnElRadio == 0 && ahora >= proximaDelBando && ahora >= proximaDeLaUnidad
               && distancia >= SP.Ai.AiBrain.DistanciaMinimaGranadaIA && distancia <= SP.Ai.AiBrain.DistanciaMaximaGranadaIA
               && (juntos >= RtsCatalogo.EnemigosParaGranada || aCubierto);
    }

    // El francotirador: apunta quieto a un blanco, la carga se llena y al completarse tira. Cambiar o perder el blanco la vacia.
    public struct CargaDeFrancotirador
    {
        int blanco;
        float carga, espera;
        public float Fraccion => carga / RtsCatalogo.CargaDeFrancotirador;

        public void Heredar(int id) => blanco = id;

        // id < 0: sin blanco a la vista. True en el paso en que sale el tiro.
        public bool Avanzar(float dt, int id)
        {
            if (espera > 0f) { espera -= dt; carga = 0f; return false; }
            if (id < 0 || id != blanco) { blanco = id; carga = 0f; if (id < 0) return false; }
            carga += dt;
            if (carga < RtsCatalogo.CargaDeFrancotirador) return false;
            carga = 0f;
            espera = RtsCatalogo.EsperaDeFrancotirador;
            return true;
        }
    }
}
