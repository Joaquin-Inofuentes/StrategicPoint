using System.Collections.Generic;
using UnityEngine;
using SP.Core;

namespace SP.Presentation
{
    // Pedido explicito: "en el caso de la orden no quiero un cilindro en
    // destino, quiero un sistema de particulas". Estallido de chispas
    // (ParticleSystem de verdad, ver ParticleMaterialFactory) que aparece
    // en el punto de una orden. El color indica que tipo de orden fue:
    // mover, atacar o subir a un vehiculo. Puramente cosmetico, no afecta
    // logica.
    //
    // PRESUPUESTO DE EFECTOS: esto se llama UNA VEZ POR SOLDADO. Ordenar
    // mover a 50 unidades hacia 50 CreatePrimitive + 50 Shader.Find + 50
    // new Material en un solo frame, y Shader.Find es de las llamadas mas
    // caras del motor: era un tiron garantizado en el peor momento posible
    // (justo despues de que el jugador dio la orden). Ahora hay UN material
    // compartido con el Shader.Find resuelto una sola vez, y un pool con
    // tope duro que recicla el marcador mas viejo en vez de crear uno
    // nuevo -- el mismo criterio que DebrisPool, DecalPool y
    // MuzzleLightPool.
    //
    // La animacion pasa de corrutina a Update(): una corrutina por orden
    // tambien es basura por orden, y un objeto pooleado puede ser robado a
    // mitad de animacion (habria que acordarse de cortar la corrutina).
    public class OrderMarkerFx : MonoBehaviour
    {
        public static readonly Color MoveColor = new Color(0.35f, 0.85f, 0.35f);
        public static readonly Color AttackColor = new Color(0.92f, 0.2f, 0.18f);
        public static readonly Color MountColor = new Color(0.25f, 0.55f, 0.95f);
        public static readonly Color FollowColor = new Color(0.85f, 0.7f, 0.2f);

        // CUPO. Un lote de ordenes es un marcador POR SOLDADO, asi que el
        // tope tiene que cubrir la escuadra entera de una: 64 aguanta el
        // caso citado de 50 unidades con margen, y es el mismo numero que
        // DebrisPool. Los marcadores inmediatos viven 0.6 s, asi que en
        // juego real el pool casi nunca esta lleno; el tope existe para que
        // el peor caso (ordenes en cola, que NO se autodestruyen) tampoco
        // pueda crecer sin limite.
        public static int Budget => 64;

        // Contadores de solo lectura para verificacion: ActiveCount NUNCA
        // puede pasar de Budget, ese es el punto de un tope duro.
        public static int ActiveCount { get { Purge(); return inUse.Count; } }
        public static int TotalCount { get { Purge(); return all.Count; } }

        // Mas de 8 marcas verticales en un mismo marcador ya son ilegibles
        // (se solapan entre si): a partir de ahi la cola se lee por los
        // marcadores, no por los pips. El tope tambien acota cuantos cubos
        // hijos puede acumular un marcador reusado.
        const int MaxPips = 8;

        // --- Pool -----------------------------------------------------

        static readonly List<OrderMarkerFx> all = new List<OrderMarkerFx>();
        static readonly Queue<OrderMarkerFx> free = new Queue<OrderMarkerFx>();
        // Orden de uso: el frente es el marcador activo mas viejo, el
        // primero en ser reciclado cuando hace falta lugar.
        static readonly List<OrderMarkerFx> inUse = new List<OrderMarkerFx>();
        static Transform root;

        // El pool es estado de runtime: no sobrevive a un domain reload ni a
        // un cambio de escena, y las referencias quedan apuntando a objetos
        // destruidos. Se limpia y se rearma solo.
        public static void ResetIfStale()
        {
            if (root != null) return;
            all.Clear();
            free.Clear();
            inUse.Clear();
            QueuedMarkers.Clear();
        }

