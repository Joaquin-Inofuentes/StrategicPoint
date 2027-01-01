using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using SP.Combat;
using SP.Core;
using SP.Presentation;

namespace SP.Moba
{
    // Conduce el modo MOBA: seleccion de heroe, entrada, camara, sonido y la simulacion. Sin red y sin los sistemas de la campana.
    public sealed partial class JuegoMoba : MonoBehaviour, SP.Presentation.IAnfitrionDePausa
    {
        public const string Escena = "SC_Moba";
        public static bool EsEscena(string escena) => escena != null && escena.StartsWith(Escena, StringComparison.Ordinal);

        public Camera Camara;
        public SimMoba Sim { get; private set; }
        public UnidadHeroe Yo { get; private set; }
        public VistaMoba Vista { get; private set; }
        public HudMoba Hud { get; private set; }
        public int Elegido { get; private set; }
        public Dificultad DificultadElegida { get; private set; } = Dificultad.Normal;
        public bool Pausado { get; private set; }

        Vector2 foco;
        float zoom = 1f, proximaOrden;
        bool avanzarAtacando;
        AudioSource voz;
        readonly Dictionary<SfxKind, float> ultimoSonido = new Dictionary<SfxKind, float>();
        readonly Dictionary<SfxKind, AudioClip> clips = new Dictionary<SfxKind, AudioClip>();

        void Start()
        {
            RelojDeJuego.PedirEscala(1f);
            Hud = HudMoba.Crear(Camara);
            voz = gameObject.AddComponent<AudioSource>();
            voz.playOnAwake = false; voz.spatialBlend = 0f;
            if (EventSystem.current == null) new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
            SP.Presentation.Pausa.Registrar(this);
            Elegido = Mathf.Clamp(PlayerPrefs.GetInt("sp_moba_heroe", 0), 0, DatosMoba.Heroes.Length - 1);
            DificultadElegida = (Dificultad)Mathf.Clamp(PlayerPrefs.GetInt("sp_moba_dificultad", 1), 0, 2);
            // [fase 3] Desde el menu se entra directo: el heroe y la dificultad ya se eligieron en la pantalla de mapas. La seleccion sigue
            // existiendo para la partida en red, las pruebas y "ELEGIR OTRO HEROE" de la pausa.
            bool directo = EntrarDirecto && !EnRed;
            EntrarDirecto = false;
            if (directo) Jugar(); else MostrarSeleccion();
            var args = Environment.GetCommandLineArgs();
            if (Array.IndexOf(args, AutoPartidaMoba.Argumento) >= 0) gameObject.AddComponent<AutoPartidaMoba>().Iniciar(this, args);
            if (Array.IndexOf(args, EntradaSimuladaMoba.Argumento) >= 0) gameObject.AddComponent<EntradaSimuladaMoba>().Iniciar(this, args);
        }

        public const string PrefHeroe = "sp_moba_heroe", PrefDificultad = "sp_moba_dificultad";
        // La pone el menu justo antes de cargar la escena; se consume en Start.
        public static bool EntrarDirecto;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ReiniciarEntrada() => EntrarDirecto = false;

        public void MostrarSeleccion()
        {
            SP.Player.PerfilTactil.Dejar(); Camara.transform.SetPositionAndRotation(new Vector3(75f, 60f, 20f), Quaternion.Euler(50f, 0f, 0f));
            Hud.Seleccion(Elegido, DificultadElegida, i => { Elegido = i; MostrarSeleccion(); }, d => { DificultadElegida = d; MostrarSeleccion(); },
                () => { PlayerPrefs.SetInt("sp_moba_heroe", Elegido); PlayerPrefs.SetInt("sp_moba_dificultad", (int)DificultadElegida); Jugar(); }, AlMenu);
        }

        public void Jugar() { if (EnRed) ElegirEnRed(); else Empezar(Environment.TickCount & 0x7fffffff); }
        public void Elegir(int heroe) => Elegido = Mathf.Clamp(heroe, 0, DatosMoba.Heroes.Length - 1);

