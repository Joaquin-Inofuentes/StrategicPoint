using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using SP.Combat;
using SP.Core;
using SP.Enemigos;
using SP.Presentation;
using SP.Red;

namespace SP.Zombis
{
    // Driver del modo zombi (solo primera persona): pasa teclado, mouse o mando a ComandoDeJugador, avanza el nivel, mueve la camara y el
    // arma en mano, y corre las cinematicas, la pausa y el final. No usa PlayerInputDriver, CameraRig ni directores de la campana.
    public sealed class JuegoZombi : MonoBehaviour
    {
        public NivelZombi Nivel;
        public Camera Camara;

        public HudZombi Hud { get; private set; }
        public SupervivienteZombi Yo => Nivel.Supervivientes[Sesion.JugadorLocal];
        public JuegoEnRed Red { get; private set; }
        public bool EnCinematica => tomas != null;
        public bool Pausado { get; private set; }
        public float Rumbo { get => rumbo; set => rumbo = value; }
        public float Elevacion { get => elevacion; set => elevacion = value; }

        float corte;
        float rumbo, elevacion, sensibilidad, retroceso, sacudida;
        bool invertirY, linternaPrendida = true;
        Light linterna, fogonazo;
        Transform arma;
        AudioSource voz, efectos, alarma, viento;
        readonly AudioSource[] zumbidos = new AudioSource[2];
        readonly LineRenderer[] trazos = new LineRenderer[8];
        readonly float[] trazoHasta = new float[8];
        int trazo;
        Toma[] tomas;
        int toma;
        float enToma, saltando, gemido, derrota;
        bool esFinal, finalMostrado;
        int vidaPrevia;
        System.Random azar;

        void Start()
        {
            var args = System.Environment.GetCommandLineArgs();
            bool automatico = System.Array.IndexOf(args, AutoPartidaZombi.Argumento) >= 0;
            if (automatico) GuardadoZombi.RutaDePrueba = "Temp/partida_zombi_auto.json";
            var red = Sesion.Red;
            Armar(automatico ? 7 : red != null ? red.Semilla : System.Environment.TickCount & 0x7fffffff);
            if (automatico) gameObject.AddComponent<AutoPartidaZombi>().Iniciar(this, args);
            else { if (red == null || !red.EntroEnPartida) MostrarCinematica(Nivel.Intro, false); Cursor.lockState = CursorLockMode.Locked; }
        }

