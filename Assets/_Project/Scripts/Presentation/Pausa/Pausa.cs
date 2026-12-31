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
        // Botones propios (REINICIAR, HORIZONTE ESTABLE...): van entre CONTINUAR y CONFIGURACIONES. La pausa sigue abierta salvo
        // que la accion cargue otra escena.
        void AccionesDePausa(List<AccionDePausa> lista);
        // Texto del boton de salida ("VOLVER AL MENU", "ABANDONAR MISION") y que hace una vez confirmado.
        string RotuloDeSalida { get; }
        void Salir();
    }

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

        static IAnfitrionDePausa registrado;
        // Un anfitrion destruido (su escena se descargo sin avisar) no cuenta.
        public static IAnfitrionDePausa Anfitrion
        {
            get
            {
                if (registrado is UnityEngine.Object o && o == null) registrado = null;
                return registrado;
            }
            private set => registrado = value;
        }
        public static bool Abierta => PauseController.Activo != null && PauseController.Activo.IsPaused;
        public static string UltimoMotivo { get; internal set; } = "";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { Anfitrion = null; UltimoMotivo = ""; }

        public static void Registrar(IAnfitrionDePausa anfitrion)
        {
            Anfitrion = anfitrion;
            if (Application.isPlaying) Asegurar();
        }

        public static void Quitar(IAnfitrionDePausa anfitrion)
        {
            if (!ReferenceEquals(registrado, anfitrion)) return;
            // El modo se va con la pausa abierta (cambio de escena): el reloj y el sonido no quedan clavados.
            if (Abierta) PauseController.Activo.CerrarSinAvisar();
            Anfitrion = null;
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
            return go.GetComponent<PauseController>();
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
