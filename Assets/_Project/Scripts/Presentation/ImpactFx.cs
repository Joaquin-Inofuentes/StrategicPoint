using System.Collections.Generic;
using UnityEngine;

namespace SP.Presentation
{
    // Mini-explosion al impactar: una esfera que se agranda rapido y
    // despues se achica hasta desaparecer, en el punto exacto del choque.
    // Un color distinto por tipo de superficie (enemigo/vehiculo/obstaculo/
    // suelo) para que se note a simple vista que le pego a que, igual que
    // el flash de la mirilla pero en el mundo, no en la UI.
    //
    // PRESUPUESTO DE EFECTOS: esto se llama en CADA impacto de bala. Antes
    // cada llamada hacia CreatePrimitive + Shader.Find + new Material y
    // confiaba en una corrutina para autodestruirse. Shader.Find es de las
    // llamadas mas caras del motor: en un tiroteo de escuadra eran decenas
    // por segundo, mas decenas de materiales que despues junta el
    // recolector con el tiron consiguiente. Ahora hay UN material
    // compartido (Shader.Find resuelto una sola vez, perezoso) y dos pools
    // con tope duro que reciclan el efecto mas viejo en vez de crear uno
    // nuevo -- el mismo criterio que DebrisPool, DecalPool y
    // MuzzleLightPool.
    //
    // La animacion pasa de corrutina a Update() por dos motivos: una
    // corrutina por spawn tambien es basura por impacto, y un objeto
    // pooleado puede ser robado a mitad de animacion (habria que acordarse
    // de cortar la corrutina). Con un temporizador propio el reciclado es
    // trivial.
    public class ImpactFx : MonoBehaviour
    {
        public static readonly Color EnemyColor = new Color(0.95f, 0.25f, 0.15f);
        public static readonly Color VehicleColor = new Color(0.3f, 0.55f, 0.95f);
        public static readonly Color ObstacleColor = new Color(0.75f, 0.75f, 0.78f);
        public static readonly Color GroundColor = new Color(0.55f, 0.42f, 0.28f);
        public static readonly Color ExplosionColor = new Color(0.95f, 0.55f, 0.1f);

        static readonly Color DustColor = new Color(0.62f, 0.56f, 0.46f);
        static readonly Color ArmorSparkColor = new Color(1f, 0.9f, 0.55f);

        // CUPOS. Las esferas son el efecto por impacto de bala y viven
        // 0.35 s como mucho: 48 en simultaneo aguantan mas de 130 impactos
        // por segundo (una escuadra entera disparando) antes de tener que
        // reciclar. Los anillos de onda expansiva solo salen en granadas de
        // tanque, son mucho mas raros y viven 0.6 s: con 8 sobra, y si
        // alguna vez hay 9 explosiones a la vez el anillo mas viejo es
        // justamente el que ya termino de enseniar su radio.
        public const int SphereBudget = 48;
        public const int RingBudget = 8;

        // Contadores de solo lectura para verificacion: ActiveCount NUNCA
        // puede pasar de Budget, ese es el punto de un tope duro.
        public static int Budget => SphereBudget + RingBudget;
        public static int ActiveCount => spheres.ActiveCount + rings.ActiveCount;

        static readonly ImpactFxPool spheres = new ImpactFxPool("ImpactFxPool", SphereBudget, CreateSphere);
        static readonly ImpactFxPool rings = new ImpactFxPool("ShockwaveRingPool", RingBudget, CreateRing);

        // Anillos de REVIVIR (bug #089): pool propio, asi 3 anillos por revivido no le sacan el cupo a las explosiones. No cuenta en
        // Budget/ActiveCount (los tests de arriba hablan de las esferas y los anillos de explosion).
        public const int ReviveRingBudget = 8;
        static readonly ImpactFxPool reviveRings = new ImpactFxPool("ReviveRingPool", ReviveRingBudget, CreateReviveRing);
        public static int ReviveRingsActive => reviveRings.ActiveCount;
        static Material materialDeAnillo;
        static Material MaterialDeAnillo
        {
            get
            {
                if (materialDeAnillo == null) materialDeAnillo = SafeMaterial.CreateLinea(Color.white);
                return materialDeAnillo;
            }
        }

        // --- Material compartido -------------------------------------

        static Material sharedMaterial;

