using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Player;

namespace SP.Tutorial
{
    // Modulo de tutorial. Recorre 35 pasos en orden; cada paso tiene sub-pasos y
    // cada sub-paso una BANDERA booleana (ver TutorialFlags). El cuadro de
    // dialogo (TutorialUI) muestra el mensaje del primer sub-paso pendiente, las
    // teclas que hay que apretar (se iluminan al apretarlas), una pista si el
    // jugador se traba y, al terminar todo, el efecto de victoria.
    //
    // El tutorial NO modifica el juego: solo MIRA lo que el jugador hace (teclas,
    // estado del soldado, ordenes, impactos) y reacciona. La unica ayuda es que
    // mantiene con vida al jugador y al tanque, para que nadie pierda por
    // estar aprendiendo.
    //
    // Esta clase es la fachada: escena, banderas, miembros publicos y ciclo de Unity. La logica esta en clases planas:
    // Estado (modelo), Pasos* (pasos como datos), Control (paso actual), Presentacion, Eventos, Arranque y Variantes.
    public class TutorialManager : MonoBehaviour
    {
        // ---- Escena (se buscan por nombre si no estan asignados) ----
        public GameObject prefabEnemigo;
        public float pausaEntrePasos = 1.7f;

        [Header("Banderas (solo lectura: mira como cambian en Play)")]
        public TutorialFlags Flags = new TutorialFlags();

        public static TutorialManager Instance { get; private set; }

        public int Indice { get; private set; } = -1;
        public int Total => pasos.Count;
        public bool Terminado { get; private set; }
        public bool EnPausa => pausaHasta > Time.time;
        public TutorialUI Ui => ui;
        public float TiempoTotal => Time.time - tInicio;
        public Paso PasoActual => Indice >= 0 && Indice < pasos.Count ? pasos[Indice] : null;
        public IReadOnlyList<float> DuracionPorPaso => duraciones;
        public int Bajas => bajas;

        // ---- Partes (se arman la primera vez que se usan) y accesos al estado compartido ----
        internal readonly TutorialManagerEstado e = new TutorialManagerEstado();
        TutorialManagerControl control;
        TutorialManagerEventos eventos;
        TutorialManagerControl Control => control ?? (control = new TutorialManagerControl(this));
        internal TutorialManagerEventos Eventos => eventos ?? (eventos = new TutorialManagerEventos(this));
        List<Paso> pasos => e.pasos;
        List<float> duraciones => e.duraciones;
        ref TutorialUI ui => ref e.ui;
        ref PlayerInputDriver driver => ref e.driver;
        ref float tInicio => ref e.tInicio;
        ref float pausaHasta => ref e.pausaHasta;
        ref bool pausaActiva => ref e.pausaActiva;
        ref int bajas => ref e.bajas;
        ref int saltandoHasta => ref e.saltandoHasta;
        ref float avisoRetomarHasta => ref e.avisoRetomarHasta;

        // ---------------------------------------------------------------
        public class Sub
        {
            public string Texto;
            public Func<string> TextoVivo;   // si existe, el texto de la casilla se recalcula (contadores)
            public string Mensaje;           // que hacer AHORA si esta pendiente
            public string Pista;             // ayuda si el jugador se traba
            public Func<bool> Leer;
            public Action<bool> Poner;
            public bool Hecha;
            public string TextoActual => TextoVivo != null ? TextoVivo() : Texto;
        }

        public class Paso
        {
            public string Id, Titulo, Teclas;
            public Color Acento = new Color(0.30f, 0.85f, 1f);
            public bool OcultarSubs;
            public Func<string> MensajeVivo;      // si el paso arma el mensaje solo (WASD)
            public Sub[] Subs;
            public Action AlEntrar, Evaluar, AlSalir;
        }

        // ===============================================================
        void Awake() => Instance = this;

        void OnDestroy()
        {
            Health.RegeneracionPermitida = true;
            Demolicion.Segundos = Demolicion.SegundosNormales;
            if (Instance == this) Instance = null;
            Eventos.Desuscribir();
            TutorialBeacon.QuitarTodas();
        }

