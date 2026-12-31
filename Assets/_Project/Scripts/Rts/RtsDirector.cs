using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using SP.Actors;
using SP.Ai;
using SP.Combat;
using SP.Core;
using SP.Enemigos;
using SP.Tropa;
using SP.Vehicles;

namespace SP.Rts
{
    // Lo que se elige en el menu antes de cargar la escena.
    public static class RtsAjustes
    {
        public static int Mapa;
        public static bool BasesInvertidas;   // solo la partida automatica (-rtsinvertir): separa ventaja de bando de la de posicion
        public static int Dificultad = 1;
        public static readonly string[] Dificultades = { "FACIL", "NORMAL", "DIFICIL" };
    }

    // RTS: la partida. Reusa soldados, cerebros, ordenes y vehiculos del juego; agrega base, economia, niebla y victoria.
    public partial class RtsDirector : MonoBehaviour
    {
        public const string Escena = "SC_RTS";
        public const float TopeDePartida = 1800f, IntervaloDeOrdenes = 0.25f, IntervaloDeNiebla = 0.3f;

        public static RtsDirector Activo { get; private set; }

        public GameObject prefabAliado, prefabEnemigo, prefabVehiculo;
        public Projectile prefabProyectil;

        public RtsMapa Mapa { get; private set; }
        public readonly RtsBando[] Bandos = { new RtsBando(), new RtsBando() };
        public readonly RtsNiebla[] Nieblas = { new RtsNiebla(), new RtsNiebla() };
        public readonly List<RtsUnidad> Unidades = new List<RtsUnidad>();
        public readonly List<RtsEdificio> Edificios = new List<RtsEdificio>();
        public readonly List<RtsYacimiento> Yacimientos = new List<RtsYacimiento>();
        public readonly List<RtsIA> Comandantes = new List<RtsIA>();
        public float Tiempo { get; private set; }
        public bool Terminada { get; private set; }
        public TeamId Ganador { get; private set; }
        public string MotivoDeFin { get; private set; } = "";
        public bool RevelarTodo;                      // IA contra IA: se ve el mapa entero
        public TeamId Vista = TeamId.Player;
        public event Action<string> AvisoDeTexto;

        Transform raiz;
        NavMeshDataInstance malla;
        float relojDeOrdenes, relojDeNiebla;
        int numero;
        bool preparado;
        float proximoAvisoDeAtaque;
        readonly List<RtsUnidad> turno = new List<RtsUnidad>(128);
        bool alReves;
        public ProjectilePool Pool { get; private set; }
        public CaidasDeTropa Caidas { get; private set; }   // 10 s para levantar al caido; despues muere de verdad

        public RtsBando Bando(TeamId b) => Bandos[(int)b];
        public static TeamId Rival(TeamId b) => b == TeamId.Player ? TeamId.Enemy : TeamId.Player;
        public RtsNiebla Niebla(TeamId b) => Nieblas[(int)b];

        void Start()
        {
            if (preparado) return;
            var args = Environment.GetCommandLineArgs();
            bool auto = Array.IndexOf(args, RtsAuto.Argumento) >= 0;
            if (auto) gameObject.AddComponent<RtsAuto>().Configurar(this, args);
            else
            {
                if (SP.Red.Sesion.EnRed) { RtsAjustes.Mapa = SP.Red.CampanaEnRed.MapaDeRts(SP.Red.Sesion.Red.Capitulo); Vista = LadoDe(SP.Red.Sesion.JugadorLocal); }
                Preparar(RtsAjustes.Mapa);
                if (!EsCopia && !Duelo) Comandantes.Add(new RtsIA(this, TeamId.Enemy, RtsAjustes.Dificultad));
                gameObject.AddComponent<RtsControles>().Iniciar(this);
            }
        }

