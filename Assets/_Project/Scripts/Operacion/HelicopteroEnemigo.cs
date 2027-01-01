using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Presentation;
using SP.Vehicles;

namespace SP.Operacion
{
    // WP9b (#097/#073): el helicoptero enemigo HALCON de la carrera. NO es el Helicoptero de la extraccion (ese tiene un singleton estatico y su propio
    // guion): es un Vehicle (vida 900, el canon y la metralleta del tanque le pegan por el camino de siempre) con este componente encima.
    //   * Entra a los 25 s de carrera, orbita al tanque a 45 m de radio y 18..24 m de altura a 25 m/s.
    //   * Cada 8 s hace una PASADA: 1,2 s antes marca tres circulos rojos sobre la ruta por delante del tanque (AnilloDeAviso) y suelta tres cohetes
    //     lentos (CoheteDeAviso, 80 de dano en el centro: ~60 al tanque). Entre pasadas, rafagas de metralleta de 6 por bala.
    //   * Al morir cae en espiral y explota en el aire; suma al conteo de destruidos del director.
    // Se instancia desde una plantilla inactiva de la escena (HelicopteroEnemigo.Iniciar), una vez por helicoptero.
    public class HelicopteroEnemigo : MonoBehaviour
    {
        public const string Nombre = "HALCON";
        public const float SegundoDeEntrada = 60f, RadioDeOrbita = 45f, AlturaMinima = 18f, AlturaMaxima = 24f, VelocidadDeVuelo = 25f;
        public const float SegundosEntrePasadas = 8f, SegundosDeAvisoDePasada = 1.2f, SeparacionDeCohetes = 7f;
        public const int CohetesPorPasada = 3, DanoDeCohete = 40, DanoDeMetralla = 3;   // 2026-11-13: "los helicopteros hagan la mitad de dano" (metralla 6 -> 3, cohete 80 -> 40)
        public const float SegundosEntreBalas = 0.16f, RafagaNormal = 0.7f, RafagaSuspendido = 1.5f, DispersionDeMetralla = 0.08f;   // y "reduce todo lo que puedas": menos cadencia (0,10 -> 0,16 s), rafagas mas cortas, pausas mas largas y mas dispersion
        public const float RadioDeCohete = 4.5f, AlcanceDeMetralla = 70f;

        public const float FactorDeVueloEnLaAzotea = 0.4f, SuspensionMinima = 4f, SuspensionMaxima = 8f;

        // Bug #033 (2026-12-14): el HALCON de la azotea (el de ancla) tiene 3 estados que se repiten, cada uno entre 6 y 12 s:
        //   1) RECARGANDO: quieto; se le iluminan los laterales: dispararles ahi le saca MUCHA vida (FactorDePuntoDebil); no dispara.
        //   2) METRALLETA: movimiento lento disparando con la metralleta.
        //   3) CANON: dura 6 s y lanza 3 proyectiles de tanque pesados (uno cada 1,5 s) contra el blanco.
        public enum Fase { Recargando, Metralleta, Canon }
        public const float FaseMinima = 6f, FaseMaxima = 12f, DuracionDelCanon = 6f, SegundosEntreCanonazos = 1.5f;
        public const int ProyectilesDeCanon = 3, DanoDeCanon = 70;
        public const float RadioDelCanon = 3.5f, FactorDePuntoDebil = 10f, FraccionMinimaPorLateral = 0.25f;
        public Fase FaseActual { get; private set; } = Fase.Recargando;
        public int CambiosDeFase { get; private set; }
        public int CanonazosDisparados { get; private set; }
        public float FinDeFase => finDeFase;
        public float SegundosDeLaFase { get; private set; }
        public bool PuntosDebilesActivos => ancla != null && Situacion == Estado.Orbitando && FaseActual == Fase.Recargando && !Derribado;
        float finDeFase, proximoCanonazo; int canonazosDeLaFase;
        PuntoDebilDelHalcon[] puntosDebiles; Material matDebil;
        /// Pruebas: fuerza el estado (y su duracion) sin esperar.
        public void ForzarFase(Fase f, float segundos = -1f) { EntrarEnFase(f, segundos); }
        float proximaSuspension, suspendidoHasta;
        public bool Suspendido { get; private set; }
        public int Suspensiones { get; private set; }

        public enum Estado { Dormido, Entrando, Orbitando, Cinematica, Cayendo, Muerto, Desplegando }

