using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Ai;
using SP.Dominio;
using SP.Efectos;
using SP.Enemigos;
using SP.Mision;
using SP.Niveles;
using SP.Player;
using SP.Presentation;
using SP.UI;
using SP.Vehicles;

namespace SP.Estandarte
{
    // CAPTURA LA BANDERA en escena. Hereda de Dominio para usar tal cual su tienda, economia, ordenes, entregas y retiro de
    // caidos (y que caer no termine la partida); las reglas del modo son las de PartidaDeBandera y la IA la de RolesDeBandera.
    // El Marcador de Dominio queda quieto: cada bando "tiene" dos puestos fijos, que solo fijan ingreso y cupo.
    public class BanderaDirector : DominioDirector
    {
        public const float SegundosEntreOrdenes = 0.7f, SegundosEntreCompras = 2f;
        public const float Carril = 38f;
        // Los cinco puntos de la tienda y las ordenes, dichos como lo que son aca (antes: letras A-E de Dominio).
        public static readonly RotulosDePuntos Rotulos = new RotulosDePuntos
        {
            Boton = new[] { "TUYA", "OESTE", "CENTRO", "ESTE", "SUYA" },
            Frase = new[] { "TU BANDERA", "LA ZONA OESTE", "LA ZONA CENTRAL", "LA ZONA ESTE", "LA BANDERA ENEMIGA" },
            Mini = new[] { "B", "O", "C", "E", "B" },
        };
        // Los dos bandos con la misma vida. Hubo una ayuda de 1,2 para el rival, calibrada cuando la tropa se quedaba clavada (COH-CTF-04B); sin
        // las trabas sobraba: con 1,0 y los dos lados del mapa, 40 partidas dan 23 a 17 y 55 a 45 capturas. -aguanterival para medir.
        public const float AguanteDelRival = 1f;
        public const float VisionDeSoldado = 22f, AtaqueDeSoldado = 13f;

        public static new BanderaDirector Activo { get; private set; }

        // Las asigna el plano.
        public Transform baseAliada, baseEnemiga;     // pie de cada bandera
        public Material materialAliado, materialEnemigo;
        public float carril = Carril;
        [NonSerialized] public float aguanteDelRival = AguanteDelRival;   // no se guarda en la escena: manda la constante

        public PartidaDeBandera Partida { get; private set; }
        public int Reapariciones { get; private set; }
        public int Ordenes { get; private set; }
        public int Compras { get; private set; }
        public bool Automatico;                       // juega tambien el bando del jugador (bot y comprobaciones)
        bool pilotoEnVivo;                             // bot con pantalla: suelta el soldado y lleva la camara
        public readonly int[] RolesVistos = new int[5];
        public readonly int[] Caidos = new int[2];    // soldados perdidos por bando en toda la partida
        // Para las comprobaciones: se fijan antes de cargar la escena.
        public static bool PilotoForzado;
        public static int CapturasForzadas;           // 0 = lo elegido en el menu
        public float SegundosJugados { get; private set; }
        public float MayorSequia { get; private set; }   // mayor rato en juego sin que pasara nada con las banderas
        public float SequiaActual => SegundosJugados - ultimaNovedad;
        float ultimaNovedad;
        int novedades;
        public readonly int[] Robos = new int[2];     // veces que cada bando se llevo la bandera ajena en toda la partida
        readonly HashSet<int> reforzados = new HashSet<int>(2048);   // crece con cada cuerpo que entra: se reserva de una vez

        readonly List<Participante> gente = new List<Participante>();
        readonly Dictionary<int, Soldier> porId = new Dictionary<int, Soldier>(128);
        readonly Dictionary<int, OrdenDeRol>[] ordenes = { new Dictionary<int, OrdenDeRol>(), new Dictionary<int, OrdenDeRol>() };
        readonly List<UnidadDeRol> tropa = new List<UnidadDeRol>();
        readonly Vector3[] puntos = new Vector3[5];   // A = mi bandera, B C D = campo, E = la enemiga (las usan mando, HUD y tienda)
        readonly int[] indiceDeCompra = new int[2];
        readonly EstandarteVisual[] visuales = new EstandarteVisual[2];
        IDisposable subCaida;
        MandoDeDominio mandoPropio;
        DominioHud hudDeTienda;
        Fase faseDeBandera;
        float relojDeOrdenes, relojDeCompras;
        int capturasPedidas, rondasPedidas;
        float segundosPedidos;

