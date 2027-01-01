using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using SP.Combat;
using SP.Core;
using SP.Enemigos;
using SP.Presentation;
using SP.Red;

namespace SP.Zombis.Olas
{
    // Driver de la supervivencia (primera persona): entrada -> ComandoDeJugador, avance de la arena, camara, arma, sonido, pausa y final.
    public sealed class JuegoDeOlas : MonoBehaviour, SP.Presentation.IAnfitrionDePausa
    {
        public ArenaDeOlas Arena;
        public Camera Camara;

        // Sin red, la arena la juega tu escuadra con el motor de la campana (OlasDirector). Este driver queda para el cooperativo y sus pruebas;
        // sigue siendo la puerta de los que lo buscaban (grabadores y pruebas en Play): su HUD, su Yo y su Avanzar pasan al director.
        public OlasDirector Director { get; private set; }
        void Awake() { if (OlasDirector.Corresponde) Director = OlasDirector.Montar(this); }

        HudDeOlas hud;
        public HudDeOlas Hud { get => Director != null ? Director.Hud : hud; private set => hud = value; }
        public SupervivienteZombi Yo => Director != null ? Director.Yo : Arena.Supervivientes[Sesion.JugadorLocal];
        public JuegoEnRed Red { get; private set; }
        float corte;
        public bool Pausado { get; private set; }
        public bool Terminado { get; private set; }
        public float Rumbo { get => rumbo; set => rumbo = value; }
        public float Elevacion { get => elevacion; set => elevacion = value; }

        float rumbo, elevacion, sensibilidad, retroceso, sacudida, gemido;
        bool invertirY, linternaPrendida = true;
        Light linterna, fogonazo;
        Transform arma;
        AudioSource efectos, viento;
        readonly LineRenderer[] trazos = new LineRenderer[10];
        readonly float[] trazoHasta = new float[10];
        SP.CameraSystem.ZoomDeMira zoom;
        public const float AumentoDeZoom = 2f;
        bool quiereZoom;
        public float Zoom01 => zoom.K;
        public void PedirZoom(bool si) => quiereZoom = si;
        int trazo, vidaPrevia;
        float nieblaDesde, nieblaHasta;

        void Start()
        {
            var args = System.Environment.GetCommandLineArgs();
            bool automatico = System.Array.IndexOf(args, AutoPartidaOlas.Argumento) >= 0;
            Armar(automatico ? 7 : Sesion.Red != null ? Sesion.Red.Semilla : System.Environment.TickCount & 0x7fffffff);
            if (automatico) gameObject.AddComponent<AutoPartidaOlas>().Iniciar(this, args);
            else { Cursor.lockState = CursorLockMode.Locked; SP.Presentation.Pausa.Registrar(this); SP.Player.PerfilTactil.Usar(this, "zombi"); }
        }