        public static HelicopteroEnemigo Instancia { get; private set; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { Instancia = null; Creados = 0; }
        public static int Creados { get; private set; }

        public Vehicle Vehiculo { get; private set; }
        public Estado Situacion { get; private set; } = Estado.Dormido;
        public int Pasadas { get; private set; }
        public int CohetesSoltados { get; private set; }
        public int BalasDeMetralla { get; private set; }
        public float Fraccion01 => Vehiculo != null && Vehiculo.Health != null ? Vehiculo.Health.Current / (float)Vehiculo.Health.MaxHealth : 0f;
        public bool Derribado => Situacion == Estado.Cayendo || Situacion == Estado.Muerto || (Vehiculo != null && Vehiculo.IsDestroyed);
        public float Altura => transform.position.y;
        public float VelocidadActual { get; private set; }
        public IReadOnlyList<float> InstantesDeAviso => instantesDeAviso;
        public event System.Action AlDerribarse;

        Vehicle tanque;
        Transform ancla;   // #272: helicoptero de asalto del centro de datos: orbita este punto en vez de un tanque
        public bool DeAsalto => ancla != null;
        VehicleMotor motorTanque;
        Transform rotorPrincipal, rotorCola;
        float angulo, proximaPasada, proximaRafaga, rafagaHasta, pausaHasta, proximoTiroMg, tCaida, giroCaida;
        float anguloDeEntrada;
        bool avisando; float avisoDesde;
        readonly List<float> instantesDeAviso = new List<float>();
        Vector3 velocidadCaida;
        Vector3 posCine; Quaternion rotCine; bool cineFija;

        // Clona la plantilla (inactiva) en el aire, a "distancia" m por detras-izquierda del tanque, y empieza la entrada.
        public static HelicopteroEnemigo Iniciar(Transform plantilla, Vehicle tanque, float distanciaDeEntrada = 160f)
        {
            if (plantilla == null || tanque == null) return null;
            var go = Instantiate(plantilla.gameObject, plantilla.parent);
            go.name = "Halcon_Enemigo_" + (++Creados);
            var fwd = tanque.transform.forward; fwd.y = 0f; fwd.Normalize();
            var lado = new Vector3(fwd.z, 0f, -fwd.x);
            var pos = tanque.transform.position - fwd * distanciaDeEntrada * 0.5f + lado * distanciaDeEntrada * 0.7f;
            pos.y = AlturaMaxima + 10f;
            go.transform.position = pos;
            go.SetActive(true);
            var h = go.GetComponent<HelicopteroEnemigo>();
            h.Armar(tanque);
            return h;
        }

        // #272: helicoptero de asalto contra el centro de datos. Entra desde lejos, orbita la computadora (el ancla) y ametralla a los soldados
        // propios; el Vehicle tiene vida reducida y se lo derriba a tiros desde lejos (torretas aliadas, fusiles, el tanque).
        public const int MultiplicadorDeJefe = 5; public const float FactorDeResistencia = 0.6f; bool jefeAplicado;
        // Ronda 13 (T2): una EXPLOSION (cohete) le pega x1,6 (en vez de x0,6): el helicoptero jefe muere con 4-5 cohetes. Las balas siguen al 60 %.
        public const float FactorVsExplosivo = 1.6f;
        public const int VidaDeAsalto = 320 * MultiplicadorDeJefe;
        public static HelicopteroEnemigo IniciarSobre(Transform plantilla, Transform punto, float anguloGrados, float distanciaDeEntrada = 150f)
        {
            if (plantilla == null || punto == null) return null;
            var go = Instantiate(plantilla.gameObject, plantilla.parent);
            go.name = "Halcon_Asalto_" + (++Creados);
            var dir = new Vector3(Mathf.Cos(anguloGrados * Mathf.Deg2Rad), 0f, Mathf.Sin(anguloGrados * Mathf.Deg2Rad));
            var pos = punto.position + dir * distanciaDeEntrada;
            pos.y = AlturaMaxima + 10f;
            go.transform.position = pos;
            go.SetActive(true);
            var h = go.GetComponent<HelicopteroEnemigo>();
            if (h == null) { Destroy(go); return null; }
            h.Armar(null, punto);
            if (h.Vehiculo != null && h.Vehiculo.Health != null) h.Vehiculo.Health.Initialize(-1, VidaDeAsalto);
            return h;
        }

        // ---- Bug #321: helicoptero de DESPLIEGUE ----
        // "Quiero ver helicopteros enemigos que se acercan para soltar enemigos en cuerdas y que luego vengan a atacarme, que sea frenetico."
        // Vuela hasta un punto de la ruta del tanque, queda suspendido a 10 m, cuelga dos cuerdas y baja a N soldados por ellas (uno cada 0,6 s);
        // al terminar recoge las cuerdas y pasa a lo de siempre: orbita al tanque y lo ametralla. Vida reducida (VidaDeAsalto): se lo derriba.
        public const float AlturaDeDespliegue = 10f, SegundosEntreSoldados = 0.6f, VelocidadDeDescenso = 7f;
        public bool EsDeDespliegue { get; private set; }
        public int SoldadosBajados { get; private set; }
        public int SoldadosPedidos { get; private set; }
        public bool SogasColgadas { get; private set; }
        public Vector3 PuntoDeDespliegue { get; private set; }
        GameObject plantillaSoldado; System.Action<Soldier> alBajar;
        float proximoSoldado, tFinDeDespliegue; LineRenderer[] sogas;
        readonly List<Soldier> bajando = new List<Soldier>();
        readonly List<Soldier> entregados = new List<Soldier>();
        public IReadOnlyList<Soldier> SoldadosDelDespliegue => entregados;

        public static HelicopteroEnemigo IniciarDespliegue(Transform plantillaHeli, Vehicle tanque, GameObject plantillaDeSoldado, Vector3 punto, int soldados, System.Action<Soldier> alBajar = null, float distanciaDeEntrada = 110f)
        {
            if (plantillaHeli == null || tanque == null || plantillaDeSoldado == null) return null;
            var go = Instantiate(plantillaHeli.gameObject, plantillaHeli.parent);
            go.name = "Halcon_Despliegue_" + (++Creados);
            var fwd = tanque.transform.forward; fwd.y = 0f; fwd.Normalize();
            var lado = new Vector3(fwd.z, 0f, -fwd.x);
            var pos = punto + lado * distanciaDeEntrada * 0.8f + fwd * distanciaDeEntrada * 0.5f;
            pos.y = AlturaMaxima + 8f;
            go.transform.position = pos;
            go.SetActive(true);
            var h = go.GetComponent<HelicopteroEnemigo>();
            if (h == null) { Destroy(go); return null; }
            h.EsDeDespliegue = true;
            h.Armar(tanque);
            if (h.Vehiculo != null && h.Vehiculo.Health != null) h.Vehiculo.Health.Initialize(-1, VidaDeAsalto);
            h.plantillaSoldado = plantillaDeSoldado; h.alBajar = alBajar; h.SoldadosPedidos = soldados; h.PuntoDeDespliegue = punto;
            h.Situacion = Estado.Desplegando;
            return h;
        }

        // Despliegue sobre un punto fijo (la azotea de la mansion): entra desde anguloGrados, queda suspendido a AlturaDeDespliegue sobre 'punto',
        // baja a los soldados por las cuerdas y despues orbita el ancla (a 'desnivel' de altura y 'radio' de radio) ametrallando a los aliados.
        public static HelicopteroEnemigo IniciarDespliegueEnAncla(Transform plantillaHeli, Transform ancla, GameObject plantillaDeSoldado, Vector3 punto, int soldados,
            float anguloGrados, float desnivel, float radio, System.Action<Soldier> alBajar = null, float distanciaDeEntrada = 150f)
        {
            if (plantillaHeli == null || ancla == null || plantillaDeSoldado == null) return null;
            var go = Instantiate(plantillaHeli.gameObject, plantillaHeli.parent);
            go.name = "Halcon_Cuerdas_" + (++Creados);
            var dir = new Vector3(Mathf.Cos(anguloGrados * Mathf.Deg2Rad), 0f, Mathf.Sin(anguloGrados * Mathf.Deg2Rad));
            var pos = punto + dir * distanciaDeEntrada;
            pos.y = punto.y + AlturaMaxima + 12f;
            go.transform.position = pos;
            go.SetActive(true);
            var h = go.GetComponent<HelicopteroEnemigo>();
            if (h == null) { Destroy(go); return null; }
            h.EsDeDespliegue = true;
            h.Armar(null, ancla);
            if (h.Vehiculo != null && h.Vehiculo.Health != null) h.Vehiculo.Health.Initialize(-1, VidaDeAsalto);
            h.desnivel = desnivel; h.radioPropio = radio;
            if (h.Vehiculo != null && h.Vehiculo.Health != null) h.Vehiculo.Health.Invulnerable = true;   // la escuadra lo derribaba en la aproximacion, antes de bajar a nadie: es vulnerable cuando termina de soltar las cuerdas
            h.plantillaSoldado = plantillaDeSoldado; h.alBajar = alBajar; h.SoldadosPedidos = soldados; h.PuntoDeDespliegue = punto;
            h.Situacion = Estado.Desplegando;
            return h;
        }

        void TickDespliegue(float dt)
        {
            var meta = PuntoDeDespliegue + Vector3.up * AlturaDeDespliegue;
            var antes = transform.position;
            transform.position = Vector3.MoveTowards(transform.position, meta, VelocidadDeVuelo * 1.7f * dt);
            VelocidadActual = ((transform.position - antes) / Mathf.Max(0.0001f, dt)).magnitude;
            var mira = SogasColgadas && tanque != null ? tanque.transform.position - transform.position : meta - transform.position;
            mira.y = 0f;
            if (mira.sqrMagnitude > 0.1f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(mira.normalized, Vector3.up) * Quaternion.Euler(SogasColgadas ? 0f : 10f, 0f, 0f), 1f - Mathf.Exp(-3f * dt));
            if (!SogasColgadas && Vector3.Distance(transform.position, meta) < 2.5f)
            {
                SogasColgadas = true; proximoSoldado = Time.time + 0.4f; tFinDeDespliegue = 0f;
                // Bug #012 (build, "deberia ser derribable el helicoptero que suelta enemigos"): desde que cuelga las cuerdas ya se lo puede derribar
                // (antes era invulnerable hasta terminar de bajar a todos). En la aproximacion sigue protegido.
                if (ancla != null && Vehiculo != null && Vehiculo.Health != null) Vehiculo.Health.Invulnerable = false;
                CrearSogas();
                AvisoCentral.Mostrar("¡HELICOPTERO ENEMIGO SOLTANDO TROPAS EN CUERDAS!", 2f, new Color(0.55f, 0.07f, 0.05f, 0.9f));
                SesionLog.Evento("HALCON: despliegue sobre " + PuntoDeDespliegue);
            }
            if (!SogasColgadas) return;
            ActualizarSogas();
            if (SoldadosBajados < SoldadosPedidos && Time.time >= proximoSoldado)
            {
                proximoSoldado = Time.time + SegundosEntreSoldados;
                BajarSoldado();
            }
            for (int i = bajando.Count - 1; i >= 0; i--)
            {
                var s = bajando[i];
                if (s == null) { bajando.RemoveAt(i); continue; }
                var p = s.transform.position;
                float sueloY = PuntoDeDespliegue.y;
                p.y = Mathf.MoveTowards(p.y, sueloY, VelocidadDeDescenso * dt);
                s.transform.position = p;
                if (p.y <= sueloY + 0.02f) { bajando.RemoveAt(i); Aterrizar(s); }
            }
            if (SoldadosBajados >= SoldadosPedidos && bajando.Count == 0)
            {
                if (tFinDeDespliegue <= 0f) tFinDeDespliegue = Time.time;
                if (Time.time - tFinDeDespliegue > 1.2f) TerminarDespliegue();
            }
        }

        void BajarSoldado()
        {
            int i = SoldadosBajados++;
            var arriba = transform.position + transform.right * (i % 2 == 0 ? -1f : 1f) * 1.0f + Vector3.down * 1.1f;
            var haciaTanque = tanque != null ? tanque.transform.position - arriba : transform.forward; haciaTanque.y = 0f;
            // Se crea sobre el techo (donde va a pisar) y recien despues se lo cuelga de la soga: el agent se arma en Awake y creado en el aire
            // Unity avisaba "Failed to create agent" (A01, punto 3). Se apaga mientras baja; Aterrizar lo vuelve a encender.
            var s = SP.Tropa.FabricaDeSoldados.Clonar(plantillaSoldado, PuntoDeDespliegue, Quaternion.LookRotation(haciaTanque.sqrMagnitude > 0.01f ? haciaTanque.normalized : Vector3.forward, Vector3.up), $"Rapelero_{Creados}_{i + 1}");
            if (s == null) return;
            var agente = s.GetComponent<UnityEngine.AI.NavMeshAgent>();
            if (agente != null) agente.enabled = false;
            if (s.Brain != null) s.Brain.Pasivo = true;
            s.transform.position = arriba;
            bajando.Add(s); entregados.Add(s);
            WorldUiDirector.Revelar(s, 6f);
        }

        void Aterrizar(Soldier s)
        {
            ApoyoEnElPiso.Apoyar(s.transform);
            if (s.Brain != null)
            {
                s.Brain.Pasivo = false;
                s.Brain.ReactivarNavegacion();
                if (tanque != null) s.Brain.SetPatrolRoute(new[] { tanque.transform.position, tanque.transform.position + tanque.transform.forward * 20f });
            }
            alBajar?.Invoke(s);
        }

        void CrearSogas()
        {
            sogas = new LineRenderer[2];
            if (matSoga == null) matSoga = SafeMaterial.Create(new Color(0.12f, 0.1f, 0.07f));   // ronda 16: un material compartido y liberado (antes 2 por despliegue, y lr.material los clonaba)
            for (int k = 0; k < 2; k++)
            {
                var go = new GameObject("Soga_" + k);
                go.transform.SetParent(transform, false);
                var lr = go.AddComponent<LineRenderer>();
                lr.useWorldSpace = true; lr.positionCount = 2; lr.startWidth = lr.endWidth = 0.07f;
                lr.sharedMaterial = matSoga;
                lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                sogas[k] = lr;
            }
            ActualizarSogas();
        }

        void ActualizarSogas()
        {
            if (sogas == null) return;
            for (int k = 0; k < sogas.Length; k++)
            {
                if (sogas[k] == null) continue;
                var arriba = transform.position + transform.right * (k == 0 ? -1f : 1f) * 1.0f + Vector3.down * 0.9f;
                sogas[k].SetPosition(0, arriba);
                sogas[k].SetPosition(1, new Vector3(arriba.x, PuntoDeDespliegue.y + 0.05f, arriba.z));
            }
        }

        void QuitarSogas()
        {
            if (sogas != null) foreach (var l in sogas) if (l != null) Destroy(l.gameObject);
            sogas = null; SogasColgadas = false;
            if (matSoga != null) { Destroy(matSoga); matSoga = null; }
        }
        Material matSoga;

        void TerminarDespliegue()
        {
            QuitarSogas();
            if (tanque == null && Vehiculo != null && Vehiculo.Health != null) Vehiculo.Health.Invulnerable = false;
            var d = transform.position - (tanque != null ? tanque.transform.position : ancla.position);
            anguloDeEntrada = Mathf.Atan2(d.z, d.x); angulo = anguloDeEntrada;
            Situacion = Estado.Entrando;
            proximaPasada = Time.time + 4f;
            SesionLog.Evento($"HALCON: despliegue terminado ({SoldadosBajados} soldados), pasa a atacar");
        }

        // Blanco de la metralleta: el tanque en la carrera; en el asalto, el soldado propio vivo mas cercano al helicoptero.
        Vector3 BlancoDeMetralla()
        {
            if (ancla == null) return tanque.transform.position + Vector3.up * 1.4f;
            if (Time.time >= proximoRetarget)
            {
                proximoRetarget = Time.time + 0.5f;
                blancoDeAsalto = null;
                float mejor = float.MaxValue;
                foreach (var s in ActorRegistry.All)
                {
                    if (s == null || s.Team != TeamId.Player || s.Encarcelado || s.Health == null || !s.Health.IsAlive || !s.gameObject.activeInHierarchy) continue;
                    float d = (s.transform.position - transform.position).sqrMagnitude;
                    if (d < mejor) { mejor = d; blancoDeAsalto = s.transform; }
                }
            }
            return blancoDeAsalto != null ? blancoDeAsalto.position + Vector3.up * 1.2f : ancla.position + Vector3.up * 1.4f;
        }
        float proximoRetarget; Transform blancoDeAsalto;

        void Armar(Vehicle t, Transform puntoFijo = null)
        {
            tanque = t; ancla = puntoFijo;
            motorTanque = t != null ? t.GetComponent<VehicleMotor>() : null;
            Vehiculo = GetComponent<Vehicle>();
            Vehiculo.MarcarBando(TeamId.Enemy);
            // Pedido 2026-11-07: el helicoptero enemigo es una especie de BOSS: 5 veces mas vida y mas resistente (cada golpe se reduce al 60 %: FactorDeResistencia).
            if (Vehiculo.Health != null && !jefeAplicado) { jefeAplicado = true; Vehiculo.Health.Initialize(-1, Vehiculo.Health.VidaBase * MultiplicadorDeJefe); }
            Vehiculo.AjusteDeDano = golpe =>
            {
                var pd = PuntoDebilDelHalcon.EnCurso;
                if (pd != null && pd.Dueno == this && PuntosDebilesActivos) {
                    // bug #033: lateral iluminado x10. #089 (15/12): "si le disparo a ese cosito amarillo que sea destruido aunque sea disparo de metralleta":
                    // CUALQUIER impacto (aunque sea una bala suelta) en el lateral iluminado saca como minimo el 25 % de la vida maxima (4 impactos lo derriban).
                    int minimo = Vehiculo != null && Vehiculo.Health != null ? Mathf.CeilToInt(Vehiculo.Health.MaxHealth * FraccionMinimaPorLateral) : 1;
                    return Mathf.Max(minimo, Mathf.Max(1, Mathf.RoundToInt(golpe * FactorDePuntoDebil)));
                }
                return Vehicle.DanoDeExplosionEnCurso ? Mathf.Max(1, Mathf.RoundToInt(golpe * FactorVsExplosivo)) : Mathf.Max(1, Mathf.RoundToInt(golpe * FactorDeResistencia));
            };
            rotorPrincipal = transform.Find("RotorPrincipal");
            rotorCola = transform.Find("RotorCola");
            if (ancla != null) CrearPuntosDebiles();
            var d = transform.position - (ancla != null ? ancla.position : tanque.transform.position);
            anguloDeEntrada = Mathf.Atan2(d.z, d.x);
            angulo = anguloDeEntrada;
            Situacion = Estado.Entrando;
            proximaPasada = Time.time + 4f;
            if (ancla == null && !EsDeDespliegue) Instancia = this;   // los de asalto no son "el" Halcon de la carrera (barra de jefe, cinematica)
            SesionLog.Evento("HALCON: entra el helicoptero enemigo");
        }

        void OnDestroy() { if (Instancia == this) Instancia = null; QuitarSogas(); if (matDebil != null) Destroy(matDebil); }

        // La cinematica final lo deja suspendido en un punto, sin atacar.
        // Para el que ataca desde mas arriba que el suelo del mapa (la azotea de la mansion): suma altura a la orbita y la achica.
        public float desnivel = 0f, radioPropio = -1f;

        // Termina la cinematica: vuelve a ser vulnerable y pasa a orbitar y atacar.
        public void LiberarDeLaCinematica()
        {
            cineFija = false;
            Situacion = Estado.Orbitando;
            proximaPasada = Time.time + 3f;
            if (Vehiculo != null && Vehiculo.Health != null) Vehiculo.Health.Invulnerable = false;
        }

        public void FijarParaLaCinematica(Vector3 pos, Quaternion rot)
        {
            Situacion = Estado.Cinematica;
            cineFija = true; posCine = pos; rotCine = rot;
            avisando = false;
            if (Vehiculo != null && Vehiculo.Health != null) Vehiculo.Health.Invulnerable = true;
        }

        void Update()
        {
            if (rotorPrincipal != null) rotorPrincipal.Rotate(0f, 1500f * Time.deltaTime, 0f, Space.Self);
            if (rotorCola != null) rotorCola.Rotate(1800f * Time.deltaTime, 0f, 0f, Space.Self);
            if (Vehiculo == null) return;
            if (Situacion == Estado.Muerto) return;
            if (Vehiculo.IsDestroyed && Situacion != Estado.Cayendo) { EmpezarCaida(); }
            if (Situacion == Estado.Cayendo) { TickCaida(Time.deltaTime); return; }
            if (ancla == null && (tanque == null || tanque.IsDestroyed && Situacion != Estado.Cinematica)) return;

            float dt = Time.deltaTime;
            if (Situacion == Estado.Desplegando && !CinematicaDeOperacion.IntroActiva) { TickDespliegue(dt); return; }
            if (Situacion == Estado.Cinematica)
            {
                if (cineFija)
                {
                    transform.position = Vector3.Lerp(transform.position, posCine, 1f - Mathf.Exp(-3f * dt));
                    transform.rotation = Quaternion.Slerp(transform.rotation, rotCine, 1f - Mathf.Exp(-3f * dt));
                }
                return;
            }
            if (CinematicaDeOperacion.IntroActiva) return;

            var centro = ancla != null ? ancla.position : tanque.transform.position;
            float vTanque = motorTanque != null ? motorTanque.CurrentSpeed : 0f;
            // Orbita alrededor del tanque (que avanza): el angulo gira a VelocidadDeVuelo / radio.
            float r0 = radioPropio > 0f ? radioPropio : RadioDeOrbita;
            float radio = Situacion == Estado.Entrando ? Mathf.Lerp(r0 * 2.2f, r0, Mathf.Clamp01(Mathf.InverseLerp(0f, 5f, Time.time - (proximaPasada - 4f)))) : r0;
            // Bug #005 (build): los helicopteros de la azotea (con ancla) se movian muy rapido y sin parar. Ahora vuelan a ~40 % y cada tanto se
            // QUEDAN suspendidos 4-8 s disparando rafagas largas (ahi son un blanco facil); luego retoman la orbita lenta.
            bool suspendido = false;
            if (ancla != null && Situacion == Estado.Orbitando)
            {
                TickFases();
                suspendido = FaseActual != Fase.Metralleta;   // bug #033: quieto al recargar y al disparar el canon; en METRALLETA se mueve lento
            }
            Suspendido = suspendido;
            float vuelo = ancla != null ? VelocidadDeVuelo * FactorDeVueloEnLaAzotea : VelocidadDeVuelo;
            if (!suspendido) angulo += (vuelo / Mathf.Max(20f, radio)) * dt;
            float alto = Mathf.Lerp(AlturaMinima, AlturaMaxima, 0.5f + 0.5f * Mathf.Sin(Time.time * 0.45f));
            var meta = centro + new Vector3(Mathf.Cos(angulo), 0f, Mathf.Sin(angulo)) * radio;
            meta.y = alto + desnivel;
            var antes = transform.position;
            transform.position = Vector3.MoveTowards(transform.position, meta, (vuelo + Mathf.Abs(vTanque)) * 1.15f * dt);
            var vel = (transform.position - antes) / Mathf.Max(0.0001f, dt);
            VelocidadActual = vel.magnitude;
            // Mira al tanque, cabeceando hacia adelante segun la velocidad y ladeado en la curva.
            var haciaTanque = centro + Vector3.up * 1.5f - transform.position;
            var plano = haciaTanque; plano.y = 0f;
            if (plano.sqrMagnitude > 0.1f)
            {
                var rot = Quaternion.LookRotation(plano.normalized, Vector3.up) * Quaternion.Euler(8f, 0f, -12f);
                transform.rotation = Quaternion.Slerp(transform.rotation, rot, 1f - Mathf.Exp(-3f * dt));
            }
            if (Situacion == Estado.Entrando && Vector3.Distance(transform.position, meta) < 8f && Time.time - (proximaPasada - 4f) > 5f) Situacion = Estado.Orbitando;

            TickPasada();
            TickMetralla(dt);
        }

        // ---- Bug #033: los 3 estados del Halcon de la azotea ----
        void TickFases()
        {
            if (finDeFase <= 0f) EntrarEnFase(Fase.Recargando);
            else if (Time.time >= finDeFase) EntrarEnFase((Fase)(((int)FaseActual + 1) % 3));
            if (FaseActual == Fase.Canon) TickCanon();
            ActualizarPuntosDebiles();
        }

        void EntrarEnFase(Fase f, float segundos = -1f)
        {
            FaseActual = f;
            SegundosDeLaFase = segundos > 0f ? segundos : (f == Fase.Canon ? DuracionDelCanon : Random.Range(FaseMinima, FaseMaxima));
            finDeFase = Time.time + SegundosDeLaFase;
            CambiosDeFase++;
            canonazosDeLaFase = 0; proximoCanonazo = Time.time + 1.2f;
            SesionLog.Evento($"HALCON: estado {f} ({SegundosDeLaFase:0.0} s)");
            switch (f)
            {
                case Fase.Recargando: AvisoCentral.Mostrar("¡HALCON RECARGANDO! DISPARALE A LOS LATERALES ILUMINADOS", 2.2f, new Color(0.05f, 0.3f, 0.45f, 0.92f)); break;
                case Fase.Canon: AvisoCentral.Mostrar("¡HALCON: CAÑON PESADO! TRES PROYECTILES · CUBRITE", 2.2f, new Color(0.55f, 0.07f, 0.05f, 0.92f)); break;
            }
            ActualizarPuntosDebiles();
        }

        // 3 proyectiles de tanque pesados (explosivos), uno cada 1,5 s, contra el soldado propio mas cercano (o el tanque).
        void TickCanon()
        {
            while (canonazosDeLaFase < ProyectilesDeCanon && Time.time >= proximoCanonazo)
            {
                canonazosDeLaFase++; CanonazosDisparados++;
                proximoCanonazo += SegundosEntreCanonazos;
                var pool = ProjectilePool.Activo;
                if (pool == null) continue;
                var objetivo = BlancoDeMetralla();
                var origen = transform.position + transform.forward * 1.4f + Vector3.down * 0.9f;
                var dir = (objetivo - origen).normalized;
                pool.Spawn(origen, dir, -3, TeamId.Enemy, DanoDeCanon, new Color(1f, 0.5f, 0.1f), RadioDelCanon, 0f);
                SP.Mensajeria.Dibuja.Choque.Spawn(origen, new Color(1f, 0.6f, 0.2f), 0.7f, 0.12f);
                SP.Mensajeria.Dibuja.Choque.SpawnMuzzleBlast(origen, dir, 1.7f);
                MuzzleLightPool.Flash(origen, new Color(1f, 0.6f, 0.3f), 8f, 12f);
                SP.Mensajeria.Suena.En(SfxKind.CannonBody, origen, 1f, 0.9f, PerfilEspacial.Disparo);
            }
        }

        // Dos laterales (izquierdo/derecho) con collider propio y una luz: solo se ven y valen en RECARGANDO.
        void CrearPuntosDebiles()
        {
            if (puntosDebiles != null) return;
            var rends = GetComponentsInChildren<Renderer>(true);
            Bounds b = default; bool primero = true;
            foreach (var r in rends) { if (r == null || r.GetComponent<ParticleSystem>() != null) continue; if (primero) { b = r.bounds; primero = false; } else b.Encapsulate(r.bounds); }
            var centro = primero ? transform.position : b.center;
            float semiAncho = primero ? 1.6f : Mathf.Clamp(Mathf.Max(b.extents.x, b.extents.z) * 0.9f, 1.2f, 3.5f);
            matDebil = SafeMaterial.CreateLinea(new Color(1f, 0.85f, 0.15f, 1f));
            puntosDebiles = new PuntoDebilDelHalcon[2];
            for (int k = 0; k < 2; k++)
            {
                var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                go.name = k == 0 ? "PuntoDebil_Izquierdo" : "PuntoDebil_Derecho";
                var viejo = go.GetComponent<Collider>(); if (viejo != null) DestroyImmediate(viejo);
                go.transform.SetParent(transform, false);
                var lateral = transform.InverseTransformPoint(centro + transform.right * (k == 0 ? -semiAncho : semiAncho));
                go.transform.localPosition = lateral;
                go.transform.localScale = Vector3.one * 1.1f / Mathf.Max(0.01f, transform.lossyScale.x);
                var col = go.AddComponent<SphereCollider>(); col.radius = 0.62f;
                var rr = go.GetComponent<Renderer>(); rr.sharedMaterial = matDebil; rr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                var pd = go.AddComponent<PuntoDebilDelHalcon>(); pd.Dueno = this; pd.Luz = rr; pd.Cuerpo = col;
                puntosDebiles[k] = pd;
            }
            ActualizarPuntosDebiles();
        }

        void ActualizarPuntosDebiles()
        {
            if (puntosDebiles == null) return;
            bool on = PuntosDebilesActivos;
            float pulso = 0.5f + 0.5f * Mathf.Sin(Time.time * 9f);
            if (matDebil != null) matDebil.color = Color.Lerp(new Color(1f, 0.55f, 0.05f, 1f), new Color(1f, 1f, 0.35f, 1f), pulso);
            foreach (var pd in puntosDebiles)
            {
                if (pd == null) continue;
                if (pd.Luz != null && pd.Luz.enabled != on) pd.Luz.enabled = on;
            }
        }

        // ---- Pasada de cohetes ----
        void TickPasada()
        {
            if (Situacion != Estado.Orbitando && Situacion != Estado.Entrando) return;
            if (!avisando && Time.time >= proximaPasada - 0.01f && Situacion == Estado.Orbitando)
            {
                avisando = true; avisoDesde = Time.time;
                instantesDeAviso.Add(Time.time);
                LanzarCohetes();
            }
            if (avisando && Time.time - avisoDesde >= SegundosDeAvisoDePasada)
            {
                avisando = false;
                Pasadas++;
                proximaPasada = Time.time + SegundosEntrePasadas - SegundosDeAvisoDePasada;
            }
        }

        // Tres circulos en fila sobre la ruta por delante del tanque, donde va a estar cuando lleguen los cohetes.
        // Bug #202 ("hay cohetes enemigos que no deberian estar, solo deberian estar las metralletas"): el helicoptero enemigo ya no suelta cohetes
        // (ni sus circulos de aviso); sigue con las rafagas de metralleta.
        public const bool CohetesActivos = false;
        void LanzarCohetes()
        {
            if (!CohetesActivos) return;
            float v = motorTanque != null ? Mathf.Max(3f, motorTanque.CurrentSpeed) : 8f;
            var fwd = tanque.transform.forward; fwd.y = 0f; fwd.Normalize();
            var baseP = tanque.transform.position + fwd * (v * (SegundosDeAvisoDePasada + 0.15f));
            baseP.y = tanque.transform.position.y - 0.6f;
            var boca = transform.position + transform.forward * 1.5f + Vector3.down * 0.8f;
            for (int k = 0; k < CohetesPorPasada; k++)
            {
                var p = baseP + fwd * ((k - 1) * SeparacionDeCohetes);
                CoheteDeAviso.Lanzar(boca + transform.right * ((k - 1) * 0.9f), p, SegundosDeAvisoDePasada, DanoDeCohete, RadioDeCohete);
                CohetesSoltados++;
            }
            AvisoCentral.Mostrar("¡COHETES DEL HALCON! SALÍ DE LOS CIRCULOS ROJOS", 1.6f, new Color(0.55f, 0.07f, 0.05f, 0.9f));
        }

        // ---- Metralleta ----
        void TickMetralla(float dt)
        {
            if (avisando || (tanque == null && ancla == null)) return;
            if (ancla != null && Situacion == Estado.Orbitando && FaseActual != Fase.Metralleta) return;   // bug #033: solo dispara la metralleta en su fase
            var objetivo = BlancoDeMetralla();
            var origen = transform.position + transform.forward * 1.2f + Vector3.down * 0.7f;
            if (Vector3.Distance(origen, objetivo) > AlcanceDeMetralla) return;
            if (Time.time >= pausaHasta && Time.time >= rafagaHasta)
            {
                if (ancla != null && Situacion == Estado.Orbitando && FaseActual == Fase.Metralleta) { rafagaHasta = Time.time + RafagaSuspendido; pausaHasta = rafagaHasta + Random.Range(0.4f, 0.8f); }   // bug #033: en su fase dispara rafagas largas
                else if (Suspendido) { rafagaHasta = Time.time + RafagaSuspendido; pausaHasta = rafagaHasta + Random.Range(0.8f, 1.4f); }   // suspendido: rafagas mas largas
                else { rafagaHasta = Time.time + RafagaNormal; pausaHasta = rafagaHasta + Random.Range(1.8f, 3.2f); }
            }
            if (Time.time >= proximoTiroMg && Time.time < rafagaHasta)
            {
                proximoTiroMg = Time.time + SegundosEntreBalas;
                var pool = ProjectilePool.Activo;
                if (pool == null) return;
                var dir = (objetivo - origen).normalized;
                dir = (dir + Random.insideUnitSphere * DispersionDeMetralla).normalized;
                pool.Spawn(origen, dir, -3, TeamId.Enemy, DanoDeMetralla, new Color(1f, 0.35f, 0.2f));
                MuzzleLightPool.Flash(origen, new Color(1f, 0.6f, 0.3f), 4f, 7f);
                BalasDeMetralla++;
                if ((BalasDeMetralla & 1) == 0) SP.Mensajeria.Suena.ClipEn(GenericSfx.GetWeaponShot(WeaponKind.Heavy), origen, 0.6f, 0.75f, PerfilEspacial.Disparo);
            }
        }

        // ---- Caida ----
        void EmpezarCaida()
        {
            Situacion = Estado.Cayendo;
            tCaida = 0f;
            giroCaida = Random.value < 0.5f ? -1f : 1f;
            velocidadCaida = transform.forward * Mathf.Max(8f, VelocidadActual * 0.6f);
            avisando = false;
            SoltarALosQueCuelgan();
            AlDerribarse?.Invoke();
            SesionLog.Evento("HALCON: derribado");
            AvisoCentral.Mostrar("¡HALCON DERRIBADO!", 2f, new Color(0.08f, 0.3f, 0.2f, 0.92f));
        }

        // Si lo derriban mientras baja tropas, los que cuelgan de las cuerdas caen al suelo y siguen (no se quedan congelados en el aire).
        void SoltarALosQueCuelgan()
        {
            for (int i = bajando.Count - 1; i >= 0; i--)
            {
                var s = bajando[i];
                if (s == null) continue;
                var p = s.transform.position; p.y = PuntoDeDespliegue.y;
                s.transform.position = p;
                Aterrizar(s);
            }
            bajando.Clear();
            QuitarSogas();
        }

        void TickCaida(float dt)
        {
            tCaida += dt;
            velocidadCaida += Vector3.down * 9f * dt;
            // Bug #390 (2026-11-08): "no veo la explosion del helicoptero al impactar, quiero verla cuando impacta con el edificio". Antes atravesaba los
            // techos y estallaba recien a 1,2 m del piso, dentro del edificio. Ahora el tramo de cada cuadro se barre con una esfera: al tocar cualquier
            // collider solido (techo, pared, suelo) que no sea el propio helicoptero ni un soldado, estalla ahi.
            var paso = velocidadCaida * dt;
            if (paso.sqrMagnitude > 1e-6f && tCaida > 0.15f)
            {
                var hits = Physics.SphereCastAll(transform.position, 1.2f, paso.normalized, paso.magnitude, ~0, QueryTriggerInteraction.Ignore);
                foreach (var h in hits)
                {
                    if (h.collider == null || h.collider.transform.IsChildOf(transform) || h.collider.GetComponentInParent<SP.Actors.Soldier>() != null) continue;
                    if (h.collider.GetComponentInParent<SP.Vehicles.Vehicle>() != null) continue;
                    ImpactoConElEscenario = true;
                    transform.position = h.distance > 0.01f ? transform.position + paso.normalized * h.distance : transform.position;
                    Estallar();
                    return;
                }
            }
            transform.position += paso;
            transform.Rotate(0f, giroCaida * 420f * dt, 0f, Space.World);
            transform.Rotate(0f, 0f, giroCaida * 90f * dt, Space.Self);
            if (Time.time >= proxChispa)
            {
                proxChispa = Time.time + 0.08f;
                SP.Mensajeria.Dibuja.Sprites.Lanzar("smoke_04", transform.position, new Color(0.1f, 0.1f, 0.1f, 0.9f), 1.0f, 3.4f, 1.6f, Random.Range(-25f, 25f), Vector3.up * 1.5f, 0.3f, 2);
                if (Random.value < 0.4f) SP.Mensajeria.Dibuja.Sprites.Lanzar("fire_02", transform.position, new Color(1f, 0.5f, 0.15f, 0.9f), 0.6f, 1.4f, 0.5f, Random.Range(-50f, 50f), Vector3.up, 0.4f, 3);
            }
            if (transform.position.y <= 1.2f || tCaida > 3.2f) Estallar();
        }
        float proxChispa;
        // true si la caida termino contra un techo, pared o suelo (y no por el tiempo); lo lee el check del bug #390
        public bool ImpactoConElEscenario { get; private set; }
        public int Explosiones { get; private set; }

        void Estallar()
        {
            if (Situacion == Estado.Muerto) return;
            Situacion = Estado.Muerto;
            Explosiones++;
            var p = transform.position; p.y = Mathf.Max(p.y, 1.2f);
            SP.Mensajeria.Dibuja.Choque.SpawnExplosion(p, ImpactoConElEscenario ? 9f : 6f, false);
            if (ImpactoConElEscenario)
            {
                // bola de fuego grande y humo negro que se ven desde lejos
                SP.Mensajeria.Dibuja.Choque.SpawnExplosion(p + Vector3.up * 1.5f, 6f, false);
                for (int i = 0; i < 6; i++)
                    SP.Mensajeria.Dibuja.Sprites.Lanzar("fire_02", p + Random.insideUnitSphere * 1.5f, new Color(1f, 0.55f, 0.15f, 0.95f), 1.2f, 3.2f, 1.1f, Random.Range(-60f, 60f), Vector3.up * Random.Range(2f, 5f), 0.5f, 4);
                for (int i = 0; i < 4; i++)
                    SP.Mensajeria.Dibuja.Sprites.Lanzar("smoke_04", p + Random.insideUnitSphere, new Color(0.08f, 0.08f, 0.08f, 0.9f), 1.5f, 5f, 2.8f, Random.Range(-30f, 30f), Vector3.up * 3f, 0.3f, 2);
            }
            SP.Mensajeria.Suena.En(SfxKind.Explosion, p, 1f, 0.9f, PerfilEspacial.Explosion);
            foreach (var r in GetComponentsInChildren<Renderer>(true)) if (r != null) r.enabled = false;
            var col = GetComponent<Collider>(); if (col != null) col.enabled = false;
            Destroy(gameObject, 2.5f);
        }

        // Para el guion de la cinematica final: revienta ya, en el aire, sin pasar por la caida en espiral.
        public void ExplotarEnElAire()
        {
            if (Situacion == Estado.Muerto) return;
            if (Situacion != Estado.Cayendo) { SoltarALosQueCuelgan(); Situacion = Estado.Cayendo; AlDerribarse?.Invoke(); }
            if (Vehiculo != null && !Vehiculo.IsDestroyed) Vehiculo.DestruirPorGuion();
            Estallar();
        }
    }
}