        public void Armar(int semilla)
        {
            RelojDeJuego.PedirEscala(1f);
            azar = new System.Random(semilla);
            Nivel.Preparar(semilla);
            // En red solo el anfitrion puebla el nivel; el cliente lo recibe.
            if (Sesion.TengoAutoridad) { Nivel.Empezar(); GuardadoZombi.AlEmpezar(Nivel); }
            GameLog.Line("[Zombis] capitulo " + Nivel.Capitulo + ", semilla " + semilla);
            sensibilidad = PlayerPrefs.GetFloat("sp_sensitivity", 0.15f);
            invertirY = PlayerPrefs.GetInt("sp_invert_y", 0) == 1;
            Camara.fieldOfView = 75f; Camara.nearClipPlane = 0.08f;
            Hud = HudZombi.Crear(Camara);
            linterna = new GameObject("Linterna").AddComponent<Light>();
            linterna.transform.SetParent(Camara.transform, false);
            linterna.type = LightType.Spot; linterna.range = 30f; linterna.spotAngle = 62f; linterna.innerSpotAngle = 30f;
            linterna.intensity = 2.6f; linterna.color = new Color(1f, 0.96f, 0.86f);
            fogonazo = new GameObject("Fogonazo").AddComponent<Light>();
            fogonazo.transform.SetParent(Camara.transform, false);
            fogonazo.transform.localPosition = new Vector3(0.2f, -0.1f, 0.9f);
            fogonazo.type = LightType.Point; fogonazo.range = 7f; fogonazo.intensity = 2.5f; fogonazo.color = new Color(1f, 0.7f, 0.3f); fogonazo.enabled = false;
            ArmarArma();
            voz = Fuente(); efectos = Fuente();
            alarma = Fuente(); alarma.loop = true; alarma.clip = SonidosZombi.Clip("alarma");
            viento = Fuente(); viento.loop = true; viento.clip = SonidosZombi.Clip("viento");
            viento.volume = 0.25f * AudioDirector.GainFor(SfxChannel.Ambient); viento.Play();
            for (int i = 0; i < zumbidos.Length; i++) { zumbidos[i] = Fuente(); zumbidos[i].loop = true; zumbidos[i].clip = SonidosZombi.Clip("zumbido"); }
            var mat = KitDeEnemigo.Material("trazo", new Color(1f, 0.85f, 0.4f), 0.3f, 0f, new Color(3f, 2f, 0.6f));
            for (int i = 0; i < trazos.Length; i++)
            {
                var l = new GameObject("Trazo" + i).AddComponent<LineRenderer>();
                l.sharedMaterial = mat; l.widthMultiplier = 0.018f; l.positionCount = 2; l.enabled = false;
                trazos[i] = l;
            }
            foreach (var s in Nivel.Supervivientes) { s.AlDisparar += Disparo; s.AlDisparar += SP.Vida.Fauna.FaunaDeNivel.TiroDeZombis; s.AlRecargar += q => Sonar(GenericSfx.GetWeaponReload(WeaponKind.Rifle), q == Yo ? 0.8f : 0.25f); s.AlEmpujar += q => Sonar(GenericSfx.Get(SfxKind.KnifeSwing), 0.7f); }
            Yo.GetComponent<CuerpoDeSuperviviente>().Mostrar(false);
            Nivel.AlAvisar += Hud.Cartel;
            Nivel.AlSonar += id => Sonar(id == "arma" ? GenericSfx.Get(SfxKind.AmmoPickup) : SonidosZombi.Clip(id), 0.8f);
            Nivel.AlCambiarDeFase += CambioDeFase;
            vidaPrevia = Yo.Salud.Current;
            if (Sesion.Red != null)
            {
                Red = new JuegoEnRed(Sesion.Red, Nivel);
                Red.AlAvisar = Hud.Cartel; Red.AlDisparar = Disparo;
                Red.AlSonar = id => Sonar(id == "arma" ? GenericSfx.Get(SfxKind.AmmoPickup) : SonidosZombi.Clip(id), 0.8f);
            }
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
            if (c != null) efectos.PlayOneShot(c, volumen * SonidosZombi.Volumen);
        }

        // Carabina y manos en primera persona.
        void ArmarArma()
        {
            arma = KitDeEnemigo.Nodo(Camara.transform, "ArmaEnMano", new Vector3(0.2f, -0.2f, 0.42f));
            var acero = KitDeEnemigo.Acero;
            var manga = KitDeEnemigo.Material("sobreviviente_0", CuerpoDeSuperviviente.Colores[0], 0.2f);
            var piel = KitDeEnemigo.Material("sobreviviente_piel", new Color(0.72f, 0.52f, 0.38f), 0.2f);
            KitDeEnemigo.Pieza(arma, "Cuerpo", MallaProcedural.Caja(new Vector3(0.055f, 0.085f, 0.32f), 0.012f), acero, Vector3.zero);
            KitDeEnemigo.Pieza(arma, "Canon", MallaProcedural.TroncoDeCono(0.014f, 0.014f, 0.26f, 8), KitDeEnemigo.Metal, new Vector3(0f, 0.015f, 0.28f), new Vector3(90f, 0f, 0f));
            KitDeEnemigo.Pieza(arma, "Cargador", MallaProcedural.Caja(new Vector3(0.035f, 0.13f, 0.06f), 0.008f), KitDeEnemigo.Caucho, new Vector3(0f, -0.09f, 0.05f), new Vector3(12f, 0f, 0f));
            KitDeEnemigo.Pieza(arma, "Mira", MallaProcedural.Caja(new Vector3(0.012f, 0.035f, 0.05f), 0.003f), KitDeEnemigo.Caucho, new Vector3(0f, 0.062f, 0.03f));
            KitDeEnemigo.Pieza(arma, "ManoD", MallaProcedural.Caja(new Vector3(0.07f, 0.08f, 0.08f), 0.02f), piel, new Vector3(0.01f, -0.075f, -0.07f));
            KitDeEnemigo.Pieza(arma, "MangaD", MallaProcedural.Caja(new Vector3(0.09f, 0.09f, 0.3f), 0.03f), manga, new Vector3(0.07f, -0.11f, -0.24f), new Vector3(-10f, -18f, 0f));
            KitDeEnemigo.Pieza(arma, "ManoI", MallaProcedural.Caja(new Vector3(0.075f, 0.07f, 0.08f), 0.02f), piel, new Vector3(-0.015f, -0.055f, 0.17f));
            KitDeEnemigo.Pieza(arma, "MangaI", MallaProcedural.Caja(new Vector3(0.085f, 0.085f, 0.34f), 0.03f), manga, new Vector3(-0.12f, -0.13f, 0.02f), new Vector3(-20f, 38f, 0f));
        }