        public void Preparar(int mapa)
        {
            preparado = true;
            Activo = this;
            SP.Red.ModoEnRed.Registrar(this);
            Caidas = new CaidasDeTropa(null, RetirarCuerpo);
            Caidas.Levantado += AlLevantar;
            SP.Ai.Goap.ActivadorGoap.Ocupado = TieneOrden;
            Dificultad.SinEscala = true;           // sin el perfil de vida y dano de la campana: los dos bandos son iguales
            Dificultad.Forzada = NivelDificultad.Medio;
            Dificultad.Activa = false;           // puede quedar encendida de la campana: punteria y reaccion distintas por bando
            Projectile.BandosIguales = true;     // y sin las ventajas solo azules: cabeza, repliegue del herido y dano a vehiculos
            AiBrain.IAPausada = false;
            Mapa = RtsMapa.Crear(mapa);
            if (RtsAjustes.BasesInvertidas) (Mapa.Bases[0], Mapa.Bases[1]) = (Mapa.Bases[1], Mapa.Bases[0]);
            raiz = new GameObject("RTS").transform;
            var arena = new GameObject("Escenario").transform;
            arena.SetParent(raiz, false);
            Ambiente();
            malla = RtsMundo.Escenario(Mapa, arena);
            if (Application.isPlaying)
            {
                var g = new GameObject("Proyectiles");
                g.transform.SetParent(raiz, false);
                Pool = g.AddComponent<ProjectilePool>();
                Pool.Configure(prefabProyectil, 96);
                if (WorldSimulationDriver.Instance == null) raiz.gameObject.AddComponent<WorldSimulationDriver>();
            }
            if (Application.isPlaying && !SP.Red.Sesion.EnRed)
            {
                ReservaDeSoldados.Activar(this);
                SP.Tropa.Tipos.EquipoDeTropa.Precalentar();
                ReservaDeSoldados.Precalentar(prefabAliado, 32, Mapa.Bases[0]);
                ReservaDeSoldados.Precalentar(prefabEnemigo, 32, Mapa.Bases[1]);
                ReservaDeVehiculos.Activar(this);
                for (int i = 0; i < 2; i++)   // la primera tanda de cada modelo de cada bando
                {
                    ReservaDeVehiculos.Precalentar(prefabVehiculo, false, 2, Mapa.Bases[i]);
                    ReservaDeVehiculos.Precalentar(prefabVehiculo, true, 2, Mapa.Bases[i]);
                }
            }
            PrepararMallas();
            foreach (var y in Mapa.Yacimientos)
                Yacimientos.Add(new RtsYacimiento { Tipo = y.Tipo, Cantidad = y.Cantidad, Posicion = y.Punto, Objeto = RtsMundo.Veta(arena, y) });
            for (int i = 0; i < 2 && !EsCopia; i++)
            {
                var bando = (TeamId)i;
                var centro = CrearEdificio(bando, TipoDeEdificio.Centro, Mapa.Bases[i], true);
                var hacia = -Mapa.Bases[i].normalized;
                centro.Reunion = Mapa.Bases[i] + hacia * 8f;
                for (int k = 0; k < 4; k++)
                {
                    var u = CrearUnidad(bando, TipoDeUnidad.Obrero, Mapa.Bases[i] + Quaternion.Euler(0f, -45f + 30f * k, 0f) * hacia * 6.5f);
                    if (u != null) Recolectar(u, VetaCercana(u.Posicion, TipoDeRecurso.Chatarra));
                }
            }
            Bando(TeamId.Player).UnidadesCreadas = Bando(TeamId.Enemy).UnidadesCreadas = 0;
            ActualizarNiebla();
        }

        // GOAP solo toma a la guarnicion en reposo: pisando las ordenes, el rival casi nunca atacaba y perdia 16 de 20 espejos.
        bool TieneOrden(Soldier s)
        {
            for (int i = 0; i < Unidades.Count; i++) if (Unidades[i].Soldado == s) return Unidades[i].Orden != Orden.Quieto;
            return false;
        }

