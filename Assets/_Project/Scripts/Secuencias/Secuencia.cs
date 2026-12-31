using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using SP.Combat;
using SP.Core;
using SP.Presentation;
using SP.Red;

namespace SP.Secuencias
{
    public enum FaseDeSecuencia { Intro, Jugando, Caido, Final, Completada }

    // Lo que se le pide al vehiculo y al arma en un cuadro (jugador o piloto automatico). Rumbo y elevacion son relativos al frente.
    public struct Control
    {
        public float Lado, Marcha, Rumbo, Elevacion;
        public bool Disparar, Saltar;
    }

    // Plano de cinematica. Las posiciones son relativas al vehiculo en ese momento.
    public struct Plano
    {
        public float Segundos;
        public Vector3 Desde, Hasta, MiraA, MiraB;
        public string Quien, Texto;
        public Plano(float s, Vector3 desde, Vector3 hasta, Vector3 miraA, Vector3 miraB, string quien, string texto)
        { Segundos = s; Desde = desde; Hasta = hasta; MiraA = miraA; MiraB = miraB; Quien = quien; Texto = texto; }
    }

    // Como juega el piloto automatico. Experto: ve todo en el acto. Medio: tarda en reaccionar, apunta con error y a veces no ve un peligro;
    // es la vara con la que se mide la dificultad.
    public struct Habilidad
    {
        public float Reaccion, VelocidadDeMira, Error, Descuido;
        public static Habilidad Experto => new Habilidad { VelocidadDeMira = 200f };
        public static Habilidad Media => new Habilidad { Reaccion = 0.4f, VelocidadDeMira = 100f, Error = 1.6f, Descuido = 0.22f };
    }

    public sealed class Blanco
    {
        public string Tipo;
        public Transform T;
        public Vector3 Centro;            // desplazamiento del centro de impacto
        public float Vida = 3f, Radio = 1f;
        public float DuracionDeAviso;     // lo que dura el aviso en curso (la adaptativa lo alarga)
        public float Cadencia, Reloj, Aviso = -1f, Dano = 8f, Alcance = 70f, Edad;
        public Vector2 Apunte;
        public int Tiro;                  // numero del aviso en curso
        public bool Vivo = true, Objetivo, AlEscoltado, Persistente, Proyectil;
        public Action<Blanco, float> Mover;
        public Action<Blanco> AlMorir;
        public Transform Marca;
        // Desgaste visible (manchas, humo, chispas, fuego) de lo que aguanta 4 tiros o mas; SinDesgaste lo apaga.
        public bool SinDesgaste;
        public SP.Vehicles.DesgasteVisual Desgaste;
        public Vector3 Posicion => T.position + T.rotation * Centro;

        // Reserva: el blanco (modelo y comportamiento) se crea al cargar y se vuelve a usar; nada se crea en pleno combate.
        public string Reserva;
        public bool EnUso;
        public int Numero;                // orden de aparicion en la partida
        public float Z, X, P, Q;          // estado propio de cada tipo
        public Vector3 V;
        public object Dato;
        public float VidaBase, CadenciaBase;
    }

    // Base de las tres misiones en vehiculo: avance por un recorrido, puntos de control, enemigos que avisan antes de tirar (se esquivan
    // moviendose), arma que recalienta, cinematicas de entrada y salida, y piloto automatico. Toda la partida corre por Paso(), que funciona
    // igual en Play y en las comprobaciones sin modo Play.
    public abstract class Secuencia : MonoBehaviour, SP.Presentation.IAnfitrionDePausa
    {
        public const float TiempoDeAviso = 0.9f;

        public abstract string Id { get; }
        public abstract string Titulo { get; }
        public abstract string Objetivo { get; }
        public abstract float Meta { get; }
        public abstract float[] PuntosDeControl { get; }
        protected abstract string Motor { get; }

        public FaseDeSecuencia Fase { get; private set; }
        public float Avance { get; protected set; }
        public float Vida { get; protected set; } = 100f;
        public float Calor { get; private set; }
        public bool Recalentado { get; private set; }
        public float Tiempo { get; private set; }
        public int Bajas { get; private set; }
        public int Caidas { get; private set; }
        // Racha de caidas en un mismo tramo (sin pasar un punto de control). Una semilla puede juntar de mas en un tramo y dejar a un
        // jugador medio volviendo al mismo punto sin fin (artillero, semilla 876495681: 8 caidas seguidas). Las dos primeras no cambian
        // nada; desde la tercera, los tiros del enemigo pegan 15 % menos por caida, hasta la mitad. Al pasar el punto vuelve a lo normal.
        public int CaidasSeguidas { get; private set; }
        public const int CaidasSinAlivio = 2;
        public static float AlivioPorCaidas(int seguidas) => Mathf.Max(0.5f, Mathf.Pow(0.85f, Mathf.Max(0, seguidas - CaidasSinAlivio)));
        // Cuando rige la dificultad adaptativa no se suma: ella ya ajusta el dano (Adaptacion.Dano) y serian dos ayudas a la vez.
        public float Alivio => SP.Adaptativa.Adaptacion.Rige ? 1f : AlivioPorCaidas(CaidasSeguidas);
        public const string AvisoDeAlivio = "El enemigo llega con menos fuerza a este tramo";
        public int PuntoActual { get; private set; }
        public float Lateral { get; protected set; }
        public bool Automatico;
        public float DanoRecibido { get; private set; }
        // Las pruebas y el piloto automatico usan la fija; al jugar, cada partida sortea la suya (ver Start).
        public const int SemillaDePrueba = 1234;
        public int Semilla = SemillaDePrueba;
        // "-secsemilla N" repite una partida: la semilla de cada mision queda escrita en el registro ("mision <id> semilla N").
        public const string ArgumentoDeSemilla = "-secsemilla";
        public static int ElegirSemilla(bool automatico)
        {
            if (automatico) return SemillaDePrueba;
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, ArgumentoDeSemilla);
            if (i >= 0 && i + 1 < a.Length && int.TryParse(a[i + 1], out int fija)) return fija;
            return Guid.NewGuid().GetHashCode() & 0x7fffffff;
        }
        public Habilidad Piloto = Habilidad.Experto;

