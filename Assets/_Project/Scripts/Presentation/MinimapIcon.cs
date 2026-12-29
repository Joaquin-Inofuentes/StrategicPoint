using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Core;
using SP.Combat;
using SP.Ai;

namespace SP.Presentation
{
    // Circulo chato que representa a un soldado/vehiculo en el minimapa.
    // Vive en su propia capa (Minimap), que la cámara principal no ve y la
    // cámara del minimapa sí — así el minimapa no muestra el terreno ni la
    // geometría real, solo estos íconos de colores sobre fondo negro.
    //
    // [ExecuteAlways]: OnEnable pinta el equipo y arma el cono de vision
    // (ver comentario ahi) usando solo datos ya serializados -- sin esto la
    // escena horneada en el editor se veia sin pintar hasta apretar Play.
    // No hay Update/LateUpdate propio (TickFollow lo llama WorldUiDirector
    // a mano), asi que esto no agrega ningun tick nuevo en Edit mode.
    [ExecuteAlways]
    public class MinimapIcon : MonoBehaviour
    {
        [SerializeField] Transform target;
        // Propiedad (no campo) a proposito: BUG REAL encontrado al escribir
        // esto -- Spawn() hace "AddComponent<MinimapIcon>()" y RECIEN
        // DESPUES asigna Target; OnEnable ya corrio para entonces (Unity lo
        // llama en el mismo AddComponent), asi que DetectarSoldado() se
        // encontraba con Target en null y nunca coloreaba por equipo a los
        // iconos creados en runtime (los de la escena horneada no tenian
        // este problema: su Target ya viene serializado ANTES de OnEnable).
        // El setter vuelve a intentarlo apenas Target llega de verdad.
        public Transform Target
        {
            get => target;
            set { QuitarDelRegistro(); target = value; vehiculoResuelto = false; RegistrarPorTarget(); if (Application.isPlaying) DetectarTarget(); }
        }
        [SerializeField] float height = 55f;
        // El icono es un circulo chato: rotarlo no cambia nada visible.
        // Para que el minimapa diga "hacia donde estas mirando" (no solo
        // "donde estas"), el icono del jugador suma una cuña que sí
        // rota con el yaw del mundo -- desde la camara cenital del
        // minimapa, la rotacion en Y es exactamente lo que se ve girar.
        // [SerializeField] a proposito, aunque son de uso interno: se
        // asignan por codigo al armar la escena en el Editor (fuera de
        // Play mode), y un campo privado comun NO sobrevive al domain
        // reload al entrar en Play -- ya paso con `arrow` en
        // DamageDirectionView, con `brain` en varias vistas, etc. Como
        // Unity SI serializa los campos marcados [SerializeField] junto
        // con la escena, esto evita tener que reconstruir un self-heal
        // por nombre en OnEnable para algo que ya es una referencia
        // directa al objeto correcto.
        [SerializeField] Transform directionMarker;
        MeshRenderer selfRenderer;

        // El minimapa mostraba a TODOS los enemigos del mapa siempre,
        // incluso a los que la escuadra nunca vio -- eso elimina la
        // exploracion y cualquier sorpresa. Con esto activado, el icono
        // solo se ve mientras algun soldado propio vivo lo tiene dentro
        // de su alcance de vision (el mismo valor que usa AiBrain para
        // sensar).
        [SerializeField] bool fogEnabled;
        // Publica porque quien resuelve la niebla ahora es WorldUiDirector:
        // arma UNA sola lista de observadores vivos por pase y la compara
        // contra todos los iconos, en vez de que cada icono dispare su
        // propia consulta a la grilla espacial con su propio timer.
        public const float FogVisionRange = 10f;

        public bool FogEnabled => fogEnabled;

        // Silueta del tipo de enemigo encima del triangulo (hija del icono: la niebla y el seguimiento son los suyos).
        MeshRenderer iconoDeTipo;
        static readonly Dictionary<Texture, Material> materialesDeTipo = new Dictionary<Texture, Material>();

        public static void PonerIconoDeTipo(Transform unidad, Texture textura)
        {
            var icono = BuscarPorTarget(unidad);
            if (icono == null || icono.iconoDeTipo != null) return;
            if (!materialesDeTipo.TryGetValue(textura, out var mat) || mat == null)
                materialesDeTipo[textura] = mat = DiamondGizmo.NuevoMaterialTransparente(Color.white, textura);
            var go = DiamondGizmo.CrearCara("IconoDeTipo", icono.transform, 1f, mat);
            go.layer = icono.gameObject.layer;
            var escala = icono.transform.lossyScale;
            go.transform.SetPositionAndRotation(icono.transform.position + Vector3.up * 0.6f, Quaternion.Euler(90f, 0f, 0f));
            go.transform.localScale = Vector3.one * 0.95f;
            icono.iconoDeTipo = go.GetComponent<MeshRenderer>();
            icono.EnsureRenderer();
            if (icono.selfRenderer != null) icono.iconoDeTipo.enabled = icono.selfRenderer.enabled;
        }

        public void EnableFogOfWar()
        {
            fogEnabled = true;
            EnsureRenderer();
            if (selfRenderer != null) selfRenderer.enabled = false;
        }

        // Pedido explicito: "que haya muchisimo contraste entre environment
        // y soldados e interactuables" + "los enemigos, aliados y resto que
        // resalten con doble triangulo y colores iguales a los rombos". Los
        // iconos de soldado en la escena real (SC_Gameplay) venian con su
        // color pintado A MANO en el material de la escena -- pedirle al
        // jugador o a un editor que retoque decenas de soldados a mano para
        // este cambio de paleta seria fragil (el proximo soldado que se
        // agregue quedaria con el color viejo). En cambio, cualquier icono
        // cuyo Target tenga un Soldier se repinta solo por equipo (mismos
        // colores que DiamondGizmo) y se convierte a la malla de doble
        // triangulo, sin importar que traiga serializado.
        Soldier soldierDetectado;
        TeamId equipoPintadoMinimapa;
        bool autoColoreado;
        // BUG REAL reportado jugando: la escuadra entera arranca pegada al
        // jugador (1-2 m de distancia) y los tres iconos, del mismo azul y
        // mismo tamaño, se funden en un solo blob en el minimapa -- no hay
        // forma de saber cual sos VOS. Se cachea si la ultima pintada fue
        // "poseido" para poder detectar el cambio (el jugador puede poseer
        // a otro soldado en runtime) sin repintar cada frame de gusto.
        bool esPoseidoPintado;
        // Cacheado en DetectarTarget (una vez, no por frame): de aca sale el
        // radio real del cono de vision, el mismo alcance que usa la IA para
        // sensar (AiBrain.EffectiveVisionRange), no un numero inventado.
        AiBrain brainDetectado;

