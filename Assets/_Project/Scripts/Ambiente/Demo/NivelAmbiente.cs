using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using SP.Combat;
using SP.Core;

namespace SP.Ambiente
{
    public enum EstadoAmbiente { Jugando, Ganado, Perdido }

    public sealed class Interaccion
    {
        public string Texto;
        public Vector3 Donde;
        public float Radio = 2.4f, Segundos = 2f, Avance;
        public bool Hecha;
        public System.Func<bool> Disponible;
        public System.Action Al;
        public Renderer Luz;
    }

    // Base de los niveles de demostracion: arma todo por codigo (la escena solo tiene este componente), mueve jugador, enemigos,
    // balas y peligros, y decide la victoria. Avanza con Paso(mando, dt): lo usan la persona, el bot y las pruebas.
    public abstract class NivelAmbiente : MonoBehaviour, SP.Presentation.IAnfitrionDePausa
    {
        public const string EscenaDeVias = "Amb_Vias", EscenaDeTemporal = "Amb_Temporal";
        public bool Automatico;
        public JugadorAmbiente Jugador { get; private set; }
        public Camera Camara { get; private set; }
        public HudAmbiente Hud { get; private set; }
        public EstadoAmbiente Estado { get; private set; }
        public float Tiempo { get; private set; }
        public int Bajas { get; private set; }
        public int BalasDesviadas { get; private set; }
        public readonly List<Hostil> Hostiles = new List<Hostil>();
        public readonly List<Peligro> Peligros = new List<Peligro>();
        public readonly List<Interaccion> Interacciones = new List<Interaccion>();
        public Interaccion InteraccionCerca { get; private set; }

        sealed class Bala { public Vector3 pos, vel, origen; public float edad; public bool viva; public LineRenderer l; }
        readonly Bala[] balas = new Bala[24];
        readonly HashSet<Hostil> contados = new HashSet<Hostil>(64);   // con lugar de entrada: la primera baja no pide memoria
        int bala, creados, vidaPrevia;
        float rumbo, elevacion, retroceso, sensibilidad;
        Transform arma;
        AudioSource voz;
        bool armado;
        protected Transform escenario;
        // Marcas luminosas de la zona de llegada: con el cartel de fin el jugador esta parado encima y tapan la pantalla.
        public readonly List<GameObject> MarcasDeLlegada = new List<GameObject>();

        public abstract string TextoDelObjetivo();
        protected abstract void Construir();
        protected abstract void AvanzarNivel(float dt);
        // Guia del bot: adonde ir ahora y si conviene esperar.
        public abstract Vector3 Destino(out bool esperar, out bool usar);
        protected virtual Vector3 Inicio => new Vector3(0f, 0.1f, 0f);

        void Start()
        {
            Armar();
            var args = System.Environment.GetCommandLineArgs();
            if (System.Array.IndexOf(args, AutoPartidaAmbiente.Argumento) >= 0) gameObject.AddComponent<AutoPartidaAmbiente>().Iniciar(this, args);
            else { Cursor.lockState = CursorLockMode.Locked; MostrarPrimerosPasos(); SP.Presentation.Pausa.Registrar(this); }
        }

        protected virtual void MostrarPrimerosPasos() { }

        public void Armar()
        {
            if (armado) return;
            armado = true;
            RelojDeJuego.PedirEscala(1f);
            escenario = new GameObject("Escenario").transform;
            escenario.SetParent(transform, false);
            var cam = new GameObject("CamaraAmbiente") { tag = "MainCamera" };
            cam.transform.SetParent(transform, false);
            Camara = cam.AddComponent<Camera>();
            Camara.fieldOfView = 75f; Camara.nearClipPlane = 0.08f; Camara.farClipPlane = 400f;
            cam.AddComponent<AudioListener>();
            Construir();
            SP.Sonido.SonidosDeAmbiente.Precalentar();
            foreach (var id in new[] { "disparo", "alerta", "trueno", "explosion", "bocina" }) KitDeAmbiente.Sonido(id);
            KitDeAmbiente.PrepararFuentes();
            SP.Sonido.AudioTotal.Preparar();
            // La primera cura arma cosas de una sola vez en el bus (aviso sin cantidad: nadie reacciona).
            SP.Core.EventBus.Instance.Publish(new SP.Core.HealedEvent(-1, 0, 0));
            Camara.clearFlags = CameraClearFlags.SolidColor; Camara.backgroundColor = RenderSettings.fogColor;
            var j = new GameObject("Jugador");
            j.transform.SetParent(transform, false);
            j.transform.position = Inicio;
            Jugador = j.AddComponent<JugadorAmbiente>();
            Jugador.Armar();
            vidaPrevia = Jugador.Salud.Current;
            ArmarArma();
            voz = gameObject.AddComponent<AudioSource>(); voz.playOnAwake = false;
            var mt = KitDeAmbiente.Solido("trazo_jugador", Color.black, 0f, 0f, new Color(0.6f, 2.4f, 3.2f));
            for (int i = 0; i < balas.Length; i++)
            {
                var g = new GameObject("Bala" + i); g.transform.SetParent(transform, false);
                var l = g.AddComponent<LineRenderer>();
                l.sharedMaterial = mt; l.widthMultiplier = 0.035f; l.positionCount = 2; l.enabled = false;
                balas[i] = new Bala { l = l };
            }
            Hud = HudAmbiente.Crear(transform, Camara);
            sensibilidad = PlayerPrefs.GetFloat("sp_sensitivity", 0.15f);
            PonerCamara(0f);
            Hud.Refrescar(this, 0f);
        }

