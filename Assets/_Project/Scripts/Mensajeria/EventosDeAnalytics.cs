using System;
using SP.Core;

// Catalogo del canal de ANALYTICS: los hechos que el juego quiere medir. Lo escucha un solo suscriptor
// (SP.Metricas.SuscriptorDeAnalytics), que les pone el nombre y los datos de siempre.
namespace SP.Mensajeria
{
    public readonly struct PausaCambiada
    {
        public readonly string Motivo; public readonly bool Abierta;
        public PausaCambiada(string motivo, bool abierta) { Motivo = motivo; Abierta = abierta; }
    }

    public readonly struct CargaTerminada
    {
        public readonly string Escena; public readonly float Segundos; public readonly int Golpes;
        public CargaTerminada(string escena, float segundos, int golpes) { Escena = escena; Segundos = segundos; Golpes = golpes; }
    }

    public readonly struct PantallaAbierta
    {
        public readonly string Pantalla;
        public PantallaAbierta(string pantalla) { Pantalla = pantalla; }
    }

    public readonly struct ModoEscogido
    {
        public readonly string Modo;
        public ModoEscogido(string modo) { Modo = modo; }
    }

    public readonly struct MapaEscogido
    {
        public readonly string Modo, Mapa;
        public MapaEscogido(string modo, string mapa) { Modo = modo; Mapa = mapa; }
    }

    public readonly struct TutorialRespondido
    {
        public readonly string Respuesta;
        public TutorialRespondido(string respuesta) { Respuesta = respuesta; }
    }

    public static class Estadisticas
    {
        public static Action Conectar;
        static bool atendido;
        public static void Atendido() => atendido = true;

        static void Anotar<T>(in T hecho) where T : struct
        {
            atendido = false;
            EventBus.Instance.Publish(hecho);
            if (!atendido && Conectar != null) { Conectar(); EventBus.Instance.Publish(hecho); }
        }

        public static void Pausa(string motivo, bool abierta) => Anotar(new PausaCambiada(motivo, abierta));
        public static void CargaTiempo(string escena, float segundos, int golpes) => Anotar(new CargaTerminada(escena, segundos, golpes));
        public static void PantallaVista(string pantalla) => Anotar(new PantallaAbierta(pantalla));
        public static void ModoElegido(string modo) => Anotar(new ModoEscogido(modo));
        public static void MapaElegido(string modo, string mapa) => Anotar(new MapaEscogido(modo, mapa));
        public static void TutorialRespuesta(string respuesta) => Anotar(new TutorialRespondido(respuesta));
    }
}
