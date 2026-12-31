using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using SP.Core;
using SP.Red;
using SP.Bestiario;

namespace SP.Zombis.Olas
{
    public enum EstadoDeOlas { Preparacion, Ola, Terminada }

    // Supervivencia en una arena: preparacion (comprar con chapas) -> ola -> preparacion, hasta que caiga todo el equipo. Cada quinta ola
    // trae jefe y despues entra una marea nueva. Todo el estado lo decide esta clase (la autoridad); avanza solo con Paso(dt).
    public sealed partial class ArenaDeOlas : MonoBehaviour
    {
        public const float SegundosDePreparacion = 30f, DistanciaDeAparicion = 9f;
        public const int VidaAlVolver = 70, CuraEntreOlas = 30, Jugadores = 4;

        [Header("Escena (lo arma el builder)")]
        public string Id;
        public string Titulo;
        public Transform Arena;
        public Transform[] Salidas, Puestos, Apariciones, Entradas;
        public Transform Municion, Botiquin, PuestoDeTorreta, Radio;
        public string ClaveDeRecord = RecordDeOlas.Clave;

        public readonly List<SupervivienteZombi> Supervivientes = new List<SupervivienteZombi>();
        public readonly List<Infectado> Especiales = new List<Infectado>();
        public readonly List<Usable> Usables = new List<Usable>();
        public readonly List<Barricada> Barricadas = new List<Barricada>();
        public Torreta Torreta { get; private set; }
        public HordaZombi Horda { get; private set; }
        public JefeDeOlas Jefe { get; private set; }
        public EstadoDeOlas Estado { get; private set; }
        public Marea Marea { get; private set; }
        public int Ola { get; private set; }            // la que esta en curso o la ultima jugada
        public int Superadas { get; private set; }
        public int Chapas { get; private set; }
        public int Bajas { get; private set; }
        public int Reanimados { get; private set; }
        public float Reloj { get; private set; }        // lo que queda de preparacion
        public float Tiempo { get; private set; }
        public float TiempoDeLaOla { get; private set; }
        public int Pendientes => pendientes;
        public BotDeOlas Bot(int i) => bots[i];
        public bool RecordNuevo { get; private set; }
        public int Compras { get; private set; }
        public bool Automatico;
        // Con la escuadra de campana (OlasDirector): de donde salen los cuatro y quien le da el comando a cada puesto. Null = lo de siempre.
        public Func<ArenaDeOlas, int, SupervivienteZombi> Reparto;
        public Func<int, BotDeOlas, float, ComandoDeJugador> Manejo;
        public bool Preparado { get; private set; }
        public int Semilla { get; private set; }

        public event Action<string> AlAvisar, AlSonar;
        public event Action<EstadoDeOlas> AlCambiarDeEstado;

        System.Random azar;
        NavMeshDataInstance malla;
        BotDeOlas[] bots;
        Transform especiales;
        readonly float[] sostenido = new float[4];
        readonly bool[] apretaba = new bool[4];
        readonly Usable[] usando = new Usable[4];
        readonly SupervivienteZombi[] atendiendo = new SupervivienteZombi[4];
        readonly HashSet<Infectado> contadas = new HashSet<Infectado>();
        readonly List<Vector3> candidatos = new List<Vector3>();
        int pendientes, anzuelosPendientes, campanerosPendientes, zancudosPendientes, odresPendientes, especialesCreados, bestiasPendientes;
        float proximaBestia;
        readonly float[] cegado = new float[4];
        public float Cegado(int jugador) => cegado[jugador];
        float proximoSalado, proximoEspecial;

        public int VivosDeLaOla
        {
            get
            {
                int n = Horda.CuantosVivos();
                foreach (var e in Especiales) if (e.Salud.IsAlive || e is InfectadoDeBestiario b && b.PorVolver) n++;
                return n;
            }
        }