        public IReadOnlyList<Vector3> Puntos => puntos;
        public RolDeBandera? RolDe(Soldier s) => s != null && ordenes[(int)s.Team].TryGetValue(s.Id, out var o) ? o.Rol : (RolDeBandera?)null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { Activo = null; PilotoForzado = false; CapturasForzadas = 0; }

        // La IA juega tambien tu bando (lo que hace -pilotobandera), para quien lo pide con la escena ya en marcha.
        public void ActivarPiloto()
        {
            Automatico = true;
            if (mandoPropio != null) mandoPropio.enabled = false;
            if (!Application.isBatchMode) LlevarLaCamara();
        }

        // Bot con pantalla: se suelta el soldado manejado y la camara sigue la bandera.
        void LlevarLaCamara()
        {
            if (pilotoEnVivo) return;
            pilotoEnVivo = true;
            gameObject.AddComponent<CamaraDeBandera>().Configurar(this);
        }

        public void ConfigurarPartida(int capturas, int rondas, float segundos)
        {
            capturasPedidas = capturas; rondasPedidas = rondas; segundosPedidos = segundos;
        }

        protected override void OnEnable()
        {
            Activo = this;
            idDeProgreso = AjustesDeBandera.IdDeProgreso;
            base.OnEnable();
        }

        // Fuera de Play OnDisable no corre: quien arma el director a mano lo suelta con Liberar.
        public new void Liberar()
        {
            Projectile.BandosIguales = false;
            base.Liberar();
        }

        protected override void OnDisable()
        {
            Projectile.BandosIguales = false;
            subCaida?.Dispose(); subCaida = null;
            if (Activo == this) Activo = null;
            base.OnDisable();
        }

