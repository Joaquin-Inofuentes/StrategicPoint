using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Core;

namespace SP.Presentation
{
    // Lo que un modo de juego le cuenta a la pausa comun. La pausa (PauseController: tecla, panel, tiempo, sonido, puntero,
    // configuraciones) es UNA sola para todo el juego; cada modo solo dice cuando se puede pausar, que botones propios suma y
    // como se sale de el. Los modos que juegan con PlayerInputDriver (campana, bandera, puestos, Sal Negra) no necesitan
    // anfitrion: la pausa ya conoce a ese jugador.
    public interface IAnfitrionDePausa
    {
        // false en el final de la partida, en una cinematica, en un recorrido automatico...
        bool PuedePausar { get; }
        // true mientras el modo juega con el puntero capturado (vista en primera persona). Si se pierde la captura con esto en
        // true, no la solto el juego: fue el navegador (Esc) y hay que pausar.
        bool QuiereElPuntero { get; }
        // En una sesion de red la pausa de uno no frena la partida de todos: se ve el menu pero el sonido y el reloj siguen.
        bool EnRed { get; }
        // Esc "un paso atras" DENTRO del modo antes de pausar (cerrar la tienda, el arbol, cancelar una orden). true = consumido.
        bool AtrasAntesDePausar();
        // Lo propio del modo al abrir o cerrar (volcar planes, apagar un cartel). El tiempo, el sonido y el puntero los pone la pausa.
        void AlCambiarLaPausa(bool abierta);
        // Fase 4: la pausa muestra SIEMPRE CONTINUAR, REINICIAR, CONFIGURACIONES, VOLVER AL MENU. La primera accion cuyo rotulo
        // empieza con "REINICIAR" es lo que hace el boton REINICIAR (sin ella se recarga la escena; en red queda apagado). Las
        // demas van en una fila chica debajo de las cuatro.
        void AccionesDePausa(List<AccionDePausa> lista);
        // Como se llama la salida en la confirmacion ("VOLVER AL MENU", "ABANDONAR MISION") y que hace una vez confirmado.
        string RotuloDeSalida { get; }
        void Salir();
    }

    // Algo que tapa al modo un rato (una escena de historia): mientras exista, manda el y no el modo de abajo.
    public interface IAnfitrionSuperpuesto : IAnfitrionDePausa { }

    public struct AccionDePausa
    {
        public string Rotulo;
        public Action Accion;
        public bool CierraLaPausa;   // REINICIAR la cierra antes de recargar; un interruptor (horizonte estable) no
        public AccionDePausa(string rotulo, Action accion, bool cierraLaPausa = true) { Rotulo = rotulo; Accion = accion; CierraLaPausa = cierraLaPausa; }
    }

    // Puerta unica de la pausa para los modos: registrarse, preguntar si esta abierta, abrirla y cerrarla.
    public static class Pausa
    {
        // Motivos (viajan en el evento de metricas "pausa").
        public const string PorTecla = "tecla", PorPuntero = "puntero", PorBoton = "boton", PorFoco = "foco";
        // El mismo arbol de paneles que arman las escenas de campana y el menu, guardado como prefab (lo genera
        // HeadlessTestRunner.GenerarPrefabDePausa con el mismo codigo): los modos sin HUD de campana lo instancian.
        public const string RutaDelPrefab = "Pausa/PausaComun";

        static IAnfitrionDePausa registrado, superpuesto;
        // El controlador que se creo solo para algo superpuesto en una escena sin pausa (el menu) y el que habia antes.
        static PauseController prestado, anterior;
        // Un anfitrion destruido (su escena se descargo sin avisar) no cuenta.
        static IAnfitrionDePausa Vivo(ref IAnfitrionDePausa a)
        {
            if (a is UnityEngine.Object o && o == null) a = null;
            return a;
        }
        public static IAnfitrionDePausa Anfitrion => Vivo(ref superpuesto) ?? Vivo(ref registrado);
        public static bool Abierta => PauseController.Activo != null && PauseController.Activo.IsPaused;
        public static string UltimoMotivo { get; internal set; } = "";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { registrado = null; superpuesto = null; prestado = null; anterior = null; UltimoMotivo = ""; }

        public static void Registrar(IAnfitrionDePausa anfitrion)
        {
            if (anfitrion is IAnfitrionSuperpuesto) superpuesto = anfitrion; else registrado = anfitrion;
            if (Application.isPlaying) Asegurar();
        }

        public static void Quitar(IAnfitrionDePausa anfitrion)
        {
            bool eraElDeArriba = ReferenceEquals(superpuesto, anfitrion);
            if (!eraElDeArriba && !ReferenceEquals(registrado, anfitrion)) return;
            // El que se va con la pausa abierta (cambio de escena): el reloj y el sonido no quedan clavados.
            if (Abierta && ReferenceEquals(Anfitrion, anfitrion)) PauseController.Activo.CerrarSinAvisar();
            if (!eraElDeArriba) { registrado = null; return; }
            superpuesto = null;
            if (prestado != null)
            {
                prestado.Retirar(anterior);
                prestado = null; anterior = null;
            }
        }

        // El controlador de la escena si ya hay uno; si no, el prefab comun.
        public static PauseController Asegurar()
        {
            var pc = PauseController.Activo;
            if (pc != null && pc.TienePanelDePausa) return pc;
            var prefab = RecursosCache.Cargar<GameObject>(RutaDelPrefab);
            if (prefab == null) { Debug.LogWarning("[Pausa] falta el prefab " + RutaDelPrefab); return pc; }
            // Hay modos que se manejan solo con teclado (catastrofes): sin EventSystem los botones de la pausa no reciben clics.
            if (UnityEngine.EventSystems.EventSystem.current == null)
                new GameObject("EventSystem", typeof(UnityEngine.EventSystems.EventSystem), typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule));
            var go = UnityEngine.Object.Instantiate(prefab);
            go.name = "PauseController";
            var nuevo = go.GetComponent<PauseController>();
            if (superpuesto != null) { prestado = nuevo; anterior = pc; }
            return nuevo;
        }

        public static bool Abrir(string motivo)
        {
            var pc = Application.isPlaying ? Asegurar() : PauseController.Activo;
            if (pc == null) return false;
            pc.Abrir(motivo);
            return pc.IsPaused;
        }

        public static void Cerrar()
        {
            var pc = PauseController.Activo;
            if (pc != null && pc.IsPaused) pc.OnContinueClicked();
        }

        public static void Poner(bool abierta, string motivo = PorBoton)
        {
            if (abierta) Abrir(motivo); else Cerrar();
        }
    }
}
