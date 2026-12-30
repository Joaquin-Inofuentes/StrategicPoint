using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Unity.AI.Navigation;
using SP.Core;

namespace SP.EditorTools
{
    // Kit reutilizable para niveles con relieve y curvas: splines, campo de alturas (suavizar, aplanar, nivelar caminos), Unity
    // Terrain con pintura, mallas combinadas de color por paleta (un solo material), cercos curvos, puentes y fotos.
    // Coordenadas de mundo en el plano: Vector2(x, z). No sabe nada de ningun nivel en particular.
    public static class KitDeTerreno
    {
        // ================================================================ curvas
        // Catmull-Rom centripeta remuestreada a paso fijo.
        public sealed class Curva
        {
            public readonly List<Vector2> Puntos = new List<Vector2>();
            public readonly bool Cerrada;
            public float Largo { get; private set; }
            float[] acumulado;
            Vector2 min, max;

            public Curva(IList<Vector2> control, float paso = 2f, bool cerrada = false)
            {
                Cerrada = cerrada;
                var fina = new List<Vector2>();
                int n = control.Count, tramos = cerrada ? n : n - 1;
                for (int i = 0; i < tramos; i++)
                {
                    Vector2 p1 = control[i], p2 = control[(i + 1) % n];
                    Vector2 p0 = cerrada || i > 0 ? control[(i - 1 + n) % n] : p1 * 2f - p2;
                    Vector2 p3 = cerrada || i + 2 < n ? control[(i + 2) % n] : p2 * 2f - p1;
                    float t1 = Mathf.Sqrt(Mathf.Max(0.01f, Vector2.Distance(p0, p1))), t2 = t1 + Mathf.Sqrt(Mathf.Max(0.01f, Vector2.Distance(p1, p2))),
                        t3 = t2 + Mathf.Sqrt(Mathf.Max(0.01f, Vector2.Distance(p2, p3)));
                    int sub = Mathf.Max(2, Mathf.CeilToInt(Vector2.Distance(p1, p2) / (paso * 0.25f)));
                    for (int k = 0; k < sub; k++)
                    {
                        float t = Mathf.Lerp(t1, t2, k / (float)sub);
                        Vector2 a1 = Vector2.LerpUnclamped(p0, p1, t / t1), a2 = Vector2.LerpUnclamped(p1, p2, (t - t1) / (t2 - t1)), a3 = Vector2.LerpUnclamped(p2, p3, (t - t2) / (t3 - t2));
                        Vector2 b1 = Vector2.LerpUnclamped(a1, a2, t / t2), b2 = Vector2.LerpUnclamped(a2, a3, (t - t1) / (t3 - t1));
                        fina.Add(Vector2.LerpUnclamped(b1, b2, (t - t1) / (t2 - t1)));
                    }
                }
                fina.Add(cerrada ? control[0] : control[n - 1]);

                Puntos.Add(fina[0]);
                float resto = paso;
                for (int i = 1; i < fina.Count; i++)
                {
                    Vector2 a = fina[i - 1]; float d = Vector2.Distance(a, fina[i]);
                    while (d >= resto) { a = Vector2.MoveTowards(a, fina[i], resto); d -= resto; resto = paso; Puntos.Add(a); }
                    resto -= d;
                }
                if (Vector2.Distance(Puntos[Puntos.Count - 1], fina[fina.Count - 1]) > 0.2f) Puntos.Add(fina[fina.Count - 1]);

                acumulado = new float[Puntos.Count];
                min = max = Puntos[0];
                for (int i = 1; i < Puntos.Count; i++)
                {
                    acumulado[i] = acumulado[i - 1] + Vector2.Distance(Puntos[i - 1], Puntos[i]);
                    min = Vector2.Min(min, Puntos[i]); max = Vector2.Max(max, Puntos[i]);
                }
                Largo = acumulado[Puntos.Count - 1];
            }

            public Vector2 En(float s)
            {
                if (Cerrada) s = Mathf.Repeat(s, Largo);
                if (s <= 0f) return Puntos[0];
                if (s >= Largo) return Puntos[Puntos.Count - 1];
                int i = Array.BinarySearch(acumulado, s);
                if (i >= 0) return Puntos[i];
                i = ~i;
                return Vector2.Lerp(Puntos[i - 1], Puntos[i], (s - acumulado[i - 1]) / Mathf.Max(1e-4f, acumulado[i] - acumulado[i - 1]));
            }

            public Vector2 Tangente(float s) => (En(s + 1f) - En(s - 1f)).normalized;