        void ArmarArma()
        {
            arma = SP.Enemigos.KitDeEnemigo.Nodo(Camara.transform, "Arma", new Vector3(0.22f, -0.22f, 0.45f));
            var acero = KitDeAmbiente.Solido("chasis", new Color(0.12f, 0.12f, 0.13f), 0.3f, 0.4f);
            var manga = KitDeAmbiente.Solido("manga", new Color(0.2f, 0.27f, 0.18f));
            KitDeAmbiente.Caja(arma, "Cuerpo", Vector3.zero, new Vector3(0.06f, 0.09f, 0.34f), acero, false);
            KitDeAmbiente.Caja(arma, "Canon", new Vector3(0f, 0.02f, 0.3f), new Vector3(0.025f, 0.025f, 0.28f), acero, false);
            KitDeAmbiente.Caja(arma, "Cargador", new Vector3(0f, -0.1f, 0.05f), new Vector3(0.04f, 0.14f, 0.07f), acero, false);
            KitDeAmbiente.Caja(arma, "Manga", new Vector3(0.07f, -0.11f, -0.2f), new Vector3(0.1f, 0.1f, 0.32f), manga, false, new Vector3(-10f, -18f, 0f));
        }

        // ------------------------------------------------------------ piezas para los niveles
        protected T Poner<T>(string nombre, Vector3 pos, System.Action<T> ajustar) where T : Peligro
        {
            var g = new GameObject(nombre);
            g.transform.SetParent(transform, false);
            g.transform.position = pos;
            var p = g.AddComponent<T>();
            p.Manual = true;
            ajustar(p);
            p.Asegurar();
            Peligros.Add(p);
            return p;
        }

        protected Hostil Enemigo(float x, float z)
        {
            var h = Hostil.Crear(transform, creados++, new Vector3(x, 0.05f, z));
            Hostiles.Add(h);
            return h;
        }

        protected GameObject Bloque(Vector3 pos, Vector3 tam, Material m, float giro = 0f, bool solido = true)
            => KitDeAmbiente.Caja(escenario, "Bloque", pos, tam, m, solido, new Vector3(0f, giro, 0f));

        protected Interaccion Usable(string texto, Vector3 donde, float segundos, System.Action al)
        {
            var metal = KitDeAmbiente.Solido("tablero", new Color(0.75f, 0.6f, 0.08f), 0.4f, 0.3f);
            Bloque(donde + new Vector3(0f, 0.7f, 0.5f), new Vector3(0.8f, 1.4f, 0.4f), metal);
            var luz = SP.Enemigos.KitDeEnemigo.Pieza(escenario, "Piloto", SP.Enemigos.MallaProcedural.Cupula(0.16f),
                KitDeAmbiente.Solido("piloto", new Color(0.3f, 0.3f, 0.3f), 0.7f, 0f, Color.black), donde + new Vector3(0f, 1.42f, 0.5f));
            SP.Enemigos.KitDeEnemigo.Iluminar(luz, new Color(1f, 0.15f, 0.05f), 4f);
            var i = new Interaccion { Texto = texto, Donde = donde, Segundos = segundos, Al = al, Luz = luz };
            Interacciones.Add(i);
            return i;
        }

