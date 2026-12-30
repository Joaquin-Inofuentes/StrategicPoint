using System.Collections.Generic;
using UnityEngine;
using SP.Core;

namespace SP.Presentation
{
    // Marca un cubo como "obstáculo" para que un proyectil lo detecte y
    // el jugador tenga feedback distinto al pegarle a un obstáculo en vez
    // de a un enemigo o un vehículo.
    //
    // Antes eran inmortales: disparar contra la cobertura no producia
    // ningun cambio, asi que el escenario era decorado y no un elemento
    // tactico. Ahora tienen vida y pasan por etapas visibles hasta el
    // colapso, que libera escombros del pool compartido.
    public class ObstacleMarker : MonoBehaviour
    {
        [System.NonSerialized] public bool SinDemolicion;   // lo marcan los niveles: se rompe de otra forma (objetivo propio)
        [SerializeField] int maxHealth = 150;
        [SerializeField] int currentHealth = -1;

        // G1: el barril. No es un tipo de objeto aparte -- es este mismo
        // obstaculo con un comportamiento extra: el primer impacto lo
        // enciende (sigue en pie, sigue siendo cobertura) y unos segundos
        // despues estalla solo, dañe alrededor y recien ahi colapsa. Un
        // barril que ya colapso por daño normal mientras ardia no vuelve
        // a estallar (Estallar() lo chequea).
        [SerializeField] bool esExplosivo = false;
        [SerializeField] float radioExplosion = 6f;
        [SerializeField] int danoExplosion = 60;
        [SerializeField] float demoraExplosion = 2.5f;

        public bool EsExplosivo => esExplosivo;
        public bool EstaEncendido { get; private set; }
        float temporizadorExplosion;

        static readonly Color ColorFuego = new Color(1f, 0.42f, 0.05f);
        static readonly List<ObstacleMarker> Encendidos = new List<ObstacleMarker>();

        // Los estaticos sobreviven a "Enter Play Mode" sin domain reload:
        // sin este reset, Encendidos arrastraria referencias fake-null de
        // barriles de la sesion de Play ANTERIOR (mismo patron que
        // Projectile.ResetActiveInstancesOnLoad).
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetEncendidosOnLoad() => Encendidos.Clear();

        // Se llama desde WorldSimulationDriver.Step, el mismo unico camino
        // de simulacion que ya usan PedidoDeCuracion y RescateAutomatico:
        // asi la suite headless (que avanza el tiempo a mano) ejercita
        // exactamente esto, no una copia aparte.
        public static void Tick(float dt)
        {
            for (int i = Encendidos.Count - 1; i >= 0; i--)
            {
                var m = Encendidos[i];
                if (m == null) { Encendidos.RemoveAt(i); continue; }
                m.temporizadorExplosion -= dt;
                if (m.temporizadorExplosion <= 0f)
                {
                    Encendidos.RemoveAt(i);
                    m.Estallar();
                }
            }
        }

        // Para obstaculos que se arman por codigo o por herramientas del nivel (compuertas blindadas, barricadas de cierre).
        public void ConfigurarVida(int vida) { maxHealth = Mathf.Max(1, vida); currentHealth = maxHealth; }
        // G1 (2026-12-15): casas, muros de objetivo, celdas... NO se rompen en la Operacion (ver DestructibilidadDelNivel.PorDiseno). La mision sigue pudiendo Demoler() las suyas.
        public void ConfigurarIndestructible() { maxHealth = Indestructible; currentHealth = maxHealth; }

        // Barril que estalla al ser tocado por el fuego (bug #090): mismo comportamiento que los de SC_Gameplay, armado por codigo.
        public void ConfigurarExplosivo(float radio, int dano, float demora = 2.5f)
        {
            esExplosivo = true; radioExplosion = radio; danoExplosion = dano; demoraExplosion = demora;
        }