        void Ambiente()
        {
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.55f, 0.57f, 0.62f);
            RenderSettings.fog = false;
            var sol = new GameObject("Sol").AddComponent<Light>();
            sol.transform.SetParent(raiz, false);
            sol.transform.rotation = Quaternion.Euler(52f, -35f, 0f);
            sol.type = LightType.Directional; sol.color = new Color(1f, 0.95f, 0.85f); sol.intensity = 1.25f; sol.shadows = LightShadows.Soft;
        }

        void OnDestroy()
        {
            if (malla.valid) malla.Remove();
            ReservaDeSoldados.Desactivar(this);
            ReservaDeVehiculos.Desactivar(this);
            SP.Red.ModoEnRed.Quitar(this);
            if (Activo == this)
            {
                Activo = null;
                Dificultad.SoltarModoDeDominio();
                Projectile.BandosIguales = false;
                SP.Ai.Goap.ActivadorGoap.Ocupado = null;
                AiBrain.IAPausada = false;       // Terminar() la pausa: sin esto los otros modos quedan quietos (A02-68)
            }
        }

        void Update()
        {
            if (preparado) Avanzar(Time.deltaTime);
        }

        public void Avanzar(float dt)
        {
            if (Terminada || dt <= 0f) return;
            Tiempo += dt;
            if (EsCopia) { AvanzarCopia(dt); return; }
            TickEdificios(dt);
            // A08-10: lo que sobra del intervalo se guarda (antes se descartaba y todo iba mas lento segun los cuadros por segundo).
            relojDeOrdenes -= dt;
            if (relojDeOrdenes <= 0.0001f)
            {
                // Un cuadro mas largo que dos intervalos se cobra entero de una vez.
                float paso = -relojDeOrdenes < IntervaloDeOrdenes ? IntervaloDeOrdenes : IntervaloDeOrdenes - relojDeOrdenes;
                relojDeOrdenes += paso;
                // Sentido sorteado, por lo mismo que WorldSimulationDriver: el orden de la lista no puede ser una ventaja.
                turno.Clear(); turno.AddRange(Unidades);
                alReves = UnityEngine.Random.value < 0.5f;
                for (int i = 0; i < turno.Count; i++) TickUnidad(turno[alReves ? turno.Count - 1 - i : i], paso);
                MandarGolpes();
            }
            Caidas.Tick(dt);
            relojDeNiebla -= dt;
            if (relojDeNiebla <= 0f) { relojDeNiebla = IntervaloDeNiebla; ActualizarNiebla(); ActualizarFactores(); }
            for (int i = 0; i < Comandantes.Count; i++) Comandantes[alReves ? Comandantes.Count - 1 - i : i].Tick(dt);
            SP.Ai.Goap.ActivadorGoap.Revisar(this, dt);
            RevisarFinal();
        }

        // ------------------------------------------------------------ consultas
        public int CupoUsado(TeamId b)
        {
            int n = 0;
            foreach (var u in Unidades) if (u.Bando == b && u.Viva) n += u.Ficha.Cupo;
            foreach (var e in Edificios)
                if (e.Bando == b && e.Viva) foreach (var c in e.Cola) if (!c.EsMejora) n += RtsCatalogo.De(c.Unidad).Cupo;
            return n;
        }

        public int CupoTotal(TeamId b)
        {
            int n = 0;
            foreach (var e in Edificios) if (e.Bando == b && e.Viva && e.Listo) n += e.Ficha.Cupo;
            return Mathf.Min(n, RtsCatalogo.CupoMaximo);
        }

        public bool TieneEdificio(TeamId b, TipoDeEdificio t)
        {
            foreach (var e in Edificios) if (e.Bando == b && e.Tipo == t && e.Listo && e.Viva) return true;
            return false;
        }

        public RtsEdificio Buscar(TeamId b, TipoDeEdificio t, bool listo = true)
        {
            RtsEdificio mejor = null;
            foreach (var e in Edificios)
                if (e.Bando == b && e.Tipo == t && e.Viva && (!listo || e.Listo) && (mejor == null || e.Cola.Count < mejor.Cola.Count)) mejor = e;
            return mejor;
        }