        // Equipos de tres sin heroes repetidos en toda la partida (los avisos nombran al heroe). La persona empieza en el carril norte.
        public static (int[] aurora, int[] ceniza) Equipos(int semilla, int elegido)
        {
            var azar = new System.Random(semilla);
            int[] Mezcla()
            {
                var l = new int[DatosMoba.Heroes.Length];
                for (int i = 0; i < l.Length; i++) l[i] = i;
                for (int i = l.Length - 1; i > 0; i--) { int j = azar.Next(i + 1); (l[i], l[j]) = (l[j], l[i]); }
                return l;
            }
            var mios = new List<int>(Mezcla());
            mios.Remove(elegido);
            mios.Insert(0, elegido);
            var propios = mios.GetRange(0, DatosMoba.PorEquipo);
            var suyos = new List<int>(Mezcla());
            suyos.RemoveAll(propios.Contains);
            return (propios.ToArray(), suyos.GetRange(0, DatosMoba.PorEquipo).ToArray());
        }

        public void Empezar(int semilla)
        { SP.Player.PerfilTactil.Usar(this, "moba");
            var (a, c) = Equipos(semilla, Elegido);
            Montar(new SimMoba(semilla, a, c, Dificultad.Normal, DificultadElegida), !SP.Ai.Goap.InterruptorGoap.Activo, 0);   // mismo -goapoff y misma opcion que los demas modos
            GameLog.Line($"[Moba] partida {semilla}: {Yo.Nombre}, dificultad {DificultadElegida}");
        }

        void Montar(SimMoba sim, bool sinPlanificador, int mio)
        {
            Sim = sim;
            PrepararSonidos();
            Sim.Registro = GameLog.Line;
            Sim.RegistroAlInstante = System.Array.IndexOf(Environment.GetCommandLineArgs(), "-goaplog") >= 0;
            Sim.SinPlanificador = sinPlanificador;
            Yo = Sim.Heroes[mio];
            Yo.Bot.Activo = false;
            Yo.ElijeSusRangos = true;
            Vista = new GameObject("VistaMoba").AddComponent<VistaMoba>();
            Vista.Armar(Sim);
            Vista.Observador = Yo.Bando;
            Vista.Sincronizar(0f);
            Vista.Marcar(Yo);
            Hud.Armar(Sim, Yo, Vista.Plano, i => { if (Hacer(Op.Comprar, x: i)) Sonar(SfxKind.AmmoPickup, 0.7f); }, i => Lanzar(i, ApuntadoAutomatico(i)), h => Relevar(h));
            foco = Yo.Pos;
            Colocar();
            SP.Tutorial.Modos.ModoMoba.Iniciar(this);
        }

        void Sonar(SfxKind k, float volumen)
        {
            ultimoSonido.TryGetValue(k, out float u);
            if (Time.unscaledTime - u < 0.09f) return;
            ultimoSonido[k] = Time.unscaledTime;
            if (!clips.TryGetValue(k, out var clip)) clips[k] = clip = GenericSfx.Get(k);   // Get arma el nombre en cada llamada
            if (clip != null) SP.Mensajeria.Suena.UnaVez(voz, clip, volumen * AudioDirector.GainFor(SfxChannel.Sfx));
        }

        void Update()
        {
            if (Sim == null || GetComponent<AutoPartidaMoba>() != null) return;
            var t = Keyboard.current;
            var pad = Gamepad.current;
            if ((Pausado && !EnRed) || Hud.FinalVisible) return;
            if (!Pausado) Entrada();
            if (EnRed) { AvanzarEnRed(Mathf.Min(Time.unscaledDeltaTime, 0.25f)); return; }
            Avanzar(Mathf.Min(Time.deltaTime, 0.1f));
        }