        void Disparo(SupervivienteZombi s, Vector3 desde, Vector3 hasta)
        {
            bool mio = s == Yo;
            float d = Vector3.Distance(desde, Camara.transform.position);
            Sonar(GenericSfx.GetWeaponShot(WeaponKind.Rifle), mio ? 0.55f : Mathf.Clamp01(1f - d / 40f) * 0.3f);
            var l = trazos[trazo];
            trazoHasta[trazo] = 0.05f;
            trazo = (trazo + 1) % trazos.Length;
            Vector3 boca = mio ? arma.TransformPoint(new Vector3(0f, 0.015f, 0.42f)) : s.transform.TransformPoint(new Vector3(0.14f, 0.3f, 0.75f));
            l.SetPosition(0, boca); l.SetPosition(1, hasta); l.enabled = true;
            if (mio) { retroceso = 1f; fogonazo.enabled = true; }
        }

        void CambioDeFase(FaseDelNivel f)
        {
            if (f == FaseDelNivel.Alarma) alarma.Play();
            else alarma.Stop();
            if (f == FaseDelNivel.Alarma) sacudida = 0.6f;
            if (f == FaseDelNivel.Derrota) { derrota = 0f; Hud.Grande("EL GRUPO CAYO\nVolviendo al último punto de control..."); }
            else Hud.Grande("");
        }

        // ------------------------------------------------------------ cinematicas
        public void MostrarCinematica(Toma[] guion, bool final)
        {
            tomas = guion; toma = -1; esFinal = final; saltando = 0f;
            if (final) Posar();
            alarma.Stop();
            Hud.Cine(true);
            arma.gameObject.SetActive(false);
            linterna.enabled = false; fogonazo.enabled = false;
            foreach (var s in Nivel.Supervivientes) s.GetComponent<CuerpoDeSuperviviente>().Mostrar(true);
            SiguienteToma();
        }

        // Los que llegaron, en su sitio para la escena final.
        void Posar()
        {
            var sitios = Nivel.SitiosDelFinal;
            for (int i = 0; i < 4; i++)
            {
                var s = Nivel.Supervivientes[i];
                s.Teletransportar(sitios[i]);
                s.transform.rotation = Quaternion.Euler(0f, 180f + (i - 1.5f) * 14f, 0f);
            }
        }

        void SiguienteToma()
        {
            toma++; enToma = 0f;
            if (toma >= tomas.Length) { TerminarCinematica(); return; }
            var t = tomas[toma];
            voz.Stop();
            var clip = RecursosCache.Cargar<AudioClip>("Audio/Zombis/" + t.Voz);
            if (clip != null) voz.PlayOneShot(clip, AudioDirector.GainFor(SfxChannel.Voice));
            Dibujar(0f);
        }

        // Deja la cinematica en la toma 'indice', a la fraccion 'k' (para las capturas).
        public void IrAToma(int indice, float k)
        {
            toma = indice - 1; SiguienteToma();
            enToma = tomas[toma].Segundos * k;
            Dibujar(k);
        }