        public RtsYacimiento VetaCercana(Vector3 p, TipoDeRecurso? tipo, float radio = 999f)
        {
            RtsYacimiento mejor = null;
            float d = radio * radio;
            foreach (var y in Yacimientos)
            {
                if (y.Agotado || (tipo.HasValue && y.Tipo != tipo.Value)) continue;
                float x = (y.Posicion - p).sqrMagnitude;
                if (x < d) { d = x; mejor = y; }
            }
            return mejor;
        }

        RtsEdificio Entrega(TeamId b, Vector3 p)
        {
            RtsEdificio mejor = null;
            float d = float.MaxValue;
            foreach (var e in Edificios)
            {
                if (e.Bando != b || !e.Listo || !e.Viva || (e.Tipo != TipoDeEdificio.Centro && e.Tipo != TipoDeEdificio.Deposito)) continue;
                float x = (e.Posicion - p).sqrMagnitude;
                if (x < d) { d = x; mejor = e; }
            }
            return mejor;
        }

        // Enemigo vivo mas cercano; 'visto' exige que la niebla del bando lo deje ver.
        public RtsUnidad UnidadEnemiga(TeamId b, Vector3 p, float radio, bool visto = true)
        {
            RtsUnidad mejor = null;
            float d = radio * radio;
            foreach (var u in Unidades)
            {
                if (u.Bando == b || !u.Viva || (visto && !Niebla(b).Visible(u.Posicion))) continue;
                float x = (u.Posicion - p).sqrMagnitude;
                if (x < d) { d = x; mejor = u; }
            }
            return mejor;
        }

        public RtsEdificio EdificioEnemigo(TeamId b, Vector3 p, float radio)
        {
            RtsEdificio mejor = null;
            float d = radio;
            foreach (var e in Edificios)
            {
                if (e.Bando == b || !e.Viva) continue;
                float x = Vector3.Distance(e.Posicion, p) - e.Radio;
                if (x < d) { d = x; mejor = e; }
            }
            return mejor;
        }

        // ------------------------------------------------------------ creacion
        public bool PuedeUbicar(TipoDeEdificio tipo, Vector3 p)
        {
            float medio = RtsCatalogo.De(tipo).Lado * 0.5f;
            if (Mapa.Bloqueado(p.x, p.z, medio + 0.6f)) return false;
            foreach (var e in Edificios)
                if (e.Viva && Mathf.Abs(e.Posicion.x - p.x) < medio + e.Ficha.Lado * 0.5f + 1.2f && Mathf.Abs(e.Posicion.z - p.z) < medio + e.Ficha.Lado * 0.5f + 1.2f) return false;
            foreach (var y in Yacimientos)
                if (!y.Agotado && Mathf.Abs(y.Posicion.x - p.x) < medio + 2.3f && Mathf.Abs(y.Posicion.z - p.z) < medio + 2.3f) return false;
            foreach (var u in Unidades)
                if (u.Viva && u.Tipo != TipoDeUnidad.Obrero && Mathf.Abs(u.Posicion.x - p.x) < medio + 0.6f && Mathf.Abs(u.Posicion.z - p.z) < medio + 0.6f) return false;
            return true;
        }

        public bool RequisitosDe(TeamId b, TipoDeEdificio tipo)
        {
            var f = RtsCatalogo.De(tipo);
            return !f.Requiere.HasValue || TieneEdificio(b, f.Requiere.Value);
        }

