using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.Profiling;
using SP.Mensajeria;

namespace SP.Core
{
    // Lo que identifica a un reporte de la tecla U (numero unico y equipo del jugador) y su copia por el bus hacia las estadisticas.
    // La planilla pisa la fila cuando el Bug_id se repite, y en el navegador el equipo siempre se llama igual y la cuenta de bugs
    // arranca de nuevo en cada visita: por eso ahi el numero lleva un sorteo por visita.
    public static class FichaDeReporte
    {
        static string visita;
        static string Visita => visita ??= Guid.NewGuid().ToString("N").Substring(0, 8);

        public static string Id(int n) => Id(n, Application.platform == RuntimePlatform.WebGLPlayer, Application.isEditor);
        public static string Id(int n, bool web, bool editor) => web ? $"WEB-{Visita}-{n:000}" : $"{(editor ? "ED" : "EX")}-{Environment.MachineName}-{n:000}";

        public static int MemoriaEnUsoMb => (int)(Profiler.GetTotalReservedMemoryLong() >> 20);

        public static void Completar(List<KeyValuePair<string, string>> columnas)
        {
            void A(string k, string v) => columnas.Add(new KeyValuePair<string, string>(k, v ?? ""));
            A("Plataforma", Application.platform.ToString());
            A("Equipo", SystemInfo.deviceModel + " · " + SystemInfo.operatingSystem);
            A("Resolucion", Screen.width + "x" + Screen.height);
            A("Memoria_MB", MemoriaEnUsoMb.ToString(CultureInfo.InvariantCulture));
        }

        public static void Publicar(EstadoDeSesion e, List<KeyValuePair<string, string>> columnas)
        {
            string De(string k) { foreach (var c in columnas) if (c.Key == k) return c.Value; return ""; }
            Estadisticas.Reporte(new ReporteDelJugador(De("Bug_id"), De("Build"), De("Clase"), De("Area"), De("Prioridad"), e.escena, e.nota,
                ContextoDeBug.Fps5s, MemoriaEnUsoMb, ContextoDeBug.Errores));
        }
    }
}
