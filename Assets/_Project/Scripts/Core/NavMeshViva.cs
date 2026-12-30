using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Unity.AI.Navigation;

namespace SP.Core
{
    // EL NAVMESH QUE SE QUEDABA CON LOS MUROS EN PIE.
    //
    // El NavMesh se hornea en el editor y en partida no cambiaba nunca. Cuando un obstaculo se derrumbaba (carga del asalto,
    // disparos, aplastamiento) NavService rehacia su grilla, pero el NavMeshAgent seguia planificando contra la malla vieja:
    // alrededor de un muro caido todos rodeaban un obstaculo que ya no existe. Medido con la muralla este del fortin: el hueco
    // de 2 m dejaba una ruta de 117 m (153 m con el porton del norte); el civil la recorria y se trababa en una esquina de la
    // muralla sur, mientras los aliados cruzaban porque en combate caminan directo.
    //
    // Aca se rehace el NavMesh en juego, tras un derrumbe, con los COLLIDERS de la escena como fuente (la malla visual no se
    // puede leer en un build). El NavMeshSurface lo hace entero y en segundo plano: 7-50 ms en el hilo principal (juntar las
    // fuentes) y ~0,1 s hasta terminar. Rehacer solo los tiles cercanos NO sirve: la grilla de tiles no se conoce desde afuera y un
    // tile reconstruido con fuentes parciales queda vacio.
    public static class NavMeshViva
    {
        // Espera tras el ultimo derrumbe: una explosion en cadena tira varios obstaculos juntos y alcanza con un solo rehorneado.
        public const float EsperaTrasDerrumbe = 0.8f;
        // Y entre un rehorneado y el siguiente (un tiroteo contra coberturas puede tirar una cada pocos segundos).
        public const float IntervaloMinimo = 2f;
        // Pedido "picos de ms con muchos cohetes": rehacer la malla cuesta 7-50 ms en el hilo principal. Si ya se rehizo hace poco (una rafaga de derrumbes sostenida),
        // el siguiente espera mas: 2 s la primera vez, 5 s si el rehorneo anterior fue hace menos de 12 s. La malla vieja se queda unos segundos mas, nada mas.
        public const float IntervaloEnRafaga = 5f, VentanaDeRafaga = 12f;
        static float penultimoRehacer = -999f;
        // Capa de los fragmentos que salen de un muro roto (Fragmentador.LayerSinRayos): cuerpos sueltos, no paredes.
        const int CapaDeFragmentos = SP.Presentation.Fragmentador.LayerSinRayos;

        static float reloj;
        static float ultimoRehacer = -999f;
        static float rehacerEn = -1f;
        static readonly List<AsyncOperation> enCurso = new List<AsyncOperation>();
        static readonly HashSet<NavMeshSurface> preparadas = new HashSet<NavMeshSurface>();

        // Cuantas veces se pidio / termino un rehorneado. AiBrain compara contra esta Version para rehacer la ruta del agent
        // con la malla nueva en vez de seguir la vieja.
        public static int Version { get; private set; }
        public static int Pedidos { get; private set; }
        public static float UltimaDuracion { get; private set; }   // segundos de reloj desde que se lanzo hasta que termino
        static float inicio;
        // Tirones en la fuga del tanque: cada derrumbe pedia un rehorneo entero (7-50 ms en el hilo principal) y el tanque derriba cosas
        // seguido. Mientras maneja el tanque nadie planifica por NavMesh (los montados no caminan, las camionetas siguen un objetivo), asi que
        // el director pausa el rehorneo y el pedido queda pendiente hasta que termina la fuga.
        public static bool Pausado;
        // sub06: con todos los hilos, el primer derrumbe dejaba a la fisica esperando su turno (PxScene.simulate de 200-300 ms
        // en 4 nucleos). Un solo hilo: la malla tarda mas en estar lista, el juego no se traba. 0 = todos (solo para medir).
        public static int HilosDeHorneado = 1;
        public static bool Rehaciendo => enCurso.Count > 0 || rehacerEn >= 0f;

        // Los estaticos sobreviven a "Enter Play Mode" sin recarga de dominio.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetearAlCargar()
        {
            reloj = 0f;
            ultimoRehacer = -999f; penultimoRehacer = -999f;
            rehacerEn = -1f;
            enCurso.Clear();
            preparadas.Clear();
            fuentesCache.Clear(); componentesCache.Clear(); rehorneosDesdeCompleta = 0;
            Version = 0;
            Pedidos = 0;
            Pausado = false;
        }

