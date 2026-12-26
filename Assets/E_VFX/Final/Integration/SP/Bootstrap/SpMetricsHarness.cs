// VFXFinal · WP-29 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Settings.Performance;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Bootstrap
{
    /// <summary>
    /// Arnés de medición del ejecutable (anexo F SP, 6.1; ficha de WP-29). Un jugador nunca lo dispara: sin
    /// <c>-vfxmetrics &lt;tramo&gt;</c> no hace nada (ni crea objetos, ni se suscribe). Con el argumento corre
    /// <see cref="SpMetricsRoute"/> una vez por cuadro desde <c>Application.onBeforeRender</c> (sin <c>Update</c> propio:
    /// regla I-7), escribe la medición y cierra el juego. Corre igual con <c>-vfxoff</c> (la referencia apagada): el puente
    /// no arranca, el arnés sí. Es independiente de <see cref="SpBridgeBootstrap"/> a propósito.
    /// <para>Mismo patrón que <c>-spmetrics</c>, <c>-rafaga</c> y <c>-capturas</c> de StrategicPoint: va en el build normal
    /// (se mide la misma build que se entrega). Para sacarlo, <c>VFXF_SIN_METRICAS</c> en los símbolos del player.</para>
    /// <para>Uso: <c>StrategicPoint.exe -vfxmetrics cuarteles -vfxmetrics-out D:\Temp\vfx\out\perf\build -vfxmetrics-rep 1
    /// [-vfxoff] -screen-width 1920 -screen-height 1080 -screen-fullscreen 0</c>.</para>
    /// </summary>
    public static class SpMetricsHarness
    {
#if !VFXF_SIN_METRICAS
        private static SpMetricsRoute s_route;

        /// <summary>true mientras hay una medición en curso.</summary>
        public static bool IsRunning => s_route != null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Application.isEditor || s_route != null)
            {
                return;   // en el Editor se mide con Bug880a/b (Integration/SP/Editor)
            }

            MetricsArguments args = MetricsArguments.Parse(Environment.GetCommandLineArgs());
            if (!args.Requested)
            {
                return;
            }

            if (args.Error != null)
            {
                Debug.LogError("[VFXMETRICS] argumentos inválidos: " + args.Error);
                return;
            }

            Application.runInBackground = true;
            s_route = new SpMetricsRoute(args);
            Application.onBeforeRender += OnBeforeRender;
            Debug.Log("[VFXMETRICS] medición pedida: " + args.Segment + " (" + args.Mode + "), salida " + s_route.OutputDirectory);
        }

        private static void OnBeforeRender()
        {
            SpMetricsRoute route = s_route;
            if (route == null)
            {
                Application.onBeforeRender -= OnBeforeRender;
                return;
            }

            route.Tick(Time.realtimeSinceStartup, Time.unscaledDeltaTime);
            if (!route.Finished)
            {
                return;
            }

            Application.onBeforeRender -= OnBeforeRender;
            route.Dispose();
            s_route = null;
            Application.Quit();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Application.onBeforeRender -= OnBeforeRender;
            if (s_route != null)
            {
                s_route.Dispose();
            }

            s_route = null;
        }
#else
        /// <summary>Compilado sin el arnés (<c>VFXF_SIN_METRICAS</c>).</summary>
        public static bool IsRunning => false;
#endif
    }
}
