using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.AI.Navigation;
using SP.Actors;
using SP.Ai;
using SP.CameraSystem;
using SP.Combat;
using SP.Niveles;
using SP.Player;
using SP.Presentation;
using SP.Vehicles;

namespace SP.EditorTools
{
    // Kit comun de los planos de niveles nuevos: copia publica del kit de BlockoutScenesBuilder (que no se toca), mas marcadores,
    // zonas de objetivo y director. Un plano hace: Base(...) -> geometria y unidades -> Marcador/ZonaObjetivo/Director -> Cerrar(...).
    public static class KitDePlano
    {
        public const string Dir = "Assets/_Project/Scenes/";
        const string MatDir = "Assets/_Project/Materials/Blocking/";
        const string PrefabEnemigo = "Assets/_Project/Prefabs/P_Soldier_Enemy.prefab";
        const string PrefabTanque = "Assets/_Project/Prefabs/P_Vehicle_Blindado.prefab";
        const string EscenaBase = "Assets/_Project/Scenes/SC_Gameplay.unity";
        // Raices de SC_Gameplay que son "el juego" (HUD, camaras, sistemas, escuadra, blindado, armas y luz); el resto es el nivel 1.
        static readonly string[] RaicesDeJuego = { "UI_World", "UI_Canvas", "Vehicles", "Weapons", "Cameras", "Systems", "PlayerSquad", "Environment", "PostProceso_Noche" };

        static readonly Color ColEnemigo = new Color(0.95f, 0.25f, 0.20f), ColFlanker = new Color(0.95f, 0.55f, 0.15f), ColVigia = new Color(0.65f, 0.12f, 0.12f);

        static Transform raiz, marcadores;
        static readonly List<Soldier> enemigos = new List<Soldier>();
        static ProjectilePool pool;
        static int capaDeMinimapa;
        static readonly Dictionary<string, Material> matCache = new Dictionary<string, Material>();

        public static Transform Raiz => raiz;
        public static IReadOnlyList<Soldier> Enemigos => enemigos;
        public static IReadOnlyList<Soldier> Escuadra => escuadra;
        public static Vehicle Blindado => blindado;

        // ---------------------------------------------------------------- materiales y piezas
        public static Material Mat(string clave, Color c)
        {
            if (matCache.TryGetValue(clave, out var m) && m != null) return m;
            if (!AssetDatabase.IsValidFolder(MatDir.TrimEnd('/'))) AssetDatabase.CreateFolder("Assets/_Project/Materials", "Blocking");
            string ruta = MatDir + "M_Blockout_" + clave + ".mat";
            m = AssetDatabase.LoadAssetAtPath<Material>(ruta);
            if (m == null)
            {
                m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "M_Blockout_" + clave };
                m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", 0.05f);
                AssetDatabase.CreateAsset(m, ruta);
            }
            matCache[clave] = m;
            return m;
        }

        public static Material MatDe(string tipo)
        {
            switch (tipo)
            {
                case "Muro": return Mat("Muro", new Color(0.52f, 0.53f, 0.56f));
                case "Casa": return Mat("Casa", new Color(0.74f, 0.63f, 0.48f));
                case "Torre": return Mat("Torre", new Color(0.42f, 0.38f, 0.38f));
                case "Contenedor": return Mat("Contenedor", new Color(0.45f, 0.30f, 0.22f));
                case "Brecha": return Mat("Brecha", new Color(0.78f, 0.45f, 0.35f));        // muro debil: se rompe
                case "Altura": return Mat("Altura", new Color(0.66f, 0.70f, 0.78f));        // plataformas y rampas
                case "Piso": return Mat("Piso", new Color(0.80f, 0.82f, 0.80f));
                case "ZonaAliada": return Mat("ZonaAliada", new Color(0.35f, 0.60f, 0.95f));
                case "ZonaEnemiga": return Mat("ZonaEnemiga", new Color(0.90f, 0.35f, 0.30f));
                case "Objetivo": return Mat("Objetivo", new Color(1f, 0.90f, 0.25f));
                case "Curacion": return Mat("Curacion", new Color(0.30f, 0.85f, 0.55f));
                case "Barro": return Mat("Barro", new Color(0.27f, 0.21f, 0.14f));
                case "Agua": return Mat("Agua", new Color(0.14f, 0.24f, 0.30f));
                case "Carga": return Mat("Carga", new Color(0.85f, 0.14f, 0.10f));
                case "Torreta": return Mat("Torreta", new Color(0.20f, 0.22f, 0.25f));
                default: return Mat("Cobertura", new Color(0.36f, 0.45f, 0.30f));
            }
        }

