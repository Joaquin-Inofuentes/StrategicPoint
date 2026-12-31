using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using SP.Actors;
using SP.Combat;
using SP.Tropa;
using SP.Vida.Fauna;
using SP.Zombis;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SP.EditorTools
{
    // Fotos para las laminas (animales, tanques y soldados del modo zombi), cada una al lado de una figura de 1,80 m a la MISMA escala.
    //   XVFB=1 unity_cola.sh lam -executeMethod SP.EditorTools.LaminaDeModelos.Fotos -lamina animales,tanques,soldados [-ids a,b] -salida Logs/lamina
    // Escribe un PNG por modelo y medidas.tsv (grupo, id, nombre, ancho, alto, largo en metros). Tools/Arte/armar_lamina.py las compone.
    public static class LaminaDeModelos
    {
        public const float Figura = 1.8f;
        const int Lado = 480;

        static string Arg(string n, string def = null) { var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : def; }

        static Camera cam;
        static RenderTexture rt;
        static Texture2D tex;
        static GameObject figura;
        static Bounds cajaFigura;
        static string salida;
        static readonly List<string> medidas = new List<string>();

        public static void Fotos()
        {
            salida = Arg("-salida", "Logs/lamina");
            Directory.CreateDirectory(salida);
            var que = Arg("-lamina", "animales,tanques,soldados").Split(',');
            var ids = Arg("-ids")?.Split(',');
            Estudio();
            medidas.Clear();
            if (que.Contains("animales")) Animales(ids);
            if (que.Contains("tanques")) Tanques(ids);
            if (que.Contains("soldados")) Soldados();
            if (que.Contains("gente")) Gente(ids ?? new[] { "campo-01" });
            RenderTexture.active = null; cam.targetTexture = null;
            File.WriteAllLines(salida + "/medidas-" + string.Join("-", que) + ".tsv", medidas);
            Debug.Log("[Lamina] " + medidas.Count + " fotos en " + salida);
        }

        static void Estudio()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var sol = new GameObject("Sol").AddComponent<Light>(); sol.type = LightType.Directional; sol.intensity = 1.25f; sol.transform.rotation = Quaternion.Euler(45f, -40f, 0f);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.55f, 0.56f, 0.6f);
            cam = new GameObject("Cam").AddComponent<Camera>(); cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.66f, 0.74f, 0.82f);
            cam.orthographic = true; cam.nearClipPlane = 0.01f; cam.farClipPlane = 200f;
            rt = new RenderTexture(Lado, Lado, 24) { antiAliasing = 4 }; tex = new Texture2D(Lado, Lado, TextureFormat.RGB24, false);
            figura = Maniqui();
        }

        // Figura de referencia: una silueta gris de 1,80 m exactos.
        static GameObject Maniqui()
        {
            var raiz = new GameObject("Figura");
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit")); mat.color = new Color(0.28f, 0.3f, 0.34f);
            void P(PrimitiveType t, Vector3 pos, Vector3 escala)
            {
                var g = GameObject.CreatePrimitive(t); g.transform.SetParent(raiz.transform, false);
                g.transform.localPosition = pos; g.transform.localScale = escala;
                g.GetComponent<Renderer>().sharedMaterial = mat;
                UnityEngine.Object.DestroyImmediate(g.GetComponent<Collider>());
            }
            P(PrimitiveType.Sphere, new Vector3(0f, 1.675f, 0f), new Vector3(0.22f, 0.25f, 0.23f));
            P(PrimitiveType.Capsule, new Vector3(0f, 1.21f, 0f), new Vector3(0.4f, 0.36f, 0.24f));
            for (int i = -1; i <= 1; i += 2)
            {
                P(PrimitiveType.Capsule, new Vector3(i * 0.11f, 0.45f, 0f), new Vector3(0.16f, 0.45f, 0.17f));
                P(PrimitiveType.Capsule, new Vector3(i * 0.27f, 1.17f, 0f), new Vector3(0.1f, 0.34f, 0.1f));
            }
            cajaFigura = Caja(raiz);
            return raiz;
        }

        public static Bounds Caja(GameObject go)
        {
            Bounds b = default; bool hay = false;
            foreach (var r in go.GetComponentsInChildren<Renderer>())
            {
                if (!r.enabled || r is ParticleSystemRenderer || r is LineRenderer || r is TrailRenderer) continue;
                Bounds x = r.bounds;
                if (r is SkinnedMeshRenderer s && s.sharedMesh != null)
                {
                    var m = new Mesh(); s.BakeMesh(m, true);
                    var v = m.vertices; UnityEngine.Object.DestroyImmediate(m);
                    if (v.Length == 0) continue;
                    x = new Bounds(s.transform.TransformPoint(v[0]), Vector3.zero);
                    foreach (var p in v) x.Encapsulate(s.transform.TransformPoint(p));
                }
                if (!hay) { b = x; hay = true; } else b.Encapsulate(x);
            }
            return b;
        }

        // Foto del modelo (ya en el origen, mirando a +z) con la figura parada a su costado, sin perspectiva.
        static void Foto(string grupo, string id, string nombre, GameObject go, Vector3 dir)
        {
            var b = Caja(go);
            dir.Normalize();
            var derecha = Vector3.Cross(-dir, Vector3.up).normalized;
            // La figura va a la izquierda de la foto, apoyada en el piso.
            float medio = Mathf.Abs(derecha.x) * b.extents.x + Mathf.Abs(derecha.z) * b.extents.z;
            var centro = new Vector3(b.center.x, 0f, b.center.z) - derecha * (medio + 0.5f);
            figura.transform.position = centro;
            figura.transform.rotation = Quaternion.LookRotation(new Vector3(dir.x, 0f, dir.z));
            var todo = b; todo.Encapsulate(Caja(figura));
            Disparar(todo, dir, salida + "/" + grupo + "_" + id + ".png");
            if (Mathf.Max(b.size.x, b.size.y, b.size.z) < 0.6f)   // chicos: ademas, de cerca
            {
                figura.SetActive(false);
                Disparar(b, dir, salida + "/" + grupo + "_" + id + "_zoom.png");
                figura.SetActive(true);
            }
            medidas.Add(string.Join("\t", grupo, id, nombre, F(b.size.x), F(b.size.y), F(b.size.z), F(b.min.y)));
        }

        static string F(float v) => v.ToString("0.00", CultureInfo.InvariantCulture);

        static bool calentado;
        static void Disparar(Bounds b, Vector3 dir, string ruta)
        {
            cam.transform.position = b.center + dir * 60f; cam.transform.LookAt(b.center);
            float x = 0.01f, y = 0.01f;
            for (int k = 0; k < 8; k++)
            {
                var p = cam.transform.InverseTransformPoint(b.center + Vector3.Scale(b.extents, new Vector3((k & 1) == 0 ? -1 : 1, (k & 2) == 0 ? -1 : 1, (k & 4) == 0 ? -1 : 1)));
                x = Mathf.Max(x, Mathf.Abs(p.x)); y = Mathf.Max(y, Mathf.Abs(p.y));
            }
            cam.orthographicSize = Mathf.Max(x, y) * 1.06f;
            cam.targetTexture = rt; cam.Render();
            if (!calentado) { cam.Render(); calentado = true; }   // el primer render compila el shader y salia negro
            RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, Lado, Lado), 0, 0); tex.Apply();
            File.WriteAllBytes(ruta, tex.EncodeToPNG());
        }

        static void Animales(string[] ids)
        {
            var vista = new VistaAnimales();
            foreach (var f in FabricaAnimales.Cargar().Todos)
            {
                if (ids != null && !ids.Contains(f.Id)) continue;
                var padre = new GameObject("x");
                try
                {
                    var c = (CuerpoAnimal)vista.Armar(f, padre.transform);
                    c.Posar(SP.Vida.Clips.Quieto, 0f, 0f);
                    Foto("animal", f.Id, f.Nombre, padre, new Vector3(1f, 0.25f, 0.45f));
                }
                catch (Exception e) { Debug.LogException(e); }
                UnityEngine.Object.DestroyImmediate(padre);
            }
        }

        public static readonly string[] FamiliasDeTanques = { "tanques_ligeros", "tanques_principales", "tanques_superpesados", "tanquetas_y_drones_tierra" };

        static void Tanques(string[] ids)
        {
            var lista = new List<(string id, string ruta, string nombre)>
            {
                ("juego-tanque", "Assets/_Project/Prefabs/ArteMundo/P_Veh_Tanque.prefab", "Tanque de arte"),
                ("juego-blindado", "Assets/_Project/Prefabs/P_Vehicle_Blindado.prefab", "Blindado del juego"),
            };
            foreach (var fam in FamiliasDeTanques)
                foreach (var linea in File.ReadAllLines("Assets/_Project/Resources/Mil/Prefabs/fichas/" + fam + ".txt"))
                {
                    var c = linea.Split('|');
                    if (c.Length < 5 || linea.StartsWith("@") || linea.StartsWith("#")) continue;
                    var nombre = c.SelectMany(x => x.Split(';')).FirstOrDefault(x => x.StartsWith("nombre="));
                    lista.Add((c[0], "Assets/_Project/Resources/Mil/Prefabs/p/" + c[0] + ".prefab", nombre != null ? nombre.Substring(7).Replace('_', ' ') : c[0]));
                }
            foreach (var (id, ruta, nombre) in lista)
            {
                if (ids != null && !ids.Contains(id)) continue;
                var p = AssetDatabase.LoadAssetAtPath<GameObject>(ruta);
                if (p == null) { Debug.LogError("[Lamina] falta " + ruta); continue; }
                var go = UnityEngine.Object.Instantiate(p, Vector3.zero, Quaternion.identity);
                var b = Caja(go);
                go.transform.position -= Vector3.up * b.min.y;
                Foto("tanque", id, nombre, go, new Vector3(1f, 0.45f, 0.7f));
                if (Arg("-vistas") != null)
                {
                    figura.SetActive(false); var cj = Caja(go);
                    Disparar(cj, new Vector3(1f, 0.001f, 0f).normalized, salida + "/v_" + id + "_lado.png");
                    Disparar(cj, new Vector3(0f, 0.15f, 1f).normalized, salida + "/v_" + id + "_frente.png");
                    Disparar(cj, new Vector3(-0.6f, 0.9f, -1f).normalized, salida + "/v_" + id + "_atras.png");
                    figura.SetActive(true);
                }
                UnityEngine.Object.DestroyImmediate(go);
            }
        }

        // Civiles con utileria propia (la ordeñadora y su vaca).
        static void Gente(string[] ids)
        {
            foreach (var id in ids)
            {
                var f = SP.Vida.Gente.CargaCiviles.Catalogo.Buscar(id);
                if (f == null) continue;
                var padre = new GameObject("x");
                var c = new SP.Vida.Gente.VistaCiviles().Armar(f, padre.transform);
                c.Posar(f.ClipPropio, 0.3f, 0f);
                Foto("gente", id, f.Nombre, padre, new Vector3(1f, 0.2f, 0.25f));
                UnityEngine.Object.DestroyImmediate(padre);
            }
        }

        // Para revisar geometria: cada renderer con su caja y triangulos. -executeMethod SP.EditorTools.LaminaDeModelos.Listar -ids <ruta de prefab>
        public static void Listar()
        {
            foreach (var ruta in Arg("-ids").Split(','))
            {
                var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(ruta));
                foreach (var r in go.GetComponentsInChildren<Renderer>(true))
                {
                    var b = r.bounds; var mf = r.GetComponent<MeshFilter>(); int tris = 0;
                    if (mf != null && mf.sharedMesh != null) for (int i = 0; i < mf.sharedMesh.subMeshCount; i++) tris += (int)mf.sharedMesh.GetIndexCount(i) / 3;
                    Debug.Log($"[Listar] {go.name} {Camino(r.transform)} on={r.enabled && r.gameObject.activeInHierarchy} tris={tris} min={b.min.ToString("F2")} max={b.max.ToString("F2")}");
                }
                foreach (var t in go.GetComponentsInChildren<Transform>(true))
                    if (t.name == "Muzzle" || t.name.EndsWith("Eye") || t.name.EndsWith("Point")) Debug.Log($"[Listar] {go.name} {Camino(t)} pos={t.position.ToString("F2")}");
                UnityEngine.Object.DestroyImmediate(go);
            }
        }
        static string Camino(Transform t) => t.parent == null ? t.name : Camino(t.parent) + "/" + t.name;

        static void Soldados()
        {
            var aliado = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/P_Soldier_Ally.prefab");
            for (int i = 0; i < 4; i++)
            {
                var s = FabricaDeSoldados.Crear(new PedidoDeSoldado
                {
                    Prefab = aliado, Nombre = "Soldado_" + (i + 1), Bando = TeamId.Player, Clase = SP.Zombis.SalNegraDirector.Clases[i],
                    Vida = 100, Punto = Vector3.zero, Rumbo = Quaternion.identity, RadioDeMalla = 0.01f,
                });
                var anim = s.GetComponentInChildren<Animator>();
                if (anim != null && anim.runtimeAnimatorController != null) { anim.Rebind(); anim.Update(0.2f); }
                // Sin barra de vida ni otros carteles: solo el cuerpo y su arma.
                var arma = s.transform.Find("WeaponVisual");
                foreach (var c in s.GetComponentsInChildren<Canvas>()) c.enabled = false;
                foreach (var r in s.GetComponentsInChildren<Renderer>())
                    if (!(r is SkinnedMeshRenderer) && (arma == null || !r.transform.IsChildOf(arma))) r.enabled = false;
                var b = Caja(s.gameObject);
                s.transform.position -= Vector3.up * b.min.y;
                Foto("soldado", "zombi-" + (i + 1), NivelZombi.Nombres[i] + " (" + s.Clase + ")", s.gameObject, new Vector3(0.35f, 0.15f, 1f));
                UnityEngine.Object.DestroyImmediate(s.gameObject);
            }
            SP.Core.ActorRegistry.Clear();
        }
    }
}
