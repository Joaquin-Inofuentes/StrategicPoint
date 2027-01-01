using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Ai;
using SP.Combat;
using SP.Core;
using SP.Efectos;
using SP.Enemigos;
using SP.Operacion;
using SP.Player;
using SP.Presentation;
using SP.UI;

namespace SP.Niveles
{
    // N4 REFINERIA EN LLAMAS (plan 7.G): infiltrar en silencio, colocar cargas en 3 tanques (una fase por tanque; antes del tercero
    // hay que cortar la corriente de los reflectores), detonar y huir
    // en 120 s mientras el fuego se propaga y cierra caminos, y extraer. Las referencias las asigna Plano_Nivel4.
    public sealed class Nivel4_RefineriaEnLlamas : DirectorDeNivelBase
    {
        public const string FaseDeHuida = "huir";
        // Alcance al que un centinela oye un disparo propio, y margen para dar por silenciosa una baja a cuchillo.
        public const float RadioDeRuido = 48f, SegundosDeCuchillada = 0.5f;   // 48: lo que oye un enemigo libre
        // Vigias de la entrada (tramo de sigilo): distraidos, ven menos, para poder llegarles con el cuchillo.
        public const int Vigias = 2;
        public const float VistaDeVigia = 9f, VistaDeCentinela = 16f;
        public const float SegundosParaDarLaVoz = 2f;   // desde que un centinela ve a alguien: margen para callarlo
        public const float SegundosDeHuida = 45f, SegundosDeColocacion = 3.5f, RadioDeCarga = 3.6f, SegundosDeExtraccion = 3f;
        public const float AlcanceDelReflector = 26f, AnguloDelReflector = 32f, RadioDeExplosionDeTanque = 10f;
        static readonly float[] DetonacionDeTanque = { 5f, 8f, 11f };
        static readonly float[] CierreDeCamino = { 14f, 20f, 9f };
        const float SegundosEntreFugas = 6f, SegundosDeSirena = 12f;
        public const float SegundosParaDetectar = 1.5f, SegundosDeLuz = 8f, SegundosDeOscuridad = 4f;
        const float SegundosHastaLaPersecucion = 8f;
        // A01 (punto 9): tramo de los planos (oeste, tras el primer tanque) y del generador (entre el segundo y el tercero).
        public const float SegundosParaCopiarLosPlanos = 4f;
        public static readonly Vector3 PosicionDeLosPlanos = new Vector3(-42f, 0f, 31f);
        public const float SegundosParaCortarLaCorriente = 4f;
        public static readonly Vector3 PosicionDelGenerador = new Vector3(21f, 0f, 30f);

        public Soldier[] patrullas;
        public Transform[] cargas;          // punto de colocacion al pie de cada tanque
        public ObstacleMarker[] tanques;
        public GameObject[] cierres;        // escombros inactivos con NavMeshObstacle
        public ZonaDeObjetivo zonaEntrada, zonaSalida;

        sealed class Reflector
        {
            public Transform lampara;
            public Light luz;
            public float yawBase, fase;
        }

        readonly List<Reflector> reflectores = new List<Reflector>();
        readonly List<Light> balizas = new List<Light>();
        float progresoDeCarga, relojDeAlarma, proximaSirena, relojDeHuida, relojDeExtraccion, restanteDeHuida, proximaFuga = 2f;
        int fugasEncendidas, detonados, cerrados;

        readonly HashSet<Soldier> silenciados = new HashSet<Soldier>();
        bool asaltando, descubierto;
        float exposicion, relojDeReflectores, relojDeEspera, vistoPorCentinela;
        bool escuadraEnEspera, persecucion;

        // Sin alarma hasta la huida: no hay avispas ni persecucion.
        public bool Sigilo { get; private set; }
        public bool Alarma { get; private set; }
        public bool Huyendo { get; private set; }
        public int CargasColocadas { get; private set; }
        public bool CorrienteCortada { get; private set; }
        public bool PlanosCopiados { get; private set; }
        float usoDelGenerador, usoDePlanos;
        Transform generador;

        protected override string ClaveDeNivel => "N4";
        protected override int IdDeProgreso => ProgresoDeNiveles.IdNivel4;