        // No es el arranque de Dominio: nada de banderas por presencia, contraofensivas ni su comandante.
        protected override void Start()
        {
            var args = Environment.GetCommandLineArgs();
            int bot = Array.IndexOf(args, "-bot");
            if (Array.IndexOf(args, "-pilotobandera") >= 0 || (bot >= 0 && bot + 1 < args.Length && args[bot + 1] == "bandera")) Automatico = true;
            if (PilotoForzado) Automatico = true;
            if (CapturasForzadas > 0) ConfigurarPartida(CapturasForzadas, 1, 360f);
            if (Automatico && !Application.isBatchMode) LlevarLaCamara();
            if (Array.IndexOf(args, "-banderacorta") >= 0) ConfigurarPartida(1, 2, 180f);
            int k = Array.IndexOf(args, "-aguanterival");   // para calibrar
            if (k >= 0 && k + 1 < args.Length && float.TryParse(args[k + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var v) && v > 0f) aguanteDelRival = v;
            bool invertidos = Array.IndexOf(args, "-ladosinvertidos") >= 0;
            if (invertidos) InvertirLados();
            Iniciar();
            PrepararSonidos();
            Desplegar();
            if (SP.Red.CampanaEnRed.SoyInvitado) return;
            if (invertidos) Reubicar();
            SP.Tutorial.Modos.ModoBandera.Iniciar(this);
        }

        // Los avisos de las banderas se sintetizan la primera vez que suenan: en plena partida eran cientos de KB.
        static void PrepararSonidos()
        {
            if (!Application.isPlaying) return;
            foreach (var s in new[] { SP.Sonido.SonidoTotal.BanderaRobada, SP.Sonido.SonidoTotal.BanderaTomada, SP.Sonido.SonidoTotal.BanderaCaida,
                SP.Sonido.SonidoTotal.BanderaDevuelta, SP.Sonido.SonidoTotal.BanderaCapturada, SP.Sonido.SonidoTotal.BanderaCapturaEnemiga,
                SP.Sonido.SonidoTotal.PuntoDeControl, SP.Sonido.SonidoTotal.Victoria, SP.Sonido.SonidoTotal.Derrota })
                SP.Sonido.SintesisTotal.Clip(s);
        }

        // Tropa inicial pareja, mando, tienda (la de Dominio) y marcador propio.
        public void Desplegar()
        {
            bool copia = SP.Red.CampanaEnRed.SoyInvitado;   // al invitado la tropa le llega hecha
            if (!copia) foreach (var s in Vivos(TeamId.Player))
                if (s.GetComponent<EnemigoDeCampo>() == null) s.Health.EscalarMaximo(TiendaDeUnidades.VidaDe(s.Clase, 1f), 1f);
            foreach (var bando in new[] { TeamId.Player, TeamId.Enemy })
                for (int i = copia ? int.MaxValue : Vivos(bando).Count; i < ReglasDeBandera.TropaPorBando; i++) Tienda.Regalar(bando, TipoDeCompra.Fusilero);
            mandoPropio = GetComponent<MandoDeDominio>();
            if (mandoPropio == null) mandoPropio = gameObject.AddComponent<MandoDeDominio>();
            mandoPropio.Rotulos = Rotulos;
            mandoPropio.Configurar(TeamId.Player, puntos, Tienda);
            mandoPropio.enabled = !Automatico;
            hudDeTienda = GetComponent<DominioHud>();
            if (hudDeTienda == null) hudDeTienda = gameObject.AddComponent<DominioHud>();
            hudDeTienda.Rotulos = Rotulos;
            hudDeTienda.DuenoEnMinimapa = i => i == ReglasDeDominio.BanderaA ? TeamId.Player : i == ReglasDeDominio.BanderaE ? TeamId.Enemy : (TeamId?)null;
            hudDeTienda.Configurar(TeamId.Player, Tablero, Economia, puntos, Tienda, mandoPropio);
            var barra = hudDeTienda.BarraDelMarcador;
            if (barra != null) barra.gameObject.SetActive(false);   // el marcador es el de banderas
            var hud = GetComponent<HudDeBandera>();
            if (hud == null) hud = gameObject.AddComponent<HudDeBandera>();
            hud.Configurar(this);
            if (Application.isPlaying)
                hudDeTienda.Avisar("B EN EL MAPA: LAS BANDERAS · [Ñ] COMPRAR · F5-F8 / F11: ORDENES");
        }

        // Idempotente: reglas de la bandera sobre la economia y la tienda de Dominio.
        public void PrepararBandera()
        {
            if (Partida != null) return;
            Activo = this;
            idDeProgreso = AjustesDeBandera.IdDeProgreso;
            Configurar(int.MaxValue / 4, 1e9f);   // el marcador de puestos nunca termina la partida
            Preparar();
            Projectile.BandosIguales = true;       // sin las ventajas de la campana para tu bando; se apaga al salir
            Tablero.FijarDueno(ReglasDeDominio.BanderaA, TeamId.Player);
            Tablero.FijarDueno(ReglasDeDominio.BanderaB, TeamId.Player);
            Tablero.FijarDueno(ReglasDeDominio.BanderaD, TeamId.Enemy);
            Tablero.FijarDueno(ReglasDeDominio.BanderaE, TeamId.Enemy);
            Partida = new PartidaDeBandera(baseAliada.position, baseEnemiga.position,
                capturasPedidas > 0 ? capturasPedidas : AjustesDeBandera.CapturasPorRonda,
                rondasPedidas > 0 ? rondasPedidas : AjustesDeBandera.RondasParaGanar,
                segundosPedidos > 0f ? segundosPedidos : AjustesDeBandera.MinutosPorRonda * 60f);
            Partida.VentajaEnEmpate = UnityEngine.Random.value < 0.5f ? TeamId.Player : TeamId.Enemy;   // con semilla, se repite
            Partida.Tomada += AlTomar;
            Partida.Soltada += AlSoltar;
            Partida.Devuelta += AlDevolver;
            Partida.Capturada += AlAnotar;
            Partida.RondaGanada += AlGanarRonda;
            Partida.RondaEmpieza += AlEmpezarRonda;
            subCaida?.Dispose();
            subCaida = EventBus.Instance.Subscribe<EntityDiedEvent>(AlCaer);
            Caidas.MurioDeVerdad += Reemplazar;
            reforzados.Clear();
            Caidos[0] = Caidos[1] = 0;
            Robos[0] = Robos[1] = 0;
            SegundosJugados = MayorSequia = ultimaNovedad = 0f;
            novedades = 0;
            for (int i = 0; i < 2; i++) { ordenes[i].Clear(); indiceDeCompra[i] = 0; }
            ActualizarPuntos();
        }

        protected override void DefinirFases()
        {
            PrepararBandera();
            faseDeBandera = AgregarFase("bandera", "LLEVATE SU BANDERA", ObjetivoDelJugador, dt =>
            {
                TickBandera(dt);
                if (Partida.Fase != FaseDeBandera.Terminada) return false;
                if (Partida.Ganador == TeamId.Player) return true;
                Perder($"GANA EL ENEMIGO {Partida.Rondas(TeamId.Enemy)} A {Partida.Rondas(TeamId.Player)}", CausaDeDerrota.PuntosDelRival);
                return false;
            });
        }

        public void TickBandera(float dt)
        {
            PrepararBandera();
            if (dt <= 0f || Partida.Fase == FaseDeBandera.Terminada) return;
            Juntar();
            MarcarTapadas();
            Partida.Tick(dt, gente);
            Medir(dt);
            ActualizarPuntos();
            if (Partida.Fase != FaseDeBandera.Terminada)
            {
                TickPartida(dt);   // economia, entregas, torretas, restos y cuerpos
                if (Partida.Fase != FaseDeBandera.Intermedio)
                {
                    if ((relojDeOrdenes -= dt) <= 0f) { relojDeOrdenes = SegundosEntreOrdenes; Mandar(TeamId.Enemy); Mandar(TeamId.Player); }
                    if ((relojDeCompras -= dt) <= 0f)
                    {
                        relojDeCompras = SegundosEntreCompras;
                        Comprar(TeamId.Enemy);
                        if (Automatico) Comprar(TeamId.Player);
                    }
                }
            }
            FrenarPortadores();
            MostrarBanderas();
            ActualizarTexto();
            if (Automatico && Application.isPlaying && (Application.isBatchMode || pilotoEnVivo)) SoltarElManejado();
        }

        // ---------------------------------------------------------------- en red
        public override void Escribir(System.IO.BinaryWriter w)
        {
            base.Escribir(w);
            Partida.Escribir(w, id => SP.Red.CoopDeCampana.NumeroDe(ActorRegistry.FindById(id)));
        }

        public override void Leer(System.IO.BinaryReader r)
        {
            base.Leer(r);
            Partida.Leer(r, n => { var s = SP.Red.CoopDeCampana.SoldadoDe(n); return s != null ? s.Id : 0; });
            porId.Clear();
            foreach (var s in ActorRegistry.All) if (s != null) porId[s.Id] = s;
            ActualizarPuntos();
            FrenarPortadores();
            MostrarBanderas();
            ActualizarTexto();
        }

        void Medir(float dt)
        {
            SegundosJugados += dt;
            int n = Robos[0] + Robos[1] + Partida.Devoluciones(TeamId.Player) + Partida.Devoluciones(TeamId.Enemy)
                  + Partida.CapturasTotales(TeamId.Player) + Partida.CapturasTotales(TeamId.Enemy);
            if (n != novedades || Partida.Fase == FaseDeBandera.Intermedio) { novedades = n; ultimaNovedad = SegundosJugados; }
            MayorSequia = Mathf.Max(MayorSequia, SegundosJugados - ultimaNovedad);
        }

        // ---------------------------------------------------------------- gente
        // sub06: una lista por bando que se vuelve a llenar (no guardar la referencia entre llamadas del mismo bando).
        static readonly List<Soldier>[] vivos = { new List<Soldier>(64), new List<Soldier>(64), new List<Soldier>(8) };

        static List<Soldier> Vivos(TeamId bando)
        {
            var lista = vivos[(int)bando];
            lista.Clear();
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (s != null && s.Team == bando && s.Role != RoleType.Civilian && s.Health != null && s.Health.IsAlive) lista.Add(s);
            }
            return lista;
        }