        void Dibujar(float k)
        {
            var t = tomas[toma];
            float s = Mathf.SmoothStep(0f, 1f, k);
            Nivel.AnimarCinematica(esFinal, toma, k);
            for (int i = 0; i < 4; i++)
                Nivel.Supervivientes[i].GetComponent<CuerpoDeSuperviviente>().Gesto = t.Quien.StartsWith(NombreConTilde(i), System.StringComparison.Ordinal) ? 1f : 0f;
            Vector3 pos = Vector3.Lerp(t.Desde, t.Hasta, s);
            Camara.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(Vector3.Lerp(t.MiraA, t.MiraB, s) - pos));
            bool primera = !esFinal && toma == 0;
            Hud.Subtitulo(t.Quien, t.Texto, primera ? HistoriaSalNegra.Titulo + "\n" + Nivel.TituloDelCapitulo : "", "Mantene [ESPACIO] para saltar");
            Hud.Negro(Mathf.Clamp01(1f - Mathf.Min(enToma, t.Segundos - enToma) / 0.4f));
            if (enToma <= 0f) Hud.Negro(0f);
        }

        static string NombreConTilde(int i) => i == 0 ? "Inés" : i == 3 ? "Elías" : NivelZombi.Nombres[i];

        public void TerminarCinematica()
        {
            tomas = null;
            Nivel.FinDeCinematica(esFinal);
            foreach (var s in Nivel.Supervivientes) s.GetComponent<CuerpoDeSuperviviente>().Gesto = 0f;
            voz.Stop();
            Hud.Cine(false);
            Hud.Subtitulo("", "", "", "");
            if (esFinal) { MostrarFinal(); return; }
            arma.gameObject.SetActive(true);
            linterna.enabled = linternaPrendida;
            Yo.GetComponent<CuerpoDeSuperviviente>().Mostrar(false);
        }

        void MostrarFinal()
        {
            finalMostrado = true;
            Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
            int vivos = 0;
            foreach (var s in Nivel.Supervivientes) if (s.Vivo) vivos++;
            bool hayMas = Nivel.Capitulo < ModoZombi.CantidadDeCapitulos && !Sesion.EnRed;
            Hud.Final("CAPITULO " + Nivel.Capitulo + " COMPLETADO", $"Tiempo {ProgresoDeNiveles.Formato(Nivel.Tiempo)}  ·  Infectados abatidos {Nivel.Bajas}\nSobrevivientes {vivos}/4  ·  Reanimaciones {Nivel.Reanimados}  ·  Caídas del grupo {Nivel.Derrotas}",
                hayMas ? (System.Action)Siguiente : null, Sesion.EnRed ? null : (System.Action)Reiniciar, AlMenu);
        }

        public void Reiniciar() { if (Sesion.EnRed) return; RelojDeJuego.PedirEscala(1f); GuardadoZombi.Continuando = true; SceneLoader.Cargar(ModoZombi.Escena(Nivel.Capitulo)); }
        public void Siguiente() { if (Sesion.EnRed) return; RelojDeJuego.PedirEscala(1f); GuardadoZombi.Continuando = true; SceneLoader.Cargar(ModoZombi.Escena(Nivel.Capitulo + 1)); }
        public void AlMenu() { if (Sesion.EnRed) { Sesion.Cerrar(); corte = float.MinValue; } RelojDeJuego.PedirEscala(1f); Cursor.lockState = CursorLockMode.None; SceneLoader.Cargar("SC_MainMenu"); }

        public void Pausar(bool si)
        {
            Pausado = si;
            RelojDeJuego.PedirEscala(si ? 0f : 1f);
            AudioListener.pause = si && !Sesion.EnRed;
            Cursor.lockState = si ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = si;
            Hud.Pausa(si, () => Pausar(false), Sesion.EnRed ? null : (System.Action)(() => { Pausar(false); Reiniciar(); }), () => { Pausar(false); AlMenu(); });
        }