        // Coloca la obra, la cobra y manda a los obreros a levantarla.
        public RtsEdificio Construir(TeamId b, TipoDeEdificio tipo, Vector3 p, IEnumerable<RtsUnidad> obreros)
        {
            p.y = 0f;
            if (EsCopia)
            {
                if (!RequisitosDe(b, tipo) || !PuedeUbicar(tipo, p) || !Bando(b).Alcanza(RtsCatalogo.De(tipo).Costo)) return null;
                var grupo = new List<RtsUnidad>(obreros);
                Pedir(C.Construir, w => { Escribir(w, grupo); w.Write((byte)tipo); Punto(w, p); });
                return new RtsEdificio { Bando = b, Tipo = tipo };   // la obra de verdad llega con el estado
            }
            if (!RequisitosDe(b, tipo) || !PuedeUbicar(tipo, p) || !Bando(b).Cobrar(RtsCatalogo.De(tipo).Costo)) return null;
            var e = CrearEdificio(b, tipo, p, false);
            if (obreros != null)
                foreach (var o in obreros)
                    if (o.Tipo == TipoDeUnidad.Obrero && o.Bando == b) Levantar(o, e);
            return e;
        }

        public RtsEdificio CrearEdificio(TeamId b, TipoDeEdificio tipo, Vector3 p, bool listo)
        {
            var f = RtsCatalogo.De(tipo);
            var g = new GameObject(f.Nombre + "_" + b + "_" + (++numero));
            g.transform.SetParent(raiz, false);
            g.transform.position = p;
            var e = new RtsEdificio { Bando = b, Tipo = tipo, Raiz = g.transform, Radio = f.Lado * 0.5f, Numero = numero, Avance = listo ? 1f : 0.02f };
            e.Modelo = RtsMundo.Edificio(g, tipo, b, out e.Cabezal);
            e.Salud = g.AddComponent<Health>();
            e.Salud.Initialize(-1, f.Vida);
            if (!listo) e.Salud.RestaurarVida(Mathf.Max(1, f.Vida / 5));
            e.VidaVista = e.Salud.Current;
            e.Reunion = p + (-p).normalized * (f.Lado * 0.5f + 3f);
            e.Marca = Anillo(g.transform, f.Lado * 0.72f, RtsMundo.ColorDe(b), 0.22f);
            e.Anillo = Anillo(g.transform, f.Lado * 0.8f, new Color(0.3f, 1f, 0.3f), 0.18f);
            e.Anillo.SetActive(false);
            e.Modelo.localScale = new Vector3(1f, Mathf.Max(0.15f, e.Avance), 1f);
            Edificios.Add(e);
            return e;
        }

        // Cada unidad nueva pedia sus mallas: los mismos tres o cuatro anillos y las dos piezas del obrero.
        static readonly Dictionary<(float, float), Mesh> anillos = new Dictionary<(float, float), Mesh>();
        static Mesh cupulaDeCasco, cajaDeMochila;
        static Mesh MallaDeAnillo(float radio, float grosor)
        {
            if (!anillos.TryGetValue((radio, grosor), out var m) || m == null) anillos[(radio, grosor)] = m = MallaProcedural.Anillo(radio, grosor, 24);
            return m;
        }

        // Los anillos de unidad y las piezas del obrero, hechos en la carga: si no, nacen con la primera unidad de cada tipo.
        static void PrepararMallas()
        {
            MallaDeAnillo(RadioAPie * 0.85f, 0.09f); MallaDeAnillo(RadioAPie * 1.15f, 0.1f);
            MallaDeAnillo(RadioDeVehiculo * 0.85f, 0.16f); MallaDeAnillo(RadioDeVehiculo * 1.15f, 0.1f);
            if (cupulaDeCasco == null) cupulaDeCasco = MallaProcedural.Cupula(0.34f, 10, 3);
            if (cajaDeMochila == null) cajaDeMochila = MallaProcedural.Caja(new Vector3(0.55f, 0.6f, 0.35f), 0.06f);
        }

