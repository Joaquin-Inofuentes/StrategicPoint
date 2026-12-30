namespace SP.Zombis
{
    // La regla del forcejeo, una sola para todos los modos con zombis y sin nada de Unity (se prueba sola): agarrado, cada pulsacion suma a
    // una barra que baja sola con el tiempo. Llena, se suelta. Sin pulsar no se llena nunca: sigue pasando lo de siempre (el que agarra
    // lastima hasta que un companero le pega o el agarrado cae).
    //
    // Numeros (medidos en ChecksCoherencia FORCEJEO_REGLA): a 6 pulsaciones por segundo se suelta en 2,7 s, a 7 en 2,0 y a 8 en 1,6; a 4 tarda 9 s
    // (mas de lo que se aguanta agarrado) y a 3 o menos la barra no llega nunca. El equilibrio es 3,2 por segundo.
    public struct ForcejeoDeAgarre
    {
        public const float PorPulso = 0.125f, CaidaPorSegundo = 0.4f;
        public const float Gracia = 1.5f;           // recien soltado, nadie lo vuelve a agarrar
        public const int PulsosPorPaso = 3;         // tope por paso: una rafaga atrasada de la red no llena la barra de golpe
        // Los que no maneja una persona (companeros, piloto, bots de red) "pulsan" a ritmo de persona tranquila, tras reaccionar:
        // solos se sueltan en 4,6 s; antes los libera un companero que le pegue al que agarra.
        public const float RitmoDeBot = 5f, ReaccionDeBot = 0.4f;

        public float Barra { get; private set; }    // 0..1
        public float Tiempo { get; private set; }   // segundos agarrado
        public float Vacia { get; private set; }    // segundos seguidos con la barra en cero (no esta forcejeando)
        public int Pulsos { get; private set; }

        public void Empezar() { Barra = 0f; Tiempo = 0f; Vacia = 0f; Pulsos = 0; }

        /// <summary>Avanza la regla. Devuelve true en el paso en que la barra se llena (se solto).</summary>
        public bool Paso(float dt, int pulsos)
        {
            if (dt < 0f) dt = 0f;
            if (pulsos < 0) pulsos = 0; else if (pulsos > PulsosPorPaso) pulsos = PulsosPorPaso;
            Tiempo += dt;
            Barra -= CaidaPorSegundo * dt;
            if (Barra < 0f) Barra = 0f;
            Pulsos += pulsos;
            Barra += PorPulso * pulsos;
            Vacia = Barra <= 0f ? Vacia + dt : 0f;
            if (Barra < 1f) return false;
            Barra = 1f;
            return true;
        }

        /// <summary>Cuantas pulsaciones lleva dadas un bot a los 'tiempo' segundos de agarrado.</summary>
        public static int PulsosDeBot(float tiempo) => tiempo <= ReaccionDeBot ? 0 : (int)((tiempo - ReaccionDeBot) * RitmoDeBot);

        /// <summary>Segundos que tarda en soltarse quien pulsa parejo a 'ritmo' por segundo (-1: no se suelta en 'tope' s).</summary>
        public static float SegundosParaSoltarse(float ritmo, float tope = 30f, float dt = 1f / 60f)
        {
            var f = new ForcejeoDeAgarre();
            f.Empezar();
            float debe = 0f;
            for (float t = 0f; t < tope; t += dt)
            {
                debe += ritmo * dt;
                int n = (int)debe; debe -= n;
                if (f.Paso(dt, n)) return f.Tiempo;
            }
            return -1f;
        }
    }
}
