using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using SP.Core;
using SP.Red;

namespace SP.Zombis
{
    public enum FaseDelNivel { Refugio, Fusibles, Tablero, Alarma, Refugiarse, Completado, Derrota }

    // Cosa que un superviviente puede usar con [Usar]: instantanea (Sostener 0) o manteniendo.
    public sealed class Usable
    {
        public Func<Vector3> Donde;
        public float Radio = 2.2f, Sostener;
        public Func<SupervivienteZombi, bool> Disponible;
        public Func<SupervivienteZombi, string> Texto;
        public Action<SupervivienteZombi> Accion;
    }

    // Base de los capitulos y capitulo 1, "Turno de noche": refugio de inicio, pueblo, tres fusibles, tablero con el esquema de la pared, alarma del surtidor y
    // refugio en la comisaria. Todo el estado lo decide esta clase (la autoridad); avanza solo con Paso(dt).
    public partial class NivelZombi : MonoBehaviour
    {
        public const int CantidadDeFusibles = 3;
        public const float SegundosDePista = 180f, SegundosDeAlarma = 45f, SegundosDeDerrota = 4f;
        public static readonly string[] Circuitos = { "SURTIDORES", "COMISARIA", "CARTEL" };
        public static readonly string[] Simbolos = { "TRIANGULO", "CIRCULO", "CUADRADO" };
        public static readonly string[] Nombres = { "Ines", "Tano", "Malena", "Elias" };

        [Header("Escena (lo arma el builder)")]
        public Transform Arena;
        public Transform[] Salidas, Apariciones, Errantes, Fusibles, Zocalos, Municiones, Botiquines;
        public Vector3[] Recorrido;
        public PuertaZombi PuertaInicio, PuertaRefugio;
        public Transform Palanca, Esquema, BotonDeCierre, Rescate, PuntoCampanero, PuntoAnzuelo;
        public Vector3 CentroDelRefugio, TamanoDelRefugio;
        public Light[] LucesDeEnergia;
        public Renderer[] CartelesDeEnergia;

        public readonly List<SupervivienteZombi> Supervivientes = new List<SupervivienteZombi>();
        public readonly List<Infectado> Especiales = new List<Infectado>();
        public readonly List<Usable> Usables = new List<Usable>();
        public HordaZombi Horda { get; private set; }
        public DirectorZombi Director { get; private set; }
        public FaseDelNivel Fase { get; private set; }
        public bool Automatico;               // el bot tambien maneja al jugador local
        public bool Preparado { get; private set; }
        public int Semilla { get; private set; }
        public float Tiempo { get; private set; }
        public float TiempoEnElTablero { get; private set; }
        public float Alarma { get; private set; }
        public int Derrotas { get; private set; }
        public int Reanimados { get; private set; }
        public int Bajas { get; private set; }
        public int Caidas { get; private set; }       // veces que alguien quedo caido (equilibrio)
        public bool PuntoDeControlDeEnergia { get; private set; }
        public readonly bool[] FusibleTomado = new bool[CantidadDeFusibles];
        public readonly int[] EnZocalo = { -1, -1, -1 };
        public readonly int[] Solucion = { 0, 1, 2 };

        public event Action<string> AlAvisar;          // cartel corto para el HUD
        public event Action<string> AlSonar;           // id de sonido
        public event Action<FaseDelNivel> AlCambiarDeFase;

        protected BotZombi[] bots;
        NavMeshDataInstance malla;
        readonly float[] sostenido = new float[4];
        readonly bool[] apretaba = new bool[4];
        readonly Usable[] usando = new Usable[4];
        readonly SupervivienteZombi[] atendiendo = new SupervivienteZombi[4];
        readonly List<Infectado> porRetirar = new List<Infectado>();
        readonly HashSet<Infectado> contadas = new HashSet<Infectado>();
        readonly bool[] botiquinUsado = new bool[16];
        float derrota, proximaOla;
        int especialesCreados;
        bool especialDelCamino;

        public int FusiblesJuntados { get { int n = 0; foreach (var f in FusibleTomado) if (f) n++; return n; } }
        public bool HayQueRefugiarse => Fase == FaseDelNivel.Refugiarse;
        public virtual bool HayPista => Fase == FaseDelNivel.Tablero && TiempoEnElTablero >= SegundosDePista;
        public virtual string TextoDePista => $"SURTIDORES: {Simbolos[Solucion[0]]} · COMISARIA: {Simbolos[Solucion[1]]} · CARTEL: {Simbolos[Solucion[2]]}";

