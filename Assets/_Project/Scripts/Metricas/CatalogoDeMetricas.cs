using System.Collections.Generic;

namespace SP.Metricas
{
    public enum TipoDeDato { Texto, Entero, Decimal, Booleano }

    public readonly struct ParametroDeMetricas
    {
        public readonly string Nombre;
        public readonly TipoDeDato Tipo;
        public ParametroDeMetricas(string nombre, TipoDeDato tipo) { Nombre = nombre; Tipo = tipo; }
    }

    // La lista completa de eventos y parametros: lo que no esta aca no sale del juego (el panel de Unity descarta lo que no
    // tiene dado de alta, asi que mandar algo fuera de catalogo solo gasta red). Docs/METRICAS.md es este mismo catalogo
    // en limpio y una prueba vigila que coincidan en nombres y tipos. Un nombre de parametro tiene UN solo tipo en todo el
    // catalogo (en Unity los parametros son unicos por entorno). Cambiar un nombre obliga a darlo de alta de nuevo.
    public static class CatalogoDeMetricas
    {
        const TipoDeDato T = TipoDeDato.Texto, E = TipoDeDato.Entero, D = TipoDeDato.Decimal, B = TipoDeDato.Booleano;

        // Contexto de sesion: el controlador lo agrega a todos los eventos.
        public const string VersionJuego = "version_juego", Plataforma = "plataforma", TiempoDeSesion = "t_sesion_s";
        public static readonly ParametroDeMetricas[] Contexto = { P(VersionJuego, T), P(Plataforma, T), P(TiempoDeSesion, E) };

        public const int LargoMaximoDeTexto = 96;

        static readonly Dictionary<string, ParametroDeMetricas[]> eventos = new Dictionary<string, ParametroDeMetricas[]>
        {
            { EventosDeMetricas.SesionInicio, new[] { P("dispositivo", T), P("sistema", T), P("navegador", T), P("ancho_px", E), P("alto_px", E), P("entrada", T), P("memoria_mb", E), P("grafica", T) } },
            { EventosDeMetricas.SesionFin, new[] { P("duracion_s", D), P("partidas", E), P("pantalla", T) } },
            { EventosDeMetricas.ModoElegido, new[] { P("modo", T) } },
            { EventosDeMetricas.MapaElegido, new[] { P("modo", T), P("mapa", T) } },
            { EventosDeMetricas.TutorialRespuesta, new[] { P("respuesta", T) } },
            { EventosDeMetricas.TutorialPaso, new[] { P("tutorial", T), P("paso", E), P("pasos_total", E), P("tiempo_s", D) } },
            { EventosDeMetricas.TutorialFin, new[] { P("tutorial", T), P("completado", B), P("paso", E), P("pasos_total", E), P("duracion_s", D) } },
            { EventosDeMetricas.CargaTiempo, new[] { P("escena", T), P("segundos", D), P("golpes", E) } },
            { EventosDeMetricas.Pausa, new[] { P("motivo", T), P("abierta", B) } },
            { EventosDeMetricas.PantallaVista, new[] { P("pantalla", T) } },
            { EventosDeMetricas.ReporteJugador, new[] { P("reporte", T), P("build_sello", T), P("clase", T), P("area_reporte", T), P("prioridad", T), P("escena", T), P("texto_1", T), P("texto_2", T), P("texto_3", T), P("texto_4", T),
                P("equipo", T), P("ancho_px", E), P("alto_px", E), P("fps_medio", D), P("memoria_uso_mb", E), P("errores", E) } },
            { EventosDeMetricas.PartidaInicio, new[] { P("modo", T), P("mapa", T), P("escena", T), P("desde_menu", B), P("intento", E) } },
            { EventosDeMetricas.PartidaFin, new[] { P("modo", T), P("mapa", T), P("escena", T), P("resultado", T), P("motivo", T), P("duracion_s", D), P("puntaje", E), P("bajas", E), P("muertes", E),
                P("disparos", E), P("aciertos", E), P("punteria_pct", E), P("fps_medio", D), P("pausas", E), P("es_record", B) } },
            { EventosDeMetricas.JugadorMuerte, new[] { P("modo", T), P("mapa", T), P("escena", T), P("causa", T), P("pos_x", D), P("pos_y", D), P("pos_z", D), P("tiempo_s", D), P("muerte_n", E) } },
            { EventosDeMetricas.PartidaAbandono, new[] { P("modo", T), P("mapa", T), P("escena", T), P("como", T), P("punto", T), P("duracion_s", D), P("bajas", E), P("muertes", E),
                P("disparos", E), P("aciertos", E), P("fps_medio", D), P("pausas", E), P("paso", E) } },
        };

        public static IReadOnlyDictionary<string, ParametroDeMetricas[]> Eventos => eventos;

        public static bool Tiene(string evento) => evento != null && eventos.ContainsKey(evento);

        public static bool Buscar(string evento, string parametro, out TipoDeDato tipo)
        {
            tipo = TipoDeDato.Texto;
            if (evento == null || parametro == null || !eventos.TryGetValue(evento, out var ps)) return false;
            for (int i = 0; i < ps.Length; i++) if (ps[i].Nombre == parametro) { tipo = ps[i].Tipo; return true; }
            for (int i = 0; i < Contexto.Length; i++) if (Contexto[i].Nombre == parametro) { tipo = Contexto[i].Tipo; return true; }
            return false;
        }

        // Como se llama cada tipo en el panel de Unity (y en Docs/METRICAS.md).
        public static string NombreEnUnity(TipoDeDato t) => t == TipoDeDato.Texto ? "STRING" : t == TipoDeDato.Entero ? "INTEGER" : t == TipoDeDato.Decimal ? "FLOAT" : "BOOLEAN";

        static ParametroDeMetricas P(string n, TipoDeDato t) => new ParametroDeMetricas(n, t);
    }
}
