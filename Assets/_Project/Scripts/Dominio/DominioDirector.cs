using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Efectos;
using SP.Enemigos;
using SP.Mision;
using SP.Niveles;
using SP.Player;
using SP.Presentation;
using SP.Tropa;
using SP.UI;
using SP.Vehicles;

namespace SP.Dominio
{
    // DOMINIO (7.H): director de la partida. Une banderas, Marcador, Economia y Tienda, y es la API que usan el mando,
    // el comandante enemigo, el HUD y el piloto. Como director de nivel expone GuiaDeNivel (una sola fase: ganar).
    public class DominioDirector : DirectorDeNivelBase, SP.Red.IModoEnRed
    {
        public const string ClaveDeMejorPuntaje = "sp_dominio_mejor";
        public const int TropaInicialDelRival = 3;
        public const float RadioDeBarro = 8f;

        public static DominioDirector Activo { get; private set; }
        public static bool TropaAutonoma => Activo != null && Activo.GetType() == typeof(DominioDirector);

        // Las asigna el plano.
        public Bandera[] banderas;
        public Cuartel cuartelAliado, cuartelEnemigo;
        public GameObject prefabAliado, prefabVehiculo;
        public Vector3[] barro;
        public int idDeProgreso = ProgresoDeNiveles.IdDominio;

        public Marcador Tablero { get; private set; }
        public Economia Economia { get; private set; }
        public TiendaDeUnidades Tienda { get; private set; }
        public IReadOnlyList<Bandera> Banderas => banderas;
        public Transform RaizDeUnidades => raizEnemigos != null ? raizEnemigos : transform;

        public event Action<Bandera, TeamId> BanderaCapturada;
        public event Action<Bandera, TeamId> BanderaNeutralizada;
        public event Action<TeamId, MotivoDeFin> PartidaTerminada;

        protected override string ClaveDeNivel => "DOMINIO";
        protected override int IdDeProgreso => idDeProgreso;
        protected override bool UsaCaza => false;
        public override bool UsaRombo => true;   // el HUD es el propio; el rombo con los metros, el de los niveles

        // Un record por mapa. Cruce de Caminos conserva la clave de siempre.
        public static string ClaveDeMejorPuntajeDe(int id) => id == ProgresoDeNiveles.IdDominio ? ClaveDeMejorPuntaje : ClaveDeMejorPuntaje + "_" + id;
        public static int MejorPuntajeDe(int id) => PlayerPrefs.GetInt(ClaveDeMejorPuntajeDe(id), 0);
        public static int MejorPuntaje => MejorPuntajeDe(ProgresoDeNiveles.IdDominio);

        int meta = ReglasDeDominio.MetaNormal;
        float duracion = ReglasDeDominio.DuracionNormal;
        bool configurada;
        readonly Dictionary<Soldier, Vector3> destinos = new Dictionary<Soldier, Vector3>();
        readonly Dictionary<Vehicle, Vector3> destinosDeVehiculo = new Dictionary<Vehicle, Vector3>();
        // 10 s para auxiliar al caido; despues muere de verdad. La misma regla para los dos bandos y para la escuadra inicial.
        public CaidasDeTropa Caidas { get; private set; }
        readonly RescateDeFusilero rescate = new RescateDeFusilero();
        IDisposable subMuerte, subVehiculo;
        Func<Vector3, int, int> refuerzosDelOficial;
        int objetivo = -1;
        bool preparado;
        Fase faseDeJuego;

        public static TeamId Rival(TeamId bando) => ReglasDeDominio.Rival(bando);

        // Ajustes de partida (menu). Antes de que empiece.
        public void Configurar(int metaDePuntos, float segundos)
        {
            configurada = true;
            meta = Mathf.Max(1, metaDePuntos);
            duracion = Mathf.Max(1f, segundos);
            if (preparado) { preparado = false; Preparar(); }
        }

        public Cuartel CuartelDe(TeamId bando) => bando == TeamId.Player ? cuartelAliado : cuartelEnemigo;
        public Bandera BanderaDe(int id) => banderas != null && id >= 0 && id < banderas.Length ? banderas[id] : null;
        public Vector3 PosicionDe(int id) => BanderaDe(id) != null ? BanderaDe(id).Posicion : MapaDeDominio.Bandera(id);

        // ---------------------------------------------------------------- arranque
        protected override void OnEnable()
        {
            Activo = this;
            SP.Red.ModoEnRed.Registrar(this);
            base.OnEnable();
            // Antes de cualquier Start: el arranque comun de escena no tiene que escalar la escuadra con el perfil de la campana.
            Dificultad.SinEscala = true;
            Dificultad.Forzada = AjustesDePartida.Dificultad;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            SP.Red.ModoEnRed.Quitar(this);
            Liberar();
            if (Activo != this) return;
            Activo = null;
            Dificultad.SoltarModoDeDominio();
        }