        // ------------------------------------------------------------ lo que cambia cada capitulo
        public virtual int Capitulo => 1;
        public virtual string TituloDelCapitulo => HistoriaSalNegra.Capitulo;
        public virtual Toma[] Intro => HistoriaSalNegra.Intro;
        public virtual Toma[] Final => HistoriaSalNegra.Final;
        // Donde quedan parados los cuatro en la escena final.
        public virtual Vector3[] SitiosDelFinal => new[] { new Vector3(41.3f, 1.05f, 84.6f), new Vector3(43f, 1.05f, 84f), new Vector3(39.4f, 1.05f, 85.2f), new Vector3(44.2f, 1.05f, 85.6f) };
        protected virtual Bounds ZonaDeNavegacion => new Bounds(new Vector3(20f, 0f, 45f), new Vector3(140f, 12f, 140f));
        protected virtual bool DirectorActivo => Fase == FaseDelNivel.Fusibles || Fase == FaseDelNivel.Tablero;
        public float Cegado(int jugador) => cegado[jugador];
        // Equilibrio del capitulo (la supervivencia usa los suyos): golpe y paso de los infectados, tamano de las hordas y punteria de los bots.
        protected virtual float FuerzaDeInfectados => Capitulo == 1 ? 2.5f : 1.8f;
        protected virtual float PrisaDeInfectados => 1.3f;
        protected virtual float TamanoDeHordas => 2f;
        protected virtual float ErrorDeBots => Capitulo == 1 ? 9f : 7f;
        protected virtual float ReaccionDeBots => 0.7f;
        protected virtual float RafagaDeBots => 0.38f;        // fraccion de cada ciclo en la que disparan
        protected virtual float EmpujonesDeBots => 0.5f;      // probabilidad por segundo con uno encima

        public virtual void CrearEspecialAlAzar(System.Random azar, Vector3 donde)
        {
            if (azar.Next(3) == 0) CrearCampanero(donde); else CrearAnzuelo(donde);
        }

        // Adonde va un bot que no es el lider cuando el puzle lo necesita en otro puesto.
        // El bot que guia espera al que quedo lejos. A otra persona, un rato: puede estar en otra cosa.
        public const float LejosDelQueGuia = 14f, EsperaPorPersona = 20f;
        readonly float[] esperandoDesde = { -1f, -1f, -1f, -1f };
        protected bool HayQueEsperarA(SupervivienteZombi s, SupervivienteZombi quien)
        {
            if (!s.EnPie || s == quien) return false;
            if (Vector3.Distance(s.transform.position, quien.transform.position) <= LejosDelQueGuia) { esperandoDesde[s.Jugador] = -1f; return false; }
            if (!Puzle.EsDeOtraPersona(s)) return true;
            if (esperandoDesde[s.Jugador] < 0f || esperandoDesde[s.Jugador] > Tiempo) esperandoDesde[s.Jugador] = Tiempo;
            return Tiempo - esperandoDesde[s.Jugador] < EsperaPorPersona;
        }

        public virtual bool ObjetivoDeAyudante(SupervivienteZombi quien, out Vector3 destino, out float radio, out Vector3 mira)
        {
            destino = mira = default; radio = 0f;
            return false;
        }

        public virtual string TextoDelObjetivo()
        {
            switch (Fase)
            {
                case FaseDelNivel.Refugio: return "Abrí la puerta del refugio";
                case FaseDelNivel.Fusibles: return $"Buscá los fusibles ({FusiblesJuntados}/{CantidadDeFusibles}): casa de la calle, taller y minimercado";
                case FaseDelNivel.Tablero: return "Colocá los fusibles en el tablero según el esquema y bajá la palanca";
                case FaseDelNivel.Alarma: return $"¡Aguantá! La persiana de la comisaría sube en {Mathf.CeilToInt(SegundosDeAlarma - Alarma)} s";
                case FaseDelNivel.Refugiarse: return "Metanse todos en la comisaría y bajen la persiana";
                default: return "";
            }
        }

        // Animacion de actores durante las cinematicas ('k' de 0 a 1 dentro de la toma).
        public virtual void AnimarCinematica(bool final, int toma, float k)
        {
            if (!final) return;
            // Los que llegaron entran caminando desde la persiana hasta la radio.
            var sitios = SitiosDelFinal;
            float avance = toma > 0 ? 1f : Mathf.Clamp01(k * 1.25f);
            for (int i = 0; i < 4 && i < Supervivientes.Count; i++)
                Actor(i, Vector3.Lerp(sitios[i] + new Vector3(-1.5f, 0f, -3.6f), sitios[i], avance), avance < 1f ? (float?)null : 180f + (i - 1.5f) * 14f);
        }

        public virtual void FinDeCinematica(bool final) { }

        // Mueve a un superviviente como actor; sin rumbo mira hacia donde camina.
        protected void Actor(int i, Vector3 posicion, float? rumbo = null)
        {
            var s = Supervivientes[i];
            Vector3 d = posicion - s.transform.position; d.y = 0f;
            s.Teletransportar(posicion);
            if (rumbo.HasValue) s.transform.rotation = Quaternion.Euler(0f, rumbo.Value, 0f);
            else if (d.sqrMagnitude > 0.00001f) s.transform.rotation = Quaternion.LookRotation(d.normalized);
        }