        protected void Ambiente(Color cielo, Color luz, float intensidad, Color sol, float alturaDelSol, float niebla)
        {
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = luz;
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = cielo; RenderSettings.fogDensity = niebla;
            var s = new GameObject("Sol").AddComponent<Light>();
            s.transform.SetParent(escenario, false);
            s.type = LightType.Directional; s.color = sol; s.intensity = intensidad; s.shadows = LightShadows.Soft;
            s.transform.rotation = Quaternion.Euler(alturaDelSol, -35f, 0f);
        }

        protected void Farol(Vector3 pos)
        {
            var poste = KitDeAmbiente.Solido("poste_luz", new Color(0.2f, 0.21f, 0.23f), 0.4f, 0.5f);
            Bloque(pos + Vector3.up * 2.5f, new Vector3(0.2f, 5f, 0.2f), poste);
            Bloque(pos + Vector3.up * 5f, new Vector3(0.6f, 0.22f, 0.6f), KitDeAmbiente.Solido("foco_calido", Color.white, 0.5f, 0f, new Color(2.5f, 1.9f, 1f)), 0f, false);
            var l = new GameObject("LuzDeFarol").AddComponent<Light>();
            l.transform.SetParent(escenario, false); l.transform.position = pos + Vector3.up * 4.6f;
            l.type = LightType.Point; l.range = 18f; l.intensity = 14f; l.color = new Color(1f, 0.82f, 0.55f);
        }

        public string AvisoActual()
        {
            var p = Jugador.transform.position;
            foreach (var peligro in Peligros)
            {
                if (peligro == null) continue;
                var a = peligro.Aviso(p);
                if (a != null) return a;
            }
            return "";
        }

        // ------------------------------------------------------------ paso
        public void Paso(in MandoAmbiente m, float dt)
        {
            Armar();
            Physics.SyncTransforms();
            // Fuera de Play (pruebas) no corre el paso de fisica y las consultas siguen viendo a los CharacterController donde
            // estaban antes de Move (medido: rayo y OverlapSphere no los encontraban). Se da el mismo paso que da el juego.
            if (!Application.isPlaying)
            {
                var modo = Physics.simulationMode;
                Physics.simulationMode = SimulationMode.Script;
                Physics.Simulate(dt);
                Physics.simulationMode = modo;
            }
            if (Estado == EstadoAmbiente.Jugando)
            {
                Tiempo += dt;
                if (Jugador.Paso(m, dt)) Disparar();
                else if (Jugador.Salud.IsAlive) { Jugador.Rumbo = m.rumbo; }
                Usar(m.usar, dt);
                foreach (var h in Hostiles)
                {
                    h.Paso(Jugador, dt);
                    if (!h.Salud.IsAlive && contados.Add(h)) Bajas++;
                }
                AvanzarNivel(dt);
            }
            foreach (var p in Peligros) if (p != null && p.Manual) p.Paso(dt);
            MoverBalas(dt);
            if (Estado == EstadoAmbiente.Jugando && (!Jugador.Salud.IsAlive || Jugador.transform.position.y < -8f)) 
            {
                Estado = EstadoAmbiente.Perdido; SP.Mensajeria.Suena.Ambiente.Fin(false);
                // Fase 3: donde y por que cayo, y fin de partida. Puntaje de una derrota: 10 por baja.
                SP.Metricas.Partida.Muerte(Jugador.Salud.IsAlive ? "caida_al_vacio" : "ambiente", Jugador.transform.position);
                SP.Metricas.Partida.Terminar(false, Bajas * 10, Jugador.Salud.IsAlive ? "caida_al_vacio" : "sin_vida", Bajas, -1, -1, -1, Tiempo);
            }
            if (Jugador.Salud.Current < vidaPrevia) Hud.Golpe((vidaPrevia - Jugador.Salud.Current) / 60f);
            vidaPrevia = Jugador.Salud.Current;
            PonerCamara(dt);
            Hud.Refrescar(this, dt);
        }

        protected void Ganar()
        {
            if (Estado != EstadoAmbiente.Jugando) return;
            Estado = EstadoAmbiente.Ganado;
            // Fase 3: fin de partida (metricas y record). Puntaje: 500 por llegar + 10 por baja + 1 por segundo que sobro de 5 minutos.
            SP.Metricas.Partida.Terminar(true, 500 + Bajas * 10 + Mathf.Max(0, 300 - Mathf.RoundToInt(Tiempo)), "llegada", Bajas, -1, -1, -1, Tiempo);
            foreach (var marca in MarcasDeLlegada) marca.SetActive(false);
            SP.Mensajeria.Suena.Ambiente.Fin(true);
            SP.UI.Modos.CatalogoDeModos.MarcarGanado("catastrofes");
            GameLog.Line("[Ambiente] nivel ganado en " + Mathf.RoundToInt(Tiempo) + " s");
        }