        // Cubo con base en y (el piso es y=0). solido: cubo que bloquea (marcador de obstaculo + hueco en el NavMesh).
        public static GameObject Cubo(string nombre, string tipo, float x, float z, float w, float h, float d, float y = 0f, bool solido = true, int vida = 999999, float rotY = 0f)
        {
            var c = GameObject.CreatePrimitive(PrimitiveType.Cube);
            c.name = nombre;
            c.transform.SetParent(raiz, false);
            c.transform.position = new Vector3(x, y + h * 0.5f, z);
            c.transform.rotation = Quaternion.Euler(0f, rotY, 0f);
            c.transform.localScale = new Vector3(w, h, d);
            c.GetComponent<MeshRenderer>().sharedMaterial = MatDe(tipo);
            if (solido)
            {
                var m = c.AddComponent<ObstacleMarker>();
                var so = new SerializedObject(m);
                so.FindProperty("maxHealth").intValue = vida;
                so.ApplyModifiedPropertiesWithoutUndo();
                LevelBlockoutBuilder.AgregarVolumenNoCaminable(c);
            }
            return c;
        }

        public static void Cob(float x, float z, bool horizontal = true) => Cubo("Cobertura", "Cobertura", x, z, horizontal ? 3f : 1f, 1.2f, horizontal ? 1f : 3f, 0f, true, 300);
        public static void Muro(string n, float x0, float x1, float z, float alto = 4f, float grosor = 2f, string tipo = "Muro", int vida = 999999) => Cubo(n, tipo, (x0 + x1) * 0.5f, z, x1 - x0, alto, grosor, 0f, true, vida);
        public static void MuroZ(string n, float z0, float z1, float x, float alto = 4f, float grosor = 2f, string tipo = "Muro", int vida = 999999) => Cubo(n, tipo, x, (z0 + z1) * 0.5f, grosor, alto, z1 - z0, 0f, true, vida);

        // Plataforma sin hueco de NavMesh: su techo se camina (se sube por rampa). Solo se pone el marcador de obstaculo no.
        public static void Plataforma(string n, float x, float z, float w, float d, float alto) => Macizo(Cubo(n, "Altura", x, z, w, alto, d, 0f, false));

        // Cubo que se pisa por arriba pero no por dentro: sin esto el horneado dejaba NavMesh ADENTRO (isla al piso de abajo) y las rutas
        // hacia o desde un punto cercano a la pared salian parciales. El volumen termina 0,5 m bajo el techo: el techo se sigue caminando.
        public static void Macizo(GameObject cubo)
        {
            float alto = cubo.transform.localScale.y, abajo = 0.1f, arriba = 0.5f;
            var vol = cubo.AddComponent<NavMeshModifierVolume>();
            vol.center = new Vector3(0f, -(arriba + abajo) * 0.5f / alto, 0f);
            vol.size = new Vector3(1f, (alto - arriba + abajo) / alto, 1f);
            vol.area = 1;   // no caminable
        }

