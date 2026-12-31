using UnityEngine;
using UnityEngine.InputSystem;

namespace SP.Player
{
    // El movimiento del mouse que gira la camara, sin los saltos falsos de cuando se captura el puntero.
    // En el navegador, el cuadro en que el puntero queda capturado puede llegar con un movimiento igual a toda la posicion del cursor
    // (medido en Chromium: -926,+302 px de un golpe con el cursor en 926,302): la camara arrancaba la partida mirando al cielo y
    // girada. Dos defensas:
    //  - los primeros cuadros despues de capturar no giran (en todas las plataformas: ahi nadie esta apuntando todavia);
    //  - solo en el navegador, un cuadro con un movimiento mas rapido que el de una mano se descarta entero.
    public static class MiraDelMouse
    {
        public const int CuadrosDeGracia = 3;
        // 12000 px por segundo es mas que el giro mas brusco de una persona; el piso cubre los cuadros cortos.
        public const float PixelesPorSegundoCreibles = 12000f, PisoDeSalto = 300f;

        static int cuadroVisto = -1, cuadroDeCaptura = int.MinValue / 2;
        static bool capturado;

        static bool EsNavegador =>
#if UNITY_WEBGL && !UNITY_EDITOR
            true;
#else
            false;
#endif

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reiniciar() { cuadroVisto = -1; cuadroDeCaptura = int.MinValue / 2; capturado = false; }

        public static Vector2 Delta(Mouse m) =>
            m == null ? Vector2.zero : Filtrar(m.delta.ReadValue(), Cursor.lockState == CursorLockMode.Locked, Time.frameCount, Time.unscaledDeltaTime, EsNavegador);

        // La regla, sin leer nada del motor (para probarla): que pasa de `d` segun el estado del puntero en ese cuadro.
        public static Vector2 Filtrar(Vector2 d, bool capturadoAhora, int cuadro, float dt, bool navegador)
        {
            if (cuadro != cuadroVisto)
            {
                if (capturadoAhora && !capturado) cuadroDeCaptura = cuadro;
                capturado = capturadoAhora;
                cuadroVisto = cuadro;
            }
            if (!capturadoAhora) return d;   // sin captura (arrastres, orbitas) el movimiento es el del cursor: no hay salto que filtrar
            if (cuadro - cuadroDeCaptura < CuadrosDeGracia) return Vector2.zero;
            if (navegador && d.magnitude > Mathf.Max(PisoDeSalto, PixelesPorSegundoCreibles * dt)) return Vector2.zero;
            return d;
        }
    }
}