        void Usar(bool apretado, float dt)
        {
            InteraccionCerca = null;
            foreach (var i in Interacciones)
            {
                if (i.Hecha || (i.Disponible != null && !i.Disponible())) continue;
                var d = i.Donde - Jugador.transform.position; d.y = 0f;
                if (d.magnitude > i.Radio) { i.Avance = 0f; continue; }
                InteraccionCerca = i;
                i.Avance = apretado ? i.Avance + dt : 0f;
                if (i.Avance >= i.Segundos)
                {
                    i.Hecha = true; InteraccionCerca = null;
                    if (i.Luz != null) SP.Enemigos.KitDeEnemigo.Iluminar(i.Luz, new Color(0.1f, 1f, 0.3f), 4f);
                    SP.Mensajeria.Suena.Ambiente.Interaccion(i.Donde);
                    i.Al?.Invoke();
                }
                break;
            }
        }

        void Disparar()
        {
            var b = balas[bala]; bala = (bala + 1) % balas.Length;
            b.pos = b.origen = Jugador.Ojos + Jugador.Mirada * 0.5f;
            b.vel = Jugador.Mirada * 130f; b.edad = 0f; b.viva = true;
            SP.Metricas.Partida.ContarDisparo();
            retroceso = 1f;
            if (Application.isPlaying) SP.Mensajeria.Suena.UnaVez(voz, KitDeAmbiente.Sonido("disparo"), 0.5f * KitDeAmbiente.Volumen);
        }

        void MoverBalas(float dt)
        {
            foreach (var b in balas)
            {
                if (!b.viva) continue;
                b.edad += dt;
                var antes = b.pos;
                var deriva = Viento.DerivaDeBala(b.pos);
                b.vel += deriva * dt;
                var tramo = b.vel * dt;
                bool choca = Physics.Raycast(b.pos, tramo.normalized, out var g, tramo.magnitude, ~0, QueryTriggerInteraction.Ignore) && g.collider.gameObject != Jugador.gameObject;
                if (choca)
                {
                    b.pos = g.point; b.viva = false;
                    var h = g.collider.GetComponentInParent<Health>();
                    if (h != null) { h.TakeDamage(JugadorAmbiente.DanoPorTiro, JugadorAmbiente.Id); SP.Metricas.Partida.ContarAcierto(); }
                    KitDeAmbiente.Estallido(g.point, h != null ? new Color(1f, 0.5f, 0.2f, 1f) : new Color(0.8f, 0.8f, 0.7f, 0.8f), 7, 3f, 0.12f, 0.3f);
                }
                else b.pos += tramo;
                if (b.viva && deriva.sqrMagnitude > 1f && b.edad - dt <= 0f) BalasDesviadas++;
                if (b.edad > 1.2f) b.viva = false;
                var dir = b.vel.normalized;
                b.l.enabled = b.viva && (b.pos - b.origen).magnitude > 2.5f;
                b.l.SetPosition(0, b.pos - dir * Mathf.Min(3f, (b.pos - b.origen).magnitude - 2f)); b.l.SetPosition(1, b.pos);
            }
        }

        float terminoEn = -1f;

        void PonerCamara(float dt)
        {
            retroceso = Mathf.MoveTowards(retroceso, 0f, dt * 7f);
            Sacudida.Oyente = Jugador.Ojos;
            float s = Sacudida.Tomar(dt);
            var temblor = new Vector3(Mathf.PerlinNoise(Tiempo * 23f, 0f) - 0.5f, Mathf.PerlinNoise(0f, Tiempo * 27f) - 0.5f, 0f) * s;
            Camara.transform.SetPositionAndRotation(Jugador.Ojos + temblor * 0.35f,
                Quaternion.Euler(-Jugador.Elevacion + temblor.y * 5f - retroceso * 0.6f, Jugador.Rumbo + temblor.x * 5f, temblor.x * 4f));
            arma.localPosition = new Vector3(0.22f, -0.22f, 0.45f - retroceso * 0.05f);
        }