        protected override void Start()
        {
            var args = Environment.GetCommandLineArgs();
            if (!configurada) { meta = AjustesDePartida.Meta; duracion = AjustesDePartida.Segundos; }
            if (Array.IndexOf(args, "-dominiocorto") >= 0) { meta = ReglasDeDominio.MetaCorta; duracion = ReglasDeDominio.DuracionCorta; }
            Iniciar();
            if (SP.Red.CampanaEnRed.SoyInvitado)   // el invitado no reparte tropa ni manda al rival: muestra lo que le llega
            {
                Conectar(Asegurar<MandoDeDominio>(), null, Asegurar<DominioHud>());
                return;
            }
            for (int i = 0; i < TropaInicialDelRival; i++) Tienda.Regalar(TeamId.Enemy, TipoDeCompra.Fusilero);
            if (barro != null) foreach (var p in barro) InfluenciaDeCampo.Agregar(TipoDeInfluencia.Barro, p, RadioDeBarro, 0f);
            Conectar(Asegurar<MandoDeDominio>(), Asegurar<ComandanteIA>(), Asegurar<DominioHud>());
            Endurecer(Dificultad.Actual);
            int i_ = Array.IndexOf(args, "-bot");
            if (DominioAuto.Pedido(args)) { Asegurar<PilotoDeDominio>(); Asegurar<DominioAuto>(); }
            else if (Array.IndexOf(args, "-pilotodominio") >= 0 || (i_ >= 0 && i_ + 1 < args.Length && (args[i_ + 1] == "dominio" || args[i_ + 1] == "bruma")))
                Asegurar<PilotoDeDominio>();
        }

        T Asegurar<T>() where T : Component
        {
            var c = GetComponent<T>();
            return c != null ? c : gameObject.AddComponent<T>();
        }

        // Mando del jugador, comandante rival y HUD sobre la misma tienda y las mismas banderas.
        public void Conectar(MandoDeDominio mando, ComandanteIA comandante, DominioHud hud)
        {
            Preparar();
            var posiciones = new Vector3[ReglasDeDominio.CantidadDeBanderas];
            for (int i = 0; i < posiciones.Length; i++) posiciones[i] = PosicionDe(i);
            mando.Configurar(TeamId.Player, posiciones, Tienda);
            // Fase 4 (F): solo Captura de puestos (la horda hereda de este director y sigue como estaba).
            mando.Autonomas = GetType() == typeof(DominioDirector);
            mando.EsPropia = i => Tablero.Banderas[i].Dueno == TeamId.Player;
            if (comandante != null) comandante.Configurar(TeamId.Enemy, Tablero, Economia, posiciones, Tienda, Dificultad.Actual);
            hud.Configurar(TeamId.Player, Tablero, Economia, posiciones, Tienda, mando);
        }

        // ---------------------------------------------------------------- desafio
        public DesafioDeDominio Desafio { get; private set; }
        public int Contraofensivas { get; private set; }
        float relojDeContraofensiva;
        readonly int[] avisoDeDominio = new int[2];

        // Lo que hace dificil una partida real: defensores puestos, economia del rival y contraofensivas.
        public void Endurecer(NivelDificultad dificultad)
        {
            Preparar();
            Desafio = DesafioDeDominio.De(dificultad);
            Tablero.SegundosParaDominioTotal = Desafio.SegundosParaDominioTotal;
            Economia.ApoyoEnemigo = Desafio.ApoyoPorCiclo;
            Economia.BonoEnemigoPorDesventaja = Desafio.BonoPorBanderaDeVentaja;
            Economia.BonoJugadorPorDesventaja = Desafio.AyudaPorBanderaDeDesventaja;
            Economia.Subsidiar(TeamId.Enemy, Desafio.CreditosExtra);
            Dificultad.ProteccionDelJugador = Dificultad.SinEscala ? Desafio.ProteccionDelJugador : 1f;
            AjustarAguante();
            relojDeContraofensiva = SegundosHastaLaPrimeraContraofensiva;
            Tablero.HabilitarReagrupamiento(TeamId.Player, true);
            Tablero.HabilitarReagrupamiento(TeamId.Enemy, Desafio.ReagrupaElRival);
            Tablero.FijarDueno(ReglasDeDominio.BanderaE, TeamId.Enemy);
            Tablero.FijarDueno(ReglasDeDominio.BanderaA, TeamId.Player);   // cada bando arranca con la suya
            // Mapa grande: se tarda 40-60 s en llegar al frente. Los dos abren con el mismo extra (quien tiene vehiculo primero
            // se lleva el mapa), la guarnicion del centro camina como cualquiera y hay mas tiempo para cortar un Dominio total.
            bool grande = EsMapaGrande;
            if (grande)
            {
                Economia.Subsidiar(TeamId.Player, Desafio.CreditosExtra);
                Tablero.SegundosParaDominioTotal = Desafio.SegundosParaDominioTotal * FactorDeDominioTotalEnMapaGrande;
            }
            Guarnecer(ReglasDeDominio.BanderaE, Desafio.DefensoresEnBase);
            Guarnecer(ReglasDeDominio.BanderaC, Desafio.DefensoresEnCentro, !grande);
        }