        // El Shader.Find se paga UNA vez en toda la partida, no una por
        // impacto. El material puede quedar destruido por una recarga de
        // escena (no es un asset guardado), por eso el getter lo rehace en
        // vez de asumir que sigue vivo.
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
        // pintaria de ese color TODOS los impactos vivos a la vez (el chispazo
        // de blindaje volveria naranja la explosion de al lado). El color va
        // por MaterialPropertyBlock, que es por-renderer.
        //
        // Se escriben las dos propiedades porque el shader puede ser el de
        // URP (_BaseColor) o el Unlit/Color de fallback (_Color): cual de los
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

        // --- Fabricas de los dos tipos de efecto ---------------------

        static ImpactFx CreateSphere(Transform parent)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "ImpactFx";
            // hideFlags va en CADA pieza, no solo en el root: los flags NO
            // se heredan (ver DebrisPool). Sin esto lo creado en tiempo de
            // edicion queda serializado en la escena y al entrar en Play
            // mode conviven los guardados con los del pool nuevo.
            go.hideFlags = HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild;
            var col = go.GetComponent<Collider>();
            if (col != null)
            {
                if (Application.isPlaying) SP.Core.Decorado.SinColision(col);
                else Object.DestroyImmediate(col);
            }
            go.transform.SetParent(parent, false);

            var rend = go.GetComponent<MeshRenderer>();
            rend.sharedMaterial = SharedMaterial;

            var fx = go.AddComponent<ImpactFx>();
            go.SetActive(false);
            return fx;
        }

        static ImpactFx CreateRing(Transform parent)
        {
            var go = new GameObject("ShockwaveRing");
            go.hideFlags = HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild;
            go.transform.SetParent(parent, false);

            var line = go.AddComponent<LineRenderer>();
            line.loop = true;
            line.useWorldSpace = true;
            line.widthMultiplier = 0.18f;
            line.positionCount = 36;
            line.sharedMaterial = SharedMaterial;
            line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            var fx = go.AddComponent<ImpactFx>();
            go.SetActive(false);
            return fx;
        }

        // Anillo plano en el piso, con alfa por vertice (material sin luz que respeta el color de la linea).
        static ImpactFx CreateReviveRing(Transform parent)
        {
            var go = new GameObject("ReviveRing");
            go.hideFlags = HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild;
            go.transform.SetParent(parent, false);

            var line = go.AddComponent<LineRenderer>();
            line.loop = true;
            line.useWorldSpace = true;
            line.widthMultiplier = ReviveRingWidth;
            line.positionCount = 48;
            line.sharedMaterial = MaterialDeAnillo;
            line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            line.receiveShadows = false;
            line.enabled = false;

            var fx = go.AddComponent<ImpactFx>();
            go.SetActive(false);
            return fx;
        }

        // Entrar en Play mode NO destruye los objetos de la escena, pero SI
        // reinicia los estaticos: el root creado en tiempo de edicion sigue
        // vivo mientras las listas que lo indexaban quedan vacias, y sus
        // hijos pasan a ser huerfanos fuera de todo cupo. Al rearmarse, el
        // pool barre lo que quedo suelto. Ojo: las esferas y los anillos
        // comparten el componente ImpactFx, asi que hay que preguntarle a
        // los DOS pools antes de dar algo por huerfano.
        // Vaciado real, no reciclado: destruye los objetos y el root para
        // que una escena nueva empiece sin nada del anterior. Ver
        // SP.Presentation.LimpiezaDeEscena, que es quien lo llama.
        public static void ClearAll()
        {
            spheres.LimpiarTodo();
            rings.LimpiarTodo();
            reviveRings.LimpiarTodo();
            DestroyOrphans();
        }

        internal static void DestroyOrphans()
        {
            foreach (var fx in Object.FindObjectsByType<ImpactFx>(FindObjectsInactive.Include))
            {
                if (fx == null) continue;
                if (spheres != null && spheres.Contains(fx)) continue;
                if (rings != null && rings.Contains(fx)) continue;
                if (reviveRings != null && reviveRings.Contains(fx)) continue;
                if (Application.isPlaying) Object.Destroy(fx.gameObject);
                else Object.DestroyImmediate(fx.gameObject);
            }
        }

