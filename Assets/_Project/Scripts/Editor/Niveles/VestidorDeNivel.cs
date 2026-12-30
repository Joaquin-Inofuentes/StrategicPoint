using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Unity.AI.Navigation;
using SP.Efectos;
using SP.Presentation;

namespace SP.EditorTools
{
    // Fase Coherencia P4.7: viste la escena abierta de un nivel nuevo DESPUES de que el plano la cerro. Trabaja solo con
    // lo que hay en la escena (material M_Blockout_<tipo>, nombre del cubo y marcadores), asi sirve para cualquier plano.
    //
    // Reglas: el arte nunca lleva collider (el NavMesh sale de los colliders, asi que no cambia) y cada pieza cabe en la
    // caja del cubo que viste. El arte de un cubo cuelga de el ("ArteBloque"): si el obstaculo se derrumba, se va con el.
    // Lo demas cuelga de la raiz "Vestido". Es idempotente.
    public static class VestidorDeNivel
    {
        const string DirPrefabs = "Assets/_Project/Prefabs/ArteMundo/";
        const string DirMat = "Assets/_Project/Materials/Vestido";
        const string DirTex = "Assets/_Project/Textures/Vestido";
        public const string NombreRaiz = "Vestido";
        // "ArteOp": ObstacleMarker le pasa el oscurecido por dano (solo modulos del kit; las piezas propias conservan color).
        public const string NombreArte = "ArteOp", NombreArteFijo = "ArteBloque";
        const string PrefijoBlockout = "M_Blockout_";
        public const float MetrosCuadradosPorLuz = 400f;

        sealed class Estilo
        {
            public BiomaDeCampo Bioma;
            public Color Suelo, SueloVeta, Estructura, Metal, Luz, Ambiente, Niebla;
            public string[] Borde;     // lo que rodea el mapa, por fuera
        }

        static Estilo estilo;
        static string escenaActual;
        static readonly Dictionary<string, Material> materiales = new Dictionary<string, Material>();

        static Estilo EstiloDe(string escena)
        {
            var bioma = ContextoDeNivel.BiomaDeNombre(escena, BiomaDeCampo.Bosque);
            switch (bioma)
            {
                case BiomaDeCampo.Industrial:
                    return new Estilo
                    {
                        Bioma = bioma, Suelo = new Color(0.2f, 0.19f, 0.18f), SueloVeta = new Color(0.12f, 0.1f, 0.09f),
                        Estructura = new Color(0.33f, 0.32f, 0.31f), Metal = new Color(0.36f, 0.22f, 0.14f),
                        Luz = new Color(1f, 0.66f, 0.34f), Ambiente = new Color(0.1f, 0.085f, 0.11f), Niebla = new Color(0.16f, 0.11f, 0.11f),
                        Borde = new[] { "P_Mod_Valla_Alambrado", "P_Mod_Valla_Chapa", "P_Env_Barril", "P_Env_Palet", "P_Env_Poste_Caido" }
                    };
                case BiomaDeCampo.Ruta:
                    return new Estilo
                    {
                        Bioma = bioma, Suelo = new Color(0.36f, 0.29f, 0.2f), SueloVeta = new Color(0.25f, 0.2f, 0.14f),
                        Estructura = new Color(0.4f, 0.36f, 0.3f), Metal = new Color(0.3f, 0.28f, 0.24f),
                        Luz = new Color(1f, 0.76f, 0.48f), Ambiente = new Color(0.1f, 0.1f, 0.14f), Niebla = new Color(0.13f, 0.12f, 0.15f),
                        Borde = new[] { "P_Env_Auto_Quemado", "P_Env_Neumaticos", "P_Env_Poste_Caido", "P_Env_Escombro_Pila_A", "P_Env_Muro_Caido" }
                    };
                case BiomaDeCampo.Ciudad:
                    return new Estilo
                    {
                        Bioma = bioma, Suelo = new Color(0.24f, 0.23f, 0.22f), SueloVeta = new Color(0.16f, 0.15f, 0.14f),
                        Estructura = new Color(0.36f, 0.34f, 0.32f), Metal = new Color(0.27f, 0.27f, 0.28f),
                        Luz = new Color(1f, 0.74f, 0.45f), Ambiente = new Color(0.09f, 0.085f, 0.12f), Niebla = new Color(0.12f, 0.1f, 0.13f),
                        Borde = new[] { "P_Env_Escombro_Pila_A", "P_Env_Escombro_Pila_B", "P_Env_Muro_Caido", "P_Env_Auto_Quemado" }
                    };
                default:
                    bool valle = escena.Contains("Nivel5");
                    return new Estilo
                    {
                        Bioma = BiomaDeCampo.Bosque,
                        Suelo = valle ? new Color(0.17f, 0.2f, 0.12f) : new Color(0.2f, 0.16f, 0.1f),
                        SueloVeta = valle ? new Color(0.21f, 0.17f, 0.11f) : new Color(0.12f, 0.09f, 0.06f),
                        Estructura = new Color(0.3f, 0.3f, 0.28f), Metal = new Color(0.22f, 0.25f, 0.2f),
                        Luz = new Color(1f, 0.78f, 0.5f), Ambiente = new Color(0.07f, 0.1f, 0.14f), Niebla = new Color(0.075f, 0.12f, 0.15f),
                        Borde = new[] { "P_Env_ArbolA", "P_Env_ArbolB", "P_Env_ArbolA", "P_Env_ArbolB", "P_Env_Arbusto_Grande", "P_Env_Arbusto_Medio" }
                    };
            }
        }

        [MenuItem("Strategic Point/Nivel/Vestir nivel nuevo (escena abierta)")]
        public static void VestirAbierta() => Debug.Log(Vestir(SceneManager.GetActiveScene().name));