        // Obstaculo fuera de la malla de navegacion (el builder lo marca ignoreFromBuild, p.ej. lo que va sobre la calzada de la autopista):
        // al caer no hay nada que rehacer, y asi aplastar una fila de barreras no dispara un rehorneado tras otro.
        [SerializeField] bool sinNavMesh = false;
        public void ConfigurarSinNavMesh() { sinNavMesh = true; }
        public bool SinNavMesh => sinNavMesh;

        // Bug #037/#038 (2026-12-14): los arboles, farolas y adornos que ahora tambien se rompen son MILES: no entran en el registro de obstaculos
        // (el minimapa, las etiquetas y el HUD de rendimiento recorren esa lista cada frame y no necesitan arboles).
        [SerializeField] bool sinRegistro = false;
        public void ConfigurarSinRegistro() { sinRegistro = true; }
        public bool SinRegistro => sinRegistro;

        public int MaxHealth => maxHealth;
        // Vida con la que el builder marca los muros, edificios y rocas que NO se pueden romper (ni a tiros, ni a cargas, ni con el tanque).
        public const int Indestructible = 999999;
        public bool EsDestruible => maxHealth < Indestructible;
        public int CurrentHealth => currentHealth < 0 ? maxHealth : currentHealth;
        public bool IsCollapsed { get; private set; }

        // Umbrales de etapa como fraccion de vida. Tres etapas antes del
        // colapso: intacto, agrietado, muy dañado.
        static readonly float[] StageThresholds = { 0.66f, 0.33f };
        public int Stage
        {
            get
            {
                float frac = maxHealth > 0 ? (float)CurrentHealth / maxHealth : 0f;
                if (frac <= 0f) return 3;
                if (frac <= StageThresholds[1]) return 2;
                if (frac <= StageThresholds[0]) return 1;
                return 0;
            }
        }

        MeshRenderer rend;
        Renderer[] arte;   // hijos de "ArteOp": el cubo ya no se dibuja y los modulos del kit lo reemplazan; el tinte de dano tiene que llegarles tambien
        Color baseColor;
        Vector3 baseScale;
        bool cached;
        bool sinAplastar;   // Bug #23: tiene "Adjuntos" fusionados (estaticos): se oscurece y suelta escombro pero conserva la altura

        void CacheIfNeeded()
        {
            if (cached) return;
            cached = true;
            rend = GetComponent<MeshRenderer>();
            if (rend != null && rend.sharedMaterial != null) baseColor = SafeMaterial.LeerColor(rend.sharedMaterial, Color.white);
            foreach (Transform hijo in transform)     // recorrido directo: la suite cuenta las busquedas de hijos por nombre
                if (hijo.name == "ArteOp") { arte = hijo.GetComponentsInChildren<Renderer>(true); break; }
            // Bug #23 (14/12): "una placa levita encima de lo que apunto". Los racks (y otros) llevan LEDs/tapa/cables en un hijo "Adjuntos" que el build fusiona
            // en mallas estaticas: esas piezas NO acompanan el aplastado por etapas y la tapa quedaba flotando ~0,4 m sobre el rack ya bajo. Esos obstaculos no se aplastan.
            foreach (Transform hijo in transform) if (hijo.name == "Adjuntos") { sinAplastar = true; break; }
            baseScale = transform.localScale;
            if (currentHealth < 0) currentHealth = maxHealth;
        }

        // OnEnable/OnDisable y no Awake/OnDestroy: asi el alta/baja
        // tambien acompaña a un obstaculo que se desactiva al derrumbarse,
        // sin dejar una referencia muerta en el registro.
        void OnEnable()
        {
            CacheIfNeeded();
            if (!sinRegistro) SP.Core.WorldSystemsRegistry.Register(this);
        }

        void OnDisable() => SP.Core.WorldSystemsRegistry.Unregister(this);

        void Awake() => CacheIfNeeded();

        // Avisos para sistemas externos (el tutorial cuenta impactos y derrumbes).
        public static event System.Action<ObstacleMarker, int> Golpeado;
        public static event System.Action<ObstacleMarker> Derrumbado;