        // Devuelve todo lo activo al pool. Existe para el Edit mode, donde
        // Update() NO corre y por lo tanto ningun efecto se recicla solo:
        // sin esto, la suite headless dejaria el cupo ocupado para siempre.
        public static void RecycleAll()
        {
            spheres.RecycleAll();
            rings.RecycleAll();
            reviveRings.RecycleAll();
        }

        // --- API publica ---------------------------------------------

        public static void Spawn(Vector3 position, Color color, float peakScale = 0.55f, float duration = 0.35f)
        {
            var fx = spheres.Take();
            if (fx == null) return;
            fx.LaunchGrowShrink(position, color, peakScale, duration);
        }

        static bool shaderWarmed;

        // Igual que OrderMarkerFx.Prewarm: compila el shader lejos y chico
        // apenas se arma el nivel, asi el primer impacto real del jugador no
        // se traba (ni sale negro si justo se saca una captura ahi).
        public static void Prewarm()
        {
            if (shaderWarmed) return;
            shaderWarmed = true;
            Spawn(new Vector3(0f, -500f, 0f), EnemyColor, 0.1f, 0.05f);
            // En Edit mode nada avanza el temporizador: se devuelve a mano
            // para no dejar una plaza del cupo tomada.
            if (!Application.isPlaying) RecycleAll();
        }

        // Antes todos los impactos generaban el mismo efecto: un obus de
        // tanque se sentia igual que una bala de pistola y se perdia la
        // jerarquia entre armas. El danio ya viaja en el Projectile.
        public static void SpawnScaledByDamage(Vector3 position, Color color, int damage)
        {
            float scale = Mathf.Lerp(0.35f, 1.4f, Mathf.InverseLerp(5f, 60f, damage)) * EscalaVisualDeImpacto;
            Spawn(position, color, 0.55f * scale, 0.35f);
        }

        // EnvironmentHitKind ya distinguia el vehiculo, pero el efecto era el
        // mismo que contra el suelo: no se percibia que el blindaje resiste.
        // Chispas rapidas que salen rebotadas, no polvo de tierra.
        // Bug #187 ("que las explosiones del helicoptero y las mias se diferencien mucho: unas son metralleta, otras canon y explosiones"): el impacto
        // de la metralleta enemiga (helicoptero, camionetas) es un chispazo chico y rojizo con chispas que saltan; no levanta cubos ni nube de polvo.
        // Las explosiones del canon quedan grandes, con bola de fuego, escombros y el aro celeste de #162.
        static readonly Color ChispaDeMetralla = new Color(1f, 0.38f, 0.12f, 1f);
        public static void SpawnImpactoDeMetralla(Vector3 position, Vector3 surfaceNormal)
        {
            if (!Application.isPlaying) return;
            if (surfaceNormal.sqrMagnitude < 0.0001f) surfaceNormal = Vector3.up;
            Spawn(position, ChispaDeMetralla, 0.16f, 0.06f);
            SpriteFx.Lanzar("flare_01", position + surfaceNormal * 0.05f, new Color(1f, 0.55f, 0.3f, 1f), 0.25f, 0.8f, 0.07f, Random.Range(0f, 360f), default, 0f, 8);
            for (int i = 0; i < 4; i++)
            {
                var dir = Vector3.Slerp(surfaceNormal, Random.onUnitSphere, 0.6f).normalized;
                DebrisPool.Spawn(position, dir * Random.Range(5f, 9f), ChispaDeMetralla, Random.Range(0.04f, 0.07f), 0.35f);
            }
        }

        public static void SpawnArmorSparks(Vector3 position, Vector3 surfaceNormal)
        {
            Spawn(position, ArmorSparkColor, 0.3f, 0.12f);
            for (int i = 0; i < 5; i++)
            {
                var dir = Vector3.Slerp(surfaceNormal, Random.onUnitSphere, 0.55f).normalized;
                DebrisPool.Spawn(position, dir * Random.Range(6f, 11f), ArmorSparkColor, Random.Range(0.05f, 0.09f), 0.5f);
            }
        }

        // Granada de tanque: la esfera representa el radio de danio real (no
        // un tamanio cosmetico fijo), y se achica bruscamente en vez de un
        // lerp parejo como el impacto chico normal -- crece rapido, aguanta
        // un instante en el pico, y colapsa de golpe.
        public static void SpawnExplosion(Vector3 position, float radius) => SpawnExplosion(position, radius, true);