        static bool APie(Soldier s) => s.gameObject.activeInHierarchy && (s.Brain == null || !s.Brain.MontadoEnVehiculo);

        void Juntar()
        {
            gente.Clear(); porId.Clear();
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (s == null || s.Role == RoleType.Civilian || s.Health == null) continue;
                porId[s.Id] = s;
                if (s.Health.IsAlive && reforzados.Add(s.Id))
                {
                    if (s.Brain != null) s.Brain.ConfigurarAlcances(VisionDeSoldado, AtaqueDeSoldado);
                    if (s.Team == TeamId.Enemy) s.Health.EscalarMaximo(TiendaDeUnidades.VidaDe(s.Clase, aguanteDelRival), aguanteDelRival);
                }
                gente.Add(new Participante { Id = s.Id, Bando = s.Team, Posicion = s.transform.position - Vector3.up * SoldierMotor.PivoteSobrePiso, Apto = s.Health.IsAlive && APie(s) });
            }
        }

        public Soldier Portador(TeamId estandarte)
        {
            var e = Partida?.De(estandarte);
            return e != null && e.Estado == EstadoDeEstandarte.Llevado && porId.TryGetValue(e.PortadorId, out var s) ? s : null;
        }

        void ActualizarPuntos()
        {
            var a = Partida.De(TeamId.Player);
            var e = Partida.De(TeamId.Enemy);
            puntos[ReglasDeDominio.BanderaA] = a.Posicion;
            puntos[ReglasDeDominio.BanderaE] = e.Posicion;
            var medio = (a.Casa + e.Casa) * 0.5f;
            var eje = (e.Casa - a.Casa).normalized;
            var lado = Vector3.Cross(Vector3.up, eje);
            puntos[ReglasDeDominio.BanderaB] = medio - lado * carril;
            puntos[ReglasDeDominio.BanderaC] = medio;
            puntos[ReglasDeDominio.BanderaD] = medio + lado * carril;
        }

