using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using SP.Actors;
using SP.Campana;
using SP.Combat;
using SP.Core;
using SP.Dominio;
using SP.Efectos;
using SP.Enemigos;
using SP.Mision;
using SP.Player;
using SP.Presentation;
using SP.Red;
using SP.Tropa;
using SP.UI;
using SP.Zombis.Olas;

namespace SP.Horda
{
    // SUPERVIVENCIA POR OLAS con tu escuadra. Hereda de Dominio, como Captura la bandera: mismos soldados, camara, armas, ordenes, cambio de
    // cuerpo, tienda, caidos de 10 s, HUD y pausa. Las reglas del modo son las de PartidaDeHorda; los infectados, EnemigoInfectado.
    public sealed class HordaDirector : DominioDirector
    {
        public const float CercaDelEquipo = 26f, LejosDelEquipo = 42f, SeguridadAlAparecer = 18f;
        public const int IntentosDeAparicion = 12, IdDeProgresoDeHorda = 2000;
        public const int OlasPorPuesto = 4;
        static readonly int[] PuestosQueSeSuman = { ReglasDeDominio.BanderaB, ReglasDeDominio.BanderaD };
        public const string ClaveDeRecord = "sp_horda";
        public static readonly RotulosDePuntos Rotulos = new RotulosDePuntos
        {
            Boton = new[] { "BASE", "OESTE", "CENTRO", "ESTE", "NORTE" },
            Frase = new[] { "LA BASE", "EL LADO OESTE", "EL CENTRO", "EL LADO ESTE", "EL NORTE" },
            Mini = new[] { "B", "O", "C", "E", "N" },
        };

        public static new HordaDirector Activo { get; private set; }

        public PartidaDeHorda Partida { get; private set; }
        public int Creados { get; private set; }
        public int SinLugar { get; private set; }        // intentos de aparicion sin un sitio alcanzable
        public bool RecordNuevo { get; private set; }
        public string Record = ClaveDeRecord;            // las pruebas usan otra
        public IReadOnlyList<Vector3> Puntos => puntos;

        readonly Vector3[] puntos = new Vector3[5];
        readonly List<EnemigoInfectado> horda = new List<EnemigoInfectado>();
        LugaresDeMapa lugares;
        System.Random azar;
        NavMeshPath camino;
        Fase fase;
        IDisposable subCaida;
        AudioSource voz;
        float proximoGemido;
        int semilla = 1;

        protected override string ClaveDeNivel => "HORDA";
        protected override bool ConRelevo => false;
        protected override void PagarBaja(Soldier s)
        {
            var i = s.GetComponent<EnemigoInfectado>();
            if (i != null) Economia.Subsidiar(TeamId.Player, Partida.Marea == Marea.Escasez ? Mathf.Max(1, i.Ficha.Paga / 2) : i.Ficha.Paga); else base.PagarBaja(s);
        }

        public void Configurar(DominioDirector mapa, LugaresDeMapa dondeEsta, int semillaDeLaPartida)
        {
            lugares = dondeEsta; semilla = semillaDeLaPartida;
            cuartelAliado = mapa.cuartelAliado; cuartelEnemigo = mapa.cuartelEnemigo;
            prefabAliado = mapa.prefabAliado; prefabEnemigo = mapa.prefabEnemigo; prefabVehiculo = mapa.prefabVehiculo;
            raizEnemigos = mapa.raizEnemigos; barro = mapa.barro;
            idDeProgreso = IdDeProgresoDeHorda;
            banderas = null;   // aca no se toman puestos
        }

        protected override void OnEnable() { Activo = this; base.OnEnable(); }
        protected override void OnDisable()
        {
            subCaida?.Dispose(); subCaida = null;
            if (Activo == this) Activo = null;
            base.OnDisable();
        }

        protected override void Start()
        {
            Iniciar();
            Desplegar();
        }

        public void PrepararHorda()
        {
            if (Partida != null) return;
            Activo = this;
            Configurar(int.MaxValue / 4, 1e9f);          // el marcador de puestos nunca termina la partida
            Preparar();
            Tablero.FijarDueno(ReglasDeDominio.BanderaA, TeamId.Player);   // un solo puesto: fija el cupo y el ingreso
            azar = new System.Random(semilla);
            camino = new NavMeshPath();
            for (int i = 0; i < puntos.Length; i++) puntos[i] = lugares.En(new[] { Lugar.Cerca, Lugar.Oeste, Lugar.Centro, Lugar.Este, Lugar.Lejos }[i]);
            Partida = new PartidaDeHorda(semilla);
            Partida.Empezo += AlEmpezar;
            Partida.Supero += AlSuperar;
            Partida.Termino += AlTerminar;
            subCaida?.Dispose();
            subCaida = EventBus.Instance.Subscribe<EntityDiedEvent>(AlCaer);
        }

