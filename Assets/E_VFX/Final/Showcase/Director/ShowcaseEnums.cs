// VFXFinal · WP-18 · contrato v1
namespace DaVinci.VFXFinal.Showcase
{
    /// <summary>Modo del showcase (plan, 8.3): Ver todos o Uno por uno.</summary>
    public enum ShowcaseMode
    {
        /// <summary>Ver todos: todas las estaciones en loop; las lejanas o fuera de cuadro, reducidas.</summary>
        All = 0,

        /// <summary>Uno por uno: sólo corre la estación enfocada; las demás duermen en su estado de reinicio.</summary>
        Single = 1,
    }

    /// <summary>Comandos del showcase. Los publica <see cref="ShowcaseInput"/> (teclado) o un test, directo al sink.</summary>
    public enum ShowcaseCommand
    {
        ToggleMode,
        Next,
        Previous,

        /// <summary>Argumento: índice de fila (0 = SH-OP ... 6 = EX). La tecla 1 manda 0.</summary>
        GotoRow,
        PauseResume,
        RestartLoop,
        Interact,
        Tour,
        FreeCamera,
        ToggleFichas,
        Help,
    }

    /// <summary>Cuánto trabaja una estación (lo decide <see cref="StationActivityPolicy"/>).</summary>
    public enum StationActivity
    {
        /// <summary>Corre cada cuadro.</summary>
        Active = 0,

        /// <summary>Corre cada N cuadros con el delta acumulado (el loop dura lo mismo; se dibuja con menos frecuencia).</summary>
        Reduced = 1,

        /// <summary>No corre: el ámbito está recién construido (vistas en su estado de reinicio) y el escenario sin empezar.</summary>
        Dormant = 2,
    }

    /// <summary>Modo de la cámara principal.</summary>
    public enum CameraRigMode
    {
        /// <summary>Viaja suave al ancla "Camara" de la estación enfocada y se queda ahí.</summary>
        Selector = 0,

        /// <summary>Recorrido automático en serpentina por las anclas de cámara.</summary>
        Tour = 1,

        /// <summary>Cámara libre (WASD + mouse con el botón derecho).</summary>
        Free = 2,
    }

    /// <summary>Qué cámaras ve el ámbito de una estación (contrato v1.1, C: política de cámaras).</summary>
    public enum StationCameraPolicy
    {
        /// <summary>Tarima o arena sin post proceso compuesto: [cámara principal] siempre.</summary>
        MainAlways = 0,

        /// <summary>Monitor (PP-01/02/03): [cámara del monitor] siempre; + la principal si está enfocada en Uno por uno.</summary>
        MonitorPlusMainWhenSingleFocused = 1,

        /// <summary>Arena que compone post procesos (EC-01, EC-02): [cámara principal] sólo si está enfocada; si no, [].</summary>
        MainOnlyWhenFocused = 2,
    }
}