        // ---------------------------------------------------------------- IA
        void Mandar(TeamId bando)
        {
            tropa.Clear();
            var mios = Vivos(bando);
            foreach (var s in mios)
            {
                if (!APie(s) || TorretaFija.De(s) != null || (!Automatico && OrderService.LoManejaElJugador(s))) continue;
                if (bando == TeamId.Player && !Automatico && mandoPropio != null && mandoPropio.TieneOrden(s.Id)) continue;   // manda el jugador
                tropa.Add(new UnidadDeRol { Id = s.Id, Posicion = s.transform.position });
            }
            var mias = ordenes[(int)bando];
            RolesDeBandera.Asignar(bando, Partida, tropa, carril, mias);
            foreach (var s in mios)
            {
                if (!mias.TryGetValue(s.Id, out var o)) continue;
                RolesVistos[(int)o.Rol]++;
                if (!HayQueReordenar(s, o)) continue;
                if (Enviar(s, o.Destino)) Ordenes++;
            }
            MandarVehiculos(bando);
        }

        // Reordenar borra el blanco: solo si cambio el destino o si dejo de caminar. El portador no se detiene a pelear.
        bool HayQueReordenar(Soldier s, OrdenDeRol o)
        {
            var previo = DestinoDe(s);
            float cambio = previo.HasValue ? (previo.Value - o.Destino).sqrMagnitude : float.MaxValue;
            var c = s.Brain;
            bool caminando = c != null && c.CurrentOrderDestination.HasValue;
            if (o.Rol == RolDeBandera.Portador) return cambio > 1f || !caminando;
            // A pasos de una bandera que nadie lleva: primero agarrarla. Si no, quedaban a 5 m tirando hasta caer.
            if ((o.Rol == RolDeBandera.Atacante || o.Rol == RolDeBandera.Recuperador) && PuedeTocarYa(s)) return cambio > 1f || !caminando;
            if (c != null && c.CurrentTarget != null) return cambio > 400f;
            if (cambio > 16f) return true;
            var d = s.transform.position - o.Destino; d.y = 0f;
            return !caminando && d.sqrMagnitude > 36f;
        }

        // Un vehiculo estacionado arriba tapaba la bandera: ni robarla ni devolverla (partidas trabadas de hasta 7 minutos).
        const float DistanciaQueTapa = 5f, ApoyoDeVehiculo = 16f;

        void MarcarTapadas()
        {
            for (int i = 0; i < 2; i++)
            {
                var e = Partida.De((TeamId)i);
                e.Tapado = false;
                if (e.Estado == EstadoDeEstandarte.Llevado) continue;
                for (int k = 0; k < Vehicle.Todos.Count && !e.Tapado; k++)
                    e.Tapado = Vehicle.Todos[k] != null && PartidaDeBandera.Toca(Vehicle.Todos[k].transform.position, e.Posicion, DistanciaQueTapa);
            }
        }

        // Donde apoya un vehiculo: al ladron lo persigue; a una bandera quieta la cubre desde el lado propio, sin pisarla.
        public static Vector3 PuntoDeVehiculo(PartidaDeBandera p, TeamId bando)
        {
            var propia = p.De(bando);
            var ajena = p.De(ReglasDeBandera.Rival(bando));
            if (propia.Estado == EstadoDeEstandarte.Llevado) return propia.Posicion;
            var bandera = propia.Estado == EstadoDeEstandarte.Tirado ? propia.Posicion : ajena.Casa;
            var haciaCasa = propia.Casa - ajena.Casa; haciaCasa.y = 0f;
            return bandera + haciaCasa.normalized * ApoyoDeVehiculo;
        }

