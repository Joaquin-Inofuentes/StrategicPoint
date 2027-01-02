using UnityEngine;
using SP.Core;
using SP.Presentation;

namespace SP.Sonido
{
    public enum Pista { Introduccion, Accion, Calma, Menu, Selector }

    // Los temas del usuario, en Resources/Audio/Usuario (hoja: LEEME.md de esa carpeta, Docs/MUSICA.md). Cada ranura admite
    // varios temas numerados de tres partes (menu1-intro, menu1-loop, menu1-final) que se alternan, o un solo archivo con el
    // nombre de la ranura, en lazo. Este objeto (uno solo, sobrevive a las escenas) mira en que anda el juego y escucha los
    // golpes del bus; ControladorDeMusica decide y VistaDeMusica reproduce.
    public sealed class MusicaDeUsuario : MonoBehaviour
    {
        public const string Carpeta = "Audio/Usuario/";
        public const float SegundosDeFundido = 1.5f, Volumen = 0.5f, CadaCuanto = 0.25f;

        public static string Nombre(Pista p)
        {
            switch (p)
            {
                case Pista.Introduccion: return "introduccion";
                case Pista.Accion: return "accion";
                case Pista.Calma: return "calma";
                case Pista.Menu: return "menu";
                default: return "selector";
            }
        }

        static readonly int[] cantidades = { -1, -1, -1, -1, -1 };

        static AudioClip Cargar(string nombre) => RecursosCache.Cargar<AudioClip>(Carpeta + nombre);

        // Cuantos temas tiene la ranura. El archivo suelto (menu.ogg) gana: es el unico.
        public static int Cantidad(Pista p)
        {
            int i = (int)p;
            if (cantidades[i] >= 0) return cantidades[i];
            int n = 0;
            if (Cargar(Nombre(p)) != null) n = 1;
            else while (Cargar(Nombre(p) + (n + 1) + "-loop") != null) n++;
            // En web la musica llega despues del menu: hasta entonces la cuenta no es definitiva.
            return PaquetesWeb.EnCamino(Carpeta + Nombre(p)) ? n : cantidades[i] = n;
        }

        public static TemaDeMusica Tema(Pista p, int indice)
        {
            var suelto = Cargar(Nombre(p));
            if (suelto != null) return new TemaDeMusica(null, suelto, null);
            var b = Nombre(p) + (indice + 1) + "-";
            return new TemaDeMusica(Cargar(b + "intro"), Cargar(b + "loop"), Cargar(b + "final"));
        }

        public static bool Hay(Pista p) => Cantidad(p) > 0;

        // Paso de un fundido lineal; puro para probarlo sin audio.
        public static float Fundido(float actual, float objetivo, float dt) => Mathf.MoveTowards(actual, objetivo, dt / SegundosDeFundido);

        // Que pista propia pide el momento (null = ninguna).
        public static Pista? Pedida(bool introduccion, bool secuenciaJugando) => introduccion ? Pista.Introduccion : secuenciaJugando ? Pista.Accion : (Pista?)null;

        // En que anda la secuencia (moto, lancha, helicoptero) segun sus avisos de cinematica: la primera es la intro y la otra, el final.
        public enum MomentoDeSecuencia { Ninguno, Intro, Jugando, Final }
        static MomentoDeSecuencia momento;

        public static MomentoDeSecuencia Siguiente(MomentoDeSecuencia m, bool cine)
            => cine ? (m == MomentoDeSecuencia.Ninguno ? MomentoDeSecuencia.Intro : MomentoDeSecuencia.Final)
                    : (m == MomentoDeSecuencia.Intro ? MomentoDeSecuencia.Jugando : MomentoDeSecuencia.Ninguno);

        public static void Cinematica(bool si) => momento = Siguiente(momento, si);

        static MusicaDeUsuario actual;
        ControladorDeMusica controlador;
        System.IDisposable golpes;
        MomentoDeMusica ahora;
        float proximaMirada;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar()
        {
            actual = null; momento = MomentoDeSecuencia.Ninguno;
            for (int i = 0; i < cantidades.Length; i++) cantidades[i] = -1;
            UnityEngine.SceneManagement.SceneManager.sceneLoaded -= AlCargar;
            UnityEngine.SceneManagement.SceneManager.sceneLoaded += AlCargar;
        }

        static void AlCargar(UnityEngine.SceneManagement.Scene escena, UnityEngine.SceneManagement.LoadSceneMode modo)
        {
            momento = MomentoDeSecuencia.Ninguno;
            if (actual != null) actual.controlador.Combate.Olvidar();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Iniciar()
        {
            if (actual != null || !Application.isPlaying) return;
            var go = new GameObject("MusicaDeUsuario");
            DontDestroyOnLoad(go);
            go.AddComponent<VistaDeMusica>();
            actual = go.AddComponent<MusicaDeUsuario>();
        }

        void Awake() => controlador = new ControladorDeMusica(Cantidad, e => EventBus.Instance.Publish(e));
        void OnEnable() => golpes = EventBus.Instance.Subscribe<DamageTakenEvent>(AlRecibirDanio);
        void OnDisable() => golpes?.Dispose();

        // Un golpe de combate: entre bandos distintos, con el jugador de un lado y cerca de la camara.
        void AlRecibirDanio(DamageTakenEvent e)
        {
            if (e.Amount <= 0) return;
            var victima = ActorRegistry.FindById(e.TargetId);
            var atacante = ActorRegistry.FindById(e.AttackerId);
            if (victima == null || atacante == null || victima.Team == atacante.Team) return;
            if (victima.Team != SP.Combat.TeamId.Player && atacante.Team != SP.Combat.TeamId.Player) return;
            var cam = CamaraPrincipal.Actual;
            if (cam == null) return;
            var pos = cam.transform.position;
            float alcance = MusicDirector.AlcanceDeCombate;
            if (Vector3.Distance(victima.transform.position, pos) <= alcance || Vector3.Distance(atacante.transform.position, pos) <= alcance)
                controlador.Combate.Golpe(Time.time);
        }

        void Mirar()
        {
            var historia = SP.Historia.EscenaDeHistoria.Activa;
            bool menu = MenuAmbiente.EnPantalla;
            ahora.Introduccion = historia != null && historia.Momento == SP.Historia.Momento.Antes
                || SP.Operacion.CinematicaDeOperacion.IntroActiva
                || momento == MomentoDeSecuencia.Intro;
            ahora.Secuencia = momento == MomentoDeSecuencia.Jugando;
            ahora.Menu = menu;
            ahora.Selector = MenuAmbiente.SelectorAbierto;
            // Sin calma propia, la mision la sigue sonando MusicDirector.
            ahora.Mision = MusicDirector.EnMision && Hay(Pista.Calma);
        }

        void Update()
        {
            if (Time.unscaledTime < proximaMirada) return;
            proximaMirada = Time.unscaledTime + CadaCuanto;
            Mirar();
            ahora.CombateForzado = MusicDirector.CombateForzado;
            controlador.Paso(ahora, Time.time);
        }
    }
}