        // Una reconstruccion de escena destruye los GameObjects pero no
        // vacia estas listas (son estaticas): quedan entradas "fake-null" de
        // Unity que pasan un chequeo de referencia de C# pero explotan al
        // tocarles el transform. Hay que purgarlas antes de repartir, no
        // confiar en que la lista este sana.
        static void Purge()
        {
            all.RemoveAll(x => x == null);
            inUse.RemoveAll(x => x == null);
            QueuedMarkers.RemoveAll(x => x == null);
        }

        // Entrar en Play mode NO destruye los objetos de la escena, pero SI
        // reinicia los estaticos: el root creado en tiempo de edicion sigue
        // vivo mientras las listas que lo indexaban quedan vacias, y sus
        // hijos pasan a ser huerfanos fuera de todo cupo. Al rearmarse, el
        // pool barre lo que quedo suelto -- incluidos los marcadores que las
        // versiones viejas de este archivo dejaban serializados en la
        // escena.
        static void DestroyOrphans()
        {
            foreach (var m in Object.FindObjectsByType<OrderMarkerFx>(FindObjectsInactive.Include))
            {
                if (m == null || all.Contains(m)) continue;
                if (Application.isPlaying) Object.Destroy(m.gameObject);
                else Object.DestroyImmediate(m.gameObject);
            }
        }

        static void EnsureRoot()
        {
            if (root != null) return;
            DestroyOrphans();
            var go = new GameObject("OrderMarkerPool");
            // DontSaveInEditor|DontSaveInBuild y NO DontSave: DontSave ademas
            // impide destruir el objeto al cargar una escena, con lo cual el
            // root de tiempo de edicion sobreviviria como huerfano. Ver el
            // comentario largo en DebrisPool.
            go.hideFlags = HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild;
            root = go.transform;
        }

        static OrderMarkerFx Create()
        {
            var go = new GameObject("OrderMarker");
            // hideFlags va en CADA pieza, no solo en el root: los flags NO
            // se heredan (ver DebrisPool). Sin esto lo creado en tiempo de
            // edicion queda serializado en la escena y al entrar en Play
            // mode conviven los guardados con los del pool nuevo.
            go.hideFlags = HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild;
            go.transform.SetParent(root, false);

            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = true; // el propio marcador decide burst unico (orden inmediata) o goteo sostenido (orden en cola)
            main.playOnAwake = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.6f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.7f, 1.7f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.14f, 0.28f);
            main.maxParticles = 40;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 0f; // Launch* decide

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radiusThickness = 0f; // solo el borde: anillo de chispas, no disco solido
            shape.radius = 1.1f;

            var velOverLifetime = ps.velocityOverLifetime;
            velOverLifetime.enabled = true;
            velOverLifetime.space = ParticleSystemSimulationSpace.World;
            // x/z en el mismo modo (TwoConstants) que y, si no Unity tira
            // "Particle Velocity curves must all be in the same mode".
            velOverLifetime.x = new ParticleSystem.MinMaxCurve(0f, 0f);
            velOverLifetime.y = new ParticleSystem.MinMaxCurve(0.5f, 1.3f); // suben un poco, como chispas
            velOverLifetime.z = new ParticleSystem.MinMaxCurve(0f, 0f);