        // Ronda 12: de donde vino el golpe (bala, obus, casco del tanque): los trozos salen desde ahi.
        Vector3? ultimoGolpe;
        float fuerzaDeRotura = 7f;

        // WP8 (#078): las torres del cuartel solo se rompen con explosiones (cohete, granada, canon) o con una carga (Demoler): las balas no.
        [SerializeField] bool soloExplosiones = false;
        public bool SoloExplosiones => soloExplosiones;
        public void ConfigurarSoloExplosiones() { soloExplosiones = true; }

        public void TakeDamage(int amount, Vector3? desde = null)
        {
            if (SP.Red.CampanaEnRed.SoyInvitado) return;   // lo que se rompe lo decide el anfitrion (CatalogoDeEscena)
            CacheIfNeeded();
            if (IsCollapsed) return;
            if (soloExplosiones && !SP.Combat.Projectile.DanoDeExplosionEnCurso) return;
            if (desde.HasValue) ultimoGolpe = desde;
            Golpeado?.Invoke(this, amount);

            // G1: "primer impacto: se prende fuego" -- va antes que
            // cualquier otra cosa, para que encienda aunque ese mismo tiro
            // ya lo hubiera dejado en la ultima etapa o lo hubiera matado
            // por daño normal (Collapse() de abajo revisa IsCollapsed y no
            // vuelve a colapsar dos veces).
            if (esExplosivo && !EstaEncendido) Encender();

            int stageBefore = Stage;
            currentHealth = Mathf.Max(0, currentHealth - amount);
            int stageAfter = Stage;

            if (stageAfter != stageBefore) ApplyStageLook(stageAfter);
            if (currentHealth <= 0) Collapse();
        }

        // Demolicion por carga (el soldado de asalto): tira el obstaculo entero de una vez,
        // con una nube grande de escombros. Sirve tambien para muros "indestructibles".
        public void Demoler(Vector3? desde = null, float fuerza = 9f)
        {
            if (SP.Red.CampanaEnRed.SoyInvitado) return;
            CacheIfNeeded();
            if (IsCollapsed) return;
            currentHealth = 0;
            if (desde.HasValue) ultimoGolpe = desde;
            fuerzaDeRotura = fuerza;
            SpawnDebris(14, 9f);
            Collapse();
        }

        void Tinte(Color c)
        {
            CubeFxReactor.WriteTint(rend, c);
            if (arte != null) foreach (var r in arte) CubeFxReactor.WriteTint(r, c);
        }

        void ApplyStageLook(int stage)
        {
            // Arboles y adornos sin MeshRenderer propio (el arte vive en el terreno o en hijos): cada etapa igual suelta astillas, asi el golpe se ve.
            if (rend == null) { if (stage > 0 && stage < 3) SpawnDebris(4, 3.5f); return; }
            float darken = stage * 0.22f;
            // Si ya esta encendido, una etapa nueva (otro balazo mientras
            // arde) no le pisa el tinte de fuego con el oscurecimiento
            // normal -- se oscurece EL FUEGO, no el color de base.
            var colorBase = EstaEncendido ? ColorFuego : baseColor;
            Tinte(Color.Lerp(colorBase, Color.black, darken));

            if (!sinAplastar)
            {
                float squash = 1f - stage * 0.12f;
                transform.localScale = new Vector3(baseScale.x, baseScale.y * squash, baseScale.z);
                transform.position = new Vector3(transform.position.x, baseScale.y * squash * 0.5f, transform.position.z);
            }

            // Cada etapa suelta un poco de escombro: la etapa se ve Y se
            // oye/nota, no es solo un cambio de tinte silencioso.
            SpawnDebris(6, 4f);
        }

