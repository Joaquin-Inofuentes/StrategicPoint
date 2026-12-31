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
using SP.Enemigos;
using SP.Mision;
using SP.Niveles;
using SP.Operacion;
using SP.Player;
using SP.Presentation;
using SP.Red;
using SP.Tropa;
using SP.UI;

namespace SP.Zombis.Olas
{
    // LAS ARENAS DE OLAS con tu escuadra: la arena (tienda de chapas, barricadas, torreta, mareas, jefe, bestiario, plaga y poligono) sigue en
    // ArenaDeOlas; esto le pone la campana alrededor, igual que SalNegraDirector a los capitulos: soldados de la fabrica, camara, armas, ordenes,
    // cambio de cuerpo, caidos de 10 s, HUD, pausa y resultado. El driver viejo (JuegoDeOlas) queda para el cooperativo en red y sus pruebas.
    public sealed class OlasDirector : DirectorDeNivelBase
    {
        public const int IdDeProgresoDeOlas = 3100;
        // Los companeros defienden una arena de 50 m desde su puesto: con la vista y el alcance de la campana (10 y 6 m) no le tiraban al
        // infectado frenado en una barricada a 20 m y la ola no cerraba. Aca ven y tiran casi tan lejos como el rival de la campana.
        public const float VistaDeCompanero = 26f, AlcanceDeCompanero = 20f;
        public static readonly ClaseDeTropa[] Clases = SalNegraDirector.Clases;