            // Distancia del punto a la curva; s = arco del punto mas cercano. Mas lejos que "tope" devuelve infinito.
            public float Distancia(Vector2 p, out float s, float tope = 60f)
            {
                s = 0f;
                if (p.x < min.x - tope || p.x > max.x + tope || p.y < min.y - tope || p.y > max.y + tope) return float.PositiveInfinity;
                float mejor = float.PositiveInfinity;
                for (int i = 1; i < Puntos.Count; i++)
                {
                    Vector2 a = Puntos[i - 1], ab = Puntos[i] - a;
                    float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(1e-6f, ab.sqrMagnitude));
                    float d = (p - a - ab * t).sqrMagnitude;
                    if (d < mejor) { mejor = d; s = acumulado[i - 1] + (acumulado[i] - acumulado[i - 1]) * t; }
                }
                return Mathf.Sqrt(mejor);
            }
            public float Distancia(Vector2 p, float tope = 60f) => Distancia(p, out _, tope);
        }

        public static float Suave(float t) { t = Mathf.Clamp01(t); return t * t * (3f - 2f * t); }

        // ================================================================ campo de alturas (metros de mundo), centrado en el origen
        public sealed class Campo
        {
            public readonly int N;
            public readonly float Lado;
            public float[,] H;   // [z, x]

            public Campo(float lado, int n) { Lado = lado; N = n; H = new float[n, n]; }
            public float Coordenada(int i) => -Lado * 0.5f + Lado * i / (N - 1f);

            public float En(float x, float z)
            {
                float fx = Mathf.Clamp((x / Lado + 0.5f) * (N - 1), 0f, N - 1.001f), fz = Mathf.Clamp((z / Lado + 0.5f) * (N - 1), 0f, N - 1.001f);
                int ix = (int)fx, iz = (int)fz; fx -= ix; fz -= iz;
                return Mathf.Lerp(Mathf.Lerp(H[iz, ix], H[iz, ix + 1], fx), Mathf.Lerp(H[iz + 1, ix], H[iz + 1, ix + 1], fx), fz);
            }

            // f(punto, alto actual) -> alto nuevo.
            public void Modificar(Func<Vector2, float, float> f)
            {
                for (int z = 0; z < N; z++)
                    for (int x = 0; x < N; x++)
                        H[z, x] = f(new Vector2(Coordenada(x), Coordenada(z)), H[z, x]);
            }

            // Desenfoque separable repetido (aproxima un gaussiano); radio en metros.
            public void Suavizar(float radio, int pasadas)
            {
                int r = Mathf.Max(1, Mathf.RoundToInt(radio * (N - 1) / Lado));
                for (int p = 0; p < pasadas * 2; p++)
                {
                    var salida = new float[N, N];
                    for (int a = 0; a < N; a++)
                    {
                        float suma = 0f;
                        float Leer(int b) => p % 2 == 0 ? H[a, Mathf.Clamp(b, 0, N - 1)] : H[Mathf.Clamp(b, 0, N - 1), a];
                        for (int b = -r; b <= r; b++) suma += Leer(b);
                        for (int b = 0; b < N; b++)
                        {
                            if (p % 2 == 0) salida[a, b] = suma / (2 * r + 1); else salida[b, a] = suma / (2 * r + 1);
                            suma += Leer(b + r + 1) - Leer(b - r);
                        }
                    }
                    H = salida;
                }
            }

            public void Aplanar(Vector2 centro, float radio, float mezcla, float alto)
                => Modificar((p, h) => Mathf.Lerp(alto, h, Suave((Vector2.Distance(p, centro) - radio) / mezcla)));

            // Perfil de un camino: altura del terreno bajo la curva, promediada a lo largo y con pendiente acotada; fijo(punto) manda.
            public float[] Perfil(Curva c, float ventana, float pendienteMaxima, Func<Vector2, float?> fijo = null)
            {
                int n = Mathf.CeilToInt(c.Largo) + 1;
                var crudo = new float[n];
                for (int i = 0; i < n; i++) { var p = c.En(i); crudo[i] = En(p.x, p.y); }
                var perfil = new float[n];
                int v = Mathf.RoundToInt(ventana);
                for (int i = 0; i < n; i++)
                {
                    float suma = 0f; int k = 0;
                    for (int j = Mathf.Max(0, i - v); j <= Mathf.Min(n - 1, i + v); j++) { suma += crudo[j]; k++; }
                    perfil[i] = suma / k;
                }
                for (int vuelta = 0; vuelta < 3; vuelta++)
                {
                    for (int i = 0; i < n; i++) { var f = fijo?.Invoke(c.En(i)); if (f.HasValue) perfil[i] = f.Value; }
                    for (int i = 1; i < n; i++) perfil[i] = Mathf.Clamp(perfil[i], perfil[i - 1] - pendienteMaxima, perfil[i - 1] + pendienteMaxima);
                    for (int i = n - 2; i >= 0; i--) perfil[i] = Mathf.Clamp(perfil[i], perfil[i + 1] - pendienteMaxima, perfil[i + 1] + pendienteMaxima);
                }
                return perfil;
            }

