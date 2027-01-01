using System;
using UnityEngine;
using SP.Mensajeria;
using SP.Core;

namespace SP.Metricas
{
    // El unico que escucha el canal de analytics y se lo pasa a MetricasBus (de ahi al controlador y al proxy).
    public static class SuscriptorDeAnalytics
    {
        static readonly IDisposable[] bajas = new IDisposable[6];

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
#if UNITY_EDITOR
        [UnityEditor.InitializeOnLoadMethod]
#endif
        static void Iniciar()
        {
            Estadisticas.Conectar = Conectar;
            Conectar();
        }

        static void Conectar()
        {
            for (int i = 0; i < bajas.Length; i++) bajas[i]?.Dispose();
            var bus = EventBus.Instance;
            bajas[0] = bus.Subscribe<PausaCambiada>(Pausa);
            bajas[1] = bus.Subscribe<CargaTerminada>(Carga);
            bajas[2] = bus.Subscribe<PantallaAbierta>(Pantalla);
            bajas[3] = bus.Subscribe<ModoEscogido>(Modo);
            bajas[4] = bus.Subscribe<MapaEscogido>(Mapa);
            bajas[5] = bus.Subscribe<TutorialRespondido>(Tutorial);
        }

        static void Pausa(PausaCambiada e)
        {
            Estadisticas.Atendido();
            MetricasBus.Publicar(EventosDeMetricas.Pausa, ("motivo", e.Motivo), ("abierta", e.Abierta));
        }

        static void Carga(CargaTerminada e)
        {
            Estadisticas.Atendido();
            MetricasBus.Publicar(EventosDeMetricas.CargaTiempo, ("escena", e.Escena), ("segundos", e.Segundos), ("golpes", e.Golpes));
        }

        static void Pantalla(PantallaAbierta e)
        {
            Estadisticas.Atendido();
            MetricasBus.Publicar(EventosDeMetricas.PantallaVista, ("pantalla", e.Pantalla));
        }

        static void Modo(ModoEscogido e)
        {
            Estadisticas.Atendido();
            MetricasBus.Publicar(EventosDeMetricas.ModoElegido, ("modo", e.Modo));
        }

        static void Mapa(MapaEscogido e)
        {
            Estadisticas.Atendido();
            MetricasBus.Publicar(EventosDeMetricas.MapaElegido, ("modo", e.Modo), ("mapa", e.Mapa));
        }

        static void Tutorial(TutorialRespondido e)
        {
            Estadisticas.Atendido();
            MetricasBus.Publicar(EventosDeMetricas.TutorialRespuesta, ("respuesta", e.Respuesta));
        }
    }
}