        // Comodidad: sin sacudidas, sin cambios de zoom y sin subidas y bajadas de la camara.
        public const string ClaveDeComodidad = "sp_secuencia_comodidad";
        public bool Comodidad { get; private set; }
        public void PonerComodidad(bool si)
        {
            Comodidad = si;
            PlayerPrefs.SetInt(ClaveDeComodidad, si ? 1 : 0); PlayerPrefs.Save();
            if (Fase == FaseDeSecuencia.Jugando) PonerCamara(0f);
        }

        System.Random azarDelPiloto;
        int tiros;
        float errorRumbo, errorElevacion, cambioDeError;
        public Camera Camara;
        public SecuenciaHud Hud { get; private set; }
        public readonly List<Blanco> Blancos = new List<Blanco>();

        protected Transform raiz, mundo;
        protected System.Random azar;
        protected float rumbo, elevacion, sacudida;
        protected Control control;

        protected virtual float RumboBase => 0f;
        protected virtual Vector2 LimiteDeRumbo => new Vector2(-75f, 75f);
        protected virtual Vector2 LimiteDeElevacion => new Vector2(-25f, 30f);
        protected virtual float Cadencia => 0.11f;
        protected virtual float CalorPorTiro => 0.028f;
        protected virtual float UmbralDeEsquiva => 1.5f;
        // Posicion del jugador en el plano en el que esquiva.
        public virtual Vector2 Esquiva => new Vector2(Lateral, 0f);
        public virtual float Escoltado => -1f;   // vida de lo que hay que proteger (-1: no hay)
        public virtual string Marcador => "";
        // sub06: el HUD lo pide cada cuadro; las que llevan numeros lo escriben aca sin armar cadenas.
        public virtual void EscribirMarcador(System.Text.StringBuilder sb) => sb.Append(Marcador);
        // Nombre de la situacion especial que se ve en este momento (el piloto automatico le saca una foto); null si no hay.
        public virtual string Momento => null;

        // Zoom con clic derecho (o gatillo izquierdo / boton APUNTAR): se aplica sobre el FOV que la mision pida y la mira se frena
        // en la misma proporcion.
        public const float AumentoDeZoom = 2.5f;
        bool quiereZoom;
        SP.CameraSystem.ZoomDeMira zoom;
        public float Zoom01 => zoom.K;
        public void PedirZoom(bool si) => quiereZoom = si;
        public float FactorDeSensibilidad => zoom.Sensibilidad(Camara);

        void Encuadrar(float dt)
        {
            zoom.Quitar(Camara);
            PonerCamara(dt);
            zoom.Aplicar(Camara, quiereZoom, dt, AumentoDeZoom);
        }

        void SoltarZoom() => zoom.Soltar(Camara);

        // Vehiculo que hay que proteger (para su desgaste); la mision que tenga uno lo devuelve aca.
        public virtual Transform VehiculoEscoltado => null;

        void Desgastar()
        {
            SP.Vehicles.DesgasteVisual.De(VehiculoPropio, true)?.Poner(Vida / 100f);
            if (Escoltado >= 0f) SP.Vehicles.DesgasteVisual.De(VehiculoEscoltado)?.Poner(Escoltado / 100f);
            foreach (var b in Blancos)
            {
                if (b.SinDesgaste || b.VidaBase < 4f || b.T == null) continue;
                if (b.Desgaste == null) continue;
                b.Desgaste.Poner(b.Vida / b.VidaBase);
            }
        }

        public Plano[] Intro { get; protected set; }
        public Plano[] Final { get; protected set; }
        int plano;
        float enPlano, caido, saltando, proximoTiro, velocidadDePlano;

        struct Aparicion { public float Avance; public Action Crear; }
        readonly List<Aparicion> apariciones = new List<Aparicion>();
        int proxima;

        sealed class Efecto { public Transform T; public float Edad, Vida, Escala0, Escala1; public Vector3 Velocidad; public float Gravedad; public bool Cubo; }
        // Las particulas apagadas se guardan y se vuelven a usar: en combate no se crean ni se destruyen objetos por particula.
        readonly Stack<Transform> cubosLibres = new Stack<Transform>(), bolasLibres = new Stack<Transform>();
        public int ParticulasCreadas { get; private set; }
        readonly Stack<Efecto> efectosLibres = new Stack<Efecto>();
        readonly Stack<Transform> marcasLibres = new Stack<Transform>();
        readonly Dictionary<string, Stack<Blanco>> reservas = new Dictionary<string, Stack<Blanco>>();
        readonly Dictionary<string, Func<Blanco>> fabricas = new Dictionary<string, Func<Blanco>>();
        readonly List<Blanco> salientes = new List<Blanco>(64);
        int aparecidos;
        public int BlancosCreados { get; private set; }
        public int ParticulasPedidas { get; private set; }
        readonly List<Efecto> efectos = new List<Efecto>();
        sealed class Trazo { public LineRenderer L; public float Queda; }
        readonly List<Trazo> trazos = new List<Trazo>();
        Light fogonazo;
        AudioSource motorAudio, sonidos;

        protected abstract void ArmarMundo();
        protected abstract void Programar();
        protected abstract void Conducir(float dt);
        protected abstract void PonerCamara(float dt);
        protected abstract void AlVolver();
        public abstract void Pilotar(ref Control c);
        protected virtual void AnimarPlano(bool final, int indice, float k, float dt) { }
        protected virtual bool Perdio(out string motivo) { motivo = "Te derribaron"; return Vida <= 0f; }

        // La semilla corre cada aparicion unos metros: dos semillas no juegan la misma persecucion.
        protected void En(float avance, Action crear) =>
            apariciones.Add(new Aparicion { Avance = Mathf.Max(0f, avance + ((float)azar.NextDouble() * 2f - 1f) * 14f), Crear = crear });