        protected override void DefinirFases()
        {
            Sigilo = false; exposicion = relojDeReflectores = relojDeEspera = 0f; escuadraEnEspera = persecucion = false;
            SP.Presentation.GameOutcomeController.NotaDeResultado = null;
            CorrienteCortada = false; usoDelGenerador = 0f;
            PlanosCopiados = false; usoDePlanos = 0f;
            if (tanques != null) foreach (var t in tanques) if (t != null) t.SinDemolicion = true;
            PrepararPatrullas();
            escuadraCallada = false; ultimaCuchillada = -10f; silenciados.Clear(); vistoPorCentinela = 0f; asaltando = descubierto = false;
            Escuchar();
            PrepararReflectores();

            var infiltrar = AgregarFase("infiltrar", "INFILTRATE EN SILENCIO: PORTÓN SUR O BRECHA AL OESTE", () => Punto(zonaEntrada),
                _ => (zonaEntrada != null && zonaEntrada.HayAliado) || EntroPorLaBrecha());
            infiltrar.alForzar = () => { };
            infiltrar.alEntrar = () => Avisar("SIGILO: LA ESCUADRA SE AGUANTA · EL CUCHILLO [F] NO HACE RUIDO, TU ARMA SÍ · BRECHA AL OESTE", 6f);

            var vigias = AgregarFase("vigias", "EN SILENCIO: CALLÁ A LOS 2 VIGÍAS DE LA ENTRADA CON EL CUCHILLO [F]", PuntoDeVigia, _ => VigiaEnPie() == null);
            vigias.alForzar = () =>
            {
                for (int i = 0; i < Vigias && patrullas != null && i < patrullas.Length; i++)
                    if (Vivo(patrullas[i])) { silenciados.Add(patrullas[i]); patrullas[i].Health.AplicarDanoDeGuion(patrullas[i].Health.Current); }
            };

            for (int i = 0; i < 3; i++)
            {
                int n = i;
                if (n == 1) AgregarFaseDeLosPlanos();
                if (n == 2) AgregarFaseDelGenerador();
                var f = AgregarFase("sabotear_" + (n + 1), "COLOCÁ LA CARGA EN EL TANQUE " + (n + 1) + " DE 3", () => PuntoDeCarga(n), dt => Colocar(n, dt));
                f.alEntrar = () => { progresoDeCarga = 0f; Custodios(n); };
                f.alForzar = () => Colocada(n);
            }

            // Con las tres cargas puestas la guarnicion se da cuenta: hay que abrirse paso hasta el porton (A01, punto 9).
            Guarnicion("patio_oeste", "ARMADAS. LA GUARNICIÓN SALE: LIMPIÁ EL PATIO DEL OESTE", new Vector3(-34f, 0f, 14f),
                new[] { Especial.Ninguno, Especial.Ninguno, Especial.Fogonero, Especial.Ninguno },
                new[] { Especial.Dron, Especial.Dron, Especial.Ninguno, Especial.Ninguno },
                new[] { Especial.Oficial, Especial.Ninguno, Especial.Zapador, Especial.Ninguno, Especial.Ninguno });
            Guarnicion("noroeste", "LIMPIÁ LA SALA DE BOMBAS: DE AHÍ SALEN LOS REFUERZOS", new Vector3(-30f, 0f, 40f),
                new[] { Especial.Ninguno, Especial.Fogonero, Especial.Ninguno, Especial.Ninguno },
                new[] { Especial.Mula, Especial.Ninguno, Especial.Zapador, Especial.Ninguno },
                new[] { Especial.Dron, Especial.Ninguno, Especial.Dron, Especial.Oficial, Especial.Ninguno });
            Guarnicion("explanada", "CRUZÁ LA EXPLANADA DEL SUR Y BARRÉ LA PATRULLA PESADA", new Vector3(2f, 0f, -18f),
                new[] { Especial.Ninguno, Especial.Ninguno, Especial.Dron, Especial.Ninguno },
                new[] { Especial.Oficial, Especial.Ninguno, Especial.Fogonero, Especial.Ninguno },
                new[] { Especial.Mula, Especial.Zapador, Especial.Ninguno, Especial.Ninguno, Especial.Ninguno });
            Guarnicion("patio_este", "LIMPIÁ LA CASETA DE CONTROL DEL ESTE PARA LIBERAR EL PORTÓN", new Vector3(36f, 0f, -14f),
                new[] { Especial.Ninguno, Especial.Zapador, Especial.Ninguno, Especial.Ninguno },
                new[] { Especial.Mula, Especial.Ninguno, Especial.Dron, Especial.Ninguno },
                new[] { Especial.Fogonero, Especial.Ninguno, Especial.Ninguno, Especial.Oficial, Especial.Ninguno });
            Guarnicion("muelle", "EL MUELLE DE CARGA DEL ESTE PIDE REFUERZOS: CALLALO", new Vector3(42f, 0f, 30f),
                new[] { Especial.Ninguno, Especial.Dron, Especial.Ninguno, Especial.Zapador },
                new[] { Especial.Fogonero, Especial.Ninguno, Especial.Ninguno, Especial.Dron },
                new[] { Especial.Mula, Especial.Oficial, Especial.Ninguno, Especial.Ninguno, Especial.Ninguno });
            Guarnicion("brecha", "TE CIERRAN LA RETIRADA: LIMPIÁ LA BRECHA DEL SUDOESTE", new Vector3(-36f, 0f, -24f),
                new[] { Especial.Ninguno, Especial.Fogonero, Especial.Ninguno, Especial.Ninguno },
                new[] { Especial.Dron, Especial.Ninguno, Especial.Zapador, Especial.Ninguno },
                new[] { Especial.Oficial, Especial.Ninguno, Especial.Mula, Especial.Ninguno, Especial.Ninguno });
            Guarnicion("porton", "ÚLTIMA DEFENSA: DESPEJÁ EL PORTÓN NORTE", new Vector3(28f, 0f, 38f),
                new[] { Especial.Ninguno, Especial.Dron, Especial.Ninguno, Especial.Fogonero },
                new[] { Especial.Ninguno, Especial.Mula, Especial.Ninguno, Especial.Dron },
                new[] { Especial.Oficial, Especial.Fogonero, Especial.Ninguno, Especial.Ninguno, Especial.Zapador });

            var huir = AgregarFase(FaseDeHuida, "DETONADORES ACTIVOS: HUÍ POR EL PORTÓN NORTE", () => Punto(zonaSalida), _ =>
            {
                if (zonaSalida == null || !zonaSalida.HayAliado) return false;
                restanteDeHuida = TiempoRestante;
                return true;
            });
            huir.limite = SegundosDeHuida;
            huir.motivoAlAgotar = "EL FUEGO ALCANZÓ A LA ESCUADRA: NO LLEGASTE AL PORTÓN";
            huir.alEntrar = () => { restanteDeHuida = SegundosDeHuida; EmpezarHuida(); };

            var extraer = AgregarFase("extraer", "EXTRAÉ EN EL PUNTO DE SALIDA", () => Punto(zonaFinal), dt =>
            {
                relojDeExtraccion = zonaFinal != null && zonaFinal.HayAliado ? relojDeExtraccion + dt : 0f;
                return relojDeExtraccion >= SegundosDeExtraccion;
            });
            extraer.motivoAlAgotar = huir.motivoAlAgotar;
            extraer.sinPuntoDeControl = true;   // depende de la huida (reloj, derrumbes, sigilo): se reintenta desde ella
            // Comparte el reloj de la huida (con un margen minimo para llegar del porton al punto).
            extraer.alEntrar = () => extraer.limite = Mathf.Max(30f, restanteDeHuida);
        }