        // Tu escuadra con el aguante de un recluta, y el mando, la tienda y el HUD de Dominio.
        public void Desplegar()
        {
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count && !CampanaEnRed.SoyInvitado; i++)   // al invitado la tropa le llega hecha
            {
                var s = todos[i];
                if (s != null && s.Team == TeamId.Player && s.Role != RoleType.Civilian && s.Health != null && s.Health.IsAlive)
                    s.Health.EscalarMaximo(TiendaDeUnidades.VidaDe(s.Clase, 1f), 1f);
            }
            var mando = Tener<MandoDeDominio>();
            mando.Rotulos = Rotulos;
            mando.Configurar(TeamId.Player, puntos, Tienda);
            var hud = Tener<DominioHud>();
            hud.Rotulos = Rotulos;
            hud.DuenoEnMinimapa = i => i == 0 ? TeamId.Player : (TeamId?)null;
            hud.Configurar(TeamId.Player, Tablero, Economia, puntos, Tienda, mando);
            if (hud.BarraDelMarcador != null) hud.BarraDelMarcador.gameObject.SetActive(false);   // no hay banderas: la ola va en el objetivo
            if (Application.isPlaying)
            {
                hud.Avisar("AGUANTÁ LAS OLAS · [Ñ] RECLUTAR · [BACKSPACE] LLAMAR LA OLA YA");
                voz = gameObject.AddComponent<AudioSource>(); voz.playOnAwake = false; voz.spatialBlend = 0f;
            }
        }

        T Tener<T>() where T : Component { var c = GetComponent<T>(); return c != null ? c : gameObject.AddComponent<T>(); }

        protected override void DefinirFases()
        {
            PrepararHorda();
            fase = AgregarFase("ola", "PREPARATE", () => PuntoDeInteres(), dt =>
            {
                TickHorda(dt);
                if (Partida.Fase == FaseDeHorda.Terminada) Perder(Balance, CausaDeDerrota.ObjetivoFallido);
                return false;   // no se gana: se aguanta
            });
        }

        // El rombo: en la ola, el infectado mas cercano; en la preparacion, la base.
        Vector3 PuntoDeInteres()
        {
            var yo = Equipo();
            EnemigoInfectado mejor = null; float d = float.MaxValue;
            for (int i = 0; i < horda.Count; i++)
            {
                var h = horda[i];
                if (h == null || h.Muerto) continue;
                float m = (h.transform.position - yo).sqrMagnitude;
                if (m < d) { d = m; mejor = h; }
            }
            return mejor != null ? mejor.transform.position : puntos[0];
        }

        // ---------------------------------------------------------------- simulacion
        public void TickHorda(float dt)
        {
            PrepararHorda();
            if (dt <= 0f || Partida.Fase == FaseDeHorda.Terminada) return;
            TickPartida(dt);   // economia, entregas y caidos
            if (Sesion.TengoAutoridad)
            {
                for (int i = horda.Count - 1; i >= 0; i--) if (horda[i] == null || horda[i].Muerto || !horda[i].Soldado.Health.IsAlive) horda.RemoveAt(i);
                var sale = Partida.Tick(dt, horda.Count, Propios(), EnCamino());
                if (sale.HasValue && !Aparecer(sale.Value)) Partida.Devolver(sale.Value);
            }
            ActualizarTexto();
            Gemir(dt);
        }