        public void Armar(int semilla)
        {
            RelojDeJuego.PedirEscala(1f);
            var args = System.Environment.GetCommandLineArgs();
            if (System.Array.IndexOf(args, AutoPartidaOlas.Argumento) >= 0) Arena.ClaveDeRecord = AutoPartidaOlas.ClaveDeRecord;
            Arena.Preparar(semilla);
            GameLog.Line($"[Zombis] supervivencia en {Arena.Id}, semilla {semilla}");
            sensibilidad = PlayerPrefs.GetFloat("sp_sensitivity", 0.15f);
            invertirY = PlayerPrefs.GetInt("sp_invert_y", 0) == 1;
            nieblaDesde = RenderSettings.fogStartDistance; nieblaHasta = RenderSettings.fogEndDistance;
            Camara.fieldOfView = 75f; Camara.nearClipPlane = 0.08f;
            Hud = HudDeOlas.Crear(Camara);
            linterna = new GameObject("Linterna").AddComponent<Light>();
            linterna.transform.SetParent(Camara.transform, false);
            linterna.type = LightType.Spot; linterna.range = 30f; linterna.spotAngle = 62f; linterna.innerSpotAngle = 30f;
            linterna.intensity = 2.2f; linterna.color = new Color(1f, 0.96f, 0.86f);
            fogonazo = new GameObject("Fogonazo").AddComponent<Light>();
            fogonazo.transform.SetParent(Camara.transform, false);
            fogonazo.transform.localPosition = new Vector3(0.2f, -0.1f, 0.9f);
            fogonazo.type = LightType.Point; fogonazo.range = 7f; fogonazo.intensity = 2.5f; fogonazo.color = new Color(1f, 0.7f, 0.3f); fogonazo.enabled = false;
            ArmarArma();
            efectos = Fuente();
            viento = Fuente(); viento.loop = true; viento.clip = SonidosZombi.Clip("viento");
            viento.volume = 0.25f * AudioDirector.GainFor(SfxChannel.Ambient); viento.Play();
            var mat = KitDeEnemigo.Material("trazo", new Color(1f, 0.85f, 0.4f), 0.3f, 0f, new Color(3f, 2f, 0.6f));
            for (int i = 0; i < trazos.Length; i++)
            {
                var l = new GameObject("Trazo" + i).AddComponent<LineRenderer>();
                l.sharedMaterial = mat; l.widthMultiplier = 0.018f; l.positionCount = 2; l.enabled = false;
                trazos[i] = l;
            }
            foreach (var s in Arena.Supervivientes)
            {
                s.AlCaer += q => { if (q == Yo && Director == null) SP.Metricas.Partida.Muerte("infectado", q.transform.position); };
                s.AlDisparar += Disparo; s.AlDisparar += SP.Vida.Fauna.FaunaDeNivel.TiroDeZombis;
                s.AlRecargar += q => Sonar(GenericSfx.GetWeaponReload(WeaponKind.Rifle), q == Yo ? 0.8f : 0.25f);
                s.AlEmpujar += q => Sonar(GenericSfx.Get(SfxKind.KnifeSwing), 0.7f);
            }
            Arena.Torreta.AlDisparar = (desde, hasta) => { Trazo(desde, hasta); Sonar(GenericSfx.GetWeaponShot(WeaponKind.Rifle), 0.2f); };
            Yo.GetComponent<CuerpoDeSuperviviente>().Mostrar(false);
            Yo.AlAcertar += (q, abatido) => Hud.Cursor.Impacto(abatido);
            Arena.AlAvisar += Hud.Cartel;
            Arena.AlSonar += id => Sonar(id == "arma" ? GenericSfx.Get(SfxKind.AmmoPickup) : SonidosZombi.Clip(id), 0.8f);
            vidaPrevia = Yo.Salud.Current;
            if (Sesion.Red != null)
            {
                Red = new JuegoEnRed(Sesion.Red, Arena);
                Red.AlAvisar = Hud.Cartel; Red.AlDisparar = Disparo;
                Red.AlDisparoDeTorreta = (desde, hasta) => { Trazo(desde, hasta); Sonar(GenericSfx.GetWeaponShot(WeaponKind.Rifle), 0.2f); };
                Red.AlSonar = id => Sonar(id == "arma" ? GenericSfx.Get(SfxKind.AmmoPickup) : SonidosZombi.Clip(id), 0.8f);
            }
            // Se arranca mirando a la primera entrada.
            var hacia = Arena.Entradas[0].position - Yo.transform.position;
            rumbo = Mathf.Atan2(hacia.x, hacia.z) * Mathf.Rad2Deg;
            if (EventSystem.current == null) new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        }

        AudioSource Fuente()
        {
            var a = gameObject.AddComponent<AudioSource>();
            a.playOnAwake = false; a.spatialBlend = 0f;
            return a;
        }