        // Pedido: "al impactar que el efecto sea 2 veces mas grande". Solo el dibujo (fuego, humo, tierra, polvo): el radio de dano y el anillo
        // que lo muestra no cambian.
        public const float EscalaVisualDeImpacto = 1f;   // bug #246: "el efecto de explosion a la mitad de tamano" (antes 2)

        // Pedido: "particulas de explosion del canon al salir". Fogonazo grande, destello, chorro de humo hacia adelante, chispas y polvo
        // levantado si la boca esta cerca del piso. size 1 = canon de tanque chico; metralletas 0.4-0.6.
        public static void SpawnMuzzleBlast(Vector3 pos, Vector3 dir, float size, Color? tinte = null)
        {
            if (!Application.isPlaying) return;
            if (dir.sqrMagnitude < 0.0001f) dir = Vector3.forward;
            dir.Normalize();
            var c = tinte ?? new Color(1f, 0.8f, 0.4f, 1f);
            SpriteFx.Lanzar("muzzle_01", pos + dir * 0.35f * size, c, 0.9f * size, 3.2f * size, 0.12f, Random.Range(0f, 360f), default, 0f, 7);
            SpriteFx.Lanzar("flare_01", pos + dir * 0.2f * size, new Color(1f, 0.95f, 0.8f, 1f), 0.7f * size, 2.2f * size, 0.09f, 0f, default, 0f, 8);
            for (int i = 0; i < 3; i++)
                SpriteFx.Lanzar(i % 2 == 0 ? "smoke_02" : "smoke_01", pos + dir * (0.7f + 0.55f * i) * size, new Color(0.62f, 0.6f, 0.57f, 0.6f), 0.5f * size, 2.6f * size, Random.Range(0.8f, 1.3f), Random.Range(-40f, 40f), dir * (6f + 3f * i) * size + Vector3.up * 0.8f, 3f, 1);
            int chispas = Mathf.Clamp(Mathf.RoundToInt(8 * size), 3, 12);
            for (int i = 0; i < chispas; i++)
            {
                var d = (dir * 2f + Random.insideUnitSphere).normalized;
                SpriteFx.Lanzar("spark_01", pos, new Color(1f, 0.85f, 0.4f, 1f), 0.4f * size, 0.08f, 0.35f, 0f, d * Random.Range(8f, 18f) * size, 3f, 6);
            }
            if (size >= 1f && pos.y < 3f)
                SpriteFx.Lanzar("dirt_01", new Vector3(pos.x, 0.3f, pos.z) + dir * 1.5f * size, new Color(0.5f, 0.4f, 0.3f, 0.7f), 1f * size, 3.2f * size, 0.7f, Random.Range(-30f, 30f), dir * 3f, 2f, 2);
        }

        // Bug #072: el crater/decal quedaba en y = 0,02-0,04 y la calle esta en 0,08: la marca del obus estaba ENTERRADA. Ahora se mide el
        // piso bajo el punto (asfalto incluido) y la marca y el anillo se apoyan encima; ademas queda un CRATER con borde (CraterPool).
        // conCrater = false cuando varias explosiones seguidas caen en el mismo lugar (un vehiculo que revienta en tres tiempos).
        public static void SpawnExplosion(Vector3 position, float radius, bool conCrater) =>
            SpawnExplosion(position, radius, conCrater, EstiloDeFuego.Explosion(TipoDeExplosion.Canon, SP.Efectos.SuperficieDeCampo.Tierra, null));