        // Asalto que ya no es en silencio: suena la alarma, pero no cuenta como haber sido descubierto antes.
        void Guarnicion(string clave, string texto, Vector3 centro, params Especial[][] oleadas)
        {
            var f = FaseDeAsalto(clave, texto, centro, oleadas);
            var entrar = f.alEntrar;
            f.alEntrar = () => { asaltando = true; Sonar("la guarnicion sale con las cargas armadas"); entrar(); };
        }

        Soldier VigiaEnPie()
        {
            for (int i = 0; i < Vigias && patrullas != null && i < patrullas.Length; i++) if (Vivo(patrullas[i])) return patrullas[i];
            return null;
        }

        Vector3 PuntoDeVigia()
        {
            var v = VigiaEnPie();
            return v != null ? v.transform.position : Punto(zonaEntrada);
        }

        void AgregarFaseDeLosPlanos()
        {
            var p = AgregarFase("planos", "COPIÁ LOS PLANOS EN LA SALA DE BOMBAS DEL OESTE CON [E]", () => PosicionDeLosPlanos, CopiarPlanos);
            p.alEntrar = () => Guardias("Enemigo_Planos_", PosicionDeLosPlanos, 3);
            p.alForzar = PlanosListos;
        }

        bool CopiarPlanos(float dt)
        {
            if (PlanosCopiados) return true;
            if (!Usar(dt, PosicionDeLosPlanos, ref usoDePlanos, SegundosParaCopiarLosPlanos, "COPIAR LOS PLANOS")) return false;
            PlanosListos();
            return true;
        }

        void PlanosListos()
        {
            if (PlanosCopiados) return;
            PlanosCopiados = true;
            AvisoUnico.Fijo("n4_carga", null);
            Avisar("PLANOS COPIADOS: SEGUÍ CON EL SEGUNDO TANQUE", 3f);
            GameLog.Line("[Nivel] N4: planos copiados");
        }

        void AgregarFaseDelGenerador()
        {
            var g = AgregarFase("generador", "CORTÁ LA CORRIENTE: APAGÁ LOS REFLECTORES EN EL GENERADOR CON [E]", () => PosicionDelGenerador, CortarCorriente);
            g.alEntrar = PrepararGenerador;
            g.alForzar = CorrienteFuera;
        }