            public void Nivelar(Curva c, float[] perfil, float medioAncho, float mezcla)
                => Modificar((p, h) =>
                {
                    float d = c.Distancia(p, out float s, medioAncho + mezcla + 1f);
                    if (d > medioAncho + mezcla) return h;
                    float alto = perfil[Mathf.Clamp(Mathf.RoundToInt(s), 0, perfil.Length - 1)];
                    return Mathf.Lerp(alto, h, Suave((d - medioAncho) / mezcla));
                });
        }

        // ================================================================ Unity Terrain
        static T Asset<T>(string ruta, Func<T> crear) where T : UnityEngine.Object
        {
            var a = AssetDatabase.LoadAssetAtPath<T>(ruta);
            if (a == null) { a = crear(); AssetDatabase.CreateAsset(a, ruta); }
            return a;
        }

        public static void Carpeta(string ruta)
        {
            if (AssetDatabase.IsValidFolder(ruta)) return;
            int i = ruta.LastIndexOf('/');
            Carpeta(ruta.Substring(0, i));
            AssetDatabase.CreateFolder(ruta.Substring(0, i), ruta.Substring(i + 1));
        }

        // Capa de terreno con textura de grano generada (sin imagenes externas).
        public static TerrainLayer Capa(string carpeta, string nombre, Color a, Color b, float baldosa, int semilla)
        {
            var tex = Asset(carpeta + "/T_" + nombre + ".asset", () => new Texture2D(128, 128, TextureFormat.RGB24, true) { name = "T_" + nombre, wrapMode = TextureWrapMode.Repeat });
            var azar = new System.Random(semilla);
            var px = new Color[128 * 128];
            for (int y = 0; y < 128; y++)
                for (int x = 0; x < 128; x++)
                {
                    // ruido periodico (se repite sin costura) mas grano fino
                    float u = x / 128f * Mathf.PI * 2f, v = y / 128f * Mathf.PI * 2f;
                    float n = 0.5f + 0.17f * (Mathf.Sin(u * 2f + Mathf.Sin(v * 3f)) + Mathf.Sin(v * 3f + Mathf.Sin(u * 5f))) + ((float)azar.NextDouble() - 0.5f) * 0.55f;
                    px[y * 128 + x] = Color.Lerp(a, b, Mathf.Clamp01(n));
                }
            tex.SetPixels(px); tex.Apply(); EditorUtility.SetDirty(tex);
            var capa = Asset(carpeta + "/TL_" + nombre + ".terrainlayer", () => new TerrainLayer());
            capa.diffuseTexture = tex; capa.tileSize = new Vector2(baldosa, baldosa); capa.smoothness = 0f; capa.metallic = 0f;
            capa.specular = Color.black;
            EditorUtility.SetDirty(capa);
            return capa;
        }

        // Como Capa, pero con ruido de valor periodico en varias octavas: grano sin rayas ni rombos.
        public static TerrainLayer CapaLisa(string carpeta, string nombre, Color a, Color b, float baldosa, int semilla)
        {
            const int n = 256;
            var previa = AssetDatabase.LoadAssetAtPath<Texture2D>(carpeta + "/T_" + nombre + ".asset");
            if (previa != null) previa.Reinitialize(128, 128, TextureFormat.RGB24, true);   // Capa escribe 128x128
            var capa = Capa(carpeta, nombre, a, b, baldosa, semilla);
            var azar = new System.Random(semilla);
            var suma = new float[n * n];
            foreach (var (celdas, peso) in new[] { (5, 0.30f), (11, 0.25f), (32, 0.20f), (128, 0.25f) })
            {
                var v = new float[celdas * celdas];
                for (int i = 0; i < v.Length; i++) v[i] = (float)azar.NextDouble();
                for (int y = 0; y < n; y++)
                    for (int x = 0; x < n; x++)
                    {
                        float fx = x * celdas / (float)n, fy = y * celdas / (float)n;
                        int ix = (int)fx, iy = (int)fy, jx = (ix + 1) % celdas, jy = (iy + 1) % celdas;
                        float tx = Suave(fx - ix), ty = Suave(fy - iy);
                        suma[y * n + x] += peso * Mathf.Lerp(Mathf.Lerp(v[iy * celdas + ix], v[iy * celdas + jx], tx), Mathf.Lerp(v[jy * celdas + ix], v[jy * celdas + jx], tx), ty);
                    }
            }
            var tex = capa.diffuseTexture;
            tex.Reinitialize(n, n, TextureFormat.RGB24, true);
            var px = new Color[n * n];
            for (int i = 0; i < px.Length; i++) px[i] = Color.Lerp(a, b, Mathf.Clamp01((suma[i] - 0.5f) * 1.8f + 0.5f));
            tex.SetPixels(px); tex.Apply(); EditorUtility.SetDirty(tex);
            return capa;
        }