        public void Preparar(int semilla)
        {
            if (Preparado) return;
            Preparado = true;
            Semilla = semilla;
            Infectado.Vivos.Clear();
            SP.Bestiario.CampoDePeligros.Limpiar();   // los de una arena anterior no viajan en la foto de este capitulo
            Hornear();
            Horda = new GameObject("Horda").AddComponent<HordaZombi>();
            Horda.transform.SetParent(transform, false);
            Horda.Objetivo = 0;
            for (int i = 0; i < 4; i++)
            {
                if (Reparto != null) { Sumar(Reparto(this, i)); continue; }
                var go = new GameObject("Superviviente_" + Nombres[i]);
                go.transform.SetParent(transform, false);
                go.transform.position = Salidas[i].position;
                var cc = go.AddComponent<CharacterController>();
                cc.height = 2f; cc.radius = 0.3f;
                var s = go.AddComponent<SupervivienteZombi>();
                s.Jugador = i; s.Nombre = Nombres[i]; s.SeLevantaSolo = false;
                s.Preparar();
                s.Teletransportar(Salidas[i].position);
                s.DarBotiquin();
                Sumar(s);
                go.AddComponent<CuerpoDeSuperviviente>().Armar(s, i);
            }
            for (int i = 0; i < 4 && Reparto == null; i++)
                for (int j = i + 1; j < 4; j++)
                    Physics.IgnoreCollision(Supervivientes[i].GetComponent<CharacterController>(), Supervivientes[j].GetComponent<CharacterController>());
            bots = new BotZombi[4];
            for (int i = 0; i < 4; i++) bots[i] = NuevoBot(i, semilla + 100 + i);
            Director = new DirectorZombi(this, semilla) { Tamano = TamanoDeHordas };
            SP.Adaptativa.MedidorDeDesempeno.Anotar(this);
            PrepararCapitulo(new System.Random(semilla));
            CrearUsables();
            Encender(false);
            Fase = FaseDelNivel.Refugio;
        }

        protected virtual void PrepararCapitulo(System.Random azar)
        {
            for (int i = CantidadDeFusibles - 1; i > 0; i--) { int j = azar.Next(i + 1); (Solucion[i], Solucion[j]) = (Solucion[j], Solucion[i]); }
            // Que el esquema nunca sea el orden trivial.
            if (Solucion[0] == 0 && Solucion[1] == 1) (Solucion[0], Solucion[1]) = (1, 0);
            PintarEsquema();
        }

        BotZombi NuevoBot(int i, int semilla) => new BotZombi(this, Supervivientes[i], semilla) { Error = ErrorDeBots, TiempoDeReaccion = ReaccionDeBots, Rafaga = RafagaDeBots, Empujones = EmpujonesDeBots };

        void Hornear()
        {
            var fuentes = new List<NavMeshBuildSource>();
            Physics.SyncTransforms();
            NavMeshBuilder.CollectSources(Arena, ~0, NavMeshCollectGeometry.PhysicsColliders, 0, new List<NavMeshBuildMarkup>(), fuentes);
            var datos = NavMeshBuilder.BuildNavMeshData(NavMesh.GetSettingsByID(0), fuentes, ZonaDeNavegacion, Vector3.zero, Quaternion.identity);
            if (malla.valid) malla.Remove();
            malla = NavMesh.AddNavMeshData(datos);
            foreach (var s in Supervivientes) if (s.EsSoldado) s.Cuerpo.Brain.ReactivarNavegacion();   // el camino viejo se fue con la malla
        }

        public void Desarmar()
        {
            if (malla.valid) malla.Remove();
        }

        void OnDestroy() => Desarmar();

        // ------------------------------------------------------------ usables
        protected virtual void CrearUsables()
        {
            Usables.Clear();
            Usables.Add(new Usable
            {
                Donde = () => PuertaInicio.transform.position, Radio = 2.4f,
                Disponible = s => Fase == FaseDelNivel.Refugio,
                Texto = s => "[E] Abrir la puerta y salir",
                Accion = s => { Abrir(PuertaInicio, true); Cambiar(FaseDelNivel.Fusibles); }
            });
            for (int i = 0; i < CantidadDeFusibles; i++)
            {
                int k = i;
                Usables.Add(new Usable
                {
                    Donde = () => Fusibles[k].position,
                    Disponible = s => !FusibleTomado[k] && Fase != FaseDelNivel.Refugio,
                    Texto = s => "[E] Juntar el fusible " + Simbolos[k],
                    Accion = s => TomarFusible(k)
                });
                Usables.Add(new Usable
                {
                    Donde = () => Zocalos[k].position, Radio = 1.6f,
                    Disponible = s => (Fase == FaseDelNivel.Tablero || Fase == FaseDelNivel.Fusibles) && FusiblesJuntados > 0,
                    Texto = s => $"[E] Zocalo {Circuitos[k]}: cambiar fusible",
                    Accion = s => Rotar(k)
                });
            }
            Usables.Add(new Usable
            {
                Donde = () => Palanca.position, Radio = 1.7f, Sostener = 1f,
                Disponible = s => Fase == FaseDelNivel.Tablero,
                Texto = s => "Mantené [E] para bajar la palanca",
                Accion = s => BajarPalanca()
            });
            CrearUsablesComunes();
            CrearBotonDeCierre();
        }