        public void Preparar(int semilla)
        {
            if (Preparado) return;
            Preparado = true;
            SP.Adaptativa.MedidorDeDesempeno.Anotar(this);
            Semilla = semilla;
            azar = new System.Random(semilla);
            Infectado.Vivos.Clear();
            CampoDePeligros.Limpiar();
            CampoDePeligros.AlPedirCrias = (donde, n) =>
            {
                for (int k = 0; k < n; k++) Horda.Aparecer(donde + new Vector3((k % 2 == 0 ? 0.8f : -0.8f) * (1 + k / 2), 0f, 0.4f));
            };
            Hornear();
            Horda = new GameObject("Horda").AddComponent<HordaZombi>();
            Horda.transform.SetParent(transform, false);
            Horda.Objetivo = 0;
            especiales = new GameObject("Especiales").transform;
            especiales.SetParent(transform, false);
            for (int i = 0; i < Jugadores; i++)
            {
                if (Reparto != null)
                {
                    var soldado = Reparto(this, i);
                    soldado.DarBotiquin();
                    Supervivientes.Add(soldado); Horda.Supervivientes.Add(soldado);
                    continue;
                }
                var go = new GameObject("Superviviente_" + NivelZombi.Nombres[i]);
                go.transform.SetParent(transform, false);
                go.transform.position = Salidas[i].position;
                var cc = go.AddComponent<CharacterController>();
                cc.height = 2f; cc.radius = 0.3f;
                var s = go.AddComponent<SupervivienteZombi>();
                s.Jugador = i; s.Nombre = NivelZombi.Nombres[i]; s.SeLevantaSolo = false;
                s.Preparar();
                s.Teletransportar(Salidas[i].position);
                s.DarBotiquin();
                Supervivientes.Add(s);
                Horda.Supervivientes.Add(s);
                go.AddComponent<CuerpoDeSuperviviente>().Armar(s, i);
            }
            for (int i = 0; i < Jugadores && Reparto == null; i++)
                for (int j = i + 1; j < Jugadores; j++)
                    Physics.IgnoreCollision(Supervivientes[i].GetComponent<CharacterController>(), Supervivientes[j].GetComponent<CharacterController>());
            bots = new BotDeOlas[Jugadores];
            for (int i = 0; i < Jugadores; i++) bots[i] = new BotDeOlas(this, Supervivientes[i], semilla + 100 + i);
            foreach (var e in Entradas) Barricadas.Add(new Barricada(e));
            Torreta = new Torreta(PuestoDeTorreta);
            CrearUsables();
            Chapas = FormulaDeOlas.ChapasIniciales;
            Reloj = SegundosDePreparacion;
            Estado = EstadoDeOlas.Preparacion;
            SP.Tutorial.Modos.ModoBestiario.Iniciar(this);
        }

        void Hornear()
        {
            var fuentes = new List<NavMeshBuildSource>();
            Physics.SyncTransforms();
            NavMeshBuilder.CollectSources(Arena, ~0, NavMeshCollectGeometry.PhysicsColliders, 0, new List<NavMeshBuildMarkup>(), fuentes);
            var datos = NavMeshBuilder.BuildNavMeshData(NavMesh.GetSettingsByID(0), fuentes, new Bounds(Vector3.zero, new Vector3(90f, 12f, 90f)), Vector3.zero, Quaternion.identity);
            if (malla.valid) malla.Remove();
            malla = NavMesh.AddNavMeshData(datos);
        }

        public void Desarmar()
        {
            if (malla.valid) malla.Remove();
        }

        void OnDestroy() => Desarmar();

        void Avisar(string s) { SP.Sonido.VocesGrabadas.Decir(s); AlAvisar?.Invoke(s); }
        void Sonar(string id) => AlSonar?.Invoke(id);

        // ------------------------------------------------------------ compras
        public int Precio(int baseDePrecio) => Mathf.RoundToInt(FormulaDeOlas.Precio(baseDePrecio, Marea) / SP.Adaptativa.Adaptacion.Ayuda);

        bool Cobrar(int baseDePrecio)
        {
            int precio = Precio(baseDePrecio);
            if (Chapas < precio) { Avisar($"No alcanzan las chapas (hacen falta {precio})"); Sonar("clic"); return false; }
            Chapas -= precio; Compras++;
            Sonar("arma");
            return true;
        }

        public bool ComprarMunicion(SupervivienteZombi s) => s.Reserva < SupervivienteZombi.ReservaMaxima && Cobrar(FormulaDeOlas.PrecioDeMunicion) && s.DarMunicion();
        public bool ComprarBotiquin(SupervivienteZombi s) => s.EsSoldado ? HayHeridosCerca(s) && Cobrar(FormulaDeOlas.PrecioDeBotiquin) && CurarCerca(s)
            : s.Botiquines == 0 && Cobrar(FormulaDeOlas.PrecioDeBotiquin) && s.DarBotiquin();