        SP.Vehicles.Vehicle vehiculoDetectado;
        bool vehiculoResuelto;
        void DetectarTarget()
        {
            if (Target == null) return;
            soldierDetectado = Target.GetComponent<Soldier>();
            vehiculoDetectado = Target.GetComponent<SP.Vehicles.Vehicle>(); vehiculoResuelto = true;

            if (soldierDetectado != null)
            {
                equipoPintadoMinimapa = soldierDetectado.Team;
                esPoseidoPintado = equipoPintadoMinimapa != TeamId.Enemy && soldierDetectado.Brain != null && soldierDetectado.Brain.IsPossessedByPlayer;
                var color = equipoPintadoMinimapa == TeamId.Enemy ? DiamondGizmo.ColorEnemigo
                    : esPoseidoPintado ? DiamondGizmo.ColorObjetivo : DiamondGizmo.ColorAliado;
                // Pedido explicito: "falta indicador de norte/orientacion" --
                // el poseido por el jugador era un circulo simetrico, igual
                // que cualquier aliado: no habia forma de saber hacia donde
                // mirabas sin girar la camara principal. Ahora usa el mismo
                // triangulo direccional que ya tenian los enemigos (distinto
                // color, ColorObjetivo en vez de ColorEnemigo, asi no se
                // confunden).
                if (equipoPintadoMinimapa == TeamId.Enemy || esPoseidoPintado) ConvertirEnTriangulo();
                else ConvertirEnCirculo();

                EnsureRenderer();
                if (selfRenderer != null) selfRenderer.sharedMaterial = DiamondGizmo.NuevoMaterialCompartido(color);
                autoColoreado = true;

                brainDetectado = Target.GetComponent<AiBrain>();
                CrearOActualizarConoDeVision(color);
                return;
            }

            if (vehiculoDetectado != null)
            {
                ConvertirEnCuadrado();   // como siempre: el icono de un vehiculo es un cuadrado (salvo el tuyo, ver PintarVehiculo)
                PintarVehiculo(vehiculoDetectado);
                return;
            }
        }

        // Bug #224 ("el minimapa se bugeo: no me veo a mi, deberia tener un icono especial yo como tanque y los enemigos"): con el jugador
        // dentro de un vehiculo su soldado queda oculto y el tanque se veia como un cuadrado azul igual al de cualquier aliado.
        //   * el vehiculo que maneja el jugador: TRIANGULO amarillo (el color "yo") que gira con el vehiculo;
        //   * vehiculo aliado con gente: cuadrado azul; enemigo con gente: cuadrado rojo; vacio: gris.
        bool vehiculoMioPintado, vehiculoPintado, formaGuardada, eraCuadrado;
        int ocupantesPintados = -1;
        bool EsDelJugador(SP.Vehicles.Vehicle v)
        {
            foreach (var o in v.Occupants) if (o != null && o.Brain != null && o.Brain.IsPossessedByPlayer) return true;
            return false;
        }

        void PintarVehiculo(SP.Vehicles.Vehicle v)
        {
            bool mio = EsDelJugador(v);
            int estado = v.IsDestroyed ? -2 : v.Occupants.Count;
            if (vehiculoPintado && mio == vehiculoMioPintado && estado == ocupantesPintados && selfRenderer != null && selfRenderer.sharedMaterial != null) return;
            vehiculoPintado = true; vehiculoMioPintado = mio; ocupantesPintados = estado;
            Color color = Color.gray;
            if (mio) color = DiamondGizmo.ColorObjetivo;
            else if (v.IsDestroyed) color = Color.gray;
            else if (v.Bando == TeamId.Enemy) color = DiamondGizmo.ColorEnemigo;   // bug #302: las camionetas enemigas las maneja la IA (sin ocupantes) y salian grises
            else if (v.Occupants.Count > 0) color = DiamondGizmo.ColorAliado;
            // La forma solo cambia por "yo" (triangulo); al dejar de serlo vuelve a la que tenia (cuadrado o disco, segun como se armo el icono).
            if (mio)
            {
                if (!formaGuardada) { formaGuardada = true; eraCuadrado = esCuadrado; }
                ConvertirEnTriangulo(); esCuadrado = false;
            }
            else if (formaGuardada)
            {
                formaGuardada = false; esTriangulo = false;
                if (eraCuadrado) ConvertirEnCuadrado(); else ConvertirEnCirculo();
            }
            EnsureRenderer();
            if (selfRenderer != null) selfRenderer.sharedMaterial = DiamondGizmo.NuevoMaterialCompartido(color);
            // Bug #293 ("yo y mi cono de vision"): el vehiculo que maneja el jugador lleva su cono amarillo (hacia donde apunta la torreta).
            if (Application.isPlaying)
            {
                if (mio) { CrearOActualizarConoDeVision(DiamondGizmo.ColorObjetivo); if (conoDeVision != null) conoDeVision.gameObject.SetActive(true); }
                else if (conoDeVision != null) conoDeVision.gameObject.SetActive(false);
            }
        }

        public int SoldadoId => soldierDetectado != null ? soldierDetectado.Id : -1;
        public const float ConoDeVehiculoRadio = 70f;   // bug #302: de 45 a 70 m (el minimapa muestra 110 m a la redonda); igual a WorldUiDirector.RadioDeVehiculoPropio

        public void RepintarPorEquipo(bool forzar = false)
        {
            if (Target == null) return;
            if (!vehiculoResuelto) { vehiculoDetectado = Target.GetComponent<SP.Vehicles.Vehicle>(); vehiculoResuelto = true; }   // WP11: cacheado (antes un GetComponent por icono por frame)
            var vehicle = vehiculoDetectado;
            if (vehicle != null) { PintarVehiculo(vehicle); return; }

            if (soldierDetectado == null) return;
            bool poseidoAhora = soldierDetectado.Team != TeamId.Enemy && soldierDetectado.Brain != null && soldierDetectado.Brain.IsPossessedByPlayer;
            if (!forzar && soldierDetectado.Team == equipoPintadoMinimapa && poseidoAhora == esPoseidoPintado) return;
            equipoPintadoMinimapa = soldierDetectado.Team;
            esPoseidoPintado = poseidoAhora;
            var colorSoldier = equipoPintadoMinimapa == TeamId.Enemy ? DiamondGizmo.ColorEnemigo
                : esPoseidoPintado ? DiamondGizmo.ColorObjetivo : DiamondGizmo.ColorAliado;
            // Mismo criterio que en DetectarTarget: el poseido tambien lleva
            // el triangulo direccional, no solo los enemigos.
            if (equipoPintadoMinimapa == TeamId.Enemy || esPoseidoPintado) ConvertirEnTriangulo();
            else ConvertirEnCirculo();

            EnsureRenderer();
            if (selfRenderer != null) selfRenderer.sharedMaterial = DiamondGizmo.NuevoMaterialCompartido(colorSoldier);
            CrearOActualizarConoDeVision(colorSoldier);
        }