        // Un cuadro: simulacion en pasos cortos y presentacion.
        public void Avanzar(float dt)
        {
            for (float queda = dt; queda > 0.0001f; queda -= 0.05f) Sim.Paso(Mathf.Min(0.05f, queda));
            Presentar(dt);
            if (Sim.Ganador.HasValue && !Hud.FinalVisible) Terminar();
        }

        public void Terminar()
        {
            Sim.VolcarPlanes();
            GameLog.Line("[Moba] gana " + DatosMoba.NombresDeBando[(int)Sim.Ganador.Value]);
            Sonar(SfxKind.ObjetivoCumplido, 1f);
            // Fase 3: fin de partida (metricas y record). Puntaje: 500 por ganar + 50 por baja + 20 por asistencia + 1 por ultimo golpe.
            bool gane = Sim.Ganador.Value == Yo.Bando;
            SP.Metricas.Partida.Terminar(gane, (gane ? 500 : 0) + Yo.Bajas * 50 + Yo.Asistencias * 20 + Yo.Ultimos, gane ? "base_enemiga_destruida" : "base_propia_destruida", Yo.Bajas, Yo.Muertes, 0, 0, Sim.Tiempo);
            Hud.Final(Sim, Yo, Otra, AlMenu);
        }

        public void Presentar(float dt)
        {
            foreach (var e in Sim.Eventos)
            {
                // Lo que pasa en la niebla no se ve ni se oye (los anuncios si).
                if (e.Tipo != TipoDeEvento.Anuncio && e.Texto != SimMoba.AvisoPublico && !Sim.Visible(e.A, Yo.Bando)) continue;
                float cerca = Mathf.Clamp01(1f - Vector2.Distance(e.A, foco) / 30f);
                SP.Vfx.VfxModos.Moba(e);
                SP.Mensajeria.Suena.Moba.Evento(e, Yo, cerca);
                switch (e.Tipo)
                {
                    case TipoDeEvento.Golpe:
                        Vista.Golpeo(e.Unidad); Vista.Chispas(e.A, e.Color, 3, 4f);
                        if (cerca > 0f) Sonar(SfxKind.KnifeHit, cerca * 0.35f);
                        break;
                    case TipoDeEvento.Disparo:
                        Vista.Golpeo(e.Unidad);
                        if (cerca > 0f) Sonar(e.Unidad.EsEstructura ? SfxKind.CannonCrack : SfxKind.Shoot, cerca * 0.25f);
                        break;
                    case TipoDeEvento.Area:
                        Vista.Onda(e.A, e.Radio, e.Color); Vista.Chispas(e.A, e.Color, Mathf.Min(14, (int)(e.Radio * 3)), 6f, 0.4f);
                        if (cerca > 0f) Sonar(e.Radio > 4f ? SfxKind.Explosion : SfxKind.ImpactoPesado, cerca * 0.6f);
                        break;
                    case TipoDeEvento.Rayo: Vista.Rayo(e.B, e.A, e.Color); break;
                    case TipoDeEvento.Salto: Vista.Rayo(e.A, e.B, e.Color); Vista.Onda(e.B, 2f, e.Color); Vista.Onda(e.A, 1.5f, e.Color); break;
                    case TipoDeEvento.Muerte:
                        if (e.Unidad == Yo) SP.Metricas.Partida.Muerte("moba_heroe_caido", new Vector3(e.A.x, 0f, e.A.y));
                        bool grande = e.Unidad != null && (e.Unidad.EsEstructura || e.Unidad.Tipo == TipoDeUnidad.Monstruo);
                        Vista.Chispas(e.A, e.Color, grande ? 45 : e.Unidad is UnidadHeroe ? 20 : 5, grande ? 11f : 5f, grande ? 3f : 0.7f);
                        if (grande) { Vista.Onda(e.A, 7f, e.Color, 0.8f); Sonar(SfxKind.Explosion, 0.8f); }
                        break;
                    case TipoDeEvento.Curacion: Vista.Onda(e.A, e.Radio, e.Color); break;
                    case TipoDeEvento.SubeNivel:
                        Vista.Onda(e.A, 2.6f, new Color(1f, 0.82f, 0.25f), 0.7f);
                        break;
                    case TipoDeEvento.Anuncio: Hud.Anuncio(e.Texto, e.Color); break;
                    case TipoDeEvento.Aviso:
                        Vista.Onda(e.A, e.Radio, e.Color, 0.8f);
                        if (cerca > 0f) Sonar(e.Radio >= 4f ? SfxKind.CannonCrack : SfxKind.CameraSwoosh, cerca * 0.6f);
                        break;
                }
            }
            Sim.Eventos.Clear();
            SP.Vfx.VfxModos.EstructurasMoba(Sim);
            Vista.Sincronizar(dt);
            Colocar();
            Hud.Refrescar(Sim, Yo, foco);
        }