        static GameObject Anillo(Transform padre, float radio, Color color, float grosor)
        {
            var go = new GameObject("Anillo");
            go.transform.SetParent(padre, false);
            go.transform.localPosition = new Vector3(0f, 0.08f, 0f);
            go.AddComponent<MeshFilter>().sharedMesh = MallaDeAnillo(radio, grosor);
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = KitDeEnemigo.Material("rts_anillo_" + ColorUtility.ToHtmlStringRGB(color), color, 0f, 0f, color);
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return go;
        }

        public RtsUnidad CrearUnidad(TeamId b, TipoDeUnidad tipo, Vector3 p)
        {
            var f = RtsCatalogo.De(tipo);
            RtsUnidad u;
            if (f.Vehiculo) u = CrearVehiculo(b, tipo, p);
            else
            {
                var s = CrearSoldado(b, tipo, p, f.Vida);
                if (s == null) return null;
                u = new RtsUnidad { Bando = b, Tipo = tipo, Soldado = s, Salud = s.Health, Raiz = s.transform, Radio = 0.7f };
                if (tipo == TipoDeUnidad.Obrero) { VestirDeObrero(s); if (s.Brain != null) s.Brain.Pasivo = true; }
            }
            if (u == null) return null;
            Vestir(u);
            Bando(b).UnidadesCreadas++;
            return u;
        }

        const float RadioDeVehiculo = 2f, RadioAPie = 0.75f;

        // Anillos de bando y seleccion, y alta en la lista.
        void Vestir(RtsUnidad u)
        {
            var b = u.Bando;
            var f = u.Ficha;
            float r = f.Vehiculo ? RadioDeVehiculo : RadioAPie;
            u.Radio = r;
            u.Marca = Anillo(u.Raiz, r * 0.85f, RtsMundo.ColorDe(b), f.Vehiculo ? 0.16f : 0.09f);
            u.Anillo = Anillo(u.Raiz, r * 1.15f, new Color(0.3f, 1f, 0.3f), 0.1f);
            u.Anillo.SetActive(false);
            if (!f.Vehiculo)
            {
                // El pivote del soldado esta a la altura de la cadera.
                float y = -u.Raiz.position.y + 0.08f;
                u.Marca.transform.localPosition = u.Anillo.transform.localPosition = new Vector3(0f, y, 0f);
            }
            if (f.Vehiculo)
                foreach (var anillo in new[] { u.Marca, u.Anillo })
                {
                    var e = anillo.transform.parent.lossyScale;
                    anillo.transform.localScale = new Vector3(1f / e.x, 1f / e.y, 1f / e.z);
                }
            u.Destino = u.Posicion;
            u.Ocultar(false);
            Unidades.Add(u);
        }

        Soldier CrearSoldado(TeamId b, TipoDeUnidad tipo, Vector3 p, int vida)
        {
            var f = RtsCatalogo.De(tipo);
            return FabricaDeSoldados.Crear(new PedidoDeSoldado
            {
                Prefab = b == TeamId.Player ? prefabAliado : prefabEnemigo,
                Padre = raiz,
                Nombre = (b == TeamId.Player ? "Rts_" : "RtsR_") + tipo + "_" + (++numero),
                Bando = b,
                Clase = f.Clase,
                Vida = vida,
                Punto = p,
                Rumbo = Quaternion.LookRotation((-p + Vector3.forward * 0.01f).normalized),
                RadioDeMalla = 6f,
                Balas = Pool,
                Vision = f.Vision * Bando(b).FactorDeVision,
                Ataque = Mathf.Max(8f, f.Alcance * 0.75f),
                MismasArmas = true,   // los dos bandos son iguales
            });
        }

        // El obrero no lleva el arma a la vista y se reconoce por el casco.
        static void VestirDeObrero(Soldier s)
        {
            if (s == null) return;
            if (s.Weapon != null && s.Weapon.WeaponVisualRenderer != null) s.Weapon.WeaponVisualRenderer.enabled = false;
            Casco(s.transform);
        }