        public static void SpawnExplosion(Vector3 position, float radius, bool conCrater, in EstiloDeExplosion estilo)
        {
            // Ronda 12: la esfera naranja era un placeholder. Ahora es una explosion de sprites reales (fuego, humo, tierra, chispas).
            // Si por algun motivo faltan los sprites (Resources), se cae a la esfera de antes.
            if (SpriteFx.Explosion(position, radius * EscalaVisualDeImpacto, estilo) == 0)
            {
                var fx = spheres.Take();
                if (fx != null) fx.LaunchExplosion(position, radius * 2f);
            }

            // La esfera dice DONDE, pero se colapsa rapido y es dificil leer
            // HASTA DONDE llego. El anillo se expande exactamente hasta
            // explosionRadius sobre el suelo y se queda ahi un instante: es
            // lo que permite aprender el alcance real y evitar el fuego
            // amigo.
            float pisoY = Application.isPlaying ? DestruccionDeVehiculo.AlturaDelPiso(position) : 0f;
            // Pedido de pulido: sin aros de color en el piso; queda el crater y el humo.
            DecalPool.Spawn(DecalKind.Crater, new Vector3(position.x, Mathf.Max(pisoY, 0.02f), position.z), Vector3.up, radius * 1.4f);
            if (conCrater && radius >= 3.5f && position.y - pisoY <= 2.5f)
                CraterPool.Crear(position, pisoY, radius * 0.55f);
            SpawnDustCloud(position, radius * EscalaVisualDeImpacto);

            // Escombros del punto de impacto, del pool compartido.
            for (int i = 0; i < 18; i++)
            {
                var dir = (Random.insideUnitSphere + Vector3.up).normalized;
                DebrisPool.Spawn(position, dir * Random.Range(5f, 12f), new Color(0.4f, 0.32f, 0.24f), Random.Range(0.06f, 0.16f));
            }
        }

        // Bug #162 ("quiero que las explosiones se diferencien las mias de las del enemigo"): aro y destello del color del bando que la causo.
        // Las del jugador son celestes; las del enemigo, rojas. Un explosivo sin bando (null) no lleva marca.
        public static readonly Color ExplosionPropia = new Color(0.3f, 0.85f, 1f), ExplosionEnemiga = new Color(1f, 0.2f, 0.1f);
        public static void MarcarBando(Vector3 position, float radius, SP.Combat.TeamId? bando)
        {
            if (!Application.isPlaying || !bando.HasValue) return;
            var c = bando.Value == SP.Combat.TeamId.Player ? ExplosionPropia : ExplosionEnemiga;
            float pisoY = DestruccionDeVehiculo.AlturaDelPiso(position);
            SpawnShockwaveRing(new Vector3(position.x, pisoY + 0.14f, position.z), c, Mathf.Max(2.2f, radius * 1.2f), 0.8f);
            SpawnShockwaveRing(new Vector3(position.x, pisoY + 0.16f, position.z), c, Mathf.Max(1.2f, radius * 0.7f), 0.55f, 0.08f);
            MuzzleLightPool.Flash(position + Vector3.up * 1.2f, c);
        }

        // Fogonazo barato para soldados y metralletas de torre (decenas por segundo): 3 sprites, tope de 5 por cuadro y nada a mas de 110 m.
        static int cuadroDeFogonazo, fogonazosEnElCuadro;
        public static void SpawnMuzzleBlastLite(Vector3 pos, Vector3 dir, float size, Color? tinte = null)
        {
            if (!Application.isPlaying) return;
            if (Time.frameCount != cuadroDeFogonazo) { cuadroDeFogonazo = Time.frameCount; fogonazosEnElCuadro = 0; }
            if (fogonazosEnElCuadro++ >= 5) return;
            var cam = SP.Core.CamaraPrincipal.Actual;
            if (cam != null && (cam.transform.position - pos).sqrMagnitude > 110f * 110f) return;
            if (dir.sqrMagnitude < 0.0001f) dir = Vector3.forward;
            dir.Normalize();
            var c = tinte ?? new Color(1f, 0.8f, 0.4f, 1f);
            SpriteFx.Lanzar("muzzle_01", pos + dir * 0.3f * size, c, 0.9f * size, 3f * size, 0.1f, Random.Range(0f, 360f), default, 0f, 7);
            SpriteFx.Lanzar("flare_01", pos + dir * 0.15f * size, new Color(1f, 0.95f, 0.8f, 1f), 0.7f * size, 2f * size, 0.07f, 0f, default, 0f, 8);
            // Pedido: sin humito al disparar (molestaba). SpriteFx.Lanzar("smoke_02", pos + dir * 0.8f * size, new Color(0.62f, 0.6f, 0.57f, 0.5f), 0.4f * size, 1.8f * size, 0.7f, Random.Range(-40f, 40f), dir * 5f * size + Vector3.up * 0.6f, 2.5f, 1);
        }

        public static void SpawnShockwaveRing(Vector3 center, float radius)
        {
            var fx = rings.Take();
            if (fx == null) return;
            fx.LaunchRing(new Vector3(center.x, 0.06f, center.z), radius);
        }