        // Camara alta que sigue al heroe (o al punto del minimapa que se este mirando).
        public void Colocar()
        {
            var giro = Quaternion.Euler(56f, 0f, 0f);
            Camara.transform.SetPositionAndRotation(VistaMoba.V(foco) - giro * Vector3.forward * (31f * zoom), giro);
        }

        public void Enfocar(Vector2 p, float z = 1f) { foco = p; zoom = z; Colocar(); }

        Vector2? PuntoDelSuelo(Vector2 pantalla)
        {
            var r = Camara.ScreenPointToRay(pantalla);
            if (r.direction.y >= -0.01f) return null;
            var p = r.GetPoint(-r.origin.y / r.direction.y);
            return new Vector2(p.x, p.z);
        }

        // Para botones de pantalla y mando: el heroe enemigo mas cercano, o la tropa, o hacia donde mira.
        public Vector2 ApuntadoAutomatico(int i)
        {
            var a = Yo.Datos.Habilidades[i];
            float r = Mathf.Max(a.Alcance, a.Radio) + 2f;
            var o = Sim.MasCercano(Yo.Pos, r, x => x.Bando != Yo.Bando && x is UnidadHeroe && Sim.Visible(x, Yo.Bando)) ?? Sim.MasCercano(Yo.Pos, r, x => x.Bando != Yo.Bando && !x.EsEstructura && Sim.Visible(x, Yo.Bando));
            return o != null ? o.Pos : Yo.Pos + Yo.Mira * Mathf.Min(a.Alcance, 8f);
        }

        // Pasar a manejar a un companero.
        public bool Relevar(UnidadHeroe a) => a != null && Hacer(Op.Relevar, x: Sim.Heroes.IndexOf(a));

        void Cambiar(UnidadHeroe a)
        {
            Yo = a;
            foco = a.Pos;
            Vista.Marcar(a);
            Hud.CambiarHeroe(a);
            Sonar(SfxKind.CameraSwoosh, 0.8f);
            GameLog.Line("[Moba] relevo: ahora manejas a " + a.Nombre);
        }

        // El n-esimo companero (sin contar el heroe actual); sin n, el siguiente que este en pie.
        void Relevo(int n)
        {
            foreach (var h in Sim.Heroes)
                if (h.Bando == Yo.Bando && h != Yo && h.Viva && n-- <= 0) { Relevar(h); return; }
        }

        public bool Lanzar(int i, Vector2 punto)
        {
            var enemigo = Sim.MasCercano(punto, 2.5f, x => x.Bando != Yo.Bando && !x.EsEstructura && Sim.Visible(x, Yo.Bando));
            if (!Hacer(Op.Lanzar, punto, i, enemigo != null ? enemigo.Id : 0)) return false;
            Sonar(SfxKind.CameraSwoosh, 0.5f);
            return true;
        }