        // --- Cono de vision (D1: "para saber a donde apunto" cada soldado) ---
        //
        // Un unico wedge compartido (radio 1, ver MallaCono) escalado por
        // instancia al alcance REAL de vision del soldado
        // (AiBrain.EffectiveVisionRange) -- no un numero cosmetico aparte,
        // asi el cono siempre dice la verdad sobre lo que ese soldado puede
        // llegar a ver. El poseido por el jugador no tiene su AiBrain
        // corriendo (queda deshabilitado, no destruido) pero la propiedad se
        // sigue pudiendo leer igual: ConoRadioFallback solo cubre el caso sin
        // AiBrain en absoluto (por ejemplo un test sintetico).
        //
        // Medio angulo mas angosto que el cono real de deteccion de la IA
        // (SemiconoDeVision = 100 grados, casi un semicirculo) a proposito:
        // pintar el cono REAL con 50 soldados en pantalla seria un
        // amontonamiento de abanicos ilegible. Este es un indicador
        // direccional legible ("hacia aca apunta"), no una copia exacta del
        // hitbox de percepcion.
        public const float ConoMedioAnguloGrados = 22f;   // bug #278 ("el minimapa es un cono amplio"): de 35 a 22 grados
        public const float ConoRadioFallback = 16f;
        // Pedido explicito original: "99% de transparencia". En la practica
        // 0.01 se demostro INVISIBLE contra el fondo del minimapa (ver
        // captura de validacion) -- no una pista sutil sino directamente
        // nada. Subido al minimo que sigue siendo legible como cuña tenue.
        // Subido de 0.14 a 0.3: ahora el cono es de color (rojo/azul/amarillo) y hay que distinguirlo entre si.
        const float ConoAlpha = 0.3f;
        Transform conoDeVision;
        MeshRenderer conoRenderer;
        float conoRadioActual = -1f;

        void CrearOActualizarConoDeVision(Color colorEquipo)
        {
            if (conoDeVision == null)
            {
                // BUG REAL encontrado con el minimapa de la escena horneada:
                // el material de NuevoMaterialTransparente es
                // HideAndDontSave, asi que NO sobrevive el guardado de la
                // escena -- al reabrir el editor o entrar en Play el
                // MeshRenderer del cono ya bakeado quedaba con material
                // null (Unity lo dibuja solido y opaco, ignorando el alfa
                // 1%). Como este campo (no serializado) volvia a null,
                // este metodo creaba OTRO GameObject "ConoDeVision" al lado
                // en vez de arreglar el existente -- quedaban dos conos
                // apilados: el viejo opaco tapando al nuevo transparente.
                // Se limpia cualquier "ConoDeVision" fantasma antes de
                // crear el definitivo, para que nunca quede mas de uno.
                for (int i = transform.childCount - 1; i >= 0; i--)
                {
                    var hijo = transform.GetChild(i);
                    if (hijo.name != "ConoDeVision") continue;
                    if (Application.isPlaying) Destroy(hijo.gameObject);
                    else DestroyImmediate(hijo.gameObject);
                }

                var go = new GameObject("ConoDeVision", typeof(MeshFilter), typeof(MeshRenderer));
                go.transform.SetParent(transform, false);
                go.layer = gameObject.layer;
                conoDeVision = go.transform;
                go.GetComponent<MeshFilter>().sharedMesh = MallaConoQuad();
                conoRenderer = go.GetComponent<MeshRenderer>();
                conoRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                conoRenderer.receiveShadows = false;
            }
            // Pedido explicito: "en el minimapa los conos de vision diferenciar enemigos de aliados y mio con
            // colores simples": el cono toma el color del rombo (enemigo rojo, aliado azul, el tuyo amarillo).
            var tinte = colorEquipo;
            tinte.a = ConoAlpha;
            conoRenderer.sharedMaterial = NuevoMaterialTransparente(tinte);
            conoRadioActual = -1f; // fuerza a TickFollow a re-escalar con el radio actual
            // Bug #049: con 15-20 enemigos los conos rojos se fundian en una mancha que tapaba DONDE estaba cada uno ("no me
            // aparecen los enemigos reales"). Los enemigos quedan como triangulos nitidos; el cono es solo de la escuadra.
            bool esEnemigo = soldierDetectado != null && soldierDetectado.Team == TeamId.Enemy;
            if (conoDeVision.gameObject.activeSelf == esEnemigo) conoDeVision.gameObject.SetActive(!esEnemigo);
        }

        // BUG REAL (2026): la malla original del cono era un abanico de
        // triangulos armado a mano (apice + arco). Con ESA malla, el
        // material transparente (alfa 1%) se dibujaba solido y opaco pase
        // lo que pase -- probado con distintos shaders, distintas
        // combinaciones de _Surface/_Blend/_Cull, con y sin normales, con
        // y sin la segunda cara duplicada: siempre opaco. Un Quad simple
        // con el MISMO material SI se mezclaba bien (transparencia real).
        // La malla en abanico quedo descartada por completo: ahora el cono
        // es un Quad chato (igual que el anillo de ShapeMarkerFx) con una
        // textura que recorta la forma de cuna -- opaca en blanco dentro
        // del angulo/radio, transparente afuera -- y el tinte final se
        // sigue aplicando por color de material como siempre.
        static Mesh mallaConoQuad;
        static Mesh MallaConoQuad()
        {
            if (mallaConoQuad != null) return mallaConoQuad;
            var m = new Mesh { name = "MinimapConoDeVisionQuad" };
            m.vertices = new Vector3[]
            {
                new Vector3(-1f, 0f, -1f),
                new Vector3(1f, 0f, -1f),
                new Vector3(1f, 0f, 1f),
                new Vector3(-1f, 0f, 1f),
            };
            m.uv = new Vector2[] { new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(0f, 1f) };
            m.triangles = new int[] { 0, 2, 1, 0, 3, 2 };
            m.RecalculateNormals();
            m.RecalculateBounds();
            m.hideFlags = HideFlags.HideAndDontSave;
            mallaConoQuad = m;
            return m;
        }