        void Collapse()
        {
            IsCollapsed = true;
            long tC0 = SP.Core.PerfSec.T(), tC = tC0;
            Derrumbado?.Invoke(this);
            // Pedido explicito: "sonido al destruir objetos ya sea con
            // lanzacohetes o tanque" -- Demoler() (lo llama Atropello al
            // aplastar con el casco) y el colapso por disparos comparten
            // este mismo camino, asi que un solo sonido cubre los dos
            // origenes sin duplicar codigo.
            SP.Presentation.AudioDirector.PlayAt(SP.Presentation.SfxKind.Explosion, transform.position, 0.55f);
            SP.Core.PerfSec.F(S_CoAudio, tC); tC = SP.Core.PerfSec.T();
            // Se parte en trozos reales con fisica (Fragmentador); si no se pudo (fuera de Play), quedan los cubitos de antes.
            var origen = ultimoGolpe ?? (transform.position + Vector3.up * baseScale.y * 0.5f);
            // El Fragmentador apaga el collider: los limites del volumen se toman ANTES (con el collider apagado "bounds" queda vacio).
            var colAntes = GetComponent<Collider>();
            var limitesAntes = colAntes != null ? colAntes.bounds : new Bounds(transform.position, Vector3.zero);
            // Bug #037: un arbol del Terrain no tiene malla propia: se saca del terreno y se parte en trozos con la malla del prototipo.
            var arbol = GetComponent<SP.Presentation.ArbolDeTerreno>();
            if (arbol != null) arbol.AlCaer(origen, fuerzaDeRotura);
            var matorral = GetComponent<SP.Presentation.MatorralDeTerreno>();   // Bug #046: los arbustos del Terrain (detalles) tambien caen
            if (matorral != null) matorral.AlCaer(origen, fuerzaDeRotura);
            if ((arbol != null || matorral != null) && SP.Combat.Projectile.DanoDeExplosionEnCurso) ContagiarAVegetacionVecina(origen);   // #62: los arboles y arbustos de al lado explotan tambien
            SP.Core.PerfSec.F(S_CoArbol, tC); tC = SP.Core.PerfSec.T();
            if (SP.Presentation.Fragmentador.Romper(transform, origen, fuerzaDeRotura) == 0) SpawnDebris(arbol != null ? 6 : 14, 7f);
            else SpawnDebris(5, 6f);
            SP.Core.PerfSec.F(S_CoRomper, tC); tC = SP.Core.PerfSec.T();
            OcultarAdornosHuerfanos(limitesAntes);
            SP.Core.PerfSec.F(S_CoHuerfanos, tC); tC = SP.Core.PerfSec.T();
            gameObject.SetActive(false);
            SP.Presentation.CascadaDeApoyos.TrasDerrumbe(limitesAntes);   // G1 #77: los dinteles que se quedaron sin tabique caen tambien
            SP.Core.PerfSec.F(S_CoCascada, tC); tC = SP.Core.PerfSec.T();
            // El obstaculo que se cayo abrio un paso que la grilla de
            // navegacion todavia cree cerrado: sin esto los soldados
            // seguirian rodeando un escombro que ya no existe.
            if (!sinNavMesh)
            {
                SP.Core.NavService.Despejar(limitesAntes);
                // El NavMesh del agent tambien se horneo con este muro en pie: se rehace en juego (si no, todos lo siguen rodeando).
                // Lo que nunca estuvo en la malla (capsulas de arbol, triggers) no la cambia al caer.
                if (EstabaEnLaMalla(colAntes)) SP.Core.NavMeshViva.Solicitar();
            }
            // Y por el mismo motivo, las coberturas que daba este obstaculo
            // ya no cubren de nada: sin reregistrar, la IA seguiria yendo a
            // esconderse detras de un escombro.
            SP.Core.Coberturas.AlDerrumbarse(transform);   // sacar sus puntos, no re-escanear toda la escena (20-45 ms por derrumbe)
            SP.Core.PerfSec.F(S_CoNav, tC); SP.Core.PerfSec.F(S_CoTotal, tC0);
        }
        static readonly int S_CoAudio = SP.Core.PerfSec.Id("Collapse.Audio"), S_CoArbol = SP.Core.PerfSec.Id("Collapse.Arbol"), S_CoRomper = SP.Core.PerfSec.Id("Collapse.Romper+Debris"), S_CoHuerfanos = SP.Core.PerfSec.Id("Collapse.AdornosHuerfanos"), S_CoCascada = SP.Core.PerfSec.Id("Collapse.CascadaApoyos"), S_CoNav = SP.Core.PerfSec.Id("Collapse.Nav+Coberturas"), S_CoTotal = SP.Core.PerfSec.Id("Collapse.TOTAL");