        public static string Vestir(string escena)
        {
            var s = SceneManager.GetActiveScene();
            escenaActual = escena;
            estilo = EstiloDe(escena);
            materiales.Clear();
            naturales.Clear();

            Limpiar(s);
            var raiz = new GameObject(NombreRaiz).transform;

            var suelo = BuscarSuelo(s);
            var area = suelo != null ? suelo.bounds : new Bounds(Vector3.zero, new Vector3(60f, 1f, 60f));
            var marcadores = Marcadores(s);
            var cubos = Renderers(s);
            var solidos = new List<Bounds>();
            var estructuras = new List<Bounds>();
            int vestidos = 0;

            foreach (var mr in cubos)
            {
                var mat = mr.sharedMaterial;
                if (mat == null || !mat.name.StartsWith(PrefijoBlockout)) continue;
                string clave = mat.name.Substring(PrefijoBlockout.Length);
                if (mr == suelo) continue;
                var col = mr.GetComponent<Collider>();
                if (col != null) solidos.Add(mr.bounds);
                if (col == null && mr.bounds.size.y <= 0.12f) { Parche(mr, clave, raiz); continue; }
                // Tambien los muros y pilares fijos (sin ObstacleMarker): si no, quedan como cajas lisas.
                bool fijo = col != null && (clave == "Muro" || clave == "Torre");
                if (mr.GetComponent<ObstacleMarker>() != null || fijo)
                {
                    if (mr.bounds.size.y >= 1.5f) estructuras.Add(mr.bounds);
                    if (VestirSolido(mr, clave)) { vestidos++; continue; }
                }
                mr.sharedMaterial = MaterialPara(mr.name, clave);
            }

            if (suelo != null) suelo.sharedMaterial = MaterialDeSuelo(area);
            Delantal(raiz, area);
            int borde = Borde(raiz, area);
            int luces = Luces(raiz, area, solidos, marcadores);
            Detalle(raiz, area, solidos, marcadores);
            Marcas(raiz, marcadores);
            Minimapa(raiz, estructuras, marcadores);
            // Lo que haya quedado con color plano (piezas sueltas de las torretas, parches raros).
            foreach (var mr in Renderers(s))
                if (mr.enabled && mr.sharedMaterial != null && mr.sharedMaterial.name.StartsWith(PrefijoBlockout))
                    mr.sharedMaterial = MaterialPara(mr.name, mr.sharedMaterial.name.Substring(PrefijoBlockout.Length));

            AssetDatabase.SaveAssets();
            // La noche del juego (luna, estrellas, niebla) y encima el tono del bioma. PonerDeNoche guarda la escena.
            if (!string.IsNullOrEmpty(s.path)) NightLightingBuilder.PonerDeNoche();
            // Mas claro que el nivel 1 (que tiene lightmaps y farolas propias): al nivel 2, si no las paredes salen negras.
            RenderSettings.ambientLight = estilo.Ambiente * 2.2f;
            foreach (var l in Todos<Light>(s))
                if (l.type == LightType.Directional) l.intensity = 0.55f;
            RenderSettings.fogColor = estilo.Niebla;
            EditorSceneManager.MarkSceneDirty(s);
            if (!string.IsNullOrEmpty(s.path)) EditorSceneManager.SaveScene(s);
            return $"Vestido {estilo.Bioma}: {vestidos} cubos con arte, {luces} luces, {borde} piezas de borde.";
        }

        // ---------------------------------------------------------------- lectura de la escena (solo desde sus raices)
        static List<T> Todos<T>(Scene s) where T : Component
        {
            var lista = new List<T>();
            foreach (var go in s.GetRootGameObjects()) lista.AddRange(go.GetComponentsInChildren<T>(true));
            return lista;
        }

        static List<MeshRenderer> Renderers(Scene s) => Todos<MeshRenderer>(s);

        static MeshRenderer BuscarSuelo(Scene s)
        {
            foreach (var go in s.GetRootGameObjects())
                if (go.name == "Ground") return go.GetComponent<MeshRenderer>();
            return null;
        }

        static List<Transform> Marcadores(Scene s)
        {
            var lista = new List<Transform>();
            foreach (var t in Todos<Transform>(s))
                if (t.parent != null && t.parent.name == "Marcadores") lista.Add(t);
            return lista;
        }

        static void Limpiar(Scene s)
        {
            var viejos = new List<GameObject>();
            foreach (var t in Todos<Transform>(s))
                if (t.name == NombreArte || t.name == NombreArteFijo || (t.parent == null && t.name == NombreRaiz)) viejos.Add(t.gameObject);
            foreach (var g in viejos) if (g != null) Object.DestroyImmediate(g);
        }

        // ---------------------------------------------------------------- materiales
        static Material Mat(string clave, Color color, float suavidad = 0.08f, Color emision = default, bool sinLuz = false)
        {
            if (materiales.TryGetValue(clave, out var m) && m != null) return m;
            Carpeta(DirMat);
            string ruta = DirMat + "/M_Vestido_" + clave + ".mat";
            var shader = Shader.Find(sinLuz ? "Universal Render Pipeline/Unlit" : "Universal Render Pipeline/Lit");
            m = AssetDatabase.LoadAssetAtPath<Material>(ruta);
            if (m == null) { m = new Material(shader) { name = "M_Vestido_" + clave }; AssetDatabase.CreateAsset(m, ruta); }
            m.shader = shader;
            m.SetColor("_BaseColor", color);
            if (!sinLuz) m.SetFloat("_Smoothness", suavidad);
            if (emision.maxColorComponent > 0f)
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", emision);
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            }
            EditorUtility.SetDirty(m);
            materiales[clave] = m;
            return m;
        }

        static void Carpeta(string ruta)
        {
            if (AssetDatabase.IsValidFolder(ruta)) return;
            int i = ruta.LastIndexOf('/');
            Carpeta(ruta.Substring(0, i));
            AssetDatabase.CreateFolder(ruta.Substring(0, i), ruta.Substring(i + 1));
        }

        static Material MaterialDeBioma(string nombre, Color c, float suavidad = 0.08f) => Mat(estilo.Bioma + "_" + nombre, c, suavidad);

        static Material MatEstructura() => MaterialDeBioma("Estructura", estilo.Estructura);
        static Material MatMetal() => Mat(estilo.Bioma + "_Metal", estilo.Metal, 0.35f);
        static Material MatOscuro() => Mat("Metal_Oscuro", new Color(0.12f, 0.13f, 0.14f), 0.3f);
        static Material MatBaliza() => Mat("Baliza_Alarma", PaletaDeCampo.Enemigo * 0.5f, 0.2f, PaletaDeCampo.Enemigo * 2.5f);

        // Cubos que quedan como geometria (plataformas, rampas, terraplenes, caminos): material por lo que dicen ser.
        static Material MaterialPara(string nombre, string clave)
        {
            string n = (nombre + " " + clave).ToLowerInvariant();
            if (Tiene(n, "torreta", "canon", "base torreta") || clave == "Torreta") return MatOscuro();
            if (Tiene(n, "agua", "rio", "charco")) return Mat("Agua", PaletaDeCampo.Agua * 0.7f, 0.85f);
            if (Tiene(n, "barro")) return Mat("Barro", PaletaDeCampo.Barro, 0.45f);
            if (Tiene(n, "asfalto", "calle", "carretera")) return Mat("Asfalto", new Color(0.11f, 0.11f, 0.12f), 0.15f);
            if (Tiene(n, "camino", "huella", "sendero")) return MaterialDeBioma("Camino", estilo.Suelo * 1.35f);
            if (Tiene(n, "roca", "colina", "cerro", "terraza", "loma", "talud")) return MaterialDeBioma("Roca", new Color(0.24f, 0.23f, 0.21f));
            if (Tiene(n, "madera", "tabla", "muelle")) return Mat("Madera", new Color(0.3f, 0.21f, 0.13f));
            if (Tiene(n, "metal", "chapa", "pasarela", "puente_metal", "tuberia")) return MatMetal();
            return MatEstructura();
        }

