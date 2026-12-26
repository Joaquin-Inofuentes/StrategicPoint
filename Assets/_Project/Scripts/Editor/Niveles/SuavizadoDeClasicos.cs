using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace SP.EditorTools
{
    // Niveles menos cuadrados (Tutorial, N1, N2, N4) sin tocar colisionadores, NavMesh ni logica:
    //  - cada cubo visible cambia su malla por un bloque achaflanado de borde irregular con las MISMAS medidas exteriores;
    //  - alrededor de la zona jugable va un anillo de lomas (solo dibujo) que corta el vacio y las rectas del horizonte.
    // Idempotente: lo ya suavizado no usa la malla Cube, y las lomas se rehacen.
    public static class SuavizadoDeClasicos
    {
        const string Dir = "Assets/_Project/Art/Suavizado", Lomas = "SP_Lomas";

        static readonly string[] Escenas =
        {
            "SC_Tutorial", "SC_Gameplay", "SC_Operacion", "Operacion/SC_Operacion_Cuarteles", "Operacion/SC_Operacion_Ruta",
            "Operacion/SC_Operacion_Ciudad", "SC_Nivel4", "SC_DominioBruma",
        };

        // Las escenas aditivas comparten horizonte con SC_Operacion: ahi no van lomas.
        static readonly string[] ConLomas = { "SC_Tutorial", "SC_Gameplay", "SC_Operacion" };

        public static void Correr()
        {
            KitDeTerreno.Carpeta(Dir);
            foreach (var nombre in Escenas)
            {
                var ruta = "Assets/_Project/Scenes/" + nombre + ".unity";
                if (!System.IO.File.Exists(ruta)) { Debug.LogWarning("[suavizado] no esta " + ruta); continue; }
                var escena = EditorSceneManager.OpenScene(ruta, OpenSceneMode.Single);
                var corto = System.IO.Path.GetFileNameWithoutExtension(ruta);
                int cubos = 0;
                bool lomas = false;
                if (corto == "SC_DominioBruma")
                {
                    // El nombre promete niebla: empieza a 90 m, no a 180.
                    RenderSettings.fogStartDistance = 90f;
                    RenderSettings.fogEndDistance = 520f;
                }
                else
                {
                    cubos = Redondear(escena, corto);
                    if (ConLomas.Contains(corto)) lomas = Anillo(escena, corto);
                }
                EditorSceneManager.MarkSceneDirty(escena);
                EditorSceneManager.SaveScene(escena);
                Debug.Log($"[suavizado] {corto}: {cubos} cubos, lomas={lomas}");
            }
            AssetDatabase.SaveAssets();
        }

        static bool SeRedondea(MeshRenderer r, MeshFilter f, Vector3 t)
        {
            if (!r.enabled || f.sharedMesh == null || f.sharedMesh.name != "Cube") return false;
            var m = r.sharedMaterial;
            if (m == null || m.renderQueue >= 2500 || r.gameObject.layer == LayerMask.NameToLayer("Minimap")) return false;
            if (Mathf.Min(t.x, t.y, t.z) < 0.2f || Mathf.Max(t.x, t.y, t.z) < 0.9f) return false;
            if (EsLosa(t)) return false;
            return r.GetComponentInParent<SP.Actors.Soldier>() == null && r.GetComponentInParent<SP.Vehicles.Vehicle>() == null
                && r.GetComponentInParent<Rigidbody>() == null && r.GetComponent<TextMesh>() == null;
        }

        // Pisos, calzadas, plataformas y techos: el borde irregular les hunde la cara de arriba y asoma la capa oscura de abajo.
        // Los limites incluyen 0,5 m justos (la medida mas comun de los pisos de la Operacion; 0,75 cubre el redondeo de COH-VIS-07).
        public static bool EsLosa(Vector3 t)
        {
            float corto = Mathf.Min(t.x, t.z);
            return t.x * t.z > 9f && (t.y <= 0.75f || (t.y < 1f && corto > 2f) || corto > 5f * t.y);
        }

        static int Redondear(Scene escena, string nombre)
        {
            var ruta = $"{Dir}/{nombre}_bloques.asset";
            var mallas = new Dictionary<string, Mesh>();
            foreach (var viejo in AssetDatabase.LoadAllAssetsAtPath(ruta).OfType<Mesh>()) mallas[viejo.name] = viejo;
            var rehechas = new HashSet<Mesh>();
            bool hayAsset = mallas.Count > 0;
            int n = 0;
            foreach (var raiz in escena.GetRootGameObjects())
                foreach (var r in raiz.GetComponentsInChildren<MeshRenderer>(true))
                {
                    if (!r.TryGetComponent<MeshFilter>(out var f)) continue;
                    var e = r.transform.lossyScale;
                    var t = new Vector3(Mathf.Abs(e.x), Mathf.Abs(e.y), Mathf.Abs(e.z));
                    // Lo ya suavizado se rehace en su lugar (asi un cambio de forma llega sin tocar la escena).
                    var actual = f.sharedMesh;
                    if (actual != null && AssetDatabase.GetAssetPath(actual) == ruta)
                    {
                        if (EsLosa(t)) { f.sharedMesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx"); continue; }
                        if (rehechas.Add(actual))
                        {
                            var nueva = Bloque(t, Variante(r.transform));
                            nueva.name = actual.name;
                            EditorUtility.CopySerialized(nueva, actual);
                            EditorUtility.SetDirty(actual);
                            Object.DestroyImmediate(nueva);
                        }
                        continue;
                    }
                    if (!SeRedondea(r, f, t)) continue;
                    var q = new Vector3Int(Mathf.RoundToInt(t.x * 5f), Mathf.RoundToInt(t.y * 5f), Mathf.RoundToInt(t.z * 5f));
                    int variante = Variante(r.transform);
                    var clave = $"b_{q.x}_{q.y}_{q.z}_{variante}";
                    if (!mallas.TryGetValue(clave, out var malla))
                    {
                        malla = Bloque(t, variante);
                        malla.name = clave;
                        // El objeto principal toma el nombre del archivo: va uno vacio y las mallas cuelgan de el.
                        if (!hayAsset) { AssetDatabase.CreateAsset(new Mesh(), ruta); hayAsset = true; }
                        AssetDatabase.AddObjectToAsset(malla, ruta);
                        mallas[clave] = malla;
                    }
                    f.sharedMesh = malla;
                    n++;
                }
            // Las mallas que ya no usa nadie no quedan guardadas.
            var usadas = new HashSet<Mesh>(escena.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<MeshFilter>(true)).Select(f => f.sharedMesh));
            foreach (var sobra in mallas.Values.Where(m => m != null && !usadas.Contains(m)).ToList())
            {
                AssetDatabase.RemoveObjectFromAsset(sobra);
                Object.DestroyImmediate(sobra, true);
            }
            return n;
        }

        static int Variante(Transform t) => Mathf.Abs(Mathf.RoundToInt(t.position.x * 3f + t.position.z * 7f)) % 4;

        // Prisma achaflanado a lo largo del eje horizontal mayor, en espacio unitario (-0,5..0,5). Las irregularidades van SIEMPRE
        // hacia adentro y las dos puntas quedan enteras: las medidas exteriores (bounds) no cambian.
        static Mesh Bloque(Vector3 t, int variante)
        {
            bool enX = t.x >= t.z;
            float largo = enX ? t.x : t.z, ancho = enX ? t.z : t.x, alto = t.y;
            float chaflan = Mathf.Min(0.22f, Mathf.Min(ancho, alto) * 0.22f);
            bool muro = largo > 5f;
            int tramos = muro ? Mathf.Clamp(Mathf.RoundToInt(largo / 1.3f), 4, 90) : 3;
            var azar = new System.Random(1009 * variante + Mathf.RoundToInt(largo * 10f));
            float Al(float metros) => (float)azar.NextDouble() * metros;

            var anillos = new List<Vector3[]>();
            for (int i = 0; i <= tramos; i++)
            {
                float z = -0.5f + i / (float)tramos;
                if (i == 1) z = -0.5f + chaflan / largo;
                if (i == tramos - 1) z = 0.5f - chaflan / largo;
                bool punta = i == 0 || i == tramos;
                float arriba = punta || i == 1 ? 0f : Al(Mathf.Min(muro ? 0.3f : 0.1f, alto * 0.12f)) / alto;
                float izq = punta || i == 1 ? 0f : Al(Mathf.Min(0.12f, ancho * 0.12f)) / ancho;
                float der = punta || i == 1 ? 0f : Al(Mathf.Min(0.12f, ancho * 0.12f)) / ancho;
                float cu = chaflan / ancho, cv = chaflan / alto;
                float a = -0.5f + izq, b = 0.5f - der, abajo = -0.5f, tope = 0.5f - arriba;
                var p = new[]
                {
                    new Vector2(a + cu, abajo), new Vector2(b - cu, abajo), new Vector2(b, abajo + cv), new Vector2(b, tope - cv),
                    new Vector2(b - cu, tope), new Vector2(a + cu, tope), new Vector2(a, tope - cv), new Vector2(a, abajo + cv),
                };
                if (punta)
                    for (int k = 0; k < 8; k++) p[k] = new Vector2(p[k].x * (1f - cu), (p[k].y + 0.5f) * (1f - cv * 0.5f) - 0.5f);
                anillos.Add(p.Select(v => enX ? new Vector3(z, v.y, -v.x) : new Vector3(v.x, v.y, z)).ToArray());
            }

            var verts = new List<Vector3>();
            var eje = enX ? Vector3.right : Vector3.forward;
            void Tri(Vector3 a, Vector3 b, Vector3 c, Vector3 afuera)
            {
                if (Vector3.Dot(Vector3.Cross(b - a, c - a), afuera) < 0f) (b, c) = (c, b);
                verts.Add(a); verts.Add(b); verts.Add(c);
            }
            // Caras del costado: hacia afuera del EJE del prisma (no del centro: en un muro largo eso las daba vuelta).
            Vector3 Radial(Vector3 a, Vector3 b, Vector3 c)
            {
                var m = (a + b + c) / 3f;
                return m - eje * Vector3.Dot(m, eje);
            }
            for (int i = 0; i < tramos; i++)
                for (int k = 0; k < 8; k++)
                {
                    int s = (k + 1) % 8;
                    Vector3 a = anillos[i][k], b = anillos[i][s], c = anillos[i + 1][s], d = anillos[i + 1][k];
                    Tri(a, b, c, Radial(a, b, c));
                    Tri(a, c, d, Radial(a, c, d));
                }
            foreach (var tapa in new[] { anillos[0], anillos[tramos] })
                for (int k = 1; k < 7; k++) Tri(tapa[0], tapa[k], tapa[k + 1], eje * Vector3.Dot(tapa[0], eje));

            var uvs = new Vector2[verts.Count];
            for (int i = 0; i < verts.Count; i += 3)
            {
                var normal = Vector3.Cross(verts[i + 1] - verts[i], verts[i + 2] - verts[i]);
                var an = new Vector3(Mathf.Abs(normal.x), Mathf.Abs(normal.y), Mathf.Abs(normal.z));
                for (int k = i; k < i + 3; k++)
                {
                    var v = verts[k];
                    uvs[k] = (an.y >= an.x && an.y >= an.z ? new Vector2(v.x, v.z) : an.x >= an.z ? new Vector2(v.z, v.y) : new Vector2(v.x, v.y))
                             + new Vector2(0.5f, 0.5f);
                }
            }
            var malla = new Mesh { vertices = verts.ToArray(), uv = uvs, triangles = Enumerable.Range(0, verts.Count).ToArray() };
            malla.RecalculateNormals();
            malla.RecalculateBounds();
            return malla;
        }

        static bool Anillo(Scene escena, string nombre)
        {
            foreach (var vieja in escena.GetRootGameObjects().Where(g => g.name == Lomas)) Object.DestroyImmediate(vieja);
            var nav = NavMesh.CalculateTriangulation().vertices;
            if (nav.Length == 0) { Debug.LogWarning("[suavizado] " + nombre + " sin NavMesh: sin lomas"); return false; }
            var zona = new Bounds(nav[0], Vector3.zero);
            foreach (var v in nav) zona.Encapsulate(v);
            const float Margen = 6f, Ancho = 46f, Paso = 3f;
            float x0 = zona.min.x - Margen - Ancho, z0 = zona.min.z - Margen - Ancho;
            int nx = Mathf.CeilToInt((zona.size.x + 2f * (Margen + Ancho)) / Paso), nz = Mathf.CeilToInt((zona.size.z + 2f * (Margen + Ancho)) / Paso);
            float piso = zona.min.y;

            var v3 = new Vector3[(nx + 1) * (nz + 1)];
            var fuera = new float[v3.Length];
            for (int j = 0; j <= nz; j++)
                for (int i = 0; i <= nx; i++)
                {
                    float x = x0 + i * Paso, z = z0 + j * Paso;
                    // Distancia a la zona jugable (rectangulo redondeado): de ahi salen las esquinas curvas.
                    float dx = Mathf.Max(zona.min.x - x, 0f, x - zona.max.x), dz = Mathf.Max(zona.min.z - z, 0f, z - zona.max.z);
                    float d = Mathf.Sqrt(dx * dx + dz * dz) - Margen - 5f * (Mathf.PerlinNoise(x * 0.06f, z * 0.06f) - 0.5f);
                    float subida = KitDeTerreno.Suave(d / 22f) * KitDeTerreno.Suave((Ancho - d) / 14f);
                    float alto = 2f + 6f * Mathf.PerlinNoise(x * 0.045f + 11f, z * 0.045f + 5f) + 1.5f * Mathf.PerlinNoise(x * 0.14f, z * 0.14f);
                    v3[j * (nx + 1) + i] = new Vector3(x, piso - 0.6f + subida * alto, z);
                    fuera[j * (nx + 1) + i] = d;
                }
            var tris = new List<int>();
            for (int j = 0; j < nz; j++)
                for (int i = 0; i < nx; i++)
                {
                    int a = j * (nx + 1) + i, b = a + 1, c = a + nx + 1, d = c + 1;
                    if (Mathf.Max(Mathf.Max(fuera[a], fuera[b]), Mathf.Max(fuera[c], fuera[d])) <= 0f) continue;   // adentro no hay nada
                    tris.Add(a); tris.Add(c); tris.Add(b); tris.Add(b); tris.Add(c); tris.Add(d);
                }
            var ruta = $"{Dir}/{nombre}_lomas.asset";
            AssetDatabase.DeleteAsset(ruta);
            var malla = new Mesh { name = Lomas, indexFormat = IndexFormat.UInt32, vertices = v3, triangles = tris.ToArray() };
            malla.RecalculateNormals();
            malla.RecalculateBounds();
            AssetDatabase.CreateAsset(malla, ruta);

            var rutaMat = Dir + "/M_Lomas.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(rutaMat);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = new Color(0.17f, 0.21f, 0.16f) };
                material.SetColor("_BaseColor", new Color(0.17f, 0.21f, 0.16f));
                material.SetFloat("_Smoothness", 0.05f);
                AssetDatabase.CreateAsset(material, rutaMat);
            }
            var go = new GameObject(Lomas, typeof(MeshFilter), typeof(MeshRenderer));
            SceneManager.MoveGameObjectToScene(go, escena);
            go.GetComponent<MeshFilter>().sharedMesh = malla;
            var mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = material;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            return true;
        }
    }
}