        void Update()
        {
            if (Automatico || SP.Historia.EscenaDeHistoria.CapturaEsc) return;
            // Fase 3: Esc ya no saca al menu de un golpe: abre la pausa comun (PauseController), y con la pausa abierta
            // este modo no lee nada (antes la camara seguia girando con el mouse).
            if (SP.Presentation.Pausa.Abierta) return;
            var t = Keyboard.current; var r = Mouse.current; var g = Gamepad.current;
            // Fase 4 (A3): al terminar solo respondia el teclado; con el dedo, el mouse o el mando no se podia salir, y el Esc que ofrece la
            // derrota no hacia nada. El segundo de espera es para que el ultimo tiro no cuente como respuesta.
            if (Estado == EstadoAmbiente.Jugando) terminoEn = -1f;
            else
            {
                if (terminoEn < 0f) terminoEn = Time.unscaledTime;
                bool toco = Time.unscaledTime - terminoEn > 1f && (r != null && r.leftButton.wasPressedThisFrame || Toque.Empezo || g != null && g.buttonSouth.wasPressedThisFrame);
                bool menu = SP.UI.Inicio.Atras.Pedido() || Estado == EstadoAmbiente.Ganado && toco;
                if (menu || toco)
                {
                    Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
                    SceneLoader.Cargar(menu ? "SC_MainMenu" : SceneManager.GetActiveScene().name);
                    return;
                }
            }
            if (t != null)
            {
                if (Estado != EstadoAmbiente.Jugando && t.rKey.wasPressedThisFrame) { SceneLoader.Cargar(SceneManager.GetActiveScene().name); return; }   // fase 3: reintentar tambien pasa por la carga
                if (Estado == EstadoAmbiente.Ganado && t.enterKey.wasPressedThisFrame) { Cursor.lockState = CursorLockMode.None; SceneLoader.Cargar("SC_MainMenu"); return; }
            }
            var m = new MandoAmbiente();
            if (r != null) { var d = SP.Player.MiraDelMouse.Delta(r) * sensibilidad; rumbo += d.x; elevacion += d.y; m.disparar = r.leftButton.isPressed; }
            if (t != null)
            {
                m.mover = new Vector2((t.dKey.isPressed ? 1 : 0) - (t.aKey.isPressed ? 1 : 0), (t.wKey.isPressed ? 1 : 0) - (t.sKey.isPressed ? 1 : 0));
                m.usar = t.eKey.isPressed; m.saltar = t.spaceKey.wasPressedThisFrame; m.recargar = t.rKey.wasPressedThisFrame; m.correr = t.leftShiftKey.isPressed;
            }
            if (g != null)
            {
                m.mover += g.leftStick.ReadValue();
                var d = g.rightStick.ReadValue() * (150f * Time.deltaTime); rumbo += d.x; elevacion += d.y;
                m.disparar |= g.rightTrigger.isPressed; m.usar |= g.buttonWest.isPressed; m.saltar |= g.buttonSouth.wasPressedThisFrame; m.recargar |= g.buttonNorth.wasPressedThisFrame;
            }
            elevacion = Mathf.Clamp(elevacion, -80f, 80f);
            m.rumbo = rumbo; m.elevacion = elevacion;
            Paso(m, Mathf.Min(Time.deltaTime, 0.05f));
        }

        // ------------------------------------------------------------ fase 3: pausa comun (PauseController)
        // Antes Esc sacaba al menu sin preguntar y no habia pausa. Ahora abre la pausa de todo el juego; R (reintentar) y
        // Enter (seguir tras ganar) quedan como estaban.
        bool SP.Presentation.IAnfitrionDePausa.PuedePausar => !Automatico && Estado == EstadoAmbiente.Jugando;
        bool SP.Presentation.IAnfitrionDePausa.QuiereElPuntero => !Automatico && Estado == EstadoAmbiente.Jugando && !SP.Presentation.Pausa.Abierta;
        bool SP.Presentation.IAnfitrionDePausa.EnRed => false;
        bool SP.Presentation.IAnfitrionDePausa.AtrasAntesDePausar() => false;
        void SP.Presentation.IAnfitrionDePausa.AlCambiarLaPausa(bool abierta) { }
        void SP.Presentation.IAnfitrionDePausa.AccionesDePausa(System.Collections.Generic.List<SP.Presentation.AccionDePausa> lista)
        {
            lista.Add(new SP.Presentation.AccionDePausa("REINICIAR", () => { RelojDeJuego.PedirEscala(1f); SceneLoader.Cargar(SceneManager.GetActiveScene().name); }));   // por SceneLoader: se ve la pantalla de carga
        }
        string SP.Presentation.IAnfitrionDePausa.RotuloDeSalida => "VOLVER AL MENÚ";
        void SP.Presentation.IAnfitrionDePausa.Salir() { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; SceneLoader.Cargar("SC_MainMenu"); }
        protected virtual void OnDestroy() => SP.Presentation.Pausa.Quitar(this);
    }
}