        // Crea (o rehace) el TerrainData y el objeto. pesos(punto, alto) -> peso de cada capa (se normaliza).
        public static Terrain CrearTerreno(string carpeta, string nombre, Campo campo, float baseY, float altoTotal, TerrainLayer[] capas,
            Func<Vector2, float, Vector4> pesos, int resolucionDePintura = 512)
        {
            string ruta = carpeta + "/TerrainData_" + nombre + ".asset";
            AssetDatabase.DeleteAsset(ruta);
            var td = new TerrainData { name = "TerrainData_" + nombre };
            td.heightmapResolution = campo.N;
            td.size = new Vector3(campo.Lado, altoTotal, campo.Lado);
            var h = new float[campo.N, campo.N];
            for (int z = 0; z < campo.N; z++)
                for (int x = 0; x < campo.N; x++)
                    h[z, x] = Mathf.Clamp01((campo.H[z, x] - baseY) / altoTotal);
            td.SetHeights(0, 0, h);
            td.alphamapResolution = resolucionDePintura;
            td.baseMapResolution = 512;
            AssetDatabase.CreateAsset(td, ruta);
            td.terrainLayers = capas;
            int n = td.alphamapResolution;
            var alfa = new float[n, n, capas.Length];
            for (int z = 0; z < n; z++)
                for (int x = 0; x < n; x++)
                {
                    var p = new Vector2(-campo.Lado * 0.5f + campo.Lado * (x + 0.5f) / n, -campo.Lado * 0.5f + campo.Lado * (z + 0.5f) / n);
                    var w = pesos(p, campo.En(p.x, p.y));
                    float suma = 0f;
                    for (int k = 0; k < capas.Length; k++) suma += Mathf.Max(0f, w[k]);
                    for (int k = 0; k < capas.Length; k++) alfa[z, x, k] = suma > 0f ? Mathf.Max(0f, w[k]) / suma : (k == 0 ? 1f : 0f);
                }
            td.SetAlphamaps(0, 0, alfa);
            EditorUtility.SetDirty(td);

            var go = Terrain.CreateTerrainGameObject(td);
            go.name = "Terreno_" + nombre;
            go.transform.position = new Vector3(-campo.Lado * 0.5f, baseY, -campo.Lado * 0.5f);
            var t = go.GetComponent<Terrain>();
            var mat = Asset(carpeta + "/M_Terreno_" + nombre + ".mat", () => new Material(Shader.Find("Universal Render Pipeline/Terrain/Lit")));
            t.materialTemplate = mat;
            t.heightmapPixelError = 8f;
            t.basemapDistance = 1200f;
            t.drawInstanced = true;
            t.shadowCastingMode = ShadowCastingMode.Off;
            t.reflectionProbeUsage = ReflectionProbeUsage.Off;
            t.drawTreesAndFoliage = false;
            return t;
        }

        // ================================================================ paleta y mallas combinadas
        public enum Tinta
        {
            Pared1, Pared2, Pared3, Pared4, Techo1, Techo2, Techo3, Madera, MaderaClara, Vidrio, Puerta, Tronco,
            Hoja1, Hoja2, Hoja3, Pino, Roca, RocaClara, Piedra, Paja, Lona, Metal, Junco, Flor
        }

        static readonly Color[] colores =
        {
            new Color(0.93f, 0.87f, 0.74f), new Color(0.86f, 0.66f, 0.52f), new Color(0.80f, 0.82f, 0.80f), new Color(0.90f, 0.79f, 0.52f),
            new Color(0.70f, 0.30f, 0.20f), new Color(0.45f, 0.30f, 0.24f), new Color(0.34f, 0.43f, 0.52f), new Color(0.42f, 0.30f, 0.18f),
            new Color(0.66f, 0.50f, 0.30f), new Color(0.22f, 0.34f, 0.44f), new Color(0.36f, 0.20f, 0.12f), new Color(0.36f, 0.26f, 0.17f),
            new Color(0.33f, 0.52f, 0.20f), new Color(0.46f, 0.60f, 0.22f), new Color(0.62f, 0.60f, 0.22f), new Color(0.18f, 0.38f, 0.24f),
            new Color(0.50f, 0.50f, 0.48f), new Color(0.66f, 0.64f, 0.58f), new Color(0.72f, 0.68f, 0.60f), new Color(0.84f, 0.70f, 0.34f),
            new Color(0.42f, 0.48f, 0.30f), new Color(0.34f, 0.37f, 0.40f), new Color(0.52f, 0.58f, 0.24f), new Color(0.88f, 0.42f, 0.34f)
        };

        public static Vector2 UvDe(Tinta t) => new Vector2(((int)t % 8 + 0.5f) / 8f, ((int)t / 8 + 0.5f) / 4f);