        void Start()
        {
            driver = PlayerInputDriver.Activo;
            // El canvas del HUD es el padre de la mira del driver.
            var cv = driver != null && driver.AimUiRef != null ? driver.AimUiRef.transform.parent : null;
            if (cv == null) { GameLog.Line("[Tutorial] no hay canvas de HUD: el tutorial no puede arrancar"); enabled = false; return; }
            ui = TutorialUI.Crear(cv);
            new TutorialManagerArranque(this).Preparar();
        }



        // Lo que la corrida automatica (TutorialAutoPlayer) necesita ubicar: los objetos bakeados salen del catalogo y
        // los de practica, creados en marcha, los tiene este componente.
        public GameObject Dummy => e.objDummy != null ? e.objDummy.gameObject : null;
        public GameObject Pared => e.objPared != null ? e.objPared.gameObject : null;
        public GameObject Destruible => e.objDestruible != null ? e.objDestruible.gameObject : null;
        public GameObject ZonaA => e.zonaA != null ? e.zonaA.gameObject : null;
        public GameObject ZonaB => e.zonaB != null ? e.zonaB.gameObject : null;
        public GameObject Meta => e.meta != null ? e.meta.gameObject : null;
        public GameObject EnemigoCuchillo => e.enemigoCuchillo != null ? e.enemigoCuchillo.gameObject : null;
        public GameObject EnemigoGranada => e.enemigoGranada != null ? e.enemigoGranada.gameObject : null;
        public GameObject EnemigoAtaque => e.enemigoAtaque != null ? e.enemigoAtaque.gameObject : null;
        public GameObject CoberturaDePractica(int numero)
        {
            int i = numero - 1;
            var c = i >= 0 && i < e.coberturasPractica.Count ? e.coberturasPractica[i] : null;
            return c != null ? c : null;   // un objeto ya destruido sale como null de verdad (sirve para ??)
        }
        public GameObject MuroDePractica => e.muroPractica != null ? e.muroPractica.gameObject : null;
        public GameObject TorretaDePractica => e.torretaPractica != null ? e.torretaPractica.gameObject : null;

        // ---- Tutorial simple (TutorialManager.Simple.cs) ----
        // A3: radio REAL con el que el radial sube al tanque en el completo (el texto del paso dice "a menos de 7 m"); en el simple el
        // anillo usa driver.RadioDeInteraccion, que es el radio del [E] generico de esta escena.
        public const float RadioDelRadialAlTanque = 7f;
        public const string CartelDelTanqueCompleto = "USÁ [Q] → TANQUE";
        public bool OlaDelCanonLanzada => e.olaCanonLanzada;
        // Para los checks (Bug994e/f/l): la lista de pasos armada y la baliza del tanque.
        public System.Collections.Generic.IReadOnlyList<Paso> Pasos => pasos;
        public bool AnilloDeLaBalizaDelTanqueVisible => e.balizaTanque != null && e.balizaTanque.AnilloVisible;
        public bool HayBalizaDelTanque => e.balizaTanque != null;
        public static float UltimoErrorDeMiraGrados { get; internal set; } = -1f;

        // Para los checks (Bug994e): enemigos vivos de la ola A.
        public int EnemigosVivosDeLaOla()
        {
            int n = 0;
            foreach (var s in e.olaViva) if (s != null && s.Health != null && s.Health.IsAlive && e.idsOlaA.Contains(s.Id)) n++;
            return n;
        }

        // ===============================================================
        // Bug #19 (14/12): "los enemigos tienen demasiada vida". En el tutorial los enemigos nacen con 180 (el prefab del nivel): con el cañon (45 de daño con
        // caida hasta 0,3 en el borde) o el fusil hacian falta varios golpes. Con esta vida un cañonazo cercano los mata y salen despedidos (RagdollDeExplosion).
        public const int VidaDeEnemigoDePractica = 24;
        public static void PonerVidaDePractica(Soldier s)
        {
            if (s == null || s.Health == null) return;
            s.Health.Initialize(s.Id, VidaDeEnemigoDePractica);
        }