        // Anillo de color que se expande desde 'radioInicial' hasta 'radioFinal' en 'duracion' segundos y se desvanece (alfa 0.9 a 0),
        // plano sobre el piso. 'demora' lo escalona respecto de otros anillos. Va por su propio pool de ReviveRingBudget.
        public static void SpawnShockwaveRing(Vector3 center, Color color, float radioFinal, float duracion, float demora = 0f, float radioInicial = 0.4f)
        {
            var fx = reviveRings.Take();
            if (fx == null) return;
            fx.LaunchReviveRing(center, color, radioInicial, radioFinal, Mathf.Max(0.05f, duracion), Mathf.Max(0f, demora));
        }

        // Nube breve que ensucia la zona y se disipa. Va por el mismo
        // presupuesto de escombros para que no se acumule: una explosion no
        // puede costar mas que su cupo.
        static void SpawnDustCloud(Vector3 center, float radius)
        {
            for (int i = 0; i < 6; i++)
            {
                var offset = Random.insideUnitSphere * radius * 0.6f;
                offset.y = Mathf.Abs(offset.y) * 0.3f;
                DebrisPool.Spawn(center + offset, Vector3.up * Random.Range(0.4f, 1.1f), DustColor, Random.Range(0.5f, 0.9f), 1.4f);
            }
        }

        // --- Instancia ------------------------------------------------

        enum FxMode { None, GrowShrink, Explode, Ring, ReviveRing }

        FxMode mode;
        float age;
        float peak;
        float duration;
        Vector3 ringCenter;
        float ringRadius;
        float ringRadius0, ringDelay;
        Color ringColor;
        const float ReviveRingWidth = 0.28f;
        const float ReviveRingAlpha = 0.9f;

        Renderer cachedRenderer;
        LineRenderer cachedLine;

        // Los campos privados de un MonoBehaviour no sobreviven a un domain
        // reload: se vuelven a buscar en vez de darlos por cacheados.
        Renderer Rend
        {
            get
            {
                if (cachedRenderer == null) cachedRenderer = GetComponent<Renderer>();
                return cachedRenderer;
            }
        }

        LineRenderer Line
        {
            get
            {
                if (cachedLine == null) cachedLine = GetComponent<LineRenderer>();
                return cachedLine;
            }
        }

        void LaunchGrowShrink(Vector3 position, Color color, float peakScale, float durationSeconds)
        {
            gameObject.SetActive(true);
            transform.position = position;
            transform.localScale = Vector3.zero;
            ApplyColor(Rend, color);
            peak = peakScale;
            duration = Mathf.Max(0.01f, durationSeconds);
            age = 0f;
            mode = FxMode.GrowShrink;
        }

        void LaunchExplosion(Vector3 position, float peakDiameter)
        {
            gameObject.SetActive(true);
            transform.position = position;
            transform.localScale = Vector3.zero;
            ApplyColor(Rend, ExplosionColor);
            peak = peakDiameter;
            age = 0f;
            mode = FxMode.Explode;
        }

        void LaunchRing(Vector3 center, float radius)
        {
            gameObject.SetActive(true);
            transform.position = center;
            var line = Line;
            if (line == null) { Recycle(); rings.Release(this); return; }

            line.widthMultiplier = 0.18f;
            ApplyColor(line, ExplosionColor);
            ringCenter = center;
            ringRadius = radius;
            age = 0f;
            mode = FxMode.Ring;
            // Se redibuja YA en radio 0: si no, el primer frame mostraria
            // las posiciones (en coordenadas de mundo) del anillo anterior
            // que ocupaba este mismo objeto.
            DrawRing(line, center, 0f);
        }

        void LaunchReviveRing(Vector3 center, Color color, float r0, float r1, float dur, float delay)
        {
            gameObject.SetActive(true);
            var line = Line;
            if (line == null) { Recycle(); reviveRings.Release(this); return; }
            ringCenter = center;
            ringRadius0 = r0;
            ringRadius = r1;
            duration = dur;
            ringDelay = delay;
            ringColor = color;
            age = 0f;
            mode = FxMode.ReviveRing;
            line.enabled = false;   // en demora no se ve; el primer cuadro visible ya sale con el radio y el alfa correctos
            DrawRing(line, center, r0);
        }