        void Sonar(AudioClip c, float volumen)
        {
            if (c == null) return;
            SP.Mensajeria.Suena.UnaVez(efectos, c, volumen * SonidosZombi.Volumen);
            SP.Sonido.EntornoSonoro.AcompanarAlOyente(c, volumen * SonidosZombi.Volumen);   // sub37: la cola del lugar
        }

        void ArmarArma()
        {
            arma = KitDeEnemigo.Nodo(Camara.transform, "ArmaEnMano", new Vector3(0.2f, -0.2f, 0.42f));
            var manga = KitDeEnemigo.Material("sobreviviente_0", CuerpoDeSuperviviente.Colores[0], 0.2f);
            var piel = KitDeEnemigo.Material("sobreviviente_piel", new Color(0.72f, 0.52f, 0.38f), 0.2f);
            KitDeEnemigo.Pieza(arma, "Cuerpo", MallaProcedural.Caja(new Vector3(0.055f, 0.085f, 0.32f), 0.012f), KitDeEnemigo.Acero, Vector3.zero);
            KitDeEnemigo.Pieza(arma, "Canon", MallaProcedural.TroncoDeCono(0.014f, 0.014f, 0.26f, 8), KitDeEnemigo.Metal, new Vector3(0f, 0.015f, 0.28f), new Vector3(90f, 0f, 0f));
            KitDeEnemigo.Pieza(arma, "Cargador", MallaProcedural.Caja(new Vector3(0.035f, 0.13f, 0.06f), 0.008f), KitDeEnemigo.Caucho, new Vector3(0f, -0.09f, 0.05f), new Vector3(12f, 0f, 0f));
            KitDeEnemigo.Pieza(arma, "ManoD", MallaProcedural.Caja(new Vector3(0.07f, 0.08f, 0.08f), 0.02f), piel, new Vector3(0.01f, -0.075f, -0.07f));
            KitDeEnemigo.Pieza(arma, "MangaD", MallaProcedural.Caja(new Vector3(0.09f, 0.09f, 0.3f), 0.03f), manga, new Vector3(0.07f, -0.11f, -0.24f), new Vector3(-10f, -18f, 0f));
            KitDeEnemigo.Pieza(arma, "ManoI", MallaProcedural.Caja(new Vector3(0.075f, 0.07f, 0.08f), 0.02f), piel, new Vector3(-0.015f, -0.055f, 0.17f));
            KitDeEnemigo.Pieza(arma, "MangaI", MallaProcedural.Caja(new Vector3(0.085f, 0.085f, 0.34f), 0.03f), manga, new Vector3(-0.12f, -0.13f, 0.02f), new Vector3(-20f, 38f, 0f));
        }

        void Trazo(Vector3 desde, Vector3 hasta)
        {
            var l = trazos[trazo];
            trazoHasta[trazo] = 0.05f;
            trazo = (trazo + 1) % trazos.Length;
            l.SetPosition(0, desde); l.SetPosition(1, hasta); l.enabled = true;
        }

        void Disparo(SupervivienteZombi s, Vector3 desde, Vector3 hasta)
        {
            bool mio = s == Yo;
            float d = Vector3.Distance(desde, Camara.transform.position);
            Sonar(GenericSfx.GetWeaponShot(WeaponKind.Rifle), mio ? 0.55f : Mathf.Clamp01(1f - d / 40f) * 0.3f);
            Trazo(mio ? arma.TransformPoint(new Vector3(0f, 0.015f, 0.42f)) : s.transform.TransformPoint(new Vector3(0.14f, 0.3f, 0.75f)), hasta);
            if (mio) { retroceso = 1f; fogonazo.enabled = true; }
            // Invitado de un cooperativo: el impacto lo simula el anfitrion; la marca sale del punto de llegada del tiro.
            if (mio && !Sesion.TengoAutoridad)
                foreach (var c in Physics.OverlapSphere(hasta, 0.1f))
                    if (c.TryGetComponent<Infectado>(out var inf)) { Hud.Cursor.Impacto(!inf.Salud.IsAlive); break; }
        }