        public const float DistanciaDeManotazo = 12f;

        // La bandera de este objetivo esta quieta y a la vuelta: la ajena para robarla, la propia tirada para devolverla.
        bool PuedeTocarYa(Soldier s)
        {
            var rival = Partida.De(ReglasDeBandera.Rival(s.Team));
            var propia = Partida.De(s.Team);
            var p = s.transform.position;
            return (rival.Estado != EstadoDeEstandarte.Llevado && PartidaDeBandera.Toca(p, rival.Posicion, DistanciaDeManotazo))
                || (propia.Estado == EstadoDeEstandarte.Tirado && PartidaDeBandera.Toca(p, propia.Posicion, DistanciaDeManotazo));
        }

        // Los vehiculos no llevan bandera: apoyan persiguiendo al ladron o atacando la base ajena.
        void MandarVehiculos(TeamId bando)
        {
            var punto = PuntoDeVehiculo(Partida, bando);
            for (int i = 0; i < Vehicle.Todos.Count; i++)
            {
                var v = Vehicle.Todos[i];
                if (v == null || v.Bando != bando || v.IsDestroyed || v.Driver == null) continue;
                if (bando == TeamId.Player && !Automatico && mandoPropio != null && DestinoDe(v) != null) continue;
                var previo = DestinoDe(v);
                if (previo.HasValue && (previo.Value - punto).sqrMagnitude < 100f) continue;
                Enviar(v, punto);
            }
        }

        // Se pregunta cada dos segundos: la pregunta de cada bando se arma una vez.
        readonly Func<TipoDeCompra, ResultadoDeCompra>[] validar = new Func<TipoDeCompra, ResultadoDeCompra>[2];
        Func<TipoDeCompra, ResultadoDeCompra> ValidarDe(TeamId bando)
        {
            if (validar[(int)bando] == null) { var propio = bando; validar[(int)bando] = t => Tienda.Validar(propio, t); }
            return validar[(int)bando];
        }

        void Comprar(TeamId bando)
        {
            int lado = (int)bando;
            if (!EstrategiaDeDominio.SiguienteCompra(ref indiceDeCompra[lado], ValidarDe(bando), out var tipo)) return;
            Vector3? destino = null;
            if (tipo == TipoDeCompra.ApoyoMortero) destino = Partida.De(ReglasDeBandera.Rival(bando)).Casa;
            if (Tienda.Comprar(bando, tipo, destino) != ResultadoDeCompra.Ok) return;
            indiceDeCompra[lado]++;
            Compras++;
            Anotar(bando, tipo);
        }

        // ---------------------------------------------------------------- reaparicion
        void AlCaer(EntityDiedEvent e)
        {
            var s = ActorRegistry.FindById(e.ActorId);
            if (s == null || s.Role == RoleType.Civilian || Partida == null) return;
            Caidos[(int)s.Team]++;
            int quien = s.Health.LastAttackerId;
            var autor = quien >= 0 ? ActorRegistry.FindById(quien) : null;
            if (autor != null && autor.Team != s.Team) Partida.RegistrarBaja(autor.Team);
        }

        // Nadie lo levanto a tiempo (CaidasDeTropa): murio de verdad y llega otro igual desde la base.
        void Reemplazar(Soldier s)
        {
            if (s.Role == RoleType.Civilian) return;
            var tipo = TipoDeCompra.Fusilero;
            foreach (var u in Tienda.Unidades)
                if (u.Soldado == s && u.Item.Categoria == CategoriaDeCompra.Soldado) { tipo = u.Tipo; break; }
            Volver(s.Team, tipo);
        }

        void Volver(TeamId bando, TipoDeCompra tipo)
        {
            if (Vivos(bando).Count >= CatalogoDeUnidades.TopeDeSoldadosCon(2)) return;
            var u = Tienda.Regalar(bando, tipo);
            if (u == null) return;
            Reapariciones++;
            if (!Application.isPlaying || Automatico || bando != TeamId.Player) return;
            var drv = PlayerInputDriver.Activo;
            if (drv != null && drv.Brain != null && (drv.Brain.Current == null || !drv.Brain.Current.Health.IsAlive)) drv.TryPossess(u.Soldado);
        }