        // Mascara del abanico: blanco opaco dentro del angulo/radio del
        // cono (apice en el centro de la textura, abre hacia +V = +Z,
        // "adelante"), transparente afuera. El tinte/alfa final del cono
        // los pone el material (ver NuevoMaterialTransparente); esta
        // textura solo recorta la forma.
        static Texture2D texturaCono;
        static Texture2D TexturaCono()
        {
            if (texturaCono != null) return texturaCono;
            // R15 ("reemplazar conos pixelados de minimapa"): antes 64 px con borde duro (escalera visible al ampliar el cono a 70 m).
            // Ahora 256 px con el borde suavizado analiticamente (alfa por distancia al borde del abanico) y filtro bilineal.
            const int size = 256;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp; tex.filterMode = FilterMode.Bilinear;
            float medioAnguloRad = ConoMedioAnguloGrados * Mathf.Deg2Rad;
            float c = (size - 1) * 0.5f; float pxU = 1f / c;   // tamano de un pixel en unidades u/v
            var pix = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float u = (x - c) / c, v = (y - c) / c;
                    float d = Mathf.Sqrt(u * u + v * v);
                    // distancia con signo (en pixeles) a cada borde: arco exterior, y las dos rectas del abanico
                    float dArco = (1f - d) / pxU;
                    float ang = Mathf.Atan2(Mathf.Abs(u), Mathf.Max(v, 1e-5f));
                    float dRecta = v > 0f ? (medioAnguloRad - ang) * d / pxU : -1f;
                    float a = Mathf.Clamp01(Mathf.Min(dArco, dRecta) + 0.5f);
                    // el apice se desvanece un poco para que no haya un punto duro
                    pix[y * size + x] = new Color32(255, 255, 255, (byte)(a * 255f));
                }
            }
            tex.SetPixels32(pix);
            tex.Apply();
            tex.hideFlags = HideFlags.HideAndDontSave;
            texturaCono = tex;
            return texturaCono;
        }

        // Llamado cada frame desde TickFollow (mismo recorrido que ya mueve
        // el icono): un simple SetLocalScale es barato, y el alcance de
        // vision cambia con la postura/mira (StanceVisionMultiplier,
        // AmpliacionDeVisionActual), asi que no alcanza con fijarlo una sola
        // vez al detectar el target.
        void ActualizarRadioCono()
        {
            if (conoDeVision == null) return;
            float radio = vehiculoMioPintado ? ConoDeVehiculoRadio : brainDetectado != null ? brainDetectado.EffectiveVisionRange : ConoRadioFallback;
            if (Mathf.Abs(radio - conoRadioActual) < 0.05f) return;
            conoRadioActual = radio;
            var escalaIcono = transform.localScale;
            float sx = Mathf.Abs(escalaIcono.x) > 0.0001f ? radio / escalaIcono.x : radio;
            float sz = Mathf.Abs(escalaIcono.z) > 0.0001f ? radio / escalaIcono.z : radio;
            conoDeVision.localScale = new Vector3(sx, 1f, sz);
        }

        // BUG REAL reportado jugando: "el material de los conos de vision
        // no tiene transparencia" -- el material salia de DiamondGizmo.
        // NuevoMaterial (shader Unlit de URP, pensado para los rombos
        // SOLIDOS) y despues se le pisaban las propiedades _Surface/
        // _SrcBlend/_DstBlend a mano para volverlo transparente. Esas
        // propiedades reportaban los valores correctos al inspeccionar el
        // material en vivo, pero el cono se seguia viendo como un triangulo
        // gris solido, sin mezcla real con el fondo. En vez de seguir
        // peleando con el toggle de superficie del shader Unlit (pensado
        // para materiales opacos, no para este caso), el cono arma su
        // material directamente con Sprites/Default: shader nativo de
        // Unity, SIEMPRE alpha-blended por diseño (lo mismo que usa
        // cualquier sprite/UI de toda la vida), sin ninguna superficie que
        // alternar ni keyword que prender.
        static Shader shaderTransparente;
        static Shader ResolverShaderTransparente()
        {
            if (shaderTransparente != null && shaderTransparente.isSupported) return shaderTransparente;
            shaderTransparente = Shader.Find("Sprites/Default");
            return shaderTransparente;
        }

        static Material NuevoMaterialTransparente(Color c)
        {
            var shader = ResolverShaderTransparente();
            var m = shader != null ? new Material(shader) { hideFlags = HideFlags.HideAndDontSave } : DiamondGizmo.NuevoMaterial(c);
            m.color = c;
            var tex = TexturaCono();
            m.mainTexture = tex;
            return m;
        }

        void EnsureRenderer()
        {
            if (selfRenderer == null) selfRenderer = GetComponent<MeshRenderer>();
        }

        // Aliado caido: el icono parpadea en el minimapa (ver TickFollow).
        public bool CaidoParpadeando { get; private set; }
        bool ocultoPorVehiculo;

        // Bug: "en el minimapa no se ven mis aliados". El radio visible del minimapa es de 110 m (OrthoSizeMinimo) y el icono de
        // un soldado medía 4 m: 3 px de un minimapa de 150 px. Los iconos de SOLDADOS se escalan con el zoom real de la camara del
        // minimapa (un soldado ocupa ~6% del radio visible, ~9 px), sin tocar obstaculos ni objetivos.
        Vector3 escalaBase;
        bool escalaBaseTomada;
        public static float FraccionDelRadio = 0.065f;
        void AjustarEscalaAlZoom(float extra)
        {
            if (!escalaBaseTomada) { escalaBase = transform.localScale; escalaBaseTomada = true; }
            var mm = SP.UI.MinimapFollow.Activo;
            var cam = mm != null ? mm.MinimapCamera : null;
            float radio = cam != null ? cam.orthographicSize * FraccionDelRadio * 2f : escalaBase.x;
            float lado = Mathf.Max(escalaBase.x, radio) * extra;
            var nueva = new Vector3(lado, escalaBase.y, lado);
            if ((transform.localScale - nueva).sqrMagnitude > 0.0001f)
            {
                transform.localScale = nueva;
                conoRadioActual = -1f;   // el cono es hijo del icono: hay que recalcularlo con la escala nueva
            }
        }

        // Alta y baja en el unico recorrido de UI de mundo. Mismo patron
        // que SP.Core.WorldSystemsRegistry.
        void OnDestroy() => QuitarDelRegistro();

        void OnEnable()
        {
            RegistrarPorTarget();
            int expectedLayer = LayerMask.NameToLayer("Minimap");
            if (expectedLayer < 0) expectedLayer = 8;
            gameObject.layer = expectedLayer;

            EnsureRenderer();
            // Se arregla la escena en vivo y no solo la construccion nueva:
            // los iconos de SC_Gameplay estan serializados con la cuña, y
            // reconstruirlos a mano seria un diff de escena por soldado.
            //
            // Pedido explicito: "quiero q la UI de editor sea estimando los
            // valores pronosticados... antes del play y despues del play se
            // vea igual". Antes esto corria SOLO en Play, asi que el
            // minimapa en el editor mostraba los iconos sin pintar y sin
            // cono de vision hasta apretar Play. Como DetectarTarget() solo
            // lee datos ya serializados (Team, AiBrain) y no requiere
            // simulacion corriendo, es seguro correrlo tambien en Edit mode
            // (ver [ExecuteAlways] en la clase).
            if (esTriangulo || directionMarker != null) ConvertirEnTriangulo();
            DetectarTarget();
            WorldUiDirector.Register(this);
        }

        void OnDisable() => WorldUiDirector.Unregister(this);

        public bool IsRendered
        {
            get
            {
                EnsureRenderer();
                return selfRenderer != null && selfRenderer.enabled;
            }
        }

        // El director necesita el punto del mundo que representa el icono
        // sin tener que tocar Target por su cuenta.
        public Vector3 TargetPosition => Target != null ? Target.position : transform.position;

        // Antes esto era un LateUpdate propio: con cincuenta unidades eran
        // cincuenta LateUpdate por frame solo para copiar una posicion.
        // Ahora lo llama WorldUiDirector desde un unico recorrido.
        // Devuelve false si el icono se destruyo por quedarse sin objetivo.
        float ultimaX = float.NaN, ultimaZ = float.NaN, ultimaAltura = float.NaN;
        // WP11: icono de algo que no es soldado ni vehiculo (obstaculo, panel...): el director lo actualiza solo en los pases de reevaluacion (4 Hz),
        // no en cada frame. Solo cuando ya se resolvio el tipo del objetivo (en Play); si no, sigue el camino de siempre.
        public bool EsEstatico => vehiculoResuelto && soldierDetectado == null && vehiculoDetectado == null && !CaidoParpadeando;
        public bool UltimoRenderizado { get; set; }
        public bool TickFollow()
        {
            if (Target == null)
            {
                if (Application.isPlaying) Destroy(gameObject);
                else DestroyImmediate(gameObject);
                return false;
            }
            // BUG REAL reportado jugando: "al eliminar al enemigo no
            // desaparece del minimapa". El cuerpo del soldado muerto sigue
            // en la escena (no se destruye), asi que Target nunca pasaba a
            // null y el icono seguia seguido al cadaver para siempre.
            if (soldierDetectado != null && soldierDetectado.Health != null && !soldierDetectado.Health.IsAlive)
            {
                // Bugs #10 y #15: un ALIADO caido perdia el icono para siempre (se destruia y nadie lo volvia a crear al
                // revivirlo: "en el minimapa no se ven mis aliados"). Ahora el aliado caido queda en el minimapa PARPADEANDO
                // (necesita reanimacion) y al revivir vuelve a verse normal. Los enemigos muertos siguen desapareciendo.
                if (Application.isPlaying && soldierDetectado.Team == TeamId.Player && soldierDetectado.Role != RoleType.Civilian
                    && soldierDetectado.gameObject.activeInHierarchy)
                {
                    EnsureRenderer();
                    bool prendido = !soldierDetectado.Health.MuerteDefinitiva && Mathf.Repeat(Time.unscaledTime, 0.5f) < 0.3f;   // muerto de verdad: ya no pide ayuda
                    if (selfRenderer != null) selfRenderer.enabled = prendido;
                    if (conoDeVision != null && conoDeVision.gameObject.activeSelf) conoDeVision.gameObject.SetActive(false);
                    if (directionMarker != null && directionMarker.gameObject.activeSelf) directionMarker.gameObject.SetActive(false);
                    AjustarEscalaAlZoom(1.35f + 0.35f * Mathf.Sin(Time.unscaledTime * 12f));
                    transform.position = new Vector3(Target.position.x, height + 1f, Target.position.z);
                    ultimaAltura = float.NaN;   // al revivir hay que volver a escribir la altura normal
                    CaidoParpadeando = true;
                    return true;
                }
                if (Application.isPlaying) Destroy(gameObject);
                else DestroyImmediate(gameObject);
                return false;
            }
            if (CaidoParpadeando)
            {
                // Revivio: vuelve el icono normal.
                CaidoParpadeando = false;
                EnsureRenderer();
                if (selfRenderer != null) selfRenderer.enabled = true;
                if (conoDeVision != null) conoDeVision.gameObject.SetActive(true);
            }
            // Un soldado propio dentro de un vehiculo no dibuja su icono: el del vehiculo (amarillo si lo manejas) ya dice donde esta.
            if (soldierDetectado != null && Application.isPlaying && soldierDetectado.Team == TeamId.Player)
            {
                bool montado = soldierDetectado.Brain != null && soldierDetectado.Brain.MontadoEnVehiculo;
                if (montado != ocultoPorVehiculo)
                {
                    ocultoPorVehiculo = montado;
                    EnsureRenderer();
                    if (selfRenderer != null) selfRenderer.enabled = !montado;
                    if (conoDeVision != null) conoDeVision.gameObject.SetActive(!montado);
                }
                if (montado) return true;
            }
            if (vehiculoDetectado != null && Application.isPlaying) { PintarVehiculo(vehiculoDetectado); AjustarEscalaAlZoom(vehiculoMioPintado ? 1.5f : 1.1f); }
            if (soldierDetectado != null && Application.isPlaying) AjustarEscalaAlZoom(1f);
            // El poseido se dibuja un poco mas alto que el resto: con la
            // escuadra pegada al jugador (caso comun al arrancar la mision)
            // los discos coplanares se pisan entre si y "vos" quedabas
            // indistinguible de un aliado cualquiera debajo tuyo.
            float alturaIcono = height + (esPoseidoPintado ? 0.5f : 0f) + (vehiculoMioPintado ? 1f : 0f);
            // WP11: ~460 iconos de obstaculo (quietos) escribian su posicion cada frame (WorldUiDirector.LateUpdate era 1,4 ms constantes). Solo se
            // escribe si el objetivo se movio; el resto sigue pasando por aca igual (muertes, niebla y color no cambian).
            var posObjetivo = Target.position;
            if (posObjetivo.x != ultimaX || posObjetivo.z != ultimaZ || alturaIcono != ultimaAltura)
            {
                ultimaX = posObjetivo.x; ultimaZ = posObjetivo.z; ultimaAltura = alturaIcono;
                transform.position = new Vector3(posObjetivo.x, alturaIcono, posObjetivo.z);
            }
            // Antes esto solo giraba el icono si ya era un triangulo
            // (enemigos): un aliado es un circulo simetrico que no
            // necesitaba rotar. El cono de vision SI necesita la rotacion
            // real aunque el icono de abajo sea un circulo.
            if (esTriangulo || esDobleTriangulo || directionMarker != null || conoDeVision != null)
                transform.rotation = Quaternion.Euler(0f, Target.eulerAngles.y, 0f);
            if (autoColoreado) RepintarPorEquipo();
            ActualizarRadioCono();
            // Cono del vehiculo propio: gira con la torreta (el triangulo sigue al casco).
            if (vehiculoMioPintado && conoDeVision != null && vehiculoDetectado != null && Application.isPlaying)
            {
                var torreta = vehiculoDetectado.TorretaCanon;
                float yaw = torreta != null ? torreta.YawMundo : Target.eulerAngles.y;
                conoDeVision.rotation = Quaternion.Euler(0f, yaw, 0f);
            }
            return true;
        }

        // Solo se llama en los pases de reevaluacion del director (cada
        // ~0.25 s), el mismo espaciado que tenia el timer propio de cada
        // icono: la niebla no necesita resolverse por frame. El calculo de
        // "spotted" vive en el director porque ahi se hace por lote para
        // todos los iconos a la vez.
        public void ApplyFog(bool spotted)
        {
            // Sin el guard de Application.isPlaying: WorldUiDirector no
            // tiene [ExecuteAlways], asi que su LateUpdate (el unico
            // camino real hacia este metodo) ya no corre en Edit mode por
            // si solo. El guard no protegia ningun caso real -- solo le
            // impedia a la suite headless (D1) verificar la niebla, que
            // hasta ahora no tenia ningun Check().
            if (!fogEnabled) return;
            EnsureRenderer();
            if (selfRenderer == null) return;
            selfRenderer.enabled = spotted;
            if (iconoDeTipo != null) iconoDeTipo.enabled = spotted;
            if (directionMarker != null) directionMarker.gameObject.SetActive(false); // los enemigos no llevan flecha
        }

        // Del plan del usuario: "En el minimapa hay 2 cubitos por soldado.
        // Corregirlo para q sea solo un triangulo simple".
        //
        // Eran dos de verdad: el disco (un Cylinder) MAS una cuña blanca
        // (un Cube) colgada adelante para indicar hacia donde mira. Desde
        // la camara cenital del minimapa eso no se lee como una unidad con
        // frente: se lee como dos manchas por soldado, y con la escuadra
        // junta el minimapa era un amontonamiento.
        //
        // Ahora es UNA sola pieza: el propio icono pasa a ser un triangulo
        // que apunta adonde mira la unidad. Misma cantidad de objetos que
        // un enemigo, la mitad que antes, y el frente se lee de un vistazo.
        [SerializeField] bool esTriangulo;

        // Bandera de un "doble triangulo"/bowtie que se documento (ver mas
        // abajo) pero cuya malla nunca se llego a escribir: nada la pone en
        // true todavia. Se declara igual porque TickFollow ya la consulta
        // para decidir si el icono necesita rotar con la unidad.
        bool esDobleTriangulo;

        // Compartida por todos los iconos: no tiene sentido una malla de
        // tres vertices por soldado.
        static Mesh mallaTriangulo;

        static Mesh MallaTriangulo()
        {
            if (mallaTriangulo != null) return mallaTriangulo;
            var m = new Mesh();
            m.name = "MinimapTriangulo";
            // Chato en XZ y apuntando a +Z, que es el frente de la unidad.
            // Encaja en el mismo circulo de radio 0,5 que ocupaba el disco,
            // asi que el localScale que ya tenia el icono sigue sirviendo.
            m.vertices = new[]
            {
                new Vector3(0f, 0f, 0.55f),
                new Vector3(-0.45f, 0f, -0.40f),
                new Vector3(0.45f, 0f, -0.40f),
            };
            // Las dos vueltas: el triangulo se ve desde arriba y desde
            // abajo. Una sola cara obliga a acertar el sentido de giro, y
            // si se erra el icono desaparece sin ningun error en consola.
            m.triangles = new[] { 0, 1, 2, 0, 2, 1 };
            m.normals = new[] { Vector3.up, Vector3.up, Vector3.up };
            m.RecalculateBounds();
            m.hideFlags = HideFlags.HideAndDontSave;
            mallaTriangulo = m;
            return m;
        }

        // El nombre historico se conserva: sigue significando "esta unidad
        // muestra hacia donde mira". Lo que cambio es COMO lo muestra.
        public void EnableDirectionMarker(int layer, float iconRadius)
        {
            ConvertirEnTriangulo();
        }

        public bool ConvertirEnTriangulo()
        {
            // La cuña vieja se borra aunque ya no la cree nadie: los
            // soldados de la escena YA la tienen guardada en el .unity, y
            // sin esto seguirian con los dos cubitos para siempre.
            if (directionMarker != null)
            {
                var go = directionMarker.gameObject;
                if (Application.isPlaying) Destroy(go); else DestroyImmediate(go);
                directionMarker = null;
            }

            var filtro = GetComponent<MeshFilter>();
            if (filtro == null) return false;
            filtro.sharedMesh = MallaTriangulo();
            esTriangulo = true;
            return true;
        }

        // Interior mas chico del "triangulo anidado" de abajo. Propio (no
        // reusa directionMarker): ese campo lo destruye OnEnable en cuanto
        // detecta uno serializado desde la escena horneada (limpieza de la
        // cuña vieja, ver ConvertirEnTriangulo mas arriba) y se llevaria
        // puesto el relleno de color apenas el icono se reactive.
        Transform trianguloAnidadoInterior;

        static Mesh mallaTrianguloChico;
        static Mesh MallaTrianguloChico()
        {
            if (mallaTrianguloChico != null) return mallaTrianguloChico;
            var m = new Mesh { name = "MinimapTrianguloChico" };
            m.vertices = new[]
            {
                new Vector3(0f, 0f, 0.40f),
                new Vector3(-0.32f, 0f, -0.30f),
                new Vector3(0.32f, 0f, -0.30f),
            };
            m.triangles = new[] { 0, 1, 2, 0, 2, 1 };
            m.normals = new[] { Vector3.up, Vector3.up, Vector3.up };
            m.RecalculateBounds();
            m.hideFlags = HideFlags.HideAndDontSave;
            mallaTrianguloChico = m;
            return m;
        }

        // Pedido explicito (ObjectiveDiamondMarker): "triangulo anidado" --
        // blanco de fondo (mas grande, contorno) + relleno de color (mas
        // chico, encima), mismo patron de capas que el rombo de mundo
        // (DiamondGizmo) pero chato en XZ para verse desde la camara
        // cenital del minimapa en vez de billboardeado a camara.
        public bool ConvertirEnTrianguloAnidado(Color colorInterior)
        {
            var filtro = GetComponent<MeshFilter>();
            if (filtro == null) return false;
            filtro.sharedMesh = MallaTriangulo();
            EnsureRenderer();
            if (selfRenderer != null) selfRenderer.sharedMaterial = DiamondGizmo.NuevoMaterialCompartido(Color.white);

            if (trianguloAnidadoInterior == null)
            {
                var go = new GameObject("TrianguloInterior", typeof(MeshFilter), typeof(MeshRenderer));
                go.transform.SetParent(transform, false);
                go.layer = gameObject.layer;
                // Un pelo mas arriba (no adelante, como en los rombos
                // billboardeados) para no competir en Z contra el
                // contorno: aca ambas piezas quedan chatas en el mismo
                // plano XZ, vistas desde arriba.
                go.transform.localPosition = new Vector3(0f, 0.01f, 0f);
                trianguloAnidadoInterior = go.transform;
            }
            var mf = trianguloAnidadoInterior.GetComponent<MeshFilter>();
            if (mf != null) mf.sharedMesh = MallaTrianguloChico();
            var mr = trianguloAnidadoInterior.GetComponent<MeshRenderer>();
            if (mr != null)
            {
                mr.sharedMaterial = DiamondGizmo.NuevoMaterialCompartido(colorInterior);
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                mr.receiveShadows = false;
            }

            esTriangulo = true;
            return true;
        }

        // Pedido explicito: "doble triangulo" -- un icono con mas superficie
        // y mas contraste que la flecha fina de un solo triangulo, leyendose
        // como un "moño"/reloj de arena: una punta apunta hacia donde mira la
        // unidad (igual que el triangulo simple) y la otra, mas chica, hacia
        // atras, para que el blip se note incluso a los zooms mas alejados
        // del minimapa.
        static Mesh mallaCirculo;
        static Mesh MallaCirculo()
        {
            if (mallaCirculo != null) return mallaCirculo;
            var m = new Mesh { name = "MinimapCirculo" };
            int segments = 16;
            var v = new Vector3[segments + 1];
            v[0] = Vector3.zero;
            for (int i = 0; i < segments; i++)
            {
                float angle = i * Mathf.PI * 2f / segments;
                v[i + 1] = new Vector3(Mathf.Cos(angle) * 0.5f, 0f, Mathf.Sin(angle) * 0.5f);
            }
            m.vertices = v;
            var t = new int[segments * 6];
            for (int i = 0; i < segments; i++)
            {
                int next = i + 1 < segments ? i + 2 : 1;
                t[i * 6] = 0; t[i * 6 + 1] = i + 1; t[i * 6 + 2] = next;
                t[i * 6 + 3] = 0; t[i * 6 + 4] = next; t[i * 6 + 5] = i + 1;
            }
            m.triangles = t;
            m.RecalculateNormals();
            m.RecalculateBounds();
            m.hideFlags = HideFlags.HideAndDontSave;
            mallaCirculo = m;
            return m;
        }

        public bool ConvertirEnCirculo()
        {
            if (directionMarker != null)
            {
                var go = directionMarker.gameObject;
                if (Application.isPlaying) Destroy(go); else DestroyImmediate(go);
                directionMarker = null;
            }
            var filtro = GetComponent<MeshFilter>();
            if (filtro == null) return false;
            filtro.sharedMesh = MallaCirculo();
            esTriangulo = false;
            return true;
        }

        static Mesh mallaRombo;
        static Mesh MallaRombo()
        {
            if (mallaRombo != null) return mallaRombo;
            var m = new Mesh { name = "MinimapRombo" };
            const float r = 0.5f;
            m.vertices = new[]
            {
                new Vector3(0f, 0f, r),
                new Vector3(r, 0f, 0f),
                new Vector3(0f, 0f, -r),
                new Vector3(-r, 0f, 0f),
            };
            m.triangles = new[] { 0, 1, 2, 0, 2, 3, 0, 2, 1, 0, 3, 2 };
            m.normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up };
            m.RecalculateBounds();
            m.hideFlags = HideFlags.HideAndDontSave;
            mallaRombo = m;
            return m;
        }

        public bool ConvertirEnRombo()
        {
            if (directionMarker != null)
            {
                var go = directionMarker.gameObject;
                if (Application.isPlaying) Destroy(go); else DestroyImmediate(go);
                directionMarker = null;
            }
            var filtro = GetComponent<MeshFilter>();
            if (filtro == null) return false;
            filtro.sharedMesh = MallaRombo();
            esTriangulo = false;
            return true;
        }

        [SerializeField] bool esCuadrado;
        public bool EsCuadrado => esCuadrado;

        static Mesh mallaCuadrado;

        static Mesh MallaCuadrado()
        {
            if (mallaCuadrado != null) return mallaCuadrado;
            var m = new Mesh();
            m.name = "MinimapCuadrado";
            // Mismo radio 0,5 que el disco/triangulo, para que el
            // localScale del icono (radius, 0.2, radius) siga sirviendo.
            const float lado = 0.5f;
            m.vertices = new[]
            {
                new Vector3(-lado, 0f, -lado),
                new Vector3(-lado, 0f, lado),
                new Vector3(lado, 0f, lado),
                new Vector3(lado, 0f, -lado),
            };
            // Dos caras (arriba y abajo), mismo motivo que MallaTriangulo:
            // una sola cara desaparece el icono si se erra el sentido de
            // giro visto desde la camara cenital.
            m.triangles = new[] { 0, 1, 2, 0, 2, 3, 0, 2, 1, 0, 3, 2 };
            m.normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up };
            m.RecalculateBounds();
            m.hideFlags = HideFlags.HideAndDontSave;
            mallaCuadrado = m;
            return m;
        }

        public bool ConvertirEnCuadrado()
        {
            var filtro = GetComponent<MeshFilter>();
            if (filtro == null) return false;
            filtro.sharedMesh = MallaCuadrado();
            esCuadrado = true;
            return true;
        }

        // Color fijo para los obstaculos del minimapa (D1): no son un
        // bando -- no atacan, no se poseen -- asi que no comparten paleta
        // con el azul de la escuadra ni el rojo enemigo. Pedido explicito:
        // "muchisimo contraste" y "los rectangulos gris claro, fondo negro
        // oscuro" -- el gris piedra apagado de antes casi se fundia con el
        // fondo del minimapa; un gris CLARO sobre el fondo casi negro
        // (MinimapFollow.ColorDeFondo) se lee de un vistazo.
        // Bug #380 (2026-11-08): "en el minimapa los obstaculos deberian verse transparentes y grises leves, mientras que los enemigos deben hacer mucho
        // contraste". Antes un gris casi blanco (0,80) competia con los rombos; ahora es un gris oscuro y leve (el rojo de los enemigos resalta solo).
        public static readonly Color ObstacleMinimapColor = new Color(0.30f, 0.32f, 0.35f, 0.55f);

        const string ObstaclesRootName = "ObstaculoIconosRoot";

        // Un icono de minimapa por cada ObstacleMarker de la escena (D1).
        // Los soldados y vehiculos ya traian el suyo puesto a mano en
        // SC_Gameplay, pero nadie armaba el de los obstaculos: el
        // minimapa no decia nada del terreno hasta acercarse. Idempotente
        // por destruir-y-rearmar (mismo patron que
        // SP.Core.Coberturas.Registrar): llamarlo de nuevo no duplica.
        public static int RegistrarVehiculosLibres()
        {
            int count = 0;
            int layer = LayerMask.NameToLayer("Minimap");
            if (layer < 0) layer = 8;
            var root = SP.Core.RaicesDeEscena.Buscar("VehiculosIconosRoot");
            if (root == null) root = new GameObject("VehiculosIconosRoot");

            foreach (var v in SP.Vehicles.Vehicle.Todos)
            {
                if (v.GetComponentInChildren<MinimapIcon>() == null)
                {
                    var icon = Spawn(v.transform, Color.gray, layer, 2.0f);
                    icon.transform.SetParent(root.transform, true);
                    icon.ConvertirEnCuadrado();
                    count++;
                }
            }
            return count;
        }

        // Piso subido de 1.4 a 2.8: con el radio visible del minimapa
        // agrandado (ver MinimapFollow.OrthoSizeMinimo, de 26 a 110 m) el
        // mismo icono ocupa una fraccion de los pixeles de antes -- sin este
        // ajuste los obstaculos chicos quedaban en 1-2 px, indistinguibles
        // del fondo.
        public static int RegistrarObstaculos(Color color, float radius = 2.8f)
        {
            var previo = SP.Core.RaicesDeEscena.Buscar(ObstaclesRootName);
            if (previo != null)
            {
                if (Application.isPlaying) Destroy(previo);
                else DestroyImmediate(previo);
            }

            int layer = LayerMask.NameToLayer("Minimap");
            if (layer < 0) layer = 8; // TagManager trae "Minimap" fijo en el indice 8.

            var root = new GameObject(ObstaclesRootName).transform;
            SP.Core.WorldSystemsRegistry.EnsurePopulated();
            var marcas = SP.Core.WorldSystemsRegistry.Obstacles;
            foreach (var marca in marcas)
            {
                if (marca == null) continue;   // registro de una escena anterior (recarga de SC_Gameplay en la misma sesion)
                var icon = Spawn(marca.transform, color, layer, radius);
                icon.transform.SetParent(root, true);
                // C2: cuadrado, no circulo -- lo interactuable se
                // distingue de una unidad por la FORMA, no solo el color.
                icon.ConvertirEnCuadrado();

                // Un muro de 20 m o una casa no pueden verse como el mismo
                // cuadradito que un barril: el icono toma la huella real
                // (en el plano XZ) del obstaculo, con el tamaño de siempre
                // como piso.
                var col = marca.GetComponent<Collider>();
                if (col != null)
                {
                    var tam = col.bounds.size;
                    icon.transform.localScale = new Vector3(Mathf.Max(radius, tam.x), 0.2f, Mathf.Max(radius, tam.z));
                }
            }
            return marcas.Count;
        }

        public static MinimapIcon Spawn(Transform target, Color color, int layer, float radius = 1.6f)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = "MinimapIcon";
            go.layer = layer;
            var col = go.GetComponent<Collider>();
            if (col != null)
            {
                if (Application.isPlaying) SP.Core.Decorado.SinColision(col);
                else DestroyImmediate(col);
            }
            go.transform.localScale = new Vector3(radius, 0.2f, radius);

            var rend = go.GetComponent<MeshRenderer>();
            // Unlit (no SafeMaterial.Create, que es Lit): mismo bug de fondo
            // que ya se encontro en los rombos de mundo -- de noche, con
            // ambiente casi negro y luz de luna azulada, un material Lit
            // apaga los colores que no tengan componente azul (el rojo de
            // un enemigo, el gris claro de un obstaculo) justo cuando mas
            // contraste hace falta en el minimapa.
            rend.sharedMaterial = DiamondGizmo.NuevoMaterialCompartido(color);
            rend.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            rend.receiveShadows = false;

            var icon = go.AddComponent<MinimapIcon>();
            icon.Target = target;
            return icon;
        }

        // Bug #302 ("no veo a los enemigos en el minimapa"): los vehiculos que nacen en juego (camionetas del asalto, perseguidoras de la huida,
        // oleadas) se instancian desde una plantilla y el icono NO es hijo del vehiculo, asi que nunca lo tenian. Idempotente.
        public static MinimapIcon AsegurarParaVehiculo(SP.Vehicles.Vehicle v)
        {
            if (v == null) return null;
            var previo = BuscarPorTarget(v.transform);
            if (previo != null) return previo;
            int layer = LayerMask.NameToLayer("Minimap");
            if (layer < 0) layer = 8;
            var root = SP.Core.RaicesDeEscena.Buscar("VehiculosIconosRoot");
            if (root == null) root = new GameObject("VehiculosIconosRoot");
            var icon = Spawn(v.transform, Color.gray, layer, 2.0f);
            icon.transform.SetParent(root.transform, true);
            icon.ConvertirEnCuadrado();
            return icon;
        }

        // Evita el doble icono cuando la escena ya trae uno horneado por
        // MinimapIconBakePipeline (editor) y ademas algo llama Spawn() de
        // nuevo al entrar en Play (domain reload -> OnEnable de vuelta en
        // el spawneador, ver UnitLocatorCylinder). Barrido directo por
        // Target en vez de confiar en el orden de OnEnable entre objetos
        // distintos, que Unity no garantiza.
        public static bool ExisteIconoPara(Transform target) => BuscarPorTarget(target) != null;

        // El icono de un vehiculo NO es su hijo (ver MinimapIconBakePipeline:
        // ponerlo como hijo hacia que Vehicle.RefreshOccupancyColor lo
        // agarrara con GetComponentsInChildren<Renderer>() y le pisara el
        // material al re-tintar el chasis -- BUG REAL, NullReferenceException
        // en Vehicle.cs:250 la primera vez que alguien subia/bajaba).
        // Vehicle.cs usa esto para encontrar "su" icono sin depender de la
        // jerarquia.
        // Optimizacion (tirones en la fuga del tanque): el barrido FindObjectsByType sobre ~500 iconos costaba ~10 ms CADA VEZ que se
        // activaba un soldado (UnitLocatorCylinder.OnEnable) o nacia una camioneta. En Play se consulta un diccionario por Target; un solo
        // barrido completo inicial lo llena con los iconos horneados que todavia no pasaron por OnEnable.
        static readonly Dictionary<Transform, MinimapIcon> porTarget = new Dictionary<Transform, MinimapIcon>();
        static bool registroCompleto;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ReiniciarRegistroPorTarget() { porTarget.Clear(); registroCompleto = false; }

        void RegistrarPorTarget() { if (Application.isPlaying && target != null) porTarget[target] = this; }
        void QuitarDelRegistro() { if (target != null && porTarget.TryGetValue(target, out var m) && m == this) porTarget.Remove(target); }

        public static MinimapIcon BuscarPorTarget(Transform target)
        {
            if (target == null) return null;
            if (Application.isPlaying)
            {
                if (porTarget.TryGetValue(target, out var rapido) && rapido != null) return rapido;
                if (registroCompleto) return null;
                registroCompleto = true;
                foreach (var icon in FindObjectsByType<MinimapIcon>(FindObjectsInactive.Include)) if (icon.Target != null) porTarget[icon.Target] = icon;
                return porTarget.TryGetValue(target, out var lento) ? lento : null;
            }
            foreach (var icon in FindObjectsByType<MinimapIcon>(FindObjectsInactive.Include))
                if (icon.Target == target) return icon;
            return null;
        }
    }
}