        // ------------------------------------------------------------ cuadro
        void Update()
        {
            if (Nivel == null || !Nivel.Preparado || GetComponent<AutoPartidaZombi>() != null) return;
            if (Red != null && !PasoDeRed(Time.unscaledDeltaTime)) return;
            var t = Keyboard.current;
            var pad = Gamepad.current;
            if (!finalMostrado && !EnCinematica && ((t != null && t.escapeKey.wasPressedThisFrame) || (pad != null && pad.startButton.wasPressedThisFrame))) Pausar(!Pausado);
            // En red el juego no se detiene por la pausa de uno.
            if (finalMostrado || (Pausado && Red == null)) { Red?.Paso(Time.deltaTime); return; }
            float dt = Time.deltaTime;
            if (EnCinematica)
            {
                Red?.Paso(dt);
                enToma += dt;
                Dibujar(Mathf.Clamp01(enToma / tomas[toma].Segundos));
                bool salta = (t != null && t.spaceKey.isPressed) || (pad != null && pad.buttonSouth.isPressed);
                saltando = salta ? saltando + dt : 0f;
                if (saltando >= 1f) TerminarCinematica();
                else if (enToma >= tomas[toma].Segundos) SiguienteToma();
                return;
            }
            Avanzar(Pausado ? new ComandoDeJugador { Rumbo = rumbo, Elevacion = elevacion } : ComandoLocal(dt), dt);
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
            if (corte == 0f) { Hud.Grande(Red.Sesion.Motivo + "\nVolviendo al menú..."); Cursor.lockState = CursorLockMode.None; }
            corte += dt;
            if (corte >= 3f) { corte = float.MinValue; AlMenu(); }
            return false;
        }

        // Un cuadro de juego: comando del jugador local, simulacion del nivel y presentacion.
        public void Avanzar(in ComandoDeJugador comando, float dt)
        {
            if (!Nivel.Automatico) Sesion.Actual.EnviarComando(Sesion.JugadorLocal, comando);
            Nivel.Paso(dt);
            Red?.Paso(dt);
            // Cada jugador guarda en su maquina los capitulos que termino.
            if (!Sesion.TengoAutoridad && Nivel.Fase == FaseDelNivel.Completado && !finalMostrado) ModoZombi.CompletarCapitulo(Nivel.Capitulo);
            if (Nivel.Automatico && Sesion.Actual.TryComando(0, out var c)) { rumbo = Mathf.MoveTowardsAngle(rumbo, c.Rumbo, 400f * dt); elevacion = Mathf.MoveTowards(elevacion, c.Elevacion, 200f * dt); }
            Presentar(dt);
            if (Nivel.Fase == FaseDelNivel.Completado && !EnCinematica && !finalMostrado) MostrarCinematica(Nivel.Final, true);
        }

        ComandoDeJugador ComandoLocal(float dt)
        {
            var c = new ComandoDeJugador();
            var t = Keyboard.current;
            var r = Mouse.current;
            var pad = Gamepad.current;
            Vector2 mirar = Vector2.zero;
            if (t != null)
            {
                c.Mover = new Vector2((t.dKey.isPressed ? 1f : 0f) - (t.aKey.isPressed ? 1f : 0f), (t.wKey.isPressed ? 1f : 0f) - (t.sKey.isPressed ? 1f : 0f));
                c.Recargar = t.rKey.isPressed; c.Usar = t.eKey.isPressed; c.Habilidad = t.qKey.isPressed; c.Empujar = t.vKey.isPressed;
                if (t.fKey.wasPressedThisFrame) linternaPrendida = !linternaPrendida;
            }
            if (r != null)
            {
                if (r.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked) Cursor.lockState = CursorLockMode.Locked;
                mirar = r.delta.ReadValue() * sensibilidad;
                c.Disparar = r.leftButton.isPressed;
                c.Empujar |= r.rightButton.isPressed;
            }
            if (pad != null)
            {
                c.Mover = Vector2.ClampMagnitude(c.Mover + pad.leftStick.ReadValue(), 1f);
                mirar += pad.rightStick.ReadValue() * (160f * dt);
                c.Disparar |= pad.rightTrigger.isPressed; c.Empujar |= pad.leftTrigger.isPressed;
                c.Recargar |= pad.buttonWest.isPressed; c.Usar |= pad.buttonSouth.isPressed; c.Habilidad |= pad.buttonNorth.isPressed;
                if (pad.rightShoulder.wasPressedThisFrame) linternaPrendida = !linternaPrendida;
            }
            rumbo += mirar.x;
            elevacion = Mathf.Clamp(elevacion + (invertirY ? -mirar.y : mirar.y), -75f, 75f);
            c.Rumbo = rumbo; c.Elevacion = elevacion;
            c.SinLuz = !linternaPrendida;
            return c;
        }