        public void Reiniciar() { if (Sesion.EnRed) return; RelojDeJuego.PedirEscala(1f); SceneLoader.Cargar(gameObject.scene.name); }
        public void AlMenu() { if (Sesion.EnRed) { Sesion.Cerrar(); corte = float.MinValue; } RelojDeJuego.PedirEscala(1f); Cursor.lockState = CursorLockMode.None; SceneLoader.Cargar("SC_MainMenu"); }

        // Fase 3: la pausa es la comun (PauseController). Antes este modo leia Esc / Start y armaba su propia ventana.
        public void Pausar(bool si) => SP.Presentation.Pausa.Poner(si);
        bool SP.Presentation.IAnfitrionDePausa.PuedePausar => Arena != null && Arena.Preparado && !Terminado && corte == 0f;
        bool SP.Presentation.IAnfitrionDePausa.QuiereElPuntero => Arena != null && Arena.Preparado && !Terminado && corte == 0f && !Pausado;
        bool SP.Presentation.IAnfitrionDePausa.EnRed => Sesion.EnRed;
        bool SP.Presentation.IAnfitrionDePausa.AtrasAntesDePausar() => false;
        void SP.Presentation.IAnfitrionDePausa.AlCambiarLaPausa(bool abierta) => Pausado = abierta;
        void SP.Presentation.IAnfitrionDePausa.AccionesDePausa(System.Collections.Generic.List<SP.Presentation.AccionDePausa> lista)
        {
            if (!Sesion.EnRed) lista.Add(new SP.Presentation.AccionDePausa("REINICIAR", Reiniciar));
        }
        string SP.Presentation.IAnfitrionDePausa.RotuloDeSalida => "VOLVER AL MENÚ";
        void SP.Presentation.IAnfitrionDePausa.Salir() => AlMenu();

        void Update()
        {
            if (Arena == null || !Arena.Preparado || GetComponent<AutoPartidaOlas>() != null) return;
            var t = Keyboard.current;
            var pad = Gamepad.current;
            if (Red != null && !PasoDeRed(Time.unscaledDeltaTime)) return;
            // En red el juego no se detiene por la pausa de uno.
            if (Terminado || (Pausado && Red == null)) { Red?.Paso(Time.deltaTime); return; }
            Avanzar(Pausado ? new ComandoDeJugador { Rumbo = rumbo, Elevacion = elevacion } : ComandoLocal(Time.deltaTime), Time.deltaTime);
        }

        // Un cuadro: comando del jugador local, simulacion y presentacion.
        public void Avanzar(in ComandoDeJugador comando, float dt)
        {
            if (Director != null) { Director.ComandoDeFuera(comando); return; }   // el paso lo da el director en su cuadro
            if (!Arena.Automatico) Sesion.Actual.EnviarComando(Sesion.JugadorLocal, comando);
            Arena.Paso(dt);
            Red?.Paso(dt);
            if (Arena.Automatico && Sesion.Actual.TryComando(0, out var c)) { rumbo = Mathf.MoveTowardsAngle(rumbo, c.Rumbo, 400f * dt); elevacion = Mathf.MoveTowards(elevacion, c.Elevacion, 200f * dt); }
            Presentar(dt);
            if (Arena.Estado == EstadoDeOlas.Terminada && !Terminado) Terminar();
        }

        // Atiende la sesion; false si se corto (aviso y vuelta al menu).
        bool PasoDeRed(float dt)
        {
            if (Sesion.Red == Red.Sesion && Red.Sesion.Estado != EstadoDeSala.Terminada)
            {
                if (SP.Red.Salas.Servicio is RedSimulada simulada) simulada.Avanzar(dt);
                Red.Sesion.Paso(dt);
                if (Red.Sesion.Estado != EstadoDeSala.Terminada) return true;
            }
            if (corte == 0f) { Hud.Cartel(Red.Sesion.Motivo + " · volviendo al menú"); Cursor.lockState = CursorLockMode.None; }
            corte += dt;
            if (corte >= 3f) { corte = float.MinValue; AlMenu(); }
            return false;
        }