        public static bool EstabaEnLaMalla(Collider c)
        {
            if (c == null) return true;   // sin collider propio (puede tenerlo un hijo): ante la duda se rehace
            if (c.isTrigger) return false;
            var padre = c.transform.parent;
            return padre == null || padre.name != "ArbolesColliders";   // NavMeshViva.IgnorarArboles
        }

        // #62: "deberian explotar tambien los arboles de al lado". Una explosion que tira un arbol o un arbusto del terreno arrastra a los de su
        // alrededor (hasta RadioDeContagio); el contagio es de UN solo nivel (no encadena de arbol en arbol por todo el bosque).
        public const float RadioDeContagioVegetal = 4f;
        public static int ContagiosVegetales { get; private set; }
        static bool enContagio;
        static readonly Collider[] bufContagio = new Collider[48];
        void ContagiarAVegetacionVecina(Vector3 origen)
        {
            if (enContagio) return;
            enContagio = true;
            try
            {
                int n = Physics.OverlapSphereNonAlloc(transform.position, RadioDeContagioVegetal, bufContagio, ~0, QueryTriggerInteraction.Ignore);
                for (int i = 0; i < n; i++)
                {
                    var otro = bufContagio[i] != null ? bufContagio[i].GetComponentInParent<ObstacleMarker>() : null;
                    if (otro == null || otro == this || otro.IsCollapsed || !otro.EsDestruible) continue;
                    if (otro.GetComponent<SP.Presentation.ArbolDeTerreno>() == null && otro.GetComponent<SP.Presentation.MatorralDeTerreno>() == null) continue;
                    otro.Demoler(origen, fuerzaDeRotura);
                    ContagiosVegetales++;
                }
            }
            finally { enContagio = false; }
        }

        // Los builders ponen muchos adornos (ventilas, franjas, pantallas, carteles) en grupos PARALELOS, sin parentesco con el cubo que
        // decoran: al desaparecer el cubo quedaban flotando. Se apagan los renderers sueltos cuyo centro cae dentro del volumen del que se
        // derrumbo (y no son mas grandes que el) o que estaban APOYADOS sobre su tapa (la cabina de un auto quemado, el dintel sobre un
        // muro, el arte de unos sacos). Lo que tiene collider propio o esta encima solo se va si se QUEDA SIN NADA DEBAJO (si otro
        // muro lo sostiene, sigue en pie).
        // Solo corre en juego, una vez por derrumbe.
        void OcultarAdornosHuerfanos(Bounds tapa) => OcultarAdornosHuerfanos(tapa, true, false, null);