        // El botiquin de la campana no se guarda en el bolsillo: se abre ahi y cura a los que esten al lado (como en Sal Negra). Sirve tambien en plena ola.
        public const float RadioDeBotiquin = NivelZombi.RadioDeBotiquin;
        bool AlLado(SupervivienteZombi s, SupervivienteZombi o) => o.EnPie && (o.transform.position - s.transform.position).sqrMagnitude <= RadioDeBotiquin * RadioDeBotiquin;
        public bool HayHeridosCerca(SupervivienteZombi s)
        {
            foreach (var o in Supervivientes) if (AlLado(s, o) && o.Salud.Current < o.Salud.MaxHealth) return true;
            return false;
        }
        bool CurarCerca(SupervivienteZombi s)
        {
            foreach (var o in Supervivientes) if (AlLado(s, o)) o.CurarDelTodo();
            return true;
        }

        public bool ComprarBarricada(int k)
        {
            var b = Barricadas[k];
            if (Estado != EstadoDeOlas.Preparacion || b.Vida >= Barricada.VidaMaxima) return false;
            if (!Cobrar(b.EnPie ? FormulaDeOlas.PrecioDeArreglo : FormulaDeOlas.PrecioDeBarricada)) return false;
            b.Levantar();
            return true;
        }

        public bool ComprarTorreta()
        {
            if (Estado != EstadoDeOlas.Preparacion || Torreta.Municion >= Torreta.Balas) return false;
            if (!Cobrar(Torreta.Puesta ? FormulaDeOlas.PrecioDeBalasDeTorreta : FormulaDeOlas.PrecioDeTorreta)) return false;
            Torreta.Cargar();
            return true;
        }

        void CrearUsables()
        {
            Usables.Clear();
            Usables.Add(new Usable
            {
                Donde = () => Municion.position,
                Disponible = s => s.Reserva < SupervivienteZombi.ReservaMaxima,
                Texto = s => $"[E] Municion ({Precio(FormulaDeOlas.PrecioDeMunicion)} chapas)",
                Accion = s => ComprarMunicion(s)
            });
            Usables.Add(new Usable
            {
                Donde = () => Botiquin.position,
                Disponible = s => s.EsSoldado ? HayHeridosCerca(s) : s.Botiquines == 0 && Estado == EstadoDeOlas.Preparacion,
                Texto = s => s.EsSoldado ? $"[E] Botiquín: cura a los que están cerca ({Precio(FormulaDeOlas.PrecioDeBotiquin)} chapas)" : $"[E] Botiquin ({Precio(FormulaDeOlas.PrecioDeBotiquin)} chapas)",
                Accion = s => ComprarBotiquin(s)
            });
            for (int i = 0; i < Entradas.Length; i++)
            {
                int k = i;
                Usables.Add(new Usable
                {
                    Donde = () => Entradas[k].position - Entradas[k].forward, Radio = 1.8f,
                    Disponible = s => Estado == EstadoDeOlas.Preparacion && Barricadas[k].Vida < Barricada.VidaMaxima,
                    Texto = s => Barricadas[k].EnPie ? $"[E] Arreglar la barricada ({Precio(FormulaDeOlas.PrecioDeArreglo)} chapas)"
                        : $"[E] Levantar barricada ({Precio(FormulaDeOlas.PrecioDeBarricada)} chapas)",
                    Accion = s => ComprarBarricada(k)
                });
            }
            Usables.Add(new Usable
            {
                Donde = () => PuestoDeTorreta.position, Radio = 2f,
                Disponible = s => Estado == EstadoDeOlas.Preparacion && Torreta.Municion < Torreta.Balas,
                Texto = s => Torreta.Puesta ? $"[E] Recargar la torreta ({Precio(FormulaDeOlas.PrecioDeBalasDeTorreta)} chapas)"
                    : $"[E] Instalar la torreta ({Precio(FormulaDeOlas.PrecioDeTorreta)} chapas)",
                Accion = s => ComprarTorreta()
            });
            Usables.Add(new Usable
            {
                Donde = () => Radio.position, Radio = 1.8f, Sostener = 1f,
                Disponible = s => Estado == EstadoDeOlas.Preparacion,
                Texto = s => "Mantené [E] para llamar la ola ya",
                Accion = s => EmpezarOla()
            });
        }