        public static int PuntajeDeOlas(ArenaDeOlas a) => a.Superadas * 100 + a.Bajas;

        public void Terminar()
        {
            Terminado = true;
            Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
            arma.gameObject.SetActive(false);
            // Fase 3: fin de partida de las olas (siempre termina con el grupo caido). Puntaje: 100 por ola superada + 1 por infectado.
            bool record = SP.Metricas.Partida.Terminar(false, PuntajeDeOlas(Arena), "grupo_caido", Arena.Bajas, Yo.Caidas, Yo.Tiros, Yo.Impactos, Arena.Tiempo);
            if (record && !Arena.RecordNuevo) Hud.Cartel(SP.Metricas.Partida.TextoDeRecord);
            Hud.Final($"Olas superadas {Arena.Superadas}  ·  Tiempo {ProgresoDeNiveles.Formato(Arena.Tiempo)}\nInfectados abatidos {Arena.Bajas}  ·  Reanimaciones {Arena.Reanimados}\n"
                + (Arena.RecordNuevo ? "¡NUEVO RECORD!" : RecordDeOlas.Texto(Arena.Id, Arena.ClaveDeRecord)), Reiniciar, AlMenu);
        }

        ComandoDeJugador ComandoLocal(float dt)
        {
            var c = new ComandoDeJugador();
            var t = Keyboard.current;
            var r = Mouse.current;
            var pad = Gamepad.current;
            Vector2 mirar = Vector2.zero;
            PedirZoom(SP.CameraSystem.ZoomDeMira.Pedido());
            if (t != null)
            {
                c.Mover = new Vector2((t.dKey.isPressed ? 1f : 0f) - (t.aKey.isPressed ? 1f : 0f), (t.wKey.isPressed ? 1f : 0f) - (t.sKey.isPressed ? 1f : 0f));
                c.Recargar = t.rKey.isPressed; c.Usar = t.eKey.isPressed; c.Habilidad = t.qKey.isPressed; c.Empujar = t.vKey.isPressed;
                // Agarrado, la tecla del forcejeo ([F]) no toca la linterna: se usa para soltarse.
                if (t.fKey.wasPressedThisFrame && !(Yo.AgarradoPor != null && MandoDeForcejeo.Tecla == Key.F)) linternaPrendida = !linternaPrendida;
            }
            if (r != null)
            {
                if (r.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked) Cursor.lockState = CursorLockMode.Locked;
                mirar = SP.Player.MiraDelMouse.Delta(r) * (sensibilidad * zoom.Sensibilidad(Camara));
                c.Disparar = r.leftButton.isPressed;
                // Clic derecho es zoom (antes empujaba): el empujon queda en [V], la rueda apretada y el boton LB del mando.
                c.Empujar |= r.middleButton.isPressed;
            }
            if (pad != null)
            {
                c.Mover = Vector2.ClampMagnitude(c.Mover + pad.leftStick.ReadValue(), 1f);
                mirar += pad.rightStick.ReadValue() * (160f * dt * zoom.Sensibilidad(Camara));
                c.Disparar |= pad.rightTrigger.isPressed; c.Empujar |= pad.leftShoulder.isPressed;
                c.Recargar |= pad.buttonWest.isPressed; c.Usar |= pad.buttonSouth.isPressed; c.Habilidad |= pad.buttonNorth.isPressed;
                if (pad.rightShoulder.wasPressedThisFrame) linternaPrendida = !linternaPrendida;
            }
            rumbo += mirar.x;
            elevacion = Mathf.Clamp(elevacion + (invertirY ? -mirar.y : mirar.y), -75f, 75f);
            c.Rumbo = rumbo; c.Elevacion = elevacion;
            c.SinLuz = !linternaPrendida;
            c.Pulsos = MandoDeForcejeo.Cuenta;
            return c;
        }