        // ------------------------------------------------------------ armado
        public void Armar()
        {
            azar = new System.Random(Semilla);
            azarDelPiloto = new System.Random(Semilla * 31 + 7);
            Comodidad = PlayerPrefs.GetInt(ClaveDeComodidad, 0) == 1;
            raiz = transform;
            mundo = Piezas.Nodo(raiz, "Mundo");
            if (Camara == null)
            {
                var go = new GameObject("Camara") { tag = "MainCamera" };
                go.transform.SetParent(raiz, false);
                Camara = go.AddComponent<Camera>();
                go.AddComponent<AudioListener>();
            }
            Camara.fieldOfView = 70f; Camara.nearClipPlane = 0.15f; Camara.farClipPlane = 600f;
            Camara.clearFlags = CameraClearFlags.SolidColor;
            ArmarMundo();
            Precalentar();
            Camara.backgroundColor = RenderSettings.fogColor;
            Programar();
            // El desgaste se arma en la carga (los blancos, al fabricarse): nada se crea con el primer golpe.
            SP.Vehicles.DesgasteVisual.Precargar(VehiculoPropio, true);
            SP.Vehicles.DesgasteVisual.Precargar(VehiculoEscoltado);
            apariciones.Sort((a, b) => a.Avance.CompareTo(b.Avance));
            Hud = SecuenciaHud.Crear(this, raiz);
            fogonazo = new GameObject("Fogonazo").AddComponent<Light>();
            fogonazo.transform.SetParent(Camara.transform, false);
            fogonazo.transform.localPosition = new Vector3(0.3f, -0.2f, 1.2f);
            fogonazo.type = LightType.Point; fogonazo.range = 9f; fogonazo.intensity = 3f; fogonazo.color = new Color(1f, 0.7f, 0.3f); fogonazo.enabled = false;
            if (Application.isPlaying)
            {
                sonidos = gameObject.AddComponent<AudioSource>(); sonidos.playOnAwake = false;
                motorAudio = gameObject.AddComponent<AudioSource>(); motorAudio.loop = true; motorAudio.clip = Piezas.Motor(Motor);
                motorAudio.volume = 0.35f * AudioDirector.GainFor(SfxChannel.Sfx); motorAudio.Play();
                // Los sonidos se hornean la primera vez que suenan: se preparan de a uno por cuadro durante la entrada.
                StartCoroutine(PrepararSonidos());
                if (EventSystem.current == null) new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            }
            SP.Adaptativa.MedibleSecuencia.Enganchar(this);
            rumbo = 0f; elevacion = 0f;
            AlVolver();
            Fase = FaseDeSecuencia.Jugando;
            PonerCamara(0f);
        }

        System.Collections.IEnumerator PrepararSonidos()
        {
            foreach (var _ in GenericSfx.PrecargarPorPasos()) yield return null;
            for (int i = 0; i < 8; i++) { var a = ClipDeTiro; var b = ClipDeGolpe; var c = ClipDeExplosion; }
            // Los avisos de la mision se sintetizan la primera vez que suenan (decenas de KB): tambien aca.
            foreach (var s in new[] { SP.Sonido.SonidoTotal.AvisoEnemigo, SP.Sonido.SonidoTotal.AvisoCohete, SP.Sonido.SonidoTotal.PuntoDeControl,
                SP.Sonido.SonidoTotal.Recalentado, SP.Sonido.SonidoTotal.Caida, SP.Sonido.SonidoTotal.Victoria })
            {
                SP.Sonido.SintesisTotal.Clip(s);
                yield return null;
            }
            SP.Sonido.SonidosDeAmbiente.Precalentar();
            SP.Sonido.AudioTotal.Preparar();
            // Y las figuras planas de los efectos (anillos, discos), que arman su malla al primer uso.
            foreach (SP.Vfx.Forma f in Enum.GetValues(typeof(SP.Vfx.Forma))) SP.Vfx.VfxMallas.De(f);
        }

        const int BolasListas = 150, CubosListos = 60, MarcasListas = 24, TrazosListos = 24, TopeDeEfectos = 232;

        void Precalentar()
        {
            // Materiales del combate: crearlos al primer tiro o explosion tambien era basura en plena partida.
            Piezas.Luz("chispa", new Color(1f, 0.9f, 0.5f), 4f); Piezas.Luz("fuego", new Color(1f, 0.55f, 0.1f), 3f);
            Piezas.Luz("trazo", new Color(1f, 0.85f, 0.35f)); Piezas.Luz("enemigo", new Color(1f, 0.3f, 0.15f));
            Piezas.Mat("humo", 0.16f, 0.15f, 0.14f); Piezas.Mat("polvo", 0.55f, 0.45f, 0.3f); Piezas.Mat("estela", 0.75f, 0.74f, 0.72f);
            var listos = new[] { Piezas.Espuma, Piezas.Acero };
            Blancos.Capacity = 96;
            efectos.Capacity = TopeDeEfectos;
            for (int i = 0; i < TopeDeEfectos; i++) efectosLibres.Push(new Efecto());
            for (int i = 0; i < BolasListas + CubosListos; i++)
            {
                bool cubo = i >= BolasListas;
                var t = cubo ? Piezas.Caja(mundo, "Fx", Vector3.zero, Vector3.one, Piezas.Acero).transform : Piezas.Bola(mundo, "Fx", Vector3.zero, 0.5f, Piezas.Acero).transform;
                t.gameObject.SetActive(false);
                (cubo ? cubosLibres : bolasLibres).Push(t);
                ParticulasCreadas++;
            }
            for (int i = 0; i < MarcasListas; i++)
            {
                var m = Marca();
                m.gameObject.SetActive(false);
                marcasLibres.Push(m);
            }
            for (int i = 0; i < TrazosListos; i++) trazos.Add(NuevoTrazo());
        }

        Transform Marca() => Piezas.Bola(raiz, "Aviso", Vector3.zero, 0.22f, Piezas.Luz("aviso", new Color(1f, 0.15f, 0.08f), 4f)).transform;

        Trazo NuevoTrazo()
        {
            var l = Piezas.Nodo(raiz, "Trazo").gameObject.AddComponent<LineRenderer>();
            l.positionCount = 2;
            l.enabled = false;
            return new Trazo { L = l };
        }

        // Los clips se piden una sola vez: pedirlos en cada tiro armaba cadenas (basura).
        readonly AudioClip[] tiros8 = new AudioClip[8], golpes8 = new AudioClip[8], explosiones8 = new AudioClip[8];
        int turnoDeClip;
        AudioClip Clip(AudioClip[] deReserva, bool tiro, SfxKind tipo)
        {
            int i = turnoDeClip++ & 7;
            var c = deReserva[i];
            if (c == null) deReserva[i] = c = tiro ? GenericSfx.GetWeaponShot(WeaponKind.Rifle) : GenericSfx.Get(tipo);
            return c;
        }
        AudioClip ClipDeTiro => Clip(tiros8, true, default);
        AudioClip ClipDeGolpe => Clip(golpes8, false, SfxKind.VehicleHit);
        AudioClip ClipDeExplosion => Clip(explosiones8, false, SfxKind.Explosion);