        void FrenarPortadores()
        {
            foreach (var par in porId)
            {
                var s = par.Value;
                if (s == null || s.Motor == null) continue;
                bool lleva = Partida.Llevado(par.Key) != null;
                if (lleva) s.Motor.FactorDeBuff = ReglasDeBandera.FactorDePortador;
                else if (Mathf.Approximately(s.Motor.FactorDeBuff, ReglasDeBandera.FactorDePortador)) s.Motor.FactorDeBuff = 1f;
            }
        }

        // ---------------------------------------------------------------- avisos y vista
        public static string Nombre(TeamId estandarte) => estandarte == TeamId.Player ? "TU BANDERA" : "LA BANDERA ENEMIGA";

        // Las lineas del registro se repiten toda la partida: se arman una sola vez.
        static readonly Dictionary<(TeamId, TipoDeCompra), string> lineasDeCompra = new Dictionary<(TeamId, TipoDeCompra), string>();
        static readonly Dictionary<string, string> lineasDeAviso = new Dictionary<string, string>();
        static void Anotar(TeamId bando, TipoDeCompra tipo)
        {
            if (!lineasDeCompra.TryGetValue((bando, tipo), out var l)) lineasDeCompra[(bando, tipo)] = l = $"[Bandera] {bando} compra {tipo}";
            GameLog.Line(l);
        }
        static void Anotar(string texto)
        {
            if (!lineasDeAviso.TryGetValue(texto, out var l)) lineasDeAviso[texto] = l = "[Bandera] " + texto;
            GameLog.Line(l);
        }

        void Avisar(string texto, TeamId bueno)
        {
            Anotar(texto);
            if (!Application.isPlaying) return;
            Cartel(texto, 3f, bueno, AvisoUnico.PrioridadCritica);
        }

        void AlTomar(TeamId e, int id)
        {
            Robos[(int)ReglasDeBandera.Rival(e)]++;
            Economia.Subsidiar(ReglasDeBandera.Rival(e), ReglasDeBandera.PremioTomar);
            Avisar(e == TeamId.Player ? "TE ROBARON LA BANDERA" : "TENEMOS SU BANDERA: A LA BASE", ReglasDeBandera.Rival(e));
            SP.Mensajeria.Suena.Bandera.Tomada(e == TeamId.Player);
        }

        void AlSoltar(TeamId e, Vector3 donde) { Avisar(Nombre(e) + " CAYO AL PISO", e); SP.Mensajeria.Suena.Bandera.Caida(); }

        void AlDevolver(TeamId e, int id)
        {
            if (id != 0) Economia.Subsidiar(e, ReglasDeBandera.PremioDevolver);
            Avisar(Nombre(e) + " VOLVIO A LA BASE", e);
            SP.Mensajeria.Suena.Bandera.Devuelta();
        }

        void AlAnotar(TeamId quien, int id)
        {
            Economia.Subsidiar(quien, ReglasDeBandera.PremioCapturar);
            Avisar((quien == TeamId.Player ? "CAPTURA PROPIA " : "CAPTURA ENEMIGA ") + Partida.Capturas(TeamId.Player) + " - " + Partida.Capturas(TeamId.Enemy),
                quien);
            SP.Mensajeria.Suena.Bandera.Capturada(quien == TeamId.Player);
        }

        void AlGanarRonda(TeamId ganador, MotivoDeRonda motivo)
        {
            Economia.Subsidiar(ganador, ReglasDeBandera.PremioRonda);
            Avisar($"RONDA {Partida.Ronda} {(ganador == TeamId.Player ? "GANADA" : "PERDIDA")}: {Partida.Rondas(TeamId.Player)} - {Partida.Rondas(TeamId.Enemy)}",
                ganador);
            SP.Mensajeria.Suena.Bandera.RondaGanada(ganador == TeamId.Player);
            if (Partida.Fase == FaseDeBandera.Terminada)
            {
                MostrarBanderas();
                // Fase 3: fin de partida (metricas y record). Puntaje: 100 por ronda ganada + 25 por captura.
                if (Application.isPlaying)
                    SP.Mision.EstadisticasDeMision.TerminarPartida(Partida.Ganador == TeamId.Player, Partida.Rondas(TeamId.Player) * 100 + Partida.CapturasTotales(TeamId.Player) * 25, motivo.ToString());
            }
        }