        public void Presentar(float dt)
        {
            for (int i = 0; i < trazos.Length; i++)
            {
                if (trazoHasta[i] <= 0f) continue;
                trazoHasta[i] -= dt;
                if (trazoHasta[i] <= 0f) trazos[i].enabled = false;
            }
            if (retroceso < 0.6f) fogonazo.enabled = false;
            retroceso = Mathf.MoveTowards(retroceso, 0f, dt * 12f);
            sacudida = Mathf.MoveTowards(sacudida, 0f, dt);
            bool niebla = Arena.Marea == Marea.Niebla;
            RenderSettings.fogStartDistance = Mathf.MoveTowards(RenderSettings.fogStartDistance, niebla ? 6f : nieblaDesde, dt * 20f);
            RenderSettings.fogEndDistance = Mathf.MoveTowards(RenderSettings.fogEndDistance, niebla ? 34f : nieblaHasta, dt * 40f);

            var yo = Yo;
            // Muerto: se mira desde el hombro de quien siga en pie.
            var ver = yo;
            if (!yo.Vivo) foreach (var s in Arena.Supervivientes) if (s.EnPie) { ver = s; break; }
            float altura = !yo.Vivo ? 1.3f : yo.EnPie ? SupervivienteZombi.AlturaDeOjos : -0.35f;
            var giro = Quaternion.Euler(-elevacion, rumbo, yo.Estado == EstadoDeSuperviviente.Caido ? 12f : 0f);
            Vector3 pos = ver.transform.position + Vector3.up * altura - (yo.Vivo ? Vector3.zero : giro * Vector3.forward * 2.2f);
            if (sacudida > 0f) pos += new Vector3(Mathf.PerlinNoise(Arena.Tiempo * 30f, 0f) - 0.5f, Mathf.PerlinNoise(0f, Arena.Tiempo * 30f) - 0.5f, 0f) * (0.2f * sacudida);
            Camara.transform.SetPositionAndRotation(pos, giro);
            zoom.Aplicar(Camara, quiereZoom && yo.Vivo, dt, AumentoDeZoom);
            foreach (var s in Arena.Supervivientes) if (s != yo) s.GetComponent<CuerpoDeSuperviviente>().DejarVer(pos);
            arma.gameObject.SetActive(yo.Vivo && zoom.K < 0.5f);
            arma.localPosition = new Vector3(0.2f, -0.2f - (yo.Recargando > 0f ? 0.16f : 0f) - (yo.Curando > 0f ? 0.3f : 0f), 0.42f - 0.05f * retroceso);
            linterna.enabled = linternaPrendida && yo.Vivo;
            SP.Zombis.VestuarioZombi.AjustarCarteles(Camara.transform.position);
            linterna.intensity = ModoZombi.IntensidadDeLinterna(Camara.transform, 2.2f);
            if (yo.Salud.Current < vidaPrevia) { Hud.Golpe((vidaPrevia - yo.Salud.Current) * 0.025f); Sonar(GenericSfx.Get(SfxKind.Wounded), 0.5f); sacudida = Mathf.Max(sacudida, 0.3f); }
            vidaPrevia = yo.Salud.Current;
            Hud.Refrescar(Arena, yo, dt);
            Hud.Ceguera(yo.Vivo ? Arena.Cegado(yo.Jugador) : 0f);

            int alertas = 0;
            foreach (var i in Infectado.Vivos) if (i.Salud.IsAlive) alertas++;
            gemido -= dt;
            if (gemido <= 0f && alertas > 0) { gemido = Mathf.Max(0.35f, 2.5f - alertas * 0.15f); SonidosZombi.Gemir(Camara); }
        }

        void OnDestroy()
        {
            SP.Presentation.Pausa.Quitar(this);
            AudioListener.pause = false;
            if (Pausado) RelojDeJuego.PedirEscala(1f);
        }
    }
}