        static void Casco(Transform s)
        {
            var naranja = KitDeEnemigo.Material("rts_obra", new Color(1f, 0.5f, 0.05f), 0.3f, 0f, new Color(0.3f, 0.12f, 0f));
            KitDeEnemigo.Pieza(s, "CascoDeObra", cupulaDeCasco != null ? cupulaDeCasco : cupulaDeCasco = MallaProcedural.Cupula(0.34f, 10, 3), naranja, new Vector3(0f, 0.82f, 0f));
            KitDeEnemigo.Pieza(s, "Mochila", cajaDeMochila != null ? cajaDeMochila : cajaDeMochila = MallaProcedural.Caja(new Vector3(0.55f, 0.6f, 0.35f), 0.06f), naranja, new Vector3(0f, 0.25f, -0.32f));
        }

        RtsUnidad CrearVehiculo(TeamId b, TipoDeUnidad tipo, Vector3 p)
        {
            if (prefabVehiculo == null) return null;
            var f = RtsCatalogo.De(tipo);
            bool ligero = f.Ligero;
            if (NavMesh.SamplePosition(p, out var hit, 8f, NavMesh.AllAreas)) p = hit.position;
            var go = ReservaDeVehiculos.Sacar(prefabVehiculo, ligero, p + Vector3.up * 0.6f, Quaternion.LookRotation((-p + Vector3.forward * 0.01f).normalized), raiz);
            go.name = f.Nombre + "_" + b + "_" + (++numero);
            var v = go.GetComponent<Vehicle>();
            if (v == null) { RtsMundo.Quitar(go); return null; }
            go.transform.localScale *= f.Escala;
            var motor = go.GetComponent<VehicleMotor>();
            if (motor != null && !Mathf.Approximately(f.Rapidez, 1f)) motor.Configurar(motor.VelocidadBase * f.Rapidez, motor.Aceleracion * f.Rapidez);
            v.Health.Initialize(-1, f.Vida);
            // La barra flotante del vehiculo duplica la del HUD y mide el doble que el vehiculo visto desde arriba.
            var barra = SP.Presentation.BarraDeVidaVehiculo.Asegurar(v);
            if (barra != null) barra.enabled = false;
            if (b == TeamId.Enemy) v.AsignarBando(TeamId.Enemy, new Color(0.55f, 0.13f, 0.11f));
            else v.MarcarBando(TeamId.Player);
            var cerebro = go.GetComponent<VehicleBrain>();
            cerebro?.Bootstrap();
            var u = new RtsUnidad { Bando = b, Tipo = tipo, Vehiculo = v, CerebroDeVehiculo = cerebro, Salud = v.Health, Raiz = go.transform };
            var roles = new[] { VehicleSeatRole.Driver, ligero ? VehicleSeatRole.Passenger1 : VehicleSeatRole.Gunner };
            for (int i = 0; i < 2; i++)
            {
                var s = CrearSoldado(b, TipoDeUnidad.Fusilero, p + go.transform.right * (i == 0 ? -3f : 3f), 100);
                if (s == null) continue;
                v.Mount(s, roles[i], instantaneo: true);
                u.Tripulacion.Add(s);
            }
            if (b == TeamId.Enemy && !ligero) v.ConfigurarTripulacion(u.Tripulacion.ToArray(), roles, true);
            return u;
        }

        // ------------------------------------------------------------ niebla y mejoras
        readonly List<Renderer> dibujosDeVeta = new List<Renderer>(16);

        public void ActualizarNiebla()
        {
            for (int i = 0; i < 2; i++)
            {
                var n = Nieblas[i];
                float k = Bandos[i].FactorDeVision;
                n.Apagar();
                foreach (var u in Unidades) if ((int)u.Bando == i && u.Viva) n.Revelar(u.Posicion, u.Ficha.Vision * k);
                foreach (var e in Edificios) if ((int)e.Bando == i && e.Viva) n.Revelar(e.Posicion, e.Ficha.Vision * k);
            }
            var mia = Niebla(Vista);
            foreach (var u in Unidades) u.Ocultar(!RevelarTodo && u.Bando != Vista && !mia.Visible(u.Posicion));
            foreach (var e in Edificios) e.Ocultar(!RevelarTodo && e.Bando != Vista && !mia.Explorado(e.Posicion));
            foreach (var y in Yacimientos)
                if (y.Objeto != null)
                    {
                    y.Objeto.GetComponentsInChildren(dibujosDeVeta);
                    foreach (var r in dibujosDeVeta) r.forceRenderingOff = !RevelarTodo && !mia.Explorado(y.Posicion);
                }
        }