        public void ClicDerecho(Vector2 p)
        {
            var o = Sim.MasCercano(p, 4f, x => x.Bando != Yo.Bando && (x.Pos - p).magnitude < x.Radio + 1.2f && Sim.Visible(x, Yo.Bando));
            if (o != null) Hacer(Op.Atacar, x: o.Id);
            else Hacer(Op.Mover, p);
        }

        readonly UnityEngine.InputSystem.Controls.KeyControl[] teclas = new UnityEngine.InputSystem.Controls.KeyControl[4];

        // Los sonidos se generan al primer pedido: se piden todos antes de que empiece el combate.
        void PrepararSonidos()
        {
            foreach (var k in new[] { SfxKind.KnifeHit, SfxKind.CannonCrack, SfxKind.Shoot, SfxKind.Explosion, SfxKind.ImpactoPesado, SfxKind.CameraSwoosh, SfxKind.Logro, SfxKind.ObjetivoCumplido, SfxKind.AmmoPickup })
                clips[k] = GenericSfx.Get(k);
        }

        void Entrada()
        {
            var t = Keyboard.current;
            var r = Mouse.current;
            var pad = Gamepad.current;
            foco = Vector2.Lerp(foco, Yo.Pos, Mathf.Clamp01(Time.deltaTime * 10f));
            if (t != null)
            {
                Vector2 punto = (r != null ? PuntoDelSuelo(r.position.ReadValue()) : null) ?? Yo.Pos;
                bool subir = t.shiftKey.isPressed;
                teclas[0] = t.digit1Key; teclas[1] = t.digit2Key; teclas[2] = t.digit3Key; teclas[3] = t.digit4Key;
                for (int i = 0; i < 4; i++)
                {
                    if (!teclas[i].wasPressedThisFrame) continue;
                    if (subir) Hacer(Op.Subir, x: i);
                    else Lanzar(i, punto);
                }
                if (t.tabKey.wasPressedThisFrame) Relevo(0);
                if (t.f1Key.wasPressedThisFrame) Relevo(0);
                if (t.f2Key.wasPressedThisFrame) Relevo(1);
                if (t.bKey.wasPressedThisFrame) Hacer(Op.Regresar);
                if (t.sKey.wasPressedThisFrame) Hacer(Op.Mover, Yo.Pos);
                if (t.pKey.wasPressedThisFrame) Hud.AbrirTienda(!Hud.TiendaAbierta);
                if (t.aKey.wasPressedThisFrame) avanzarAtacando = true;
            }
            if (r != null)
            {
                Vector2 pantalla = r.position.ReadValue();
                float rueda = r.scroll.ReadValue().y;
                if (rueda != 0f) zoom = Mathf.Clamp(zoom - Mathf.Sign(rueda) * 0.08f, 0.65f, 1.35f);
                bool enMini = RectTransformUtility.ScreenPointToLocalPointInRectangle(Hud.Minimapa, pantalla, Camara, out var local) && Hud.Minimapa.rect.Contains(local);
                if (enMini)
                {
                    var mapa = Rect.PointToNormalized(Hud.Minimapa.rect, local) * MapaMoba.Lado;
                    if (r.leftButton.isPressed) foco = mapa;
                    if (r.rightButton.wasPressedThisFrame) Hacer(Op.Mover, mapa);
                }
                else if (!HudMoba.SobreLaInterfaz())
                {
                    var p = PuntoDelSuelo(pantalla);
                    if (p.HasValue && avanzarAtacando && r.leftButton.wasPressedThisFrame) { Hacer(Op.Avanzar, p.Value); avanzarAtacando = false; Vista.Onda(p.Value, 1.2f, Color.red); }
                    else if (p.HasValue && r.rightButton.wasPressedThisFrame) { ClicDerecho(p.Value); avanzarAtacando = false; Vista.Onda(p.Value, 1f, Color.white); proximaOrden = Time.time + 0.25f; }
                    else if (p.HasValue && r.rightButton.isPressed && Time.time > proximaOrden) { ClicDerecho(p.Value); proximaOrden = Time.time + 0.2f; }
                }
            }
            if (pad != null)
            {
                Vector2 m = pad.leftStick.ReadValue();
                if (m.sqrMagnitude > 0.1f && (!EnRed || Time.time > proximaOrden)) { Hacer(Op.Mover, Yo.Pos + m.normalized * 4f); proximaOrden = Time.time + 0.1f; }
                if (pad.buttonWest.wasPressedThisFrame) Lanzar(0, ApuntadoAutomatico(0));
                if (pad.buttonNorth.wasPressedThisFrame) Lanzar(1, ApuntadoAutomatico(1));
                if (pad.buttonEast.wasPressedThisFrame) Lanzar(2, ApuntadoAutomatico(2));
                if (pad.rightShoulder.wasPressedThisFrame) Lanzar(3, ApuntadoAutomatico(3));
                if (pad.dpad.up.wasPressedThisFrame) { int i = Sim.RangoSugerido(Yo); if (i >= 0) Hacer(Op.Subir, x: i); }
                if (pad.leftShoulder.wasPressedThisFrame) Relevo(0);
                if (pad.buttonSouth.wasPressedThisFrame) Hacer(Op.Avanzar, Yo.Pos + Yo.Mira * 6f);
                if (pad.dpad.down.wasPressedThisFrame) Hacer(Op.Regresar);
                if (pad.selectButton.wasPressedThisFrame) Hud.AbrirTienda(!Hud.TiendaAbierta);
            }
        }