        // La escuadra inicial aguanta lo mismo que un recluta de su bando (antes quedaba con 4 a 5 veces mas vida).
        void AjustarAguante()
        {
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (s == null || s.Role == RoleType.Civilian || s.Health == null || !s.Health.IsAlive || s.GetComponent<EnemigoDeCampo>() != null) continue;
                float k = AguanteDe(s.Team);
                s.Health.EscalarMaximo(TiendaDeUnidades.VidaDe(s.Clase, k), k);
            }
        }

        public float AguanteDe(TeamId bando) => Desafio == null ? 1f : bando == TeamId.Enemy ? Desafio.VidaDelRival : Desafio.VidaDeTuTropa;

        public const float DistanciaDeMapaGrande = 250f, FactorDeDominioTotalEnMapaGrande = 1.6f;
        public bool EsMapaGrande => Vector3.Distance(cuartelAliado.transform.position, cuartelEnemigo.transform.position) > DistanciaDeMapaGrande;

        void Guarnecer(int bandera, int cantidad, bool enElPuesto = true)
        {
            var comandante = GetComponent<ComandanteIA>();
            for (int i = 0; i < cantidad; i++)
            {
                var punto = PosicionDe(bandera) + Quaternion.Euler(0f, 40f + i * 360f / cantidad, 0f) * Vector3.forward * 3f;
                var u = Tienda.Regalar(TeamId.Enemy, i == 0 ? TipoDeCompra.Asalto : TipoDeCompra.Fusilero, punto, enElPuesto ? punto : (Vector3?)null);
                if (u != null && u.Soldado != null && comandante != null) comandante.Guarnecer(u.Soldado.Id, bandera);
            }
        }

        public const float SegundosHastaLaPrimeraContraofensiva = 8f;
        public const int TropaEnemigaEnApuros = 3;

        // El rival que va perdiendo (o casi sin tropa) recibe refuerzos gratis, con aviso. Con el jugador a una bandera de
        // tenerlo todo suma un vehiculo, y al empezar la cuenta de dominio total llegan en el acto.
        void TickContraofensiva(float dt)
        {
            if (Desafio == null || !Desafio.ConContraofensiva) return;
            int propias = Tablero.BanderasDe(TeamId.Player), suyas = Tablero.BanderasDe(TeamId.Enemy);
            bool acorralado = propias >= ReglasDeDominio.CantidadDeBanderas - 1;
            bool apurado = Tienda.Conteo(TeamId.Enemy, TipoDeCompra.Fusilero).Soldados <= TropaEnemigaEnApuros;
            bool empiezaLaCuenta = Tablero.SegundosDeDominio(TeamId.Player) > 0f && avisoDeDominio[(int)TeamId.Player] == 0;
            if (empiezaLaCuenta) relojDeContraofensiva = 0f;
            else if (!apurado && !acorralado && (propias < Desafio.BanderasParaContraofensiva || propias <= suyas)) return;
            relojDeContraofensiva -= dt;
            if (relojDeContraofensiva > 0f) return;
            relojDeContraofensiva = Desafio.SegundosEntreContraofensivas / SP.Adaptativa.Adaptacion.Agresividad;
            int llegan = PedirRefuerzos(cuartelEnemigo.transform.position, SP.Adaptativa.Adaptacion.Escalar(Desafio.TamanoDeContraofensiva + (acorralado ? 2 : 0)));
            if (acorralado && Regalar(TipoDeCompra.VehiculoLigero)) llegan++;
            if (llegan == 0) return;
            Contraofensivas++;
            if (Application.isPlaying) Cartel("CONTRAOFENSIVA ENEMIGA", 3f, TeamId.Enemy, AvisoUnico.PrioridadMedia);
        }

        public const string AvisoDeReagrupamiento = "REAGRUPAMIENTO: LLEGAN REFUERZOS";
        public const string AvisoDeReagrupamientoRival = "REAGRUPAMIENTO ENEMIGO: LE LLEGAN REFUERZOS";
        public int Reagrupamientos { get; private set; }
        readonly float[] relojDeRefuerzos = new float[2];

