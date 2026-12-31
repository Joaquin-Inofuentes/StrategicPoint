using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using SP.Red;
using SP.Red.Lobby;
using SP.Presentation;
using SP.UI.Inicio;

namespace SP.UI.Lobby
{
    // Vive mientras corre el juego: dice donde esta la persona (menu, sala, partida o jugando sola), mueve el lobby y muestra las
    // invitaciones en cualquier pantalla del menu. En los recorridos automaticos no se conecta solo.
    public sealed class ServicioDeLobby : MonoBehaviour
    {
        public const string EscenaDelMenu = "SC_MainMenu", ArgumentoDePrueba = "-redlobby";
        public static IdentidadDeCliente IdentidadDePrueba;
        static ServicioDeLobby activo;
        public static ServicioDeLobby Activo => activo;
        public NucleoDeLobby Nucleo { get; private set; }
        public AvisosDeInvitacion Avisos { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => activo = null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Arrancar()
        {
            bool prueba = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), ArgumentoDePrueba) >= 0;
            // Sin Photon no hay a quien ver desde el menu: se arma recien al abrir el lobby.
            if (!Transiciones.Automatico && !Salas.Servicio.EsSimulado && !prueba) Obtener();
        }

        // En Play hay uno solo; fuera de Play (comprobaciones) cada pantalla usa el suyo.
        public static NucleoDeLobby ObtenerNucleo() => Application.isPlaying ? Obtener().Nucleo : new NucleoDeLobby();

        public static ServicioDeLobby Obtener()
        {
            if (activo != null) return activo;
            var go = new GameObject("ServicioDeLobby");
            DontDestroyOnLoad(go);
            activo = go.AddComponent<ServicioDeLobby>();
            return activo;
        }

        void Awake()
        {
            Nucleo = new NucleoDeLobby(null, IdentidadDePrueba);
            Avisos = AvisosDeInvitacion.Crear(transform, Nucleo);
            // La sala dio el lugar: hace falta la pantalla del lobby, este donde este.
            Nucleo.Bus.Suscribir<HayQueEntrar>(_ => { if (PantallaDeLobby.Abierta == null && MainMenuController.Activo != null) PantallaDeLobby.Abrir(MainMenuController.Activo.transform.parent, 1, true); });
            SceneManager.sceneLoaded += AlCargar;
            Ubicar(SceneManager.GetActiveScene().name);
        }

        void OnDestroy() { SceneManager.sceneLoaded -= AlCargar; Nucleo.Lobby.Cerrar(); }
        void OnApplicationQuit() => Nucleo.Lobby.Cerrar();
        void AlCargar(Scene s, LoadSceneMode m) { if (m == LoadSceneMode.Single) Ubicar(s.name); }

        void Ubicar(string escena)
        {
            if (escena == EscenaDelMenu) { Nucleo.Sala.Olvidar(); Nucleo.Lobby.IrAlMenu(); }
            else if (Sesion.EnRed) Nucleo.Lobby.EmpezarPartida();
            else Nucleo.Lobby.JugarSolo();
        }

        void Update()
        {
            if (HuboActividad()) Nucleo.Lobby.Actividad();
            Nucleo.Paso(Time.unscaledDeltaTime);
        }

        static bool HuboActividad()
        {
            var k = Keyboard.current; var r = Mouse.current; var d = Touchscreen.current; var g = Gamepad.current;
            return (k != null && k.anyKey.isPressed) || (r != null && (r.delta.ReadValue().sqrMagnitude > 0f || r.leftButton.isPressed)) || (d != null && d.primaryTouch.press.isPressed) || (g != null && g.wasUpdatedThisFrame && g.leftStick.ReadValue().sqrMagnitude > 0.1f);
        }
    }
}