        protected void CrearBotonDeCierre()
        {
            Usables.Add(new Usable
            {
                Donde = () => BotonDeCierre.position, Radio = 2f,
                Disponible = s => Fase == FaseDelNivel.Refugiarse && EnElRefugio(s.transform.position) && TodosAdentro(),
                Texto = s => "[E] Bajar la persiana",
                Accion = s => TerminarCapitulo()
            });
        }

        // Municion, botiquines y rescate: iguales en todos los capitulos.
        protected void CrearUsablesComunes()
        {
            foreach (var m in Municiones)
            {
                var t = m;
                Usables.Add(new Usable { Donde = () => t.position, Disponible = s => s.Reserva < SupervivienteZombi.ReservaMaxima, Texto = s => "[E] Municion", Accion = s => { s.DarMunicion(); Sonar("arma"); } });
            }
            for (int i = 0; i < Botiquines.Length; i++)
            {
                int k = i;
                Usables.Add(new Usable
                {
                    Donde = () => Botiquines[k].position,
                    Disponible = s => !botiquinUsado[k] && (s.EsSoldado ? HayHeridosCerca(s) : s.Botiquines == 0),
                    Texto = s => s.EsSoldado ? "[E] Botiquín: cura a los que están cerca" : "[E] Botiquin ([Q] para curarte)",
                    Accion = s => { if (s.EsSoldado ? CurarCerca(s) : s.DarBotiquin()) { botiquinUsado[k] = true; Botiquines[k].gameObject.SetActive(false); Sonar("arma"); } }
                });
            }
            Usables.Add(new Usable
            {
                Donde = () => Rescate.position, Sostener = 2f,
                Disponible = s => HayMuertos(),
                Texto = s => "Mantené [E] para rescatar a los que faltan",
                Accion = s => Rescatar()
            });
        }

        protected void TerminarCapitulo()
        {
            Abrir(PuertaRefugio, false);
            Director.Activo = false; Horda.RetirarTodos(); RetirarEspeciales();
            ModoZombi.CompletarCapitulo(Capitulo);
            GuardadoZombi.GuardarFin(this);
            Cambiar(FaseDelNivel.Completado);
        }

        public void TomarFusible(int k)
        {
            if (FusibleTomado[k]) return;
            FusibleTomado[k] = true;
            Fusibles[k].gameObject.SetActive(false);
            Sonar("arma");
            Avisar($"Fusible {Simbolos[k]} ({FusiblesJuntados}/{CantidadDeFusibles})");
            if (Fase == FaseDelNivel.Fusibles && FusiblesJuntados == CantidadDeFusibles) Cambiar(FaseDelNivel.Tablero);
            if (FusiblesJuntados == 2) Director.Horda(6);
        }

        // vacio -> cada fusible libre (juntado y que no este en otro zocalo) -> vacio.
        public void Rotar(int zocalo)
        {
            int v = EnZocalo[zocalo];
            do v++;
            while (v < CantidadDeFusibles && (!FusibleTomado[v] || ZocaloDe(v) >= 0));
            EnZocalo[zocalo] = v < CantidadDeFusibles ? v : -1;
            PintarZocalo(zocalo);
            Sonar("clic");
        }

        public int ZocaloDe(int fusible)
        {
            for (int i = 0; i < CantidadDeFusibles; i++) if (EnZocalo[i] == fusible) return i;
            return -1;
        }

        public bool TableroCorrecto()
        {
            for (int i = 0; i < CantidadDeFusibles; i++) if (EnZocalo[i] != Solucion[i]) return false;
            return true;
        }

        public bool BajarPalanca()
        {
            if (Fase != FaseDelNivel.Tablero) return false;
            if (!TableroCorrecto())
            {
                Sonar("chispa");
                Avisar("¡Cortocircuito! Mirá el esquema de la pared");
                Director.Horda(5);
                return false;
            }
            PuntoDeControlDeEnergia = true;
            Encender(true);
            Cambiar(FaseDelNivel.Alarma);
            Alarma = 0f; proximaOla = 1f;
            Sonar("energia");
            Avisar("Volvio la luz... y salto la alarma del surtidor");
            return true;
        }

        // Atajo de pruebas: junta los fusibles, los coloca y baja la palanca.
        public virtual void ForzarPuzle()
        {
            if (Fase == FaseDelNivel.Refugio) { Abrir(PuertaInicio, true); Cambiar(FaseDelNivel.Fusibles); }
            for (int i = 0; i < CantidadDeFusibles; i++) TomarFusible(i);
            for (int i = 0; i < CantidadDeFusibles; i++) { EnZocalo[i] = Solucion[i]; PintarZocalo(i); }
            BajarPalanca();
        }