        public static OlasDirector Activo { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => Activo = null;

        // Solo y en Play. En red la arena la lleva JuegoEnRed con el driver viejo; "-olasauto" es la prueba de ese driver.
        public static bool Corresponde => ModoZombi.ConEscuadra && !Sesion.EnRed
            && Array.IndexOf(Environment.GetCommandLineArgs(), AutoPartidaOlas.Argumento) < 0;

        public ArenaDeOlas Arena { get; private set; }
        public HudDeOlas Hud { get; private set; }
        public MandoDeOlas Companeros { get; private set; }

        // El superviviente que maneja la persona (o el piloto automatico): el del cuerpo poseido; si no hay, el ultimo que lo fue.
        public SupervivienteZombi Yo
        {
            get
            {
                var s = sistemas != null && sistemas.Mando != null && sistemas.Mando.Brain != null ? sistemas.Mando.Brain.Current : null;
                if (s != null) foreach (var x in Arena.Supervivientes) if (x.Cuerpo == s) { ultimo = x; break; }
                return ultimo != null ? ultimo : Arena.Supervivientes[0];
            }
        }

        SistemasDeCampana sistemas;
        Camera camaraVieja;
        Light linterna;
        AudioSource efectos, viento;
        SupervivienteZombi ultimo;
        Fase fase;
        ComandoDeJugador deFuera;
        int cuadroDeFuera = -10;
        bool empezo, linternaPrendida = true;
        float gemido, nieblaDesde, nieblaHasta, proximaGuia;
        Vector3 guia;
        readonly LineRenderer[] trazos = new LineRenderer[6];
        readonly float[] trazoHasta = new float[6];
        int trazo;

        protected override string ClaveDeNivel => "OLAS_" + (Arena != null ? Arena.Id : "?");
        protected override int IdDeProgreso => IdDeProgresoDeOlas + Mathf.Max(0, Array.IndexOf(MenuDeOlas.Arenas, Arena.Id));
        protected override bool UsaCaza => false;
        public override string TituloDelObjetivo => Arena.Titulo;

        // Reemplaza al driver viejo antes de que arranque. Null (y sigue el viejo) si faltan los sistemas.
        public static OlasDirector Montar(JuegoDeOlas viejo)
        {
            var escena = viejo.gameObject.scene;
            var sistemas = SistemasDeCampana.Poner(escena);
            if (sistemas == null) return null;
            viejo.enabled = false;
            var go = new GameObject("OlasDirector");
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(go, escena);
            go.SetActive(false);
            var d = go.AddComponent<OlasDirector>();
            d.Preparar(viejo, sistemas, Environment.TickCount & 0x7fffffff);
            go.SetActive(true);
            return d;
        }

        void Preparar(JuegoDeOlas viejo, SistemasDeCampana s, int semilla)
        {
            Activo = this;
            Arena = viejo.Arena; sistemas = s; camaraVieja = viejo.Camara;
            prefabEnemigo = s.prefabEnemigo;
            Infectado.ComoSoldados = true;
            RelojDeJuego.PedirEscala(1f);
            Companeros = new MandoDeOlas(Arena);
            Arena.Reparto = Alistar;
            Arena.Manejo = Comandar;
            Arena.Preparar(semilla);
            SalNegraDirector.MarcarRampas(Arena.Arena);
            var escuadra = new List<Soldier>();
            foreach (var x in Arena.Supervivientes) escuadra.Add(x.Cuerpo);
            s.Dar(escuadra);
            PrepararCamara();
            GameLog.Line($"[Zombis] supervivencia con la escuadra en {Arena.Id}, semilla {semilla}");
        }

        // El arma de las arenas. Las olas se equilibraron (precios, cantidad por ola) con el fusil de los supervivientes de antes:
        // 34 de dano cada 0,12 s y sin dispersion. El fusil de la campana da 26 cada 0,15 s y abre el cono, y con el la escuadra
        // limpiaba menos de la mitad (2 olas y 58 bajas en 170 s contra 5 y 135). Aca el arma del soldado rinde como aquella:
        // mismo dano y cadencia, y el cono a un tercio. Va por soldado: no cambia el arma en ningun otro modo.
        public const float DanoDeArena = SupervivienteZombi.DanoPorTiro / 26f, CadenciaDeArena = SupervivienteZombi.Cadencia / 0.15f, ConoDeArena = 0.35f;
        public static void AjustarArma(Soldier s)
        {
            if (s == null || s.Weapon == null) return;
            s.Weapon.MultiplicadorDeDano = DanoDeArena;
            s.Weapon.MultiplicadorDeCadencia = CadenciaDeArena;
            s.Weapon.MultiplicadorDeModo = ConoDeArena;
        }

        SupervivienteZombi Alistar(ArenaDeOlas arena, int i)
        {
            var s = FabricaDeSoldados.Crear(new PedidoDeSoldado
            {
                Prefab = sistemas.prefabAliado, Padre = arena.transform, Nombre = $"Soldado_{i + 1}_{NivelZombi.Nombres[i]}", Bando = TeamId.Player,
                Clase = Clases[i], Vida = SupervivienteZombi.VidaMaxima, Punto = arena.Salidas[i].position, Rumbo = Quaternion.identity, RadioDeMalla = 1f,
                Vision = VistaDeCompanero, Ataque = AlcanceDeCompanero,
            });
            var z = s.gameObject.AddComponent<SupervivienteZombi>();
            z.Jugador = i; z.Nombre = NivelZombi.Nombres[i];
            z.CargadoresDeMas = WeaponHolder.CargadoresDeReserva;
            z.Encarnar(s);
            AjustarArma(s);
            z.Teletransportar(arena.Salidas[i].position);
            return z;
        }

        // El ambiente de la arena lo trae su camara: la del juego lo copia y la vieja se apaga.
        void PrepararCamara()
        {
            camaraVieja.gameObject.tag = "Untagged";
            if (camaraVieja.TryGetComponent<AudioListener>(out var oido)) oido.enabled = false;
            camaraVieja.enabled = false;
            var c = sistemas.Camara;
            c.clearFlags = camaraVieja.clearFlags; c.backgroundColor = camaraVieja.backgroundColor; c.farClipPlane = camaraVieja.farClipPlane;
            linterna = new GameObject("Linterna").AddComponent<Light>();
            linterna.transform.SetParent(c.transform, false);
            linterna.type = LightType.Spot; linterna.range = 30f; linterna.spotAngle = 62f; linterna.innerSpotAngle = 30f;
            linterna.intensity = 2.6f; linterna.color = new Color(1f, 0.96f, 0.86f);
            nieblaDesde = RenderSettings.fogStartDistance; nieblaHasta = RenderSettings.fogEndDistance;
        }

        protected override void OnEnable() { Activo = this; base.OnEnable(); }

        void OnDestroy()
        {
            Infectado.ComoSoldados = false;
            if (Activo == this) Activo = null;
        }

        protected override void Start()
        {
            AvisoUnico.Limpiar();
            Hud = HudDeOlas.Crear(camaraVieja);
            Hud.DejarSoloArena();
            efectos = Fuente(null);
            viento = Fuente("viento");
            viento.volume = 0.25f * AudioDirector.GainFor(SfxChannel.Ambient); viento.Play();
            Arena.AlAvisar += s => AvisoUnico.Mostrar(s, 3f, new Color(1f, 0.9f, 0.6f), AvisoUnico.PrioridadAlta);
            Arena.AlSonar += Sonar;
            var mat = KitDeEnemigo.Material("trazo", new Color(1f, 0.85f, 0.4f), 0.3f, 0f, new Color(3f, 2f, 0.6f));
            for (int i = 0; i < trazos.Length; i++)
            {
                var l = new GameObject("TrazoDeTorreta" + i).AddComponent<LineRenderer>();
                l.transform.SetParent(transform, false);
                l.sharedMaterial = mat; l.widthMultiplier = 0.018f; l.positionCount = 2; l.enabled = false;
                trazos[i] = l;
            }
            Arena.Torreta.AlDisparar = (desde, hasta) =>
            {
                var l = trazos[trazo]; trazoHasta[trazo] = 0.05f; trazo = (trazo + 1) % trazos.Length;
                l.SetPosition(0, desde); l.SetPosition(1, hasta); l.enabled = true;
                var tiro = GenericSfx.GetWeaponShot(WeaponKind.Rifle);
                if (tiro != null) efectos.PlayOneShot(tiro, 0.2f * SonidosZombi.Volumen);
            };
            for (int i = 0; i < ArenaDeOlas.Jugadores; i++) Arena.Supervivientes[i].Teletransportar(Arena.Salidas[i].position);   // el arranque comun los apoya sobre lo mas alto
            WeaponHolder.ReservasActivas = true;   // las balas se cuidan: la municion se compra con chapas
            base.Start();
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

        // Una sola fase que no se cumple: se aguanta hasta que cae todo el grupo. El resultado dice cuantas olas y el record.
        protected override void DefinirFases() => fase = AgregarFase("olas", "PREPARATE", Guia, dt =>
        {
            if (Arena.Estado == EstadoDeOlas.Terminada)
            {
                SP.Metricas.Partida.FijarPuntaje(JuegoDeOlas.PuntajeDeOlas(Arena), Arena.Bajas);   // fase 3: el puntaje de las olas, no el comun
                Perder(Balance, CausaDeDerrota.ObjetivoFallido);
            }
            return false;
        });

        public string Balance => (Arena.Superadas == 0 ? "LA HORDA PASÓ" : Arena.Superadas == 1 ? "AGUANTASTE 1 OLA" : $"AGUANTASTE {Arena.Superadas} OLAS")
            + " · " + (Arena.RecordNuevo ? "¡NUEVO RÉCORD!" : RecordDeOlas.Texto(Arena.Id, Arena.ClaveDeRecord).ToUpperInvariant());

        public override string TextoObjetivo => TextoDeLaOla(Arena);

        public static string TextoDeLaOla(ArenaDeOlas a)
        {
            string chapas = " · CHAPAS " + a.Chapas;
            if (SP.Bestiario.BestiarioPoligono.Activo) return "POLÍGONO · SIN OLAS";
            if (a.Estado == EstadoDeOlas.Preparacion) return $"PREPARACIÓN · OLA {a.Ola + 1} EN {Mathf.CeilToInt(Mathf.Max(0f, a.Reloj))} S" + chapas;
            return $"OLA {a.Ola} · QUEDAN {a.Pendientes + a.VivosDeLaOla}" + chapas;
        }

        // El rombo: en la ola, el infectado mas cercano; en la preparacion, la radio (llamar la ola ya).
        Vector3 Guia()
        {
            if (Time.time < proximaGuia) return guia;
            proximaGuia = Time.time + 0.25f;
            guia = Arena.Radio.position;
            if (Arena.Estado != EstadoDeOlas.Ola) return guia;
            var yo = Yo.transform.position; float mejor = float.MaxValue;
            var vivos = Infectado.Vivos;
            for (int i = 0; i < vivos.Count; i++)
            {
                if (!vivos[i].Salud.IsAlive) continue;
                float d = (vivos[i].transform.position - yo).sqrMagnitude;
                if (d < mejor) { mejor = d; guia = vivos[i].transform.position; }
            }
            return guia;
        }

        // ------------------------------------------------------------ mando
        // Quien manda a cada puesto: la persona (o el piloto, o el comando que trae una prueba) al cuerpo poseido; al resto, MandoDeOlas.
        ComandoDeJugador Comandar(int puesto, BotDeOlas bot, float dt)
        {
            var s = Arena.Supervivientes[puesto];
            if (s != Yo) return Companeros.Companero(puesto, s, dt);
            Companeros.Soltar(puesto, s);
            if (Arena.Automatico) return bot.Comando(dt, true);
            if (Time.frameCount - cuadroDeFuera <= 1) return deFuera;
            return OrdenDeLaPersona();
        }

        // Las pruebas que jugaban por JuegoDeOlas.Avanzar: su comando mueve el cuerpo poseido en el cuadro que viene.
        public void ComandoDeFuera(in ComandoDeJugador c) { deFuera = c; cuadroDeFuera = Time.frameCount; }

        // Lo que la arena necesita saber de quien juega: a donde mira y si aprieta [E] (comprar, llamar la ola) o [V] (empujar).
        ComandoDeJugador OrdenDeLaPersona()
        {
            var yo = Yo;
            var c = new ComandoDeJugador { Rumbo = yo.transform.eulerAngles.y, SinLuz = !linternaPrendida, Pulsos = MandoDeForcejeo.Cuenta };
            if (!EnPrimeraPersona) return c;
            var teclado = Keyboard.current;
            c.Usar = KeyBindings.IsPressed(KeyBindings.Interactuar) && Arena.ParaReanimar(yo) == null;   // el auxilio es el [E] de la campana
            c.Empujar = teclado != null && teclado.vKey.isPressed;
            return c;
        }

        bool EnPrimeraPersona => sistemas.Mando.Rig != null && sistemas.Mando.Rig.Mode == ControlMode.Fps && !sistemas.Mando.IsHandlingDeath;

        void SeguirAlPoseido()
        {
            var cerebro = sistemas.Mando.Brain;
            if (cerebro == null) return;
            if (!empezo && cerebro.Current != null)
            {
                empezo = true;   // se arranca con el primero de la lista
                var primero = Arena.Supervivientes[0];
                if (cerebro.Current != primero.Cuerpo) PossessionService.Swap(cerebro, primero.Cuerpo);
                primero.Abastecer();   // ya poseido, la reserva doble cuenta desde la primera ola
            }
            var yo = Yo;
            bool obedece = Arena.Automatico || Time.frameCount - cuadroDeFuera <= 1;
            // En la partida automatica no hay quien cambie de cuerpo al caer.
            if (obedece && !yo.EnPie)
                foreach (var otro in Arena.Supervivientes)
                    if (otro.EnPie) { PossessionService.Swap(cerebro, otro.Cuerpo); yo = Yo; break; }
            foreach (var x in Arena.Supervivientes) x.Dirigido = obedece && x == yo;
        }

        // ------------------------------------------------------------ cuadro
        protected override void Update()
        {
            float dt = Time.deltaTime;
            if (dt > 0f && !Terminado)
            {
                WeaponHolder.ReservasActivas = !SP.Bestiario.BestiarioPoligono.Activo;   // en el poligono se practica: las balas no se acaban
                SeguirAlPoseido();
                Arena.Paso(dt);
            }
            Presentar(dt);
            base.Update();
        }

        void Presentar(float dt)
        {
            for (int i = 0; i < trazos.Length; i++)
            {
                if (trazoHasta[i] <= 0f) continue;
                trazoHasta[i] -= dt;
                if (trazoHasta[i] <= 0f) trazos[i].enabled = false;
            }
            bool niebla = Arena.Marea == Marea.Niebla;
            RenderSettings.fogStartDistance = Mathf.MoveTowards(RenderSettings.fogStartDistance, niebla ? 6f : nieblaDesde, dt * 20f);
            RenderSettings.fogEndDistance = Mathf.MoveTowards(RenderSettings.fogEndDistance, niebla ? 34f : nieblaHasta, dt * 40f);

            bool fps = EnPrimeraPersona && !Terminado;
            var teclado = Keyboard.current;
            if (fps && teclado != null && teclado.nKey.wasPressedThisFrame) { linternaPrendida = !linternaPrendida; AvisoUnico.Mostrar(linternaPrendida ? "LINTERNA PRENDIDA" : "LINTERNA APAGADA", 1.2f); }
            var yo = Yo;
            linterna.enabled = fps && yo.Vivo && linternaPrendida;
            if (linterna.enabled) linterna.intensity = ModoZombi.IntensidadDeLinterna(sistemas.Camara.transform, 2.6f);
            VestuarioZombi.AjustarCarteles(sistemas.Camara.transform.position);
            if (Terminado) { Hud.gameObject.SetActive(false); return; }
            if (Hud.RefrescarArena(Arena, yo, fps, dt)) UiDeInteraccion.Marcar();

            int alertas = 0;
            foreach (var i in Infectado.Vivos) if (i.Salud.IsAlive) alertas++;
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