        static bool Tiene(string texto, params string[] partes)
        {
            foreach (var p in partes) if (texto.Contains(p)) return true;
            return false;
        }

        // Suelo: color del bioma con vetas y grano (textura generada una vez por bioma), repetida cada 12 m.
        static Material MaterialDeSuelo(Bounds area)
        {
            var m = Mat("Suelo_" + escenaActual, Color.white, estilo.Bioma == BiomaDeCampo.Bosque ? 0.3f : 0.05f);
            m.SetTexture("_BaseMap", TexturaDeSuelo());
            m.SetTextureScale("_BaseMap", new Vector2(area.size.x / 12f, area.size.z / 12f));
            EditorUtility.SetDirty(m);
            return m;
        }

        static Texture2D TexturaDeSuelo()
        {
            Carpeta(DirTex);
            string ruta = DirTex + "/T_Suelo_" + escenaActual + ".png";
            const int N = 256;
            var tex = new Texture2D(N, N, TextureFormat.RGB24, false);
            var azar = new System.Random(VestidoDeContexto.SemillaDe(escenaActual));
            var pix = new Color[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    // Ruido sobre un toro: la textura repite sin costura.
                    float a = x * Mathf.PI * 2f / N, b = y * Mathf.PI * 2f / N;
                    float n = Mathf.PerlinNoise(11f + Mathf.Cos(a) * 1.6f + Mathf.Sin(b), 7f + Mathf.Sin(a) * 1.6f + Mathf.Cos(b) * 1.3f);
                    float grano = 0.9f + 0.2f * (float)azar.NextDouble();
                    var c = Color.Lerp(estilo.Suelo, estilo.SueloVeta, Mathf.Clamp01((n - 0.4f) * 3f)) * grano;
                    c.a = 1f;
                    pix[y * N + x] = c;
                }
            tex.SetPixels(pix);
            File.WriteAllBytes(Path.Combine(Directory.GetCurrentDirectory(), ruta), tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(ruta, ImportAssetOptions.ForceUpdate);
            return AssetDatabase.LoadAssetAtPath<Texture2D>(ruta);
        }

        // ---------------------------------------------------------------- piezas
        static readonly Dictionary<string, Bounds> naturales = new Dictionary<string, Bounds>();

        // Instancia sin colliders ni scripts dentro de un contenedor; 'natural' es su caja en el espacio del contenedor.
        static Transform Pieza(Transform padre, string prefab, out Bounds natural)
        {
            natural = default;
            var origen = AssetDatabase.LoadAssetAtPath<GameObject>(DirPrefabs + prefab + ".prefab");
            if (origen == null) return null;
            var caja = new GameObject(prefab).transform;
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(origen, caja);
            inst.transform.localPosition = Vector3.zero;
            foreach (var c in inst.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(c);
            // Una sola luz por farol (la de Luces()): la del prefab se apaga. Se desactiva y no se borra por UniversalAdditionalLightData.
            foreach (var l in inst.GetComponentsInChildren<Light>(true)) { l.shadows = LightShadows.None; l.enabled = false; PrefabUtility.RecordPrefabInstancePropertyModifications(l); }
            foreach (var mb in inst.GetComponentsInChildren<MonoBehaviour>(true)) if (mb != null && !(mb is UnityEngine.Rendering.Universal.UniversalAdditionalLightData)) Object.DestroyImmediate(mb);
            if (!naturales.TryGetValue(prefab, out natural))
            {
                bool hay = false;
                foreach (var mf in inst.GetComponentsInChildren<MeshFilter>(true))
                {
                    if (mf.sharedMesh == null) continue;
                    var m = mf.transform.localToWorldMatrix;   // la caja esta en el origen sin girar
                    var b = mf.sharedMesh.bounds;
                    for (int i = 0; i < 8; i++)
                    {
                        var p = m.MultiplyPoint3x4(b.center + Vector3.Scale(b.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1)));
                        if (!hay) { natural = new Bounds(p, Vector3.zero); hay = true; }
                        else natural.Encapsulate(p);
                    }
                }
                if (!hay || natural.size.x < 0.01f || natural.size.y < 0.01f || natural.size.z < 0.01f) { Object.DestroyImmediate(caja.gameObject); return null; }
                naturales[prefab] = natural;
            }
            caja.SetParent(padre, false);
            return caja;
        }

        // Llena exactamente la caja (centro y tamano en el espacio del padre) con el modulo, girandolo 90 si hace falta.
        static bool Encajar(Transform padre, string prefab, Vector3 centro, Vector3 tam)
        {
            var t = Pieza(padre, prefab, out var b);
            if (t == null) return false;
            bool girar = (b.size.x >= b.size.z) != (tam.x >= tam.z);
            var escala = girar ? new Vector3(tam.z / b.size.x, tam.y / b.size.y, tam.x / b.size.z)
                               : new Vector3(tam.x / b.size.x, tam.y / b.size.y, tam.z / b.size.z);
            var giro = Quaternion.Euler(0f, girar ? 90f : 0f, 0f);
            t.localScale = escala;
            t.localRotation = giro;
            t.localPosition = centro - giro * Vector3.Scale(b.center, escala);
            return true;
        }

        // Modulos repetidos a lo largo del eje mayor de la caja.
        static int Fila(Transform padre, string prefab, Vector3 s, float largoModulo, Vector3 centro = default)
        {
            bool aX = s.x >= s.z;
            float largo = aX ? s.x : s.z;
            int cant = Mathf.Clamp(Mathf.RoundToInt(largo / largoModulo), 1, 80), n = 0;
            for (int i = 0; i < cant; i++)
            {
                float u = -largo * 0.5f + (i + 0.5f) * largo / cant;
                var c = centro + (aX ? new Vector3(u, 0f, 0f) : new Vector3(0f, 0f, u));
                var tam = aX ? new Vector3(largo / cant, s.y, s.z) : new Vector3(s.x, s.y, largo / cant);
                if (Encajar(padre, prefab, c, tam)) n++;
            }
            return n;
        }

        static GameObject Prim(PrimitiveType tipo, string nombre, Transform padre, Vector3 pos, Vector3 tam, Material mat, Quaternion giro = default)
        {
            var g = GameObject.CreatePrimitive(tipo);
            g.name = nombre;
            Object.DestroyImmediate(g.GetComponent<Collider>());
            g.transform.SetParent(padre, false);
            g.transform.localPosition = pos;
            g.transform.localRotation = giro.w == 0f && giro.x == 0f && giro.y == 0f && giro.z == 0f ? Quaternion.identity : giro;
            // Cilindro de Unity: 2 m de alto.
            g.transform.localScale = tipo == PrimitiveType.Cylinder ? new Vector3(tam.x, tam.y * 0.5f, tam.z) : tam;
            g.GetComponent<MeshRenderer>().sharedMaterial = mat;
            return g;
        }

        static bool VestirSolido(MeshRenderer mr, string clave)
        {
            var cubo = mr.transform;
            var s = cubo.localScale;
            var raiz = new GameObject(NombreArte).transform;
            raiz.SetParent(cubo, false);
            raiz.localScale = new Vector3(1f / s.x, 1f / s.y, 1f / s.z);   // cancela la escala: metros reales
            string n = cubo.name.ToLowerInvariant();
            bool ok;

            if (Tiene(n, "tanque", "deposito", "silo", "cisterna")) ok = Tanque(raiz, s);
            else if (Tiene(n, "chimenea")) ok = Chimenea(raiz, s);
            else if (Tiene(n, "tuberia", "caneria", "ducto")) ok = Tuberia(raiz, s);
            else if (Tiene(n, "antena", "mastil")) ok = Antena(raiz, s);
            else if (Tiene(n, "roca", "colina", "cerro", "terraza", "loma", "talud")) ok = false;
            else if (Tiene(n, "bidon", "barril")) ok = Grilla(raiz, "P_Env_Barril", s, 0.8f);
            else if (Tiene(n, "caja", "palet")) ok = Grilla(raiz, "P_Env_Caja_Madera", s, 1f);
            else if (Tiene(n, "erizo")) ok = Encajar(raiz, "P_Env_Barricada_Erizo", Vector3.zero, s);
            else if (Tiene(n, "murocaido", "muro_caido")) ok = Fila(raiz, "P_Env_Muro_Caido", s, 4f) > 0;
            else if (Tiene(n, "escombro", "resto")) ok = Fila(raiz, "P_Env_Escombro_Pila_A", s, 3f) > 0;
            else if (Tiene(n, "valla", "alambrado", "reja", "cerca")) ok = Fila(raiz, "P_Mod_Valla_Alambrado", s, 3.8f) > 0;
            else if (Tiene(n, "chapa")) ok = Fila(raiz, "P_Mod_Valla_Chapa", s, 3.8f) > 0;
            else if (Tiene(n, "carro", "auto", "camion", "chasis")) ok = Encajar(raiz, "P_Env_Auto_Quemado", Vector3.zero, s);
            else if (Tiene(n, "sacos", "saco")) ok = Fila(raiz, "P_Env_Barricada_Sacos", s, 3f) > 0;
            else if (Tiene(n, "bunker", "nido")) ok = Bunker(raiz, s);
            else if (Tiene(n, "pilar", "columna", "pilote")) ok = Encajar(raiz, "P_Mod_Muro_Pilar", Vector3.zero, s);
            else if (clave == "Contenedor" || Tiene(n, "contenedor")) ok = Contenedor(raiz, s);
            else if (clave == "Casa" || Tiene(n, "casa", "galpon", "caseta", "cuartel", "edificio")) ok = Edificio(raiz, s, false);
            else if (clave == "Torre" || Tiene(n, "torre")) ok = Edificio(raiz, s, true);
            else if (clave == "Brecha") ok = Fila(raiz, "P_Mod_Muro_RotoAlto", s, 3.8f) > 0;
            else if (Mathf.Min(s.x, s.z) > 12f) ok = false;              // una mole: queda como geometria con material
            else if (clave == "Muro" || s.y >= 2.5f) ok = Muro(raiz, s);
            else
            {
                int hash = 0; foreach (char c in cubo.name + cubo.position.ToString("F0")) hash = unchecked(hash * 31 + c);
                bool concreto = Tiene(n, "barricada") || hash % 3 == 0;
                ok = Fila(raiz, concreto ? "P_Env_Barricada_Concreto" : "P_Env_Barricada_Sacos", s, concreto ? 2.3f : 3f) > 0;
            }

            if (ok)
            {
                mr.enabled = false;
                // El tinte de dano parte del color del material del cubo: blanco = solo oscurece.
                mr.sharedMaterial = Mat("Cubo_Vestido", Color.white);
                foreach (var r in raiz.GetComponentsInChildren<MeshRenderer>(true))
                    if (r.sharedMaterial != null && r.sharedMaterial.name.StartsWith("M_Vestido_")) { raiz.name = NombreArteFijo; break; }
            }
            else Object.DestroyImmediate(raiz.gameObject);
            return ok;
        }

        static bool Muro(Transform raiz, Vector3 s)
        {
            if (Fila(raiz, "P_Mod_Muro_Recto", s, 3.8f) == 0) return false;
            // Pilares en las puntas y cada ~12 m, dentro de la caja del muro.
            bool aX = s.x >= s.z;
            float largo = aX ? s.x : s.z, grueso = aX ? s.z : s.x;
            float lado = Mathf.Min(grueso * 1.05f, 2.2f);
            int tramos = Mathf.Max(1, Mathf.RoundToInt(largo / 12f));
            for (int k = 0; k <= tramos; k++)
            {
                float u = Mathf.Lerp(-largo * 0.5f + lado * 0.5f, largo * 0.5f - lado * 0.5f, (float)k / tramos);
                Encajar(raiz, "P_Mod_Muro_Pilar", aX ? new Vector3(u, 0f, 0f) : new Vector3(0f, 0f, u), new Vector3(lado, s.y, lado));
            }
            return true;
        }

        static bool Edificio(Transform raiz, Vector3 s, bool torre)
        {
            float g = Mathf.Min(0.5f, Mathf.Min(s.x, s.z) * 0.25f);
            int n = 0;
            for (int lado = 0; lado < 4; lado++)
            {
                bool aX = lado < 2;
                float signo = lado % 2 == 0 ? 1f : -1f;
                float largo = aX ? s.x : s.z;
                int cant = Mathf.Max(1, Mathf.RoundToInt(largo / 3.8f));
                for (int i = 0; i < cant; i++)
                {
                    float u = -largo * 0.5f + (i + 0.5f) * largo / cant;
                    string mod = !torre && !aX && i == cant / 2 ? "P_Mod_Muro_Puerta" : !torre && i % 2 == 1 ? "P_Mod_Muro_Ventana" : "P_Mod_Muro_Recto";
                    var c = aX ? new Vector3(u, 0f, signo * (s.z - g) * 0.5f) : new Vector3(signo * (s.x - g) * 0.5f, 0f, u);
                    var tam = aX ? new Vector3(largo / cant, s.y, g) : new Vector3(g, s.y, largo / cant);
                    if (Encajar(raiz, mod, c, tam)) n++;
                }
            }
            if (n == 0) return false;
            Prim(PrimitiveType.Cube, "Techo", raiz, new Vector3(0f, s.y * 0.5f - 0.12f, 0f), new Vector3(s.x, 0.24f, s.z), MatOscuro());
            if (torre) Encajar(raiz, "P_Env_Emplazamiento_MG", new Vector3(0f, s.y * 0.5f + 0.4f, 0f), new Vector3(1.4f, 0.8f, 1.4f));
            return true;
        }

        static bool Bunker(Transform raiz, Vector3 s)
        {
            if (Fila(raiz, "P_Env_Barricada_Concreto", s, 2.3f) == 0) return false;
            Encajar(raiz, "P_Env_Emplazamiento_MG", new Vector3(0f, s.y * 0.5f + 0.35f, 0f), new Vector3(1.3f, 0.7f, 1.3f));
            return true;
        }

        static bool Grilla(Transform raiz, string prefab, Vector3 s, float modulo)
        {
            int nx = Mathf.Clamp(Mathf.RoundToInt(s.x / modulo), 1, 8), ny = Mathf.Clamp(Mathf.RoundToInt(s.y / modulo), 1, 3), nz = Mathf.Clamp(Mathf.RoundToInt(s.z / modulo), 1, 8);
            var tam = new Vector3(s.x / nx, s.y / ny, s.z / nz);
            int n = 0;
            for (int ix = 0; ix < nx; ix++)
                for (int iy = 0; iy < ny; iy++)
                    for (int iz = 0; iz < nz; iz++)
                        if (Encajar(raiz, prefab, new Vector3(-s.x * 0.5f + (ix + 0.5f) * tam.x, -s.y * 0.5f + iy * tam.y, -s.z * 0.5f + (iz + 0.5f) * tam.z) + Vector3.up * (tam.y * 0.5f), tam)) n++;
            return n > 0;
        }

        static bool Contenedor(Transform raiz, Vector3 s)
        {
            Prim(PrimitiveType.Cube, "Caja", raiz, Vector3.zero, new Vector3(s.x * 0.96f, s.y * 0.96f, s.z * 0.96f), MatMetal());
            bool aX = s.x >= s.z;
            float largo = aX ? s.x : s.z, grueso = aX ? s.z : s.x;
            int costillas = Mathf.Clamp(Mathf.RoundToInt(largo / 0.8f), 2, 24);
            for (int i = 0; i <= costillas; i++)
            {
                float u = Mathf.Lerp(-largo * 0.5f + 0.06f, largo * 0.5f - 0.06f, (float)i / costillas);
                var pos = aX ? new Vector3(u, 0f, 0f) : new Vector3(0f, 0f, u);
                var tam = aX ? new Vector3(0.12f, s.y, grueso) : new Vector3(grueso, s.y, 0.12f);
                Prim(PrimitiveType.Cube, "Costilla", raiz, pos, tam, i == 0 || i == costillas ? MatOscuro() : MatMetal());
            }
            Prim(PrimitiveType.Cube, "Marco", raiz, new Vector3(0f, s.y * 0.5f - 0.05f, 0f), new Vector3(s.x, 0.1f, s.z), MatOscuro());
            return true;
        }

        static bool Tanque(Transform raiz, Vector3 s)
        {
            float d = Mathf.Min(s.x, s.z), largo = Mathf.Max(s.x, s.z);
            var chapa = Mat("Tanque_Chapa", new Color(0.3f, 0.27f, 0.22f), 0.4f);
            int cuerpos = Mathf.Max(1, Mathf.RoundToInt(largo / d));
            for (int i = 0; i < cuerpos; i++)
            {
                float u = -largo * 0.5f + (i + 0.5f) * largo / cuerpos;
                var c = s.x >= s.z ? new Vector3(u, 0f, 0f) : new Vector3(0f, 0f, u);
                Prim(PrimitiveType.Cylinder, "Cuerpo", raiz, c, new Vector3(d * 0.94f, s.y * 0.96f, d * 0.94f), chapa);
                for (int k = 0; k < 3; k++)
                    Prim(PrimitiveType.Cylinder, "Aro", raiz, c + Vector3.up * ((k - 1) * s.y * 0.34f), new Vector3(d, 0.14f, d), MatOscuro());
                Prim(PrimitiveType.Sphere, "Baliza", raiz, c + Vector3.up * (s.y * 0.5f + 0.1f), Vector3.one * 0.3f, MatBaliza());
            }
            Prim(PrimitiveType.Cube, "Base", raiz, new Vector3(0f, -s.y * 0.5f + 0.12f, 0f), new Vector3(s.x, 0.24f, s.z), MatEstructura());
            return true;
        }

        static bool Chimenea(Transform raiz, Vector3 s)
        {
            float d = Mathf.Min(s.x, s.z);
            Prim(PrimitiveType.Cylinder, "Fuste", raiz, Vector3.zero, new Vector3(d * 0.85f, s.y, d * 0.85f), MatEstructura());
            for (int k = 0; k < 4; k++)
                Prim(PrimitiveType.Cylinder, "Aro", raiz, Vector3.up * (-s.y * 0.5f + s.y * (k + 1) / 4f - 0.1f), new Vector3(d, 0.2f, d), MatOscuro());
            Vapor(raiz, new Vector3(0f, s.y * 0.5f + 0.2f, 0f), Vector3.up, TipoDeVapor.Antorcha, false);
            return true;
        }

        static bool Tuberia(Transform raiz, Vector3 s)
        {
            bool aX = s.x >= s.z;
            float largo = aX ? s.x : s.z, grueso = aX ? s.z : s.x;
            float d = Mathf.Min(grueso, s.y * 0.5f);
            var giro = aX ? Quaternion.Euler(0f, 0f, 90f) : Quaternion.Euler(90f, 0f, 0f);
            for (int k = 0; k < 2; k++)
                Prim(PrimitiveType.Cylinder, "Cano", raiz, new Vector3(0f, s.y * 0.5f - d * 0.5f - k * d * 1.05f, 0f), new Vector3(d, largo, d), k == 0 ? MatMetal() : MatOscuro(), giro);
            int apoyos = Mathf.Max(2, Mathf.RoundToInt(largo / 3f) + 1);
            for (int i = 0; i < apoyos; i++)
            {
                float u = Mathf.Lerp(-largo * 0.5f + 0.15f, largo * 0.5f - 0.15f, (float)i / (apoyos - 1));
                Prim(PrimitiveType.Cube, "Apoyo", raiz, aX ? new Vector3(u, 0f, 0f) : new Vector3(0f, 0f, u), aX ? new Vector3(0.2f, s.y, grueso) : new Vector3(grueso, s.y, 0.2f), MatOscuro());
            }
            Vapor(raiz, new Vector3(0f, s.y * 0.5f, 0f), Vector3.up, TipoDeVapor.Tuberia, estilo.Bioma == BiomaDeCampo.Industrial);
            return true;
        }

        static bool Antena(Transform raiz, Vector3 s)
        {
            float b = Mathf.Min(s.x, s.z) * 0.45f, h = s.y;
            for (int i = 0; i < 4; i++)
            {
                var pie = new Vector3((i < 2 ? -1f : 1f) * b, -h * 0.5f, (i % 2 == 0 ? -1f : 1f) * b);
                var punta = new Vector3(pie.x * 0.2f, h * 0.5f, pie.z * 0.2f);
                Barra(raiz, pie, punta, 0.14f);
            }
            for (int k = 1; k < 5; k++)
            {
                float t = k / 5f, r = Mathf.Lerp(b, b * 0.2f, t), y = -h * 0.5f + h * t;
                Barra(raiz, new Vector3(-r, y, -r), new Vector3(r, y, -r), 0.07f);
                Barra(raiz, new Vector3(r, y, -r), new Vector3(r, y, r), 0.07f);
                Barra(raiz, new Vector3(r, y, r), new Vector3(-r, y, r), 0.07f);
                Barra(raiz, new Vector3(-r, y, r), new Vector3(-r, y, -r), 0.07f);
            }
            Prim(PrimitiveType.Sphere, "Baliza", raiz, Vector3.up * (h * 0.5f + 0.2f), Vector3.one * 0.4f, MatBaliza());
            return true;
        }

        static void Barra(Transform padre, Vector3 a, Vector3 b, float grosor)
        {
            var d = b - a;
            Prim(PrimitiveType.Cube, "Barra", padre, (a + b) * 0.5f, new Vector3(grosor, grosor, d.magnitude), MatOscuro(), Quaternion.LookRotation(d.normalized));
        }

        static void Vapor(Transform padre, Vector3 local, Vector3 direccion, TipoDeVapor tipo, bool gas)
        {
            var g = new GameObject("PuntoDeVapor_" + tipo);
            g.transform.SetParent(padre, false);
            g.transform.localPosition = local;
            g.transform.rotation = Quaternion.LookRotation(direccion);
            var p = g.AddComponent<PuntoDeVapor>();
            p.tipo = tipo;
            p.gas = gas;
        }

        // ---------------------------------------------------------------- parches, borde y suelo
        // Parches de zona del blockout: fuera el cuadrado de color, queda un marco fino con el lenguaje de luz (D2).
        static void Parche(MeshRenderer mr, string clave, Transform raiz)
        {
            Color? c = clave == "ZonaAliada" || clave == "Curacion" ? PaletaDeCampo.Aliado
                     : clave == "ZonaEnemiga" ? PaletaDeCampo.Enemigo
                     : clave == "Objetivo" ? PaletaDeCampo.Objetivo
                     : (Color?)null;
            if (c == null) { mr.sharedMaterial = MaterialPara(mr.name, clave); return; }
            var mat = Mat("Marco_" + (clave == "Curacion" ? "ZonaAliada" : clave), c.Value * 0.45f, 0.05f, c.Value * 0.8f);
            mr.enabled = false;
            var b = mr.bounds;
            Marco(raiz, mr.name, new Vector3(b.center.x, b.max.y, b.center.z), b.size.x, b.size.z, mat);
        }

        // Cuatro esquinas (no un cuadrado entero): se lee como zona sin ensuciar el suelo.
        static void Marco(Transform raiz, string nombre, Vector3 centro, float ancho, float fondo, Material mat)
        {
            var g = new GameObject("Marco_" + nombre).transform;
            g.SetParent(raiz, false);
            g.position = centro;
            float lx = Mathf.Min(2f, ancho * 0.3f), lz = Mathf.Min(2f, fondo * 0.3f);
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                {
                    Prim(PrimitiveType.Cube, "Lado", g, new Vector3(sx * (ancho - lx) * 0.5f, 0f, sz * fondo * 0.5f), new Vector3(lx, 0.02f, 0.16f), mat);
                    Prim(PrimitiveType.Cube, "Lado", g, new Vector3(sx * ancho * 0.5f, 0f, sz * (fondo - lz) * 0.5f), new Vector3(0.16f, 0.02f, lz), mat);
                }
        }

        // Suelo por fuera del mapa: el nivel no termina en el vacio.
        static void Delantal(Transform raiz, Bounds area)
        {
            const float M = 60f;
            var mat = MaterialDeBioma("Delantal", estilo.Suelo * 0.7f);
            var g = new GameObject("Delantal").transform;
            g.SetParent(raiz, false);
            float y = area.max.y - 0.06f - 0.02f;
            Prim(PrimitiveType.Cube, "Norte", g, new Vector3(area.center.x, y, area.max.z + M * 0.5f), new Vector3(area.size.x + M * 2f, 0.04f, M), mat);
            Prim(PrimitiveType.Cube, "Sur", g, new Vector3(area.center.x, y, area.min.z - M * 0.5f), new Vector3(area.size.x + M * 2f, 0.04f, M), mat);
            Prim(PrimitiveType.Cube, "Este", g, new Vector3(area.max.x + M * 0.5f, y, area.center.z), new Vector3(M, 0.04f, area.size.z), mat);
            Prim(PrimitiveType.Cube, "Oeste", g, new Vector3(area.min.x - M * 0.5f, y, area.center.z), new Vector3(M, 0.04f, area.size.z), mat);
        }

        // Una fila irregular de arboles, alambrado o restos (segun bioma) justo por fuera del area jugable.
        static int Borde(Transform raiz, Bounds area)
        {
            var g = new GameObject("Borde").transform;
            g.SetParent(raiz, false);
            var azar = new System.Random(VestidoDeContexto.SemillaDe(escenaActual) + 1);
            float ancho = area.size.x, fondo = area.size.z, perimetro = 2f * (ancho + fondo);
            float paso = estilo.Bioma == BiomaDeCampo.Bosque ? 3.6f : 4.5f;
            int n = 0;
            for (float d = 0f; d < perimetro; d += paso)
            {
                float u = d;
                Vector3 p; Vector3 afuera; float yaw;
                if (u < ancho) { p = new Vector3(area.min.x + u, 0f, area.min.z); afuera = Vector3.back; yaw = 0f; }
                else if ((u -= ancho) < fondo) { p = new Vector3(area.max.x, 0f, area.min.z + u); afuera = Vector3.right; yaw = 90f; }
                else if ((u -= fondo) < ancho) { p = new Vector3(area.max.x - u, 0f, area.max.z); afuera = Vector3.forward; yaw = 0f; }
                else { u -= ancho; p = new Vector3(area.min.x, 0f, area.max.z - u); afuera = Vector3.left; yaw = 90f; }
                string prefab = estilo.Borde[azar.Next(estilo.Borde.Length)];
                bool valla = prefab.StartsWith("P_Mod_Valla");
                var t = Pieza(g, prefab, out var b);
                if (t == null) continue;
                float escala = valla ? 1f : 0.85f + (float)azar.NextDouble() * 0.4f;
                t.localScale = Vector3.one * escala;
                t.position = p + afuera * (valla ? 0.6f : 2f + (float)azar.NextDouble() * 4f) - Vector3.up * (b.min.y * escala);
                t.rotation = Quaternion.Euler(0f, valla ? yaw : (float)azar.NextDouble() * 360f, 0f);
                n++;
            }
            return n;
        }

        static bool Libre(Vector3 p, float margen, List<Bounds> solidos, List<Transform> marcadores, float margenDeRuta)
        {
            foreach (var b in solidos)
                if (p.x > b.min.x - margen && p.x < b.max.x + margen && p.z > b.min.z - margen && p.z < b.max.z + margen) return false;
            foreach (var m in marcadores)
            {
                float r = m.name.StartsWith("M_Ruta") ? margenDeRuta : 2.5f;
                var d = m.position - p; d.y = 0f;
                if (d.sqrMagnitude < r * r) return false;
            }
            // El recorrido del vehiculo es la linea entre marcadores de ruta seguidos.
            Transform previo = null;
            foreach (var m in marcadores)
            {
                if (!m.name.StartsWith("M_Ruta")) continue;
                if (previo != null)
                {
                    Vector2 a = new Vector2(previo.position.x, previo.position.z), ab = new Vector2(m.position.x, m.position.z) - a, q = new Vector2(p.x, p.z);
                    float k = Mathf.Clamp01(Vector2.Dot(q - a, ab) / Mathf.Max(0.01f, ab.sqrMagnitude));
                    if ((q - a - ab * k).sqrMagnitude < margenDeRuta * margenDeRuta) return false;
                }
                previo = m;
            }
            return true;
        }

        // Recalibradas al quedar una sola luz por farol (antes 14 / 1,9 mas la del prefab): queda por debajo de SombrasDeLuces.TopeParejo.
        public const float AlcanceDeFarol = 16f, IntensidadDeFarol = 3f;
        public const int MaximoDePuntualesConSombra = 2;

        // Una luz cada 400 m2 como maximo: farol donde hay lugar; si la celda esta tapada, la luz va sobre la estructura.
        static int Luces(Transform raiz, Bounds area, List<Bounds> solidos, List<Transform> marcadores)
        {
            var g = new GameObject("Luces").transform;
            g.SetParent(raiz, false);
            float celda = Mathf.Sqrt(MetrosCuadradosPorLuz);
            int nx = Mathf.Max(1, Mathf.CeilToInt(area.size.x / celda)), nz = Mathf.Max(1, Mathf.CeilToInt(area.size.z / celda));
            float cx = area.size.x / nx, cz = area.size.z / nz;
            var azar = new System.Random(VestidoDeContexto.SemillaDe(escenaActual) + 2);
            int total = 0;
            for (int ix = 0; ix < nx; ix++)
                for (int iz = 0; iz < nz; iz++)
                {
                    var centro = new Vector3(area.min.x + (ix + 0.5f) * cx, area.max.y, area.min.z + (iz + 0.5f) * cz);
                    var p = centro;
                    bool libre = false;
                    for (int intento = 0; intento < 12 && !libre; intento++)
                    {
                        p = centro + new Vector3(((float)azar.NextDouble() - 0.5f) * cx * 0.8f, 0f, ((float)azar.NextDouble() - 0.5f) * cz * 0.8f);
                        libre = Libre(p, 1.2f, solidos, marcadores, 4f);
                    }
                    var farol = new GameObject("Luz_" + ix + "_" + iz).transform;
                    farol.SetParent(g, false);
                    float alto = 4.2f;
                    if (libre)
                    {
                        var poste = Pieza(farol, "P_Env_Farol", out var b);
                        if (poste != null) { farol.position = p; poste.localPosition = new Vector3(0f, -b.min.y, 0f); }
                        else libre = false;
                    }
                    if (!libre)
                    {
                        p = centro;
                        foreach (var s in solidos)
                            if (p.x >= s.min.x && p.x <= s.max.x && p.z >= s.min.z && p.z <= s.max.z) alto = Mathf.Max(alto, s.max.y + 1.5f);
                    }
                    farol.position = p;
                    var luz = new GameObject("Luz").AddComponent<Light>();
                    luz.transform.SetParent(farol, false);
                    luz.transform.localPosition = new Vector3(0f, alto, 0f);
                    luz.type = LightType.Point;
                    luz.color = estilo.Luz;
                    luz.range = AlcanceDeFarol;
                    luz.intensity = IntensidadDeFarol;
                    luz.shadows = LightShadows.None;
                    // En la industria, algunas lamparas fallan (CB-31).
                    if (estilo.Bioma == BiomaDeCampo.Industrial && total % 6 == 3)
                    {
                        var v = luz.gameObject.AddComponent<PuntoDeVapor>();
                        v.tipo = TipoDeVapor.Lampara;
                    }
                    total++;
                }
            return total;
        }

        // Detalle chato y escaso dentro del mapa (nada que parezca cobertura).
        static void Detalle(Transform raiz, Bounds area, List<Bounds> solidos, List<Transform> marcadores)
        {
            var g = new GameObject("Detalle").transform;
            g.SetParent(raiz, false);
            var azar = new System.Random(VestidoDeContexto.SemillaDe(escenaActual) + 3);
            string[] tipos = estilo.Bioma == BiomaDeCampo.Bosque ? new[] { "P_Env_Arbusto_Chico", "P_Env_Arbusto_Chico", "P_Env_Crater" }
                           : new[] { "P_Env_Crater", "P_Mod_Escombros" };
            int cuantos = Mathf.RoundToInt(area.size.x * area.size.z / 700f);
            for (int i = 0; i < cuantos; i++)
            {
                var p = new Vector3(Mathf.Lerp(area.min.x + 2f, area.max.x - 2f, (float)azar.NextDouble()), area.max.y, Mathf.Lerp(area.min.z + 2f, area.max.z - 2f, (float)azar.NextDouble()));
                if (!Libre(p, 1.5f, solidos, marcadores, 4f)) continue;
                var t = Pieza(g, tipos[azar.Next(tipos.Length)], out var b);
                if (t == null) continue;
                float k = Mathf.Min(0.8f, 0.5f / Mathf.Max(0.1f, b.size.y));   // nunca mas alto que la rodilla
                t.localScale = Vector3.one * k;
                t.position = p - Vector3.up * (b.min.y * k);
                t.rotation = Quaternion.Euler(0f, (float)azar.NextDouble() * 360f, 0f);
            }
        }

        static void Marcas(Transform raiz, List<Transform> marcadores)
        {
            foreach (var m in marcadores)
            {
                if (m.name.StartsWith("M_Fuga"))
                {
                    var g = new GameObject("Fuga_" + m.name).transform;
                    g.SetParent(raiz, false);
                    g.position = m.position + Vector3.up * 0.35f;
                    Prim(PrimitiveType.Cylinder, "Cano", g, new Vector3(0f, -0.2f, 0f), new Vector3(0.35f, 0.3f, 0.35f), MatOscuro());
                    Vapor(g, Vector3.zero, (Vector3.up + m.forward).normalized, TipoDeVapor.Fuga, true);
                }
                else if (m.name == "M_Extraccion")
                    Marco(raiz, m.name, m.position + Vector3.up * 0.08f, 8f, 8f, Mat("Marco_ZonaAliada", PaletaDeCampo.Aliado * 0.45f, 0.05f, PaletaDeCampo.Aliado * 0.8f));
            }
        }

        // La camara del minimapa solo ve su capa: huellas planas de las estructuras para que se lea el mapa.
        static void Minimapa(Transform raiz, List<Bounds> estructuras, List<Transform> marcadores)
        {
            int capa = LayerMask.NameToLayer("Minimap");
            if (capa < 0) capa = 8;
            var g = new GameObject("MapaDeEstructuras").transform;
            g.SetParent(raiz, false);
            var muro = Mat("Mapa_Estructura", new Color(0.3f, 0.32f, 0.35f), sinLuz: true);
            var salida = Mat("Mapa_Extraccion", PaletaDeCampo.Aliado * 0.6f, sinLuz: true);
            foreach (var b in estructuras) Huella(g, capa, new Vector3(b.center.x, 1f, b.center.z), b.size.x, b.size.z, muro);
            foreach (var m in marcadores)
                if (m.name == "M_Extraccion") Huella(g, capa, new Vector3(m.position.x, 0.5f, m.position.z), 6f, 6f, salida);
        }

        static void Huella(Transform padre, int capa, Vector3 centro, float ancho, float fondo, Material mat)
        {
            var q = Prim(PrimitiveType.Quad, "Huella", padre, centro, new Vector3(ancho, fondo, 1f), mat, Quaternion.Euler(90f, 0f, 0f));
            q.layer = capa;
            var r = q.GetComponent<MeshRenderer>();
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
        }

        // ---------------------------------------------------------------- COH-NIV-V
        static float AreaDeNavMesh()
        {
            var t = NavMesh.CalculateTriangulation();
            float area = 0f;
            for (int i = 0; i + 2 < t.indices.Length; i += 3)
            {
                Vector3 a = t.vertices[t.indices[i]], b = t.vertices[t.indices[i + 1]], c = t.vertices[t.indices[i + 2]];
                area += Vector3.Cross(b - a, c - a).magnitude * 0.5f;
            }
            return area;
        }

        // Abre la escena guardada y verifica: sin color plano a la vista, luces suficientes y el NavMesh intacto.
        public static List<string> Comprobar(string escena)
        {
            var fallas = new List<string>();
            var s = EditorSceneManager.OpenScene(KitDePlano.Dir + escena + ".unity", OpenSceneMode.Single);

            int planos = 0, colliders = 0;
            foreach (var r in Renderers(s))
            {
                if (!r.enabled || !r.gameObject.activeInHierarchy) continue;
                foreach (var m in r.sharedMaterials)
                    if (m != null && m.name.StartsWith(PrefijoBlockout)) { planos++; break; }
            }
            if (planos > 0) fallas.Add($"{planos} renderers con material de blockout a la vista");

            foreach (var t in Todos<Transform>(s))
                if (t.name == NombreArte || t.name == NombreArteFijo || (t.parent == null && t.name == NombreRaiz))
                    colliders += t.GetComponentsInChildren<Collider>(true).Length;
            if (colliders > 0) fallas.Add($"{colliders} colliders en el arte");

            var suelo = BuscarSuelo(s);
            if (suelo == null) { fallas.Add("sin Ground"); return fallas; }
            var area = suelo.bounds;
            int luces = 0;
            foreach (var l in Todos<Light>(s))
            {
                if (l.type == LightType.Directional || !l.enabled) continue;
                var p = l.transform.position;
                if (p.x >= area.min.x && p.x <= area.max.x && p.z >= area.min.z && p.z <= area.max.z) luces++;
            }
            int minimo = Mathf.CeilToInt(area.size.x * area.size.z / MetrosCuadradosPorLuz);
            if (luces < minimo) fallas.Add($"{luces} luces, se piden {minimo}");
            int conSombra = 0;
            foreach (var l in Todos<Light>(s)) if (l.type == LightType.Point && l.enabled && l.shadows != LightShadows.None) conSombra++;
            if (conSombra > MaximoDePuntualesConSombra) fallas.Add($"{conSombra} puntuales con sombra (maximo {MaximoDePuntualesConSombra}; las cercanas las activa SombrasDeLuces)");

            float antes = AreaDeNavMesh();
            var superficie = suelo.GetComponent<NavMeshSurface>();
            if (superficie == null || antes <= 0f) fallas.Add("sin NavMesh para comparar");
            else
            {
                superficie.BuildNavMesh();   // en memoria: no se guarda
                float despues = AreaDeNavMesh();
                if (Mathf.Abs(despues - antes) > antes * 0.02f) fallas.Add($"el NavMesh cambia: {antes:F0} -> {despues:F0} m2");
            }
            return fallas;
        }
    }
}
