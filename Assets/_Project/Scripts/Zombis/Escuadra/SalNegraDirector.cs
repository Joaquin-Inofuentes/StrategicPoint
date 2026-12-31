using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using SP.Actors;
using SP.Ai;
using SP.CameraSystem;
using SP.Campana;
using SP.Combat;
using SP.Core;
using SP.Mision;
using SP.Niveles;
using SP.Operacion;
using SP.Player;
using SP.Presentation;
using SP.Red;
using SP.Tropa;
using SP.UI;

namespace SP.Zombis
{
    // SAL NEGRA con tu escuadra: el capitulo (puzles, refugios, director de hordas, cinematicas) sigue en NivelZombi; esto le pone la campana
    // alrededor: soldados, camara, armas, ordenes, cambio de cuerpo, HUD, pausa y resultado. Hereda del mismo director que los demas niveles.
    public sealed partial class SalNegraDirector : DirectorDeNivelBase
    {
        public const int IdDeProgresoDeSalNegra = 3000;
        public static readonly ClaseDeTropa[] Clases = { ClaseDeTropa.Medico, ClaseDeTropa.Fusilero, ClaseDeTropa.Explorador, ClaseDeTropa.Asalto };

        public static SalNegraDirector Activo { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar()
        {
            Activo = null;
            capituloPorRetomar = puntoPorRetomar = 0;
            var args = Environment.GetCommandLineArgs();
            Automatica = Array.IndexOf(args, Argumento) >= 0;
            SinCine = Automatica && Array.IndexOf(args, "-concine") < 0;
        }

        public const string Argumento = "-salnegra";
        public static bool Automatica;        // pruebas: el bot juega con el cuerpo que maneja la persona
        public static bool SinCine;

        public NivelZombi Nivel { get; private set; }
        public CineZombi Cine { get; private set; }
        public HudZombi Hud { get; private set; }
        // Quien maneja la persona de esta maquina: el puesto 0, salvo en el invitado (los puestos los ordena el anfitrion).
        public SupervivienteZombi Yo
        {
            get
            {
                if (!CampanaEnRed.SoyInvitado) return Nivel.Supervivientes[0];
                var s = sistemas.Mando.Brain != null ? sistemas.Mando.Brain.Current : null;
                foreach (var x in Nivel.Supervivientes) if (x.Cuerpo == s) return x;
                return Nivel.Supervivientes[0];
            }
        }
        public MandoDeCompaneros Companeros { get; private set; }

        SistemasDeCampana sistemas;
        Camera camaraDeCine;
        Light linterna;
        AudioSource voz, efectos, alarma, viento;
        readonly HudGuardado hudGuardado = new HudGuardado();
        Func<(string, Action)?> ofertaPrevia;
        bool finalVisto, linternaPrendida = true, empezo;
        float gemido, proximaGuia;
        Vector3 guia;

        protected override string ClaveDeNivel => "SAL" + (Nivel != null ? Nivel.Capitulo : 0);
        protected override int IdDeProgreso => IdDeProgresoDeSalNegra + Nivel.Capitulo;
        protected override bool UsaCaza => false;
        public override string TituloDelObjetivo => MenuZombi.Titulos[Nivel.Capitulo - 1];
        protected override string NotaDeVictoria => $"Infectados abatidos {Nivel.Bajas} · Reanimaciones {Nivel.Reanimados}" + (Nivel.Derrotas > 0 ? $" · Veces que cayó el grupo {Nivel.Derrotas}" : "");

        // Reemplaza al driver viejo antes de que arranque. Null (y sigue el viejo) si faltan los sistemas.
        public static SalNegraDirector Montar(JuegoZombi viejo)
        {
            var escena = viejo.gameObject.scene;
            var sistemas = SistemasDeCampana.Poner(escena);
            if (sistemas == null) return null;
            viejo.enabled = false;
            var go = new GameObject("SalNegraDirector");
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(go, escena);
            go.SetActive(false);
            var d = go.AddComponent<SalNegraDirector>();
            d.Preparar(viejo.Nivel, viejo.Camara, sistemas, Automatica ? 7 : Sesion.Red != null ? Sesion.Red.Semilla : Environment.TickCount & 0x7fffffff);
            go.SetActive(true);
            return d;
        }

        void Preparar(NivelZombi nivel, Camera deCine, SistemasDeCampana s, int semilla)
        {
            Activo = this;
            Nivel = nivel; sistemas = s; camaraDeCine = deCine;
            prefabEnemigo = s.prefabEnemigo;
            Infectado.ComoSoldados = true;
            if (Sesion.Red != null) Sesion.Red.OrdenesDelModo = true;
            Nivel.Reparto = Alistar;
            Nivel.Preparar(semilla);
            Reglas(Nivel);
            MarcarRampas(Nivel);
            Companeros = new MandoDeCompaneros(Nivel, OrdenDeLaPersona, OrdenDeOtro);
            Nivel.Manejo = Companeros;
            var escuadra = new List<Soldier>();
            foreach (var x in Nivel.Supervivientes) escuadra.Add(x.Cuerpo);
            s.Dar(escuadra);
            PrepararCamara();
        }

        // El motor de campana camina en plano: sin la marca, una cuesta es una pared (el techo del archivo, la caja del camion).
        public const float InclinacionMinima = 4f, InclinacionMaxima = 45f;
        public static List<RampaCaminable> MarcarRampas(NivelZombi nivel) => MarcarRampas(nivel.Arena);
        public static List<RampaCaminable> MarcarRampas(Transform arena)
        {
            var l = new List<RampaCaminable>();
            foreach (var c in arena.GetComponentsInChildren<BoxCollider>(true))
            {
                if (c.isTrigger || c.name != "Rampa") continue;
                float grados = Vector3.Angle(c.transform.up, Vector3.up);
                if (grados >= InclinacionMinima && grados <= InclinacionMaxima) l.Add(RampaCaminable.Marcar(c));
            }
            return l;
        }

        SupervivienteZombi Alistar(NivelZombi nivel, int i)
        {
            var s = FabricaDeSoldados.Crear(new PedidoDeSoldado
            {
                Prefab = sistemas.prefabAliado, Padre = nivel.transform, Nombre = $"Soldado_{i + 1}_{NivelZombi.Nombres[i]}", Bando = TeamId.Player,
                Clase = Clases[i], Vida = SupervivienteZombi.VidaMaxima, Punto = nivel.Salidas[i].position, Rumbo = Quaternion.identity, RadioDeMalla = 1f,
            });
            var z = s.gameObject.AddComponent<SupervivienteZombi>();
            z.Jugador = i; z.Nombre = NivelZombi.Nombres[i];
            z.Encarnar(s);
            z.Teletransportar(nivel.Salidas[i].position);
            return z;
        }

        // El ambiente del capitulo lo trae su camara: la del juego lo copia. La vieja queda solo para las cinematicas.
        void PrepararCamara()
        {
            camaraDeCine.gameObject.tag = "Untagged";
            if (camaraDeCine.TryGetComponent<AudioListener>(out var oido)) oido.enabled = false;
            camaraDeCine.enabled = false;
            int mapa = LayerMask.NameToLayer("Minimap");
            if (mapa >= 0) camaraDeCine.cullingMask &= ~(1 << mapa);
            CopiarAmbiente();
            linterna = new GameObject("Linterna").AddComponent<Light>();
            linterna.transform.SetParent(sistemas.Camara.transform, false);
            linterna.type = LightType.Spot; linterna.range = 30f; linterna.spotAngle = 62f; linterna.innerSpotAngle = 30f;
            linterna.intensity = 2.6f; linterna.color = new Color(1f, 0.96f, 0.86f);
        }

        void CopiarAmbiente()
        {
            var c = sistemas.Camara;
            c.clearFlags = camaraDeCine.clearFlags; c.backgroundColor = camaraDeCine.backgroundColor; c.farClipPlane = camaraDeCine.farClipPlane;
        }

        protected override void OnEnable()
        {
            Activo = this;
            ofertaPrevia = GameOutcomeController.OfrecerSiguiente;
            GameOutcomeController.OfrecerSiguiente = Siguiente;
            ModoEnRed.Registrar(this);
            base.OnEnable();
        }

        protected override void OnDisable()
        {
            GameOutcomeController.OfrecerSiguiente = ofertaPrevia;
            ModoEnRed.Quitar(this);
            base.OnDisable();
        }

        void OnDestroy()
        {
            Infectado.ComoSoldados = false;
            if (Sesion.Red != null) Sesion.Red.OrdenesDelModo = false;
            if (Activo == this) Activo = null;
            if (!Victoria) GuardadoZombi.Continuando = true;   // REINICIAR vuelve con lo que se traia del refugio (el menu decide lo suyo)
        }

        (string, Action)? Siguiente()
        {
            int sigue = Nivel.Capitulo + 1;
            if (sigue > ModoZombi.CantidadDeCapitulos || Sesion.EnRed) return null;   // en red el que sigue se elige en la sala
            return ("SIGUIENTE: " + MenuZombi.Titulos[sigue - 1], () => { GuardadoZombi.Continuando = true; SceneLoader.Cargar(ModoZombi.Escena(sigue)); });
        }

        protected override void Start()
        {
            AvisoUnico.Limpiar();   // lo que quedo dicho en el capitulo anterior
            Hud = HudZombi.Crear(camaraDeCine);
            Hud.DejarSoloHistoria();
            voz = Fuente(null); efectos = Fuente(null);
            alarma = Fuente("alarma"); viento = Fuente("viento");
            viento.volume = 0.25f * AudioDirector.GainFor(SfxChannel.Ambient); viento.Play();
            Cine = new CineZombi(Nivel, camaraDeCine, Hud, voz);
            Cine.Termino += AlTerminarCine;
            Nivel.AlAvisar += s => AvisoUnico.Mostrar(s, 3f, new Color(1f, 0.9f, 0.6f), AvisoUnico.PrioridadAlta);
            Nivel.AlSonar += Sonar;
            Nivel.AlAvisar += s => Mandar(AvisoDeTexto, s);
            Nivel.AlSonar += id => Mandar(AvisoDeSonido, id);
            Nivel.AlCambiarDeFase += CambioDeFase;
            for (int i = 0; i < 4; i++) Nivel.Supervivientes[i].Teletransportar(Nivel.Salidas[i].position);   // el arranque comun los apoya sobre lo mas alto
            WeaponHolder.ReservasActivas = !Sesion.EnRed;   // en red cada maquina lleva su arma: sin limite. Solo: las balas se cuidan: hay municion en los refugios
            if (Sesion.TengoAutoridad) { Nivel.Empezar(); GuardadoZombi.AlEmpezar(Nivel); }
            GameLog.Line("[Sal Negra] capitulo " + Nivel.Capitulo + " con la escuadra, semilla " + Nivel.Semilla);
            base.Start();
            if (!SinCine && !Sesion.EnRed && !retomado) Filmar(Nivel.Intro, false);
        }

        void Sonar(string id)
        {
            var c = id == "arma" ? GenericSfx.Get(SfxKind.AmmoPickup) : SonidosZombi.Clip(id);
            if (c == null) return;
            efectos.PlayOneShot(c, 0.8f * SonidosZombi.Volumen);
            SP.Sonido.EntornoSonoro.AcompanarAlOyente(c, 0.8f * SonidosZombi.Volumen);   // sub37: la cola del lugar
        }

        AudioSource Fuente(string enBucle)
        {
            var a = gameObject.AddComponent<AudioSource>();
            a.playOnAwake = false; a.spatialBlend = 0f;
            if (enBucle != null) { a.loop = true; a.clip = SonidosZombi.Clip(enBucle); }
            return a;
        }

        protected override void DefinirFases() => AgregarFase("capitulo", Nivel.TextoDelObjetivo(), Guia, dt =>
        {
            if (Nivel.Fase == FaseDelNivel.Derrota && Nivel.DerrotaFinal)
            {
                sinNadie += dt;
                if (Perdido(Nivel, sinNadie)) PerderElCapitulo();
                return false;
            }
            sinNadie = 0f;
            if (Nivel.Fase != FaseDelNivel.Completado) return false;
            if (finalVisto || SinCine || Sesion.EnRed) return true;   // en red no se frena a todos por una cinematica
            finalVisto = true;
            Filmar(Nivel.Final, true);
            return false;
        });

        // ------------------------------------------------------------ derrota
        // Antes, con el grupo entero caido, el capitulo volvia solo al punto de control a los 4 s, las veces que hiciera falta: la partida no se
        // podia perder y quien no llegaba a superar un tramo (una persona o el piloto) quedaba dando vueltas sin final. Ahora es una derrota como
        // en los demas niveles: pantalla con el motivo, y REINTENTAR retoma en ese mismo punto de control. En red sigue la vuelta sola.
        public const float SegundosParaPerder = EstadoDePartida.SegundosParaDerrota;
        public const string MotivoDeGrupoCaido = "TODA LA ESCUADRA CAYO";
        static int capituloPorRetomar, puntoPorRetomar;
        float sinNadie;
        bool retomado;

        public static void Reglas(NivelZombi n) => n.DerrotaFinal = !Sesion.EnRed;

        // Nadie puede actuar (los cuatro caidos o muertos) desde hace SegundosParaPerder.
        public static bool Perdido(NivelZombi n, float segundosSinNadie) =>
            n.DerrotaFinal && n.Fase == FaseDelNivel.Derrota && n.Lider() == null && segundosSinNadie >= SegundosParaPerder;

        // Fase 3: puntaje del capitulo igual que en Sal Negra clasico: 500 por completarlo + 10 por infectado + 100 por sobreviviente.
        protected override void AntesDelResultado(bool victoria)
        {
            int vivos = 0;
            foreach (var s in Nivel.Supervivientes) if (s.Vivo) vivos++;
            SP.Metricas.Partida.FijarPuntaje((victoria ? 500 : 0) + Nivel.Bajas * 10 + vivos * 100, Nivel.Bajas);
        }

        void PerderElCapitulo()
        {
            capituloPorRetomar = Nivel.Capitulo; puntoPorRetomar = Nivel.PuntoAlcanzado;
            if (puntoPorRetomar > 0) PuntoDeControlDeNivel.Guardar(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name, TomarPunto(Yo.transform.position));
            string gente = "";
            foreach (var s in Nivel.Supervivientes) gente += (gente.Length > 0 ? ", " : "") + s.Nombre + " " + (s.Vivo ? "caido" : "muerto");
            GameLog.Line($"[Sal Negra] capitulo {Nivel.Capitulo} perdido a los {Nivel.Tiempo:0} s: nadie en pie ({gente}); punto de control {puntoPorRetomar}");
            Hud.Grande("");
            Perder(MotivoDeGrupoCaido, CausaDeDerrota.EscuadraCaida);
        }

        // REINTENTAR desde la pantalla de derrota: el capitulo se carga de nuevo y se retoma donde estaba el punto de control.
        protected override void AlReanudar(PuntoDeControlDeNivel.Punto punto)
        {
            if (capituloPorRetomar != Nivel.Capitulo || !Sesion.TengoAutoridad) return;
            Nivel.RetomarEn(puntoPorRetomar);
            retomado = true;
            GameLog.Line($"[Sal Negra] capitulo {Nivel.Capitulo}: se retoma en el punto de control {Nivel.PuntoAlcanzado}");
        }

        public override string TextoObjetivo => Nivel.TextoDelObjetivo().Replace("F apaga la linterna", "N apaga la linterna");   // en la campana [F] es el cuchillo

        // El rombo va adonde iria el guia del grupo; si el puzle no pide moverse, queda en el ultimo lugar.
        Vector3 Guia()
        {
            if (Time.time < proximaGuia) return guia;
            proximaGuia = Time.time + 0.25f;
            if (Nivel.Objetivo(Yo, out var destino, out _, out _, out _, out _)) guia = destino;
            else if (guia == default) guia = Yo.transform.position;
            return guia;
        }

        // ------------------------------------------------------------ mando
        // Lo que NivelZombi necesita saber de quien juega: a quien mira y si aprieta [E] (o [V] para soltar y empujar).
        ComandoDeJugador OrdenDeLaPersona()
        {
            var c = new ComandoDeJugador { Rumbo = Yo.transform.eulerAngles.y, SinLuz = !linternaPrendida, Pulsos = MandoDeForcejeo.Cuenta };
            var teclado = Keyboard.current;
            if (!EnPrimeraPersona) return c;
            c.Usar = KeyBindings.IsPressed(KeyBindings.Interactuar) && Nivel.ParaReanimar(Yo) == null;   // el auxilio es el [E] de la campana
            c.Empujar = teclado != null && teclado.vKey.isPressed;
            return c;
        }

        bool EnPrimeraPersona => sistemas.Mando.Rig != null && sistemas.Mando.Rig.Mode == ControlMode.Fps && !sistemas.Mando.IsHandlingDeath;

        void SeguirAlPoseido()
        {
            var cerebro = sistemas.Mando.Brain;
            if (cerebro == null) return;
            if (CampanaEnRed.SoyInvitado) return;
            if (!empezo && cerebro.Current != null)
            {
                empezo = true;   // la historia la abre Ines
                if (cerebro.Current != Yo.Cuerpo) PossessionService.Swap(cerebro, Yo.Cuerpo);
            }
            // En la partida automatica no hay quien cambie de cuerpo al morir.
            if (Automatica && !Yo.Vivo && Nivel.Lider() is var otro && otro != null) PossessionService.Swap(cerebro, otro.Cuerpo);
            var s = cerebro.Current;
            if (s != null && s != Yo.Cuerpo && s.TryGetComponent<SupervivienteZombi>(out var nuevo)) { Nivel.TomarMando(nuevo); Companeros.Olvidar(); }
            foreach (var x in Nivel.Supervivientes) x.Dirigido = Automatica && x == Yo;
            Nivel.Automatico = Automatica;
        }

        void CambioDeFase(FaseDelNivel f)
        {
            if (f == FaseDelNivel.Alarma) alarma.Play(); else alarma.Stop();
            Hud.Grande(f != FaseDelNivel.Derrota ? "" : Nivel.DerrotaFinal ? "EL GRUPO CAYÓ" : "EL GRUPO CAYÓ\nVolviendo al último punto de control...");
            if (f == FaseDelNivel.Derrota) Companeros.Olvidar();
        }

        // ------------------------------------------------------------ cinematicas
        void Filmar(Toma[] guion, bool final)
        {
            Parar(true);
            if (final)
            {
                Nivel.OrdenarElenco();
                for (int i = 0; i < 4; i++)
                {
                    var s = Nivel.Supervivientes[i];
                    s.Teletransportar(Nivel.SitiosDelFinal[i]);
                    s.transform.rotation = Quaternion.Euler(0f, 180f + (i - 1.5f) * 14f, 0f);
                }
            }
            foreach (var s in Nivel.Supervivientes) s.Mostrar(true);
            Cine.Empezar(guion, final);
        }

        void AlTerminarCine()
        {
            CopiarAmbiente();
            Parar(false);
            // Aca no se oculta el cuerpo de nadie: la vista a pie va por encima del hombro y al apuntar lo esconde (y lo devuelve) PlayerInputDriver.
            // Antes quedaba sin cuerpo, solo con las armas, el que el mando tenia poseido al cortar la cinematica.
        }

        void Parar(bool si)
        {
            alarma.Stop();
            AiBrain.IAPausada = si;
            RomboVisibilidad.Suprimidos = si;
            sistemas.Mando.enabled = !si;
            if (sistemas.Mando.Rig != null) sistemas.Mando.Rig.enabled = !si;
            sistemas.Camara.enabled = !si;
            camaraDeCine.enabled = si;
            linterna.enabled = !si && linternaPrendida;
            if (si) hudGuardado.Guardar(Hud.gameObject); else hudGuardado.Devolver();
        }

        // ------------------------------------------------------------ cuadro
        protected override void Update()
        {
            float dt = Time.deltaTime;
            if (Cine.Activa)
            {
                var t = Keyboard.current; var pad = Gamepad.current;
                Cine.Paso(dt, (t != null && t.spaceKey.isPressed) || (pad != null && pad.buttonSouth.isPressed));
                return;
            }
            if (dt > 0f && !Terminado)
            {
                SeguirAlPoseido();
                if (CampanaEnRed.SoyInvitado) PasoDeInvitado(dt); else Nivel.Paso(dt);
            }
            Presentar(dt);
            base.Update();
        }

        void Presentar(float dt)
        {
            bool fps = EnPrimeraPersona && !Terminado;
            var teclado = Keyboard.current;
            if (fps && teclado != null && teclado.nKey.wasPressedThisFrame) { linternaPrendida = !linternaPrendida; AvisoUnico.Mostrar(linternaPrendida ? "LINTERNA PRENDIDA" : "LINTERNA APAGADA", 1.2f); }
            if (!Automatica && !CampanaEnRed.SoyInvitado) Yo.Linterna = linternaPrendida;
            linterna.enabled = fps && Yo.Vivo && (CampanaEnRed.SoyInvitado ? linternaPrendida : Yo.Linterna);
            if (linterna.enabled) linterna.intensity = ModoZombi.IntensidadDeLinterna(sistemas.Camara.transform, 2.6f);
            VestuarioZombi.AjustarCarteles(sistemas.Camara.transform.position);
            if (Terminado) { Hud.gameObject.SetActive(false); alarma.Stop(); return; }
            if (Hud.RefrescarHistoria(Nivel, Yo, fps)) UiDeInteraccion.Marcar();
            Gemir(dt);
        }

        void Gemir(float dt)
        {
            int alertas = 0;
            foreach (var i in Infectado.Vivos) if (i.Alerta && i.Salud.IsAlive) alertas++;
            gemido -= dt;
            if (gemido > 0f || alertas == 0) return;
            gemido = Mathf.Max(0.35f, 2.5f - alertas * 0.15f);
            var c = SonidosZombi.Clip("gemido");
            if (c == null) return;
            efectos.PlayOneShot(c, 0.45f * SonidosZombi.Volumen);
            SP.Sonido.EntornoSonoro.AcompanarAlOyente(c, 0.45f * SonidosZombi.Volumen);
        }
    }
}
