using System;
using UnityEngine;

namespace SP.Metricas
{
    // Bus de eventos de metricas. El juego PUBLICA aca y no conoce a ningun proveedor (Unity Analytics, registro local,
    // otra nube): un controlador escucha Publicado, arma el evento y se lo pasa al proxy. Publicar nunca rompe el juego.
    // Solo para hechos sueltos (elegir modo, terminar partida, pausar); lo que pasa muchas veces por segundo (disparos,
    // aciertos) se cuenta aparte y viaja sumado en el evento de fin de partida.
    public static class MetricasBus
    {
        public delegate void Oyente(string evento, (string clave, object valor)[] datos);

        public static event Oyente Publicado;

        public static void Publicar(string evento, params (string clave, object valor)[] datos)
        {
            var oyentes = Publicado;
            if (oyentes == null || string.IsNullOrEmpty(evento)) return;
            try { oyentes(evento, datos ?? Array.Empty<(string, object)>()); }
            catch (Exception e) { Debug.LogWarning("[Metricas] un oyente fallo con " + evento + ": " + e.Message); }
        }
    }

    // Nombres de evento compartidos (los que publican los menus, la carga y la pausa). El resto los define el controlador
    // de metricas; la lista completa con sus parametros vive en Docs/METRICAS.md.
    public static class EventosDeMetricas
    {
        public const string ModoElegido = "modo_elegido";            // modo
        public const string MapaElegido = "mapa_elegido";            // modo, mapa
        public const string TutorialRespuesta = "tutorial_respuesta"; // respuesta: si | no | atras
        public const string CargaTiempo = "carga_tiempo";            // escena, segundos, golpes (punios + patadas del minijuego)
        public const string Pausa = "pausa";                         // motivo: tecla | puntero | boton | foco ; abierta: true/false
        public const string PantallaVista = "pantalla_vista";        // pantalla (para saber donde abandonan)

        public const string ReporteJugador = "reporte_jugador";      // lo que se manda con la tecla U

        // Los que arma el propio sistema de metricas (SP.Metricas.Partida y ControladorDeMetricas).
        public const string SesionInicio = "sesion_inicio";
        public const string SesionFin = "sesion_fin";
        public const string PartidaInicio = "partida_inicio";
        public const string PartidaFin = "partida_fin";
        public const string PartidaAbandono = "partida_abandono";
        public const string JugadorMuerte = "jugador_muerte";
        public const string TutorialPaso = "tutorial_paso";          // tutorial, paso, pasos_total, tiempo_s
        public const string TutorialFin = "tutorial_fin";            // tutorial, completado, paso, pasos_total, duracion_s
    }
}