        public void EmpezarConIntro()
        {
            Fase = FaseDeSecuencia.Intro;
            SoltarZoom();
            plano = 0; enPlano = 0f;
            Hud.Cine(true);
            SP.Sonido.SonidosDeSecuencia.Cine(true);
            Dibujar(0f, 0f);
        }

        Plano[] Guion => Fase == FaseDeSecuencia.Final ? Final : Intro;
        public int PlanoActual => plano;

        public void IrAPlano(int indice, float k)
        {
            plano = indice; enPlano = Guion[indice].Segundos * k;
            Dibujar(k, 0f);
        }

        void Dibujar(float k, float dt)
        {
            var p = Guion[plano];
            float s = Mathf.SmoothStep(0f, 1f, k);
            AnimarPlano(Fase == FaseDeSecuencia.Final, plano, k, dt);
            Vector3 origen = OrigenDePlano;
            Vector3 pos = origen + Vector3.Lerp(p.Desde, p.Hasta, s), mira = origen + Vector3.Lerp(p.MiraA, p.MiraB, s);
            Camara.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(mira - pos));
            Hud.Subtitulo(p.Quien, p.Texto, Fase == FaseDeSecuencia.Intro && plano == 0 ? Titulo : "");
            SP.Sonido.VocesGrabadas.Decir(p.Texto, SP.Sonido.VocesGrabadas.Historia);
        }

        protected virtual Vector3 OrigenDePlano => Vector3.zero;

        public void TerminarCinematica()
        {
            Hud.Cine(false);
            SP.Sonido.VocesGrabadas.Callar();
            SP.Sonido.SonidosDeSecuencia.Cine(false);
            if (Fase == FaseDeSecuencia.Intro) { Fase = FaseDeSecuencia.Jugando; Hud.Cartel(Objetivo, 4f); PonerCamara(0f); }
            else if (Fase == FaseDeSecuencia.Final)
            {
                Fase = FaseDeSecuencia.Completada;
                PlayerPrefs.SetInt("sp_secuencia_" + Id, 1); PlayerPrefs.Save();
                Hud.Final();
                if (Application.isPlaying && !Automatico) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
            }
        }

        // ------------------------------------------------------------ entrada del jugador (R7)
        // Lo que el jugador quiere llega como ComandoDeJugador (sin teclas ni camaras, listo para viajar por red). Mirar va en angulos
        // absolutos; Mover.x es el timon y Mover.y el acelerador (en el helicoptero, la altura). Habilidad es el salto.
        public ComandoDeJugador AComando(in Control c) => new ComandoDeJugador
        {
            Mover = new Vector2(c.Lado, c.Marcha), Rumbo = RumboBase + c.Rumbo, Elevacion = c.Elevacion, Disparar = c.Disparar, Habilidad = c.Saltar
        };

        Control DesdeComando(in ComandoDeJugador c) => new Control
        {
            Lado = Mathf.Clamp(c.Mover.x, -1f, 1f), Marcha = Mathf.Clamp(c.Mover.y, -1f, 1f),
            Rumbo = Mathf.DeltaAngle(RumboBase, c.Rumbo), Elevacion = c.Elevacion, Disparar = c.Disparar, Saltar = c.Habilidad
        };

        public void Paso(in ComandoDeJugador comando, float dt) => Paso(DesdeComando(comando), dt);

        // ------------------------------------------------------------ un cuadro
        public void Paso(in Control c, float dt)
        {
            MoverEfectos(dt);
            if (Fase == FaseDeSecuencia.Intro || Fase == FaseDeSecuencia.Final)
            {
                enPlano += dt;
                var guion = Guion;
                if (enPlano >= guion[plano].Segundos)
                {
                    if (plano + 1 >= guion.Length) { TerminarCinematica(); return; }
                    plano++; enPlano = 0f;
                }
                Dibujar(Mathf.Clamp01(enPlano / guion[plano].Segundos), dt);
                Hud.Actualizar(dt);
                return;
            }
            if (Fase == FaseDeSecuencia.Completada) { Hud.Actualizar(dt); return; }
            if (Fase == FaseDeSecuencia.Caido)
            {
                caido -= dt;
                if (caido <= 0f) Volver();
                Hud.Actualizar(dt);
                return;
            }

            control = c;
            Tiempo += dt;
            rumbo = Mathf.Clamp(c.Rumbo, LimiteDeRumbo.x, LimiteDeRumbo.y);
            elevacion = Mathf.Clamp(c.Elevacion, LimiteDeElevacion.x, LimiteDeElevacion.y);
            Conducir(dt);
            while (proxima < apariciones.Count && apariciones[proxima].Avance <= Avance) apariciones[proxima++].Crear();
            sacudida = Mathf.MoveTowards(sacudida, 0f, dt * 1.6f);
            Encuadrar(dt);
            if (sacudida > 0f && !Automatico && !Comodidad)
                Camara.transform.position += new Vector3(Mathf.Sin(Tiempo * 61f), Mathf.Sin(Tiempo * 73f), 0f) * (sacudida * 0.14f);
            Armas(c, dt);
            Enemigos(dt);
            Desgastar();

            var puntos = PuntosDeControl;
            while (PuntoActual < puntos.Length && Avance >= puntos[PuntoActual])
            {
                PuntoActual++;
                Vida = Mathf.Min(100f, Vida + 40f);
                CaidasSeguidas = 0;
                AlPasarPunto();
                Hud.Cartel("PUNTO DE CONTROL " + PuntoActual, 2.5f);
                SP.Sonido.SonidosDeSecuencia.PuntoDeControl();
                GameLog.Line("[Secuencia] " + Id + ": punto de control " + PuntoActual);
            }
            Hud.Actualizar(dt);
            if (Perdio(out string motivo)) Caer(motivo);
            else if (Avance >= Meta && !QuedanObjetivos()) Ganar();
        }

        public bool QuedanObjetivos()
        {
            foreach (var b in Blancos) if (b.Vivo && b.Objetivo) return true;
            return false;
        }

        void Caer(string motivo)
        {
            Fase = FaseDeSecuencia.Caido;
            SoltarZoom();
            caido = 2.5f; Caidas++; CaidasSeguidas++;
            SP.Metricas.Partida.Muerte(motivo, Camara != null ? Camara.transform.position : Vector3.zero);
            SP.Sonido.SonidosDeSecuencia.Caida();
            // El jugador se entera de que el tramo afloja: no es una ayuda escondida.
            Hud.Cartel(motivo.ToUpperInvariant() + "\nVolviendo al último punto de control..." + (Alivio < 1f ? "\n" + AvisoDeAlivio : ""), Alivio < 1f ? 3.5f : 2.5f);
            GameLog.Line("[Secuencia] " + Id + ": caida (" + motivo + ") en " + Avance.ToString("0"));
        }

        void Volver()
        {
            foreach (var b in Blancos) Retirar(b);
            Blancos.Clear();
            Reciclar();
            Avance = PuntoActual > 0 ? PuntosDeControl[PuntoActual - 1] : 0f;
            proxima = 0;
            while (proxima < apariciones.Count && apariciones[proxima].Avance < Avance) proxima++;
            Vida = 100f; Calor = 0f; Recalentado = false; rumbo = elevacion = 0f;
            AlVolver();
            Desgastar();
            Fase = FaseDeSecuencia.Jugando;
            PonerCamara(0f);
        }

        void Ganar()
        {
            AlGanar();
            SoltarZoom();
            // Fase 3: fin de partida (metricas y record). Puntaje: 300 por completarla + 10 por blanco - 20 por caida.
            SP.Metricas.Partida.Terminar(true, 300 + Bajas * 10 - Caidas * 20, "secuencia_completada", Bajas, Caidas, -1, -1, Tiempo);
            Fase = FaseDeSecuencia.Final;
            plano = 0; enPlano = 0f;
            foreach (var b in Blancos) Retirar(b);
            Blancos.Clear();
            Reciclar();
            fogonazo.enabled = false;
            SP.Sonido.SonidosDeSecuencia.Ganada();
            SP.Sonido.SonidosDeSecuencia.Cine(true);
            Hud.Cine(true);
            Dibujar(0f, 0f);
            GameLog.Line($"[Secuencia] {Id}: completada en {Tiempo:0}s, bajas {Bajas}, caidas {Caidas}");
        }

        public void Herir(float dano)
        {
            if (Fase != FaseDeSecuencia.Jugando) return;
            Vida = Mathf.Max(0f, Vida - dano); DanoRecibido += dano;
            sacudida = 1f;
            Hud.Golpe();
            Sonar(ClipDeGolpe, 0.7f);
        }

        protected virtual void HerirEscoltado(float dano) { }
        protected virtual void AlPasarPunto() { }
        protected virtual void AlGanar() { }
        protected virtual void AlLiberar() { }

        // El piloto reacciona a un aviso recien cuando paso su tiempo de reaccion.
        protected bool Advertido(Blanco b) => b.Vivo && b.Aviso >= 0f && b.DuracionDeAviso - b.Aviso >= Piloto.Reaccion && Visto(b.Tiro * 3.7f);

        // Peligros que al piloto se le pasan: siempre los mismos para una misma semilla.
        protected bool Visto(float clave)
        {
            unchecked
            {
                uint h = (uint)(Mathf.RoundToInt(clave * 10f) * 73856093) ^ (uint)((Semilla + Caidas * 977) * 19349663);
                h ^= h >> 13; h *= 2654435761u; h ^= h >> 16;
                return h % 1000 >= Piloto.Descuido * 1000f;
            }
        }

        // ------------------------------------------------------------ arma
        // De donde salen las balas propias.
        protected virtual Vector3 Boca => Camara.transform.position + Camara.transform.forward * 1.5f - Camara.transform.up * 0.45f;

        // Vehiculo propio y arma: el tiro nunca debe cruzarlos (lo comprueba TOT-SEC-ARCO).
        public abstract Transform VehiculoPropio { get; }
        public Vector3 BocaDelArma => Boca;

        public Blanco EnLaMira(out float distancia)
        {
            Vector3 o = Camara.transform.position, d = Camara.transform.forward;
            Blanco mejor = null; distancia = 220f;
            foreach (var b in Blancos)
            {
                if (!b.Vivo) continue;
                Vector3 v = b.Posicion - o;
                float a = Vector3.Dot(v, d);
                if (a <= 0f || a >= distancia) continue;
                if ((v - d * a).magnitude <= b.Radio + a * 0.006f) { mejor = b; distancia = a; }
            }
            return mejor;
        }

        void Armas(in Control c, float dt)
        {
            fogonazo.enabled = false;
            proximoTiro -= dt;
            // Con el gatillo apretado casi no enfria: unos segundos de fuego seguido la recalientan.
            Calor = Mathf.Max(0f, Calor - dt * (c.Disparar && !Recalentado ? 0.1f : 0.42f));
            if (Recalentado && Calor < 0.35f) Recalentado = false;
            var blanco = EnLaMira(out float dist);
            Hud.Mira(blanco != null);
            Hud.Cursor.Calor(Calor, Recalentado);
            if (!c.Disparar || proximoTiro > 0f || Recalentado) return;
            proximoTiro = Cadencia;
            Calor += CalorPorTiro;
            if (Calor >= 1f) { Recalentado = true; Hud.Cartel("ARMA RECALENTADA", 1.5f); SP.Sonido.SonidosDeSecuencia.Recalentado(); }
            fogonazo.enabled = true;
            SP.Metricas.Partida.ContarDisparo();   // fase 3: un entero; viaja sumado en el fin de partida
            if (blanco != null) SP.Metricas.Partida.ContarAcierto();
            Sonar(ClipDeTiro, 0.4f);
            var cam = Camara.transform;
            Vector3 fin = blanco != null ? blanco.Posicion : cam.position + cam.forward * 90f;
            Disparo(Boca, fin, Piezas.Luz("trazo", new Color(1f, 0.85f, 0.35f)), 0.055f);
            if (blanco == null) return;
            Chispa(fin, 0.45f);
            blanco.Vida -= 1f;
            Hud.Cursor.Impacto(blanco.Vida <= 0f);
            if (blanco.Vida <= 0f) Destruir(blanco);
        }

        void SoltarMarca(Blanco b)
        {
            if (b.Marca == null) return;
            b.Marca.gameObject.SetActive(false);
            marcasLibres.Push(b.Marca);
            b.Marca = null;
        }

        // Sale de la partida sin contar como blanco destruido (se escapo, quedo atras o se reinicia el tramo).
        protected void Retirar(Blanco b)
        {
            b.Vivo = false;
            SoltarMarca(b);
            Apagar(b);
        }

        public void Destruir(Blanco b)
        {
            if (!b.Vivo) return;
            b.Vivo = false; Bajas++;
            Explosion(b.Posicion, Mathf.Clamp(b.Radio * 1.6f, 1f, 6f));
            b.AlMorir?.Invoke(b);
            SoltarMarca(b);
            Apagar(b);
        }

        // ------------------------------------------------------------ reserva de blancos
        protected void Reservar(string clave, int cuantos, Func<Blanco> fabricar)
        {
            fabricas[clave] = fabricar;
            var pila = reservas[clave] = new Stack<Blanco>(cuantos + 4);
            for (int i = 0; i < cuantos; i++) pila.Push(Fabricar(clave));
        }

        Blanco Fabricar(string clave)
        {
            var b = fabricas[clave]();
            b.Reserva = clave; b.VidaBase = b.Vida; b.CadenciaBase = b.Cadencia;
            if (!b.SinDesgaste && b.VidaBase >= 4f && b.Desgaste == null) b.Desgaste = SP.Vehicles.DesgasteVisual.Precargar(b.T);
            b.T.gameObject.SetActive(false);
            BlancosCreados++;
            return b;
        }

        // Un blanco limpio y encendido; si la reserva no alcanza se crea otro (y queda para despues).
        protected Blanco Tomar(string clave)
        {
            var pila = reservas[clave];
            var b = pila.Count > 0 ? pila.Pop() : Fabricar(clave);
            b.EnUso = true; b.Vivo = true; b.Vida = b.VidaBase; b.Cadencia = b.CadenciaBase;
            b.Aviso = -1f; b.Edad = 0f; b.Reloj = 0f; b.Apunte = default; b.Marca = null;
            b.T.gameObject.SetActive(true);
            if (b.Desgaste != null) b.Desgaste.Poner(1f);
            return b;
        }

        void Apagar(Blanco b)
        {
            if (b.T != null) b.T.gameObject.SetActive(false);
            if (b.EnUso) { b.EnUso = false; salientes.Add(b); }
        }

        // Vuelven a la reserva recien cuando ya no estan en la lista de blancos.
        void Reciclar()
        {
            foreach (var b in salientes) reservas[b.Reserva].Push(b);
            salientes.Clear();
        }

        // ------------------------------------------------------------ enemigos
        protected Blanco Sumar(Blanco b)
        {
            b.Cadencia *= 1f - 0.25f * Mathf.Clamp01(Avance / Meta);   // hacia el final tiran mas seguido
            b.Reloj = b.Cadencia * (0.3f + 0.5f * (float)azar.NextDouble());
            b.Numero = ++aparecidos;
            Blancos.Add(b);
            return b;
        }

        void Enemigos(float dt)
        {
            for (int i = 0; i < Blancos.Count; i++)
            {
                var b = Blancos[i];
                if (!b.Vivo) continue;
                b.Edad += dt;
                b.Mover?.Invoke(b, dt);
                if (!b.Vivo) continue;
                if (!b.Persistente && b.T.position.z < Avance - 40f) { Retirar(b); continue; }
                if (b.Cadencia <= 0f) continue;
                float d = Vector3.Distance(b.Posicion, Camara.transform.position);
                if (b.Aviso < 0f)
                {
                    b.Reloj -= dt;
                    if (b.Reloj > 0f || d > b.Alcance) continue;
                    b.Aviso = b.DuracionDeAviso = TiempoDeAviso * SP.Adaptativa.Adaptacion.Ayuda;
                    SP.Sonido.SonidosDeSecuencia.AvisoEnemigo(b.Proyectil, b.Posicion);
                    b.Apunte = Esquiva;
                    b.Tiro = ++tiros;
                    b.Marca = marcasLibres.Count > 0 ? marcasLibres.Pop() : Marca();
                    b.Marca.gameObject.SetActive(true);
                    continue;
                }
                b.Aviso -= dt;
                b.Marca.position = b.Posicion + Vector3.up * (b.Radio * 0.8f + 0.5f);
                b.Marca.localScale = Vector3.one * (1f + Mathf.PingPong(b.Edad * 8f, 1f) + d * 0.02f);
                if (b.Aviso > 0f) continue;
                b.Aviso = -1f; b.Reloj = b.Cadencia / SP.Adaptativa.Adaptacion.Agresividad;
                SoltarMarca(b);
                bool pega = b.AlEscoltado || Vector2.Distance(Esquiva, b.Apunte) < UmbralDeEsquiva * SP.Adaptativa.Adaptacion.Punteria;
                Disparo(b.Posicion, DestinoDelTiro(b, pega), Piezas.Luz("enemigo", new Color(1f, 0.3f, 0.15f)), 0.12f);
                Sonar(ClipDeTiro, Mathf.Clamp01(1f - d / 90f) * 0.3f);
                if (b.AlEscoltado) HerirEscoltado(b.Dano * SP.Adaptativa.Adaptacion.Dano * Alivio);
                else if (pega) Herir(b.Dano * SP.Adaptativa.Adaptacion.Dano * Alivio);
            }
            Blancos.RemoveAll(x => !x.Vivo);
            Reciclar();
        }

        protected virtual Vector3 DestinoDelTiro(Blanco b, bool pega) =>
            Camara.transform.position + Camara.transform.forward * 1.5f + Camara.transform.right * (pega ? 0f : 3f) - Vector3.up * 0.6f;

        // ------------------------------------------------------------ piloto automatico: punteria comun
        protected void Apuntar(ref Control c, float alcance = 90f, float dt = 1f / 30f)
        {
            Vector3 o = Camara.transform.position;
            Blanco mejor = null; float puntaje = float.MaxValue; float yaw = 0f, pitch = 0f;
            foreach (var b in Blancos)
            {
                if (!b.Vivo || b.Edad < Piloto.Reaccion) continue;
                Vector3 v = b.Posicion - o;
                float d = v.magnitude;
                if (d > alcance) continue;
                float y = Mathf.DeltaAngle(RumboBase, Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg);
                float p = Mathf.Asin(Mathf.Clamp(v.y / d, -1f, 1f)) * Mathf.Rad2Deg;
                if (y < LimiteDeRumbo.x || y > LimiteDeRumbo.y || p < LimiteDeElevacion.x || p > LimiteDeElevacion.y) continue;
                float s = d * (b.Proyectil ? 0.2f : b.Cadencia > 0f ? 1f : 2f) - (b.Aviso >= 0f ? 15f : 0f);
                if (s < puntaje) { puntaje = s; mejor = b; yaw = y; pitch = p; }
            }
            cambioDeError -= dt;
            if (cambioDeError <= 0f)
            {
                cambioDeError = 0.5f;
                errorRumbo = ((float)azarDelPiloto.NextDouble() * 2f - 1f) * Piloto.Error;
                errorElevacion = ((float)azarDelPiloto.NextDouble() * 2f - 1f) * Piloto.Error;
            }
            c.Rumbo = Mathf.MoveTowards(rumbo, mejor != null ? yaw + errorRumbo : 0f, Piloto.VelocidadDeMira * dt);
            c.Elevacion = Mathf.MoveTowards(elevacion, mejor != null ? pitch + errorElevacion : 0f, Piloto.VelocidadDeMira * 0.75f * dt);
            // Como un jugador: tira cuando ya esta encima, y suelta antes de recalentar.
            c.Disparar = mejor != null && Calor < 0.92f && EnLaMira(out _) != null;
        }

        // ------------------------------------------------------------ efectos
        protected void Sonar(AudioClip c, float v)
        {
            if (sonidos != null && c != null && v > 0.01f) sonidos.PlayOneShot(c, v * AudioDirector.GainFor(SfxChannel.Sfx));
        }

        protected void Disparo(Vector3 a, Vector3 b, Material m, float ancho)
        {
            SP.Vfx.VfxModos.Tiro(a, b);
            Trazo t = null;
            foreach (var x in trazos) if (x.Queda <= 0f) { t = x; break; }
            if (t == null) trazos.Add(t = NuevoTrazo());
            t.L.sharedMaterial = m; t.L.startWidth = ancho * 0.35f; t.L.endWidth = ancho;
            t.L.SetPosition(0, a); t.L.SetPosition(1, b); t.L.enabled = true;
            t.Queda = 0.07f;
        }

        protected void Particula(Vector3 pos, float e0, float e1, float vida, Vector3 vel, Material m, float gravedad = 0f, bool cubo = false)
        {
            if (efectos.Count > 220) return;
            ParticulasPedidas++;
            var libres = cubo ? cubosLibres : bolasLibres;
            Transform t;
            if (libres.Count > 0)
            {
                t = libres.Pop();
                t.GetComponent<MeshRenderer>().sharedMaterial = m;
                t.gameObject.SetActive(true);
            }
            else
            {
                t = cubo ? Piezas.Caja(mundo, "Fx", pos, Vector3.one, m).transform : Piezas.Bola(mundo, "Fx", pos, 0.5f, m).transform;
                ParticulasCreadas++;
            }
            t.position = pos;
            t.localScale = Vector3.one * e0;
            var fx = efectosLibres.Count > 0 ? efectosLibres.Pop() : new Efecto();
            fx.T = t; fx.Edad = 0f; fx.Vida = vida; fx.Escala0 = e0; fx.Escala1 = e1; fx.Velocidad = vel; fx.Gravedad = gravedad; fx.Cubo = cubo;
            efectos.Add(fx);
        }

        Vector3 AlAzar() => new Vector3((float)azar.NextDouble() * 2f - 1f, (float)azar.NextDouble() * 2f - 1f, (float)azar.NextDouble() * 2f - 1f);

        protected void Chispa(Vector3 p, float e) => Particula(p, e, 0.05f, 0.12f, Vector3.zero, Piezas.Luz("chispa", new Color(1f, 0.9f, 0.5f), 4f));

        protected void Explosion(Vector3 p, float r)
        {
            SP.Vfx.VfxModos.ExplosionDeSecuencia(p, r);
            Particula(p, r * 0.4f, r * 1.5f, 0.3f, Vector3.zero, Piezas.Luz("fuego", new Color(1f, 0.55f, 0.1f), 3f));
            for (int i = 0; i < 5; i++) Particula(p + AlAzar() * r * 0.4f, r * 0.4f, r * 1.1f, 0.9f, AlAzar() * 1.5f + Vector3.up * 2.5f, Piezas.Mat("humo", 0.16f, 0.15f, 0.14f));
            for (int i = 0; i < 9; i++) Particula(p, 0.22f, 0.08f, 0.8f, AlAzar() * 9f + Vector3.up * 6f, Piezas.Acero, 18f, true);
            Sonar(ClipDeExplosion, Mathf.Clamp01(1f - Vector3.Distance(p, Camara.transform.position) / 160f) * 0.8f);
        }

        void MoverEfectos(float dt)
        {
            for (int i = efectos.Count - 1; i >= 0; i--)
            {
                var e = efectos[i];
                e.Edad += dt;
                if (e.Edad >= e.Vida) { e.T.gameObject.SetActive(false); (e.Cubo ? cubosLibres : bolasLibres).Push(e.T); efectosLibres.Push(e); efectos.RemoveAt(i); continue; }
                float k = e.Edad / e.Vida;
                e.Velocidad.y -= e.Gravedad * dt;
                e.T.position += e.Velocidad * dt;
                e.T.localScale = Vector3.one * (k > 0.75f ? Mathf.Lerp(e.Escala1, 0f, (k - 0.75f) * 4f) : Mathf.Lerp(e.Escala0, e.Escala1, k / 0.75f));
            }
            foreach (var t in trazos)
                if (t.Queda > 0f && (t.Queda -= dt) <= 0f) t.L.enabled = false;
        }

        // ------------------------------------------------------------ jugador (solo en Play, sin piloto automatico)
        public bool Pausado { get; private set; }
        float ratonX, ratonY;

        void Start()
        {
            if (Hud != null) return;
            Automatico = AutoSecuencia.Activa;
            Semilla = ElegirSemilla(Automatico);
            RelojDeJuego.PedirEscala(1f);
            Armar();
            GameLog.Line("[Secuencia] mision " + Id + " semilla " + Semilla);
            if (Automatico) gameObject.AddComponent<AutoSecuencia>().Iniciar(this);
            else { EmpezarConIntro(); Cursor.lockState = CursorLockMode.Locked; MostrarPrimerosPasos(); SP.Presentation.Pausa.Registrar(this); }
        }

        protected virtual void MostrarPrimerosPasos() { }

        void Update()
        {
            if (Hud == null || Automatico) return;
            var t = Keyboard.current;
            var r = Mouse.current;
            var pad = Gamepad.current;
            if (Pausado) return;
            float dt = Time.deltaTime;
            var c = new Control();
            PedirZoom(SP.CameraSystem.ZoomDeMira.Pedido());
            if (Fase == FaseDeSecuencia.Intro || Fase == FaseDeSecuencia.Final)
            {
                bool salta = (t != null && t.spaceKey.isPressed) || (pad != null && pad.buttonSouth.isPressed);
                saltando = salta ? saltando + dt : 0f;
                if (saltando >= 1f) { saltando = 0f; TerminarCinematica(); return; }
            }
            float sensibilidad = PlayerPrefs.GetFloat("sp_sensitivity", 0.15f);
            int invertir = PlayerPrefs.GetInt("sp_invert_y", 0) == 1 ? -1 : 1;
            if (t != null)
            {
                c.Lado = (t.dKey.isPressed ? 1f : 0f) - (t.aKey.isPressed ? 1f : 0f);
                c.Marcha = (t.wKey.isPressed ? 1f : 0f) - (t.sKey.isPressed ? 1f : 0f);
                c.Saltar = t.spaceKey.isPressed;
            }
            if (r != null)
            {
                if (r.leftButton.wasPressedThisFrame && Fase != FaseDeSecuencia.Completada && Cursor.lockState != CursorLockMode.Locked) Cursor.lockState = CursorLockMode.Locked;
                var delta = SP.Player.MiraDelMouse.Delta(r) * (sensibilidad * FactorDeSensibilidad);
                ratonX = delta.x; ratonY = delta.y * invertir;
                c.Disparar = r.leftButton.isPressed;
            }
            if (pad != null)
            {
                var izq = pad.leftStick.ReadValue();
                c.Lado = Mathf.Clamp(c.Lado + izq.x, -1f, 1f);
                c.Marcha = Mathf.Clamp(c.Marcha + izq.y, -1f, 1f);
                var der = pad.rightStick.ReadValue() * (130f * dt * FactorDeSensibilidad);
                ratonX += der.x; ratonY += der.y * invertir;
                c.Disparar |= pad.rightTrigger.isPressed;
                c.Saltar |= pad.buttonSouth.isPressed;
            }
            c.Rumbo = rumbo + ratonX; c.Elevacion = elevacion + ratonY;
            Paso(AComando(c), Mathf.Min(dt, 0.05f));
        }

        // Fase 3: la pausa es la comun (PauseController). Antes este modo leia Esc / Start y SecuenciaHud armaba su propia
        // ventana (CONTINUAR, HORIZONTE ESTABLE, REINICIAR, MENU PRINCIPAL o ABANDONAR MISION); ahora esos botones propios
        // se le pasan a la pausa comun.
        public void Pausar(bool si) => SP.Presentation.Pausa.Poner(si);
        bool SP.Presentation.IAnfitrionDePausa.PuedePausar => Hud != null && !Automatico && Fase != FaseDeSecuencia.Completada;
        bool SP.Presentation.IAnfitrionDePausa.QuiereElPuntero => Hud != null && !Automatico && Fase != FaseDeSecuencia.Completada && !Pausado;
        bool SP.Presentation.IAnfitrionDePausa.EnRed => false;
        bool SP.Presentation.IAnfitrionDePausa.AtrasAntesDePausar() => false;
        void SP.Presentation.IAnfitrionDePausa.AlCambiarLaPausa(bool abierta)
        {
            Pausado = abierta;
            if (Hud != null) Hud.Pausa(abierta);
        }
        void SP.Presentation.IAnfitrionDePausa.AccionesDePausa(System.Collections.Generic.List<SP.Presentation.AccionDePausa> lista)
        {
            lista.Add(new SP.Presentation.AccionDePausa(Comodidad ? "HORIZONTE ESTABLE: SI" : "HORIZONTE ESTABLE: NO", () => PonerComodidad(!Comodidad), false));
            lista.Add(new SP.Presentation.AccionDePausa("REINICIAR", () => Salir(gameObject.scene.name)));
        }
        string SP.Presentation.IAnfitrionDePausa.RotuloDeSalida => MisionDeCampana.Es(Id) ? "ABANDONAR MISIÓN" : "VOLVER AL MENÚ";
        void SP.Presentation.IAnfitrionDePausa.Salir()
        {
            if (MisionDeCampana.Es(Id)) VolverALaHistoria(false); else Salir("SC_MainMenu");
        }

        // Vuelta a la historia: deja el juego sin pausa y con el mouse libre, y avisa.
        public void VolverALaHistoria(bool gano)
        {
            Soltar();
            MisionDeCampana.Terminar(gano);
        }

        void Soltar()
        {
            Pausado = false;
            RelojDeJuego.PedirEscala(1f);
            AudioListener.pause = false;
            Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
        }

        public void Salir(string escena)
        {
            RelojDeJuego.PedirEscala(1f);
            AudioListener.pause = false;
            Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
            SceneLoader.Cargar(escena);
        }

        // Las mallas del terreno se arman por partida: hay que soltarlas a mano (en las pruebas no corre OnDestroy).
        public void Liberar()
        {
            if (mundo == null) return;
            AlLiberar();
            foreach (var f in mundo.GetComponentsInChildren<MeshFilter>(true))
                if (f.sharedMesh != null && f.sharedMesh.hideFlags == HideFlags.DontSave) Piezas.Borrar(f.sharedMesh);
        }

        void OnDestroy() { SP.Presentation.Pausa.Quitar(this); Liberar(); if (Pausado) { RelojDeJuego.PedirEscala(1f); AudioListener.pause = false; } }
    }
}