        // El bando que se reagrupa recibe fusileros gratis cada tanto, dentro de su cupo. El reloj corre aunque salga y vuelva
        // a entrar: entrar y salir no adelanta la tanda.
        void TickReagrupamiento(float dt)
        {
            for (int i = 0; i < 2; i++)
            {
                var bando = (TeamId)i;
                relojDeRefuerzos[i] = Mathf.Max(0f, relojDeRefuerzos[i] - dt);
                if (!Tablero.Reagrupando(bando) || relojDeRefuerzos[i] > 0f) continue;
                relojDeRefuerzos[i] = ReglasDeDominio.SegundosEntreRefuerzosAlReagrupar;
                int llegan = PedirTanda(bando, CuartelDe(bando).transform.position, ReglasDeDominio.RefuerzosAlReagrupar);
                if (llegan == 0) continue;
                Reagrupamientos++;
                GameLog.Line($"[Dominio] {bando} se reagrupa: llegan {llegan} fusileros");
                if (Application.isPlaying)
                    Cartel(bando == TeamId.Player ? AvisoDeReagrupamiento : AvisoDeReagrupamientoRival, 3.5f, bando, AvisoUnico.PrioridadAlta);
            }
        }

        // Un vehiculo de regalo para el rival, dentro de los topes.
        bool Regalar(TipoDeCompra tipo)
        {
            var c = Tienda.Conteo(TeamId.Enemy, tipo);
            var item = CatalogoDeUnidades.Item(tipo);
            int banderasSuyas = Tablero.BanderasDe(TeamId.Enemy);
            if (c.Vehiculos >= CatalogoDeUnidades.TopeDeVehiculosCon(banderasSuyas) + c.TopeExtraDeVehiculos
                || c.Soldados + item.CupoDeSoldados > CatalogoDeUnidades.TopeDeSoldadosCon(banderasSuyas) + c.TopeExtraDeSoldados) return false;
            return Tienda.Regalar(TeamId.Enemy, tipo, PosicionDe(ReglasDeDominio.BanderaC)) != null;
        }

        // Aviso al empezar la cuenta, a mitad, a los 10 s y al cortarla.
        void TickAvisoDeDominio()
        {
            for (int i = 0; i < 2; i++)
            {
                var bando = (TeamId)i;
                float llevan = Tablero.SegundosDeDominio(bando), faltan = Tablero.SegundosParaDominioTotal - llevan;
                int etapa = llevan <= 0f ? 0 : faltan <= 10f ? 3 : faltan <= Tablero.SegundosParaDominioTotal * 0.5f ? 2 : 1;
                if (etapa == avisoDeDominio[i]) continue;
                int antes = avisoDeDominio[i];
                avisoDeDominio[i] = etapa;
                if (!Application.isPlaying || (etapa == 0 && antes == 0)) continue;
                string texto = etapa == 0 ? "DOMINIO TOTAL CORTADO"
                    : (bando == TeamId.Player ? "TENÉS LAS 5: AGUANTALAS " : "EL ENEMIGO TIENE LAS 5: SACALE UNA EN ") + Mathf.CeilToInt(faltan) + " S";
                Cartel(texto, 3.5f, bando, AvisoUnico.PrioridadCritica);
                GameLog.Line("[Dominio] " + texto);
            }
        }

        // Idempotente: arma reglas, tienda y suscripciones.
        static void PonerCarteles(Soldier s) { UnitLabelView.Registrar(s.transform); RevivePromptView.Registrar(s); }

        const int PrecalentadosPorBando = 20;   // la tropa inicial, las compras y los relevos salen de aca: nada se instancia en plena pelea