        // ------------------------------------------------------------ puzle: dibujo
        public static void DibujarSimbolo(Transform padre, int simbolo, float lado)
        {
            var color = simbolo == 0 ? new Color(1f, 0.35f, 0.15f) : simbolo == 1 ? new Color(0.2f, 0.75f, 1f) : new Color(0.6f, 1f, 0.3f);
            var mat = SP.Enemigos.KitDeEnemigo.Material("fusible_" + simbolo, color, 0.5f, 0f, color * 0.9f);
            var malla = simbolo == 0 ? SP.Enemigos.MallaProcedural.TroncoDeCono(lado * 0.62f, lado * 0.62f, 0.05f, 3)
                : simbolo == 1 ? SP.Enemigos.MallaProcedural.TroncoDeCono(lado * 0.5f, lado * 0.5f, 0.05f, 20)
                : SP.Enemigos.MallaProcedural.Caja(new Vector3(lado * 0.82f, 0.05f, lado * 0.82f));
            // acostadas en el plano XY local, mirando a -Z
            SP.Enemigos.KitDeEnemigo.Pieza(padre, "Simbolo", malla, mat, Vector3.zero, new Vector3(-90f, 0f, 0f));
        }

        void PintarZocalo(int k)
        {
            var z = Zocalos[k];
            var viejo = z.childCount > 0 ? z.GetChild(z.childCount - 1) : null;
            if (viejo != null && viejo.name == "Puesto") { viejo.gameObject.SetActive(false); Destruir(viejo.gameObject); }
            if (EnZocalo[k] < 0) return;
            var t = SP.Enemigos.KitDeEnemigo.Nodo(z, "Puesto", new Vector3(0f, 0f, -0.08f));
            DibujarSimbolo(t, EnZocalo[k], 0.3f);
        }

        void PintarEsquema()
        {
            // Una fila por circuito: el nombre ya esta en la pared, aca va el simbolo que le toca.
            for (int i = 0; i < CantidadDeFusibles; i++)
            {
                var t = SP.Enemigos.KitDeEnemigo.Nodo(Esquema, "Fila" + i, new Vector3(0.65f, 0.45f - 0.45f * i, -0.04f));
                DibujarSimbolo(t, Solucion[i], 0.3f);
            }
        }

        static void Destruir(GameObject go)
        {
            if (Application.isPlaying) Destroy(go); else DestroyImmediate(go);
        }

        protected void Encender(bool si)
        {
            if (LucesDeEnergia != null) foreach (var l in LucesDeEnergia) l.enabled = si;
            if (CartelesDeEnergia != null)
            {
                var bloque = new MaterialPropertyBlock();
                bloque.SetColor("_EmissionColor", si ? new Color(2.2f, 1.6f, 0.5f) : Color.black);
                foreach (var r in CartelesDeEnergia) r.SetPropertyBlock(bloque);
            }
        }

        public void Abrir(PuertaZombi puerta, bool abrir)
        {
            if (puerta.Abierta == abrir) return;
            puerta.Poner(abrir);
            Hornear();
            Sonar("puerta");
        }

        protected void Cambiar(FaseDelNivel f)
        {
            Fase = f;
            if (f == FaseDelNivel.Tablero) TiempoEnElTablero = 0f;
            AlCambiarDeFase?.Invoke(f);
        }

        public void Avisar(string s) { SP.Sonido.VocesGrabadas.Decir(s); AlAvisar?.Invoke(s); }
        public void Sonar(string id) => AlSonar?.Invoke(id);

        // ------------------------------------------------------------ infectados
        public InfectadoCampanero CrearCampanero(Vector3 p)
        {
            var i = Infectado.Crear<InfectadoCampanero>(transform, 500 + especialesCreados++, "Campanero");
            i.AlGritar = c => { Sonar("grito"); Avisar("¡El Campanero llamo a la horda!"); Director.Horda(12); };
            i.Aparecer(p); Especiales.Add(i);
            return i;
        }

        public InfectadoAnzuelo CrearAnzuelo(Vector3 p)
        {
            var i = Infectado.Crear<InfectadoAnzuelo>(transform, 500 + especialesCreados++, "Anzuelo");
            i.AlLanzar = a => { Sonar("cable"); Avisar($"¡El Anzuelo agarro a {a.Presa.Nombre}!"); };
            i.Aparecer(p); Especiales.Add(i);
            return i;
        }

        public InfectadoZancudo CrearZancudo(Vector3 p)
        {
            var i = Infectado.Crear<InfectadoZancudo>(transform, 500 + especialesCreados++, "Zancudo");
            i.AlClavar = z => { Sonar("salto"); Avisar($"¡El Zancudo inmovilizo a {z.Presa.Nombre}! Empujalo"); };
            i.Aparecer(p); Especiales.Add(i);
            return i;
        }

        public InfectadoOdre CrearOdre(Vector3 p)
        {
            var i = Infectado.Crear<InfectadoOdre>(transform, 500 + especialesCreados++, "Odre");
            i.AlReventar = Reventar;
            i.Aparecer(p); Especiales.Add(i);
            return i;
        }

        readonly float[] cegado = new float[4];

