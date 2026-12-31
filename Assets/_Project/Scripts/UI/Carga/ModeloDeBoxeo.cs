using System;

namespace SP.UI.Carga
{
    public enum Golpe { Ninguno, Punio, Patada }

    // Minijuego de la pantalla de carga: un boxeador y una bolsa. Este es el MODELO: solo numeros (sin Unity, sin interfaz), para
    // poder probarlo sin abrir una escena. La bolsa es un pendulo amortiguado: cada golpe le da un empujon y vuelve sola al reposo.
    // La vista (VistaDeBoxeo) lo dibuja y el controlador (MinijuegoDeBoxeo) le pasa las entradas y el tiempo.
    public sealed class ModeloDeBoxeo
    {
        // Pendulo: aceleracion = -Rigidez * angulo - Freno * velocidad (radianes y segundos).
        public const float Rigidez = 42f, Freno = 3.4f, AnguloMaximo = 0.9f;
        public const float ImpulsoDePunio = 2.8f, ImpulsoDePatada = 4.6f;
        // Cuanto dura el gesto y a que altura del gesto llega el golpe a la bolsa.
        public const float DuracionDePunio = 0.24f, DuracionDePatada = 0.36f, ImpactoDePunio = 0.06f, ImpactoDePatada = 0.1f;
        const float Paso = 1f / 120f;

        public float Angulo { get; private set; }        // + = la bolsa se aleja del boxeador
        public float Velocidad { get; private set; }
        public Golpe Pose { get; private set; }          // gesto en curso (Ninguno = en guardia)
        public float TiempoDePose { get; private set; }
        public bool ManoIzquierda { get; private set; }  // los puños se alternan
        public int Punios { get; private set; }
        public int Patadas { get; private set; }
        public int Golpes => Punios + Patadas;
        public float Destello { get; private set; }      // 1 al impactar, cae a 0
        public float Sacudida { get; private set; }      // idem, para mover el dibujo
        public Golpe UltimoImpacto { get; private set; }
        public float Reloj { get; private set; }

        // Avisa cuando el golpe LLEGA a la bolsa (ahi suena y destella).
        public event Action<Golpe> Impacto;

        Golpe pendiente;

        public static float Duracion(Golpe g) => g == Golpe.Patada ? DuracionDePatada : DuracionDePunio;
        static float Demora(Golpe g) => g == Golpe.Patada ? ImpactoDePatada : ImpactoDePunio;

        // 0 en guardia, 1 con el brazo o la pierna estirados del todo (sube rapido, vuelve mas lento).
        public float Extension
        {
            get
            {
                if (Pose == Golpe.Ninguno) return 0f;
                float d = Demora(Pose), t = TiempoDePose;
                if (t <= d) return t / d;
                return Math.Max(0f, 1f - (t - d) / (Duracion(Pose) - d));
            }
        }

        public bool EnReposo => Pose == Golpe.Ninguno && pendiente == Golpe.Ninguno && Math.Abs(Angulo) < 0.01f && Math.Abs(Velocidad) < 0.02f;

        // Cada entrada cuenta al instante (se puede machacar): si habia un golpe en viaje, llega ya y arranca el nuevo.
        public void Pegar(Golpe g)
        {
            if (g == Golpe.Ninguno) return;
            if (pendiente != Golpe.Ninguno) Impactar();
            if (g == Golpe.Punio) { Punios++; ManoIzquierda = !ManoIzquierda; } else Patadas++;
            Pose = g; TiempoDePose = 0f; pendiente = g;
        }

        public void Avanzar(float dt)
        {
            if (dt <= 0f || float.IsNaN(dt)) return;
            if (dt > 0.25f) dt = 0.25f;   // un tiron de la carga no dispara la bolsa
            while (dt > 0f)
            {
                float h = dt < Paso ? dt : Paso;
                dt -= Paso;
                Reloj += h;
                if (Pose != Golpe.Ninguno)
                {
                    TiempoDePose += h;
                    if (pendiente != Golpe.Ninguno && TiempoDePose >= Demora(Pose)) Impactar();
                    if (TiempoDePose >= Duracion(Pose)) { Pose = Golpe.Ninguno; TiempoDePose = 0f; }
                }
                Velocidad += (-Rigidez * Angulo - Freno * Velocidad) * h;
                Angulo += Velocidad * h;
                if (Angulo > AnguloMaximo) { Angulo = AnguloMaximo; if (Velocidad > 0f) Velocidad = 0f; }
                if (Angulo < -AnguloMaximo) { Angulo = -AnguloMaximo; if (Velocidad < 0f) Velocidad = 0f; }
                Destello = Math.Max(0f, Destello - h * 5f);
                Sacudida = Math.Max(0f, Sacudida - h * 4f);
            }
        }