        public void Linterna(bool si) => linterna.enabled = si;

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
            if (!EnCinematica)
            {
                var yo = Yo;
                // Muerto: se mira desde el hombro de quien siga en pie.
                var ver = yo.Vivo ? yo : Nivel.Lider() ?? yo;
                float altura = !yo.Vivo ? 1.3f : yo.EnPie ? SupervivienteZombi.AlturaDeOjos : -0.35f;
                var giro = Quaternion.Euler(-elevacion, rumbo, yo.Estado == EstadoDeSuperviviente.Caido ? 12f : 0f);
                Vector3 pos = ver.transform.position + Vector3.up * altura - (yo.Vivo ? Vector3.zero : giro * Vector3.forward * 2.2f);
                // El cliente recibe 20 posiciones por segundo: la camara las suaviza.
                if (Red != null && !Sesion.TengoAutoridad && (pos - Camara.transform.position).sqrMagnitude < 9f) pos = Vector3.Lerp(Camara.transform.position, pos, 1f - Mathf.Exp(-18f * dt));
                if (sacudida > 0f) pos += new Vector3((float)azar.NextDouble() - 0.5f, (float)azar.NextDouble() - 0.5f, 0f) * (0.12f * sacudida);
                Camara.transform.SetPositionAndRotation(pos, giro);
                for (int i = 0; i < 4; i++)
                    if (Nivel.Supervivientes[i] != yo) Nivel.Supervivientes[i].GetComponent<CuerpoDeSuperviviente>().DejarVer(pos);
                arma.gameObject.SetActive(yo.Vivo && !yo.Cargando);
                arma.localPosition = new Vector3(0.2f, -0.2f - (yo.Recargando > 0f ? 0.16f : 0f) - (yo.Curando > 0f ? 0.3f : 0f), 0.42f - 0.05f * retroceso);
                if (!Nivel.Automatico) yo.Linterna = linternaPrendida;
                linterna.enabled = yo.Linterna && yo.Vivo;
                SP.Zombis.VestuarioZombi.AjustarCarteles(Camara.transform.position);
                linterna.intensity = ModoZombi.IntensidadDeLinterna(Camara.transform, 2.6f);
                if (yo.Salud.Current < vidaPrevia) { Hud.Golpe((vidaPrevia - yo.Salud.Current) * 0.025f); Sonar(GenericSfx.Get(SfxKind.Wounded), 0.5f); sacudida = Mathf.Max(sacudida, 0.3f); }
                vidaPrevia = yo.Salud.Current;
                Hud.Refrescar(Nivel, yo, dt);
                Hud.Ceguera(yo.Vivo ? Nivel.Cegado(yo.Jugador) : 0f);
            }
            SonidoDeInfectados(dt);
        }

        void SonidoDeInfectados(float dt)
        {
            int n = 0, alertas = 0;
            foreach (var e in Nivel.Especiales)
            {
                if (!(e is InfectadoCampanero) || !e.Salud.IsAlive || n >= zumbidos.Length) continue;
                float d = Vector3.Distance(e.transform.position, Camara.transform.position);
                float v = Mathf.Clamp01(1f - d / 35f) * 0.6f * SonidosZombi.Volumen;
                zumbidos[n].volume = v;
                if (v > 0f && !zumbidos[n].isPlaying) zumbidos[n].Play();
                n++;
            }
            for (; n < zumbidos.Length; n++) zumbidos[n].Stop();
            foreach (var i in Infectado.Vivos) if (i.Alerta && i.Salud.IsAlive) alertas++;
            gemido -= dt;
            if (gemido <= 0f && alertas > 0) { gemido = Mathf.Max(0.35f, 2.5f - alertas * 0.15f); Sonar(SonidosZombi.Clip("gemido"), 0.45f); }
        }

        void OnDestroy()
        {
            AudioListener.pause = false;
            if (Pausado) RelojDeJuego.PedirEscala(1f);
        }
    }
}