        // El Odre revienta: ciega y lastima a los que estan cerca y a la vista, y la salmuera atrae a la horda.
        protected virtual void Reventar(InfectadoOdre odre)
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
            if (!alcanzo) return;
            Avisar("¡El Odre revento! La salmuera atrae a la horda");
            Director.Horda(8);
        }

        public int EspecialesVivos()
        {
            int n = 0;
            foreach (var e in Especiales) if (e.Salud.IsAlive && !e.Ignorable) n++;
            return n;
        }

        protected void RetirarEspeciales()
        {
            foreach (var e in Especiales) { e.Retirar(); if (!SP.Vida.Plaga.PlagaEnJuego.Enterrar(e)) Destruir(e.gameObject); }
            Especiales.Clear();
        }

        const float OidoDelInfectado = 18f;
        void Ruido(SupervivienteZombi s, Vector3 desde, Vector3 hasta)
        {
            var vivos = Infectado.Vivos;
            for (int i = 0; i < vivos.Count; i++)
                if (!vivos[i].Alerta && SP.Ambiente.Oido.Llega(vivos[i].transform.position, desde, OidoDelInfectado) && !(vivos[i] is InfectadoCampanero)) vivos[i].Alerta = true;
        }

        protected void Sembrar()
        {
            foreach (var t in Errantes)
            {
                var i = Horda.Aparecer(t.position);
                if (i != null) { i.Alerta = false; i.transform.rotation = t.rotation; }
            }
        }

        // ------------------------------------------------------------ consultas
        public float Flujo(Vector3 p)
        {
            float mejor = float.MaxValue, flujo = 0f, acumulado = 0f;
            for (int i = 0; i + 1 < Recorrido.Length; i++)
            {
                Vector3 a = Recorrido[i], ab = Recorrido[i + 1] - a;
                float largo = ab.magnitude;
                float k = Mathf.Clamp01(Vector3.Dot(p - a, ab) / (largo * largo));
                Vector3 d = p - (a + ab * k); d.y = 0f;
                if (d.sqrMagnitude < mejor) { mejor = d.sqrMagnitude; flujo = acumulado + largo * k; }
                acumulado += largo;
            }
            return flujo;
        }

        public float FlujoDelEquipo()
        {
            var l = Lider();
            return l != null ? Flujo(l.transform.position) : 0f;
        }

        public bool EnElRefugio(Vector3 p) => AdentroDelRefugio(new EstadoDeRed.Punto(p).Valor);   // en cm, como viaja por la red

        bool AdentroDelRefugio(Vector3 p) =>
            Mathf.Abs(p.x - CentroDelRefugio.x) <= TamanoDelRefugio.x * 0.5f && Mathf.Abs(p.z - CentroDelRefugio.z) <= TamanoDelRefugio.z * 0.5f;

        public virtual Vector3 LugarEnElRefugio(int k) => CentroDelRefugio + new Vector3(-2.4f + 1.6f * k, 0f, 1.5f);

        // El jugador local si esta en pie; si no, el primer superviviente en pie.
        public SupervivienteZombi Lider()
        {
            foreach (var s in Supervivientes) if (s.EnPie) return s;
            return null;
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
            for (int i = 0; i < 4; i++) if (i != yo.Jugador && atendiendo[i] == caido) return true;
            return false;
        }

        protected bool HayMuertos()
        {
            foreach (var s in Supervivientes) if (!s.Vivo) return true;
            return false;
        }

        public bool TodosAdentro()
        {
            foreach (var s in Supervivientes) if (s.Vivo && (!s.EnPie || !EnElRefugio(s.transform.position))) return false;
            return true;
        }

        protected void Rescatar()
        {
            foreach (var s in Supervivientes) if (!s.Vivo) { s.Reponer(Rescate.position + Vector3.up * 1.05f, SupervivienteZombi.VidaAlReanimar); Avisar(s.Nombre + " volvio al grupo"); }
        }

        // A donde va el lider automatico.
        public virtual bool Objetivo(SupervivienteZombi quien, out Vector3 destino, out bool usar, out float radio, out bool sostener, out Vector3 mira)
        {
            mira = quien.transform.position + quien.transform.forward;
            destino = quien.transform.position; usar = true; radio = 1.3f; sostener = false;
            if (HayMuertos() && Vector3.Distance(quien.transform.position, Rescate.position) < 25f) { destino = Rescate.position; sostener = true; return true; }
            // Esperar al grupo en el camino.
            if (Fase != FaseDelNivel.Refugiarse)
                foreach (var s in Supervivientes)
                    if (HayQueEsperarA(s, quien)) return false;
            switch (Fase)
            {
                case FaseDelNivel.Refugio: destino = PuertaInicio.transform.position - Vector3.forward * 1.2f; return true;
                case FaseDelNivel.Fusibles:
                    for (int i = 0; i < CantidadDeFusibles; i++) if (!FusibleTomado[i]) { destino = Fusibles[i].position; return true; }
                    return false;
                case FaseDelNivel.Tablero:
                    for (int i = 0; i < CantidadDeFusibles; i++)
                    {
                        if (EnZocalo[i] == Solucion[i]) continue;
                        int donde = ZocaloDe(Solucion[i]);   // si el que hace falta esta puesto en otro zocalo, primero se lo saca de ahi
                        var z = Zocalos[donde >= 0 ? donde : i];
                        destino = z.position - z.forward * 0.9f; mira = z.position; radio = 0.3f; return true;
                    }
                    destino = Palanca.position - Palanca.forward * 0.9f; mira = Palanca.position; radio = 0.4f; sostener = true; return true;
                case FaseDelNivel.Alarma: destino = PuertaRefugio.transform.position - Vector3.forward * 6f; usar = false; radio = 2f; return true;
                case FaseDelNivel.Refugiarse:
                    destino = BotonDeCierre.position; radio = 1.5f;
                    usar = TodosAdentro();
                    if (!EnElRefugio(quien.transform.position)) { destino = LugarEnElRefugio(0); usar = false; }
                    return true;
                default: return false;
            }
        }

