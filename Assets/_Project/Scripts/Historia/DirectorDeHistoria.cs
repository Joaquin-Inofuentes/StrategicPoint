using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using SP.Core;
using SP.Niveles;
using SP.Operacion;
using SP.Player;
using SP.Presentation;

namespace SP.Historia
{
    // Une la historia con el juego sin tocar los niveles: escena "antes" al cargar una mision, "despues" al ganarla (sobre la pantalla de
    // victoria, o al salir de ella), radio durante la mision y el boton DIARIO en el menu. No existe en pruebas, grabaciones ni pilotos.
    public sealed class DirectorDeHistoria : MonoBehaviour
    {
        public const float SegundosDeResultado = 5f;

        public static DirectorDeHistoria Instancia { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Crear()
        {
            Instancia = null;
            SceneLoader.Interceptor = null;
            if (ProgresoDeHistoria.EsAutomatico(System.Environment.GetCommandLineArgs(), Application.isBatchMode)) return;
            var go = new GameObject("DirectorDeHistoria");
            DontDestroyOnLoad(go);
            Instancia = go.AddComponent<DirectorDeHistoria>();
            SceneLoader.Interceptor = Instancia.Interceptar;
        }

        // Que escenas tocan antes de cargar 'destino': la de cierre del nivel ganado que aun no se vio y la de entrada del que empieza.
        public static List<(CapituloDeCampana capitulo, Momento momento)> Pendientes(CapituloDeCampana ganado, string actual, string destino, bool cargaPartida)
        {
            var lista = new List<(CapituloDeCampana, Momento)>();
            if (ganado != null && !ProgresoDeHistoria.Visto(ganado, Momento.Despues)) lista.Add((ganado, Momento.Despues));
            var proximo = GuionDeCampana.DeEscena(destino);
            // Reintentar (misma escena) y CONTINUAR una partida guardada no repiten la entrada.
            if (proximo != null && destino != actual && !cargaPartida && !ProgresoDeHistoria.Visto(proximo, Momento.Antes)) lista.Add((proximo, Momento.Antes));
            return lista;
        }

        CapituloDeCampana capitulo, ganado;
        RadioDeCampo radio;
        DirectorDeNivelBase nivel;
        float relojVictoria, relojMision;
        bool[] dichos;
        bool cargando, menuPendiente;
        string escena = "";

        bool Interceptar(string destino)
        {
            if (cargando) return true;
            var lista = Pendientes(ganado, SceneManager.GetActiveScene().name, destino, PartidaGuardada.PendienteDeRestaurar != null);
            ganado = null;
            if (lista.Count == 0) return false;
            cargando = true;
            if (radio != null) radio.Callar();
            Reproducir(lista, 0, () => { cargando = false; RelojDeJuego.PedirEscala(1f); SceneLoader.CargarDirecto(destino); });
            return true;
        }

        static void Reproducir(List<(CapituloDeCampana capitulo, Momento momento)> lista, int i, System.Action fin)
        {
            if (i >= lista.Count) { fin(); return; }
            ProgresoDeHistoria.MarcarVisto(lista[i].capitulo, lista[i].momento);
            EscenaDeHistoria.Abrir(lista[i].capitulo, lista[i].momento, () => Reproducir(lista, i + 1, fin));
        }

        void AlEntrarEnEscena(string nombre)
        {
            escena = nombre;
            capitulo = GuionDeCampana.DeEscena(nombre);
            ganado = null; nivel = null;
            relojVictoria = relojMision = 0f;
            dichos = capitulo != null ? new bool[capitulo.Radio.Length] : null;
            if (radio != null) radio.Callar();
            menuPendiente = nombre == "SC_MainMenu";
        }

        void Update()
        {
            string activa = SceneManager.GetActiveScene().name;
            if (activa != escena) AlEntrarEnEscena(activa);
            if (menuPendiente)
            {
                var menu = MainMenuController.Activo;
                if (menu != null && menu.transform.parent != null) { DiarioDeHistoria.PonerBoton(menu.transform.parent); menuPendiente = false; }
            }
            if (capitulo == null) return;

            var resultado = GameOutcomeController.Activo;
            bool gano = resultado != null && resultado.VictoriaEnPantalla
                || capitulo.Numero == 0 && SP.Tutorial.TutorialManager.Instance != null && SP.Tutorial.TutorialManager.Instance.Terminado;
            if (gano)
            {
                if (ganado == null && relojVictoria == 0f) { ganado = capitulo; if (radio != null) radio.Callar(); }
                relojVictoria += Time.unscaledDeltaTime;
                if (ganado != null && relojVictoria >= SegundosDeResultado && EscenaDeHistoria.Activa == null)
                {
                    if (!ProgresoDeHistoria.Visto(ganado, Momento.Despues))
                    {
                        ProgresoDeHistoria.MarcarVisto(ganado, Momento.Despues);
                        EscenaDeHistoria.Abrir(ganado, Momento.Despues);
                    }
                    ganado = null;
                }
                return;
            }
            TickDeRadio();
        }

        void TickDeRadio()
        {
            if (!ProgresoDeHistoria.RadioActiva || EscenaDeHistoria.Activa != null || Time.timeScale <= 0f) return;
            if (resultadoEnPantalla) return;
            var drv = PlayerInputDriver.Activo;
            if (drv == null || !drv.enabled || CinematicaDeOperacion.IntroActiva) return;
            if (radio == null) { radio = RadioDeCampo.Crear(); DontDestroyOnLoad(radio.gameObject); }
            radio.Colocar(capitulo.Numero == 0);
            if (nivel == null) nivel = GuiaDeNivel.Actual as DirectorDeNivelBase;   // se registra solo al activarse
            relojMision += Time.deltaTime;
            for (int i = 0; i < dichos.Length; i++)
            {
                if (dichos[i] || !Toca(capitulo.Radio[i], relojMision, nivel != null ? nivel.FaseCruda : -1)) continue;
                dichos[i] = true;
                radio.Decir(capitulo.Radio[i].Linea);
            }
            radio.Tick(Time.unscaledDeltaTime);
        }

        bool resultadoEnPantalla => GameOutcomeController.Activo != null && GameOutcomeController.Activo.IsShowing;

        void LateUpdate()
        {
            // La tarjeta de radio no queda colgada sobre la derrota ni la victoria.
            if (radio != null && radio.Ocupada && (resultadoEnPantalla || capitulo == null)) radio.Callar();
        }

        // Los avisos atados a una fase del nivel esperan a esa fase (y unos segundos, para no pisar el briefing); el resto va por tiempo.
        public static bool Toca(Aviso a, float segundos, int fase) => a.Fase >= 0 ? fase >= a.Fase && segundos > 8f : segundos >= a.Segundos;
    }
}