        public static Material MaterialDePaleta(string carpeta)
        {
            var tex = Asset(carpeta + "/T_Paleta.asset", () => new Texture2D(8, 4, TextureFormat.RGB24, false) { name = "T_Paleta", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp });
            var px = new Color[32];
            for (int i = 0; i < 32; i++) px[i] = i < colores.Length ? colores[i] : Color.magenta;
            tex.SetPixels(px); tex.Apply(); EditorUtility.SetDirty(tex);
            var m = Asset(carpeta + "/M_Paleta.mat", () => new Material(Shader.Find("Universal Render Pipeline/Lit")));
            m.SetTexture("_BaseMap", tex);
            m.SetColor("_BaseColor", Color.white);
            m.SetFloat("_Smoothness", 0.05f);
            m.enableInstancing = true;
            EditorUtility.SetDirty(m);
            return m;
        }

        // Geometria plana (sin suavizado) de baja densidad.
        public sealed class Malla
        {
            public readonly List<Vector3> V = new List<Vector3>();
            readonly List<Vector2> uv = new List<Vector2>();
            readonly List<int> tri = new List<int>();

            public void Triangulo(Vector3 a, Vector3 b, Vector3 c, Tinta t)
            {
                int i = V.Count; var u = UvDe(t);
                V.Add(a); V.Add(b); V.Add(c); uv.Add(u); uv.Add(u); uv.Add(u);
                tri.Add(i); tri.Add(i + 1); tri.Add(i + 2);
            }

            // Sentido horario visto desde afuera.
            public void Cara(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Tinta t) { Triangulo(a, b, c, t); Triangulo(a, c, d, t); }

            public void Caja(Vector3 centro, Vector3 tam, Quaternion giro, Tinta t)
            {
                var h = tam * 0.5f;
                Vector3 P(float x, float y, float z) => centro + giro * new Vector3(x * h.x, y * h.y, z * h.z);
                Cara(P(-1, -1, -1), P(-1, 1, -1), P(1, 1, -1), P(1, -1, -1), t);
                Cara(P(1, -1, 1), P(1, 1, 1), P(-1, 1, 1), P(-1, -1, 1), t);
                Cara(P(-1, -1, 1), P(-1, 1, 1), P(-1, 1, -1), P(-1, -1, -1), t);
                Cara(P(1, -1, -1), P(1, 1, -1), P(1, 1, 1), P(1, -1, 1), t);
                Cara(P(-1, 1, -1), P(-1, 1, 1), P(1, 1, 1), P(1, 1, -1), t);
                Cara(P(-1, -1, 1), P(-1, -1, -1), P(1, -1, -1), P(1, -1, 1), t);
            }

            // Techo a dos aguas: base w x d en y = base.y, cumbrera a lo largo de X.
            public void Techo(Vector3 centroBase, float w, float d, float alto, Quaternion giro, Tinta t, Tinta hastial)
            {
                Vector3 P(float x, float y, float z) => centroBase + giro * new Vector3(x * w * 0.5f, y, z * d * 0.5f);
                Vector3 a = P(-1, 0, -1), b = P(1, 0, -1), c = P(1, 0, 1), e = P(-1, 0, 1), r0 = P(-1, alto, 0), r1 = P(1, alto, 0);
                Cara(a, r0, r1, b, t);
                Cara(c, r1, r0, e, t);
                Triangulo(a, e, r0, hastial);
                Triangulo(b, r1, c, hastial);
                Cara(a, b, c, e, hastial);
            }

            public void Prisma(Vector3 pie, float radioAbajo, float radioArriba, float alto, int lados, Tinta t)
            {
                for (int i = 0; i < lados; i++)
                {
                    float a0 = i * Mathf.PI * 2f / lados, a1 = (i + 1) * Mathf.PI * 2f / lados;
                    Vector3 d0 = new Vector3(Mathf.Cos(a0), 0f, Mathf.Sin(a0)), d1 = new Vector3(Mathf.Cos(a1), 0f, Mathf.Sin(a1)), arriba = pie + Vector3.up * alto;
                    Cara(pie + d0 * radioAbajo, arriba + d0 * radioArriba, arriba + d1 * radioArriba, pie + d1 * radioAbajo, t);
                    if (radioArriba > 0.01f) Triangulo(arriba, arriba + d1 * radioArriba, arriba + d0 * radioArriba, t);
                }
            }

            static readonly float Phi = 1.618034f;
            static readonly Vector3[] ico =
            {
                new Vector3(-1, Phi, 0), new Vector3(1, Phi, 0), new Vector3(-1, -Phi, 0), new Vector3(1, -Phi, 0), new Vector3(0, -1, Phi), new Vector3(0, 1, Phi),
                new Vector3(0, -1, -Phi), new Vector3(0, 1, -Phi), new Vector3(Phi, 0, -1), new Vector3(Phi, 0, 1), new Vector3(-Phi, 0, -1), new Vector3(-Phi, 0, 1)
            };
            static readonly int[] caras = { 0,11,5, 0,5,1, 0,1,7, 0,7,10, 0,10,11, 1,5,9, 5,11,4, 11,10,2, 10,7,6, 7,1,8, 3,9,4, 3,4,2, 3,2,6, 3,6,8, 3,8,9, 4,9,5, 2,4,11, 6,2,10, 8,6,7, 9,8,1 };

