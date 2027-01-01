using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Ai;
using SP.Combat;
using SP.CameraSystem;
using SP.Core;
using SP.UI;
using SP.Vehicles;
using SP.Presentation;
using SP.Interaction;

namespace SP.Player
{
    // PlayerInputDriver (parte): menu radial de [Q] y ejecucion de las ordenes de escuadra.
    public partial class PlayerInputDriver
    {
        // -----------------------------------------------------------
        // Menu de ordenes: [Q] sostenido
        // -----------------------------------------------------------

        // Umbral que separa los dos gestos de la MISMA tecla.
        // BUG REAL reportado jugando: con 0,5 s el radial tardaba medio
        // segundo entero en aparecer despues de mantener [Q] -- un click
        // real (tocar y soltar) dura bien por debajo de eso, asi que medio
        // segundo es mucho mas de lo que hace falta para distinguir un
        // toque de un mantenido. Bajado al minimo que sigue siendo mayor
        // que un click deliberado (tipicamente 80-120 ms): el radial ahora
        // se siente practicamente instantaneo al mantener, sin que un
        // click rapido lo dispare por error.
        public const float SostenerParaMenu = 0.15f;

        // Pedido explicito: "si aprieto 2 veces seguidas rapido (en menos de 1 segundo) vienen a seguirme si o si".
        // Una pulsacion de [Q] que dura menos que esto y NO elige nada en el radial (se suelta con el cursor en el
        // centro) cuenta como UN toque; dos toques a menos de VentanaDobleToque (ver AccionRapidaDeQ) son "SIGANME" para TODA
        // la escuadra, sin importar la mira, la seleccion ni lo que esten haciendo. Un toque solo no hace nada.
        public const float ToqueMaximoParaSeguir = 1f;
        // "Siganme": durante estos segundos los aliados ignoran el combate y vienen a vos si o si (ver AiBrain.IssueFollowOrder).
        public const float SeguirForzadoSegundos = 2f;

        // La logica vive en las clases MandoRadial*; aca quedan los datos publicos, las delegaciones y el adaptador.
        MandoRadialPartes partesDelRadial;
        MandoRadialPartes PartesDelRadial => partesDelRadial ?? (partesDelRadial = new MandoRadialPartes(new AdaptadorDelRadial(this)));
        // Punto al que apuntaba al abrir el radial (lo lee el toque de [Q] en PlayerInputDriver.Interaccion.cs).
        AimResult? aimCongelado => PartesDelRadial.Estado.aimCongelado;

        // Fase 4 (F): [Q] mantenida apuntando a una unidad propia es para esa unidad (seguirme / actuar sola), no abre el menu.
        // Lo pone quien manda la tropa; devuelve false si no le corresponde.
        public static System.Func<Soldier, bool> ManteniendoQSobre;

        void ActualizarMenuDeOrdenes() => PartesDelRadial.Gesto.ActualizarMenuDeOrdenes();
        public Soldier AliadoApuntado() => PartesDelRadial.Gesto.AliadoApuntado();
        public void ResolverGestoDeQ(bool toque, bool sostenido, bool sigueApretada) => PartesDelRadial.Gesto.ResolverGestoDeQ(toque, sostenido, sigueApretada);

        // Toda la escuadra viva te sigue, SI O SI: ignora la seleccion de RTS, la mira y lo que estuvieran haciendo
        // (IssueFollowOrder pisa cualquier orden, cola o cobertura). Solo se salta a los que estan dentro de un
        // vehiculo (bajarlos por sorpresa en marcha seria peor). Devuelve a cuantos les llego.
        // Bug #218: "siganme" llega solo a los que estan cerca del jugador (los milicianos lejanos no cruzan el mapa hacia el).
        public const float RadioDeSeguirme = 30f;
        public static bool EstaCercaParaSeguirme(Soldier s, Soldier yo) => MandoRadialTropa.EstaCercaParaSeguirme(s, yo);
        public int SeguirTodosSiOSi() => PartesDelRadial.Tropa.SeguirTodosSiOSi();

        public bool RadialAbierto => OrdenesMenu != null && OrdenesMenu.Abierto;

        public List<Soldier> DestinatariosDeOrden() => PartesDelRadial.Tropa.DestinatariosDeOrden();
        public bool EjecutarOrdenDelMenu(int opcion) => PartesDelRadial.Tropa.EjecutarOrdenDelMenu(opcion);
        List<Soldier> DestinatariosPorSub(int sub, out string aviso) => PartesDelRadial.Tropa.DestinatariosPorSub(sub, out aviso);
        Soldier SoldadoDeEscuadra(int n) => PartesDelRadial.Tropa.SoldadoDeEscuadra(n);
        void CycleLivingAlly(int direction) => PartesDelRadial.Tropa.CycleLivingAlly(direction);