        void Impactar()
        {
            var g = pendiente;
            pendiente = Golpe.Ninguno;
            Velocidad += g == Golpe.Patada ? ImpulsoDePatada : ImpulsoDePunio;
            Destello = 1f;
            Sacudida = g == Golpe.Patada ? 1f : 0.6f;
            UltimoImpacto = g;
            try { Impacto?.Invoke(g); } catch (Exception) { /* un oyente roto no frena el minijuego */ }
        }
    }

    // De la entrada al golpe, sin leer dispositivos (lo hace el controlador): clic = puño, tecla = patada; con el dedo, la mitad
    // izquierda de la pantalla pega con el puño y la derecha patea.
    public static class EntradaDeBoxeo
    {
        public static Golpe DeToque(float x, float anchoDePantalla) => x < anchoDePantalla * 0.5f ? Golpe.Punio : Golpe.Patada;

        // Un toque tambien llega como clic en algunos navegadores: si hubo toque en este cuadro, el clic no cuenta aparte.
        public static void Resolver(bool clic, bool tecla, bool huboToque, float toqueX, float anchoDePantalla, out bool punio, out bool patada)
        {
            punio = false; patada = tecla;
            if (huboToque) { if (DeToque(toqueX, anchoDePantalla) == Golpe.Punio) punio = true; else patada = true; }
            else if (clic) punio = true;
        }
    }
}

namespace SP.UI.Carga
{
    // Regla de la pantalla de carga, sin Unity: cuanto muestra la barra y cuando se entra. No recibe ninguna entrada del jugador:
    // la carga ENTRA SOLA (las teclas y los clics son del boxeador). La barra nunca se adelanta al avance real y, con minimo,
    // la pantalla se ve al menos Minimo segundos; el ultimo tramo de la barra se completa en el momento de entrar.
    public sealed class ReglaDeCarga
    {
        public const float MinimoConJugador = 2.5f, MinimoAutomatico = 0.45f, EsperaInicial = 0.1f;

        public readonly bool SinMinimo;
        public readonly float Minimo, Rampa;
        public float Tiempo { get; private set; }
        public float Progreso { get; private set; }
        public bool Lista { get; private set; }
        float t;

        // sinMinimo: recorridos automaticos (batch, pilotos): la barra sube en 0,9 s como antes de la fase 3.
        public ReglaDeCarga(bool sinMinimo)
        {
            SinMinimo = sinMinimo;
            Minimo = sinMinimo ? MinimoAutomatico : MinimoConJugador;
            Rampa = sinMinimo ? 0.9f : MinimoConJugador - 0.3f;
        }

        // La escena destino se empieza a cargar despues de un instante con la pantalla ya a la vista.
        public bool TocaEmpezar => Tiempo >= EsperaInicial;

        // dt en segundos reales; avanceReal de 0 a 1 (1 = la escena destino ya esta lista para activarse). True cuando ya se entra.
        public bool Avanzar(float dt, float avanceReal)
        {
            if (Lista) return true;
            if (dt < 0f || float.IsNaN(dt)) dt = 0f;
            Tiempo += Math.Min(dt, 0.25f);                      // un cuadro trabado no se come el minimo
            t = Math.Min(1f, t + Math.Min(dt, 0.1f) / Rampa);   // ni salta el trazo del mapa
            avanceReal = Math.Max(0f, Math.Min(1f, avanceReal));
            if (t >= 1f && avanceReal >= 1f && Tiempo >= Minimo) { Progreso = 1f; Lista = true; return true; }
            Progreso = Math.Max(Progreso, Math.Min(SinMinimo ? t : t * 0.97f, avanceReal * 0.99f));
            return false;
        }
    }
}