        // ------------------------------------------------------------ avance
        public void Paso(float dt)
        {
            if (!Preparado || !Sesion.TengoAutoridad) return;
            PuertaInicio.Paso(dt); PuertaRefugio.Paso(dt);
            if (Fase == FaseDelNivel.Completado) return;
            if (!Application.isPlaying) Physics.SyncTransforms();
            if (Fase == FaseDelNivel.Derrota)
            {
                if (DerrotaFinal) return;   // el capitulo termino: lo cierra quien lo dirige (SalNegraDirector)
                derrota += dt;
                if (derrota >= SegundosDeDerrota) VolverAlPuntoDeControl();
                return;
            }
            Tiempo += dt;
            // Guia el primero en pie: en la partida automatica, o cuando quien juega murio (si no, los bots se quedaban esperandolo).
            var guia = Automatico || !Supervivientes[0].Vivo ? Lider() : null;
            for (int i = 0; i < 4; i++)
            {
                cegado[i] = Salmuera.Secar(cegado[i], dt, i);
                if (Manejo != null) Sesion.Actual.EnviarComando(i, Manejo.Comandar(i, bots[i], dt));
                else if ((i > 0 || Automatico) && !Sesion.Actual.EsRemoto(i)) Sesion.Actual.EnviarComando(i, bots[i].Comando(dt, Supervivientes[i] == guia));
            }
            for (int i = 0; i < 4; i++)
            {
                var s = Supervivientes[i];
                if (i > 0 && s.Reserva < 60 && !s.EsSoldado && !Sesion.Actual.EsRemoto(i)) s.DarMunicion();   // los bots no se quedan sin balas
                // La linterna de una persona remota viaja en su comando.
                if (Sesion.Actual.EsRemoto(i) && Sesion.Actual.TryComando(i, out var remoto)) s.Linterna = !remoto.SinLuz;
                var antes = s.Estado;
                s.Paso(dt);
                if (s.EsSoldado && antes == EstadoDeSuperviviente.Caido && s.EnPie) { Reanimados++; Avisar(s.Nombre + " volvio a ponerse en pie"); Sonar("reanimar"); }
                if (s.Estado != antes && s.Estado == EstadoDeSuperviviente.Caido) { Caidas++; Avisar(s.Nombre + " cayo"); Sonar("caida"); }
                if (s.Estado != antes && s.Estado == EstadoDeSuperviviente.Muerto) Avisar(s.Nombre + " murio");
            }
            for (int i = 0; i < 4; i++) Interactuar(Supervivientes[i], dt);
            Horda.Paso(dt);
            porRetirar.Clear();
            foreach (var e in Especiales) { e.Paso(dt, Supervivientes); if (e.Muerto > HordaZombi.SegundosDeCuerpoEnElPiso) porRetirar.Add(e); }
            foreach (var e in porRetirar) { e.Retirar(); Especiales.Remove(e); contadas.Remove(e); if (!SP.Vida.Plaga.PlagaEnJuego.Enterrar(e)) Destruir(e.gameObject); }
            SP.Bestiario.BestiarioEnCampana.Paso(this, dt);   // apagado de fabrica
            SP.Vida.Plaga.PlagaEnJuego.Capitulo(this, dt);   // [vida-zombis] apagada de fabrica
            var vivos = Infectado.Vivos;
            for (int i = 0; i < vivos.Count; i++)
            {
                if (vivos[i].Salud.IsAlive) contadas.Remove(vivos[i]);
                else if (contadas.Add(vivos[i])) { Bajas++; Director.SumarBaja(vivos[i].transform.position); }
            }
            foreach (var i in vivos) { i.Fuerza = FuerzaDeInfectados; i.Prisa = PrisaDeInfectados; }
            Director.Activo = DirectorActivo;
            Director.Paso(dt);
            AvanzarFase(dt);
            if (Lider() == null) { Derrotas++; derrota = 0f; Cambiar(FaseDelNivel.Derrota); Avisar("El grupo cayo"); }
        }