            var colorOverLifetime = ps.colorOverLifetime;
            colorOverLifetime.enabled = true;
            var gradiente = new Gradient();
            gradiente.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0.95f, 0f), new GradientAlphaKey(0f, 1f) });
            colorOverLifetime.color = gradiente;

            var rend = go.GetComponent<ParticleSystemRenderer>();
            rend.renderMode = ParticleSystemRenderMode.Mesh;
            rend.mesh = ParticleMaterialFactory.MallaEsfera();
            rend.material = ParticleMaterialFactory.CreateTransparent(Color.white);
            rend.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            // Pedido explicito: "los rayos de objetivo... no reciben
            // sombras" -- estan pegados al piso, asi que un arbol o un
            // soldado tapando la luz encima tiene que oscurecerlos como a
            // cualquier otra cosa del suelo, o se leen como flotando/pegados
            // encima de la escena en vez de parte de ella.
            rend.receiveShadows = true;

            var fx = go.AddComponent<OrderMarkerFx>();
            fx.particulas = ps;
            go.SetActive(false);
            all.Add(fx);
            return fx;
        }

        static OrderMarkerFx Take()
        {
            ResetIfStale();
            EnsureRoot();
            Purge();

            OrderMarkerFx m = null;
            while (free.Count > 0 && m == null) m = free.Dequeue();

            if (m == null)
            {
                // La segunda condicion es una red de seguridad: si por una
                // purga quedara el cupo lleno pero nada en uso, no habria a
                // quien reciclar y indexar inUse[0] reventaria.
                if (all.Count < Budget || inUse.Count == 0)
                {
                    m = Create();
                }
                else
                {
                    // Presupuesto agotado: se recicla el mas viejo EN USO. Es
                    // lo que hace que el tope sea real y no una sugerencia.
                    m = inUse[0];
                    inUse.RemoveAt(0);
                    m.Recycle();
                }
            }

            inUse.Add(m);
            return m;
        }

        static void Release(OrderMarkerFx m)
        {
            if (m == null) return;
            inUse.Remove(m);
            if (!free.Contains(m)) free.Enqueue(m);
        }

        // Devuelve todo lo activo al pool. Existe para el Edit mode, donde
        // Update() NO corre y por lo tanto ningun marcador se recicla solo.
        // Vaciado REAL, no reciclado. RecycleAll devuelve los marcadores al
        // pool pero los objetos siguen existiendo, y como el root se crea
        // con DontSaveInEditor|DontSaveInBuild no lo destruye la carga de
        // una escena: quedan colgando fuera de toda escena.
        //
        // Medido: 13 marcadores puestos, SceneManager.LoadScene de la misma
        // escena, y 7 seguian VISIBLES sobre el mapa nuevo. Es el mismo
        // defecto que reporto el usuario para los decals ("Al re cargar la
        // escena no se limpian los decals") y este cuarto pool se me habia
        // escapado: cuando lo mire la primera vez sus marcadores estaban
        // inactivos de casualidad y lo di por sano.
        public static void LimpiarTodo()
        {
            for (int i = 0; i < all.Count; i++)
            {
                var m = all[i];
                if (m == null) continue;
                if (Application.isPlaying) Object.Destroy(m.gameObject);
                else Object.DestroyImmediate(m.gameObject);
            }
            all.Clear();
            free.Clear();
            inUse.Clear();
            if (root != null)
            {
                if (Application.isPlaying) Object.Destroy(root.gameObject);
                else Object.DestroyImmediate(root.gameObject);
                root = null;
            }
        }

        public static void RecycleAll()
        {
            Purge();
            for (int i = inUse.Count - 1; i >= 0; i--)
            {
                var m = inUse[i];
                if (m == null) continue;
                m.Recycle();
                if (!free.Contains(m)) free.Enqueue(m);
            }
            inUse.Clear();
        }

        // --- Material compartido -------------------------------------

        static Material sharedMaterial;

        // El Shader.Find se paga UNA vez en toda la partida, no una por
        // soldado ordenado. El material puede quedar destruido por una
        // recarga de escena (no es un asset guardado), por eso el getter lo
        // rehace en vez de asumir que sigue vivo.
        static Material SharedMaterial
        {
            get
            {
                if (sharedMaterial == null) sharedMaterial = SafeMaterial.CreateShared();
                return sharedMaterial;
            }
        }

        static MaterialPropertyBlock propertyBlock;
        static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        static readonly int ColorId = Shader.PropertyToID("_Color");

        // Con el material COMPARTIDO, escribir renderer.sharedMaterial.color
        // pintaria de ese color TODOS los marcadores vivos a la vez (una
        // orden de ataque volveria rojos los marcadores de movimiento que
        // siguen en pantalla). El color va por MaterialPropertyBlock, que es
        // por-renderer.
        //
        // Se escriben las dos propiedades porque el shader puede ser el de
        // URP (_BaseColor) o el Standard de fallback (_Color): cual de los
        // dos existe depende de cual encontro el Shader.Find.
        static void ApplyColor(Renderer rend, Color c)
        {
            if (rend == null) return;
            if (rend.sharedMaterial == null) rend.sharedMaterial = SharedMaterial;
            if (propertyBlock == null) propertyBlock = new MaterialPropertyBlock();
            rend.GetPropertyBlock(propertyBlock);
            propertyBlock.SetColor(BaseColorId, c);
            propertyBlock.SetColor(ColorId, c);
            rend.SetPropertyBlock(propertyBlock);
        }

        // --- API publica ---------------------------------------------

        // orderIndex 0 = orden inmediata (marcador normal, se desvanece).
        // 1..n = posicion en la cola planificada: el marcador se queda fijo
        // hasta que ese tramo se cumple, y se dibuja con tantas marcas
        // verticales como su numero de orden -- con varios puntos encolados
        // los marcadores eran indistinguibles entre si y no se podia leer la
        // secuencia planificada.
        public static void Spawn(Vector3 position, Color color, int orderIndex, float duration = 0.6f)
        {
            if (orderIndex <= 0) { Spawn(position, color, duration); return; }
            var m = Take();
            if (m == null) return;
            m.LaunchQueued(position, color, orderIndex);
            QueuedMarkers.Add(m.gameObject);
        }

        // Pedido de pulido: sin pulsos de colores en el piso (los marcadores de cola del plan RTS se mantienen).
        public const bool PulsosEnElPiso = false;

        public static void Spawn(Vector3 position, Color color, float duration = 0.6f)
        {
            if (!PulsosEnElPiso) return;
            var m = Take();
            if (m == null) return;
            m.LaunchFading(position, color, duration);
        }

        // Los marcadores de cola no se desvanecen solos: representan un plan
        // todavia pendiente. Los limpia quien cancela o consume la orden.
        public static readonly List<GameObject> QueuedMarkers = new List<GameObject>();

        public static void ClearQueuedMarkers()
        {
            // Recycle() se auto-quita de QueuedMarkers, asi que se recorre
            // hacia atras por indice: modificar la lista mientras se itera
            // hacia adelante saltearia elementos.
            for (int i = QueuedMarkers.Count - 1; i >= 0; i--)
            {
                var go = QueuedMarkers[i];
                if (go == null) continue;
                var fx = go.GetComponent<OrderMarkerFx>();
                if (fx != null)
                {
                    // Se devuelve al pool, NO se destruye: destruirlo haria
                    // que la proxima orden tenga que crear el primitivo otra
                    // vez, que es exactamente lo que este pool evita.
                    fx.Recycle();
                    Release(fx);
                }
                else
                {
                    // Resto de una version vieja (sin pool): se destruye.
                    if (Application.isPlaying) Destroy(go);
                    else DestroyImmediate(go);
                }
            }
            QueuedMarkers.Clear();
        }

        // Marcador de un recorrido TRAZADO pero todavia no ejecutado
        // (TrazadoDeCamino). Es un plan del jugador, no de ningun soldado,
        // asi que la limpieza automatica de abajo NO lo toca: lo suelta
        // TrazadoDeCamino (al ejecutar o al descartar).
        public static OrderMarkerFx SpawnPlan(Vector3 position, Color color, int orderIndex)
        {
            var m = Take();
            if (m == null) return null;
            m.LaunchQueued(position, color, Mathf.Max(1, orderIndex));
            m.esPlan = true;
            QueuedMarkers.Add(m.gameObject);
            return m;
        }

        public static void ReleasePlan(OrderMarkerFx m)
        {
            // esPlan: si el marcador ya se solto por otro camino ([X]) y el
            // pool lo reutilizo para otra cosa, no se le toca.
            if (m == null || !m.esPlan) return;
            m.Recycle();
            Release(m);
        }

        // Tolerancia para decir "este soldado todavia va a ese punto".
        // Los puntos se comparan tal cual se encolaron (mismo Vector3), asi
        // que alcanza con perdonar el redondeo de coma flotante.
        const float ToleranciaDePunto = 0.05f;

        // Un marcador de cola sobrevive SOLO mientras algun soldado vivo lo
        // tenga como orden en curso o en su cola. Asi se limpia solo cuando
        // el tramo se cumple, cuando el recorrido termina y cuando llega una
        // orden nueva a otro lado (esa borra la cola vieja del soldado).
        // Antes los marcadores numerados solo se borraban con [X]: se
        // acumulaban en pantalla recorrido tras recorrido.
        public static bool HayOrdenPendienteEn(Vector3 punto)
        {
            var todos = ActorRegistry.All;
            foreach (var soldado in todos)
            {
                if (soldado == null || soldado.Health == null || !soldado.Health.IsAlive) continue;
                var cerebro = soldado.Brain;
                if (cerebro == null) continue;

                var actual = cerebro.PendingMoveDestination;
                if (actual.HasValue && MismoPunto(actual.Value, punto)) return true;
                foreach (var enCola in cerebro.QueuedDestinations)
                    if (MismoPunto(enCola, punto)) return true;
            }
            return false;
        }

        static bool MismoPunto(Vector3 a, Vector3 b)
        {
            float dx = a.x - b.x, dz = a.z - b.z;
            return dx * dx + dz * dz <= ToleranciaDePunto * ToleranciaDePunto;
        }

        // Barrido explicito (lo usa Update por marcador; existe aparte para
        // el Edit mode de la suite, donde Update no corre). Devuelve
        // cuantos marcadores solto.
        public static int PurgarCompletados()
        {
            Purge();
            int soltados = 0;
            for (int i = QueuedMarkers.Count - 1; i >= 0; i--)
            {
                var go = QueuedMarkers[i];
                if (go == null) continue;
                var fx = go.GetComponent<OrderMarkerFx>();
                if (fx == null || fx.esPlan || HayOrdenPendienteEn(fx.puntoDeCola)) continue;
                fx.Recycle();
                Release(fx);
                soltados++;
            }
            return soltados;
        }

        static bool shaderWarmed;

        // La primera vez que se pinta un cilindro con este shader, Unity
        // compila esa variante y el frame se traba (a veces sale
        // directamente negro si justo se saca una captura ahi). Se
        // precalienta uno, bien lejos y chiquito, apenas se arma el nivel,
        // para que la primera orden real del jugador ya encuentre el shader
        // listo.
        public static void Prewarm()
        {
            if (shaderWarmed) return;
            shaderWarmed = true;
            Spawn(new Vector3(0f, -500f, 0f), MoveColor, 0.05f);

            // Update() NO corre en Edit mode, asi que el marcador de
            // precalentamiento se quedaria ocupando una plaza del cupo para
            // siempre. Antes esto se resolvia destruyendo TODOS los
            // OrderMarkerFx de la escena; ahora eso arrasaria con el pool,
            // asi que simplemente se devuelve lo activo a la cola de libres.
            // (Ya no queda basura serializada: los objetos del pool llevan
            // DontSaveInEditor.)
            if (!Application.isPlaying) RecycleAll();
        }

        // --- Instancia ------------------------------------------------

        bool fading;
        bool esPlan;
        bool esDeCola;
        Vector3 puntoDeCola;
        Vector3 puntoDeOrden;
        float proximoChequeo;
        float age;
        float ageCola;
        float tFinal;
        bool finalizando;
        float duration;

        // Los campos privados de un MonoBehaviour no sobreviven a un domain
        // reload: se vuelve a buscar el componente en vez de darlo por
        // cacheado.
        ParticleSystem particulasCache;
        ParticleSystem particulas
        {
            get
            {
                if (particulasCache == null) particulasCache = GetComponent<ParticleSystem>();
                return particulasCache;
            }
            set => particulasCache = value;
        }

        GameObject customShape;
        Transform quad;
        MeshRenderer quadRend;
        Color colorBase = Color.white;
        float escalaBase = 1.3f;

        // Bug #068: anillo de destino ANIMADO. El quad usa UN material compartido (ShapeMarkerFx.MaterialDeDestino) y el color/alfa de
        // cada marcador va por MaterialPropertyBlock: ya no se clona un material en cada orden (antes cada reuso del marcador
        // hacia Instantiate sin destruir el anterior = fuga).
        void EnsureCustomShape(Color color, float scale)
        {
            if (customShape == null)
            {
                customShape = new GameObject("MarcadorObjetivo");
                customShape.hideFlags = HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild;
                customShape.transform.SetParent(transform, false);
                customShape.transform.localPosition = Vector3.zero;
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
                q.name = "Quad";
                q.hideFlags = HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild;
                var col = q.GetComponent<Collider>();
                if (col != null) { if (Application.isPlaying) SP.Core.Decorado.SinColision(col); else DestroyImmediate(col); }
                q.transform.SetParent(customShape.transform, false);
                quad = q.transform;
                quadRend = q.GetComponent<MeshRenderer>();
                quadRend.sharedMaterial = ShapeMarkerFx.MaterialDeDestino();
                quadRend.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                quadRend.receiveShadows = false;
            }
            else if (quad == null)
            {
                quad = customShape.transform.Find("Quad");
                quadRend = quad != null ? quad.GetComponent<MeshRenderer>() : null;
            }
            colorBase = color;
            escalaBase = scale;
            AplicarAnillo(1f, AlfaInicial, 0f);
            customShape.SetActive(true);
        }

        public const float PeriodoDelAnillo = 1.2f;       // un ciclo de expansion
        public const float GiroDelAnillo = 90f;           // grados por segundo
        public const float EscalaFinalDelCiclo = 1.8f;
        public const float AlfaInicial = 0.9f;
        public const float DuracionDelPulsoFinal = 0.35f;
        public const float VidaMaximaDelAnillo = 60f;     // red de seguridad: una orden que nunca se cumple no deja el anillo para siempre

        // Estado visible (la suite lo lee).
        public float EscalaActual { get; private set; }
        public float AlfaActual { get; private set; }
        public float AnguloActual { get; private set; }
        public bool PulsoFinal => finalizando;
        public Vector3 PuntoDeOrden => puntoDeOrden;

        static MaterialPropertyBlock bloqueAnillo;

        // escala relativa al radio base, alfa y angulo (grados) del giro.
        void AplicarAnillo(float escala, float alfa, float angulo)
        {
            EscalaActual = escala; AlfaActual = alfa; AnguloActual = angulo;
            if (quad == null) return;
            float lado = escalaBase * 2f * escala;
            quad.localScale = new Vector3(lado, lado, 1f);
            quad.localRotation = Quaternion.Euler(90f, 0f, 0f) * Quaternion.Euler(0f, 0f, -angulo);
            if (quadRend == null) return;
            if (bloqueAnillo == null) bloqueAnillo = new MaterialPropertyBlock();
            var c = colorBase; c.a = alfa;
            quadRend.GetPropertyBlock(bloqueAnillo);
            bloqueAnillo.SetColor(BaseColorId, c);
            bloqueAnillo.SetColor(ColorId, c);
            quadRend.SetPropertyBlock(bloqueAnillo);
        }

        // Marcador de cola: ancla fija, solo gira (todavia es un plan pendiente).
        void AnimarCola(float dt)
        {
            ageCola += dt;
            AplicarAnillo(1f, 0.85f, ageCola * GiroDelAnillo);
        }

        // Orden inmediata: el anillo gira, se expande de 1.0 a 1.8 en 1.2 s y se desvanece de 0.9 a 0, en bucle mientras la orden sigue
        // en camino; al cumplirse (o cancelarse) hace un pulso final y se va.
        void AnimarBucle(float dt)
        {
            age += dt;
            if (!finalizando)
            {
                bool vencio = age >= VidaMaximaDelAnillo;
                if (!vencio && age >= duration && Time.time >= proximoChequeo)
                {
                    proximoChequeo = Time.time + 0.15f;
                    vencio = !HayOrdenPendienteEn(puntoDeOrden);
                }
                if (vencio) { finalizando = true; tFinal = 0f; }
            }

            if (finalizando)
            {
                tFinal += dt;
                float k = Mathf.Clamp01(tFinal / DuracionDelPulsoFinal);
                // Pulso final: el anillo salta un poco mas brillante y se abre rapido.
                AplicarAnillo(Mathf.Lerp(1f, 2.3f, 1f - (1f - k) * (1f - k)), Mathf.Lerp(1f, 0f, k), age * GiroDelAnillo);
                if (k >= 1f) { Recycle(); Release(this); }
                return;
            }

            float c = Mathf.Repeat(age, PeriodoDelAnillo) / PeriodoDelAnillo;
            float entrada = Mathf.Clamp01(c / 0.08f);
            AplicarAnillo(Mathf.Lerp(1f, EscalaFinalDelCiclo, c), AlfaInicial * (1f - c) * entrada, age * GiroDelAnillo);
        }

        // Para la suite: el marcador activo mas cercano (en el plano) a un punto.
        public static OrderMarkerFx MasCercanoA(Vector3 punto, float radio = 1.5f)
        {
            Purge();
            OrderMarkerFx mejor = null; float md = radio * radio;
            for (int i = 0; i < inUse.Count; i++)
            {
                var m = inUse[i];
                if (m == null || !m.gameObject.activeInHierarchy) continue;
                var d = m.transform.position - punto; d.y = 0f;
                if (d.sqrMagnitude <= md) { md = d.sqrMagnitude; mejor = m; }
            }
            return mejor;
        }

        // Bug #068: en la Operacion el asfalto esta a y = 0.08, asi que un anillo fijo a y = 0.05 quedaba ENTERRADO (el destino no se veia).
        // Se apoya sobre la malla de navegacion (que sigue al piso) y cae al 0.05 de siempre si no hay malla cerca (suite headless).
        static float AlturaDelPiso(Vector3 p)
        {
            if (Application.isPlaying && UnityEngine.AI.NavMesh.SamplePosition(p, out var h, 1.6f, UnityEngine.AI.NavMesh.AllAreas))
                return h.position.y + 0.06f;
            return 0.05f;
        }

        void LaunchFading(Vector3 position, Color color, float durationSeconds)
        {
            gameObject.name = "OrderMarker";
            gameObject.SetActive(true);
            transform.position = new Vector3(position.x, AlturaDelPiso(position), position.z);

            esDeCola = false;
            puntoDeOrden = position;
            proximoChequeo = 0f;
            finalizando = false;
            EnsureCustomShape(color, 1.3f);
            SetPipCount(0, color);
            
            // Apagar particulas heredadas
            particulas.Clear(true);
            particulas.Stop(true);

            duration = Mathf.Max(0.01f, durationSeconds);
            age = 0f;
            fading = true;
            AnimarBucle(0f);
        }

        void LaunchQueued(Vector3 position, Color color, int orderIndex)
        {
            gameObject.name = "OrderMarker_Queued_" + orderIndex;
            gameObject.SetActive(true);
            puntoDeCola = position;
            esDeCola = true;
            esPlan = false;
            finalizando = false;
            ageCola = 0f;
            proximoChequeo = Time.time + 0.3f;
            transform.position = new Vector3(position.x, AlturaDelPiso(position), position.z);

            EnsureCustomShape(color, 0.9f);
            SetPipCount(Mathf.Min(orderIndex, MaxPips), color);

            particulas.Clear(true);
            particulas.Stop(true);

            age = 0f;
            fading = false;
        }

        // Los pips son hijos del marcador y se reusan CON el: se activan los
        // primeros `count` y se apagan los demas, en vez de crear y destruir
        // cubos en cada orden. Se reconocen por nombre (y no por una lista
        // cacheada) porque los campos privados se pierden en el domain reload y
        // los hijos no: la lista quedaria vacia con los cubos todavia colgando,
        // y se duplicarian.
        // Bug #068: el anillo (MarcadorObjetivo) tambien es hijo del marcador. Antes este bucle recorria TODOS los hijos, asi que
        // apagaba el anillo cuando count = 0 (la orden inmediata no mostraba nada) y le ponia a la fuerza la escala de un pip
        // (0.12 x 12 x 0.12) cuando era una orden de cola. Ahora solo toca los pips.
        const string NombreDelPip = "OrderMarkerPip";

        void SetPipCount(int count, Color color)
        {
            int pips = 0;
            for (int i = 0; i < transform.childCount; i++) if (transform.GetChild(i).name == NombreDelPip) pips++;
            while (pips < count) { CreatePip(); pips++; }

            int n = 0;
            for (int i = 0; i < transform.childCount; i++)
            {
                var pip = transform.GetChild(i);
                if (pip.name != NombreDelPip) continue;
                bool on = n < count;
                if (pip.gameObject.activeSelf != on) pip.gameObject.SetActive(on);
                if (on)
                {
                    // Marca vertical de 1.4 m de alto, una por numero de orden, repartidas a lo ancho del anillo.
                    pip.localScale = new Vector3(0.1f, 1.4f, 0.1f);
                    pip.localPosition = new Vector3((n - (count - 1) * 0.5f) * 0.22f, 0.7f, 0f);
                    ApplyColor(pip.GetComponent<MeshRenderer>(), color);
                }
                n++;
            }
        }

        void CreatePip()
        {
            var pip = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pip.name = NombreDelPip;
            pip.hideFlags = HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild;
            var col = pip.GetComponent<Collider>();
            if (col != null)
            {
                if (Application.isPlaying) SP.Core.Decorado.SinColision(col);
                else DestroyImmediate(col);
            }
            pip.transform.SetParent(transform, false);
            var pipRend = pip.GetComponent<MeshRenderer>();
            pipRend.sharedMaterial = SharedMaterial;
            pipRend.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            pipRend.receiveShadows = true;
            pip.SetActive(false);
        }

        void Update()
        {
            if (esDeCola)
            {
                AnimarCola(Time.deltaTime);
                if (esPlan) return;
                if (Time.time < proximoChequeo) return;
                proximoChequeo = Time.time + 0.15f;
                if (!HayOrdenPendienteEn(puntoDeCola))
                {
                    Recycle();
                    Release(this);
                }
                return;
            }
            if (!fading) return;

            // El test automatico (HeadlessTestRunner) dispara ordenes en Edit
            // mode, donde ni las corrutinas ni Update corren: alla el
            // marcador no llega nunca a este punto y lo unico que lo acota es
            // el tope duro del pool (o RecycleAll).
            AnimarBucle(Time.deltaTime);
        }

        // No destruye: apaga y deja el marcador listo para el proximo uso.
        // Es lo que convierte el cupo en un tope real en vez de una
        // sugerencia.
        public void Recycle()
        {
            fading = false;
            esPlan = false;
            esDeCola = false;
            finalizando = false;
            age = 0f;
            ageCola = 0f;
            // Si estaba haciendo de marcador de cola, deja de representar un
            // plan pendiente: sale de la lista publica antes de apagarse.
            QueuedMarkers.Remove(gameObject);
            if (particulas != null)
            {
                particulas.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                var emission = particulas.emission;
                emission.rateOverTime = 0f;
            }
            gameObject.SetActive(false);
        }
    }
}
