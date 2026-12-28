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
            var args = System.Environment.GetCommandLineArgs();
            if (ProgresoDeHistoria.EsAutomatico(args, Application.isBatchMode)) return;
            forzada = ProgresoDeHistoria.EsForzada(args);
            // Para grabar: cada corrida muestra las escenas aunque esta maquina ya las haya visto.
            if (forzada) ProgresoDeHistoria.OlvidarVistas();
            Encender();
        }

        // Pone el director en marcha (lo usa tambien el recorrido de la campana, que corre sin la deteccion de automaticos).
        public static DirectorDeHistoria Encender()
        {
            if (Instancia != null) return Instancia;
            var go = new GameObject("DirectorDeHistoria");
            DontDestroyOnLoad(go);
            Instancia = go.AddComponent<DirectorDeHistoria>();
            SceneLoader.Interceptor = Instancia.Interceptar;
            return Instancia;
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

        // Reintentar (misma escena) y CONTINUAR una partida guardada retoman el capitulo; lo demas lo empieza de cero.
        public static bool Retoma(string actual, string destino, bool cargaPartida) => cargaPartida || destino == actual;

        public RadioDeCampo Radio => radio;

        static bool forzada;
        string escenaARetomar;
        bool derrotaContada;
        CapituloDeCampana capitulo, ganado;
        RadioDeCampo radio;
        DirectorDeNivelBase nivel;
        float relojVictoria, relojMision;
        bool[] dichos;
        bool cargando, menuPendiente;
        string escena = "";
        int carga;
        // Las misiones en vehiculo y las de clima no tienen la escuadra: se miran por su propio componente.
        SP.Secuencias.Secuencia secuencia;
        SP.Ambiente.NivelAmbiente ambiente;

        bool Interceptar(string destino)
        {
            // Si la escena se destruyo sin terminar (carga directa por fuera), no queda trabado el cambio de escena.
            if (cargando && EscenaDeHistoria.Activa != null) return true;
            cargando = false;
            string actual = SceneManager.GetActiveScene().name;
            bool carga = PartidaGuardada.PendienteDeRestaurar != null;
            escenaARetomar = Retoma(actual, destino, carga) ? destino : null;
            var lista = Pendientes(ganado, actual, destino, carga);
            ganado = null;
            if (lista.Count == 0) return false;
            cargando = true;
            if (radio != null) radio.Callar();
            Reproducir(lista, 0, () => { cargando = false; RelojDeJuego.PedirEscala(1f); SceneLoader.CargarDirecto(destino); });
            return true;
        }

        // Cada escena se marca como vista al TERMINAR (mirada o saltada): si se cierra el juego a la mitad, vuelve a salir.
        public static void Reproducir(List<(CapituloDeCampana capitulo, Momento momento)> lista, int i, System.Action fin)
        {
            if (i >= lista.Count) { fin?.Invoke(); return; }
            var (c, m) = lista[i];
            EscenaDeHistoria.Abrir(c, m, () =>
            {
                ProgresoDeHistoria.MarcarVisto(c, m);
                // Tras el cierre del cruce va la escena del final que salio, y despues lo que seguia.
                if (c.Id == "dominio" && m == Momento.Despues) EscenaDeHistoria.Abrir(GuionDeCampana.EscenaFinal(RegistroDeCampana.Final), Momento.Despues, () => Reproducir(lista, i + 1, fin));
                else Reproducir(lista, i + 1, fin);
            });
        }

        void AlEntrarEnEscena(Scene s)
        {
            string nombre = s.name;
            // La misma escena cargada otra vez sin pasar por SC_Loading (la [R] de los niveles de clima) es un reintento.
            if (nombre == escena) escenaARetomar = nombre;
            carga = s.handle.GetHashCode();
            secuencia = null; ambiente = null;
            foreach (var raiz in s.GetRootGameObjects())
            {
                if (secuencia == null) secuencia = raiz.GetComponentInChildren<SP.Secuencias.Secuencia>(true);
                if (ambiente == null) ambiente = raiz.GetComponentInChildren<SP.Ambiente.NivelAmbiente>(true);
            }
            escena = nombre;
            capitulo = GuionDeCampana.DeEscena(nombre);
            ganado = null; nivel = null;
            relojVictoria = relojMision = 0f;
            dichos = capitulo != null ? new bool[capitulo.Radio.Length] : null;
            derrotaContada = false;
            if (capitulo != null)
            {
                RegistroDeCampana.Entrar(capitulo, escenaARetomar == nombre);
                escenaARetomar = null;
                for (int i = 0; i < dichos.Length; i++) dichos[i] = RegistroDeCampana.RadioDicha(capitulo, i);
            }
            if (radio != null) radio.Callar();
            menuPendiente = nombre == "SC_MainMenu";
            // Con -conhistoria el piloto puede entrar al nivel sin pasar por el cargador: la entrada sale igual.
            if (forzada && capitulo != null && EscenaDeHistoria.Activa == null && !ProgresoDeHistoria.Visto(capitulo, Momento.Antes))
                Reproducir(new List<(CapituloDeCampana, Momento)> { (capitulo, Momento.Antes) }, 0, null);
        }

        void Update()
        {
            var activa = SceneManager.GetActiveScene();
            if (activa.name != escena || activa.handle.GetHashCode() != carga) AlEntrarEnEscena(activa);
            if (menuPendiente)
            {
                var menu = MainMenuController.Activo;
                if (menu != null && menu.transform.parent != null) { DiarioDeHistoria.PonerBoton(menu.transform.parent); menuPendiente = false; }
            }
            if (capitulo == null) return;

            var resultado = GameOutcomeController.Activo;
            bool gano = resultado != null && resultado.VictoriaEnPantalla
                || secuencia != null && secuencia.Fase == SP.Secuencias.FaseDeSecuencia.Completada
                || ambiente != null && ambiente.Estado == SP.Ambiente.EstadoAmbiente.Ganado
                || capitulo.Numero == 0 && SP.Tutorial.TutorialManager.Instance != null && SP.Tutorial.TutorialManager.Instance.Terminado;
            if (gano)
            {
                if (ganado == null && relojVictoria == 0f)
                {
                    ganado = capitulo;
                    if (radio != null) radio.Callar();
                    RegistroDeCampana.Victoria(capitulo, ActorRegistry.CountDead(SP.Combat.TeamId.Player));
                }
                relojVictoria += UiDeHistoria.Paso;   // con tope: un tiron al ganar no se come el resultado
                if (ganado != null && relojVictoria >= SegundosDeResultado && EscenaDeHistoria.Activa == null)
                {
                    if (!ProgresoDeHistoria.Visto(ganado, Momento.Despues))
                        Reproducir(new List<(CapituloDeCampana, Momento)> { (ganado, Momento.Despues) }, 0, null);
                    ganado = null;
                }
                return;
            }
            bool perdio = resultado != null && resultado.IsShowing
                || secuencia != null && secuencia.Fase == SP.Secuencias.FaseDeSecuencia.Caido
                || ambiente != null && ambiente.Estado == SP.Ambiente.EstadoAmbiente.Perdido;
            if (perdio && !derrotaContada) RegistroDeCampana.Derrota(capitulo);
            derrotaContada = perdio;   // cada caida cuenta una vez
            TickDeRadio();
        }

        void TickDeRadio()
        {
            if (!ProgresoDeHistoria.RadioActiva || EscenaDeHistoria.Activa != null || Time.timeScale <= 0f) return;
            if (resultadoEnPantalla) return;
            if (secuencia != null) { if (secuencia.Fase != SP.Secuencias.FaseDeSecuencia.Jugando || secuencia.Pausado) return; }
            else if (ambiente != null) { if (ambiente.Estado != SP.Ambiente.EstadoAmbiente.Jugando) return; }
            else
            {
                var drv = PlayerInputDriver.Activo;
                if (drv == null || !drv.enabled || CinematicaDeOperacion.IntroActiva) return;
            }
            if (radio == null) { radio = RadioDeCampo.Crear(); DontDestroyOnLoad(radio.gameObject); }
            radio.Colocar(capitulo.Numero == 0);
            if (nivel == null) nivel = GuiaDeNivel.Actual as DirectorDeNivelBase;   // se registra solo al activarse
            relojMision += UiDeHistoria.Paso;   // mismo reloj que el cartel de inicio de nivel: a 2x la radio no lo pisa
            for (int i = 0; i < dichos.Length; i++)
            {
                var a = capitulo.Radio[i];
                int suFase = a.Fase == null || nivel == null ? -1 : nivel.IndiceDeFase(a.Fase);
                if (dichos[i] || !Toca(a, relojMision, nivel != null ? nivel.FaseCruda : -1, suFase)) continue;
                dichos[i] = true;
                RegistroDeCampana.MarcarRadio(capitulo, i);
                radio.Decir(capitulo.Radio[i].Linea);
            }
            radio.Tick(UiDeHistoria.Paso);
        }

        bool resultadoEnPantalla => GameOutcomeController.Activo != null && GameOutcomeController.Activo.IsShowing;

        void LateUpdate()
        {
            // La tarjeta de radio no queda colgada sobre la derrota ni la victoria.
            if (radio != null && radio.Ocupada && (resultadoEnPantalla || capitulo == null)) radio.Callar();
        }

        // Los avisos atados a una fase del nivel esperan a esa fase (y unos segundos, para no pisar el briefing); el resto va por tiempo.
        // 'suFase' es el numero que el nivel le dio a la fase del aviso (-1 si aun no la tiene).
        public static bool Toca(Aviso a, float segundos, int fase, int suFase) =>
            a.Fase != null ? suFase >= 0 && fase >= suFase && segundos > 8f : segundos >= a.Segundos;
    }
}