        // El generador y sus dos guardias. Los guardias cuentan como patrulla: si ven a la escuadra o los hieren, suena la alarma.
        void PrepararGenerador()
        {
            usoDelGenerador = 0f;
            if (Application.isPlaying && generador == null)
            {
                var caja = GameObject.CreatePrimitive(PrimitiveType.Cube);
                caja.name = "Generador_N4";
                SP.Core.Decorado.SinColision(caja.GetComponent<Collider>());
                caja.transform.SetParent(transform, false);
                caja.transform.SetPositionAndRotation(PosicionDelGenerador + Vector3.up * 0.6f, Quaternion.identity);
                caja.transform.localScale = new Vector3(1.6f, 1.2f, 1f);
                caja.GetComponent<Renderer>().sharedMaterial = SafeMaterial.Create(new Color(0.95f, 0.75f, 0.1f));
                generador = caja.transform;
                var luz = NuevaLuz("LuzDelGenerador", caja.transform, LightType.Point, new Color(1f, 0.8f, 0.2f), 6f, 4f);
                luz.transform.localPosition = new Vector3(0f, 1.2f, 0f);
            }
            Guardias("Enemigo_Generador_", PosicionDelGenerador, 2);
        }

        // Guardias de un punto. Cuentan como patrulla: si ven a la escuadra o los hieren, suena la alarma.
        void Guardias(string nombre, Vector3 punto, int cantidad)
        {
            var guardias = new List<Soldier>();
            for (int i = 0; i < cantidad; i++)
            {
                var s = CrearEnemigo(nombre + (i + 1), punto + new Vector3((i - (cantidad - 1) * 0.5f) * 5f, 0f, 3f));
                if (s == null) continue;
                guardias.Add(s);
            }
            SumarALaPatrulla(guardias);
        }

        // Con sigilo, los recien llegados miran como centinelas; con la alarma sonando salen a cazar.
        void SumarALaPatrulla(List<Soldier> nuevos)
        {
            foreach (var s in nuevos)
                if (s.Brain != null) { s.Brain.ConfigurarAlcances(Alarma ? 22f : 16f, 12f); s.Brain.Atrincherado = !Alarma; }
            if (Alarma) { CazaDeEnemigos.Marcar(nuevos); return; }
            var todas = new List<Soldier>(patrullas ?? new Soldier[0]);
            todas.AddRange(nuevos);
            patrullas = todas.ToArray();
        }

        // Mantener [E] junto a un punto; al soltar retrocede de a poco.
        bool Usar(float dt, Vector3 punto, ref float uso, float total, string verbo)
        {
            var yo = Poseido();
            var d = Vivo(yo) ? yo.transform.position - punto : Vector3.one * 999f;
            d.y = 0f;
            bool cerca = d.sqrMagnitude <= RadioDeCarga * RadioDeCarga;
            bool sosteniendo = cerca && OperacionTerminal.EMantenida();
            uso = Mathf.Max(0f, uso + (sosteniendo ? dt : -dt * 0.6f));
            if (cerca) UiDeInteraccion.MarcarObjetivo();
            AvisoUnico.Fijo("n4_carga", cerca ? $"MANTENÉ [E] PARA {verbo} · {Mathf.RoundToInt(Mathf.Clamp01(uso / total) * 100f)} %" : null);
            if (sosteniendo) UiDeInteraccion.Marcar();
            return uso >= total;
        }

        bool CortarCorriente(float dt)
        {
            if (CorrienteCortada) return true;
            if (!Usar(dt, PosicionDelGenerador, ref usoDelGenerador, SegundosParaCortarLaCorriente, "CORTAR LA CORRIENTE")) return false;
            CorrienteFuera();
            return true;
        }

        void CorrienteFuera()
        {
            if (CorrienteCortada) return;
            CorrienteCortada = true;
            AvisoUnico.Fijo("n4_carga", null);
            if (!Alarma) foreach (var r in reflectores) if (r.luz != null) r.luz.enabled = false;
            Avisar("SIN CORRIENTE: LOS REFLECTORES QUEDARON A OSCURAS", 3f);
            GameLog.Line("[Nivel] N4: corriente cortada, reflectores apagados");
        }

        protected override void CompletarPunto(PuntoDeControlDeNivel.Punto punto) => punto.alarma = Alarma;

        // Si ya habia sonado, al reintentar sigue sonando: sin esto el sigilo salia regalado.
        protected override void AlReanudar(PuntoDeControlDeNivel.Punto punto)
        {
            if (punto.alarma) Sonar();
        }

        public override void Tick(float dt)
        {
            base.Tick(dt);
            if (Terminado) { AvisoUnico.Fijo("n4_carga", null); return; }
            if (!Alarma && !escuadraCallada) CallarEscuadra(true);
            EsperarEnElInicio(dt);
            MoverReflectores(dt);
            if (!Alarma) Vigilar(dt);
            else TickDeAlarma(dt);
            if (Huyendo) TickDeHuida(dt);
        }