        // Municion del que pega y blindaje del que recibe, en el factor de dano de cada uno.
        void ActualizarFactores()
        {
            foreach (var u in Unidades)
            {
                if (u.Salud == null) continue;
                u.Salud.FactorDeDano = Bando(Rival(u.Bando)).FactorDeDano / Bando(u.Bando).FactorDeBlindaje;
                if (u.Soldado != null && u.Soldado.Motor != null)
                    u.Soldado.Motor.SpeedMultiplier = Bando(u.Bando).Tiene(Mejora.Marcha) ? 1f + RtsCatalogo.BonoDeMarcha : 1f;
            }
        }

        // ------------------------------------------------------------ victoria
        public int Puntaje(TeamId b)
        {
            var x = Bando(b);
            int n = x.Recolectado / 2 + x.Bajas * 20;
            foreach (var u in Unidades) if (u.Bando == b && u.Viva) n += u.Ficha.Costo.Chatarra + u.Ficha.Costo.Combustible;
            foreach (var e in Edificios) if (e.Bando == b && e.Viva) n += e.Ficha.Costo.Chatarra + e.Ficha.Costo.Combustible;
            return n;
        }

        void RevisarFinal()
        {
            bool azul = Buscar(TeamId.Player, TipoDeEdificio.Centro, false) != null, rojo = Buscar(TeamId.Enemy, TipoDeEdificio.Centro, false) != null;
            if (azul && rojo && Tiempo < TopeDePartida) return;
            if (azul != rojo) Terminar(azul ? TeamId.Player : TeamId.Enemy, "Centro de mando destruido");
            else Terminar(Puntaje(TeamId.Player) >= Puntaje(TeamId.Enemy) ? TeamId.Player : TeamId.Enemy, "Tiempo cumplido: gana por puntos");
        }

        public void Terminar(TeamId ganador, string motivo)
        {
            if (Terminada) return;
            Terminada = true;
            Ganador = ganador;
            MotivoDeFin = motivo;
            SP.Sonido.SonidosDeRts.Fin(ganador == Vista);
            MedirFin();
            foreach (var u in Unidades) Detener(u);
            AiBrain.IAPausada = true;
            foreach (var u in Unidades) u.CerebroDeVehiculo?.Stop();
            GameLog.Line($"[RTS] fin: gana {(ganador == TeamId.Player ? "AZUL" : "ROJO")} ({motivo}) a los {Tiempo:0} s");
        }

        // Fase 3: fin de partida (metricas y record). Puntaje: el de la partida (recolectado / 2 + 20 por baja + lo que quedo en pie).
        void MedirFin() => SP.Mision.EstadisticasDeMision.TerminarPartida(Ganador == Vista, Puntaje(Vista), MotivoDeFin, Bando(Vista).Bajas, Tiempo);

        void Aviso_(string texto) => AvisoDeTexto?.Invoke(texto);

        public void Avisar(TeamId b, string texto)
        {
            if (b == Vista) Aviso_(texto);
            if (!EsCopia && SP.Red.CoopDeCampana.Activo != null) AvisarEnRed(b, texto);
        }

        // Aparte: su lambda no tiene que pedir memoria en cada aviso sin red.
        static void AvisarEnRed(TeamId b, string texto) => SP.Red.ModoEnRed.Avisar(w => { w.Write((byte)2); w.Write((byte)b); w.Write(texto); });
    }
}