        // Un obstaculo cayo (o aparecio uno nuevo): hay que rehacer la malla de navegacion.
        public static void Solicitar()
        {
            if (!Application.isPlaying) return;
            Pedidos++;
            rehacerEn = reloj + EsperaTrasDerrumbe;
        }

        // Mismo camino de simulacion que el resto (WorldSimulationDriver.Step).
        public static void Tick(float dt)
        {
            reloj += dt;

            for (int i = enCurso.Count - 1; i >= 0; i--)
            {
                if (enCurso[i] != null && !enCurso[i].isDone) continue;
                enCurso.RemoveAt(i);
                if (enCurso.Count == 0)
                {
                    Version++;   // terminaron todas: las rutas planeadas con la malla vieja ya no valen
                    UltimaDuracion = Time.realtimeSinceStartup - inicio;
                }
            }

            if (Pausado || rehacerEn < 0f || reloj < rehacerEn || enCurso.Count > 0) return;
            float intervalo = reloj - penultimoRehacer < VentanaDeRafaga ? IntervaloEnRafaga : IntervaloMinimo;
            if (reloj - ultimoRehacer < intervalo) return;   // el pedido sigue pendiente: sale apenas pase el intervalo
            rehacerEn = -1f;
            penultimoRehacer = ultimoRehacer;
            ultimoRehacer = reloj;
            Rehacer();
        }

        static void Rehacer()
        {
            var surfaces = NavMeshSurface.activeSurfaces;
            if (surfaces.Count == 0) return;

            IgnorarVehiculos();
            inicio = Time.realtimeSinceStartup;
            for (int i = 0; i < surfaces.Count; i++)
            {
                var s = surfaces[i];
                if (s == null || s.navMeshData == null) continue;
                Preparar(s);
                var op = RehacerConCache(s) ?? s.UpdateNavMesh(s.navMeshData);
                enCurso.Add(op);
            }
            if (enCurso.Count == 0) return;
            GameLog.Line("NavMesh: se rehace tras un derrumbe");
        }

        // TIRON DE ~50-90 ms: juntar las ~4900 fuentes (CollectSources) recorre todos los colliders en el hilo principal y aloja ~6 MB
        // (GC). El horneado en si es asincrono y barato. Se juntan una vez y se reusan filtrando los colliders ya destruidos o apagados;
        // cada CadaTantasCompletas rehorneos se vuelve a juntar todo (por si aparecio algun obstaculo nuevo).
        const int CadaTantasCompletas = 12;
        static readonly Dictionary<NavMeshSurface, List<NavMeshBuildSource>> fuentesCache = new Dictionary<NavMeshSurface, List<NavMeshBuildSource>>();
        static readonly Dictionary<NavMeshSurface, List<Component>> componentesCache = new Dictionary<NavMeshSurface, List<Component>>();
        static readonly List<NavMeshBuildSource> fuentesVivas = new List<NavMeshBuildSource>(8192);
        static int rehorneosDesdeCompleta;
        static System.Reflection.MethodInfo miCollect, miBounds;
        static bool reflexionFallo;

        static AsyncOperation RehacerConCache(NavMeshSurface s)
        {
            if (reflexionFallo) return null;
            try
            {
                var bf = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
                if (miCollect == null)
                {
                    miCollect = typeof(NavMeshSurface).GetMethod("CollectSources", bf);
                    miBounds = typeof(NavMeshSurface).GetMethod("CalculateWorldBounds", bf);
                    if (miCollect == null || miBounds == null) { reflexionFallo = true; return null; }
                }
                bool completa = !fuentesCache.TryGetValue(s, out var cache) || cache == null || rehorneosDesdeCompleta >= CadaTantasCompletas;
                if (completa)
                {
                    cache = (List<NavMeshBuildSource>)miCollect.Invoke(s, null);
                    fuentesCache[s] = cache;
                    var comps = new List<Component>(cache.Count);
                    for (int i = 0; i < cache.Count; i++) comps.Add(cache[i].component);
                    componentesCache[s] = comps;
                    rehorneosDesdeCompleta = 0;
                }
                else rehorneosDesdeCompleta++;

                fuentesVivas.Clear();
                for (int i = 0; i < cache.Count; i++)
                {
                    var f = cache[i];
                    // Los volumenes "no caminable" no traen componente: se toman de nuevo abajo (el de un muro caido ya no esta).
                    if (f.shape == NavMeshBuildSourceShape.ModifierBox) continue;
                    var comp = componentesCache[s][i];
                    // Sin componente de origen se conserva; con collider se exige que siga vivo y encendido.
                    if (!ReferenceEquals(comp, null))
                    {
                        var c = comp as Collider;
                        if (comp == null || (c != null && (!c.enabled || !c.gameObject.activeInHierarchy))) continue;
                    }
                    fuentesVivas.Add(f);
                }
                AgregarVolumenes(s, fuentesVivas);
                var bounds = (Bounds)miBounds.Invoke(s, new object[] { fuentesVivas });
                var ajustes = s.GetBuildSettings();
                ajustes.maxJobWorkers = (uint)Mathf.Max(0, HilosDeHorneado);
                return NavMeshBuilder.UpdateNavMeshDataAsync(s.navMeshData, ajustes, fuentesVivas, bounds);
            }
            catch (System.Exception e)
            {
                reflexionFallo = true;
                GameLog.Line("NavMesh: cache de fuentes desactivada (" + e.GetType().Name + ")");
                return null;
            }
        }