        // Pedido "picos de ms con muchos cohetes": antes cada derrumbe recorria TODOS los renderers de la escena (FindObjectsByType + bounds de cada uno:
        // 20-55 ms por derrumbe en la build, y una rafaga derriba decenas). Ahora los candidatos salen de un indice espacial (IndiceDeAdornos) construido
        // al cargar el nivel. 'legacy' = el recorrido de antes (solo para el check que prueba que ambos eligen LO MISMO); 'aplicar' = false no toca nada.
        static readonly List<Renderer> bufferRenderers = new List<Renderer>(256);
        public int AdornosQueOcultaria(Bounds tapa, bool legacy, List<Renderer> salida) { OcultarAdornosHuerfanos(tapa, false, legacy, salida); return salida != null ? salida.Count : 0; }
        void OcultarAdornosHuerfanos(Bounds tapa, bool aplicar, bool legacy, List<Renderer> salida)
        {
            if (!Application.isPlaying || tapa.size == Vector3.zero) return;
            var b = tapa; b.Expand(0.35f);
            float maxLado = Mathf.Max(b.size.x, b.size.y, b.size.z) * 1.3f;
            List<ObstacleMarker> apoyados = null;
            bufferRenderers.Clear();
            if (legacy) bufferRenderers.AddRange(Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude));
            else IndiceDeAdornos.Candidatos(b, bufferRenderers);
            for (int ri = 0; ri < bufferRenderers.Count; ri++)
            {
                var r = bufferRenderers[ri];
                if (r == null || !r.enabled || !r.gameObject.activeInHierarchy || r is ParticleSystemRenderer || r is TrailRenderer || r is LineRenderer || r is SpriteRenderer) continue;
                if (r.transform.IsChildOf(transform)) continue;
                var rb = r.bounds;
                if (rb.max.y <= 0.15f) continue;                                          // decals de piso
                if (Mathf.Max(rb.size.x, rb.size.y, rb.size.z) > maxLado) continue;      // suelos, muros contiguos, fusionados
                bool dentro = b.Contains(rb.center);
                bool sobreLaHuella = rb.center.x >= b.min.x && rb.center.x <= b.max.x && rb.center.z >= b.min.z && rb.center.z <= b.max.z;
                bool encima = !dentro && sobreLaHuella && rb.min.y >= tapa.max.y - 0.4f && rb.min.y <= tapa.max.y + 0.4f;
                if (!dentro && !encima) continue;
                var otro = r.GetComponentInParent<ObstacleMarker>();
                if (otro != null)
                {
                    // Pertenece a otro destruible. Si estaba APOYADO sobre este (la cabina sobre la carroceria, los sacos sobre la jardinera) y ya no
                    // le queda nada debajo, se cae con el: antes quedaba flotando (#501d). Si otro soporte lo sostiene, sigue en pie.
                    if (otro != this && !otro.IsCollapsed && otro.EsDestruible && encima && QuedaSinApoyo(r, rb) && (apoyados == null || !apoyados.Contains(otro)))
                        (apoyados ?? (apoyados = new List<ObstacleMarker>())).Add(otro);
                    continue;
                }
                if (r.GetComponentInParent<SP.Actors.Soldier>() != null || r.GetComponentInParent<Canvas>() != null || r.GetComponentInParent<SP.Presentation.Fragmento>() != null) continue;
                if (r.GetComponentInParent<SP.Presentation.EstructuraEnCaida>() != null) continue;   // G1 #66: lo que ya esta cayendo no se apaga a mitad de caida
                // #59: el botiquin (CajaDeSuministros) y los pickups son piezas sueltas: si un derrumbe cercano les apagaba un trozo (la cruz, la tapa) el botiquin se veia roto.
                if (r.GetComponentInParent<SP.Player.CajaDeSuministros>() != null || r.GetComponentInParent<SP.Player.MunicionPickup>() != null || r.GetComponentInParent<SP.Combat.WeaponPickup>() != null) continue;
                var rbd = r.GetComponentInParent<Rigidbody>(); if (rbd != null && !rbd.isKinematic) continue;
                bool solido = r.GetComponentInParent<Collider>() != null;
                if ((solido || encima) && !QuedaSinApoyo(r, rb)) continue;
                if (salida != null) salida.Add(r);
                if (aplicar) r.gameObject.SetActive(false);
            }
            if (aplicar && apoyados != null) foreach (var o in apoyados) if (o != null && !o.IsCollapsed) o.Demoler(tapa.center, 4f);
        }