            // Icosaedro deformado: copas de arbol, arbustos y rocas.
            public void Bulto(Vector3 centro, Vector3 radios, System.Random azar, float ruido, Tinta t, Quaternion giro)
            {
                var p = new Vector3[12];
                for (int i = 0; i < 12; i++)
                    p[i] = centro + giro * Vector3.Scale(ico[i].normalized * (1f + ((float)azar.NextDouble() - 0.5f) * 2f * ruido), radios);
                for (int i = 0; i < caras.Length; i += 3) Triangulo(p[caras[i]], p[caras[i + 1]], p[caras[i + 2]], t);
            }

            public Mesh Construir(string nombre)
            {
                var m = new Mesh { name = nombre, indexFormat = V.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
                m.SetVertices(V); m.SetUVs(0, uv); m.SetTriangles(tri, 0);
                m.RecalculateNormals(); m.RecalculateBounds();
                return m;
            }
        }

        // Mallas combinadas por cuadro del mapa (pocos draw calls y se recortan por camara).
        public sealed class Mosaico
        {
            readonly float cuadro;
            readonly Dictionary<Vector2Int, Malla> mallas = new Dictionary<Vector2Int, Malla>();
            public Mosaico(float cuadro = 80f) => this.cuadro = cuadro;

            public Malla En(float x, float z)
            {
                var k = new Vector2Int(Mathf.FloorToInt(x / cuadro), Mathf.FloorToInt(z / cuadro));
                if (!mallas.TryGetValue(k, out var m)) mallas[k] = m = new Malla();
                return m;
            }

            // Todas las mallas quedan dentro de un solo asset (rutaAsset).
            public void Instalar(Transform padre, string nombre, Material mat, string rutaAsset)
            {
                AssetDatabase.DeleteAsset(rutaAsset);
                bool primero = true;
                foreach (var par in mallas)
                {
                    if (par.Value.V.Count == 0) continue;
                    string cual = nombre + "_" + par.Key.x + "_" + par.Key.y;   // el asset principal cambia de nombre al crearse
                    var malla = par.Value.Construir(cual);
                    if (primero) { AssetDatabase.CreateAsset(malla, rutaAsset); primero = false; }
                    else AssetDatabase.AddObjectToAsset(malla, rutaAsset);
                    var go = new GameObject(cual, typeof(MeshFilter), typeof(MeshRenderer));
                    go.transform.SetParent(padre, false);
                    go.GetComponent<MeshFilter>().sharedMesh = malla;
                    var r = go.GetComponent<MeshRenderer>();
                    r.sharedMaterial = mat;
                    r.reflectionProbeUsage = ReflectionProbeUsage.Off;
                    r.lightProbeUsage = LightProbeUsage.Off;
                    SepararDetalle(go.GetComponent<MeshFilter>());
                }
            }
        }

        // ---- detalle chico (R4): matas, juncos, cantos y postes pasan a una malla aparte, sin sombra y oculta de lejos.
        public const float AltoDeDetalle = 1.2f, AnchoDeDetalle = 2.5f, DistanciaDeDetalle = 120f;