        // ------------------------------------------------------------ olas
        public void EmpezarOla()
        {
            if (Estado != EstadoDeOlas.Preparacion || BestiarioPoligono.Activo) return;
            Ola++;
            SP.Adaptativa.Adaptacion.EntreEncuentros();
            pendientes = SP.Adaptativa.Adaptacion.Escalar(FormulaDeOlas.Cantidad(Ola, Jugadores));
            anzuelosPendientes = FormulaDeOlas.Anzuelos(Ola);
            campanerosPendientes = FormulaDeOlas.Campaneros(Ola, Marea);
            zancudosPendientes = SP.Adaptativa.Adaptacion.Escalar(FormulaDeOlas.Zancudos(Ola));
            odresPendientes = SP.Adaptativa.Adaptacion.Escalar(FormulaDeOlas.Odres(Ola));
            bestiasPendientes = BestiarioEnOlas.Activo ? SP.Adaptativa.Adaptacion.Escalar(BestiarioEnOlas.Cuantos(Ola)) : 0; proximaBestia = 2f;
            pendientes = Mathf.Max(4, pendientes - bestiasPendientes * BestiarioEnOlas.ComunesPorBestia);   // ocupan lugar en la ola
            proximoSalado = 0f; proximoEspecial = 4f; TiempoDeLaOla = 0f; Jefe = null;
            Cambiar(EstadoDeOlas.Ola);
            Sonar("grito");
            Avisar($"¡Ola {Ola}!");
            if (FormulaDeOlas.HayJefe(Ola) && ElegirAparicion(out var p))
            {
                Jefe = Infectado.Crear<JefeDeOlas>(especiales, 700 + especialesCreados++, "Jefe");
                Jefe.VidaDeJefe = FormulaDeOlas.SaludDelJefe(Ola, Jugadores);
                Jefe.Aparecer(p); Especiales.Add(Jefe);
                Avisar("¡Viene algo GRANDE!");
            }
        }

        // Un punto de aparicion lejos de los supervivientes.
        public bool ElegirAparicion(out Vector3 punto)
        {
            candidatos.Clear();
            foreach (var t in Apariciones)
            {
                bool cerca = false;
                foreach (var s in Supervivientes) if (s.Vivo && (s.transform.position - t.position).sqrMagnitude < DistanciaDeAparicion * DistanciaDeAparicion) { cerca = true; break; }
                if (!cerca) candidatos.Add(t.position);
            }
            if (candidatos.Count == 0) foreach (var t in Apariciones) candidatos.Add(t.position);
            punto = candidatos.Count > 0 ? candidatos[azar.Next(candidatos.Count)] + new Vector3((float)azar.NextDouble() - 0.5f, 0f, (float)azar.NextDouble() - 0.5f) : default;
            return candidatos.Count > 0;
        }