        // Rampa que sube hacia +Z local (rotY la orienta). (x,z) = centro del arranque; sube "alto" a lo largo de "largo".
        public static void Rampa(string n, float x, float z, float ancho, float largo, float alto, float rotY, float y0 = 0f)
        {
            var pivote = new GameObject(n).transform;
            pivote.SetParent(raiz, false);
            pivote.position = new Vector3(x, y0, z);
            pivote.rotation = Quaternion.Euler(0f, rotY, 0f);
            float hip = Mathf.Sqrt(largo * largo + alto * alto), ang = Mathf.Atan2(alto, largo) * Mathf.Rad2Deg;
            var c = GameObject.CreatePrimitive(PrimitiveType.Cube);
            c.name = n + "_Losa";
            c.transform.SetParent(pivote, false);
            c.transform.localPosition = new Vector3(0f, alto * 0.5f - 0.1f, largo * 0.5f);
            c.transform.localRotation = Quaternion.Euler(-ang, 0f, 0f);
            c.transform.localScale = new Vector3(ancho, 0.2f, hip);
            c.GetComponent<MeshRenderer>().sharedMaterial = MatDe("Altura");
            // Sin esta marca la losa es una pared para el motor (NavService.BlocksMovement) y ademas nada sube la altura: el NavMesh
            // mostraba el camino pero ni el jugador ni la IA podian recorrerlo.
            var r = c.AddComponent<SP.Operacion.RampaCaminable>();
            r.abajo = pivote.position;
            r.arriba = pivote.position + pivote.forward * largo;
            r.alturaInicial = y0;
            r.alturaDelFinal = y0 + alto;
            r.anchoMedio = ancho * 0.5f;
        }

        // Parche de color plano en el piso (sin collider): marca zonas (aliada, enemiga, objetivo, curacion).
        public static void Zona(string nombre, string tipo, float x, float z, float w, float d, float y = 0f)
        {
            var c = GameObject.CreatePrimitive(PrimitiveType.Cube);
            c.name = nombre;
            c.transform.SetParent(raiz, false);
            c.transform.position = new Vector3(x, y + 0.03f, z);
            c.transform.localScale = new Vector3(w, 0.06f, d);
            c.GetComponent<MeshRenderer>().sharedMaterial = MatDe(tipo);
            Object.DestroyImmediate(c.GetComponent<Collider>());
        }

        public static void Letrero(string texto, float x, float z, float y = 6f, float tam = 0.6f)
        {
            var g = new GameObject("Letrero_" + texto.Split('\n')[0]);
            g.transform.SetParent(raiz, false);
            g.transform.position = new Vector3(x, y, z);
            var t = g.AddComponent<TextMesh>();
            t.text = texto; t.fontSize = 48; t.characterSize = tam * 0.12f; t.anchor = TextAnchor.MiddleCenter; t.alignment = TextAlignment.Center;
            t.color = Color.white;
        }

        public static void Erizo(float x, float z) => Cubo("Erizo", "Cobertura", x, z, 2.2f, 1.6f, 2.2f, 0f, true, 500);