        // Ronda nueva: todos vivos, cada uno en su base.
        void AlEmpezarRonda()
        {
            Caidas.RetirarTodos();
            Reubicar();
            Avisar("RONDA " + Partida.Ronda, TeamId.Player);
            SP.Mensajeria.Suena.Bandera.Ronda();
        }

        // Cada uno vivo y a pie vuelve a su cuartel.
        void Reubicar()
        {
            foreach (var bando in new[] { TeamId.Player, TeamId.Enemy })
            {
                ordenes[(int)bando].Clear();
                var cuartel = CuartelDe(bando);
                int n = 0;
                foreach (var s in Vivos(bando))
                {
                    if (!APie(s) || TorretaFija.De(s) != null) continue;
                    var p = cuartel.SiguienteEntrega() + new Vector3((n % 3 - 1) * 1.2f, 0f, -(n / 3 % 3) * 1.2f);
                    n++;
                    if (UnityEngine.AI.NavMesh.SamplePosition(p, out var hit, 4f, UnityEngine.AI.NavMesh.AllAreas)) p = hit.position;
                    if (s.Brain != null) s.Brain.CancelOrder();
                    var agente = s.GetComponent<UnityEngine.AI.NavMeshAgent>();
                    if (agente != null && agente.isOnNavMesh) agente.Warp(p);
                    s.transform.position = p + Vector3.up * SoldierMotor.PivoteSobrePiso;
                    s.Health.Initialize(s.Health.ActorId, s.Health.MaxHealth);
                }
            }
            Physics.SyncTransforms();
        }

        // Para medir (-ladosinvertidos): cada bando arranca donde arranca el otro. Separa ventaja de mapa de ventaja de bando.
        void InvertirLados()
        {
            (baseAliada, baseEnemiga) = (baseEnemiga, baseAliada);
            (cuartelAliado, cuartelEnemigo) = (cuartelEnemigo, cuartelAliado);
            cuartelAliado.bando = TeamId.Player;
            cuartelEnemigo.bando = TeamId.Enemy;
        }

        public Vector3 ObjetivoDelJugador()
        {
            if (Partida == null) return transform.position;
            var yo = Yo();
            var mia = Partida.De(TeamId.Player);
            var suya = Partida.De(TeamId.Enemy);
            if (yo != null && suya.PortadorId == yo.Id) return mia.Casa;
            if (mia.Estado != EstadoDeEstandarte.EnBase) return mia.Posicion;
            return suya.Posicion;
        }

        static Soldier Yo()
        {
            var drv = PlayerInputDriver.Activo;
            return drv != null && drv.Brain != null ? drv.Brain.Current : null;
        }

        void ActualizarTexto()
        {
            if (faseDeBandera == null) return;
            var yo = Yo();
            var mia = Partida.De(TeamId.Player);
            var suya = Partida.De(TeamId.Enemy);
            faseDeBandera.texto = yo != null && suya.PortadorId == yo.Id ? (mia.Estado == EstadoDeEstandarte.EnBase ? "LLEVALA A TU BASE" : "RECUPERA LA TUYA PARA ANOTAR")
                : mia.Estado != EstadoDeEstandarte.EnBase ? "RECUPERA TU BANDERA"
                : suya.Estado == EstadoDeEstandarte.Llevado ? "ESCOLTÁ AL PORTADOR" : "LLEVATE SU BANDERA";
        }

        void MostrarBanderas()
        {
            if (!Application.isPlaying || Partida == null) return;
            for (int i = 0; i < 2; i++)
            {
                var e = Partida.De((TeamId)i);
                if (visuales[i] == null) visuales[i] = EstandarteVisual.Crear(transform, e, i == (int)TeamId.Player ? materialAliado : materialEnemigo);
                visuales[i].Mostrar(e, Portador((TeamId)i));
            }
        }

        // Medicion sin jugador: el soldado "manejado" tambien lo lleva la IA.
        static void SoltarElManejado()
        {
            var drv = PlayerInputDriver.Activo;
            if (drv == null || !drv.enabled) return;
            var actual = drv.Brain != null ? drv.Brain.Current : null;
            drv.enabled = false;
            AjustesDeEscuadra.Lider = null;
            if (actual != null && actual.Brain != null) actual.Brain.IsPossessedByPlayer = false;
        }
    }
}