        // Fase 3: la pausa es la comun (PauseController). Antes este modo leia Esc / Start y armaba su propia ventana
        // (SEGUIR, REINICIAR, MENU); ahora solo le cuenta a la pausa lo suyo. Esc cierra primero la tienda.
        public void Pausar(bool si) => SP.Presentation.Pausa.Poner(si);
        bool SP.Presentation.IAnfitrionDePausa.PuedePausar => Sim != null && Hud != null && !Hud.FinalVisible && GetComponent<AutoPartidaMoba>() == null;
        bool SP.Presentation.IAnfitrionDePausa.QuiereElPuntero => false;   // se juega con el cursor libre
        bool SP.Presentation.IAnfitrionDePausa.EnRed => EnRed;
        bool SP.Presentation.IAnfitrionDePausa.AtrasAntesDePausar()
        {
            if (!Hud.TiendaAbierta) return false;
            Hud.AbrirTienda(false);
            return true;
        }
        void SP.Presentation.IAnfitrionDePausa.AlCambiarLaPausa(bool abierta)
        {
            Pausado = abierta;
            if (abierta && Sim != null) Sim.VolcarPlanes();
        }
        void SP.Presentation.IAnfitrionDePausa.AccionesDePausa(System.Collections.Generic.List<SP.Presentation.AccionDePausa> lista)
        {
            lista.Add(new SP.Presentation.AccionDePausa("REINICIAR", Otra));
        }
        string SP.Presentation.IAnfitrionDePausa.RotuloDeSalida => "VOLVER AL MENÚ";
        void SP.Presentation.IAnfitrionDePausa.Salir() => AlMenu();

        // En red la revancha la carga el anfitrion y los demas lo siguen.
        void Otra()
        {
            if (Copia) { SP.UI.AlertQueue.Push("LA REVANCHA LA PIDE EL ANFITRION", SP.UI.AlertPriority.Alta, 3f); return; }
            if (EnRed) SceneLoader.CargarDirecto(Escena); else SceneLoader.Cargar(Escena);
        }

        public void AlMenu() { RelojDeJuego.PedirEscala(1f); SceneLoader.Cargar("SC_MainMenu"); }

        void OnDestroy()
        {
            SP.Presentation.Pausa.Quitar(this);
            Sim?.VolcarPlanes();
            AudioListener.pause = false;
            if (Pausado) RelojDeJuego.PedirEscala(1f);
        }
    }
}