        // ---------------------------------------------------------------- unidades
        public static Soldier Enemigo(string nombre, RoleType rol, float x, float z, float y = 0f, Vector2[] ronda = null, int vida = 180)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabEnemigo);
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, Hijo("Enemigos"));
            go.name = nombre;
            go.transform.position = new Vector3(x, y + 0.8f, z);
            var s = go.GetComponent<Soldier>();
            s.Configure(nombre, TeamId.Enemy, rol, vida);
            PrefabUtility.RecordPrefabInstancePropertyModifications(s);
            if (go.GetComponent<EnemyAlertIndicatorView>() == null) go.AddComponent<EnemyAlertIndicatorView>();
            if (go.GetComponent<UnitLocatorCylinder>() == null) go.AddComponent<UnitLocatorCylinder>();
            MinimapIcon.Spawn(go.transform, new Color(0.95f, 0.15f, 0.1f), capaDeMinimapa, 2f).EnableFogOfWar();

            // Puntos de ronda vacios (sin esferas ni linea a la vista).
            Transform[] marcas = null;
            if (ronda != null && ronda.Length > 1)
            {
                var puntos = new GameObject("Ronda_" + nombre).transform;
                puntos.SetParent(Hijo("Rondas"), false);
                marcas = new Transform[ronda.Length];
                for (int i = 0; i < marcas.Length; i++)
                {
                    marcas[i] = new GameObject("P" + (i + 1)).transform;
                    marcas[i].SetParent(puntos, false);
                    marcas[i].position = new Vector3(ronda[i].x, y + 0.8f, ronda[i].y);
                }
            }
            var brain = go.GetComponent<AiBrain>();
            brain.SetPatrolWaypoints(marcas);
            PrefabUtility.RecordPrefabInstancePropertyModifications(brain);
            enemigos.Add(s);
            return s;
        }

        public static Vector2[] Rect(float cx, float cz, float hx, float hz) => new[] { new Vector2(cx - hx, cz - hz), new Vector2(cx + hx, cz - hz), new Vector2(cx + hx, cz + hz), new Vector2(cx - hx, cz + hz) };

        public static Transform Hijo(string nombre)
        {
            var t = raiz.Find(nombre);
            if (t == null) { t = new GameObject(nombre).transform; t.SetParent(raiz, false); }
            return t;
        }

        public static GameObject Torreta(string nombre, float x, float z, float rotY, float y = 0f)
        {
            var g = new GameObject(nombre);
            g.transform.SetParent(raiz, false);
            g.transform.position = new Vector3(x, y, z);
            g.transform.rotation = Quaternion.Euler(0f, rotY, 0f);
            var caja = g.AddComponent<BoxCollider>(); caja.center = new Vector3(0f, 0.55f, 0f); caja.size = new Vector3(2.2f, 1.1f, 1.6f);
            var baseT = GameObject.CreatePrimitive(PrimitiveType.Cube);
            baseT.name = "Base"; baseT.transform.SetParent(g.transform, false);
            baseT.transform.localPosition = new Vector3(0f, 0.55f, 0f); baseT.transform.localScale = new Vector3(2f, 1.1f, 1.4f);
            baseT.GetComponent<MeshRenderer>().sharedMaterial = MatDe("Torreta"); Object.DestroyImmediate(baseT.GetComponent<Collider>());
            var canon = GameObject.CreatePrimitive(PrimitiveType.Cube);
            canon.name = "Canon"; canon.transform.SetParent(g.transform, false);
            canon.transform.localPosition = new Vector3(0f, 1.25f, 0.7f); canon.transform.localScale = new Vector3(0.25f, 0.25f, 1.6f);
            canon.GetComponent<MeshRenderer>().sharedMaterial = MatDe("Torreta"); Object.DestroyImmediate(canon.GetComponent<Collider>());
            LevelBlockoutBuilder.AgregarVolumenNoCaminable(g);
            TorretaFija.Instalar(g);
            return g;
        }

        public static Vehicle TanqueEnemigo(string nombre, float x, float z, float rot, Vector2[] ruta)
        {
            var prefabTanque = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabTanque);
            var prefabEnemigo = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabEnemigo);
            var tanque = (GameObject)PrefabUtility.InstantiatePrefab(prefabTanque, Hijo("Enemigos"));
            tanque.name = nombre;
            tanque.transform.SetPositionAndRotation(new Vector3(x, 0.6f, z), Quaternion.Euler(0f, rot, 0f));
            var tripulacion = new Soldier[2];
            string[] suf = { "_Conductor", "_Artillero" };
            for (int i = 0; i < 2; i++)
            {
                var go = (GameObject)PrefabUtility.InstantiatePrefab(prefabEnemigo, Hijo("Enemigos"));
                go.name = nombre + suf[i];
                go.transform.position = tanque.transform.position;
                go.GetComponent<AiBrain>().SetPatrolWaypoints(null);
                tripulacion[i] = go.GetComponent<Soldier>();
                enemigos.Add(tripulacion[i]);
            }
            var v = tanque.GetComponent<Vehicle>();
            v.ConfigurarTripulacion(tripulacion, new[] { VehicleSeatRole.Driver, VehicleSeatRole.Passenger2 }, true);
            var so = new SerializedObject(v); so.FindProperty("maxHealth").intValue = 360; so.ApplyModifiedPropertiesWithoutUndo();
            var pts = new Vector3[ruta.Length];
            for (int i = 0; i < pts.Length; i++) pts[i] = new Vector3(ruta[i].x, 0.6f, ruta[i].y);
            tanque.GetComponent<VehicleBrain>().ConfigurarPatrulla(pts, true, 0.5f);
            PrefabUtility.RecordPrefabInstancePropertyModifications(v);
            EditorUtility.SetDirty(v);
            return v;
        }

        // ---------------------------------------------------------------- base comun
        static List<Soldier> escuadra;
        static Vehicle blindado;

        // La base es SC_Gameplay sin su nivel: mismo HUD, camaras, sistemas, escuadra y ajustes que el nivel 1.
        // La escena se abre y Cerrar() la guarda con otro nombre: SC_Gameplay no se toca.
        public static void Base(string nombre, float anchoX, float largoZ, Vector3 spawnEscuadra)
        {
            matCache.Clear(); enemigos.Clear(); marcadores = null;
            var escena = EditorSceneManager.OpenScene(EscenaBase, OpenSceneMode.Single);
            Lightmapping.lightingDataAsset = null;   // los lightmaps horneados son del nivel 1

            GameObject suelo = null;
            foreach (var go in escena.GetRootGameObjects())
            {
                if (System.Array.IndexOf(RaicesDeJuego, go.name) < 0) { Object.DestroyImmediate(go); continue; }
                if (go.name != "Environment") continue;
                for (int i = go.transform.childCount - 1; i >= 0; i--)
                {
                    var hijo = go.transform.GetChild(i).gameObject;
                    if (hijo.name == "Ground") { hijo.transform.SetParent(null, true); suelo = hijo; }
                    else if (hijo.name.StartsWith("Terrain")) Object.DestroyImmediate(hijo);
                }
            }
            if (suelo == null) throw new System.InvalidOperationException("SC_Gameplay no tiene Environment/Ground");

            raiz = new GameObject("Nivel_" + nombre).transform;

            suelo.SetActive(true);
            suelo.transform.SetPositionAndRotation(new Vector3(0f, -0.5f, 0f), Quaternion.identity);
            suelo.transform.localScale = new Vector3(anchoX, 1f, largoZ);
            var piso = suelo.GetComponent<MeshRenderer>();
            piso.enabled = true;
            piso.sharedMaterial = MatDe("Piso");

            pool = null; blindado = null; capaDeMinimapa = 0;
            escuadra = new List<Soldier>();
            var armas = new List<Transform>();
            var soldados = new List<Soldier>();
            CameraRig rig = null; PlayerInputDriver driver = null;
            foreach (var go in escena.GetRootGameObjects())
            {
                if (pool == null) pool = go.GetComponentInChildren<ProjectilePool>(true);
                if (rig == null) rig = go.GetComponentInChildren<CameraRig>(true);
                if (driver == null) driver = go.GetComponentInChildren<PlayerInputDriver>(true);
                // El NavMesh se hornea sobre el piso de este plano; el del nivel 1 se va.
                foreach (var n in go.GetComponentsInChildren<NavMeshSurface>(true)) Object.DestroyImmediate(n);
                foreach (var v in go.GetComponentsInChildren<Vehicle>(true))
                {
                    if (v.name.StartsWith("Tanque_Enemigo")) Object.DestroyImmediate(v.gameObject);
                    else if (blindado == null) blindado = v;
                }
                if (go == null) continue;
                soldados.AddRange(go.GetComponentsInChildren<Soldier>(true));
                if (go.name == "Weapons") foreach (Transform t in go.transform) armas.Add(t);
            }
            foreach (var s in soldados)
                if (s != null && s.Team == TeamId.Player) escuadra.Add(s);
                else if (s != null) Object.DestroyImmediate(s.gameObject);

            // Iconos del minimapa de lo que ya no existe (y de paso la capa en la que van).
            foreach (var go in escena.GetRootGameObjects())
                foreach (var i in go.GetComponentsInChildren<MinimapIcon>(true))
                {
                    if (i == null) continue;
                    if (i.Target == null) Object.DestroyImmediate(i.gameObject);
                    else capaDeMinimapa = i.gameObject.layer;
                }

            var surface = suelo.AddComponent<NavMeshSurface>();
            surface.collectObjects = CollectObjects.All;
            surface.useGeometry = UnityEngine.AI.NavMeshCollectGeometry.PhysicsColliders;

            string[] orden = { "Vega", "Kes", "Doc" };
            for (int i = 0; i < orden.Length; i++)
                foreach (var s in escuadra)
                    if (s.name.Contains(orden[i])) s.transform.position = spawnEscuadra + new Vector3((i - 1) * 2.2f, 0.8f, i == 0 ? 0f : -1.5f);

            blindado.transform.position = spawnEscuadra + new Vector3(8f, 0.6f, -2f);
            blindado.transform.rotation = Quaternion.identity;
            if (driver != null) { driver.Vehicle = blindado; EditorUtility.SetDirty(driver); }
            for (int i = 0; i < armas.Count; i++) armas[i].position = spawnEscuadra + new Vector3(-6f + 1.2f * i, 0.4f, 4f);
            if (rig != null) { rig.usarPoseInicialRts = false; EditorUtility.SetDirty(rig); }   // la pose RTS a mano es del nivel 1

            Zona("Zona_Aliada", "ZonaAliada", spawnEscuadra.x, spawnEscuadra.z, 14f, 10f, spawnEscuadra.y);
        }

        // Cierra la escena: persiste materiales transitorios, enlaza enemigos, hornea NavMesh y guarda.
        public static string Cerrar(string nombre, string resumen)
        {
            LevelBlockoutBuilder.AjustarAlcancesDeCombate();

            // Enlazar la lista de enemigos en todo componente que la tenga (BattleManager, estado de mision...).
            foreach (var mb in Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include))
            {
                if (mb == null) continue;
                var f = mb.GetType().GetField("Enemies", BindingFlags.Public | BindingFlags.Instance);
                if (f != null && f.FieldType == typeof(List<Soldier>)) f.SetValue(mb, new List<Soldier>(enemigos));
                var pr = mb.GetType().GetProperty("Enemies", BindingFlags.Public | BindingFlags.Instance);
                if (pr != null && pr.CanWrite && pr.PropertyType == typeof(List<Soldier>)) pr.SetValue(mb, new List<Soldier>(enemigos));
            }

            PrepararServicios();
            PersistirMateriales();
            Physics.SyncTransforms();
            Object.FindAnyObjectByType<NavMeshSurface>().BuildNavMesh();
            SP.Core.NavService.Invalidate(); SP.Core.ActorRegistry.Invalidate();

            var escena = SceneManager.GetActiveScene();
            string ruta = Dir + nombre + ".unity";
            if (!EditorSceneManager.SaveScene(escena, ruta)) throw new System.InvalidOperationException("No se pudo guardar " + ruta);
            return $"{nombre}: {enemigos.Count} enemigos. {resumen}";
        }

        // Los materiales de la base de demo son transitorios (se destruyen entre corridas de la suite): se copian a assets.
        static void PersistirMateriales()
        {
            var copias = new Dictionary<Material, Material>();
            foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include))
            {
                if (r.GetComponent<TextMesh>() != null) continue;
                var mats = r.sharedMaterials; bool cambio = false;
                for (int i = 0; i < mats.Length; i++)
                {
                    var m = mats[i];
                    if (m == null || !string.IsNullOrEmpty(AssetDatabase.GetAssetPath(m))) continue;
                    if (!copias.TryGetValue(m, out var copia))
                    {
                        string clave = "Auto_" + m.shader.name.Replace('/', '_').Replace(' ', '_') + "_" + (m.HasProperty("_BaseColor") ? ColorUtility.ToHtmlStringRGBA(m.GetColor("_BaseColor")) : "x");
                        string ruta = MatDir + "M_" + clave + ".mat";
                        copia = AssetDatabase.LoadAssetAtPath<Material>(ruta);
                        if (copia == null) { copia = new Material(m) { name = "M_" + clave }; AssetDatabase.CreateAsset(copia, ruta); }
                        copias[m] = copia;
                    }
                    mats[i] = copia; cambio = true;
                }
                if (cambio) r.sharedMaterials = mats;
            }
        }

        // La base trae BattleManager (ganaria al matar a todos) y un cartel de "elimina a todos": aqui decide el director.
        static void PrepararServicios()
        {
            foreach (var b in Object.FindObjectsByType<BattleManager>(FindObjectsInactive.Include)) Object.DestroyImmediate(b);
            foreach (var g in Object.FindObjectsByType<GameplaySceneBootstrap>(FindObjectsInactive.Include)) { g.ObjectiveBanner = null; EditorUtility.SetDirty(g); }
            // Cartel de mision del nivel 1 en el primer cuadro: aqui lo anuncia el director.
            foreach (var f in Object.FindObjectsByType<SP.UI.PhaseBannerView>(FindObjectsInactive.Include))
            {
                var t = f.GetComponentInChildren<UnityEngine.UI.Text>(true);
                if (t == null) continue;
                t.text = ""; t.gameObject.SetActive(false);
                var link = t.GetComponent<SP.UI.FondoOpacoLink>();
                if (link != null && link.Fondo != null) link.Fondo.SetActive(false);
            }
        }

        // ---------------------------------------------------------------- marcadores, objetivos y director
        // Marcadores bajo la raiz "Marcadores" (M_Inicio, M_Extraccion, M_Obj_<n>, M_Aparicion_<zona>_<n>, M_Ruta_Vehiculo_<n>).
        public static Transform Marcador(string nombre, float x, float z, float y = 0f, float rotY = 0f)
        {
            if (marcadores == null) marcadores = Hijo("Marcadores");
            var t = new GameObject(nombre).transform;
            t.SetParent(marcadores, false);
            t.SetPositionAndRotation(new Vector3(x, y, z), Quaternion.Euler(0f, rotY, 0f));
            return t;
        }

        // Zona logica mas su parche ambar en el piso.
        public static ZonaDeObjetivo ZonaObjetivo(string nombre, float x, float z, float radio, float y = 0f)
        {
            Zona("Parche_" + nombre, "Objetivo", x, z, radio * 1.4f, radio * 1.4f, y);
            var g = new GameObject(nombre);
            g.transform.SetParent(raiz, false);
            g.transform.position = new Vector3(x, y, z);
            var zona = g.AddComponent<ZonaDeObjetivo>();
            zona.radio = radio;
            return zona;
        }

        public static T Director<T>(ZonaDeObjetivo zonaFinal) where T : DirectorDeNivelBase
        {
            var g = new GameObject("DirectorDeNivel");
            g.transform.SetParent(raiz, false);
            var d = g.AddComponent<T>();
            d.prefabEnemigo = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabEnemigo);
            if (marcadores == null) marcadores = Hijo("Marcadores");
            d.raizMarcadores = marcadores;
            d.raizEnemigos = Hijo("Enemigos");
            d.zonaFinal = zonaFinal;
            EditorUtility.SetDirty(d);
            return d;
        }

        // Los sistemas de SC_Gameplay sin nivel, escuadra ni armas, en un prefab: los usa Sal Negra (ver SistemasDeCampana). No guarda ninguna escena.
        [MenuItem("SP/Campana/Hornear sistemas")]
        // Lo que el prefab no puede guardar (objetos que solo viven en la escena): sale en el registro para reponerlo en SistemasDeCampana.Poner.
        static void AvisarPerdidas(GameObject raiz)
        {
            foreach (var c in raiz.GetComponentsInChildren<Component>(true))
            {
                if (c == null) continue;
                var p = new SerializedObject(c).GetIterator();
                while (p.NextVisible(true))
                {
                    if (p.propertyType != SerializedPropertyType.ObjectReference || p.objectReferenceValue == null || EditorUtility.IsPersistent(p.objectReferenceValue)) continue;
                    var t = p.objectReferenceValue is Component k ? k.transform : p.objectReferenceValue is GameObject g ? g.transform : null;
                    if (t != null && t.IsChildOf(raiz.transform)) continue;
                    Debug.LogWarning($"[Campana] el prefab pierde {c.name}/{c.GetType().Name}.{p.propertyPath} = {p.objectReferenceValue.name} ({p.objectReferenceValue.GetType().Name})");
                }
            }
        }

        public static void HornearSistemas()
        {
            Base("Sistemas", 60f, 60f, Vector3.zero);
            PrepararServicios();
            var escena = SceneManager.GetActiveScene();
            var raizNueva = new GameObject("SistemasDeCampana");
            var s = raizNueva.AddComponent<SP.Campana.SistemasDeCampana>();
            s.prefabAliado = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/P_Soldier_Ally.prefab");
            s.prefabEnemigo = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabEnemigo);
            // El blindado del mando no existe aca: queda guardado y lejos para que nadie lo encuentre.
            if (blindado != null) { blindado.gameObject.SetActive(false); blindado.transform.position = Vector3.down * 500f; }
            foreach (var go in escena.GetRootGameObjects())
            {
                if (go.name != "UI_World" && go.name != "UI_Canvas" && go.name != "Cameras" && go.name != "Systems" && go.name != "Vehicles") continue;
                if (PrefabUtility.IsPartOfPrefabInstance(go)) PrefabUtility.UnpackPrefabInstance(PrefabUtility.GetOutermostPrefabInstanceRoot(go), PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
                go.transform.SetParent(raizNueva.transform, true);
            }
            foreach (var i in raizNueva.GetComponentsInChildren<MinimapIcon>(true)) Object.DestroyImmediate(i.gameObject);
            foreach (var d in raizNueva.GetComponentsInChildren<PlayerInputDriver>(true)) d.Squad = new List<Soldier>();
            PersistirMateriales();
            AvisarPerdidas(raizNueva);
            const string ruta = "Assets/_Project/Resources/Campana/SistemasDeCampana.prefab";
            PrefabUtility.SaveAsPrefabAsset(raizNueva, ruta, out bool ok);
            Debug.Log($"[Campana] sistemas {(ok ? "horneados" : "SIN GUARDAR")}: {raizNueva.GetComponentsInChildren<Transform>(true).Length} objetos en {ruta}");
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        }

        // Nivel minimo jugable: piso de 60x60, escuadra al sur, 1 enemigo a un lado y zona de victoria al norte.
        public static string PlanoMinimo<T>(string escena, string titulo) where T : DirectorDeNivelBase
        {
            Base(escena.Replace("SC_", ""), 60f, 60f, new Vector3(0f, 0f, -20f));
            Letrero(titulo, 0f, -10f, 5f);
            Cob(-6f, -4f); Cob(6f, 6f);
            Enemigo("Enemigo_Guardia_1", RoleType.Enemy, 14f, 12f);
            var meta = ZonaObjetivo("Zona_Victoria", 0f, 22f, 5f);
            Marcador("M_Inicio", 0f, -20f);
            Marcador("M_Obj_1", 0f, 22f);
            Marcador("M_Extraccion", 0f, 22f);
            Marcador("M_Aparicion_norte_1", -20f, 24f, 0f, 180f);
            Marcador("M_Ruta_Vehiculo_1", 8f, -22f);
            Director<T>(meta);
            return Cerrar(escena, "Plano minimo: llegar a la zona.");
        }
    }
}