        // Devuelve cuantos triangulos pasaron al detalle (0 si ya estaba separada o no tiene).
        public static int SepararDetalle(MeshFilter mf)
        {
            var malla = mf != null ? mf.sharedMesh : null;
            if (malla == null || !malla.isReadable || mf.GetComponent<LODGroup>() != null) return 0;
            var v = malla.vertices; var n = malla.normals; var uv = malla.uv; var t = malla.triangles;
            // piezas sueltas: vertices unidos por triangulo o por posicion
            var padre = new int[v.Length];
            for (int i = 0; i < v.Length; i++) padre[i] = i;
            int Raiz(int i) { while (padre[i] != i) { padre[i] = padre[padre[i]]; i = padre[i]; } return i; }
            void Unir(int a, int b) { padre[Raiz(a)] = Raiz(b); }
            var porPunto = new Dictionary<Vector3Int, int>();
            for (int i = 0; i < v.Length; i++)
            {
                var k = Vector3Int.RoundToInt(v[i] * 50f);
                if (porPunto.TryGetValue(k, out var j)) Unir(i, j); else porPunto[k] = i;
            }
            for (int i = 0; i < t.Length; i += 3) { Unir(t[i], t[i + 1]); Unir(t[i], t[i + 2]); }
            var cajas = new Dictionary<int, Bounds>();
            for (int i = 0; i < v.Length; i++)
            {
                int r = Raiz(i);
                if (cajas.TryGetValue(r, out var b)) { b.Encapsulate(v[i]); cajas[r] = b; } else cajas[r] = new Bounds(v[i], Vector3.zero);
            }
            bool Chico(int i) { var s = cajas[Raiz(i)].size; return s.y <= AltoDeDetalle && s.x <= AnchoDeDetalle && s.z <= AnchoDeDetalle; }
            var grande = new List<int>(); var chico = new List<int>();
            for (int i = 0; i < t.Length; i += 3)
            {
                var a = Chico(t[i]) ? chico : grande;
                a.Add(t[i]); a.Add(t[i + 1]); a.Add(t[i + 2]);
            }
            if (chico.Count == 0 || grande.Count == 0) return 0;

            Mesh Parte(List<int> indices, string nombre)
            {
                var nuevo = new Dictionary<int, int>();
                var pv = new List<Vector3>(); var pn = new List<Vector3>(); var pu = new List<Vector2>(); var pt = new List<int>(indices.Count);
                foreach (var i in indices)
                {
                    if (!nuevo.TryGetValue(i, out var j)) { j = pv.Count; nuevo[i] = j; pv.Add(v[i]); if (n.Length > 0) pn.Add(n[i]); if (uv.Length > 0) pu.Add(uv[i]); }
                    pt.Add(j);
                }
                var m = new Mesh { name = nombre, indexFormat = pv.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
                m.SetVertices(pv); if (pn.Count > 0) m.SetNormals(pn); if (pu.Count > 0) m.SetUVs(0, pu);
                m.SetTriangles(pt, 0); m.RecalculateBounds();
                return m;
            }
            var detalle = Parte(chico, malla.name + "_Detalle");
            var resto = Parte(grande, malla.name);
            AssetDatabase.AddObjectToAsset(detalle, AssetDatabase.GetAssetPath(malla));
            EditorUtility.CopySerialized(resto, malla);
            UnityEngine.Object.DestroyImmediate(resto);
            EditorUtility.SetDirty(malla);

            var r0 = mf.GetComponent<MeshRenderer>();
            var go = new GameObject(detalle.name, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(mf.transform, false);
            go.GetComponent<MeshFilter>().sharedMesh = detalle;
            var r1 = go.GetComponent<MeshRenderer>();
            r1.sharedMaterial = r0.sharedMaterial;
            r1.shadowCastingMode = ShadowCastingMode.Off;
            r1.reflectionProbeUsage = ReflectionProbeUsage.Off;
            r1.lightProbeUsage = LightProbeUsage.Off;
            var grupo = mf.gameObject.AddComponent<LODGroup>();
            var cerca = new Renderer[] { r0, r1 }; var lejos = new Renderer[] { r0 };
            grupo.SetLODs(new[] { new LOD(0.5f, cerca), new LOD(0.001f, lejos) });
            grupo.RecalculateBounds();
            float alto = Mathf.Clamp(grupo.size * QualitySettings.lodBias / (2f * DistanciaDeDetalle * Mathf.Tan(30f * Mathf.Deg2Rad)), 0.05f, 0.95f);
            grupo.SetLODs(new[] { new LOD(alto, cerca), new LOD(0.001f, lejos) });
            return chico.Count / 3;
        }

        // ================================================================ colisiones y cercos
        // Caja solida girada, con hueco en el NavMesh (su techo no se camina). El dibujo va aparte, en el mosaico.
        public static GameObject Solido(Transform padre, string nombre, Vector3 centro, Vector3 tam, Quaternion giro)
        {
            var go = new GameObject(nombre);
            go.transform.SetParent(padre, false);
            go.transform.SetPositionAndRotation(centro, giro);
            go.transform.localScale = tam;
            go.AddComponent<BoxCollider>();
            LevelBlockoutBuilder.AgregarVolumenNoCaminable(go);
            return go;
        }

        // Cerco de postes y dos travesanos que sigue la curva; huecos = arcos (centro, ancho) por donde se pasa.
        public static int Cerco(Curva c, IList<Vector2> huecos, Func<float, float, float> alto, Mosaico mosaico, Transform colisiones, float tramo = 2.4f)
        {
            bool EnHueco(float s)
            {
                foreach (var h in huecos)
                {
                    float d = Mathf.Abs(s - h.x);
                    if (c.Cerrada) d = Mathf.Min(d, c.Largo - d);
                    if (d < h.y * 0.5f) return true;
                }
                return false;
            }
            int n = Mathf.Max(1, Mathf.RoundToInt(c.Largo / tramo)), puestos = 0;
            float paso = c.Largo / n;
            for (int i = 0; i < n; i++)
            {
                if (EnHueco((i + 0.5f) * paso)) continue;
                Vector2 a = c.En(i * paso), b = c.En((i + 1) * paso);
                var pa = new Vector3(a.x, alto(a.x, a.y), a.y);
                var pb = new Vector3(b.x, alto(b.x, b.y), b.y);
                var medio = (pa + pb) * 0.5f;
                var dir = pb - pa;
                if (dir.sqrMagnitude < 0.04f) continue;
                var giro = Quaternion.LookRotation(dir);
                var m = mosaico.En(medio.x, medio.z);
                m.Caja(pa + Vector3.up * 0.55f, new Vector3(0.2f, 1.3f, 0.2f), giro, Tinta.Madera);
                m.Caja(pb + Vector3.up * 0.55f, new Vector3(0.2f, 1.3f, 0.2f), giro, Tinta.Madera);
                m.Caja(medio + Vector3.up * 0.5f, new Vector3(0.09f, 0.14f, dir.magnitude), giro, Tinta.MaderaClara);
                m.Caja(medio + Vector3.up * 0.95f, new Vector3(0.09f, 0.14f, dir.magnitude), giro, Tinta.MaderaClara);
                Solido(colisiones, "Cerco", medio + Vector3.up * 0.55f, new Vector3(0.3f, 1.2f, dir.magnitude + 0.1f), giro);
                puestos++;
            }
            return puestos;
        }

        // Tablero plano con barandas: se camina por arriba (PisoCaminable) y las barandas frenan.
        public static SueloDeTerreno.Puente Puente(Vector2 centro, Vector2 eje, float largo, float ancho, float altura, Mosaico mosaico, Transform colisiones, float fondo)
        {
            eje = eje.normalized;
            var giro = Quaternion.LookRotation(new Vector3(eje.x, 0f, eje.y));
            var c = new Vector3(centro.x, altura, centro.y);
            var m = mosaico.En(c.x, c.z);
            int tablas = Mathf.CeilToInt(largo / 1.6f);
            for (int i = 0; i < tablas; i++)
            {
                float u = -largo * 0.5f + (i + 0.5f) * largo / tablas;
                m.Caja(c + giro * new Vector3(0f, -0.15f, u), new Vector3(ancho, 0.3f, largo / tablas - 0.06f), giro, i % 2 == 0 ? Tinta.Piedra : Tinta.RocaClara);
            }
            foreach (float lado in new[] { -1f, 1f })
            {
                float x = lado * (ancho * 0.5f - 0.25f);
                m.Caja(c + giro * new Vector3(x, 0.75f, 0f), new Vector3(0.35f, 0.25f, largo), giro, Tinta.Piedra);
                int postes = Mathf.CeilToInt(largo / 3f);
                for (int i = 0; i <= postes; i++)
                    m.Caja(c + giro * new Vector3(x, 0.4f, -largo * 0.5f + i * largo / postes), new Vector3(0.45f, 0.85f, 0.45f), giro, Tinta.Roca);
                Solido(colisiones, "Baranda", c + giro * new Vector3(x, 0.45f, 0f), new Vector3(0.45f, 0.9f, largo), giro);
            }
            // pilares
            for (float u = -largo * 0.25f; u <= largo * 0.26f; u += largo * 0.25f)
                m.Caja(new Vector3(c.x, (altura - 0.3f + fondo) * 0.5f, c.z) + giro * new Vector3(0f, 0f, u), new Vector3(ancho * 0.7f, altura - 0.3f - fondo, 1.2f), giro, Tinta.Roca);

            var deck = new GameObject("Tablero");
            deck.transform.SetParent(colisiones, false);
            deck.transform.SetPositionAndRotation(c + Vector3.down * 0.25f, giro);
            deck.transform.localScale = new Vector3(ancho, 0.5f, largo);
            deck.AddComponent<BoxCollider>();
            deck.AddComponent<PisoCaminable>();
            return new SueloDeTerreno.Puente { centro = c, eje = eje, largo = largo, ancho = ancho };
        }

        public static void VolumenNoCaminable(Transform padre, string nombre, Vector3 centro, Vector3 tam)
        {
            var go = new GameObject(nombre);
            go.transform.SetParent(padre, false);
            var v = go.AddComponent<NavMeshModifierVolume>();
            v.center = centro; v.size = tam; v.area = 1;
        }

        // ================================================================ fotos
        public static void Foto(string ruta, Vector3 desde, Vector3 hacia, float fov = 55f, int ancho = 1280, int alto = 720)
        {
            var go = new GameObject("__foto") { hideFlags = HideFlags.DontSave };
            var cam = go.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.fieldOfView = fov;
            cam.farClipPlane = 1500f;
            cam.nearClipPlane = Mathf.Max(0.3f, (hacia - desde).magnitude * 0.02f);   // de muy lejos, sin esto la profundidad no alcanza
            go.AddComponent<UniversalAdditionalCameraData>().renderPostProcessing = false;
            go.transform.position = desde;
            go.transform.LookAt(hacia);
            var rt = new RenderTexture(ancho, alto, 24);
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(ancho, alto, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, ancho, alto), 0, 0);
            tex.Apply();
            Directory.CreateDirectory(Path.GetDirectoryName(ruta));
            File.WriteAllBytes(ruta, tex.EncodeToPNG());
            RenderTexture.active = null;
            cam.targetTexture = null;
            UnityEngine.Object.DestroyImmediate(tex);
            UnityEngine.Object.DestroyImmediate(rt);
            UnityEngine.Object.DestroyImmediate(go);
        }
    }
}