        void Lanzar(float dt)
        {
            proximoSalado -= dt;
            if (pendientes > 0 && proximoSalado <= 0f && Horda.EnUso.Count < HordaZombi.Tope && ElegirAparicion(out var p))
            {
                var inf = Horda.Aparecer(p);
                if (inf != null)
                {
                    inf.Salud.Initialize(inf.Id, FormulaDeOlas.Salud(Ola, Jugadores, Marea));
                    contadas.Remove(inf);
                    pendientes--;
                }
                proximoSalado = FormulaDeOlas.Intervalo(Ola) / SP.Adaptativa.Adaptacion.Agresividad;
            }
            proximaBestia -= dt;
            if (bestiasPendientes > 0 && proximaBestia <= 0f && BestiarioEnOlas.Vivas(Especiales) < BestiarioEnOlas.Tope && ElegirAparicion(out var donde))
            {
                var ficha = BestiarioEnOlas.Elegir(Ola, azar);
                if (BestiarioEnOlas.Vivas(Especiales, ficha.Id) >= ficha.TopeSimultaneo) proximaBestia = 0.5f;   // ya hay su tope: se elige otro enseguida
                else
                {
                    bestiasPendientes--; proximaBestia = 4f;
                    // Las de sitio fijo no caminan hasta la arena: brotan adentro, delante de una entrada.
                    if (ficha.Locomocion == Locomocion.Fijo) donde = Vector3.MoveTowards(Entradas[azar.Next(Entradas.Length)].position, Vector3.zero, 5f);
                    var bestia = ReservaDeBestias.Tomar(especiales, ficha, 700 + especialesCreados++);
                    Sumar(bestia, donde);
                    bestia.Mordida = BestiarioEnOlas.Mordida;
                    Avisar("Aparece: " + ficha.Nombre);
                }
            }
            proximoEspecial -= dt;
            if (proximoEspecial > 0f || anzuelosPendientes + campanerosPendientes + zancudosPendientes + odresPendientes <= 0 || !ElegirAparicion(out var q)) return;
            proximoEspecial = 6f;
            if (zancudosPendientes > 0 && zancudosPendientes >= anzuelosPendientes)
            {
                zancudosPendientes--;
                var z = Infectado.Crear<InfectadoZancudo>(especiales, 700 + especialesCreados++, "Zancudo");
                z.AlClavar = x => { Sonar("salto"); Avisar($"¡El Zancudo inmovilizo a {x.Presa.Nombre}! Empujalo"); };
                Sumar(z, q);
            }
            else if (odresPendientes > 0 && odresPendientes >= campanerosPendientes)
            {
                odresPendientes--;
                var o = Infectado.Crear<InfectadoOdre>(especiales, 700 + especialesCreados++, "Odre");
                o.AlReventar = Reventar;
                Sumar(o, q);
            }
            else if (anzuelosPendientes > 0)
            {
                anzuelosPendientes--;
                var a = Infectado.Crear<InfectadoAnzuelo>(especiales, 700 + especialesCreados++, "Anzuelo");
                a.AlLanzar = x => { Sonar("cable"); Avisar($"¡El Anzuelo agarro a {x.Presa.Nombre}!"); };
                Sumar(a, q);
            }
            else
            {
                campanerosPendientes--;
                var c = Infectado.Crear<InfectadoCampanero>(especiales, 700 + especialesCreados++, "Campanero");
                c.AlGritar = x => { Sonar("grito"); Avisar("¡El Campanero llamo a la horda!"); pendientes += 6; };
                Sumar(c, q); c.Alerta = true;
            }
        }

        void Sumar(Infectado e, Vector3 donde)
        {
            e.Aparecer(donde);
            e.Fuerza = FormulaDeOlas.Fuerza(Ola); e.Prisa = FormulaDeOlas.Prisa(Ola);
            Especiales.Add(e);
        }

        // El Odre revienta: ciega y lastima a los que estan cerca y a la vista, y la salmuera atrae mas infectados.
        void Reventar(InfectadoOdre odre)
        {
            Sonar("revienta");
            Vector3 centro = odre.transform.position;
            bool alcanzo = false;
            foreach (var s in Supervivientes)
            {
                Vector3 d = s.transform.position - centro; d.y = 0f;
                if (!s.Vivo || d.magnitude > InfectadoOdre.RadioDelEstallido || !Vision.Libre(centro + Vector3.up, s.transform.position)) continue;
                cegado[s.Jugador] = InfectadoOdre.SegundosCegado;
                if (s.EnPie) s.Salud.TakeDamage(Mathf.RoundToInt(InfectadoOdre.DanoDelEstallido * odre.Fuerza), odre.Id);
                alcanzo = true;
            }
            if (!alcanzo || Estado != EstadoDeOlas.Ola) return;
            pendientes += 5;
            Avisar("¡El Odre revento! La salmuera atrae a la horda");
        }

        public bool OlaLimpia => pendientes == 0 && bestiasPendientes == 0 && anzuelosPendientes == 0 && campanerosPendientes == 0 && zancudosPendientes == 0 && odresPendientes == 0 && VivosDeLaOla == 0;

        void TerminarOla()
        {
            Superadas = Ola;
            Chapas += FormulaDeOlas.Premio(Ola);
            foreach (var s in Supervivientes)
            {
                if (!s.EnPie) s.Reponer(Puestos[s.Jugador].position, VidaAlVolver);
                else s.Salud.Heal(Mathf.RoundToInt(CuraEntreOlas * SP.Adaptativa.Adaptacion.Ayuda));
            }
            Anotar();
            var antes = Marea;
            Marea = FormulaDeOlas.MareaDe(Ola + 1, Semilla);
            Reloj = SegundosDePreparacion;
            Jefe = null;
            Cambiar(EstadoDeOlas.Preparacion);
            Sonar("reanimar");
            Avisar(Marea != antes ? "Nueva marea: " + FormulaDeOlas.Nombre(Marea) : $"Ola {Ola} superada: +{FormulaDeOlas.Premio(Ola)} chapas");
        }

