using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace SP.Player
{
    // Teclado y mouse virtuales de la pantalla tactil: el dedo publica las MISMAS ordenes que la tecla y el mouse, asi cada modo las lee
    // sin ramas propias. Se juntan los pedidos del cuadro y Enviar() manda un estado entero: lo que no se pide de nuevo queda suelto.
    public static class EntradaTactilVirtual
    {
        public const string NombreDeTeclado = "TecladoDePantallaTactil", NombreDeMouse = "MouseDePantallaTactil";
        static Keyboard teclado;
        static Mouse raton;
        static Mouse apagado;   // en el celular el navegador inventa un mouse a partir del dedo: se apaga mientras manda la capa
        static readonly HashSet<Key> teclas = new HashSet<Key>(), antes = new HashSet<Key>();
        static bool izq, der, medio, izqAntes, derAntes, medioAntes;
        static Vector2 posicion, delta;
        static float rueda;

        public static Mouse Raton => raton;
        public static Keyboard Teclado => teclado;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reiniciar()
        {
            teclado = null; raton = null; apagado = null;
            teclas.Clear(); antes.Clear(); izq = der = medio = izqAntes = derAntes = medioAntes = false; delta = Vector2.zero; rueda = 0f;
        }

        public static void Asegurar()
        {
            if (teclado == null || !teclado.added) teclado = InputSystem.AddDevice<Keyboard>(NombreDeTeclado);
            if (raton == null || !raton.added) raton = InputSystem.AddDevice<Mouse>(NombreDeMouse);
            if (Application.isMobilePlatform && apagado == null)
                foreach (var d in InputSystem.devices)
                    if (d is Mouse m && m != raton && m.enabled) { apagado = m; InputSystem.DisableDevice(m); break; }
        }

        public static void Tecla(Key k) { if (k != Key.None) teclas.Add(k); }
        public static void Boton(MouseButton b) { if (b == MouseButton.Left) izq = true; else if (b == MouseButton.Right) der = true; else if (b == MouseButton.Middle) medio = true; }
        public static void Puntero(Vector2 p) => posicion = p;
        public static void Girar(Vector2 d) => delta += d;
        public static void Rueda(float pasos) => rueda += pasos;

        // Manda lo juntado en este cuadro. Sin nada que decir (ahora ni antes) no toca los dispositivos.
        public static void Enviar()
        {
            bool hayTeclas = teclas.Count > 0 || antes.Count > 0;
            bool hayMouse = izq || der || medio || izqAntes || derAntes || medioAntes || delta != Vector2.zero || rueda != 0f;
            if (hayTeclas && teclado != null && teclado.added)
            {
                var ks = new KeyboardState();
                foreach (var k in teclas) ks.Set(k, true);
                if (Keyboard.current != teclado) teclado.MakeCurrent();
                InputSystem.QueueStateEvent(teclado, ks);
            }
            if (hayMouse && raton != null && raton.added)
            {
                var ms = new MouseState { position = posicion, delta = delta, scroll = new Vector2(0f, rueda) };
                if (izq) ms = ms.WithButton(MouseButton.Left);
                if (der) ms = ms.WithButton(MouseButton.Right);
                if (medio) ms = ms.WithButton(MouseButton.Middle);
                if (Mouse.current != raton) raton.MakeCurrent();
                InputSystem.QueueStateEvent(raton, ms);
            }
            antes.Clear(); antes.UnionWith(teclas); teclas.Clear();
            izqAntes = izq; derAntes = der; medioAntes = medio; izq = der = medio = false; delta = Vector2.zero; rueda = 0f;
        }

        // Suelta todo (pausa, foco perdido, giro de pantalla, capa apagada).
        public static void Soltar()
        {
            teclas.Clear(); izq = der = medio = false; delta = Vector2.zero; rueda = 0f;
            Enviar();
            if (apagado != null && apagado.added) InputSystem.EnableDevice(apagado);
            apagado = null;
        }
    }
}