        protected virtual void AvanzarFase(float dt)
        {
            if (Fase == FaseDelNivel.Fusibles || Fase == FaseDelNivel.Tablero)
            {
                if (!especialDelCamino && FlujoDelEquipo() > 30f) { especialDelCamino = true; CrearAnzuelo(PuntoAnzuelo.position); }
            }
            if (Fase == FaseDelNivel.Tablero)
            {
                bool antes = HayPista;
                TiempoEnElTablero += dt;
                if (!antes && HayPista) Avisar("PISTA: " + TextoDePista);
            }
            if (Fase == FaseDelNivel.Alarma)
            {
                Alarma += dt;
                proximaOla -= dt;
                if (proximaOla <= 0f) { Director.Horda(10); proximaOla = 8f; }
                if (Alarma >= SegundosDeAlarma) { Abrir(PuertaRefugio, true); Cambiar(FaseDelNivel.Refugiarse); Avisar("¡La persiana de la comisaria esta abierta! Adentro"); }
            }
        }

        public virtual void Empezar()
        {
            Sembrar();
            CrearCampanero(PuntoCampanero.position);
        }

        // Con la escuadra de campana, que caiga el grupo entero es perder el capitulo: la fase Derrota queda fija y el director muestra la derrota.
        // REINTENTAR vuelve al ultimo punto de control (RetomarEn). Sin esto (cooperativo clasico y en red) el grupo vuelve solo a los 4 s.
        public bool DerrotaFinal;

        // Puntos de control ya ganados: en el capitulo 1, la energia; en los de puzles, las etapas superadas.
        public virtual int PuntoAlcanzado => PuntoDeControlDeEnergia ? 1 : 0;

        // Capitulo recien cargado tras REINTENTAR: se dan por resueltos los puzles anteriores a ese punto y el grupo aparece ahi, como al volver solo.
        public void RetomarEn(int punto)
        {
            if (punto <= 0) return;
            for (int i = 0; i < 16 && PuntoAlcanzado < punto && Fase != FaseDelNivel.Completado; i++) ForzarPuzle();
            VolverAlPuntoDeControl();
        }

        public virtual void VolverAlPuntoDeControl()
        {
            Horda.RetirarTodos(); RetirarEspeciales(); contadas.Clear(); Director.Reiniciar();
            derrota = 0f;
            Vector3 desde = PuntoDeControlDeEnergia ? Palanca.position - Palanca.forward * 2.5f : Salidas[0].position;
            for (int i = 0; i < 4; i++)
                Supervivientes[i].Reponer(PuntoDeControlDeEnergia ? new Vector3(desde.x - 1.5f + i, 1.05f, desde.z) : Salidas[i].position, 70);
            for (int i = 0; i < 4; i++) { usando[i] = null; atendiendo[i] = null; bots[i] = NuevoBot(i, Semilla + 200 + i + Derrotas * 4); }
            if (PuntoDeControlDeEnergia) { Abrir(PuertaRefugio, false); Cambiar(FaseDelNivel.Alarma); Alarma = 0f; proximaOla = 3f; return; }
            Abrir(PuertaInicio, false);
            for (int i = 0; i < CantidadDeFusibles; i++) { FusibleTomado[i] = false; Fusibles[i].gameObject.SetActive(true); EnZocalo[i] = -1; PintarZocalo(i); }
            especialDelCamino = false;
            Cambiar(FaseDelNivel.Refugio);
            Empezar();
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
                // Entre varios cercanos gana el que se esta mirando.
                float puntaje = m - (m > 0.01f ? Vector3.Dot(d / m, s.transform.forward) : 0f) * 0.8f;
                if (puntaje < md) { md = puntaje; mejor = u; }
            }
            return mejor;
        }

        // Vuelve a poner al grupo en pie en el punto de control (parte comun).
        protected void ReponerGrupo(Vector3 donde, bool enFila)
        {
            Horda.RetirarTodos(); RetirarEspeciales(); contadas.Clear(); Director.Reiniciar();
            derrota = 0f;
            System.Array.Clear(cegado, 0, 4);
            for (int i = 0; i < 4; i++) Supervivientes[i].Reponer(enFila ? donde + new Vector3(-1.5f + i, 0f, 0f) : Salidas[i].position, 70);
            for (int i = 0; i < 4; i++) { usando[i] = null; atendiendo[i] = null; bots[i] = NuevoBot(i, Semilla + 200 + i + Derrotas * 4); }
        }

        public SupervivienteZombi ParaReanimar(SupervivienteZombi s)
        {
            var c = CaidoMasCercano(s);
            return c != null && Vector3.Distance(c.transform.position, s.transform.position) <= 2.2f ? c : null;
        }

        public virtual float Progreso(int jugador)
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
                if (caido.Reanimar(dt) && !caido.EsSoldado) { Reanimados++; Avisar($"{s.Nombre} reanimo a {caido.Nombre}"); Sonar("reanimar"); atendiendo[k] = null; }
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