        bool EntroPorLaBrecha()
        {
            var m = Marcador("M_Cierre_2");
            if (m == null) return false;
            var p = m.position + Vector3.forward * 8f;
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo(s) || s.Team != TeamId.Player) continue;
                var d = s.transform.position - p; d.y = 0f;
                if (d.sqrMagnitude <= 36f) return true;
            }
            return false;
        }

        // ---------------------------------------------------------------- sigilo de la escuadra
        // Alarma que saltaba sola a los 3,4 s (A01): la escuadra abria fuego por su cuenta y el centinela oia el tiro a 48 m.
        // Hasta la alarma no dispara; se avisa por el jugador (tiro o cuerpo visto), no por la IA aliada.
        bool escuadraCallada;
        float ultimaCuchillada;
        IDisposable escuchaDeTiros, escuchaDeCuchillo;

        void Escuchar()
        {
            Desengancharse();
            escuchaDeTiros = EventBus.Instance.Subscribe<ShotFiredEvent>(AlDisparar);
            escuchaDeCuchillo = EventBus.Instance.Subscribe<MeleeAttackEvent>(e =>
            {
                var quien = ActorRegistry.FindById(e.AttackerId);
                if (e.HitSomething && quien != null && quien.Team == TeamId.Player) ultimaCuchillada = Reloj;
            });
        }

        void Desengancharse()
        {
            escuchaDeTiros?.Dispose();
            escuchaDeCuchillo?.Dispose();
            escuchaDeTiros = escuchaDeCuchillo = null;
        }

        void AlDisparar(ShotFiredEvent e)
        {
            if (Alarma || Terminado || patrullas == null) return;
            var tirador = ActorRegistry.FindById(e.ShooterId);
            if (tirador == null || tirador.Team != TeamId.Player) return;
            foreach (var s in patrullas)
                if (Vivo(s) && Vector3.Distance(s.transform.position, tirador.transform.position) <= RadioDeRuido)
                {
                    Sonar(s.DisplayName + " oyo un disparo de " + tirador.DisplayName);
                    return;
                }
        }

        void CallarEscuadra(bool callada)
        {
            escuadraCallada = callada;
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (s != null && s.Team == TeamId.Player && s.Role != RoleType.Civilian && s.Brain != null)
                    s.Brain.Stance = callada ? CombatStance.AltoElFuego : CombatStance.Libre;
            }
        }

        // La escuadra arranca quieta (no entra sola a los reflectores); [Y] la llama.
        void EsperarEnElInicio(float dt)
        {
            if (escuadraEnEspera || !Application.isPlaying || FaseCruda > 0) return;
            if ((relojDeEspera += dt) < 0.5f) return;
            escuadraEnEspera = true;
            var yo = Poseido();
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (s != yo && Vivo(s) && s.Team == TeamId.Player && s.Role != RoleType.Civilian) OrderService.IssueMoveOrder(s, s.transform.position);
            }
            AlertQueue.Push("LA ESCUADRA ESPERA: LLAMALA CON [Y]", AlertPriority.Media, 4f);
        }

        Vector3 Punto(ZonaDeObjetivo z) => z != null ? z.transform.position : transform.position;
        Vector3 PuntoDeCarga(int i) => cargas != null && i < cargas.Length && cargas[i] != null ? cargas[i].position : transform.position;

        static bool Vivo(Soldier s) => s != null && s.Health != null && s.Health.IsAlive;

        static Soldier Poseido()
        {
            var d = PlayerInputDriver.Activo;
            return d != null && d.Brain != null ? d.Brain.Current : null;
        }

        // ---------------------------------------------------------------- sigilo y alarma
        void PrepararPatrullas()
        {
            if (patrullas == null) return;
            foreach (var s in patrullas)
            {
                if (s == null || s.Brain == null) continue;
                float vista = Array.IndexOf(patrullas, s) < Vigias ? VistaDeVigia : VistaDeCentinela;
                s.Brain.ConfigurarAlcances(vista, Mathf.Min(12f, vista));
                s.Brain.Atrincherado = true;   // CazaDeEnemigos no los manda a buscar a quien todavia no vieron
                if (!Application.isPlaying) continue;
                var l = NuevaLuz("Linterna", s.transform, LightType.Spot, new Color(1f, 0.93f, 0.75f), 14f, 3f);
                l.transform.localPosition = new Vector3(0.2f, 0.35f, 0.35f);
                l.transform.localRotation = Quaternion.Euler(10f, 0f, 0f);
                l.spotAngle = 35f;
            }
        }

        static Light NuevaLuz(string nombre, Transform padre, LightType tipo, Color color, float alcance, float intensidad)
        {
            var g = new GameObject(nombre);
            g.transform.SetParent(padre, false);
            var l = g.AddComponent<Light>();
            l.type = tipo; l.color = color; l.range = alcance; l.intensity = intensidad; l.shadows = LightShadows.None;
            return l;
        }

        void PrepararReflectores()
        {
            reflectores.Clear();
            for (int i = 1; i <= 4; i++)
            {
                var m = Marcador("M_Reflector_" + i);
                if (m == null) continue;
                var l = NuevaLuz("Reflector_" + i, transform, LightType.Spot, new Color(0.9f, 0.95f, 1f), AlcanceDelReflector + 6f, 40f);
                l.spotAngle = AnguloDelReflector;
                l.transform.position = m.position + Vector3.up * 7.4f;
                var r = new Reflector { lampara = l.transform, luz = l, yawBase = m.eulerAngles.y, fase = i * Mathf.PI };   // barren en oposicion
                l.transform.rotation = Quaternion.Euler(30f, r.yawBase, 0f);
                reflectores.Add(r);
                if (Application.isPlaying) CB26_Reflectores.Registrar(l);
            }
        }

        public bool LucesEncendidas => !CorrienteCortada && relojDeReflectores % (SegundosDeLuz + SegundosDeOscuridad) < SegundosDeLuz;

        void MoverReflectores(float dt)
        {
            relojDeReflectores += dt;
            foreach (var r in reflectores)
            {
                if (r.lampara == null) continue;
                r.fase += dt * 0.5f;
                if (r.luz != null) r.luz.enabled = Alarma || LucesEncendidas;
                r.lampara.rotation = Quaternion.Euler(30f, r.yawBase + Mathf.Sin(r.fase) * 55f, 0f);
            }
        }

        void Vigilar(float dt)
        {
            Soldier alerta = null, delatado = null;
            if (patrullas != null)
                foreach (var s in patrullas)
                {
                    if (s == null || s.Health == null) continue;
                    var blanco = s.Brain != null ? s.Brain.CurrentTarget : null;
                    // Una baja a cuchillo no hace ruido; un herido, o un caido de otra forma, si.
                    if (!s.Health.IsAlive && (silenciados.Contains(s) || Reloj - ultimaCuchillada <= SegundosDeCuchillada)) { silenciados.Add(s); continue; }
                    if (s.Health.Current < s.Health.MaxHealth) { Sonar(s.DisplayName + " herido"); return; }
                    // Solo cuenta lo que tiene a la vista: el que corre a ayudar a un companero desde lejos no vio nada.
                    float vista = Array.IndexOf(patrullas, s) < Vigias ? VistaDeVigia : VistaDeCentinela;
                    if (Vivo(s) && blanco != null && blanco.Team == TeamId.Player && Vector3.Distance(s.transform.position, blanco.transform.position) <= vista) { alerta = s; delatado = blanco; }
                }
            vistoPorCentinela = alerta != null ? vistoPorCentinela + dt : 0f;
            if (alerta != null)
            {
                if (vistoPorCentinela >= SegundosParaDarLaVoz)
                {
                    Sonar(alerta.DisplayName + " detecto a " + delatado.DisplayName + " a " + Vector3.Distance(alerta.transform.position, delatado.transform.position).ToString("0") + " m");
                    return;
                }
                AlertQueue.Push("¡TE VIO UN CENTINELA! CALLALO CON [F] ANTES DE QUE AVISE", AlertPriority.Media, 1f);
            }
            // Los reflectores no disparan al instante: hay que quedarse SegundosParaDetectar bajo el haz.
            bool visto = LucesEncendidas && AlguienBajoUnHaz();
            exposicion = Mathf.Max(0f, exposicion + (visto ? dt : -dt));
            if (visto) AlertQueue.Push("¡TE ESTÁ ILUMINANDO! SALÍ DEL HAZ", AlertPriority.Media, 1f);
            if (exposicion >= SegundosParaDetectar) Sonar("reflector");
        }

        bool AlguienBajoUnHaz()
        {
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var a = todos[i];
                if (!Vivo(a) || a.Team != TeamId.Player || a.Role == RoleType.Civilian) continue;
                var pecho = a.transform.position + Vector3.up * 0.25f;
                foreach (var r in reflectores)
                {
                    if (r.lampara == null) continue;
                    var v = pecho - r.lampara.position;
                    if (v.magnitude > AlcanceDelReflector || Vector3.Angle(r.lampara.forward, v) > AnguloDelReflector * 0.5f) continue;
                    if (!KitDeEnemigo.LineaLibre(r.lampara.position + v.normalized * 0.8f, pecho, a.transform)) continue;
                    return true;
                }
            }
            return false;
        }

        // motivo: queda en el log para saber quien la disparo (auditoria A01: la alarma saltaba a los segundos de empezar).
        public void Sonar(string motivo = "pedida")
        {
            if (Alarma) return;
            Alarma = true;
            if (!asaltando) descubierto = true;
            if (escuadraCallada) CallarEscuadra(false);
            relojDeAlarma = proximaSirena = 0f;
            Avisar("ALARMA: TE DESCUBRIERON", 4f);
            GameLog.Line("[Nivel] N4: alarma (" + motivo + ")");
            foreach (var r in reflectores) if (r.luz != null) r.luz.color = new Color(1f, 0.25f, 0.2f);
            for (int i = 1; i <= 3; i++)
            {
                var m = Marcador("M_Baliza_" + i);
                if (m == null) continue;
                var l = NuevaLuz("Baliza_Alarma", transform, LightType.Point, new Color(1f, 0.1f, 0.05f), 18f, 0f);
                l.transform.position = m.position + Vector3.up * 5f;
                balizas.Add(l);
            }
            var cazadores = new List<Soldier>();
            if (patrullas != null)
                foreach (var s in patrullas)
                {
                    if (!Vivo(s)) continue;
                    if (s.Brain != null) { s.Brain.Atrincherado = false; s.Brain.ConfigurarAlcances(22f, 13f); }
                    cazadores.Add(s);
                }
            CazaDeEnemigos.Marcar(cazadores);
            if (!Huyendo)
                for (int i = 0; i < 3; i++) Refuerzo("Enemigo_Refuerzo_" + (i + 1), i);
        }

        void TickDeAlarma(float dt)
        {
            relojDeAlarma += dt;
            float pulso = Mathf.PingPong(relojDeAlarma * 3f, 1f);
            foreach (var l in balizas) if (l != null) l.intensity = 14f * pulso;
            proximaSirena -= dt;
            if (proximaSirena > 0f || relojDeAlarma > SegundosDeSirena) return;
            proximaSirena = 3f;
            if (Application.isPlaying) SP.Mensajeria.Suena.Ui(SfxKind.AlarmaIndustrial, 0.6f);
        }

        // ---------------------------------------------------------------- apariciones
        // El marcador de aparicion mas lejano de la escuadra: nunca brota un enemigo encima del jugador.
        Vector3 AparicionLejana(int salto)
        {
            string[] nombres = { "M_Aparicion_norte_1", "M_Aparicion_norte_2", "M_Aparicion_oeste_1", "M_Aparicion_este_1" };
            var orden = new List<KeyValuePair<float, Vector3>>();
            foreach (var n in nombres)
            {
                var m = Marcador(n);
                if (m != null) orden.Add(new KeyValuePair<float, Vector3>(DistanciaALaEscuadra(m.position), m.position));
            }
            if (orden.Count == 0) return transform.position;
            orden.Sort((a, b) => b.Key.CompareTo(a.Key));
            int lejos = 0;
            while (lejos < orden.Count && orden[lejos].Key >= 25f) lejos++;
            return orden[lejos > 0 ? salto % lejos : 0].Value;
        }

        static float DistanciaALaEscuadra(Vector3 p)
        {
            float mejor = float.MaxValue;
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
                if (Vivo(todos[i]) && todos[i].Team == TeamId.Player) mejor = Mathf.Min(mejor, Vector3.Distance(p, todos[i].transform.position));
            return mejor;
        }

        Soldier Refuerzo(string nombre, int salto)
        {
            var p = AparicionLejana(salto) + new Vector3(salto % 3 - 1, 0f, 0f) * 1.5f;
            var meta = Poseido();
            return CrearEnemigo(nombre, p, 180f, 140, meta != null ? meta.transform.position : PuntoObjetivo());
        }

        // Guardia de cada tanque: fogonero, MULA, fogonero.
        void Custodios(int tanque)
        {
            var m = Marcador("M_Guardia_" + (tanque + 1));
            if (m == null) return;
            var p = DistanciaALaEscuadra(m.position) >= 25f ? m.position : AparicionLejana(tanque);
            var s = CrearEnemigo("Enemigo_Custodio_" + (tanque + 1), p);
            if (s == null) return;
            if (tanque == 1) EnemigoMula.Aplicar(s);
            else EnemigoFogonero.Aplicar(s);
            SumarALaPatrulla(new List<Soldier> { s });
        }

        // ---------------------------------------------------------------- cargas
        bool Colocar(int i, float dt)
        {
            if (CargasColocadas > i) return true;
            var yo = Poseido();
            var punto = PuntoDeCarga(i);
            var d = Vivo(yo) ? yo.transform.position - punto : Vector3.one * 999f;
            d.y = 0f;
            bool cerca = d.sqrMagnitude <= RadioDeCarga * RadioDeCarga;
            bool sosteniendo = cerca && OperacionTerminal.EMantenida();
            progresoDeCarga = Mathf.Max(0f, progresoDeCarga + (sosteniendo ? dt : -dt * 0.6f));
            if (cerca) UiDeInteraccion.MarcarObjetivo();
            float total = ModoDios.Activo ? OperacionTerminal.SegundosEnModoDios : SegundosDeColocacion;
            float p01 = Mathf.Clamp01(progresoDeCarga / total);
            AvisoUnico.Fijo("n4_carga", cerca ? $"MANTENÉ [E] PARA COLOCAR LA CARGA · {Mathf.RoundToInt(p01 * 100f)} %" : null);
            if (sosteniendo)
            {
                UiDeInteraccion.Marcar();
                AccionesEnCurso.Reportar(yo, "DETONANDO", punto, p01, (1f - p01) * total, cargas[i]);
            }
            if (p01 < 1f) return false;
            Colocada(i);
            return true;
        }

        void Colocada(int i)
        {
            if (CargasColocadas > i) return;
            CargasColocadas = i + 1;
            progresoDeCarga = 0f;
            AvisoUnico.Fijo("n4_carga", null);
            GameLog.Line($"[Nivel] N4: carga {CargasColocadas}/3 colocada");
            if (Application.isPlaying) SP.Mensajeria.Suena.Ui(SfxKind.HoloOn, 0.8f);
        }

        // ---------------------------------------------------------------- huida
        void EmpezarHuida()
        {
            Huyendo = true;
            relojDeHuida = 0f;
            Sigilo = !descubierto;
            persecucion = false;
            Sonar();
            if (Sigilo)
            {
                Avisar("SIGILO PERFECTO: EL ENEMIGO NO PIDE REFUERZOS", 4f);
                SP.Presentation.GameOutcomeController.NotaDeResultado = "SIGILO PERFECTO: SIN REFUERZOS";
                return;
            }
            for (int i = 0; i < 3; i++)
            {
                var s = CrearEnemigo("Enemigo_Avispa_" + (i + 1), AparicionLejana(i));
                if (s != null) EnemigoDron.Aplicar(s);
            }
        }

        void TickDeHuida(float dt)
        {
            relojDeHuida += dt;
            if (!Sigilo && !persecucion && relojDeHuida >= SegundosHastaLaPersecucion)
            {
                persecucion = true;
                Avisar("¡TE PERSIGUEN! NO TE FRENES", 3f);
                for (int i = 0; i < 3; i++) Refuerzo("Enemigo_Persecucion_" + (i + 1), i);
            }
            while (tanques != null && detonados < tanques.Length && detonados < DetonacionDeTanque.Length && relojDeHuida >= DetonacionDeTanque[detonados])
                Detonar(detonados++);
            // Los cierres van en orden de tiempo, no de indice: primero el paso corto, despues los portones de entrada.
            for (int i = 0; cierres != null && i < cierres.Length && i < CierreDeCamino.Length; i++)
                if (cierres[i] != null && !cierres[i].activeSelf && relojDeHuida >= CierreDeCamino[i]) Cerrar(i);
            if (relojDeHuida >= proximaFuga && fugasEncendidas < 6)
            {
                proximaFuga += SegundosEntreFugas;
                var m = Marcador("M_Fuga_" + (++fugasEncendidas));
                if (m != null) Incendiar(m.position, 2.5f);
            }
        }

        void Detonar(int i)
        {
            var t = tanques[i];
            if (t == null) return;
            var p = t.transform.position;
            Avisar("EXPLOTA EL TANQUE " + (i + 1), 2f);
            if (Application.isPlaying) Projectile.ExplodeAt(p, RadioDeExplosionDeTanque, 160, -1, null, tipo: SP.Presentation.TipoDeExplosion.Barril);
            if (Application.isPlaying) t.Demoler(p + Vector3.back * 4f, 12f);
            Incendiar(new Vector3(p.x, 0f, p.z), 5f);
        }

        public int Cerrados => cerrados;

        void Cerrar(int i)
        {
            var c = cierres[i];
            c.SetActive(true);
            cerrados++;
            var p = c.transform.position;
            if (Application.isPlaying) Projectile.ExplodeAt(p, 5f, 30, -1, null, tipo: SP.Presentation.TipoDeExplosion.Barril);
            Incendiar(new Vector3(p.x, 0f, p.z), 3f);
        }

        static void Incendiar(Vector3 punto, float radio)
        {
            InfluenciaDeCampo.Agregar(TipoDeInfluencia.Fuego, punto + Vector3.up * 0.5f, radio, SegundosDeHuida);
            CB07_Aceite.Encender(punto, radio);
            var llamas = DirectorDeEfectos.Efecto<CB23_Lanzallamas>();
            if (llamas != null) llamas.Derrame(punto);
            if (Application.isPlaying) SP.Mensajeria.Suena.En(SfxKind.VaporFuga, punto, 0.8f, 0.6f);
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            Desengancharse();
            AvisoUnico.Fijo("n4_carga", null);
        }
    }
}