        void TickReviveRing()
        {
            var line = Line;
            if (line == null) { Finish(); return; }
            float t = age - ringDelay;
            if (t < 0f) return;
            float k = Mathf.Clamp01(t / duration);
            if (!line.enabled) line.enabled = true;
            float e = 1f - (1f - k) * (1f - k);   // sale rapido y frena: se lee como una onda
            DrawRing(line, ringCenter, Mathf.Lerp(ringRadius0, ringRadius, e));
            var c = ringColor; c.a = ReviveRingAlpha * (1f - k);
            line.startColor = c; line.endColor = c;
            line.widthMultiplier = Mathf.Lerp(ReviveRingWidth, ReviveRingWidth * 0.5f, k);
            if (k >= 1f) Finish();
        }

        const float GrowFraction = 0.35f;

        const float ExplodeGrowTime = 0.12f;
        const float ExplodeHoldTime = 0.05f;
        const float ExplodeCollapseTime = 0.1f;

        const float RingExpandTime = 0.28f;
        const float RingHoldTime = 0.12f;
        const float RingFadeTime = 0.2f;
        const float RingWidth = 0.18f;

        void Update()
        {
            if (mode == FxMode.None) return;
            age += Time.deltaTime;
            switch (mode)
            {
                case FxMode.GrowShrink: TickGrowShrink(); break;
                case FxMode.Explode: TickExplode(); break;
                case FxMode.Ring: TickRing(); break;
                case FxMode.ReviveRing: TickReviveRing(); break;
            }
        }

        void TickGrowShrink()
        {
            float growTime = duration * GrowFraction;
            if (age < growTime)
            {
                transform.localScale = Vector3.one * Mathf.Lerp(0f, peak, age / growTime);
            }
            else if (age < duration)
            {
                float k = (age - growTime) / (duration - growTime);
                transform.localScale = Vector3.one * Mathf.Lerp(peak, 0f, k);
            }
            else
            {
                Finish();
            }
        }

        void TickExplode()
        {
            const float holdEnd = ExplodeGrowTime + ExplodeHoldTime;
            const float total = holdEnd + ExplodeCollapseTime;

            if (age < ExplodeGrowTime)
            {
                transform.localScale = Vector3.one * Mathf.Lerp(0f, peak, age / ExplodeGrowTime);
            }
            else if (age < holdEnd)
            {
                transform.localScale = Vector3.one * peak;
            }
            else if (age < total)
            {
                // Ease-in cubico: arranca lento y se precipita al final, se
                // siente mas "de golpe" que un lerp lineal parejo.
                float k = (age - holdEnd) / ExplodeCollapseTime;
                transform.localScale = Vector3.one * Mathf.Lerp(peak, 0f, k * k * k);
            }
            else
            {
                Finish();
            }
        }

        void TickRing()
        {
            const float holdEnd = RingExpandTime + RingHoldTime;
            const float total = holdEnd + RingFadeTime;

            var line = Line;
            if (line == null) { Finish(); return; }

            if (age < RingExpandTime)
            {
                DrawRing(line, ringCenter, Mathf.Lerp(0f, ringRadius, age / RingExpandTime));
            }
            else if (age < holdEnd)
            {
                // Se planta EXACTAMENTE en el radio real antes de irse: ese
                // instante es el que ensenia el alcance.
                DrawRing(line, ringCenter, ringRadius);
            }
            else if (age < total)
            {
                DrawRing(line, ringCenter, ringRadius);
                line.widthMultiplier = Mathf.Lerp(RingWidth, 0f, (age - holdEnd) / RingFadeTime);
            }
            else
            {
                Finish();
            }
        }

        static void DrawRing(LineRenderer line, Vector3 center, float radius)
        {
            int n = line.positionCount;
            for (int i = 0; i < n; i++)
            {
                float a = (float)i / n * Mathf.PI * 2f;
                line.SetPosition(i, center + new Vector3(Mathf.Cos(a) * radius, 0f, Mathf.Sin(a) * radius));
            }
        }

        void Finish()
        {
            var anterior = mode;
            Recycle();
            if (anterior == FxMode.ReviveRing) reviveRings.Release(this);
            else if (anterior == FxMode.Ring) rings.Release(this);
            else spheres.Release(this);
        }