        void Anotar() => RecordNuevo |= RecordDeOlas.Anotar(Id, Superadas, Tiempo, ClaveDeRecord);

        void Cambiar(EstadoDeOlas e)
        {
            Estado = e;
            AlCambiarDeEstado?.Invoke(e);
        }

        // ------------------------------------------------------------ avance
        public void Paso(float dt)
        {
            if (!Preparado || !Sesion.TengoAutoridad || Estado == EstadoDeOlas.Terminada) return;
            if (!Application.isPlaying) Physics.SyncTransforms();
            Tiempo += dt;
            if (Manejo != null) for (int i = 0; i < Jugadores; i++) Sesion.Actual.EnviarComando(i, Manejo(i, bots[i], dt));
            else for (int i = Automatico ? 0 : 1; i < Jugadores; i++) if (!Sesion.Actual.EsRemoto(i)) Sesion.Actual.EnviarComando(i, bots[i].Comando(dt, i == 0));
            for (int i = 0; i < Jugadores; i++)
            {
                var s = Supervivientes[i];
                cegado[i] = Salmuera.Secar(cegado[i], dt, i);
                if (i > 0 && s.Reserva < 60 && !Sesion.Actual.EsRemoto(i)) s.DarMunicion();   // los bots no gastan chapas
                var antes = s.Estado;
                s.Paso(dt);
                if (s.Estado != antes && s.Estado == EstadoDeSuperviviente.Caido) { Avisar(s.Nombre + " cayo"); Sonar("caida"); }
                if (s.Estado != antes && s.Estado == EstadoDeSuperviviente.Muerto) Avisar(s.Nombre + " murio");
                // Al soldado lo levanta la campana (el [E] de quien juega, un companero o el medico): aca se cuenta y se avisa.
                if (s.EsSoldado && antes == EstadoDeSuperviviente.Caido && s.EnPie) { Reanimados++; Avisar(s.Nombre + " volvio a ponerse en pie"); Sonar("reanimar"); }
            }
            for (int i = 0; i < Jugadores; i++) Interactuar(Supervivientes[i], dt);
            Horda.Paso(dt);
            float fuerza = FormulaDeOlas.Fuerza(Mathf.Max(1, Ola)), prisa = FormulaDeOlas.Prisa(Mathf.Max(1, Ola));
            foreach (var i in Infectado.Vivos) { i.Fuerza = fuerza; i.Prisa = prisa; }
            for (int i = Especiales.Count - 1; i >= 0; i--)
            {
                var e = Especiales[i];
                e.Paso(dt, Supervivientes);
                if (e.Muerto <= HordaZombi.SegundosDeCuerpoEnElPiso) continue;
                e.Retirar(); Especiales.RemoveAt(i); contadas.Remove(e);
                if (e is InfectadoDeBestiario usada) ReservaDeBestias.Devolver(usada); else if (!SP.Vida.Plaga.PlagaEnJuego.Enterrar(e)) Destruir(e.gameObject);
            }
            CampoDePeligros.Paso(dt, Supervivientes);
            SP.Vida.Plaga.PlagaEnJuego.Arena(this, dt);   // [vida-zombis] apagada de fabrica
            var vivos = Infectado.Vivos;
            foreach (var b in Barricadas)
                for (int i = 0; i < vivos.Count; i++) if (!BestiarioEnOlas.PasaPorArriba(vivos[i])) b.Frenar(vivos[i], (vivos[i] is JefeDeOlas ? Barricada.DanoDelJefe : Barricada.DanoPorInfectado) * dt);
            Torreta.Paso(dt);
            for (int i = 0; i < vivos.Count; i++)
            {
                var v = vivos[i];
                if (v.Salud.IsAlive || !contadas.Add(v)) continue;
                Bajas++;
                Chapas += v is JefeDeOlas ? FormulaDeOlas.ChapasPorJefe : v is InfectadoDeBestiario || v is InfectadoAnzuelo || v is InfectadoCampanero || v is InfectadoZancudo || v is InfectadoOdre ? FormulaDeOlas.ChapasPorEspecial : FormulaDeOlas.ChapasPorBaja;
            }
            bool quedaAlguien = false;
            foreach (var s in Supervivientes) quedaAlguien |= s.EnPie;
            if (!quedaAlguien)
            {
                Anotar();
                Cambiar(EstadoDeOlas.Terminada);
                Sonar("caida");
                return;
            }
            if (BestiarioPoligono.Paso(this, dt)) { }
            else if (Estado == EstadoDeOlas.Preparacion)
            {
                Reloj -= dt;
                if (Reloj <= 0f) EmpezarOla();
            }
            else
            {
                TiempoDeLaOla += dt;
                Lanzar(dt);
                if (BestiarioEnOlas.Activo && pendientes == 0 && bestiasPendientes == 0) AntiTrabas.Paso(this, dt);
                if (OlaLimpia) TerminarOla();
            }
        }