        // Lo mismo que NavMeshSurface.AppendModifierVolumes, con los volumenes encendidos ahora.
        static void AgregarVolumenes(NavMeshSurface s, List<NavMeshBuildSource> fuentes)
        {
            foreach (var m in NavMeshModifierVolume.activeModifiers)
            {
                if ((s.layerMask.value & (1 << m.gameObject.layer)) == 0 || !m.AffectsAgentType(s.agentTypeID)) continue;
                if (s.collectObjects == CollectObjects.Children && !m.transform.IsChildOf(s.transform)) continue;
                var escala = m.transform.lossyScale;
                fuentes.Add(new NavMeshBuildSource
                {
                    shape = NavMeshBuildSourceShape.ModifierBox,
                    transform = Matrix4x4.TRS(m.transform.TransformPoint(m.center), m.transform.rotation, Vector3.one),
                    size = new Vector3(m.size.x * Mathf.Abs(escala.x), m.size.y * Mathf.Abs(escala.y), m.size.z * Mathf.Abs(escala.z)),
                    area = m.area
                });
            }
        }

        static void Preparar(NavMeshSurface s)
        {
            if (!preparadas.Add(s)) return;

            // Se trabaja sobre una COPIA de los datos horneados: rehornear el asset original lo dejaria modificado (en el editor al
            // salir de Play; en un build, hasta que se descargue) y reiniciar la mision arrancaria con los muros ya abiertos.
            var copia = Object.Instantiate(s.navMeshData);
            copia.name = s.navMeshData.name + " (viva)";
            s.RemoveData();
            s.navMeshData = copia;
            s.AddData();
            // El horneado del editor uso la malla visual; en juego no se puede leer (isReadable en un build), asi que se usan los colliders.
            s.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            s.layerMask = s.layerMask.value & ~(1 << CapaDeFragmentos);
            // Los soldados llevan collider y NavMeshAgent: no son paredes.
            s.ignoreNavMeshAgent = true;
            IgnorarArboles();
        }

        // ~1000 capsulas "ArbolCollider" (ArteMundo/ArbolesColliders) frenan el cuerpo del soldado pero NUNCA estuvieron en la malla
        // horneada (no tienen render). Con colliders entran todas: la malla triplica sus poligonos y las rutas largas (base -> refugio,
        // 300 m) salen PathPartial. Medido: sin ellas queda con los mismos caminos y menos poligonos que la horneada.
        static void IgnorarArboles()
        {
            var arte = RaicesDeEscena.Buscar("ArteMundo");
            var arboles = arte != null ? arte.transform.Find("ArbolesColliders") : null;
            if (arboles == null || arboles.GetComponent<NavMeshModifier>() != null) return;
            var m = arboles.gameObject.AddComponent<NavMeshModifier>();
            m.ignoreFromBuild = true;
            m.applyToChildren = true;
        }

        // Un vehiculo se mueve: su chasis no tiene que quedar horneado como pared en el lugar donde estaba.
        static void IgnorarVehiculos()
        {
            WorldSystemsRegistry.EnsurePopulated();
            var vehiculos = WorldSystemsRegistry.Vehicles;
            for (int i = 0; i < vehiculos.Count; i++)
            {
                var v = vehiculos[i];
                if (v == null || v.GetComponent<NavMeshModifier>() != null) continue;
                var m = v.gameObject.AddComponent<NavMeshModifier>();
                m.ignoreFromBuild = true;
                m.applyToChildren = true;
            }
        }
    }
}