        public void Preparar()
        {
            if (preparado) return;
            preparado = true;
            Liberar();
            Activo = this;
            // Reserva de soldados: solo jugando y sin red (en red cada lado arma sus copias).
            if (Application.isPlaying && !SP.Red.Sesion.EnRed)
            {
                ReservaDeSoldados.Activar(this);
                SP.Tropa.Tipos.EquipoDeTropa.Precalentar();
                ReservaDeVehiculos.Activar(this);
                foreach (var cuartel in new[] { cuartelAliado, cuartelEnemigo })
                    if (cuartel != null)
                    {
                        ReservaDeVehiculos.Precalentar(prefabVehiculo, false, 3, cuartel.transform.position);
                        ReservaDeVehiculos.Precalentar(prefabVehiculo, true, 3, cuartel.transform.position);
                    }
                if (cuartelAliado != null) ReservaDeSoldados.Precalentar(prefabAliado, PrecalentadosPorBando, cuartelAliado.transform.position, PonerCarteles);
                if (cuartelEnemigo != null) ReservaDeSoldados.Precalentar(prefabEnemigo, PrecalentadosPorBando, cuartelEnemigo.transform.position, PonerCarteles);
            }
            DeclararMapa();
            Tablero = new Marcador(meta, duracion);
            Economia = new Economia(Tablero, Economia.FactorDeIngreso(Dificultad.Actual));
            Tienda = GetComponent<TiendaDeUnidades>();
            if (Tienda == null) Tienda = gameObject.AddComponent<TiendaDeUnidades>();
            Tienda.Enlazar(this);
            if (banderas != null)
                for (int i = 0; i < banderas.Length; i++)
                    if (banderas[i] != null) banderas[i].Enlazar(Tablero.Banderas[banderas[i].id]);
            Tablero.Capturada += AlCapturar;
            Tablero.Neutralizada += AlNeutralizar;
            Tablero.Terminada += AlTerminar;
            subMuerte = EventBus.Instance.Subscribe<EntityDiedEvent>(AlMorir);
            subVehiculo = EventBus.Instance.Subscribe<VehicleDestroyedEvent>(AlDestruirVehiculo);
            refuerzosDelOficial = PedirRefuerzos;
            EnemigoOficial.Refuerzos = refuerzosDelOficial;
            destinos.Clear(); destinosDeVehiculo.Clear();
            Caidas = new CaidasDeTropa(EnUso, RetirarCuerpo);
            Caidas.MurioDeVerdad += AlMorirDeVerdad;
            objetivo = -1;
            Desafio = null;
            Contraofensivas = 0;
            Reagrupamientos = 0;
            relojDeRefuerzos[0] = relojDeRefuerzos[1] = 0f;
            avisoDeDominio[0] = avisoDeDominio[1] = 0;
        }

        void DeclararMapa()
        {
            if (banderas == null || banderas.Length != ReglasDeDominio.CantidadDeBanderas || cuartelAliado == null || cuartelEnemigo == null) return;
            var posiciones = new Vector3[banderas.Length];
            foreach (var b in banderas) { if (b == null) return; posiciones[b.id] = b.Posicion; }
            MapaDeDominio.Usar(posiciones, cuartelAliado.transform.position, cuartelEnemigo.transform.position);
        }

        public void Liberar()
        {
            MapaDeDominio.Restaurar();
            ReservaDeSoldados.Desactivar(this);
            ReservaDeVehiculos.Desactivar(this);
            subMuerte?.Dispose(); subVehiculo?.Dispose();
            subMuerte = subVehiculo = null;
            if (refuerzosDelOficial != null && EnemigoOficial.Refuerzos == refuerzosDelOficial) EnemigoOficial.Refuerzos = null;
        }

        protected override void DefinirFases()
        {
            Preparar();
            faseDeJuego = AgregarFase("dominio", "TOMÁ LAS BANDERAS",
                () => PosicionDe(BanderaObjetivo(TeamId.Player)),
                dt =>
                {
                    TickPartida(dt);
                    if (Tablero.Fase != FaseDePartida.Terminada) return false;
                    if (Tablero.Ganador == TeamId.Player) return true;
                    Perder($"GANA EL ENEMIGO {Tablero.Puntos(TeamId.Enemy)} A {Tablero.Puntos(TeamId.Player)}", CausaDeDerrota.PuntosDelRival);
                    return false;
                });
        }

        // ---------------------------------------------------------------- en red (ver SP.Red.IModoEnRed)
        public bool ConSoldado => true;
        public GameObject Molde(TeamId bando, bool vehiculo) => vehiculo ? prefabVehiculo : bando == TeamId.Player ? prefabAliado : prefabEnemigo;
        public float Cada => 0.2f;
        const byte AvisoDeApoyo = 1, AvisoDeCartel = 2, AvisoDeImpacto = 3;

        public virtual void Escribir(System.IO.BinaryWriter w) { Preparar(); Tablero.Escribir(w); Economia.Escribir(w); Tienda.Escribir(w); }

        public virtual void Leer(System.IO.BinaryReader r)
        {
            Preparar();
            Tablero.Leer(r); Economia.Leer(r); Tienda.Leer(r);
            if (banderas != null) foreach (var b in banderas) if (b != null) b.Mostrar();
            ActualizarGuia();
        }

        // Lo unico que un invitado pide de este modo es comprar: las ordenes a la tropa van por la capa comun.
        public virtual void Pedido(int jugador, Soldier suyo, System.IO.BinaryReader r)
        {
            var tipo = (TipoDeCompra)r.ReadByte(); int bandera = r.ReadSByte();
            var mando = GetComponent<MandoDeDominio>();
            if (mando != null && Enum.IsDefined(typeof(TipoDeCompra), tipo) && bandera < ReglasDeDominio.CantidadDeBanderas) mando.ComprarYEnviar(tipo, bandera, suyo);
        }