        static int Propios()
        {
            int n = 0;
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (s != null && s.Team == TeamId.Player && s.Role != RoleType.Civilian && s.Health != null && s.Health.IsAlive) n++;
            }
            return n;
        }

        bool EnCamino()
        {
            var l = Tienda.EnCamino;
            for (int i = 0; i < l.Count; i++) if (l[i].Bando == TeamId.Player) return true;
            return false;
        }

        // Donde esta el equipo: el soldado que manejas o, sin el, cualquiera en pie.
        static Vector3 Equipo()
        {
            var d = PlayerInputDriver.Activo;
            var yo = d != null && d.Brain != null ? d.Brain.Current : null;
            if (yo != null && yo.Health != null && yo.Health.IsAlive) return yo.transform.position;
            var otro = ActorRegistry.FindNearest(yo != null ? yo.transform.position : Vector3.zero, s => s.Team == TeamId.Player && s.Role != RoleType.Civilian && s.Health != null && s.Health.IsAlive);
            return otro != null ? otro.transform.position : Vector3.zero;
        }

        // En cooperativo la horda no va siempre por el anfitrion: cada infectado sale cerca de una de las personas.
        static readonly List<Vector3> personas = new List<Vector3>();
        Vector3 AlguienDelEquipo()
        {
            personas.Clear();
            foreach (var s in ActorRegistry.All)
                if (s != null && s.Team == TeamId.Player && s.Brain != null && s.Brain.IsPossessedByPlayer && s.Health.IsAlive) personas.Add(s.transform.position);
            return personas.Count > 1 ? personas[azar.Next(personas.Count)] : Equipo();
        }

        // Alrededor del equipo, ni encima ni tan lejos que tarde un minuto, y con camino hasta el.
        public bool Sitio(out Vector3 punto)
        {
            var centro = AlguienDelEquipo();
            NavMesh.SamplePosition(centro, out var desde, 6f, NavMesh.AllAreas);
            for (int i = 0; i < IntentosDeAparicion; i++)
            {
                float a = (float)azar.NextDouble() * 360f, r = Mathf.Lerp(CercaDelEquipo, LejosDelEquipo, (float)azar.NextDouble());
                if (!NavMesh.SamplePosition(centro + Quaternion.Euler(0f, a, 0f) * Vector3.forward * r, out var h, 5f, NavMesh.AllAreas)) continue;
                if (KitDeEnemigo.BuscarBlanco(h.position, SeguridadAlAparecer) != null) continue;
                if (!NavMesh.CalculatePath(h.position, desde.position, NavMesh.AllAreas, camino) || camino.status != NavMeshPathStatus.PathComplete) continue;
                punto = h.position;
                return true;
            }
            SinLugar++;
            punto = default;
            return false;
        }

        public bool Aparecer(EspecieDeInfectado especie, Vector3? donde = null)
        {
            Vector3 p;
            if (donde.HasValue) p = donde.Value; else if (!Sitio(out p)) return false;
            var hacia = Equipo() - p; hacia.y = 0f;
            var i = EnemigoInfectado.Nacer(prefabEnemigo, RaizDeUnidades, EnemigoInfectado.Prefijo + "_" + (++Creados), especie,
                CatalogoDeInfectados.VidaEnLaOla(especie, Mathf.Max(1, Partida.Ola), Mathf.Clamp(Propios(), 1, 4), Partida.Marea), p, hacia);
            if (i == null) return false;
            i.Fuerza = PartidaDeHorda.Fuerza(Partida.Ola); i.Prisa = PartidaDeHorda.Prisa(Partida.Ola);
            i.AlGritar = AlGritar; i.AlAgarrar = AlAgarrar;
            horda.Add(i);
            return true;
        }

        // ---------------------------------------------------------------- en red
        const byte PideLaOla = 255;   // no es ninguna compra
        public void LlamarYa() { if (CampanaEnRed.SoyInvitado) ModoEnRed.Pedir(w => w.Write(PideLaOla)); else Partida.LlamarYa(); }

        public override void Escribir(System.IO.BinaryWriter w) { PrepararHorda(); base.Escribir(w); Partida.Escribir(w); }
        public override void Leer(System.IO.BinaryReader r) { PrepararHorda(); base.Leer(r); Partida.Leer(r); ActualizarTexto(); }
        public override void Pedido(int jugador, Soldier suyo, System.IO.BinaryReader r)
        {
            if (r.BaseStream.ReadByte() == PideLaOla) { Partida.LlamarYa(); return; }
            r.BaseStream.Position--;
            base.Pedido(jugador, suyo, r);
        }

        // ---------------------------------------------------------------- avisos
        void ActualizarTexto()
        {
            if (fase == null) return;
            // El texto se rearma solo cuando cambia lo que dice: armarlo en cada cuadro pedia unos 90 B por cuadro.
            bool prepara = Partida.Fase == FaseDeHorda.Preparacion;
            int numero = prepara ? Mathf.CeilToInt(Mathf.Max(0f, Partida.Reloj)) : Partida.Faltan;
            if (fase.texto != null && prepara == textoPrepara && Partida.Ola == textoOla && numero == textoNumero) return;
            textoPrepara = prepara; textoOla = Partida.Ola; textoNumero = numero;
            fase.texto = prepara ? $"OLA {Partida.Ola + 1} EN {numero} S" : $"OLA {Partida.Ola} · QUEDAN {numero}";
        }
        bool textoPrepara; int textoOla = -1, textoNumero = -1;

        void Decir(string texto, float segundos, TeamId color)
        {
            GameLog.Line("[Horda] " + texto);
            if (Application.isPlaying) Cartel(texto, segundos, color, AvisoUnico.PrioridadCritica);
        }

        void AlEmpezar(int ola)
        {
            var nuevo = "";
            foreach (var f in CatalogoDeInfectados.Todas) if (f.DesdeOla == ola && ola > 1) nuevo = " · " + f.Nombre.ToUpperInvariant() + ": " + f.Truco.ToUpperInvariant();
            var marea = Partida.Marea == Marea.Ninguna ? "" : " · " + NombreDe(Partida.Marea);
            Decir("¡OLA " + ola + "!" + marea + nuevo, 4f, TeamId.Enemy);
            Niebla(Partida.Marea == Marea.Niebla);
        }

        void AlSuperar(int ola, int premio)
        {
            bool copia = CampanaEnRed.SoyInvitado;     // creditos y puestos los trae la foto del anfitrion
            if (!copia) Economia.Subsidiar(TeamId.Player, premio);
            Decir($"OLA {ola} SUPERADA · +{premio} CRÉDITOS", 4f, TeamId.Player);
            // Cada tantas olas se suma un puesto: mas cupo e ingreso, para que reclutar siga teniendo sentido.
            int puesto = ola / OlasPorPuesto;
            if (ola % OlasPorPuesto == 0 && puesto < PuestosQueSeSuman.Length + 1)
            {
                if (!copia) Tablero.FijarDueno(PuestosQueSeSuman[puesto - 1], TeamId.Player);
                Decir("PUESTO NUEVO: PODÉS LLEVAR MÁS TROPA", 4f, TeamId.Player);
            }
            RecordNuevo |= RecordDeOlas.Anotar(gameObject.scene.name, ola, Partida.Transcurrido, Record);
        }

        // Lo que se lee al caer: cuantas olas y el record.
        public string Balance => (Partida.Superadas == 0 ? "LA HORDA PASÓ" : Partida.Superadas == 1 ? "AGUANTASTE 1 OLA" : $"AGUANTASTE {Partida.Superadas} OLAS")
            + " · " + (RecordNuevo ? "¡NUEVO RÉCORD!" : RecordDeOlas.Texto(gameObject.scene.name, Record).ToUpperInvariant());

        public static string NombreDe(Marea m) => m == Marea.Escasez ? "ESCASEZ: LAS BAJAS PAGAN LA MITAD" : FormulaDeOlas.Nombre(m);

        // Marea de niebla: se ve a la mitad de distancia hasta la ola siguiente.
        bool hayNiebla;
        void Niebla(bool si)
        {
            if (si == hayNiebla) return;
            hayNiebla = si;
            float k = si ? 0.5f : 2f;
            RenderSettings.fogStartDistance *= k; RenderSettings.fogEndDistance *= k; RenderSettings.fogDensity /= k;
        }

        void AlAgarrar(EnemigoInfectado quien, Soldier presa)
        {
            var d = PlayerInputDriver.Activo;
            bool soyYo = d != null && d.Brain != null && d.Brain.Current == presa;
            Decir(soyYo ? "¡TE AGARRÓ! TU GENTE TIENE QUE PEGARLE" : $"EL {quien.Ficha.Nombre.ToUpperInvariant()} AGARRÓ A {presa.ClassName}: PEGALE", 3f, TeamId.Enemy);
        }

        void AlTerminar() => GameLog.Line($"[Horda] fin en la ola {Partida.Ola}: superadas {Partida.Superadas}, bajas {Partida.Bajas}, {Partida.Transcurrido:0} s");

        void AlGritar(EnemigoInfectado quien)
        {
            Partida.Sumar(EnemigoInfectado.LlamaElCampanero);
            GameLog.Line("[Horda] el campanero llamo a mas");
            Cartel("¡EL CAMPANERO LLAMÓ A MÁS!", 3f, TeamId.Enemy, AvisoUnico.PrioridadCritica);
        }

        void AlCaer(EntityDiedEvent e)
        {
            var s = ActorRegistry.FindById(e.ActorId);
            if (s != null && Partida != null && s.GetComponent<EnemigoInfectado>() != null) Partida.AnotarBaja();
        }

        void Gemir(float dt)
        {
            if (voz == null || horda.Count == 0 || (proximoGemido -= dt) > 0f) return;
            proximoGemido = Mathf.Max(0.5f, 3f - horda.Count * 0.12f);
            var clip = SP.Zombis.SonidosZombi.Clip("gemido");
            if (clip != null) SP.Mensajeria.Suena.UnaVez(voz, clip, 0.4f * SP.Zombis.SonidosZombi.Volumen);
        }

        protected override void Update()
        {
            base.Update();
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb != null && Partida != null && Time.timeScale > 0.05f && kb.backspaceKey.wasPressedThisFrame) LlamarYa();
        }
    }
}
