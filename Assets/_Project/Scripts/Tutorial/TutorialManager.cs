using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using SP.Actors;
using SP.Ai;
using SP.CameraSystem;
using SP.Combat;
using SP.Core;
using SP.Player;
using SP.Presentation;
using SP.Vehicles;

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
    public partial class TutorialManager : MonoBehaviour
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

        readonly List<Paso> pasos = new List<Paso>();
        readonly List<float> duraciones = new List<float>();
        TutorialUI ui;
        PlayerInputDriver driver;
        float tInicio, tPaso, sinProgreso, pausaHasta;
        bool pausaActiva;
        string pistaMostrada = "";
        int bajas;
        readonly List<IDisposable> suscripciones = new List<IDisposable>();

        // ---- Estado compartido entre pasos ----
        Soldier soldadoInicial;
        readonly List<Soldier> aliados = new List<Soldier>();
        float ultimoYaw, ultimoPitch, acumYaw, acumPitch;
        readonly HashSet<int> ordenadosARts = new HashSet<int>();
        int aliadoSeleccionadoId = -1;
        readonly HashSet<int> idsOlaA = new HashSet<int>(), idsOlaB = new HashSet<int>();
        readonly List<Soldier> olaViva = new List<Soldier>();
        int muertosOlaA, bajasTotales;
        float ultimoCd = 1f;
        const int BajasNecesarias = 3;
        float proximoRelleno;
        Vector3 tanquePosInicio;
        bool olaBLanzada, rtsAjustado;
        float proximoAcoso, proximaCura;
        Transform objDummy, objPared, objDestruible, zonaA, zonaB, meta;
        ObstacleMarker marcaPared, marcaDestruible;
        Soldier dummy;
        TutorialBeacon balizaDummy, balizaPared, balizaDestruible, balizaTanque, balizaZonaA, balizaZonaB, balizaMeta;
        readonly List<TutorialBeacon> balizasAliados = new List<TutorialBeacon>();
        VictoriaTutorial victoria;

        // ===============================================================
        void Awake() => Instance = this;

        void OnDestroy()
        {
            Health.RegeneracionPermitida = true;
            Demolicion.Segundos = Demolicion.SegundosNormales;
            if (Instance == this) Instance = null;
            Desuscribir();
            TutorialBeacon.QuitarTodas();
        }

        void Start()
        {
            driver = PlayerInputDriver.Activo;
            // El canvas del HUD es el padre de la mira del driver.
            var cv = driver != null && driver.AimUiRef != null ? driver.AimUiRef.transform.parent : null;
            if (cv == null) { GameLog.Line("[Tutorial] no hay canvas de HUD: el tutorial no puede arrancar"); enabled = false; return; }
            ui = TutorialUI.Crear(cv);

            Flags.Reiniciar();
            ModoDios.Poner(false);
            SP.UI.MenuDeOrdenes.PonerPista(-1);
            TutorialBeacon.QuitarTodas();
            TutorialLog.Reiniciar();
            tInicio = Time.time;

            var catalogo = CatalogoDelTutorial.Activo;
            if (catalogo == null) GameLog.Line("[AVISO] Falta el CatalogoDelTutorial en la escena: regenerar SC_Tutorial");
            else
            {
                objDummy = TransformDe(catalogo.EnemigoEstatico);
                objPared = TransformDe(catalogo.Pared);
                objDestruible = TransformDe(catalogo.Destruible);
                zonaA = TransformDe(catalogo.ZonaA);
                zonaB = TransformDe(catalogo.ZonaB);
                meta = TransformDe(catalogo.Meta);
            }
            if (objDummy != null)
            {
                dummy = objDummy.GetComponent<Soldier>();
                PonerVidaDePractica(dummy);
                // La postura no se serializa: se pone al empezar. Quieto, sin disparar.
                if (dummy != null && dummy.Brain != null) dummy.Brain.Stance = CombatStance.AltoElFuego;
            }
            if (objPared != null) marcaPared = objPared.GetComponent<ObstacleMarker>();
            if (objDestruible != null) marcaDestruible = objDestruible.GetComponent<ObstacleMarker>();
            soldadoInicial = driver != null && driver.Brain != null ? driver.Brain.Current : null;

            // Los aliados no le disparan al enemigo de practica (lo tiene que derribar el jugador).
            PostureDeAliados(CombatStance.AltoElFuego);

            suscripciones.Add(EventBus.Instance.Subscribe<EntityDiedEvent>(AlMorir));
            suscripciones.Add(EventBus.Instance.Subscribe<MoveOrderIssuedEvent>(AlOrdenDeMover));
            suscripciones.Add(EventBus.Instance.Subscribe<ShotFiredEvent>(AlDisparar));
            suscripciones.Add(EventBus.Instance.Subscribe<MeleeAttackEvent>(AlTajo));
            suscripciones.Add(EventBus.Instance.Subscribe<GrenadeThrownEvent>(AlLanzarGranada));
            suscripciones.Add(EventBus.Instance.Subscribe<GrenadeExplodedEvent>(AlExplotarGranada));
            ObstacleMarker.Golpeado += AlGolpearObstaculo;
            ObstacleMarker.Derrumbado += AlDerrumbarObstaculo;
            if (driver != null) driver.OrdenRadialEjecutada += AlOrdenRadial;

            DefinirPasos(); if (!ModoSimple) SP.Player.PerfilTactil.Sumar(this, "tutorial");
            // R17 2.13: en modo simple quedan solo los pasos de IdsSimples (el orden original se conserva).
            if (ModoSimple) pasos.RemoveAll(paso0 => !IdsSimples.Contains(paso0.Id));
            // R19 (punto 3): el simple v2 cambia gestos y textos de 4 pasos e inserta canon_simple (ver TutorialManager.Simple.cs).
            if (ModoSimple) AplicarVariantesSimples();
            TutorialLog.Escribir("[INICIO]", $"Tutorial listo: {pasos.Count} pasos. Escena {SceneManager.GetActiveScene().name}");
            int guardado = PasoGuardado;
            if (guardado >= 2 && guardado < pasos.Count - 1)
            {
                avisoRetomarHasta = Time.time + 25f;
                if (!TextosTactiles.Activo) SP.UI.AlertQueue.Push($"PASO {guardado + 1} GUARDADO: [F7] RETOMAR AHI  ·  [F8] SALTA EL PASO ACTUAL", SP.UI.AlertPriority.Media, 6f);
            }
            EmpezarPaso(0);
        }

        void PostureDeAliados(CombatStance postura)
        {
            if (driver == null || driver.Squad == null) return;
            foreach (var s in driver.Squad)
                if (s != null && s.Brain != null) s.Brain.Stance = postura;
        }

        void Desuscribir()
        {
            foreach (var s in suscripciones) s?.Dispose();
            suscripciones.Clear();
            ObstacleMarker.Golpeado -= AlGolpearObstaculo;
            ObstacleMarker.Derrumbado -= AlDerrumbarObstaculo;
            if (driver != null) driver.OrdenRadialEjecutada -= AlOrdenRadial;
        }

        // Cada orden del radial que sale bien avisa (categoria, opcion): marca las banderas de los pasos.
        void AlOrdenRadial(int cat, int sub)
        {
            var p = PasoActual; if (p == null) return;
            TutorialLog.Escribir("[EVENTO]", $"   radial: categoria {cat + 1} ({SP.UI.MenuDeOrdenes.Porciones[cat].Replace("\n", " ")}) opcion {sub + 1} ({SP.UI.MenuDeOrdenes.NombreDeOpcion(cat, sub)})");
            var f = Flags;
            switch (p.Id)
            {
                case "seguir":
                    if (cat == 3 && sub == 1) f.ordenDeSeguir = true;
                    if (cat == 3 && sub == 0) f.ordenDeQuietos = true;
                    break;
                case "cubrirse": if (cat == 1) f.ordenDeCubrirse = true; break;
                case "curar": if (cat == 4 && sub != 3) f.ordenDeCurar = true; break;
                case "reanimar": if (cat == 4 && sub == 3) f.ordenDeReanimar = true; break;
                case "aliados_tanque": if (cat == 5 && sub == 0) f.ordenDeSubir = true; break;
                case "ir_atacar":
                    if (cat == 0) f.ordenIrAlli = true;
                    if (cat == 2 && sub < SP.UI.MenuDeOrdenes.SubSuprimir) { f.ordenAtacar = true; PostureDeAliados(CombatStance.Libre); }   // recien con la orden abren fuego
                    break;
                case "formaciones":
                    if (cat == 3 && sub == 2) f.ordenLinea = true;
                    if (cat == 3 && sub == 3) f.ordenCuna = true;
                    if (cat == 3 && sub == 4) f.ordenRetirada = true;
                    break;
                case "curarme": if (cat == 4 && sub == 0) f.ordenCurarme = true; break;
                case "demoler": if (cat == 7 && sub == 1) f.ordenDemolerYo = true; break;
                case "bomba_aliado":
                    if (cat == 7 && sub == 0) { ordenesDeAsalto++; if (ordenesDeAsalto == 1) f.ordenAsaltoDemuele = true; }
                    if (cat == 7 && sub == 2) f.ordenCancelarDemolicion = true;
                    break;
                case "torreta_fija":
                    if (cat == 8 && sub == 0) f.ordenUsarTorreta = true;
                    if (cat == 8 && sub == 1) f.ordenSalirTorreta = true;
                    break;
                case "entrar_tanque": if (cat == 5 && sub == 3) f.ordenSubirme = true; break;
                case "bajar_tanque":
                    if (cat == 5 && sub == 1) f.ordenBajarTodos = true;
                    if (cat == 5 && sub == 4) f.ordenBajarme = true;
                    break;
            }
        }

        static Transform TransformDe(GameObject g) => g != null ? g.transform : null;

        // Lo que la corrida automatica (TutorialAutoPlayer) necesita ubicar: los objetos bakeados salen del catalogo y
        // los de practica, creados en marcha, los tiene este componente.
        public GameObject Dummy => objDummy != null ? objDummy.gameObject : null;
        public GameObject Pared => objPared != null ? objPared.gameObject : null;
        public GameObject Destruible => objDestruible != null ? objDestruible.gameObject : null;
        public GameObject ZonaA => zonaA != null ? zonaA.gameObject : null;
        public GameObject ZonaB => zonaB != null ? zonaB.gameObject : null;
        public GameObject Meta => meta != null ? meta.gameObject : null;
        public GameObject EnemigoCuchillo => enemigoCuchillo != null ? enemigoCuchillo.gameObject : null;
        public GameObject EnemigoGranada => enemigoGranada != null ? enemigoGranada.gameObject : null;
        public GameObject EnemigoAtaque => enemigoAtaque != null ? enemigoAtaque.gameObject : null;
        public GameObject CoberturaDePractica(int numero)
        {
            int i = numero - 1;
            var c = i >= 0 && i < coberturasPractica.Count ? coberturasPractica[i] : null;
            return c != null ? c : null;   // un objeto ya destruido sale como null de verdad (sirve para ??)
        }
        public GameObject MuroDePractica => muroPractica != null ? muroPractica.gameObject : null;
        public GameObject TorretaDePractica => torretaPractica != null ? torretaPractica.gameObject : null;

        // ===============================================================
        // Definicion de los 35 pasos
        // ===============================================================
        Sub S(string texto, string mensaje, string pista, Func<bool> leer, Action<bool> poner, Func<string> vivo = null)
            => new Sub { Texto = texto, Mensaje = mensaje, Pista = pista, Leer = leer, Poner = poner, TextoVivo = vivo };

        void DefinirPasos()
        {
            var f = Flags;
            var cian = new Color(0.30f, 0.85f, 1f);
            var verde = new Color(0.40f, 0.92f, 0.50f);
            var naranja = new Color(1f, 0.66f, 0.25f);
            var dorado = new Color(1f, 0.86f, 0.30f);

            // 1 -------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "camara", Titulo = "MOVER LA CÁMARA", Teclas = "MOUSE", Acento = cian,
                Subs = new[]
                {
                    S("Mirá a los costados (izquierda y derecha)", "Mové el MOUSE hacia los costados para girar la cámara.", "Si la cámara no gira, hacé clic dentro de la ventana del juego.", () => f.camaraHorizontal, v => f.camaraHorizontal = v),
                    S("Mirá arriba y abajo", "Ahora mové el MOUSE hacia arriba y hacia abajo.", "Subí y bajá el mouse: la mira sigue tu mano.", () => f.camaraVertical, v => f.camaraVertical = v),
                },
                AlEntrar = () => { ultimoYaw = Yaw(); ultimoPitch = driver.Rig.Pitch; acumYaw = acumPitch = 0f; },
                Evaluar = () =>
                {
                    float y = Yaw(), p = driver.Rig.Pitch;
                    acumYaw += Mathf.Abs(Mathf.DeltaAngle(ultimoYaw, y));
                    acumPitch += Mathf.Abs(p - ultimoPitch);
                    ultimoYaw = y; ultimoPitch = p;
                    if (acumYaw >= 50f) f.camaraHorizontal = true;
                    if (acumPitch >= 18f) f.camaraVertical = true;
                },
            });

            // 2 -------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "wasd", Titulo = "MOVERSE CON W A S D", Teclas = "W A S D", Acento = cian, OcultarSubs = true,
                Subs = new[]
                {
                    S("W · adelante", null, null, () => f.teclaW, v => f.teclaW = v),
                    S("A · izquierda", null, null, () => f.teclaA, v => f.teclaA = v),
                    S("S · atrás", null, null, () => f.teclaS, v => f.teclaS = v),
                    S("D · derecha", null, null, () => f.teclaD, v => f.teclaD = v),
                },
                MensajeVivo = () =>
                {
                    var faltan = new List<string>();
                    if (!f.teclaW) faltan.Add("W"); if (!f.teclaA) faltan.Add("A"); if (!f.teclaS) faltan.Add("S"); if (!f.teclaD) faltan.Add("D");
                    return "Apretá cada tecla y caminá. Cada una se ilumina al apretarla.\nFaltan: " + string.Join("  ", faltan);
                },
                Evaluar = () =>
                {
                    var kb = Keyboard.current; if (kb == null) return; var m = SP.Player.MandoFps.Mover;
                    if (kb.wKey.isPressed || m.y > 0.5f) f.teclaW = true;
                    if (kb.aKey.isPressed || m.x < -0.5f) f.teclaA = true;
                    if (kb.sKey.isPressed || m.y < -0.5f) f.teclaS = true;
                    if (kb.dKey.isPressed || m.x > 0.5f) f.teclaD = true;
                },
            });

            // 2b ------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "correr", Titulo = "CORRER CON SHIFT", Teclas = "Shift W", Acento = verde,
                Subs = new[]
                {
                    S("Mantené SHIFT y caminá adelante (W)", "Mantené SHIFT mientras caminás hacia adelante con W: corrés, las piernas se aceleran y tus aliados corren con vos.", "SHIFT izquierdo y W a la vez. No sirve agachado ni apuntando.", () => f.corre, v => f.corre = v),
                    S("Soltá SHIFT: volvés a caminar", "Soltá SHIFT: volvés al paso normal.", "Dejá de apretar SHIFT sin dejar de caminar.", () => f.caminaDeNuevo, v => f.caminaDeNuevo = v),
                },
                AlEntrar = () => { tCorriendo = 0f; },
                Evaluar = () =>
                {
                    var c = driver.Brain.Current; if (c == null) return;
                    if (c.Motor.Corriendo) { tCorriendo += Time.deltaTime; if (tCorriendo >= 1.2f) f.corre = true; }
                    else if (f.corre) f.caminaDeNuevo = true;
                },
            });

            // 3 -------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "disparar", Titulo = "DISPARAR", Teclas = "LMB R", Acento = naranja,
                Subs = new[]
                {
                    S("Eliminá al enemigo quieto (rojo)", "Apuntá la mira al ENEMIGO ROJO y dispará con el CLIC IZQUIERDO (mantenelo para ráfaga).", "Llevá el punto de la mira sobre el soldado. Si no hay balas, recargá con R.", () => f.disparoEnemigo, v => f.disparoEnemigo = v),
                    S("Dispará a la pared gris", "Ahora dispará a la PARED GRIS: la bala levanta cubitos amarillos y no la rompe.", "La pared gris es indestructible: solo comprueba el impacto.", () => f.disparoPared, v => f.disparoPared = v),
                    S("Destruí la caja amarilla", "Dispará a la CAJA AMARILLA hasta destruirla: cada impacto la daña.", "Seguí disparando a la caja hasta que se derrumbe.", () => f.disparoDestruible, v => f.disparoDestruible = v),
                },
                AlEntrar = () =>
                {
                    if (objDummy != null) balizaDummy = TutorialBeacon.Crear("ENEMIGO QUIETO", new Color(1f, 0.3f, 0.25f), objDummy.position, objDummy, 1.2f, 10f);
                    if (objPared != null) balizaPared = TutorialBeacon.Crear("PARED (no se rompe)", new Color(0.75f, 0.78f, 0.85f), objPared.position, null, 1.4f, 8f);
                    if (objDestruible != null) balizaDestruible = TutorialBeacon.Crear("CAJA DESTRUCTIBLE", new Color(1f, 0.86f, 0.15f), objDestruible.position, null, 1.4f, 8f);
                },
                Evaluar = () =>
                {
                    if (f.disparoEnemigo && balizaDummy != null) { balizaDummy.Quitar(); balizaDummy = null; }
                    if (f.disparoPared && balizaPared != null) { balizaPared.Quitar(); balizaPared = null; }
                    if (f.disparoDestruible && balizaDestruible != null) { balizaDestruible.Quitar(); balizaDestruible = null; }
                    if (dummy != null && !dummy.Health.IsAlive) f.disparoEnemigo = true;
                },
                AlSalir = QuitarBalizasDeDisparo,
            });
            // 4 -------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "cambiar", Titulo = "CAMBIAR DE SOLDADO (RADIAL)", Teclas = "Q", Acento = verde,
                Subs = new[]
                {
                    S("Mantené Q: se abre el radial de órdenes", "Mantené apretada la tecla [Q]: se abre el RADIAL. Siempre ofrece IR ALLÍ, CUBRIRSE y POSICIÓN; lo demás aparece en DORADO solo si apuntás a algo con lo que se puede interactuar.", "Mantené Q sin soltarla. Un TOQUE corto de Q hace otra cosa: ejecuta al instante la acción rápida de lo que mirás (ATACAR al enemigo, CURAR/REANIMAR al herido o caído, que un aliado te SIGA).", () => f.radialAbierto, v => f.radialAbierto = v),
                    S("Apuntá a un aliado → Q → POSEER (dorado)", "MIRÁ a un aliado (columna celeste) y mantené [Q]: arriba aparece POSEER en dorado. Mové el mouse hacia ARRIBA (POSEER), seguí hacia AFUERA hasta POSEER A ESTE y soltá Q: tomás su control.", "Primero dejá al aliado en el centro de la mira; recién después mantené Q (la mira se congela al abrirse).", () => f.cambioDeSoldado, v => f.cambioDeSoldado = v),
                },
                AlEntrar = () =>
                {
                    soldadoInicial = driver.Brain.Current;
                    foreach (var s in driver.Squad)
                        if (s != null && s != soldadoInicial)
                            balizasAliados.Add(TutorialBeacon.Crear(s.DisplayName.ToUpperInvariant() + " · aliado", cian, s.transform.position, s.transform, 1f, 12f));
                },
                Evaluar = () =>
                {
                    if (driver.RadialAbierto) f.radialAbierto = true;
                    if (driver.Brain.Current != soldadoInicial) { f.cambioDeSoldado = true; f.radialAbierto = true; }
                },
                AlSalir = QuitarBalizasDeAliados,
            });


            // 5 -------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "agacharse", Titulo = "AGACHARSE", Teclas = "X", Acento = verde,
                Subs = new[]
                {
                    S("Mantené X: te agachás", "Mantené apretada la tecla X: tu soldado se agacha (menos visible y más preciso).", "Está abajo a la izquierda del teclado, al lado de la C.", () => f.agachado, v => f.agachado = v),
                    S("Soltá X: te levantás", "Soltá X para volver a ponerte de pie.", "Basta con dejar de apretar X.", () => f.levantado, v => f.levantado = v),
                },
                Evaluar = () =>
                {
                    var c = driver.Brain.Current;
                    if (c == null) return;
                    if (c.Motor.IsCrouching) f.agachado = true;
                    else if (f.agachado) f.levantado = true;
                },
            });

            // 5b (ronda 7) --------------------------------------------
            pasos.Add(new Paso
            {
                Id = "saltar", Titulo = "SALTAR", Teclas = "Espacio", Acento = verde,
                Subs = new[]
                {
                    S("ESPACIO: saltás", "Apretá la barra ESPACIADORA: tu soldado salta. Mirá el cuerpo: las piernas se recogen en el aire y no se hunde en el piso.", "Barra espaciadora. No se puede saltar agachado ni desde la torreta.", () => f.salta, v => f.salta = v),
                    S("Aterrizás", "Esperá a caer: al tocar el piso suena el golpe y la cámara se sacude un poco.", "Cae solo, no hace falta apretar nada.", () => f.aterriza, v => f.aterriza = v),
                },
                AlEntrar = () => { saltoVisto = false; },
                Evaluar = () =>
                {
                    var c = driver.Brain.Current; if (c == null) return;
                    if (c.Motor.IsJumping) { f.salta = true; saltoVisto = true; }
                    else if (saltoVisto) f.aterriza = true;
                },
            });

            // 6 -------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "mira", Titulo = "APUNTAR: MIRA EN PRIMERA PERSONA", Teclas = "RMB LMB", Acento = naranja,
                Subs = new[]
                {
                    S("Mantené el CLIC DERECHO: apuntás", "Mantené apretado el CLIC DERECHO: apuntás con la mira del arma y la cámara hace zoom.", "Mantené el botón derecho del mouse apretado (no lo sueltes todavía).", () => f.apuntaConZoom, v => f.apuntaConZoom = v),
                    S("La cámara pasa a los OJOS del soldado", "Sin soltar: la cámara viaja de encima del hombro a los ojos del soldado (primera persona). Fijate cómo la mira respira.", "Seguí manteniendo el clic derecho un segundo más.", () => f.apuntaEnPrimeraPersona, v => f.apuntaEnPrimeraPersona = v),
                    S("Dispará mientras apuntás", "Sin soltar el clic derecho, dispará con el CLIC IZQUIERDO.", "Con el derecho apretado, clic izquierdo para disparar.", () => f.disparaConZoom, v => f.disparaConZoom = v),
                    S("Soltá: vuelve el encuadre normal", "Soltá el clic derecho: la cámara vuelve a verte por encima del hombro.", "Basta con soltar el botón derecho.", () => f.sueltaLaMira, v => f.sueltaLaMira = v),
                },
                Evaluar = () =>
                {
                    if (driver.Rig.EstaConZoom) f.apuntaConZoom = true;
                    if (driver.Rig.AdsBlendSuave > 0.9f) f.apuntaEnPrimeraPersona = true;
                    if (f.disparaConZoom && !driver.Rig.EstaConZoom && driver.Rig.AdsBlend < 0.1f) f.sueltaLaMira = true;
                },
            });

            // 6b (ronda 7) --------------------------------------------
            pasos.Add(new Paso
            {
                Id = "arsenal", Titulo = "ARMAS: MIRA Y SONIDO PROPIOS", Teclas = "1 2 3 R RMB", Acento = naranja,
                Subs = new[]
                {
                    S("1 / 2 / 3 o rueda: cambiás de arma", "Cambiá de arma con [1] [2] [3] (o la rueda del mouse). Cada arma suena distinto al sacarla, al disparar y al recargar, y tiene su PROPIA MIRA (cruz, punto, anillo, chevrón, mildot...).", "Apretá 2 o 3 (o girá la rueda del mouse).", () => f.armaCambiada, v => f.armaCambiada = v),
                    S("Dispará y recargá con R", "Dispará unas balas y apretá [R]: cada arma recarga con su propia secuencia (cargador, cerrojo, cartuchos, tapa de la caja...) y avisa RECARGANDO.", "Primero gastá una bala con el clic izquierdo: con el cargador lleno no recarga.", () => f.armaRecargada, v => f.armaRecargada = v),
                    S("Apuntá con la otra arma: otra mira", "Mantené el CLIC DERECHO con esta arma: la retícula de la mira es distinta a la anterior.", "Clic derecho mantenido con el arma que acabas de elegir.", () => f.armaNuevaApuntada, v => f.armaNuevaApuntada = v),
                },
                AlEntrar = () =>
                {
                    var w = driver.Brain.Current != null ? driver.Brain.Current.Weapon : null;
                    armaInicial = w != null ? w.CurrentWeaponKind : WeaponKind.Rifle;
                    armasVistas.Clear(); armasVistas.Add(armaInicial);
                },
                Evaluar = () =>
                {
                    var w = driver.Brain.Current != null ? driver.Brain.Current.Weapon : null; if (w == null) return;
                    armasVistas.Add(w.CurrentWeaponKind);
                    if (armasVistas.Count >= 2) f.armaCambiada = true;
                    if (w.IsReloading) f.armaRecargada = true;
                    if (f.armaCambiada && w.CurrentWeaponKind != armaInicial && driver.Rig.EstaConZoom && driver.Rig.AdsBlend > 0.55f) f.armaNuevaApuntada = true;
                },
            });

            // 6b2 (ronda 7) -------------------------------------------
            pasos.Add(new Paso
            {
                Id = "cuchillo", Titulo = "CUCHILLO", Teclas = "F", Acento = new Color(0.85f, 0.9f, 1f),
                Subs = new[]
                {
                    S("F: das un tajo", "Apretá [F]: tu soldado saca el cuchillo y da un tajo (arco brillante y silbido). No gasta balas y funciona con cualquier arma.", "Tecla F. Tiene una pequeña espera entre tajos.", () => f.tajoAlAire, v => f.tajoAlAire = v),
                    S("Acercate al enemigo y apuñalalo", "Caminá hasta el ENEMIGO ROJO (a 2 m o menos) y dale un tajo con [F]: golpe sordo, chispa roja y sacudida.", "El cuchillo llega a 2 m. Acercate de frente al enemigo.", () => f.cuchilladaAcertada, v => f.cuchilladaAcertada = v),
                    S("Derribalo con el cuchillo", "Seguí dándole tajos con [F] hasta derribarlo.", "Cada cuchillada le quita más de la mitad de la vida a un enemigo normal.", () => f.enemigoApunalado, v => f.enemigoApunalado = v),
                },
                AlEntrar = () =>
                {
                    var yo = driver.Brain.Current; if (yo == null) return;
                    var frente = FrenteDelJugador();
                    acercarseDesde = Time.time + EsperaAntesDeAcercarse;
                    enemigoCuchillo = CrearEnemigoDePractica("Tut_Enemigo_Cuchillo", PuntoConVista(yo.transform.position, frente, 6f), yo.transform.position);
                    if (enemigoCuchillo != null) balizaCuchillo = TutorialBeacon.Crear("ENEMIGO · CUCHILLO [F]", new Color(1f, 0.3f, 0.25f), enemigoCuchillo.transform.position, enemigoCuchillo.transform, 1.2f, 12f);
                },
                Evaluar = () =>
                {
                    AcercarEnemigoDelCuchillo();
                    if (enemigoCuchillo != null && !enemigoCuchillo.Health.IsAlive && f.cuchilladaAcertada) f.enemigoApunalado = true;
                },
                AlSalir = () => { if (ui != null) ui.Compacto = false; QuitarEnemigoDePractica(ref enemigoCuchillo, ref balizaCuchillo); },
            });

            // 6b3 (ronda 7) -------------------------------------------
            pasos.Add(new Paso
            {
                Id = "granada", Titulo = "GRANADA", Teclas = "G", Acento = new Color(1f, 0.8f, 0.3f),
                Subs = new[]
                {
                    S("Mantené G: se dibuja la curva", "Mantené apretada la tecla [G]: aparece la CURVA exacta de la granada y un anillo con el radio de la explosión donde va a caer. Apuntá al enemigo rojo.", "Mantené G sin soltarla. Bajá un poco la mira si cae corto.", () => f.granadaMantenida, v => f.granadaMantenida = v),
                    S("Soltá G: la lanzás", "Con el anillo sobre el enemigo, SOLTÁ [G]: la granada sale, rebota si choca y suena el tic-tac del fusible. (Clic derecho o Esc: la guardás.)", "Soltá la tecla G.", () => f.granadaLanzada, v => f.granadaLanzada = v),
                    S("Explota: estruendo y onda", "Esperá 2 segundos y medio: explota con estruendo, sacudida y daño con caída hacia el borde del anillo. No lastima a tu bando.", "Alejate del anillo si lanzaste cerca de vos (tu bando no recibe daño, pero la onda empuja).", () => f.granadaExplota, v => f.granadaExplota = v),
                },
                AlEntrar = () =>
                {
                    var yo = driver.Brain.Current; if (yo == null) return;
                    yo.Weapon.ReponerGranadas();
                    var frente = FrenteDelJugador();
                    enemigoGranada = CrearEnemigoDePractica("Tut_Enemigo_Granada", PuntoConVista(yo.transform.position, frente, 15f), yo.transform.position);
                    if (enemigoGranada != null) balizaGranada = TutorialBeacon.Crear("BLANCO · GRANADA [G]", new Color(1f, 0.55f, 0.2f), enemigoGranada.transform.position, enemigoGranada.transform, 1.2f, 16f);
                },
                Evaluar = () => { if (driver.GranadaApuntando) f.granadaMantenida = true; },
                AlSalir = () => QuitarEnemigoDePractica(ref enemigoGranada, ref balizaGranada),
            });

            // 6b4 (ronda 8) -------------------------------------------
            pasos.Add(new Paso
            {
                Id = "suministros", Titulo = "CAJA DE SUMINISTROS", Teclas = "WASD", Acento = new Color(0.55f, 0.85f, 0.4f),
                Subs = new[]
                {
                    S("Caminá hasta la caja verde", "Ya gastaste granadas y perdiste vida. En la misión hay CAJAS DE SUMINISTROS (verdes, con cruz blanca, flotan y giran). Caminá hasta la que tenés delante: te repone las 3 granadas y cura el 60 % de la vida. Se vuelve a llenar a los 45 segundos.", "Caminá hacia la caja hasta tocarla.", () => f.suministrosRecogidos, v => f.suministrosRecogidos = v),
                },
                AlEntrar = () =>
                {
                    var yo = driver.Brain.Current; if (yo == null) return;
                    yo.Weapon.ConsumirGranada(); yo.Weapon.ConsumirGranada();
                    Health.RegeneracionPermitida = false;
                    yo.Health.AplicarDanoDeGuion(Mathf.RoundToInt(yo.Health.MaxHealth * 0.4f));   // R13 (T3): herida de guion exacta, sin coeficientes
                    suministrosBase = CajaDeSuministros.Recogidas;
                    cajaTutorial = CajaDeSuministros.Crear(PuntoConVista(yo.transform.position, FrenteDelJugador(), 7f));
                    if (cajaTutorial != null) balizaCaja = TutorialBeacon.Crear("SUMINISTROS", new Color(0.55f, 0.85f, 0.4f), cajaTutorial.transform.position, cajaTutorial.transform, 1.2f, 20f);
                },
                Evaluar = () => { if (CajaDeSuministros.Recogidas > suministrosBase) f.suministrosRecogidos = true; },
                AlSalir = () =>
                {
                    Health.RegeneracionPermitida = true;
                    if (balizaCaja != null) { balizaCaja.Quitar(); balizaCaja = null; }
                    if (cajaTutorial != null) { Destroy(cajaTutorial.gameObject); cajaTutorial = null; }
                },
            });

            // 6c ------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "vista_tactica", Titulo = "VER COBERTURAS Y RUTAS", Teclas = "T", Acento = cian,
                Subs = new[]
                {
                    S("Mantené T: aparecen las coberturas", "Mantené apretada la tecla [T]: los puntos de cobertura del piso (discos celestes) se hacen visibles. Soltando la tecla se esconden.", "La tecla T está arriba de la F y la G.", () => f.verCoberturas, v => f.verCoberturas = v),
                    S("Soltá T: se esconden", "Soltá la tecla [T]: el mapa vuelve a quedar limpio. (Con el radial sobre CUBRIRSE también se ven.)", "Dejá de apretar T.", () => f.ocultaCoberturas, v => f.ocultaCoberturas = v),
                },
                Evaluar = () =>
                {
                    if (Coberturas.MarcasVisibles) f.verCoberturas = true;
                    else if (f.verCoberturas) f.ocultaCoberturas = true;
                },
            });

            // 7 -------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "rts", Titulo = "RTS: ORDEN A LOS 2", Teclas = "Tab LMB RMB", Acento = dorado,
                Subs = new[]
                {
                    S("TAB: pasa a la vista táctica (RTS)", "Presioná [TAB]: la cámara sube y ves el mapa desde arriba.", "TAB está encima de Bloq Mayús.", () => f.rtsActivo, v => f.rtsActivo = v),
                    S("Seleccioná a los 2 aliados", "Arrastrá un recuadro con el CLIC IZQUIERDO alrededor de tus 2 aliados (columnas celestes), o G+A. Rueda del mouse: zoom hacia donde apuntás con el cursor.", "Mantené el clic izquierdo y arrastrá un recuadro que los incluya a los dos.", () => f.aliadosSeleccionados, v => f.aliadosSeleccionados = v,
                      () => $"Seleccioná a los 2 aliados ({Seleccionados()}/{aliados.Count})"),
                    S("CLIC DERECHO en el círculo verde: van ahí", "Clic DERECHO sobre el CÍRCULO VERDE: los 2 aliados caminan hasta allí. (Rueda del mouse: zoom hacia el cursor.)", "Apuntá al círculo verde y clic derecho. Cerca del círculo alcanza.", () => f.ordenDeMoverARts, v => f.ordenDeMoverARts = v,
                      () => $"Clic derecho en el círculo verde ({ordenadosARts.Count}/{aliados.Count})"),
                },
                AlEntrar = () =>
                {
                    ArmarAliados();
                    ordenadosARts.Clear();
                    rtsAjustado = false;
                    foreach (var a in aliados)
                        balizasAliados.Add(TutorialBeacon.Crear(a.DisplayName.ToUpperInvariant(), cian, a.transform.position, a.transform, 1.6f, 14f));
                    if (zonaA != null) balizaZonaA = TutorialBeacon.Crear("ZONA A · clic derecho", verde, zonaA.position, null, 2.6f, 10f);
                },
                Evaluar = () =>
                {
                    if (driver.Rig.Mode == ControlMode.Rts) f.rtsActivo = true;
                    if (f.rtsActivo && !rtsAjustado)
                    {
                        // La vista tactica arranca cerrada: se aleja y se centra en la escuadra para que se vean los 2 aliados.
                        rtsAjustado = true;
                        var centro = Vector3.zero;
                        foreach (var a in aliados) centro += a.transform.position;
                        if (aliados.Count > 0) centro /= aliados.Count;
                        driver.Rig.Zoom(-60f);
                        driver.Rig.RecenterOn(centro);
                    }
                    if (f.rtsActivo && Seleccionados() >= aliados.Count && aliados.Count > 0) f.aliadosSeleccionados = true;
                    if (aliados.Count > 0 && ordenadosARts.Count >= aliados.Count) f.ordenDeMoverARts = true;
                },
                AlSalir = () => { if (balizaZonaA != null) { balizaZonaA.Quitar(); balizaZonaA = null; } QuitarBalizasDeAliados(); },
            });

            // 8 -------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "fps", Titulo = "VOLVER A PRIMERA PERSONA", Teclas = "Tab", Acento = dorado,
                Subs = new[]
                {
                    S("TAB: volvés a primera persona (FPS)", "Presioná [TAB] otra vez para volver a mirar por los ojos de tu soldado.", "TAB alterna entre la vista táctica y la primera persona.", () => f.vueltaAFps, v => f.vueltaAFps = v),
                    S("Clic izquierdo: el mouse vuelve a la cámara", "Hacé un CLIC IZQUIERDO en la pantalla: el mouse vuelve a controlar la cámara.", "Hace falta un clic para capturar el mouse otra vez.", () => f.mouseCapturado, v => f.mouseCapturado = v),
                },
                Evaluar = () =>
                {
                    if (driver.Rig.Mode == ControlMode.Fps && !driver.Rig.IsTransitioning) f.vueltaAFps = true;
                    if (f.vueltaAFps && (Cursor.lockState == CursorLockMode.Locked || TextosTactiles.Activo)) f.mouseCapturado = true;   // con el dedo no hay mouse que capturar
                },
            });
            // 9 -------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "seguir", Titulo = "SÍGANME Y QUIETOS (RADIAL)", Teclas = "Q", Acento = verde,
                Subs = new[]
                {
                    S("Q → POSICIÓN → SÍGANME", "Mantené [Q], elegí POSICIÓN (siempre está) y seguí hacia AFUERA hasta SÍGANME (la pista celeste late). Soltá Q: los 2 aliados vienen hacia vos.", "POSICIÓN; SÍGANME es la segunda opción del anillo de afuera.", () => f.ordenDeSeguir, v => f.ordenDeSeguir = v),
                    S("Los 2 aliados te siguen", "Mirá cómo vienen: cada aliado que te sigue lo marca el ícono verde.", "Esperá unos segundos: caminan hacia vos.", () => f.aliadosSiguen, v => f.aliadosSiguen = v,
                      () => $"Los 2 aliados te siguen ({Siguiendo()}/{aliados.Count})"),
                    S("Q → POSICIÓN → TODOS QUIETOS", "Ahora que se queden: [Q], POSICIÓN y TODOS QUIETOS (la primera opción). Se plantan donde están y ya no te siguen.", "Es la primera opción de POSICIÓN.", () => f.ordenDeQuietos, v => f.ordenDeQuietos = v,
                      () => $"Todos quietos ({QuietosContados()}/{aliados.Count})"),
                },
                Evaluar = () =>
                {
                    if (Siguiendo() > 0) f.ordenDeSeguir = true;
                    if (aliados.Count > 0 && Siguiendo() >= aliados.Count) f.aliadosSiguen = true;
                    if (f.aliadosSiguen && aliados.Count > 0 && QuietosContados() >= aliados.Count) f.ordenDeQuietos = true;
                },
            });


            // 10 ------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "seleccionar", Titulo = "SELECCIONAR EN FPS", Teclas = "Shift + RMB", Acento = dorado,
                Subs = new[]
                {
                    S("SHIFT + CLIC DERECHO sobre un aliado", "Tus aliados se adelantaron. Mirá a uno, mantené SHIFT y hacé CLIC DERECHO sobre él: queda seleccionado.", "Girá el mouse hasta tener a un aliado en la mira (están unos 9 metros delante).", () => f.aliadoSeleccionadoEnFps, v => f.aliadoSeleccionadoEnFps = v),
                },
                AlEntrar = () =>
                {
                    if (driver.Selection != null) driver.Selection.Clear();
                    aliadoSeleccionadoId = -1;
                    // Los aliados que te siguen quedan pegados a tu espalda y con la camara sobre el hombro la
                    // mira no llega a apuntarlos: se adelantan 9 m para poder mirarlos.
                    var yo = driver.Brain.Current;
                    if (yo != null && driver.Rig.Cam != null)
                    {
                        var frente = Vector3.ProjectOnPlane(driver.Rig.Cam.transform.forward, Vector3.up).normalized;
                        var lado = Vector3.Cross(Vector3.up, frente);
                        int k = 0;
                        foreach (var a in aliados)
                            if (a != null && a.Health.IsAlive)
                                OrderService.IssueMoveOrder(a, yo.transform.position + frente * 9f + lado * (k++ % 2 == 0 ? -3f : 3f));
                    }
                },
                Evaluar = () =>
                {
                    if (driver.Selection == null) return;
                    foreach (var s in driver.Selection.Selected)
                        if (s != null && aliados.Contains(s)) { f.aliadoSeleccionadoEnFps = true; aliadoSeleccionadoId = s.Id; }
                },
            });

            // 11 ------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "mover_fps", Titulo = "ORDEN DE MOVER EN FPS", Teclas = "RMB", Acento = dorado,
                Subs = new[]
                {
                    S("CLIC DERECHO en el suelo: el aliado va", "Con el aliado seleccionado, hacé CLIC DERECHO en el SUELO: caminará hasta allí.", "Apuntá al piso (no a una pared) y clic derecho.", () => f.ordenDeMoverEnFps, v => f.ordenDeMoverEnFps = v),
                },
                AlEntrar = () =>
                {
                    if (zonaB != null) balizaZonaB = TutorialBeacon.Crear("ORDEN AQUÍ", new Color(0.4f, 0.92f, 0.5f), zonaB.position, null, 1.6f, 8f);
                },
                Evaluar = () => { },   // lo marca AlOrdenDeMover
                AlSalir = () => { if (balizaZonaB != null) { balizaZonaB.Quitar(); balizaZonaB = null; } },
            });
            // 11b (ronda 7) --------------------------------------------
            pasos.Add(new Paso
            {
                Id = "ir_atacar", Titulo = "IR ALLÍ Y ATACAR (RADIAL)", Teclas = "Q", Acento = naranja,
                Subs = new[]
                {
                    S("Q → IR ALLÍ → TODOS", "Mirá al SUELO donde querés que vayan (círculo verde) y mantené [Q]: IR ALLÍ está siempre. Elegí TODOS: los 2 aliados caminan hasta el punto que apuntabas.", "IR ALLÍ es la primera categoría; TODOS la primera opción. Apuntá al piso antes de mantener Q.", () => f.ordenIrAlli, v => f.ordenIrAlli = v),
                    S("Apuntá al enemigo → Q → ATACAR (dorado)", "Ahora mirá al ENEMIGO ROJO y mantené [Q]: ATACAR aparece en dorado. Elegí TODOS: tus aliados le disparan.", "Dejá al enemigo rojo en el centro de la mira antes de mantener Q.", () => f.ordenAtacar, v => f.ordenAtacar = v),
                    S("Tus aliados lo derriban", "Mirá cómo se paran a disparar. Esperá a que caiga.", "Tardan un par de segundos en verlo y apuntar.", () => f.enemigoAtacadoCae, v => f.enemigoAtacadoCae = v),
                },
                AlEntrar = () =>
                {
                    ArmarAliados();
                    var yo = driver.Brain.Current; if (yo == null) return;
                    var frente = FrenteDelJugador();
                    var lado = Vector3.Cross(Vector3.up, frente);
                    enemigoAtaque = CrearEnemigoDePractica("Tut_Enemigo_Ataque", PuntoConVista(yo.transform.position, frente, 16f, -4f), yo.transform.position);
                    if (enemigoAtaque != null) balizaAtaque = TutorialBeacon.Crear("ENEMIGO · ATACAR", new Color(1f, 0.3f, 0.25f), enemigoAtaque.transform.position, enemigoAtaque.transform, 1.2f, 20f);
                    balizaPunto = TutorialBeacon.Crear("IR ALLÍ", verde, yo.transform.position + frente * 10f + lado * 5f, null, 2.2f, 10f);
                },
                Evaluar = () => { if (enemigoAtaque != null && !enemigoAtaque.Health.IsAlive && f.ordenAtacar) f.enemigoAtacadoCae = true; },
                AlSalir = () =>
                {
                    PostureDeAliados(CombatStance.AltoElFuego);
                    if (balizaPunto != null) { balizaPunto.Quitar(); balizaPunto = null; }
                    QuitarEnemigoDePractica(ref enemigoAtaque, ref balizaAtaque);
                },
            });

            // 11c (ronda 7) --------------------------------------------
            pasos.Add(new Paso
            {
                Id = "formaciones", Titulo = "FORMACIONES Y RETIRADA (RADIAL)", Teclas = "Q", Acento = verde,
                Subs = new[]
                {
                    S("Q → POSICIÓN → FORMAR LÍNEA", "Mantené [Q], elegí POSICIÓN y seguí hasta FORMAR LÍNEA: los aliados se colocan uno al lado del otro, de cara hacia donde mirás.", "POSICIÓN; FORMAR LÍNEA es la tercera opción del anillo de afuera.", () => f.ordenLinea, v => f.ordenLinea = v),
                    S("Q → POSICIÓN → FORMAR CUÑA", "Ahora FORMAR CUÑA (la cuarta opción): forman una V con la punta hacia adelante.", "POSICIÓN; FORMAR CUÑA está justo a continuación de FORMAR LÍNEA.", () => f.ordenCuna, v => f.ordenCuna = v),
                    S("Q → POSICIÓN → RETIRADA", "Por último RETIRADA (la última opción): los aliados vuelven hacia vos a cubierto.", "POSICIÓN; RETIRADA es la última opción.", () => f.ordenRetirada, v => f.ordenRetirada = v),
                },
                AlEntrar = () => { ArmarAliados(); },
            });

            // 12 (nuevo) -----------------------------------------------
            pasos.Add(new Paso
            {
                Id = "cubrirse", Titulo = "CUBRIRSE HACIA DONDE MIRO (RADIAL)", Teclas = "Q", Acento = naranja,
                Subs = new[]
                {
                    S("Q → CUBRIRSE → TODOS", "Mirá hacia las 2 coberturas de sacos (columnas naranjas). Mantené [Q], elegí CUBRIRSE (los discos celestes de cobertura se ven mientras el radial está ahí) y seguí hasta TODOS: se ponen del lado protegido, lejos de donde mirás.", "CUBRIRSE; TODOS es la primera opción. Mirá antes hacia los sacos.", () => f.ordenDeCubrirse, v => f.ordenDeCubrirse = v),
                    S("Los 2 aliados quedan en cobertura", "Esperá: caminan, se agachan detrás de los sacos y quedan a cubierto.", "Tardan unos segundos.", () => f.aliadosEnCobertura, v => f.aliadosEnCobertura = v,
                      () => $"Los 2 aliados en cobertura ({EnCobertura()}/{aliados.Count})"),
                },
                AlEntrar = () =>
                {
                    ArmarAliados();
                    CrearCoberturasDePractica();
                },
                Evaluar = () =>
                {
                    if (EnCobertura() > 0 || CubriendoseEnCamino() > 0) f.ordenDeCubrirse = true;
                    if (aliados.Count > 0 && EnCobertura() >= aliados.Count) f.aliadosEnCobertura = true;
                },
                AlSalir = QuitarCoberturasDePractica,
            });

            // 13 (nuevo) -----------------------------------------------
            pasos.Add(new Paso
            {
                Id = "curar", Titulo = "CURAR A UN ALIADO (RADIAL)", Teclas = "Q", Acento = verde,
                Subs = new[]
                {
                    S("Apuntá al herido → Q → CURAR (dorado)", "Un aliado está herido (columna roja, mirá su barra abajo a la izquierda). MIRALO y mantené [Q]: CURAR aparece en dorado arriba. Seguí hasta CURAR A ESTE: el médico va y lo atiende. (Solo aparece si apuntás a un herido y el médico vive.)", "Dejá al herido en la mira antes de mantener Q.", () => f.ordenDeCurar, v => f.ordenDeCurar = v),
                    S("El médico cura al herido", "Esperá: el médico llega junto al herido y le devuelve la vida.", "El médico tiene que llegar a menos de 2,5 m.", () => f.aliadoCurado, v => f.aliadoCurado = v,
                      () => $"El herido recupera vida ({VidaDelHerido()}%)"),
                },
                AlEntrar = () =>
                {
                    AsegurarComoAsalto();
                    ArmarAliados();
                    Health.RegeneracionPermitida = false;          // que lo cure el medico, no el tiempo
                    PedidoDeCuracion.AtencionAutomatica = false;   // que lo pida el jugador
                    herido = null;
                    foreach (var a in aliados) if (a != null && a.Role != RoleType.Medic) { herido = a; break; }
                    if (herido == null && aliados.Count > 0) herido = aliados[0];
                    if (herido != null) herido.Health.AplicarDanoDeGuion(Mathf.RoundToInt(herido.Health.MaxHealth * 0.78f));
                    if (herido != null) balizasAliados.Add(TutorialBeacon.Crear(herido.DisplayName.ToUpperInvariant() + " · HERIDO", new Color(1f, 0.4f, 0.4f), herido.transform.position, herido.transform, 1f, 10f));
                },
                Evaluar = () =>
                {
                    if (PedidoDeCuracion.Activo) f.ordenDeCurar = true;
                    if (herido != null && herido.Health.Current >= herido.Health.MaxHealth * 0.9f) { f.aliadoCurado = true; f.ordenDeCurar = true; }
                },
                AlSalir = () => { Health.RegeneracionPermitida = true; PedidoDeCuracion.AtencionAutomatica = true; QuitarBalizasDeAliados(); },
            });

            // 13b (nuevo) ----------------------------------------------
            pasos.Add(new Paso
            {
                Id = "reanimar", Titulo = "REANIMAR A UN CAÍDO (RADIAL)", Teclas = "Q", Acento = verde,
                Subs = new[]
                {
                    S("Apuntá al caído → Q → REANIMAR (dorado)", "Un aliado CAYÓ (columna roja). MIRALO y mantené [Q]: REANIMAR aparece en dorado (solo si queda un médico vivo). Elegí REANIMAR A ESTE.", "Dejá al caído en la mira antes de mantener Q.", () => f.ordenDeReanimar, v => f.ordenDeReanimar = v),
                    S("El médico lo levanta (4 s junto a él)", "Esperá: el médico corre hasta el caído, se queda a su lado 4 segundos y lo reanima.", "El médico tiene que llegar a menos de 2,5 m.", () => f.aliadoReanimado, v => f.aliadoReanimado = v),
                },
                AlEntrar = () =>
                {
                    ArmarAliados();
                    PedidoDeCuracion.AtencionAutomatica = false;
                    PedidoDeCuracion.Cancelar();
                    if (herido == null || herido.Role == RoleType.Medic)
                    {
                        herido = null;
                        foreach (var a in aliados) if (a != null && a.Role != RoleType.Medic) { herido = a; break; }
                    }
                    if (herido != null)
                    {
                        if (herido.Brain != null) herido.Brain.CancelOrder();
                        herido.Health.AplicarDanoDeGuion(herido.Health.MaxHealth * 3);
                        herido.Estabilizado = true;   // el paso espera a que quien aprende lo levante, tarde lo que tarde
                        balizasAliados.Add(TutorialBeacon.Crear(herido.DisplayName.ToUpperInvariant() + " · CAIDO", new Color(1f, 0.4f, 0.4f), herido.transform.position, herido.transform, 1f, 10f));
                    }
                },
                Evaluar = () =>
                {
                    if (PedidoDeCuracion.Reanimando) f.ordenDeReanimar = true;
                    if (herido != null && herido.Health.IsAlive) { f.aliadoReanimado = true; f.ordenDeReanimar = true; }
                },
                AlSalir = () => { PedidoDeCuracion.AtencionAutomatica = true; QuitarBalizasDeAliados(); },
            });

            // 13c (ronda 7) --------------------------------------------
            pasos.Add(new Paso
            {
                Id = "curarme", Titulo = "CURARME (RADIAL)", Teclas = "Q", Acento = verde,
                Subs = new[]
                {
                    S("Q → CURAR → CURARME (dorado)", "VOS estás herido (barra roja abajo a la izquierda). Con la salud baja, CURAR aparece solo en el radial, sin apuntar a nadie. Mantené [Q], elegí CURAR y CURARME: el médico viene por vos.", "Con menos del 70% de vida aparece CURAR en dorado.", () => f.ordenCurarme, v => f.ordenCurarme = v),
                    S("El médico te cura", "Quedate cerca: el médico llega, suena la campanita y recuperás la vida.", "El médico tiene que llegar a menos de 2,5 m.", () => f.yoCurado, v => f.yoCurado = v,
                      () => $"Recuperás vida ({VidaPropia()}%)"),
                },
                AlEntrar = () =>
                {
                    AsegurarComoAsalto();
                    ArmarAliados();
                    Health.RegeneracionPermitida = false;
                    PedidoDeCuracion.AtencionAutomatica = false;
                    PedidoDeCuracion.Cancelar();
                    var yo = driver.Brain.Current;
                    if (yo != null) yo.Health.AplicarDanoDeGuion(Mathf.RoundToInt(yo.Health.MaxHealth * 0.62f));
                },
                Evaluar = () =>
                {
                    var yo = driver.Brain.Current;
                    if (PedidoDeCuracion.Activo) f.ordenCurarme = true;
                    if (yo != null && f.ordenCurarme && yo.Health.Current >= yo.Health.MaxHealth * 0.9f) f.yoCurado = true;
                },
                AlSalir = () => { Health.RegeneracionPermitida = true; PedidoDeCuracion.AtencionAutomatica = true; },
            });

            // 14 (nuevo) -----------------------------------------------
            pasos.Add(new Paso
            {
                Id = "demoler", Titulo = "DEMOLER UN MURO (ASALTO)", Teclas = "X", Acento = naranja,
                Subs = new[]
                {
                    S("Apuntá al muro de práctica (columna naranja)", "Ahora sos el soldado de ASALTO: apuntá al muro de práctica (a unos 5 m). Al apuntarlo, el radial [Q] ofrece DEMOLER en dorado. Solo el asalto puede demoler.", "Mirá al bloque marcado con la columna naranja.", () => f.apuntaAlMuro, v => f.apuntaAlMuro = v),
                    S("Q → DEMOLER → YO DEMUELO", "Manteniendo el muro en la mira, mantené [Q]: DEMOLER aparece en dorado. Elegí YO DEMUELO (la segunda opción).", "DEMOLER solo aparece si apuntás al muro y sos el asalto.", () => f.ordenDemolerYo, v => f.ordenDemolerYo = v),
                    S("X agachado y quieto: carga 4 s", "Mantené X (agachado) y NO te muevas: aparece un anillo que se llena en 4 segundos y suenan los pitidos de la carga.", "Si te levantás o te movés, la carga se cancela.", () => f.cargandoDemolicion, v => f.cargandoDemolicion = v),
                    S("El muro vuela en pedazos", "Seguí quieto hasta que el anillo se llene: la carga explota y el muro desaparece.", "Tarda 4 segundos seguidos, quieto y agachado.", () => f.muroDemolido, v => f.muroDemolido = v),
                },
                AlEntrar = () =>
                {
                    AsegurarComoAsalto();
                    CrearMuroDePractica();
                },
                Evaluar = () =>
                {
                    var a = driver.UltimaMira;
                    if (muroPractica != null && a.Type == AimTargetType.Obstacle && Demolicion.MarcadorApuntado(a.HitTransform, a.Point) == muroPractica) f.apuntaAlMuro = true;
                    var dem = driver.Brain.Current != null ? driver.Brain.Current.GetComponent<DemoledorAsalto>() : null;
                    if (dem != null && dem.Progreso > 0.05f) { f.cargandoDemolicion = true; f.apuntaAlMuro = true; }
                    if (muroPractica == null || muroPractica.IsCollapsed) { f.muroDemolido = true; f.cargandoDemolicion = true; f.apuntaAlMuro = true; }
                },
                AlSalir = () => { if (balizaMuro != null) { balizaMuro.Quitar(); balizaMuro = null; } },
            });


            // 14a (ronda 7) --------------------------------------------
            pasos.Add(new Paso
            {
                Id = "bomba_aliado", Titulo = "EL ASALTO ALIADO PONE LA BOMBA (RADIAL)", Teclas = "Q", Acento = naranja,
                Subs = new[]
                {
                    S("Q → DEMOLER → ASALTO DEMUELE", "Ahora manejás a otro soldado y el ASALTO es tu aliado. Apuntá al muro (a unos 24 m), mantené [Q] y elegí ASALTO DEMUELE (la primera opción): tu aliado corre, se agacha y planta la carga.", "DEMOLER en dorado; ASALTO DEMUELE es la primera opción.", () => f.ordenAsaltoDemuele, v => f.ordenAsaltoDemuele = v),
                    S("Q → DEMOLER → CANCELAR (mientras va)", "Sin dejar de mirar el muro, mantené [Q] otra vez: DEMOLER ofrece CANCELAR (la última opción) mientras el asalto está yendo o plantando. Elegila: se detiene.", "Hay que hacerlo antes de que la carga llegue a 4 s. Mirá el muro y usá el radial rápido.", () => f.ordenCancelarDemolicion, v => f.ordenCancelarDemolicion = v),
                    S("Otra vez ASALTO DEMUELE", "Volvé a elegir ASALTO DEMUELE. Esta vez no canceles.", "Q, DEMOLER, ASALTO DEMUELE.", () => f.asaltoPlanta, v => f.asaltoPlanta = v),
                    S("El muro vuela en pedazos", "Esperá 4 segundos: la carga explota (estruendo, onda y pitidos) y el muro desaparece.", "El asalto tiene que llegar, agacharse y quedarse quieto 4 s.", () => f.muroAliadoDemolido, v => f.muroAliadoDemolido = v),
                },
                AlEntrar = () =>
                {
                    AsegurarComoNoAsalto();
                    ArmarAliados();
                    ordenesDeAsalto = 0;
                    muroPractica = null;
                    Demolicion.Segundos = 9f;       // mas tiempo para practicar CANCELAR antes de que estalle
                    CrearMuroDePractica(24f);
                    muroAliado = muroPractica;
                },
                Evaluar = () =>
                {
                    if (muroAliado == null) return;
                    if (muroAliado.IsCollapsed)
                    {
                        if (f.ordenCancelarDemolicion) f.muroAliadoDemolido = true;
                        else
                        {
                            // Voló antes de que cancelaras: se arma otro muro para poder practicar CANCELAR.
                            TutorialLog.Escribir("[EVENTO]", "   el muro voló antes de cancelar: se crea otro");
                            if (balizaMuro != null) { balizaMuro.Quitar(); balizaMuro = null; }
                            muroPractica = null; f.ordenAsaltoDemuele = false; ordenesDeAsalto = 0;
                            CrearMuroDePractica(24f);
                            muroAliado = muroPractica;
                        }
                    }
                    if (ordenesDeAsalto >= 2 && f.ordenCancelarDemolicion) f.asaltoPlanta = true;
                },
                AlSalir = () => { Demolicion.Segundos = Demolicion.SegundosNormales; if (balizaMuro != null) { balizaMuro.Quitar(); balizaMuro = null; } AsegurarComoAsalto(); },
            });

            // 14b (nuevo) ----------------------------------------------
            pasos.Add(new Paso
            {
                Id = "torreta_fija", Titulo = "AMETRALLADORA FIJA", Teclas = "E", Acento = naranja,
                Subs = new[]
                {
                    S("Acercate a la torreta amarilla (4 m)", "Caminá hasta la AMETRALLADORA FIJA marcada con la columna naranja. Es fija: no se lleva.", "Está unos 9 m delante de vos.", () => f.cercaDeLaTorreta, v => f.cercaDeLaTorreta = v,
                      () => $"Acercate a la torreta ({DistanciaATorreta():0} m)"),
                    S("Q → TORRETA FIJA → USAR", "Mirala y mantené [Q]: TORRETA FIJA aparece en dorado. Elegí USAR LA TORRETA: te plantás detrás del arma. Solo girás dentro de un arco y no podés caminar. (En este paso [E] está desactivado para que practiques el radial.)", "Apuntá a la torreta antes de mantener Q; el cartel dorado la marca.", () => f.enTorretaFija, v => f.enTorretaFija = v),
                    S("Dispará una ráfaga", "Dispará con el CLIC IZQUIERDO: la cinta tiene 100 balas. Con el CLIC DERECHO mantenido mirás por la mira.", "Clic izquierdo mantenido.", () => f.disparoTorretaFija, v => f.disparoTorretaFija = v),
                    S("Q → TORRETA FIJA → SALIR", "Mantené [Q] otra vez: estando en la torreta el radial ofrece SALIR DE LA TORRETA. Elegila (volvés a tu arma y a tu lugar).", "TORRETA FIJA; SALIR DE LA TORRETA es la segunda opción.", () => f.salioDeLaTorreta, v => f.salioDeLaTorreta = v),
                },
                AlEntrar = () =>
                {
                    AsegurarComoAsalto();
                    CrearTorretaDePractica();
                    driver.SoloRadial = true;
                },
                Evaluar = () =>
                {
                    if (torretaPractica != null)
                    {
                        if (DistanciaATorreta() <= TorretaFija.AlcanceDeUso) f.cercaDeLaTorreta = true;
                        if (torretaPractica.Ocupante == driver.Brain.Current && driver.Brain.Current != null)
                        {
                            f.enTorretaFija = true; f.cercaDeLaTorreta = true;
                            // Ya adentro, el cartel 3D de la baliza tapa la pantalla: se quita.
                            if (balizaTorreta != null) { balizaTorreta.Quitar(); balizaTorreta = null; }
                        }
                        if (f.enTorretaFija && torretaPractica.Ocupante == null && !driver.EnTorretaFija && f.ordenSalirTorreta) f.salioDeLaTorreta = true;
                    }
                },
                AlSalir = () => { driver.SoloRadial = false; if (driver.EnTorretaFija) driver.SalirDeTorreta(); if (balizaTorreta != null) { balizaTorreta.Quitar(); balizaTorreta = null; } },
            });

            // 14c (nuevo) ----------------------------------------------
            pasos.Add(new Paso
            {
                Id = "modo_dios", Titulo = "MODO DIOS", Teclas = "F4", Acento = dorado,
                Subs = new[]
                {
                    S("F4: activa el modo dios", "Apretá [F4]: NADIE de tu bando recibe daño (ni vos, ni tus aliados, ni tu tanque). Abajo aparece el cartel dorado. Sirve para probar y para practicar.", "Tecla F4, arriba del teclado.", () => f.modoDiosOn, v => f.modoDiosOn = v),
                    S("F4 otra vez: lo apagás", "Apretá [F4] de nuevo para apagarlo y volver al daño normal.", "Tecla F4.", () => f.modoDiosOff, v => f.modoDiosOff = v),
                },
                Evaluar = () =>
                {
                    if (ModoDios.Activo) f.modoDiosOn = true;
                    else if (f.modoDiosOn) f.modoDiosOff = true;
                },
                AlSalir = () => ModoDios.Poner(false),
            });

            // 12 ------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "entrar_tanque", Titulo = "ENTRAR AL TANQUE (RADIAL)", Teclas = "Q", Acento = naranja,
                Subs = new[]
                {
                    S("Caminá hasta el tanque (columna naranja)", "Caminá hasta el TANQUE marcado con la columna naranja (W A S D).", "Está al norte, al final del camino de tierra.", () => f.cercaDelTanque, v => f.cercaDelTanque = v,
                      () => $"Caminá hasta el tanque ({DistanciaAlTanque():0} m)"),
                    S("Q → TANQUE → SUBIRME YO", "Estás cerca. MIRÁ al tanque y mantené [Q]: TANQUE aparece en dorado; elegí SUBIRME YO (la cuarta opción). (En este paso [E] está desactivado para que practiques el radial.)", "Apuntá al tanque antes de mantener Q. Hay que estar a menos de 7 m.", () => f.dentroDelTanque, v => f.dentroDelTanque = v),
                },
                AlEntrar = () =>
                {
                    driver.SoloRadial = true;
                    if (driver.Vehicle != null)
                        balizaTanque = TutorialBeacon.Crear("TANQUE", naranja, driver.Vehicle.transform.position, driver.Vehicle.transform, 2.2f, 14f);
                    // R19 (punto 7, A3): el anillo del piso con el radio REAL del radial (7 m); el aro de la baliza se oculta para no encimar dos marcas.
                    MostrarAnilloDelTanque(RadioDelRadialAlTanque, CartelDelTanqueCompleto);
                },
                Evaluar = () =>
                {
                    if (driver.Vehicle == null) return;
                    if (DistanciaAlTanque() <= 6.5f) f.cercaDelTanque = true;
                    if (driver.Vehicle.PlayerAboard) { f.dentroDelTanque = true; f.cercaDelTanque = true; }
                },
                AlSalir = () => { driver.SoloRadial = false; OcultarAnilloDelTanque(); if (balizaTanque != null) { balizaTanque.Quitar(); balizaTanque = null; } },
            });

            // 13 ------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "aliados_tanque", Titulo = "ALIADOS AL TANQUE (RADIAL)", Teclas = "Q", Acento = naranja,
                Subs = new[]
                {
                    S("Q → TANQUE → SUBIR TODOS", "Mantené [Q]: estando en el tanque, TANQUE aparece en dorado. Elegí SUBIR TODOS: tus aliados corren al tanque.", "TANQUE (dorado); SUBIR TODOS es la primera opción.", () => f.ordenDeSubir, v => f.ordenDeSubir = v),
                    S("Esperá a que suban los 2", "Tus aliados corren al tanque y se sientan. Esperá a que estén adentro.", "Si uno está lejos tarda un poco: caminan hasta el tanque.", () => f.aliadosABordo, v => f.aliadosABordo = v,
                      () => $"Los 2 aliados a bordo ({ABordo()}/{aliados.Count})"),
                },
                Evaluar = () =>
                {
                    var v = driver.Vehicle; if (v == null) return;
                    if (aliados.Count == 0) return;
                    bool algunoEnCamino = false;
                    foreach (var a in aliados) if (a != null && (a.Brain.MountTargetVehicle == v || v.RoleOf(a) != null)) algunoEnCamino = true;
                    if (algunoEnCamino) f.ordenDeSubir = true;
                    if (ABordo() >= aliados.Count) f.aliadosABordo = true;
                },
            });

            // 14 ------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "torreta", Titulo = "CAMBIAR A LA TORRETA", Teclas = "2", Acento = naranja,
                Subs = new[]
                {
                    S("Presioná 2: pasás al cañón", "Presioná [2]: pasás al CAÑÓN. Si el puesto está ocupado, INTERCAMBIÁS con quien lo ocupa.", "1 conductor · 2 cañón · 3 metralleta · 4 pasajero.", () => f.enLaTorreta, v => f.enLaTorreta = v),
                },
                Evaluar = () => { if (driver.CurrentSeat == VehicleSeatRole.Gunner) f.enLaTorreta = true; },
            });

            // 14d (nuevo) ----------------------------------------------
            var tMetra = new float[] { -1f };
            pasos.Add(new Paso
            {
                Id = "mira_tanque", Titulo = "MIRA DEL CAÑÓN Y LA METRALLETA", Teclas = "RMB", Acento = naranja,
                Subs = new[]
                {
                    S("Clic derecho: mirás por la mira del cañón", (ModoSimple ? "Primero apretá [2] para sentarte en el CAÑÓN. " : "") + "Con el CLIC DERECHO mirás por el PERISCOPIO del cañón (en la Operación la mira ya viene puesta y [CLIC DERECHO] ALTERNA la mira; acá se mantiene): ventana rectangular con escala de distancia y escalera de elevación (no es la mira de a pie). El cañón gira lento hacia donde apuntás.", (ModoSimple ? "Apretá [2] (asiento del cañón) y mantené el botón derecho." : "Mantené el botón derecho estando en el asiento del cañón [2]."), () => f.miraDelCanon, v => f.miraDelCanon = v),
                    S("[3] la metralleta: mirilla normal", "Soltá, apretá [3]: la METRALLETA va en el puesto alto del tanque y usa la MIRILLA NORMAL, igual que las torretas fijas (sin zoom ni periscopio). Apuntá con el mouse y mantené el CLIC IZQUIERDO para ráfagas.", "El [3] cambia de asiento; la metralleta no lleva mira óptica.", () => f.miraDeMetralleta, v => f.miraDeMetralleta = v),
                    S("Soltá y volvé al cañón [2]", "Soltá el clic derecho y apretá [2]: la cámara vuelve a la tercera persona.", "Soltá el botón derecho y apretá 2.", () => f.sueltaMiraTanque, v => f.sueltaMiraTanque = v),
                },
                Evaluar = () =>
                {
                    bool enCanon = driver.CurrentSeat == VehicleSeatRole.Gunner;
                    bool enMetra = driver.CurrentSeat == VehicleSeatRole.Passenger1;
                    if (enCanon && driver.Rig.EstaConZoom && driver.Rig.AdsBlend > 0.9f) f.miraDelCanon = true;
                    // Ronda 12: la metralleta ya no hace zoom; alcanza con sentarse en su puesto y mirar con la mirilla normal un momento.
                    if (!enMetra) tMetra[0] = -1f; else if (tMetra[0] < 0f) tMetra[0] = Time.time;
                    if (f.miraDelCanon && enMetra && !driver.Rig.EstaConZoom && tMetra[0] >= 0f && Time.time - tMetra[0] > 1.2f) f.miraDeMetralleta = true;
                    if (f.miraDeMetralleta && enCanon && !driver.Rig.EstaConZoom) f.sueltaMiraTanque = true;
                },
            });

            // 15 ------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "avanzar_disparar", Titulo = "AVANZAR Y DISPARAR", Teclas = "Q LMB", Acento = new Color(1f, 0.45f, 0.35f),
                Subs = new[]
                {
                    S("Q → TANQUE → TANQUE ALLÍ: avanza", "Mirá al SUELO, adelante en el camino. Mantené [Q], elegí TANQUE y seguí hasta TANQUE ALLÍ: un aliado conduce hasta ahí.", "Bajá la mira hasta ver el suelo delante del tanque. TANQUE ALLÍ es la tercera opción. El tanque APLASTA los obstáculos y los enemigos que se le cruzan.", () => f.ordenDeAvanzar, v => f.ordenDeAvanzar = v),
                    S("Dispará el cañón (clic izquierdo)", "¡Vienen enemigos! Apuntá el cañón con el mouse y dispará con el CLIC IZQUIERDO.", "Mové el mouse para apuntar el cañón hacia los soldados rojos y hacé clic izquierdo.", () => f.disparoCanon, v => f.disparoCanon = v),
                    S("Derribá a los enemigos que se acercan", "Seguí disparando: hay que derribar a 3 enemigos. (La metralleta de un aliado también ayuda.)", "Apuntá el cañón a los soldados rojos que se acercan y dispará.", () => f.enemigosEliminados, v => f.enemigosEliminados = v,
                      () => $"Derribá 3 enemigos que se acercan ({Mathf.Min(bajasTotales, BajasNecesarias)}/{BajasNecesarias})"),
                },
                AlEntrar = () =>
                {
                    tanquePosInicio = driver.Vehicle != null ? driver.Vehicle.transform.position : Vector3.zero;
                    // Los aliados a bordo no le roban las bajas al jugador.
                    PostureDeAliados(CombatStance.AltoElFuego);
                    LanzarOlaA();
                    if (driver.Vehicle != null)
                        AlertQueueSafe("¡ENEMIGOS AL FRENTE!");
                },
                Evaluar = () =>
                {
                    var v = driver.Vehicle; if (v == null) return;
                    if ((v.transform.position - tanquePosInicio).sqrMagnitude > 36f) f.ordenDeAvanzar = true;
                    // El disparo del cañon se detecta por su enfriamiento (una vez que sale el proyectil, baja de 1).
                    var canon = Canon();
                    if (canon != null)
                    {
                        float cd = canon.CooldownFraction01;
                        if (driver.CurrentSeat == VehicleSeatRole.Gunner && ultimoCd >= 0.99f && cd < 0.95f) f.disparoCanon = true;
                        ultimoCd = cd;
                    }
                    if (bajasTotales >= BajasNecesarias) f.enemigosEliminados = true;
                    else RellenarOlaA();
                },
            });

            // 16 ------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "final", Titulo = "LLEGAR AL FINAL", Teclas = "Q", Acento = dorado,
                Subs = new[]
                {
                    S("Llegá a la meta dorada", "Seguí mandando el tanque con [Q] → TANQUE → TANQUE ALLÍ hasta la META DORADA, al final del camino.", "Apuntá al suelo, cerca de la baliza dorada, y usá el radial.", () => f.llegoAlFinal, v => f.llegoAlFinal = v,
                      () => $"Llegá a la meta dorada ({DistanciaAMeta():0} m)"),
                },
                AlEntrar = () =>
                {
                    if (meta != null) balizaMeta = TutorialBeacon.Crear("META", dorado, meta.position, null, 4f, 22f);
                },
                Evaluar = () =>
                {
                    var v = driver.Vehicle; if (v == null || meta == null) return;
                    if (!olaBLanzada && v.transform.position.z > meta.position.z - 34f) LanzarOlaB();
                    if (DistanciaAMeta() <= 9f) f.llegoAlFinal = true;
                },
                AlSalir = () => { if (balizaMeta != null) { balizaMeta.Quitar(); balizaMeta = null; } },
            });

            // 16b (ronda 7) --------------------------------------------
            pasos.Add(new Paso
            {
                Id = "bajar_tanque", Titulo = "BAJAR DEL TANQUE (RADIAL)", Teclas = "Q", Acento = naranja,
                Subs = new[]
                {
                    S("Q → TANQUE → BAJAR TODOS", "Llegaste. Mantené [Q]: TANQUE aparece en dorado. Elegí BAJAR TODOS (la segunda opción): tus aliados bajan del tanque (vos te quedás).", "TANQUE (dorado); BAJAR TODOS es la segunda opción.", () => f.ordenBajarTodos, v => f.ordenBajarTodos = v),
                    S("Los aliados bajan", "Esperá a que los 2 aliados salgan del tanque.", "Tardan un instante en bajar.", () => f.todosAbajo, v => f.todosAbajo = v),
                    S("Q → TANQUE → BAJARME YO", "Ahora vos: mantené [Q], TANQUE y BAJARME YO (la última opción). (En este paso [E] está desactivado para que practiques el radial.)", "TANQUE (dorado); BAJARME YO es la última opción.", () => f.ordenBajarme, v => f.ordenBajarme = v),
                },
                AlEntrar = () => { ArmarAliados(); driver.SoloRadial = true; },
                Evaluar = () =>
                {
                    var v = driver.Vehicle; if (v == null) return;
                    // Sin aliados a bordo BAJAR TODOS no se ofrece: no hay nada que practicar ahi y no se traba.
                    if (!f.ordenBajarTodos && ABordo() == 0 && Time.time - tPaso > 3f) { f.ordenBajarTodos = true; f.todosAbajo = true; }
                    if (f.ordenBajarTodos && ABordo() == 0) f.todosAbajo = true;
                },
                AlSalir = () => { driver.SoloRadial = false; },
            });

            // 17 ------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "victoria", Titulo = "¡TUTORIAL COMPLETADO!", Teclas = "", Acento = dorado, OcultarSubs = true,
                Subs = new Sub[0],
                MensajeVivo = () => "Aprendiste a moverte, correr y saltar, las armas con su mira y su sonido, el cuchillo, las granadas y las cajas de suministros, y TODOS los comandos del radial: ir allí, atacar, cubrirse, formaciones, curar, reanimar, poner bombas, la ametralladora fija, poseer y el tanque. ¡Buena suerte, comandante!",
                AlEntrar = () =>
                {
                    f.victoria = true;
                    victoria = VictoriaTutorial.Iniciar(this, meta != null ? meta.position : driver.Vehicle.transform.position);
                },
            });
        }

        // ===============================================================
        // Helpers de estado
        // ===============================================================
        float Yaw() => driver.Rig.Cam != null ? driver.Rig.Cam.transform.eulerAngles.y : 0f;

        void ArmarAliados()
        {
            aliados.Clear();
            foreach (var s in driver.Squad)
                if (s != null && s != driver.Brain.Current && s.Health.IsAlive) aliados.Add(s);
        }

        int Seleccionados()
        {
            if (driver.Selection == null) return 0;
            int n = 0;
            foreach (var a in aliados)
                foreach (var s in driver.Selection.Selected) if (s == a) { n++; break; }
            return n;
        }

        int Siguiendo()
        {
            int n = 0;
            foreach (var a in aliados)
                if (a != null && a.Health.IsAlive && a.Brain.State == AiState.Follow) n++;
            return n;
        }

        int ABordo()
        {
            var v = driver.Vehicle; if (v == null) return 0;
            int n = 0;
            foreach (var a in aliados) if (a != null && v.RoleOf(a) != null && !v.IsMountAnimating(a)) n++;
            return n;
        }

        float DistanciaAlTanque()
        {
            if (driver.Vehicle == null || driver.Brain.Current == null) return 999f;
            return Vector3.Distance(driver.Brain.Current.transform.position, driver.Vehicle.transform.position);
        }

        float DistanciaAMeta()
        {
            if (driver.Vehicle == null || meta == null) return 999f;
            var a = driver.Vehicle.transform.position; var b = meta.position;
            a.y = b.y = 0f;
            return Vector3.Distance(a, b);
        }

        TurretWeapon Canon()
        {
            if (driver == null || driver.Vehicle == null) return null;
            foreach (var t in driver.Vehicle.GetComponentsInChildren<TurretWeapon>(true))
                if (t.name == "TurretPivot") return t;
            return null;
        }

        void QuitarBalizasDeDisparo()
        {
            foreach (var b in new[] { balizaDummy, balizaPared, balizaDestruible }) if (b != null) b.Quitar();
            balizaDummy = balizaPared = balizaDestruible = null;
        }

        void QuitarBalizasDeAliados()
        {
            foreach (var b in balizasAliados) if (b != null) b.Quitar();
            balizasAliados.Clear();
        }

        int QuietosContados()
        {
            int n = 0;
            foreach (var a in aliados) if (a != null && a.Health.IsAlive && a.Brain.Quieto) n++;
            return n;
        }

        int EnCobertura()
        {
            int n = 0;
            foreach (var a in aliados) if (a != null && a.Health.IsAlive && a.Brain.EnCobertura) n++;
            return n;
        }

        int CubriendoseEnCamino()
        {
            int n = 0;
            foreach (var a in aliados) if (a != null && a.Health.IsAlive && a.Brain.YendoACobertura) n++;
            return n;
        }

        int VidaPropia()
        {
            var yo = driver.Brain.Current;
            return yo != null ? Mathf.RoundToInt(100f * yo.Health.Current / Mathf.Max(1, yo.Health.MaxHealth)) : 0;
        }

        int VidaDelHerido() => herido != null ? Mathf.RoundToInt(100f * herido.Health.Current / Mathf.Max(1, herido.Health.MaxHealth)) : 0;

        // El paso de curar y el de demoler los hace el soldado de ASALTO (el jugador vuelve a ser el).
        void AsegurarComoAsalto()
        {
            if (driver.Brain.Current != null && driver.Brain.Current.Role == RoleType.Assault) return;
            foreach (var s in driver.Squad)
                if (s != null && s.Role == RoleType.Assault && s.Health.IsAlive) { driver.TryPossess(s); break; }
        }

        // true si los dos sacos de practica (y el lugar donde se paran los aliados) caben sin tocar edificios ni otros obstaculos.
        static bool CoberturasLibres(Vector3 desde, Vector3 frente)
        {
            var lado = Vector3.Cross(Vector3.up, frente);
            for (int i = 0; i < 2; i++)
            {
                var centro = desde + frente * 14f + lado * (i == 0 ? -4f : 4f);
                centro.y = 1f;
                foreach (var col in Physics.OverlapBox(centro, new Vector3(3f, 0.4f, 2.2f), Quaternion.LookRotation(frente), ~0, QueryTriggerInteraction.Ignore))
                {
                    if (col == null || col.name == "Ground" || col.name == "Terrain" || col.bounds.max.y < 0.5f) continue;
                    if (col.GetComponentInParent<Soldier>() != null) continue;
                    return false;
                }
            }
            return true;
        }

        // Dos coberturas de sacos a 14 m adelante (para el paso de cubrirse).
        readonly List<GameObject> coberturasPractica = new List<GameObject>();
        readonly List<TutorialBeacon> balizasCobertura = new List<TutorialBeacon>();
        void CrearCoberturasDePractica()
        {
            QuitarCoberturasDePractica();
            var yo = driver.Brain.Current; if (yo == null || driver.Rig.Cam == null) return;
            var frente = Vector3.ProjectOnPlane(driver.Rig.Cam.transform.forward, Vector3.up).normalized;
            // Si hacia donde mira el jugador los sacos quedarian pegados a un edificio (o encima de algo), los aliados no pueden
            // llegar ("destino bloqueado"): se prueba girar la direccion de a 25 grados hasta encontrar un lugar libre.
            foreach (var grados in new[] { 0f, 25f, -25f, 50f, -50f, 75f, -75f, 100f, -100f, 125f, -125f, 150f, -150f, 180f })
            {
                var probar = Quaternion.Euler(0f, grados, 0f) * frente;
                if (CoberturasLibres(yo.transform.position, probar)) { frente = probar; break; }
            }
            var lado = Vector3.Cross(Vector3.up, frente);
            for (int i = 0; i < 2; i++)
            {
                var c = GameObject.CreatePrimitive(PrimitiveType.Cube);
                c.name = "Tut_Cobertura_" + (i + 1);
                c.transform.position = yo.transform.position + frente * 14f + lado * (i == 0 ? -4f : 4f);
                c.transform.position = new Vector3(c.transform.position.x, 0.6f, c.transform.position.z);
                c.transform.localScale = new Vector3(3f, 1.2f, 1f);
                c.transform.rotation = Quaternion.LookRotation(frente);
                c.GetComponent<MeshRenderer>().sharedMaterial = SP.Presentation.SafeMaterial.Create(new Color(0.78f, 0.66f, 0.42f));
                c.AddComponent<ObstacleMarker>();
                coberturasPractica.Add(c);
                balizasCobertura.Add(TutorialBeacon.Crear("COBERTURA", naranja_, c.transform.position, null, 1.2f, 6f));
            }
            SP.Core.Coberturas.Registrar();
        }

        void QuitarCoberturasDePractica()
        {
            foreach (var c in coberturasPractica) if (c != null) Destroy(c);
            coberturasPractica.Clear();
            foreach (var b in balizasCobertura) if (b != null) b.Quitar();
            balizasCobertura.Clear();
            if (Application.isPlaying) SP.Core.Coberturas.Registrar();
        }

        static readonly Color naranja_ = new Color(1f, 0.66f, 0.25f);
        float tCorriendo;

        // Ronda 7: estado de los pasos nuevos.
        bool saltoVisto;
        WeaponKind armaInicial;
        readonly HashSet<WeaponKind> armasVistas = new HashSet<WeaponKind>();
        Soldier enemigoCuchillo, enemigoGranada, enemigoAtaque;
        CajaDeSuministros cajaTutorial; TutorialBeacon balizaCaja; int suministrosBase;
        TutorialBeacon balizaCuchillo, balizaGranada, balizaAtaque, balizaPunto;
        int ordenesDeAsalto;
        ObstacleMarker muroAliado;

        // Punto a "distancia" del jugador, lo mas cerca posible de la direccion pedida, con linea de vista LIBRE
        // (sin muros ni cajas en el medio). Prueba abanicos de 25 grados a cada lado.
        Vector3 PuntoConVista(Vector3 desde, Vector3 dirPreferida, float distancia, float desplazamientoLateral = 0f)
        {
            dirPreferida.y = 0f; dirPreferida.Normalize();
            var ojos = desde + Vector3.up * 1.2f;
            float[] angulos = { 0f, 25f, -25f, 50f, -50f, 75f, -75f, 100f, -100f, 130f, -130f, 180f };
            foreach (var a in angulos)
            {
                var dir = Quaternion.Euler(0f, a, 0f) * dirPreferida;
                var lado = Vector3.Cross(Vector3.up, dir);
                var p = desde + dir * distancia + lado * desplazamientoLateral;
                var objetivo = new Vector3(p.x, 1.2f, p.z);
                if (!Physics.Linecast(ojos, objetivo, out var golpe, ~0, QueryTriggerInteraction.Ignore)) return p;
                if (golpe.collider != null && golpe.collider.GetComponentInParent<Soldier>() != null) return p;
            }
            // Ningun angulo tiene linea de vista a esa distancia (patio chico, muros): se acerca el punto en vez de
            // poner al blanco detras de una pared, donde el jugador no lo veria.
            foreach (var factor in new[] { 0.7f, 0.5f, 0.35f })
                foreach (var a in angulos)
                {
                    var dir = Quaternion.Euler(0f, a, 0f) * dirPreferida;
                    var lado = Vector3.Cross(Vector3.up, dir);
                    var p = desde + dir * distancia * factor + lado * desplazamientoLateral * factor;
                    var objetivo = new Vector3(p.x, 1.2f, p.z);
                    if (!Physics.Linecast(ojos, objetivo, out var golpe, ~0, QueryTriggerInteraction.Ignore)) return p;
                    if (golpe.collider != null && golpe.collider.GetComponentInParent<Soldier>() != null) return p;
                }
            TutorialLog.Escribir("[AVISO]", "PuntoConVista: sin linea de vista libre a ninguna distancia; se usa la direccion pedida");
            return desde + dirPreferida * distancia;
        }

        // Bug #19 (14/12): "los enemigos tienen demasiada vida". En el tutorial los enemigos nacen con 180 (el prefab del nivel): con el cañon (45 de daño con
        // caida hasta 0,3 en el borde) o el fusil hacian falta varios golpes. Con esta vida un cañonazo cercano los mata y salen despedidos (RagdollDeExplosion).
        public const int VidaDeEnemigoDePractica = 24;
        public static void PonerVidaDePractica(Soldier s)
        {
            if (s == null || s.Health == null) return;
            s.Health.Initialize(s.Id, VidaDeEnemigoDePractica);
        }

        // Un enemigo de practica: quieto y sin disparar (se queda de blanco). No entra en las olas del tanque.
        Soldier CrearEnemigoDePractica(string nombre, Vector3 pos, Vector3 miraHacia)
        {
            if (prefabEnemigo == null) return null;
            pos.y = 0.8f;
            var dir = miraHacia - pos; dir.y = 0f;
            var s = SP.Tropa.FabricaDeSoldados.Clonar(prefabEnemigo, pos, dir.sqrMagnitude > 0.01f ? Quaternion.LookRotation(dir) : Quaternion.identity, nombre);
            if (s == null) return null;
            PonerVidaDePractica(s);
            var ai = s.GetComponent<AiBrain>();
            if (ai != null) { ai.SetPatrolWaypoints(null); ai.Stance = CombatStance.AltoElFuego; }
            return s;
        }

        Vector3 FrenteDelJugador()
        {
            var f = driver.Rig.Cam != null ? Vector3.ProjectOnPlane(driver.Rig.Cam.transform.forward, Vector3.up).normalized : Vector3.forward;
            return f.sqrMagnitude < 0.01f ? Vector3.forward : f;
        }

        // A01 (punto 8): 40 s quietos tirando tajos al aire. A los 2 s se empuja al enemigo de practica hacia el jugador (desde ahi su
        // IA entra en ataque y se le viene encima, sin disparar), y cuando
        // esta cerca el panel se hace translucido para no taparlo.
        public const float DistanciaDeAtaqueDePractica = 1.6f, DistanciaPanelCompacto = 7f, FraccionDeMarchaDePractica = 0.07f, EsperaAntesDeAcercarse = 2f;
        float acercarseDesde;

        void AcercarEnemigoDelCuchillo()
        {
            var yo = driver.Brain.Current;
            bool vivo = enemigoCuchillo != null && enemigoCuchillo.Health.IsAlive;
            float d = vivo && yo != null ? Vector3.Distance(yo.transform.position, enemigoCuchillo.transform.position) : float.MaxValue;
            if (ui != null) ui.Compacto = d < DistanciaPanelCompacto;
            if (!vivo || yo == null || d > 20f || driver.Rig.Mode != ControlMode.Fps) return;
            if (Time.time < acercarseDesde) return;   // primero se lo ve quieto y se lee la consigna
            var motor = enemigoCuchillo.GetComponent<SoldierMotor>();
            if (motor != null) motor.MoveTowards(yo.transform.position, DistanciaDeAtaqueDePractica, Time.deltaTime * FraccionDeMarchaDePractica);
        }

        void QuitarEnemigoDePractica(ref Soldier s, ref TutorialBeacon baliza)
        {
            if (baliza != null) { baliza.Quitar(); baliza = null; }
            if (s != null && s.Health != null && s.Health.IsAlive) Destroy(s.gameObject);
            s = null;
        }

        // Para "bomba del aliado": el jugador pasa a un soldado que NO es de asalto y el asalto queda de aliado.
        void AsegurarComoNoAsalto()
        {
            if (driver.Brain.Current != null && driver.Brain.Current.Role != RoleType.Assault) return;
            foreach (var s in driver.Squad)
                if (s != null && s.Role != RoleType.Assault && s.Health.IsAlive) { driver.TryPossess(s); break; }
        }

        // Una ametralladora fija de practica 9 m adelante: base baja, tripode y canon.
        TorretaFija torretaPractica;
        TutorialBeacon balizaTorreta;
        float DistanciaATorreta()
        {
            if (torretaPractica == null || driver.Brain.Current == null) return 999f;
            var v = torretaPractica.transform.position - driver.Brain.Current.transform.position; v.y = 0f;
            return v.magnitude;
        }

        void CrearTorretaDePractica()
        {
            if (torretaPractica != null) return;
            var yo = driver.Brain.Current; if (yo == null || driver.Rig.Cam == null) return;
            var frente = Vector3.ProjectOnPlane(driver.Rig.Cam.transform.forward, Vector3.up).normalized;
            var raiz = new GameObject("Tut_TorretaFija");
            var pos = yo.transform.position + frente * 9f;
            raiz.transform.position = new Vector3(pos.x, 0.5f, pos.z);
            raiz.transform.rotation = Quaternion.LookRotation(frente);
            var gris = SP.Presentation.SafeMaterial.Create(new Color(0.34f, 0.36f, 0.34f));
            var negro = SP.Presentation.SafeMaterial.Create(new Color(0.08f, 0.09f, 0.1f));

            var baseGO = GameObject.CreatePrimitive(PrimitiveType.Cube);
            baseGO.name = "Base"; SP.Core.Decorado.SinColision(baseGO.GetComponent<Collider>());
            baseGO.transform.SetParent(raiz.transform, false);
            baseGO.transform.localPosition = new Vector3(0f, -0.25f, 0f);
            baseGO.transform.localScale = new Vector3(2.6f, 0.5f, 2.6f);
            baseGO.GetComponent<MeshRenderer>().sharedMaterial = gris;

            var tripode = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            tripode.name = "Tripode"; SP.Core.Decorado.SinColision(tripode.GetComponent<Collider>());
            tripode.transform.SetParent(raiz.transform, false);
            tripode.transform.localPosition = new Vector3(0f, 0.35f, 0f);
            tripode.transform.localScale = new Vector3(0.18f, 0.35f, 0.18f);
            tripode.GetComponent<MeshRenderer>().sharedMaterial = negro;

            var canon = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            canon.name = "Canon"; SP.Core.Decorado.SinColision(canon.GetComponent<Collider>());
            canon.transform.SetParent(raiz.transform, false);
            canon.transform.localPosition = new Vector3(0f, 0.75f, 0.55f);
            canon.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            canon.transform.localScale = new Vector3(0.12f, 0.6f, 0.12f);
            canon.GetComponent<MeshRenderer>().sharedMaterial = negro;

            torretaPractica = TorretaFija.Instalar(raiz);
            balizaTorreta = TutorialBeacon.Crear("AMETRALLADORA FIJA", naranja_, raiz.transform.position, null, 1.6f, 10f);
        }

        // Categoria/opcion del radial que el paso actual pide elegir: se dibuja latiendo en celeste.
        void AplicarPistaDeRadial(Paso p)
        {
            int cat = -1, opc = -1;
            var f = Flags;
            switch (p.Id)
            {
                case "cambiar": cat = SP.UI.MenuDeOrdenes.Poseer; opc = 4; break;
                case "seguir": cat = SP.UI.MenuDeOrdenes.Posicion; opc = f.ordenDeSeguir ? 0 : 1; break;
                case "cubrirse": cat = SP.UI.MenuDeOrdenes.Cubrirse; opc = 0; break;
                case "curar": cat = SP.UI.MenuDeOrdenes.Curar; opc = 2; break;
                case "reanimar": cat = SP.UI.MenuDeOrdenes.Curar; opc = 3; break;
                case "demoler": cat = SP.UI.MenuDeOrdenes.Demoler; opc = 1; break;
                case "torreta_fija": cat = SP.UI.MenuDeOrdenes.Torreta; opc = f.enTorretaFija ? 1 : 0; break;
                case "entrar_tanque": cat = SP.UI.MenuDeOrdenes.Tanque; opc = 3; break;
                case "ir_atacar": cat = f.ordenIrAlli ? SP.UI.MenuDeOrdenes.Atacar : SP.UI.MenuDeOrdenes.IrAlli; opc = 0; break;
                case "formaciones": cat = SP.UI.MenuDeOrdenes.Posicion; opc = !f.ordenLinea ? 2 : !f.ordenCuna ? 3 : 4; break;
                case "curarme": cat = SP.UI.MenuDeOrdenes.Curar; opc = 0; break;
                case "bomba_aliado":
                    cat = SP.UI.MenuDeOrdenes.Demoler;
                    opc = !f.ordenAsaltoDemuele ? 0 : !f.ordenCancelarDemolicion ? 2 : 0;
                    break;
                case "bajar_tanque": cat = SP.UI.MenuDeOrdenes.Tanque; opc = !f.ordenBajarTodos ? 1 : 4; break;
                case "aliados_tanque": cat = SP.UI.MenuDeOrdenes.Tanque; opc = 0; break;
                case "avanzar_disparar":
                case "final": cat = SP.UI.MenuDeOrdenes.Tanque; opc = 2; break;
            }
            SP.UI.MenuDeOrdenes.PonerPista(cat, opc);
        }
        Soldier herido;
        ObstacleMarker muroPractica;
        TutorialBeacon balizaMuro;

        // Un bloque demolible a unos 5 m adelante (Ronda 11: el alcance de la carga es 4,5 m) (para el paso de demoler).
        void CrearMuroDePractica(float distancia = 4.8f)
        {
            if (muroPractica != null) return;
            var yo = driver.Brain.Current; if (yo == null || driver.Rig.Cam == null) return;
            var frente = Vector3.ProjectOnPlane(driver.Rig.Cam.transform.forward, Vector3.up).normalized;
            var c = GameObject.CreatePrimitive(PrimitiveType.Cube);
            c.name = "Tut_MuroDemolible";
            c.transform.position = yo.transform.position + frente * distancia;
            c.transform.position = new Vector3(c.transform.position.x, 1.25f, c.transform.position.z);
            c.transform.localScale = new Vector3(5f, 2.5f, 1.2f);
            c.transform.rotation = Quaternion.LookRotation(frente);
            c.GetComponent<MeshRenderer>().sharedMaterial = SP.Presentation.SafeMaterial.Create(new Color(0.62f, 0.62f, 0.66f));
            muroPractica = c.AddComponent<ObstacleMarker>();
            balizaMuro = TutorialBeacon.Crear("MURO · DEMOLER", naranja_, c.transform.position, null, 1.4f, 8f);
        }

        static void AlertQueueSafe(string texto)
            => SP.UI.AlertQueue.Push(texto, SP.UI.AlertPriority.Alta, 2.2f);

        // ===============================================================
        // Eventos del juego
        // ===============================================================
        void AlMorir(EntityDiedEvent e)
        {
            if (dummy != null && e.ActorId == dummy.Id) Flags.disparoEnemigo = true;
            if (idsOlaA.Contains(e.ActorId))
            {
                muertosOlaA++; bajas++; bajasTotales++;
                var muerto = ActorRegistry.FindById(e.ActorId);
                string nombreMuerto = muerto != null ? muerto.name : "?";
                TutorialLog.Escribir("[EVENTO]", $"   enemigo derribado {bajasTotales}/{BajasNecesarias}: {nombreMuerto}");
            }
            else if (idsOlaB.Contains(e.ActorId)) bajas++;
        }

        void AlOrdenDeMover(MoveOrderIssuedEvent e)
        {
            var p = PasoActual; if (p == null) return;
            if (p.Id == "rts" && driver.Rig.Mode == ControlMode.Rts && zonaA != null)
            {
                foreach (var a in aliados)
                    if (a != null && a.Id == e.ActorId)
                    {
                        var d = e.Destination - zonaA.position; d.y = 0f;
                        if (d.magnitude <= 10f) ordenadosARts.Add(a.Id);
                    }
            }
            else if (p.Id == "mover_fps" && driver.Rig.Mode == ControlMode.Fps && e.ActorId == aliadoSeleccionadoId)
                Flags.ordenDeMoverEnFps = true;
        }

        void AlDisparar(ShotFiredEvent e)
        {
            var p = PasoActual; if (p == null || driver.Brain.Current == null) return;
            if (p.Id == "mira" && e.ShooterId == driver.Brain.Current.Id && driver.Rig.EstaConZoom && Flags.apuntaConZoom)
                Flags.disparaConZoom = true;
            if (p.Id == "torreta_fija" && e.ShooterId == driver.Brain.Current.Id && driver.EnTorretaFija)
                Flags.disparoTorretaFija = true;
        }

        void AlTajo(MeleeAttackEvent e)
        {
            var p = PasoActual; if (p == null || p.Id != "cuchillo" || driver.Brain.Current == null || e.AttackerId != driver.Brain.Current.Id) return;
            Flags.tajoAlAire = true;
            if (e.HitSomething) Flags.cuchilladaAcertada = true;
        }

        void AlLanzarGranada(GrenadeThrownEvent e)
        {
            var p = PasoActual; if (p == null || p.Id != "granada" || driver.Brain.Current == null || e.OwnerId != driver.Brain.Current.Id) return;
            Flags.granadaMantenida = true; Flags.granadaLanzada = true;
        }

        void AlExplotarGranada(GrenadeExplodedEvent e)
        {
            var p = PasoActual; if (p == null || p.Id != "granada" || driver.Brain.Current == null || e.OwnerId != driver.Brain.Current.Id) return;
            Flags.granadaExplota = true;
        }

        void AlGolpearObstaculo(ObstacleMarker m, int dano)
        {
            if (m == marcaPared && PasoActual != null && PasoActual.Id == "disparar") Flags.disparoPared = true;
        }

        void AlDerrumbarObstaculo(ObstacleMarker m)
        {
            if (m == marcaDestruible) Flags.disparoDestruible = true;
        }

        // ===============================================================
        // Olas de enemigos (pasos 15 y 16)
        // ===============================================================
        Soldier NuevoEnemigo(string nombre, Vector3 pos)
        {
            if (prefabEnemigo == null) return null;
            var s = SP.Tropa.FabricaDeSoldados.Clonar(prefabEnemigo, pos, Quaternion.Euler(0f, 180f, 0f), nombre);
            if (s == null) return null;
            PonerVidaDePractica(s);
            var ai = s.GetComponent<AiBrain>();
            if (ai != null) ai.SetPatrolWaypoints(null);
            olaViva.Add(s);
            return s;
        }

        void LanzarOlaA()
        {
            var v = driver.Vehicle; if (v == null) return;
            var basePos = v.transform.position + v.transform.forward * 36f;
            for (int i = 0; i < 4; i++)
            {
                var pos = basePos + new Vector3((i - 1.5f) * 4f, 0f, (i % 2) * 5f);
                pos.y = 0.8f;
                var s = NuevoEnemigo("Tut_Enemigo_OlaA_" + (i + 1), pos);
                if (s != null) idsOlaA.Add(s.Id);
            }
            TutorialLog.Escribir("[EVENTO]", $"Ola A: {idsOlaA.Count} enemigos aparecen al frente y avanzan hacia el tanque");
        }

        // Si algo mato a los enemigos y al jugador todavia le faltan bajas, aparecen mas.
        void RellenarOlaA()
        {
            if (Time.time < proximoRelleno) return;
            proximoRelleno = Time.time + 3f;
            int vivos = 0;
            foreach (var s in olaViva) if (s != null && s.Health.IsAlive && idsOlaA.Contains(s.Id)) vivos++;
            int faltan = BajasNecesarias - bajasTotales;
            if (vivos >= faltan) return;
            var v = driver.Vehicle; if (v == null) return;
            var basePos = v.transform.position + v.transform.forward * 30f;
            for (int i = 0; i < faltan - vivos; i++)
            {
                var pos = basePos + new Vector3((i - 0.5f) * 5f, 0f, 0f);
                pos.y = 0.8f;
                var s = NuevoEnemigo("Tut_Enemigo_OlaA_extra" + (idsOlaA.Count + 1), pos);
                if (s != null) idsOlaA.Add(s.Id);
            }
            TutorialLog.Escribir("[EVENTO]", $"Llegan {faltan - vivos} enemigos mas (faltan {faltan} bajas y hay {vivos} vivos)");
        }

        void LanzarOlaB()
        {
            olaBLanzada = true;
            var v = driver.Vehicle; if (v == null) return;
            var basePos = v.transform.position + v.transform.forward * 26f;
            for (int i = 0; i < 3; i++)
            {
                var pos = basePos + new Vector3((i - 1f) * 5f, 0f, (i % 2) * 4f);
                pos.y = 0.8f;
                var s = NuevoEnemigo("Tut_Enemigo_OlaB_" + (i + 1), pos);
                if (s != null) idsOlaB.Add(s.Id);
            }
            AlertQueueSafe("REFUERZOS ENEMIGOS");
            Feedback.Accion(SfxKind.EnemySpotted, "¡REFUERZOS!", v.transform.position, Feedback.Bad, aviso: false, pulso: false, volumen: 0.6f);
            TutorialLog.Escribir("[EVENTO]", $"Ola B: {idsOlaB.Count} enemigos de refuerzo (opcionales)");
        }

        // Los enemigos de las olas siguen al tanque mientras esten vivos.
        void AcosarAlTanque()
        {
            var v = driver.Vehicle; if (v == null) return;
            for (int i = olaViva.Count - 1; i >= 0; i--)
            {
                var s = olaViva[i];
                if (s == null || !s.Health.IsAlive) { olaViva.RemoveAt(i); continue; }
                if (Vector3.Distance(s.transform.position, v.transform.position) > 9f)
                {
                    var ai = s.Brain;
                    if (ai != null && ai.State != AiState.Attack && ai.State != AiState.Chase)
                        ai.IssueMoveOrder(v.transform.position + (s.transform.position - v.transform.position).normalized * 7f);
                }
            }
        }

        // Ayuda: nadie pierde por aprender. El tanque y los soldados se curan.
        // R17b: medido en el paso 33 (log de dano): los 4 enemigos de la ola A le pegan al tanque ~350 de dano por segundo (fusil 25/0,4 s, ametra 13/0,075 s,
        // subfusil 4/0,06 s, 35/0,7 s): el tanque (260) cae en 0,75 s y un soldado (180) en 0,9 s, y el tutorial completo se perdia en el paso 33.
        // Mientras dura una ola, lo que recibe el tanque y la escuadra se reduce; en el resto de los pasos vuelve a x1.
        public const float FactorDeDanoEnLasOlas = 0.1f;
        bool danoReducido;

        void ReducirDanoEnLasOlas(bool en)
        {
            float k = en ? FactorDeDanoEnLasOlas : 1f;
            var vh = driver.Vehicle;
            if (vh != null && vh.Health != null && !Mathf.Approximately(vh.Health.FactorDeDano, k)) vh.Health.FactorDeDano = k;
            if (driver.Squad != null)
                foreach (var s in driver.Squad)
                    if (s != null && s.Health != null && !Mathf.Approximately(s.Health.FactorDeDano, k)) s.Health.FactorDeDano = k;
            danoReducido = en;
        }

        void Protecciones()
        {
            var pa = PasoActual;
            bool enOla = pa != null && (pa.Id == "avanzar_disparar" || pa.Id == "final" || pa.Id == "canon_simple");
            if (enOla || danoReducido) ReducirDanoEnLasOlas(enOla);
            var v = driver.Vehicle;
            if (v != null && v.Health != null && v.Health.IsAlive && v.Health.Current < v.Health.MaxHealth * 0.6f)
                v.Health.Heal(v.Health.MaxHealth / 4);
            foreach (var s in driver.Squad)
                if (s != null && s.Health.IsAlive && s.Health.Current < s.Health.MaxHealth * 0.5f)
                    s.Health.Heal(s.Health.MaxHealth / 3);
        }

        // ===============================================================
        // Maquina de pasos
        // ===============================================================
        void EmpezarPaso(int i)
        {
            Indice = i;
            SP.Metricas.TutorialMedido.Paso(IdDeMetricas, i, pasos.Count);   // fase 3: un evento por paso alcanzado
            var p = pasos[i];
            tPaso = Time.time;
            sinProgreso = 0f;
            pistaMostrada = "";
            pausaActiva = false;
            if (i > PasoGuardado && i < pasos.Count - 1) { PlayerPrefs.SetInt(ClaveProgreso, i); PlayerPrefs.Save(); }
            foreach (var s in p.Subs) s.Hecha = false;
            p.AlEntrar?.Invoke();

            var textos = new string[p.OcultarSubs ? 0 : p.Subs.Length];
            for (int k = 0; k < textos.Length; k++) textos[k] = p.Subs[k].TextoActual;
            ui.MostrarPaso(i, pasos.Count, p.Titulo, textos, p.Teclas, p.Acento);

            TutorialLog.Paso(i, pasos.Count, p.Titulo, $"INICIO · {p.Subs.Length} sub-pasos · teclas: {(string.IsNullOrEmpty(p.Teclas) ? "-" : p.Teclas)}");
            for (int k = 0; k < p.Subs.Length; k++)
                TutorialLog.Escribir($"[PASO {i + 1:00}/{pasos.Count:00} {p.Titulo}]", $"   sub-paso {k + 1}/{p.Subs.Length} PENDIENTE: {p.Subs[k].TextoActual}");

            Feedback.Accion(SfxKind.TutStep, null, null, null, aviso: false, pulso: false, volumen: 0.35f);
        }

        void Update()
        {
            if (driver == null || ui == null || Indice < 0 || Terminado) return;
            var p = pasos[Indice];
            TickAyudas();

            if (Time.time >= proximaCura) { proximaCura = Time.time + 1f; if (p.Id != "curar" && p.Id != "curarme") Protecciones(); }
            if (Time.time >= proximoAcoso) { proximoAcoso = Time.time + 2.2f; AcosarAlTanque(); }

            if (pausaActiva)
            {
                if (Time.time >= pausaHasta) AvanzarDePaso();
                ui.Refrescar(p.MensajeVivo != null && p.Id != "wasd" ? p.MensajeVivo() : "Muy bien. Sigamos...", HechasDe(p), TextosDe(p), "", ProgresoTotal());
                return;
            }

            p.Evaluar?.Invoke();
            AplicarPistaDeRadial(p);

            // Sub-pasos: se notifica cada uno cuando pasa de false a true.
            int hechas = 0;
            for (int k = 0; k < p.Subs.Length; k++)
            {
                var s = p.Subs[k];
                bool v = s.Leer();
                if (v && !s.Hecha)
                {
                    s.Hecha = true;
                    sinProgreso = 0f;
                    pistaMostrada = "";
                    TutorialLog.Sub(Indice, pasos.Count, p.Titulo, k + 1, p.Subs.Length, s.TextoActual);
                    var pos = driver.Brain.Current != null ? driver.Brain.Current.transform.position : Vector3.zero;
                    Feedback.Accion(SfxKind.TutSub, "OK", pos, Feedback.Ok, aviso: false, pulso: false, volumen: 0.45f);
                }
                if (s.Hecha) hechas++;
            }

            sinProgreso += Time.deltaTime;
            string pista = "";
            Sub pendiente = null;
            foreach (var s in p.Subs) if (!s.Hecha) { pendiente = s; break; }
            if (pendiente != null && sinProgreso > SegundosDeAyudaActual && !string.IsNullOrEmpty(pendiente.Pista))
            {
                pista = pendiente.Pista;
                if (pistaMostrada != pista)
                {
                    pistaMostrada = pista;
                    TutorialLog.Escribir($"[PASO {Indice + 1:00}/{pasos.Count:00} {p.Titulo}]", "   " + pista);
                    Feedback.Accion(SfxKind.Select, null, null, null, aviso: false, pulso: false, volumen: 0.3f);
                }
            }

            if (pendiente != null && sinProgreso > SegundosDeAyudaActual)
            {
                var ob = ObjetivoDeAyuda(p);
                string flecha = ob != null && ob.gameObject.activeInHierarchy && driver.Rig.Cam != null
                    ? DireccionHacia(driver.Rig.Cam.transform.position, Yaw(), ob.position) : "";
                pista = (pista.Length > 0 && flecha.Length > 0) ? pista + "  ·  " + flecha : (pista.Length > 0 ? pista : flecha);
            }

            string mensaje = p.MensajeVivo != null ? p.MensajeVivo()
                : pendiente != null ? pendiente.Mensaje : "Paso completo";
            ui.Refrescar(mensaje, HechasDe(p), TextosDe(p), pista, ProgresoTotal());

            if (p.Subs.Length > 0 && hechas == p.Subs.Length) CompletarPaso();
        }

        bool[] HechasDe(Paso p)
        {
            var r = new bool[p.Subs.Length];
            for (int i = 0; i < r.Length; i++) r[i] = p.Subs[i].Hecha;
            return r;
        }

        string[] TextosDe(Paso p)
        {
            if (p.OcultarSubs) return new string[0];
            var r = new string[p.Subs.Length];
            for (int i = 0; i < r.Length; i++) r[i] = p.Subs[i].TextoActual;
            return r;
        }

        float ProgresoTotal()
        {
            if (Indice < 0) return 0f;
            var p = pasos[Indice];
            int h = 0; foreach (var s in p.Subs) if (s.Hecha) h++;
            float frac = p.Subs.Length > 0 ? (float)h / p.Subs.Length : 1f;
            return Mathf.Clamp01((Indice + (pausaActiva ? 1f : frac * 0.9f)) / pasos.Count);
        }

        void CompletarPaso()
        {
            var p = pasos[Indice];
            float dur = Time.time - tPaso;
            duraciones.Add(dur);
            TutorialLog.Paso(Indice, pasos.Count, p.Titulo, $"COMPLETADO en {dur:0.0} s");
            p.AlSalir?.Invoke();
            ui.DestelloDePaso($"PASO {Indice + 1} COMPLETADO", new Color(0.40f, 0.95f, 0.55f));
            Feedback.Accion(SfxKind.TutStep, null, null, null, aviso: false, pulso: false, volumen: 0.7f);
            pausaActiva = true;
            pausaHasta = Time.time + (saltandoHasta > Indice ? 0.05f : pausaEntrePasos);
        }

        void AvanzarDePaso()
        {
            if (Indice + 1 < pasos.Count) EmpezarPaso(Indice + 1);
        }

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
        float avisoRetomarHasta;
        int saltandoHasta = -1;
        public bool Retomando => saltandoHasta > Indice;

        void TickAyudas()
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
        public void RegruparAliados(float distanciaMaxima = 14f)
        {
            if (driver == null || driver.Squad == null || driver.Brain == null || driver.Brain.Current == null) return;
            var yo = driver.Brain.Current;
            int n = 0;
            foreach (var s in driver.Squad)
            {
                if (s == null || s == yo || !s.Health.IsAlive) continue;
                bool enVehiculo = false;
                foreach (var v in Vehicle.Todos) { if (v == null) continue; foreach (var o in v.Occupants) if (o == s) enVehiculo = true; }
                if (enVehiculo) continue;
                var d = s.transform.position - yo.transform.position; d.y = 0f;
                if (d.magnitude <= distanciaMaxima) continue;
                var lado = Vector3.Cross(Vector3.up, FrenteDelJugador());
                var pos = yo.transform.position - FrenteDelJugador() * 2.2f + lado * (n % 2 == 0 ? 1.6f : -1.6f) * (1 + n / 2);
                pos.y = s.transform.position.y;
                s.transform.position = pos;
                if (s.Brain != null) s.Brain.CancelOrder();
                n++;
            }
            if (n > 0) TutorialLog.Escribir("[REGRUPAR]", $"{n} aliado(s) traidos junto al jugador");
        }

        // A que apunta la flecha de ayuda segun el paso (solo los pasos con un blanco concreto).
        Transform ObjetivoDeAyuda(Paso p)
        {
            switch (p.Id)
            {
                case "disparar": case "mira": case "arsenal": return objDummy;
                case "cuchillo": return enemigoCuchillo != null ? enemigoCuchillo.transform : null;
                case "granada": return enemigoGranada != null ? enemigoGranada.transform : null;
                case "ir_atacar": return enemigoAtaque != null ? enemigoAtaque.transform : null;
                case "suministros": return cajaTutorial != null ? cajaTutorial.transform : null;
                case "canon_simple": return EnemigoVivoDeLaOla();
                default: return null;
            }
        }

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
