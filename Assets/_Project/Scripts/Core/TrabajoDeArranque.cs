using UnityEngine;

namespace SP.Core
{
    // Lo que un nivel termina de armar despues de cargado, repartido en cuadros (decorado, sonidos y piletas de efectos). Eso trababa la
    // cinematica de apertura. Mientras quede algo, la pantalla de carga no se va y las cinematicas no arrancan; y como esta tapado, se puede
    // gastar mas por cuadro.
    public static class TrabajoDeArranque
    {
        static int pendientes;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { pendientes = 0; Tapado = false; }

        public static bool Hay => pendientes > 0;
        public static bool Tapado { get; set; }                       // la pantalla de carga esta encima del nivel ya activo
        public static bool Esperar => Tapado && Hay;                  // lo que preguntan las cinematicas antes de empezar
        public static void Empezar() => pendientes++;
        public static void Terminar() => pendientes = Mathf.Max(0, pendientes - 1);
        public static float Presupuesto(float normal) => Tapado ? Mathf.Max(normal, 30f) : normal;   // ms por cuadro
    }
}