        // Radial de [Q] por capas: categoria (anillo interior) y opcion (anillo exterior).
        // Publico para que la suite y las pruebas de juego puedan ejercerlo sin teclado.
        //   0 IR ALLI          1 CUBRIRSE (segun donde miro)   2 ATACAR      3 POSICION
        //   4 CURAR            5 TANQUE                         6 POSEER      7 DEMOLER
        // Aviso de cada orden radial que salio bien (categoria, opcion): lo escucha el tutorial.
        public event System.Action<int, int> OrdenRadialEjecutada;
        public bool EjecutarOrdenRadial(int categoria, int sub = 0) => PartesDelRadial.Ejecucion.EjecutarOrdenRadial(categoria, sub);

        public static readonly Color[] ColorDeCategoria =
        {
            new Color(0.35f, 0.75f, 1f),   // 0 IR ALLI
            new Color(0.30f, 0.80f, 1f),   // 1 CUBRIRSE
            new Color(1f, 0.35f, 0.30f),   // 2 ATACAR
            new Color(0.85f, 0.85f, 0.95f),// 3 POSICION
            new Color(0.35f, 0.95f, 0.5f), // 4 CURAR
            new Color(1f, 0.82f, 0.25f),   // 5 TANQUE
            new Color(0.75f, 0.55f, 1f),   // 6 POSEER
            new Color(1f, 0.6f, 0.2f),     // 7 DEMOLER
            new Color(1f, 0.82f, 0.25f),   // 8 TORRETA
            new Color(0.4f, 1f, 0.7f),     // 9 INTERACTUAR
        };

        public bool UsarTorreta(TorretaFija t) => PartesDelRadial.Torreta.UsarTorreta(t);
        public void SalirDeTorreta() => PartesDelRadial.Torreta.SalirDeTorreta();
        IEnumerator EsperarYMontarTorreta(Soldier s, TorretaFija t) => PartesDelRadial.Torreta.EsperarYMontarTorreta(s, t);
        void ActualizarTorretaFija() => PartesDelRadial.Torreta.ActualizarTorretaFija();

        void Avisar(string texto)
        {
            if (ModeToast != null) ModeToast.Show(texto);
        }

        // Lo unico que las partes del radial ven del mando.
        sealed class AdaptadorDelRadial : IMandoRadial
        {
            readonly PlayerInputDriver d;
            internal AdaptadorDelRadial(PlayerInputDriver mando) { d = mando; }

            public PlayerBrain Brain => d.Brain;
            public CameraRig Rig => d.Rig;
            public MenuDeOrdenes OrdenesMenu => d.OrdenesMenu;
            public SelectionController Selection => d.Selection;
            public ModeToastView ModeToast => d.ModeToast;
            public List<Soldier> Squad => d.Squad;
            public Transform transform => d.transform;
            public AimResult UltimaMira => d.ultimoResultadoDeMira;
            public VehicleSeatRole? currentSeat => d.currentSeat;
            public float interactRadius => d.interactRadius;
            public bool autoConduccion { set => d.autoConduccion = value; }
            public TorretaFija torretaActual { get => d.torretaActual; set => d.torretaActual = value; }
            public TorretaFija torretaPendiente { get => d.torretaPendiente; set => d.torretaPendiente = value; }
            public Vector3? destinoAuto { get => d.destinoAuto; set => d.destinoAuto = value; }

            public Coroutine StartCoroutine(IEnumerator rutina) => d.StartCoroutine(rutina);
            public void Avisar(string texto) => d.Avisar(texto);
            public void RejectOrder(string motivo) => d.RejectOrder(motivo);
            public void AccionRapidaDeQ() => d.AccionRapidaDeQ();
            public void NotificarOrdenRadial(int categoria, int sub) => d.OrdenRadialEjecutada?.Invoke(categoria, sub);
            public ContextoRadial ConstruirContextoRadial(AimResult aim) => d.ConstruirContextoRadial(aim);
            public int PrimeraOpcionVisible(int categoria) => d.PrimeraOpcionVisible(categoria);
            public IOrdenableAAliados OrdenableEnLaMira(AimResult aim) => d.OrdenableEnLaMira(aim);
            public bool EnviarAInteractuar(IOrdenableAAliados o, int sub) => d.EnviarAInteractuar(o, sub);
            public bool TryPossess(Soldier s) => d.TryPossess(s);
            public AimResult ConMargenDeQ(AimResult aim, bool consumir) => d.ConMargenDeQ(aim, consumir);
            public bool TryResolverCobertura(AimResult r, out Vector3 punto, out Collider dueno) => d.TryResolverCobertura(r, out punto, out dueno);
            public Vehicle FindTheVehicle() => d.FindTheVehicle();
            public bool TryGroundPointBehindVehicle(Ray rayo, out Vector3 punto) => d.TryGroundPointBehindVehicle(rayo, out punto);
            public bool TryIssueVehicleMoveOrder(Vector3 punto, Vehicle vehiculo) => d.TryIssueVehicleMoveOrder(punto, vehiculo);
            public void EnterVehicle(Vehicle vehiculo) => d.EnterVehicle(vehiculo);
            public void ExitVehicle() => d.ExitVehicle();
        }
    }
}