        public static void PedirCompra(TipoDeCompra tipo, int bandera) => SP.Red.ModoEnRed.Pedir(w => { w.Write((byte)tipo); w.Write((sbyte)bandera); });

        public void Aviso(System.IO.BinaryReader r)
        {
            switch (r.ReadByte())
            {
                case AvisoDeApoyo: TiendaDeUnidades.MostrarApoyo((TipoDeCompra)r.ReadByte(), LeerPunto(r)); break;
                case AvisoDeImpacto: CB24_Mortero.Impactar(LeerPunto(r)); break;
                case AvisoDeCartel: AvisoUnico.Mostrar(SP.Red.TextoDeRed.Leer(r), r.ReadSingle(), Bandera.ColorDe((TeamId)r.ReadByte()), r.ReadInt32()); break;
            }
        }
        static Vector3 LeerPunto(System.IO.BinaryReader r) => new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());

        // tipo null: el mortero ya cae.
        public void AvisarApoyo(TipoDeCompra? tipo, Vector3 punto) => SP.Red.ModoEnRed.Avisar(w =>
        {
            if (tipo.HasValue) { w.Write(AvisoDeApoyo); w.Write((byte)tipo.Value); } else w.Write(AvisoDeImpacto);
            w.Write(punto.x); w.Write(punto.y); w.Write(punto.z);
        });

        protected static void Cartel(string texto, float segundos, TeamId deQuien, int prioridad)
        {
            AvisoUnico.Mostrar(texto, segundos, Bandera.ColorDe(deQuien), prioridad);
            SP.Red.ModoEnRed.Avisar(w => { w.Write(AvisoDeCartel); w.Write(texto); w.Write(segundos); w.Write((byte)deQuien); w.Write(prioridad); });
        }

        // ---------------------------------------------------------------- simulacion
        public void TickPartida(float dt)
        {
            Preparar();
            if (dt <= 0f || Tablero.Fase == FaseDePartida.Terminada) return;
            if (banderas != null)
                foreach (var b in banderas)
                {
                    if (b == null) continue;
                    b.Medir(out int jugador, out int enemigo);
                    Tablero.FijarPresencia(b.id, jugador, enemigo);
                }
            Tablero.Tick(dt);
            Economia.Tick(dt);
            if (Tablero.Fase != FaseDePartida.Terminada) { TickContraofensiva(dt); TickReagrupamiento(dt); TickAvisoDeDominio(); }
            Tienda.Tick(dt);
            if (banderas != null) foreach (var b in banderas) if (b != null) b.Mostrar();
            if (ConRelevo) TickRescate(dt);
            Caidas.Tick(dt);
            ActualizarGuia();
        }

        // Sin tropa llega un fusilero gratis. En la supervivencia no: ahi quedarse sin nadie es perder.
        protected virtual bool ConRelevo => true;
        protected virtual void PagarBaja(Soldier s) => Economia.PremiarBaja(Rival(s.Team), s.GetComponent<EnemigoDeCampo>() != null ? TipoDeBaja.Especial : TipoDeBaja.Infanteria);

        void TickRescate(float dt)
        {
            int vivos = Tienda.Conteo(TeamId.Player, TipoDeCompra.Fusilero).Soldados;
            if (!rescate.Tick(dt, vivos)) return;
            var u = Tienda.Regalar(TeamId.Player, TipoDeCompra.Fusilero);
            if (u == null) return;
            if (!Application.isPlaying) return;
            AvisoUnico.Mostrar("LLEGA UN FUSILERO DE RELEVO", 3f);
            var drv = PlayerInputDriver.Activo;
            if (drv != null && drv.Brain != null && (drv.Brain.Current == null || !drv.Brain.Current.Health.IsAlive)) drv.TryPossess(u.Soldado);
        }

        static bool EnUso(Soldier s)
        {
            var drv = PlayerInputDriver.Activo;
            return drv != null && drv.enabled && drv.Brain != null && drv.Brain.Current == s;
        }

        void RetirarCuerpo(Soldier s)
        {
            destinos.Remove(s);
            if (Tienda != null) Tienda.Olvidar(s);
            FabricaDeSoldados.Retirar(s);
        }

        // Si murio el que manejabas, pasas al companero vivo mas cercano (sin nadie, espera el relevo de TickRescate).
        void AlMorirDeVerdad(Soldier s)
        {
            GameLog.Line("[Tropa] " + s.name + " murio: nadie lo levanto en " + ReglasDeCaida.SegundosCaido + " s");
            if (!Application.isPlaying || !EnUso(s)) return;
            var otro = ActorRegistry.FindNearest(s.transform.position, x => x != s && x.Team == s.Team && x.Role != RoleType.Civilian
                && x.Health != null && x.Health.IsAlive && x.gameObject.activeInHierarchy && (x.Brain == null || !x.Brain.MontadoEnVehiculo));
            if (otro != null) PlayerInputDriver.Activo.TryPossess(otro);
        }

        // ---------------------------------------------------------------- objetivo (guia y piloto)
        // Bandera que mas le conviene al bando ahora: ajena y cercana; con todas propias, la disputada o la central.
        public int BanderaObjetivo(TeamId bando)
        {
            var desde = MapaDeDominio.Cuartel(bando);
            var drv = PlayerInputDriver.Activo;
            if (bando == TeamId.Player && drv != null && drv.Brain != null && drv.Brain.Current != null) desde = drv.Brain.Current.transform.position;
            if (bando == TeamId.Player && Tablero != null)
            {
                // Primero lo propio que te estan sacando; si no, el objetivo elegido se sostiene unos segundos.
                int atacada = BanderaBajoAtaque(bando, desde);
                if (atacada >= 0) return atacada;
                if (objetivo >= 0 && Tablero.Banderas[objetivo].Dueno != bando && Tablero.Transcurrido < objetivoHasta) return objetivo;
            }
            int mejor = ReglasDeDominio.BanderaC;
            float puntaje = float.MaxValue;
            for (int i = 0; i < ReglasDeDominio.CantidadDeBanderas; i++)
            {
                if (Tablero != null && Tablero.Banderas[i].Dueno == bando && !Tablero.Banderas[i].Disputada) continue;
                float d = Vector3.Distance(desde, PosicionDe(i));
                if (d < puntaje) { puntaje = d; mejor = i; }
            }
            if (bando == TeamId.Player) { objetivo = mejor; objetivoHasta = Tablero != null ? Tablero.Transcurrido + SegundosDeObjetivo : 0f; }
            return mejor;
        }

        public const float SegundosDeObjetivo = 10f;
        float objetivoHasta;

        // Bandera propia con rivales adentro (la mas cercana a "desde"), o -1.
        public int BanderaBajoAtaque(TeamId bando, Vector3 desde)
        {
            int mejor = -1;
            float menor = float.MaxValue;
            for (int i = 0; i < ReglasDeDominio.CantidadDeBanderas; i++)
            {
                var b = Tablero.Banderas[i];
                if (!BajoAtaque(b, bando)) continue;
                float d = Vector3.Distance(desde, PosicionDe(i));
                if (d < menor) { menor = d; mejor = i; }
            }
            return mejor;
        }

        public static bool BajoAtaque(EstadoDeBandera b, TeamId bando) => b.Dueno == bando && b.Presencia(Rival(bando)) > 0;

        void ActualizarGuia()
        {
            if (faseDeJuego == null) return;
            int b = BanderaObjetivo(TeamId.Player);
            int propias = Tablero.BanderasDe(TeamId.Player);
            bool defender = Tablero.Banderas[b].Dueno == TeamId.Player;
            string clave = (defender ? "defender" : "banderas") + propias + "-" + ReglasDeDominio.Letra(b);
            if (faseDeJuego.clave == clave) return;
            faseDeJuego.clave = clave;
            faseDeJuego.texto = (defender ? "DEFENDÉ LA BANDERA " : "TOMÁ LA BANDERA ") + ReglasDeDominio.Letra(b);
        }

        // ---------------------------------------------------------------- ordenes
        public Vector3? DestinoDe(Soldier s) => s != null && destinos.TryGetValue(s, out var p) ? p : (Vector3?)null;
        public Vector3? DestinoDe(Vehicle v) => v != null && destinosDeVehiculo.TryGetValue(v, out var p) ? p : (Vector3?)null;

        // Manda una unidad a un punto. false: esta muerta, va montada o la maneja el jugador.
        public bool Enviar(Soldier s, Vector3 punto)
        {
            if (s == null || s.Health == null || !s.Health.IsAlive || OrderService.LoManejaElJugador(s)) return false;
            if (s.Brain != null && s.Brain.MontadoEnVehiculo) return false;
            var especial = s.GetComponent<EnemigoDeCampo>();
            if (especial != null) especial.DestinoDeMarcha = punto;
            else
            {
                if (s.Brain == null) return false;
                s.Brain.IsPossessedByPlayer = false;
                s.Brain.IssueMoveOrder(punto);
            }
            destinos[s] = punto;
            return true;
        }

        public bool Enviar(Vehicle v, Vector3 punto)
        {
            if (v == null || v.IsDestroyed || v.Driver == null || v.PlayerAboard) return false;
            var cerebro = v.GetComponent<VehicleBrain>();
            if (cerebro == null) return false;
            cerebro.IssueMoveOrder(punto);
            destinosDeVehiculo[v] = punto;
            return true;
        }

        // Tanda que pide el Oficial Inhibidor: fusileros de su cuartel, sin costo y dentro del tope.
        int PedirRefuerzos(Vector3 punto, int cantidad) => PedirTanda(TeamId.Enemy, punto, cantidad);

        int PedirTanda(TeamId bando, Vector3 punto, int cantidad)
        {
            int n = 0;
            for (int i = 0; i < cantidad; i++)
            {
                var c = Tienda.Conteo(bando, TipoDeCompra.Fusilero);
                if (c.Soldados >= CatalogoDeUnidades.TopeDeSoldadosCon(Tablero.BanderasDe(bando)) + c.TopeExtraDeSoldados) break;
                // Los propios sin destino siguen al jugador, como cualquier recluta.
                if (Tienda.Regalar(bando, TipoDeCompra.Fusilero, bando == TeamId.Enemy ? punto : (Vector3?)null) != null) n++;
            }
            return n;
        }

        // ---------------------------------------------------------------- eventos
        void AlMorir(EntityDiedEvent e)
        {
            var s = ActorRegistry.FindById(e.ActorId);
            if (s == null || s.Role == RoleType.Civilian) return;
            if (LaEliminoElRival(s)) PagarBaja(s);
            Caidas.Caer(s);
        }

        // No paga el suicidio del Dron ni el fuego del propio bando.
        static bool LaEliminoElRival(Soldier victima)
        {
            int quien = victima.Health.LastAttackerId;
            if (quien >= 0)
            {
                var a = ActorRegistry.FindById(quien);
                return a == null || a.Team != victima.Team;
            }
            var dron = victima.GetComponent<EnemigoDron>();
            return dron == null || dron.Estado != EnemigoDron.Fase.Estallado;
        }

        void AlDestruirVehiculo(VehicleDestroyedEvent e)
        {
            if (e.Vehicle != null) Economia.PremiarBaja(Rival(e.Vehicle.Bando), TipoDeBaja.Vehiculo);
        }

        void AlCapturar(EstadoDeBandera estado, TeamId bando)
        {
            var b = BanderaDe(estado.Id);   // aviso y sonido de captura: DominioHud
            GameLog.Line($"[Dominio] {bando} toma la bandera {ReglasDeDominio.Letra(estado.Id)}");
            BanderaCapturada?.Invoke(b, bando);
        }

        void AlNeutralizar(EstadoDeBandera estado, TeamId bando)
        {
            GameLog.Line($"[Dominio] {bando} neutraliza la bandera {ReglasDeDominio.Letra(estado.Id)}");
            BanderaNeutralizada?.Invoke(BanderaDe(estado.Id), bando);
        }

        // Fase 3: fin de partida (metricas y record). Puntaje: los puntos del marcador. Lo llaman el director y el HUD (el
        // segundo llamado no hace nada: la partida ya esta terminada).
        public static bool MedirFin(bool gane, int puntos, MotivoDeFin motivo)
        {
            if (!Application.isPlaying) return false;
            SP.Mision.EstadisticasDeMision.TerminarPartida(gane, puntos, motivo.ToString());
            return SP.Metricas.Partida.UltimaFueRecord;
        }

        void AlTerminar(TeamId ganador, MotivoDeFin motivo)
        {
            int puntos = Tablero.Puntos(TeamId.Player);
            bool record = puntos > MejorPuntajeDe(idDeProgreso);
            if (record) { PlayerPrefs.SetInt(ClaveDeMejorPuntajeDe(idDeProgreso), puntos); PlayerPrefs.Save(); }
            record |= MedirFin(ganador == TeamId.Player, puntos, motivo);
            GameLog.Line($"[Dominio] Gana {ganador} por {motivo}: {puntos} a {Tablero.Puntos(TeamId.Enemy)}");
            if (Application.isPlaying)
            {
                AvisoUnico.Mostrar($"{(ganador == TeamId.Player ? "VICTORIA" : "DERROTA")} {puntos} A {Tablero.Puntos(TeamId.Enemy)}{(record ? " - NUEVO MEJOR PUNTAJE" : "")}",
                    6f, Bandera.ColorDe(ganador), AvisoUnico.PrioridadCritica);
            }
            PartidaTerminada?.Invoke(ganador, motivo);
        }
    }
}