        static readonly Collider[] bufferApoyo = new Collider[96];
        // true si, sin este obstaculo ni su propio collider, no hay nada solido debajo de la pieza (y no esta en el piso).
        bool QuedaSinApoyo(Renderer r, Bounds rb)
        {
            if (rb.min.y < 0.35f) return false;
            var centro = new Vector3(rb.center.x, rb.min.y - 0.12f, rb.center.z);
            var mitad = new Vector3(Mathf.Max(rb.extents.x * 0.9f, 0.05f), 0.2f, Mathf.Max(rb.extents.z * 0.9f, 0.05f));
            int nc = Physics.OverlapBoxNonAlloc(centro, mitad, bufferApoyo, Quaternion.identity, ~(1 << SP.Presentation.Fragmentador.LayerSinRayos), QueryTriggerInteraction.Ignore);   // sin los trozos en vuelo (capa de fragmentos)
            for (int ci = 0; ci < nc; ci++)
            {
                var c = bufferApoyo[ci];
                if (c == null || !c.enabled) continue;
                var cuerpo = c.attachedRigidbody; if (cuerpo != null && !cuerpo.isKinematic) continue;   // escombros en vuelo no sostienen nada
                if (c.GetComponentInParent<SP.Presentation.Fragmento>() != null) continue;
                var t = c.transform;
                if (t.IsChildOf(transform) || t == r.transform || t.IsChildOf(r.transform) || r.transform.IsChildOf(t)) continue;
                return false;
            }
            return true;
        }

        void Encender()
        {
            EstaEncendido = true;
            temporizadorExplosion = demoraExplosion;
            if (!Encendidos.Contains(this)) Encendidos.Add(this);
            if (rend != null) Tinte(ColorFuego);
        }

        // Estalla sola por el timer, no por quedarse sin vida -- un barril
        // puede seguir de pie (Stage bajo) y explotar igual a los N
        // segundos. Reusa Projectile.ExplodeAt (misma caida de daño y
        // linea de vista que la granada del tanque) para el daño de area,
        // y Collapse() para la destruccion propia del cubo (escombros,
        // invalidar nav, reregistrar coberturas) -- ningun barril estalla
        // dos veces porque Collapse ya puso IsCollapsed en true.
        void Estallar()
        {
            EstaEncendido = false;
            if (IsCollapsed) return;
            var punto = transform.position + Vector3.up * baseScale.y * 0.5f;
            SP.Combat.Projectile.ExplodeAt(punto, radioExplosion, danoExplosion, ownerId: -1, spareTeam: null, tipo: TipoDeExplosion.Barril);
            // La onda ya pudo derrumbar este mismo barril (las explosiones
            // ahora rompen obstaculos): no se derrumba dos veces.
            if (!IsCollapsed) Collapse();
        }

        // Pedido explicito: "algunos objetos pequeños dejan muchos escombros
        // grandes, que sea proporcional". Antes count/tamaño de escombro eran
        // fijos sin importar si el obstaculo era un barril chico o una
        // barricada entera -- un barril dejaba la misma nube de trozos
        // "grandes" que una pared. 2 m (mas o menos un barril/soldado) es la
        // referencia neutra: por debajo se achica, por arriba se agranda,
        // acotado para que un obstaculo minusculo no quede sin nada y uno
        // gigante no reviente el presupuesto del pool de un solo golpe.
        const float TamanoDeReferencia = 2f;

        void SpawnDebris(int count, float speed)
        {
            var origin = transform.position + Vector3.up * baseScale.y * 0.4f;
            Color debrisColor = rend != null ? CubeFxReactor.ReadTint(rend) : baseColor;
            float tamanoRelativo = Mathf.Clamp((baseScale.x + baseScale.y + baseScale.z) / 3f / TamanoDeReferencia, 0.35f, 1.6f);
            int countEscalado = Mathf.Max(1, Mathf.RoundToInt(count * tamanoRelativo));
            // #60/#62/#63: politica unica de escombros chicos -- cubitos de 5 a 14 cm sin importar el tamano del obstaculo (antes llegaban a 45 cm).
            float minSize = 0.05f;
            float maxSize = 0.14f;
            for (int i = 0; i < countEscalado; i++)
            {
                var dir = (Random.insideUnitSphere + Vector3.up * 1.2f).normalized;
                DebrisPool.Spawn(origin + Random.insideUnitSphere * 0.4f, dir * speed * Random.Range(0.6f, 1.3f),
                    debrisColor, Random.Range(minSize, maxSize));
            }
        }
    }
}
