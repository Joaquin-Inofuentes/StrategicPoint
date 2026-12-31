using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace SP.EditorTools
{
    // F4-G: el casco del tanque del pack traia cada oruga como una losa en punta y las ruedas como hexagonos pegados. Aca se conserva el casco
    // tal cual y se rehacen orugas (banda cerrada con volumen y tacos) y ruedas dentro de las mismas medidas, con las mismas celdas de color.
    // La usan el tanque de arte y el blindado del juego (que cuelga el mismo prefab). No toca colisiones ni puntos de disparo.
    //   unity_cola.sh malla -nographics -executeMethod SP.EditorTools.MallaDeTanque.Armar -quit
    public static class MallaDeTanque
    {
        const string PrefabCuerpo = "Assets/_Project/Prefabs/ArteMundo/P_Veh_Tanque_Cuerpo.prefab";
        const string Origen = "Assets/ARTS/SP_Arte/_FBX_Export/03_Vehiculos/SM_Veh_Tanque_Cuerpo.fbx";
        const string Salida = "Assets/_Project/Prefabs/ArteMundo/SM_Tanque_Cuerpo_Orugas.asset";
        const string PrefabBlindado = "Assets/_Project/Prefabs/P_Vehicle_Blindado.prefab";
        const string Ametralladora = "Assets/_Project/Prefabs/ArteMundo/SM_Blindado_Ametralladora.asset";

        static readonly Vector2 Goma = new Vector2(0.156f, 0.031f), Rueda = new Vector2(0.281f, 0.531f), Casco = new Vector2(0.406f, 0.281f), Oscuro = new Vector2(0.531f, 0.906f);

        sealed class Obra
        {
            public readonly List<Vector3> V = new List<Vector3>();
            public readonly List<Vector2> UV = new List<Vector2>();
            public readonly List<int> T = new List<int>();

            // Solido cerrado convexo o prisma: cada cara con sus propios vertices (facetado) y orientada hacia afuera del centro dado.
            public void Cara(Vector2 uv, Vector3 adentro, params Vector3[] p)
            {
                var n = Vector3.Cross(p[1] - p[0], p[2] - p[0]);
                var medio = p.Aggregate(Vector3.zero, (a, b) => a + b) / p.Length;
                if (Vector3.Dot(n, medio - adentro) < 0f) System.Array.Reverse(p);
                int i0 = V.Count;
                V.AddRange(p); foreach (var _ in p) UV.Add(uv);
                for (int i = 1; i + 1 < p.Length; i++) { T.Add(i0); T.Add(i0 + i); T.Add(i0 + i + 1); }
            }

            public void Caja(Vector2 uv, Vector3 c, Vector3 tam)
            {
                var h = tam * 0.5f;
                Vector3 P(int x, int y, int z) => c + new Vector3(x * h.x, y * h.y, z * h.z);
                for (int s = -1; s <= 1; s += 2)
                {
                    Cara(uv, c, P(s, -1, -1), P(s, 1, -1), P(s, 1, 1), P(s, -1, 1));
                    Cara(uv, c, P(-1, s, -1), P(1, s, -1), P(1, s, 1), P(-1, s, 1));
                    Cara(uv, c, P(-1, -1, s), P(1, -1, s), P(1, 1, s), P(-1, 1, s));
                }
            }

            // Cilindro (o cono) sobre un eje: de 'a' a 'b' con radios ra y rb.
            public void Cilindro(Vector2 uv, Vector3 a, Vector3 b, float ra, float rb, int lados)
            {
                var eje = (b - a).normalized;
                var u = Vector3.Cross(eje, Mathf.Abs(eje.y) > 0.9f ? Vector3.forward : Vector3.up).normalized; var w = Vector3.Cross(eje, u);
                Vector3 P(Vector3 o, float r, int i) { float g = i * Mathf.PI * 2f / lados; return o + (u * Mathf.Cos(g) + w * Mathf.Sin(g)) * r; }
                var centro = (a + b) * 0.5f;
                for (int i = 0; i < lados; i++) Cara(uv, centro, P(a, ra, i), P(a, ra, i + 1), P(b, rb, i + 1), P(b, rb, i));
                Cara(uv, centro, Enumerable.Range(0, lados).Select(i => P(a, ra, i)).ToArray());
                Cara(uv, centro, Enumerable.Range(0, lados).Select(i => P(b, rb, i)).ToArray());
            }

            public Mesh Malla(string nombre)
            {
                var m = new Mesh { name = nombre };
                m.SetVertices(V); m.SetUVs(0, UV); m.SetTriangles(T, 0); m.RecalculateNormals(); m.RecalculateTangents(); m.RecalculateBounds();
                return m;
            }
        }

        static void Guardar(Mesh m, string ruta)
        {
            var ya = AssetDatabase.LoadAssetAtPath<Mesh>(ruta);
            if (ya == null) AssetDatabase.CreateAsset(m, ruta);
            else { EditorUtility.CopySerialized(m, ya); EditorUtility.SetDirty(ya); }
            AssetDatabase.SaveAssets();
        }

        public static void Armar()
        {
            var obra = new Obra();
            ConservarCasco(obra);
            for (int lado = -1; lado <= 1; lado += 2) Lado(obra, lado);
            obra.Caja(Goma, new Vector3(0f, 0.5f, 0f), new Vector3(2.02f, 0.42f, 4.1f));   // panza entre las orugas: se veia hueco
            Guardar(obra.Malla("SM_Tanque_Cuerpo_Orugas"), Salida);

            var go = PrefabUtility.LoadPrefabContents(PrefabCuerpo);
            foreach (var mf in go.GetComponentsInChildren<MeshFilter>()) mf.sharedMesh = AssetDatabase.LoadAssetAtPath<Mesh>(Salida);
            PrefabUtility.SaveAsPrefabAsset(go, PrefabCuerpo);
            PrefabUtility.UnloadPrefabContents(go);
            EnElTanqueDeArte();
            Debug.Log("[Malla] cuerpo: " + obra.T.Count / 3 + " triangulos");
            Montaje(go: null);
        }

        // El tanque de arte entero trae su propia copia del casco (otro FBX): se le pone la misma malla, que esta en las mismas medidas.
        static void EnElTanqueDeArte()
        {
            const string ruta = "Assets/_Project/Prefabs/ArteMundo/P_Veh_Tanque.prefab";
            var go = PrefabUtility.LoadPrefabContents(ruta);
            var nueva = AssetDatabase.LoadAssetAtPath<Mesh>(Salida);
            foreach (var mf in go.GetComponentsInChildren<MeshFilter>())
            {
                if (!mf.name.Contains("Tanque_Cuerpo")) continue;
                Debug.Log($"[Malla] tanque de arte: caja vieja {mf.sharedMesh.bounds.center.ToString("F2")} {mf.sharedMesh.bounds.size.ToString("F2")}, nueva {nueva.bounds.center.ToString("F2")} {nueva.bounds.size.ToString("F2")}, giro {mf.transform.eulerAngles} escala {mf.transform.lossyScale} en {mf.transform.position.ToString("F2")}");
                mf.sharedMesh = nueva;
            }
            PrefabUtility.SaveAsPrefabAsset(go, ruta);
            PrefabUtility.UnloadPrefabContents(go);
        }

        // Del casco del pack queda todo menos lo que esta del lado de afuera (|x| > 1,2): la losa de cada oruga y sus ruedas.
        static void ConservarCasco(Obra obra)
        {
            var fuente = AssetDatabase.LoadAssetAtPath<GameObject>(Origen).GetComponentsInChildren<MeshFilter>().First(f => f.name.Contains("Cuerpo"));
            var m = fuente.sharedMesh;
            var a = fuente.transform.root.worldToLocalMatrix * fuente.transform.localToWorldMatrix;
            var v = m.vertices.Select(x => a.MultiplyPoint3x4(x)).ToArray(); var uv = m.uv; var t = m.triangles;
            var sitio = new Dictionary<Vector3Int, int>(); var padre = new List<int>();
            int Nodo(int i) { var k = Vector3Int.RoundToInt(v[i] * 1000f); if (!sitio.TryGetValue(k, out var n)) { sitio[k] = n = padre.Count; padre.Add(n); } return n; }
            int Raiz(int i) { while (padre[i] != i) i = padre[i] = padre[padre[i]]; return i; }
            for (int i = 0; i < t.Length; i += 3) { int x = Nodo(t[i]), y = Nodo(t[i + 1]), z = Nodo(t[i + 2]); padre[Raiz(x)] = Raiz(y); padre[Raiz(y)] = Raiz(z); }
            foreach (var g in Enumerable.Range(0, t.Length / 3).GroupBy(f => Raiz(Nodo(t[3 * f]))))
            {
                var caja = new Bounds(v[t[3 * g.First()]], Vector3.zero);
                foreach (var f in g) for (int k = 0; k < 3; k++) caja.Encapsulate(v[t[3 * f + k]]);
                if (Mathf.Abs(caja.center.x) > 1.2f) continue;
                foreach (var f in g)
                    for (int k = 0; k < 3; k++) { obra.T.Add(obra.V.Count); obra.V.Add(v[t[3 * f + k]]); obra.UV.Add(uv[t[3 * f + k]]); }
            }
        }

        // Oruga cerrada alrededor de la tensora (adelante), la motriz (atras) y cinco rodillos, en el hueco que ocupaba la losa.
        static void Lado(Obra obra, int lado)
        {
            float x = lado * 1.25f, medio = 0.26f, grosor = 0.08f;
            const float zFin = 2.12f, yEje = 0.53f, rFin = 0.43f, zPiso = 1.62f;
            // Contorno exterior en (z, y), en orden.
            var p = new List<Vector2> { new Vector2(-zPiso, 0f), new Vector2(zPiso, 0f) };
            for (int i = 0; i <= 8; i++) { float g = Mathf.Lerp(-55f, 90f, i / 8f) * Mathf.Deg2Rad; p.Add(new Vector2(zFin + Mathf.Cos(g) * rFin, yEje + Mathf.Sin(g) * rFin)); }
            for (int i = 0; i <= 8; i++) { float g = Mathf.Lerp(90f, 235f, i / 8f) * Mathf.Deg2Rad; p.Add(new Vector2(-zFin + Mathf.Cos(g) * rFin, yEje + Mathf.Sin(g) * rFin)); }
            // Tramos parejos, uno si y uno no mas gruesos: los tacos.
            var q = new List<Vector2>();
            for (int i = 0; i < p.Count; i++)
            {
                Vector2 a = p[i], b = p[(i + 1) % p.Count];
                int n = Mathf.Max(1, Mathf.RoundToInt((b - a).magnitude / 0.4f));
                for (int k = 0; k < n; k++) q.Add(Vector2.Lerp(a, b, (float)k / n));
            }
            var centro = new Vector2(0f, yEje);
            Vector2 Adentro(int i, float g)
            {
                Vector2 antes = q[(i + q.Count - 1) % q.Count], aqui = q[i % q.Count], luego = q[(i + 1) % q.Count];
                var t = (luego - antes).normalized; var n = new Vector2(-t.y, t.x);
                return aqui + (Vector2.Dot(n, centro - aqui) < 0f ? -n : n) * g;
            }
            Vector3 P(Vector2 v, float dx) => new Vector3(x + dx, v.y, v.x);
            for (int i = 0; i < q.Count; i++)
            {
                bool taco = i % 2 == 0;
                float g = taco ? grosor : grosor * 0.7f, m = taco ? medio + 0.02f : medio;
                var uv = Goma;
                Vector2 o0 = q[i], o1 = q[(i + 1) % q.Count], i0 = Adentro(i, grosor), i1 = Adentro(i + 1, grosor);
                if (!taco) { o0 = Adentro(i, grosor - g); o1 = Adentro(i + 1, grosor - g); }
                var medioDelTramo = P((o0 + o1 + i0 + i1) * 0.25f, 0f);
                obra.Cara(uv, medioDelTramo, P(o0, -m), P(o1, -m), P(o1, m), P(o0, m));
                obra.Cara(Goma, medioDelTramo, P(i0, -m), P(i1, -m), P(i1, m), P(i0, m));
                obra.Cara(uv, medioDelTramo, P(o0, m), P(o1, m), P(i1, m), P(i0, m));
                obra.Cara(uv, medioDelTramo, P(o0, -m), P(o1, -m), P(i1, -m), P(i0, -m));
                if (!taco) continue;
                obra.Cara(uv, medioDelTramo, P(o0, -m), P(o0, m), P(i0, m), P(i0, -m));
                obra.Cara(uv, medioDelTramo, P(o1, -m), P(o1, m), P(i1, m), P(i1, -m));
            }
            // Llanta de goma, disco de color hundido en ella y maza en punta: unas 6 caras por lado de la rueda.
            void UnaRueda(float z, float y, float r, int lados)
            {
                float afuera = x + lado * 0.21f, atras = x - lado * 0.17f;
                Vector3 R(float px, float radio, int i) { float g = i * Mathf.PI * 2f / lados; return new Vector3(px, y + Mathf.Sin(g) * radio, z + Mathf.Cos(g) * radio); }
                var centro = new Vector3(x, y, z);
                for (int i = 0; i < lados; i++)
                {
                    obra.Cara(Goma, centro, R(atras, r, i), R(atras, r, i + 1), R(afuera, r, i + 1), R(afuera, r, i));
                    obra.Cara(Goma, centro, R(afuera, r, i), R(afuera, r, i + 1), R(afuera, r * 0.72f, i + 1), R(afuera, r * 0.72f, i));
                    obra.Cara(Rueda, centro, R(afuera, r * 0.72f, i), R(afuera, r * 0.72f, i + 1), new Vector3(afuera, y, z));
                    obra.Cara(Goma, centro, R(atras, r, i), R(atras, r, i + 1), new Vector3(atras, y, z));
                }
                var punta = new Vector3(x + lado * 0.285f, y, z);
                for (int i = 0; i < lados; i += 2) obra.Cara(Casco, centro, R(afuera, r * 0.3f, i), R(afuera, r * 0.3f, i + 2), punta);
            }
            for (int i = 0; i < 5; i++) UnaRueda((i - 2) * 0.77f, grosor + 0.29f, 0.3f, 10);
            UnaRueda(zFin, yEje, rFin - grosor + 0.01f, 10);
            UnaRueda(-zFin, yEje, rFin - grosor + 0.01f, 8);
        }

        // La ametralladora lateral del blindado: en vez de una caja sobre un caño doblado, un pedestal fijo al casco, una horquilla y el arma
        // con cajon, cañon, caja de municion y empuñaduras. El objeto MetralletaVisual y la boca de fuego quedan donde estaban.
        static void Montaje(GameObject go)
        {
            go = PrefabUtility.LoadPrefabContents(PrefabBlindado);
            Transform Hijo(Transform t, string nombre) { foreach (Transform h in t) if (h.name == nombre) return h; return null; }
            var mount = Hijo(go.transform, "MetralletaMount"); var pivote = Hijo(mount, "MetralletaPivot"); var visual = Hijo(pivote, "MetralletaVisual");
            foreach (var viejo in new[] { Hijo(mount, "SoporteDeMetralleta"), Hijo(pivote, "BrazoDeMetralleta") }) if (viejo != null) Object.DestroyImmediate(viejo.gameObject);
            var material = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabCuerpo).GetComponentInChildren<MeshRenderer>().sharedMaterial;
            var p = pivote.position;
            float y = p.y, x = p.x;
            const float boca = 0.86f;

            var arma = new Obra();
            arma.Caja(Goma, new Vector3(x, y, 0.45f), new Vector3(0.12f, 0.13f, 0.34f));                 // cajon
            arma.Caja(Oscuro, new Vector3(x, y + 0.075f, 0.45f), new Vector3(0.07f, 0.025f, 0.26f));     // tapa
            arma.Cilindro(Goma, new Vector3(x, y + 0.01f, 0.6f), new Vector3(x, y + 0.01f, boca), 0.028f, 0.028f, 8);
            arma.Cilindro(Oscuro, new Vector3(x, y + 0.01f, 0.61f), new Vector3(x, y + 0.01f, 0.74f), 0.045f, 0.045f, 8);
            arma.Cilindro(Goma, new Vector3(x, y + 0.01f, boca - 0.05f), new Vector3(x, y + 0.01f, boca), 0.04f, 0.04f, 8);
            arma.Caja(Casco, new Vector3(x + 0.115f, y - 0.03f, 0.45f), new Vector3(0.11f, 0.13f, 0.19f));   // municion
            for (int s = -1; s <= 1; s += 2) arma.Cilindro(Goma, new Vector3(x + s * 0.04f, y - 0.07f, 0.27f), new Vector3(x + s * 0.04f, y + 0.05f, 0.27f), 0.016f, 0.016f, 6);
            arma.Caja(Goma, new Vector3(x, y - 0.01f, 0.28f), new Vector3(0.11f, 0.03f, 0.04f));
            // horquilla: gira con el arma
            for (int s = -1; s <= 1; s += 2) arma.Caja(Rueda, new Vector3(x + s * 0.07f, y - 0.05f, p.z), new Vector3(0.025f, 0.15f, 0.08f));
            arma.Caja(Rueda, new Vector3(x, y - 0.115f, p.z), new Vector3(0.165f, 0.04f, 0.1f));
            var aVisual = visual.worldToLocalMatrix;
            for (int i = 0; i < arma.V.Count; i++) arma.V[i] = aVisual.MultiplyPoint3x4(arma.V[i]);
            Guardar(arma.Malla("SM_Blindado_Ametralladora"), Ametralladora);
            visual.GetComponent<MeshFilter>().sharedMesh = AssetDatabase.LoadAssetAtPath<Mesh>(Ametralladora);
            visual.GetComponent<MeshRenderer>().sharedMaterial = material;

            // pedestal fijo: columna, plato y escuadras hasta el casco
            var pie = new Obra();
            float base_ = 0.6f;
            pie.Cilindro(Goma, new Vector3(x, base_ - 0.2f, p.z), new Vector3(x, y - 0.12f, p.z), 0.05f, 0.045f, 8);
            pie.Cilindro(Casco, new Vector3(x, base_ - 0.2f, p.z), new Vector3(x, base_ + 0.14f, p.z), 0.14f, 0.1f, 8);
            pie.Cilindro(Oscuro, new Vector3(x, y - 0.15f, p.z), new Vector3(x, y - 0.12f, p.z), 0.085f, 0.085f, 10);
            var g = new GameObject("SoporteDeMetralleta");
            g.transform.SetParent(mount, false);
            var aPie = g.transform.worldToLocalMatrix;
            for (int i = 0; i < pie.V.Count; i++) pie.V[i] = aPie.MultiplyPoint3x4(pie.V[i]);
            var rutaPie = Ametralladora.Replace("Ametralladora", "Pedestal");
            Guardar(pie.Malla("SM_Blindado_Pedestal"), rutaPie);
            g.AddComponent<MeshFilter>().sharedMesh = AssetDatabase.LoadAssetAtPath<Mesh>(rutaPie);
            g.AddComponent<MeshRenderer>().sharedMaterial = material;

            PrefabUtility.SaveAsPrefabAsset(go, PrefabBlindado);
            PrefabUtility.UnloadPrefabContents(go);
            Debug.Log($"[Malla] ametralladora {arma.T.Count / 3} + pedestal {pie.T.Count / 3} triangulos; pivote {p.ToString("F2")}");
        }
    }
}