        static void Destruir(GameObject go)
        {
            if (Application.isPlaying) Destroy(go); else DestroyImmediate(go);
        }

        // ------------------------------------------------------------ [Usar]
        public Usable UsableCercano(SupervivienteZombi s)
        {
            Usable mejor = null;
            float md = float.MaxValue;
            foreach (var u in Usables)
            {
                Vector3 d = u.Donde() - s.transform.position; d.y = 0f;
                float m = d.magnitude;
                if (m > u.Radio || !u.Disponible(s)) continue;
                float puntaje = m - (m > 0.01f ? Vector3.Dot(d / m, s.transform.forward) : 0f) * 0.8f;
                if (puntaje < md) { md = puntaje; mejor = u; }
            }
            return mejor;
        }

        public SupervivienteZombi CaidoMasCercano(SupervivienteZombi quien)
        {
            SupervivienteZombi mejor = null;
            float md = float.MaxValue;
            foreach (var s in Supervivientes)
            {
                if (s == quien || s.Estado != EstadoDeSuperviviente.Caido) continue;
                float d = (s.transform.position - quien.transform.position).sqrMagnitude;
                if (d < md) { md = d; mejor = s; }
            }
            return mejor;
        }

        public bool LoAtiendeOtro(SupervivienteZombi caido, SupervivienteZombi yo)
        {
            for (int i = 0; i < Jugadores; i++) if (i != yo.Jugador && atendiendo[i] == caido) return true;
            return false;
        }

        public SupervivienteZombi ParaReanimar(SupervivienteZombi s)
        {
            var c = CaidoMasCercano(s);
            return c != null && Vector3.Distance(c.transform.position, s.transform.position) <= 2.2f ? c : null;
        }

        public float Progreso(int jugador)
        {
            if (!Sesion.TengoAutoridad) return progresoReplicado[jugador];
            if (atendiendo[jugador] != null) return atendiendo[jugador].Reanimacion / SupervivienteZombi.SegundosDeReanimar;
            return usando[jugador] != null && usando[jugador].Sostener > 0f ? sostenido[jugador] / usando[jugador].Sostener : 0f;
        }

        void Interactuar(SupervivienteZombi s, float dt)
        {
            int k = s.Jugador;
            bool aprieta = s.EnPie && s.AgarradoPor == null && Sesion.Actual.TryComando(k, out var c) && c.Usar;
            bool nuevo = aprieta && !apretaba[k];
            apretaba[k] = aprieta;
            if (!aprieta) { usando[k] = null; atendiendo[k] = null; sostenido[k] = 0f; return; }
            var caido = ParaReanimar(s);
            if (caido != null)
            {
                atendiendo[k] = caido; usando[k] = null;
                if (caido.Reanimar(dt)) { if (!caido.EsSoldado) { Reanimados++; Avisar($"{s.Nombre} reanimo a {caido.Nombre}"); Sonar("reanimar"); } atendiendo[k] = null; }
                return;
            }
            atendiendo[k] = null;
            var u = UsableCercano(s);
            if (u == null) { usando[k] = null; return; }
            if (u.Sostener <= 0f) { if (nuevo) u.Accion(s); return; }
            if (usando[k] != u) { usando[k] = u; sostenido[k] = 0f; }
            sostenido[k] += dt;
            if (sostenido[k] >= u.Sostener) { sostenido[k] = 0f; usando[k] = null; u.Accion(s); }
        }
    }
}