        // No destruye: apaga y deja el objeto listo para el proximo uso. Es
        // lo que convierte el cupo en un tope real en vez de una sugerencia.
        public void Recycle()
        {
            mode = FxMode.None;
            age = 0f;
            gameObject.SetActive(false);
        }
    }

    // Pool con tope duro, misma mecanica que DebrisPool (cola de libres,
    // lista de en-uso ordenada por antiguedad, reciclado del mas viejo al
    // llegar al tope) pero parametrizada por la fabrica, porque ImpactFx
    // maneja dos familias de objetos distintas (esferas y anillos) con el
    // mismo componente.
    sealed class ImpactFxPool
    {
        readonly string rootName;
        readonly System.Func<Transform, ImpactFx> factory;

        readonly List<ImpactFx> all = new List<ImpactFx>();
        readonly Queue<ImpactFx> free = new Queue<ImpactFx>();
        // Orden de uso: el frente es el efecto activo mas viejo, el primero
        // en ser reciclado cuando hace falta lugar.
        readonly List<ImpactFx> inUse = new List<ImpactFx>();
        Transform root;

        public int Budget { get; private set; }

        public ImpactFxPool(string rootName, int budget, System.Func<Transform, ImpactFx> factory)
        {
            this.rootName = rootName;
            this.factory = factory;
            Budget = budget;
        }

        public int ActiveCount { get { Purge(); return inUse.Count; } }
        public int TotalCount { get { Purge(); return all.Count; } }

        public bool Contains(ImpactFx fx) => all.Contains(fx);

        // El pool es estado de runtime: no sobrevive a un domain reload ni a
        // un cambio de escena, y las referencias quedan apuntando a objetos
        // destruidos. Se limpia y se rearma solo.
        public void ResetIfStale()
        {
            if (root != null) return;
            all.Clear();
            free.Clear();
            inUse.Clear();
        }

        // Una reconstruccion de escena destruye los GameObjects pero no
        // vacia estas listas: quedan entradas "fake-null" de Unity que pasan
        // un chequeo de referencia de C# pero explotan al tocarles el
        // transform. Hay que purgarlas antes de repartir.
        void Purge()
        {
            all.RemoveAll(x => x == null);
            inUse.RemoveAll(x => x == null);
        }

        void EnsureRoot()
        {
            if (root != null) return;
            ImpactFx.DestroyOrphans();
            var go = new GameObject(rootName);
            // DontSaveInEditor|DontSaveInBuild y NO DontSave: DontSave ademas
            // impide destruir el objeto al cargar una escena, con lo cual el
            // root de tiempo de edicion sobreviviria como huerfano. Ver el
            // comentario largo en DebrisPool.
            go.hideFlags = HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild;
            root = go.transform;
        }

        public ImpactFx Take()
        {
            ResetIfStale();
            EnsureRoot();
            Purge();

            ImpactFx fx = null;
            while (free.Count > 0 && fx == null) fx = free.Dequeue();

            if (fx == null)
            {
                // La segunda condicion es una red de seguridad: si por una
                // purga quedara el cupo lleno pero nada en uso, no habria a
                // quien reciclar y indexar inUse[0] reventaria.
                if (all.Count < Budget || inUse.Count == 0)
                {
                    fx = factory(root);
                    all.Add(fx);
                }
                else
                {
                    // Presupuesto agotado: se recicla el mas viejo EN USO. Es
                    // lo que hace que el tope sea real.
                    fx = inUse[0];
                    inUse.RemoveAt(0);
                    fx.Recycle();
                }
            }

            inUse.Add(fx);
            return fx;
        }

        public void Release(ImpactFx fx)
        {
            if (fx == null) return;
            inUse.Remove(fx);
            if (!free.Contains(fx)) free.Enqueue(fx);
        }

        // Destruye de verdad. RecycleAll solo devuelve al pool: los
        // objetos siguen existiendo, que es justo lo que sobrevivia a la
        // recarga de escena.
        public void LimpiarTodo()
        {
            for (int i = 0; i < all.Count; i++)
            {
                var fx = all[i];
                if (fx == null) continue;
                if (Application.isPlaying) Object.Destroy(fx.gameObject);
                else Object.DestroyImmediate(fx.gameObject);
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

        public void RecycleAll()
        {
            Purge();
            for (int i = inUse.Count - 1; i >= 0; i--)
            {
                var fx = inUse[i];
                if (fx == null) continue;
                fx.Recycle();
                if (!free.Contains(fx)) free.Enqueue(fx);
            }
            inUse.Clear();
        }
    }
}