        // A01 (punto 8): 40 s quietos tirando tajos al aire. A los 2 s se empuja al enemigo de practica hacia el jugador (desde ahi su
        // IA entra en ataque y se le viene encima, sin disparar), y cuando
        // esta cerca el panel se hace translucido para no taparlo.
        public const float DistanciaDeAtaqueDePractica = 1.6f, DistanciaPanelCompacto = 7f, FraccionDeMarchaDePractica = 0.07f, EsperaAntesDeAcercarse = 2f;

        // Ayuda: nadie pierde por aprender. El tanque y los soldados se curan.
        // R17b: medido en el paso 33 (log de dano): los 4 enemigos de la ola A le pegan al tanque ~350 de dano por segundo (fusil 25/0,4 s, ametra 13/0,075 s,
        // subfusil 4/0,06 s, 35/0,7 s): el tanque (260) cae en 0,75 s y un soldado (180) en 0,9 s, y el tutorial completo se perdia en el paso 33.
        // Mientras dura una ola, lo que recibe el tanque y la escuadra se reduce; en el resto de los pasos vuelve a x1.
        public const float FactorDeDanoEnLasOlas = 0.1f;

        // ===============================================================
        // Maquina de pasos
        // ===============================================================
        internal void EmpezarPaso(int i)
        {
            Indice = i;
            SP.Metricas.TutorialMedido.Paso(IdDeMetricas, i, pasos.Count);   // fase 3: un evento por paso alcanzado
            Control.Empezar(i);
        }

        void Update() => Control.Actualizar();

        // Da el paso por cumplido (lo usan [F8], el retomado y las pruebas).
        public void SaltarPaso()
        {
            if (Indice < 0 || Indice >= pasos.Count || pausaActiva) return;
            foreach (var s in pasos[Indice].Subs) s.Poner?.Invoke(true);
            TutorialLog.Escribir("[SALTO]", $"Paso {Indice + 1} marcado como cumplido a mano");
        }

        // ---------------------------------------------------------------
        // Ayudas: saltar un paso (94), retomar donde se dejo (98), flecha si te trabas (97), aliados cerca (99)
        // ---------------------------------------------------------------
        // R17 2.13: tutorial simple (11 pasos) por defecto; el completo (37) se pide desde el menu. Es settable para que los checks fuercen uno u otro.
        public static bool ModoSimple = true;
        public const string ClaveProgresoCompleto = "sp_tutorial_paso";
        // R19 (punto 3): simple v2 de 8 pasos (un gesto cada uno, sin radial obligatorio, final con el canon). La clave del progreso cambia
        // porque se guarda por INDICE: con la lista nueva el indice viejo retomaria en un paso equivocado.
        public const string ClaveProgresoSimple = "sp_tutorial_paso_simple2";
        public const string ClaveProgresoSimpleVieja = "sp_tutorial_paso_simple";
        // 2026-12-14: +2 pasos pedidos por el usuario (cuchillo y revivir a un companero) -> 10.
        public const int PasosSimples = 10;
        public static readonly HashSet<string> IdsSimples = new HashSet<string>
        {
            "camara", "wasd", "disparar", "cambiar", "cuchillo", "rts", "reanimar", "entrar_tanque", "canon_simple", "victoria"
        };
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ReiniciarModo() { ModoSimple = true; }
        public static string ClaveProgreso => ModoSimple ? ClaveProgresoSimple : ClaveProgresoCompleto;
        public const float SegundosParaAyuda = 16f;           // completo (Fase19 lo exige en 16)
        public const float SegundosParaAyudaSimple = 8f;      // R19: simple
        public static float SegundosDeAyudaActual => ModoSimple ? SegundosParaAyudaSimple : SegundosParaAyuda;
        public static int PasoGuardado => PlayerPrefs.GetInt(ClaveProgreso, 0);
        public static void BorrarProgreso() { PlayerPrefs.DeleteKey(ClaveProgreso); PlayerPrefs.Save(); }
        public bool Retomando => saltandoHasta > Indice;

