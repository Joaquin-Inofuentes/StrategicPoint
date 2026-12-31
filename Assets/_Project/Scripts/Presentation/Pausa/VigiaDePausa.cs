using System;
using UnityEngine;

namespace SP.Presentation
{
    // Cuando hay que pausar SIN que nadie apriete la tecla. En el navegador Esc suelta el puntero y la pagina no recibe la tecla:
    // la senal es que la captura del mouse se pierde mientras el juego la queria. Lo mismo si la pestana o la ventana pierden el foco.
    // Solo vale con una persona jugando: los recorridos automaticos (tutoriales, tipos, campana, pilotos) corren sin foco de
    // ventana y sin puntero capturado, y ahi esto no se dispara nunca.
    public static class VigiaDePausa
    {
        // Para apagarlo desde afuera (capturas automaticas del build web, pruebas).
        public static bool Apagado;
        // Pruebas: se hace pasar por una persona, y dicen si el puntero esta capturado en vez de preguntarle al motor.
        public static bool? JugadorRealDePrueba;
        public static Func<bool> CapturadoDePrueba;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { Apagado = false; JugadorRealDePrueba = null; CapturadoDePrueba = null; AlPedirCaptura = null; iniciado = false; }

        // Navegador: siempre hay una persona. Ejecutable: solo si se abrio sin argumentos (los pilotos y las pruebas pasan los
        // suyos: -bot, -video, -zombiauto...). Editor y modo por lotes: nunca.
        public static bool JugadorReal
        {
            get
            {
                if (Apagado) return false;
                if (JugadorRealDePrueba.HasValue) return JugadorRealDePrueba.Value;
#if UNITY_WEBGL && !UNITY_EDITOR
                // Las capturas automaticas del build web pueden pedir que no se pause sola: ...?pausaauto=0 en la direccion.
                return !(Application.absoluteURL ?? "").Contains("pausaauto=0");
#else
                if (Application.isEditor || Application.isBatchMode) return false;
                return Environment.GetCommandLineArgs().Length <= 1;
#endif
            }
        }

        // La captura REAL del puntero. En el navegador se le pregunta a la pagina (Cursor.lockState es lo que el juego pidio,
        // no siempre lo que el navegador concedio).
        public static bool Capturado
        {
            get
            {
                if (CapturadoDePrueba != null) return CapturadoDePrueba();
#if UNITY_WEBGL && !UNITY_EDITOR
                Iniciar();
                return SP_PunteroCapturado() != 0;
#else
                return Cursor.lockState == CursorLockMode.Locked;
#endif
            }
        }

        // La pestana a la vista (false = oculta o minimizada). Fuera del navegador siempre true: ahi avisa OnApplicationFocus.
        public static bool PaginaVisible
        {
            get
            {
#if UNITY_WEBGL && !UNITY_EDITOR
                Iniciar();
                return SP_PaginaVisible() != 0;
#else
                return true;
#endif
            }
        }

        // Pruebas: se entera de cada pedido de captura (en el Editor por lotes no hay ventana y Cursor.lockState no se sostiene).
        public static Action<bool> AlPedirCaptura;

        // La pausa suelta el puntero al abrirse y lo vuelve a pedir al cerrarse (en el navegador el clic en CONTINUAR sirve de gesto).
        public static void PedirCaptura(bool capturar)
        {
            Cursor.lockState = capturar ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !capturar;
            AlPedirCaptura?.Invoke(capturar);
        }

        // La regla, sin leer nada del motor: se perdio el puntero y no lo solto el juego.
        //  - capturadoAntes / capturadoAhora: la captura real al final del cuadro anterior y ahora;
        //  - juegoLoQuiere: el juego sigue en un estado que juega con el puntero capturado (no abrio un menu, no termino la
        //    partida, no murio, no paso a la vista tactica). Si lo solto a proposito, esto ya es false en el mismo cuadro.
        public static bool PerdioElPuntero(bool capturadoAntes, bool capturadoAhora, bool juegoLoQuiere, bool pausaAbierta, bool jugadorReal)
            => jugadorReal && !pausaAbierta && capturadoAntes && !capturadoAhora && juegoLoQuiere;

        // Perder el foco pausa solo si antes lo hubo (una ventana que nunca tuvo foco no lo "pierde") y hay una persona.
        public static bool PerdioElFoco(bool tuvoFoco, bool tieneFoco, bool pausaAbierta, bool jugadorReal)
            => jugadorReal && !pausaAbierta && tuvoFoco && !tieneFoco;

        static bool iniciado;
#if UNITY_WEBGL && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern void SP_PunteroIniciar();
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern int SP_PunteroCapturado();
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern int SP_PaginaVisible();
        static void Iniciar() { if (iniciado) return; iniciado = true; SP_PunteroIniciar(); }
#endif
    }
}