        internal void TickAyudas()
        {
            var kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.f8Key.wasPressedThisFrame) SaltarPasoDelJugador();
                if (kb.f7Key.wasPressedThisFrame) Retomar();
            }
            if (saltandoHasta >= 0)
            {
                if (Indice >= saltandoHasta) { saltandoHasta = -1; RegruparAliados(); }
                else if (!pausaActiva) SaltarPaso();
            }
        }

        public void SaltarPasoDelJugador()
        {
            if (Indice < 0 || Indice >= pasos.Count - 1 || pausaActiva || Terminado) return;
            TutorialLog.Escribir("[SALTO]", $"El jugador salto el paso {Indice + 1} con [F8]");
            SaltarPaso();
            RegruparAliados();
        }

        // Solo desde el primer paso y mientras dura el aviso: avanza dando cada paso por hecho hasta el guardado.
        public bool Retomar()
        {
            int meta = PasoGuardado;
            if (Indice != 0 || Time.time > avisoRetomarHasta || meta <= 0 || meta >= pasos.Count - 1) return false;
            saltandoHasta = meta;
            TutorialLog.Escribir("[RETOMAR]", $"Retomando en el paso {meta + 1}");
            return true;
        }

        // Si te saltaste pasos los aliados pueden haber quedado lejos: se los trae a tu lado (menos los que estan en un vehiculo).
        public void RegruparAliados(float distanciaMaxima = 14f) => Control.Regrupar(distanciaMaxima);

        // "El objetivo esta a tu DERECHA >> · 12 m": dice hacia donde girar, sin depender de que este en pantalla.
        public static string DireccionHacia(Vector3 desde, float yawGrados, Vector3 objetivo)
        {
            var d = objetivo - desde; d.y = 0f;
            float dist = d.magnitude;
            var f = Quaternion.Euler(0f, yawGrados, 0f) * Vector3.forward;
            float ang = Vector3.SignedAngle(f, d, Vector3.up);
            string lado = Mathf.Abs(ang) < 15f ? "justo ENFRENTE ^"
                        : Mathf.Abs(ang) > 135f ? "a tu ESPALDA (girá) vv"
                        : ang > 0f ? "a tu DERECHA >>" : "a tu IZQUIERDA <<";
            return $"OBJETIVO {lado} · {dist:0} m";
        }

        public const string IdDeMetricas = "basico";

        public void Finalizar()
        {
            Terminado = true;
            // Fase 3: el tutorial del menu termina aca. Sin puntaje (no hay record de tutorial).
            SP.Metricas.TutorialMedido.Fin(IdDeMetricas, true, Indice, pasos.Count);
            SP.Metricas.Partida.Terminar(true, 0, "tutorial_completado", bajas, -1, -1, -1, TiempoTotal);
            BorrarProgreso();
            SP.UI.MenuDeOrdenes.PonerPista(-1);
            // R19 (punto 1): el TUTORIAL del menu (simple o completo; id 0 de ProgresoDeNiveles) queda marcado como terminado con su mejor tiempo.
            ProgresoDeNiveles.Completar(ProgresoDeNiveles.IdTutorial, TiempoTotal);
            TutorialLog.Escribir("[FIN]", $"Tutorial finalizado en {TiempoTotal:0.0} s · {bajas} bajas");
        }

        // R19 (punto 1): boton JUGAR NIVEL 1 del panel final (Operacion Cuartel). Mismo destino que la tarjeta NIVEL 1 del menu (ElegirNivel(2)).
        public void IrAlNivel1()
        {
            SP.Core.RelojDeJuego.PedirEscala(1f);
            // Lo que el tutorial cambia de los estaticos se devuelve antes de cargar (OnDestroy tambien lo hace, pero puede llegar tarde).
            Health.RegeneracionPermitida = true;
            Demolicion.Segundos = Demolicion.SegundosNormales;
            TutorialLog.Escribir("[FIN]", "JUGAR NIVEL 1 (Strategic Point, el del bosque): se carga SC_Gameplay");   // #83 (15/12): el boton del tutorial lleva al NIVEL 1, no al 2
            Dificultad.Actual = NivelDificultad.Medio;
            SceneLoader.Cargar("SC_Gameplay");
        }

        public void Reintentar()
        {
            SP.Core.RelojDeJuego.PedirEscala(1f);
            SceneLoader.Cargar(SceneManager.GetActiveScene().name);
        }

        public void VolverAlMenu()
        {
            SP.Core.RelojDeJuego.PedirEscala(1f);
            SceneLoader.Cargar("SC_MainMenu");
        }
    }
}
