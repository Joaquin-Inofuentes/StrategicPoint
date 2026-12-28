using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using SP.Vida;
using SP.Vida.Fauna;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace SP.EditorTools
{
    // Mide en edicion todo lo que distingue y califica a cada animal. -executeMethod SP.EditorTools.EvaluadorAnimales.Informe
    // [-vidafam a,b] deja Logs/vida/informe.tsv: id, categoria, detalle (una fila por problema).
    public static class EvaluadorAnimales
    {
        public const int Lado = 64, Muestras = 16;
        public const float IoU = 0.80f, Correlacion = 0.85f, DeltaProporcion = 0.15f;

        public sealed class Medida
        {
            public FichaAnimal Ficha;
            public ulong[][] Mascaras = new ulong[6][];   // frente, perfil y planta en quieto y a media zancada
            public float[] Propio;                         // trayectorias del clip propio respecto de 'quieto'
            public readonly List<KeyValuePair<string, string>> Problemas = new List<KeyValuePair<string, string>>();
            public void Mal(string cat, string det) => Problemas.Add(new KeyValuePair<string, string>(cat, det));
        }

        static readonly string[] Todos = { SP.Vida.Clips.Quieto, SP.Vida.Clips.Caminar, SP.Vida.Clips.Correr, SP.Vida.Clips.Atacar, SP.Vida.Clips.Dano, SP.Vida.Clips.Morir };

        public static Medida Medir(FichaAnimal f, bool conAnimacion = true)
        {
            var m = new Medida { Ficha = f };
            var padre = new GameObject("medida");
            try
            {
                var reloj = Stopwatch.StartNew();
                var c = (CuerpoAnimal)new VistaAnimales().Armar(f, padre.transform);
                reloj.Stop();   // incluye crear las mallas la primera vez
                c.Posar(SP.Vida.Clips.Quieto, 0f, 0f);
                Siluetas(c, m, 0);
                c.Posar(SP.Vida.Clips.Caminar, 0f, c.Alto * 0.25f);
                Siluetas(c, m, 3);
                c.Posar(SP.Vida.Clips.Quieto, 0f, 0f);
                Calidad(c, m, (float)reloj.Elapsed.TotalMilliseconds);
                if (conAnimacion) { Animacion(c, m); m.Propio = Trayectoria(c); }
            }
            catch (Exception e) { m.Mal("error", e.GetType().Name + ": " + e.Message.Replace('\n', ' ') + " " + (e.StackTrace ?? "").Split('\n')[0].Trim()); }
            finally { UnityEngine.Object.DestroyImmediate(padre); }
            return m;
        }

        // ------------------------------------------------------------- calidad
        static void Calidad(CuerpoAnimal c, Medida m, float msArmar)
        {
            var f = c.Ficha;
            float mayor = Mathf.Max(c.Alto, c.Largo);
            int min = mayor < 0.45f ? 150 : mayor <= 1.6f ? 400 : 800, max = mayor < 0.45f ? 800 : mayor <= 1.6f ? 2000 : 4000;
            if (c.Triangulos < min || c.Triangulos > max) m.Mal("tope", $"triangulos {c.Triangulos} (van {min}-{max})");
            var mats = new HashSet<Material>();
            foreach (var r in c.Renderers)
            {
                foreach (var x in r.sharedMaterials) { mats.Add(x); if (x == null || x.shader == null || !x.shader.isSupported && Application.isPlaying) m.Mal("rosa", r.name); }
                var malla = r.GetComponent<MeshFilter>().sharedMesh;
                var n = malla.normals;
                for (int i = 0; i < n.Length; i++) if (float.IsNaN(n[i].x) || n[i].sqrMagnitude < 0.5f) { m.Mal("normales", "normal nula en " + r.name); break; }
            }
            if (mats.Count > 3) m.Mal("tope", "materiales " + mats.Count);
            foreach (var col in f.Colores) if (!Formas.EsColor(col)) m.Mal("ficha", "color desconocido " + col);
            if (msArmar > 100f) m.Mal("costo", $"armar {msArmar:0} ms");
            var caja = c.Caja_();
            if (Mathf.Abs(caja.min.y) > 0.06f && !f.Acuatico && f.Marcha != "paso" && f.Esqueleto != Esqueleto.Pez) m.Mal("pivote", $"el fondo queda a {caja.min.y * 100f:0} cm del piso en quieto");
            if (caja.min.y < -0.06f) m.Mal("pivote", $"se hunde {-caja.min.y * 100f:0} cm");
            if (c.Alto > f.Alto * 4f || c.Alto < f.Alto * 0.3f) m.Mal("pivote", $"alto real {c.Alto:0.00} m frente a {f.Alto:0.00} de la ficha");
            if (c.Apoyos.Count == 0 && f.Esqueleto != Esqueleto.Pez && f.Esqueleto != Esqueleto.Radial) m.Mal("anim", "sin apoyos");
        }

        // ------------------------------------------------------------- reglas de animacion
        static void Animacion(CuerpoAnimal c, Medida m)
        {
            var f = c.Ficha; int n = c.Huesos.Count;
            var reposo = new Quaternion[n]; var previo = new Quaternion[n]; var largos = new float[n];
            c.Posar(SP.Vida.Clips.Quieto, 0f, 0f);
            for (int i = 0; i < n; i++) { reposo[i] = c.Huesos[i].localRotation; largos[i] = c.Huesos[i].localPosition.magnitude; }
            int minimo = f.Esqueleto == Esqueleto.Cadena || f.Esqueleto == Esqueleto.Pez ? 2 : 3;
            foreach (var clip in Todos.Concat(new[] { f.ClipPropio, CuerpoAnimal.Reaccion }))
            {
                bool marcha = clip == SP.Vida.Clips.Caminar || clip == SP.Vida.Clips.Correr;
                float vel = clip == SP.Vida.Clips.Correr ? f.VelCorre : f.VelPaso;
                float dur = c.Duracion(clip); if (dur <= 0f) dur = 3f;
                var maximo = new float[n];
                float floto = 0f, hundio = 0f, patina = 0f, base_ = 0f, salto = 0f; string hueso = "";
                var apoyoPrevio = new Vector3[c.Apoyos.Count]; var plantado = new bool[c.Apoyos.Count];
                int cuadros = Mathf.CeilToInt(dur * 30f);
                for (int k = 0; k <= cuadros; k++)
                {
                    float t = k / 30f, metros = marcha ? vel * t : 0f;
                    c.Posar(clip, t, metros);
                    for (int i = 0; i < n; i++)
                    {
                        var q = c.Huesos[i].localRotation;
                        if (float.IsNaN(q.x)) { m.Mal("anim", clip + ": pose no finita"); return; }
                        maximo[i] = Mathf.Max(maximo[i], Quaternion.Angle(q, reposo[i]));
                        if (k > 0 && clip != SP.Vida.Clips.Morir && clip != SP.Vida.Clips.Dano && clip != SP.Vida.Clips.Atacar) { float g = Quaternion.Angle(q, previo[i]); if (g > salto) { salto = g; hueso = c.Huesos[i].name; } }
                        previo[i] = q;
                        if (k % 8 == 0 && largos[i] > 0.01f && clip != f.ClipPropio && c.Huesos[i].name.StartsWith("pata") && Mathf.Abs(c.Huesos[i].localPosition.magnitude - largos[i]) > largos[i] * 0.01f) { m.Mal("anim", clip + ": cambia el largo de " + c.Huesos[i].name); k = cuadros + 1; break; }
                    }
                    if (clip == SP.Vida.Clips.Morir) continue;
                    for (int i = 0; i < c.Apoyos.Count && i < Postura.MaxPies; i++)
                    {
                        var p = c.Apoyos[i].position - c.Raiz.position;
                        if (c.Apoyado[i])
                        {
                            floto = Mathf.Max(floto, p.y); hundio = Mathf.Max(hundio, -p.y);
                            if (marcha && plantado[i] && f.Esqueleto != Esqueleto.Cadena)
                            { var d = p - apoyoPrevio[i]; d.z += vel / 30f; d.y = 0f; patina += d.magnitude; base_ += vel / 30f; }
                        }
                        apoyoPrevio[i] = p; plantado[i] = c.Apoyado[i];
                    }
                }
                int mueven = maximo.Count(x => x >= 5f);
                if (mueven < minimo) m.Mal("anim", $"{clip}: solo {mueven} huesos se mueven 5 grados");
                if (floto > 0.031f) m.Mal("anim", $"{clip}: apoyo flota {floto * 100f:0.0} cm");
                if (hundio > 0.031f) m.Mal("anim", $"{clip}: apoyo se hunde {hundio * 100f:0.0} cm");
                if (base_ > 0.01f && patina / base_ > 0.10f) m.Mal("anim", $"{clip}: patina {100f * patina / base_:0}%");
                if (salto > 20.5f) m.Mal("anim", $"{clip}: salto de pose {salto:0} grados en {hueso}");
                if (clip == SP.Vida.Clips.Morir)
                {
                    c.Posar(clip, 2f, 0f);
                    float fondo = c.Caja_().min.y;
                    if (Mathf.Abs(fondo) > 0.05f) m.Mal("anim", $"morir: el cuerpo queda a {fondo * 100f:0} cm del piso");
                }
            }
            // posar es pura
            c.Posar(f.ClipPropio, 0.7f, 0f);
            var a = c.Huesos.Select(h => h.localRotation).ToArray();
            c.Posar(SP.Vida.Clips.Correr, 0.3f, 1.3f); c.Posar(f.ClipPropio, 0.7f, 0f);
            for (int i = 0; i < n; i++) if (Quaternion.Angle(a[i], c.Huesos[i].localRotation) > 0.05f) { m.Mal("anim", "Posar no es pura en " + c.Huesos[i].name); break; }
            var reloj = Stopwatch.StartNew();
            for (int i = 0; i < 100; i++) c.Posar(SP.Vida.Clips.Caminar, i * 0.033f, i * 0.02f);
            float ms = (float)reloj.Elapsed.TotalMilliseconds / 100f;
            if (ms > 0.25f) m.Mal("costo", $"posar {ms:0.000} ms");
        }

        // Desplazamiento de las puntas en el clip propio respecto de 'quieto' en el mismo instante (solo el gesto), dividido por el alto.
        static float[] Trayectoria(CuerpoAnimal c)
        {
            const int Puntos = 12;
            var v = new float[Muestras * Puntos * 3];
            var nombres = new List<string>();
            var lista = new Transform[Puntos];
            Transform H(params string[] n) { foreach (var x in n) { var t = c.Hueso(x); if (t != null) return t; } return null; }
            Transform P(Transform h) { if (h == null) return null; foreach (var p in c.Puntas) if (p.parent == h) return p; return h; }
            lista[0] = H("tronco", "cadera", "torax", "nucleo", "cabeza");
            lista[1] = P(H("cabeza", "manto"));
            lista[2] = H("mandibula", "br0_2", "cuello");
            lista[3] = P(H("cola4", "cola", "v6", "s12", "abdomen", "br1_4", "caudal"));
            for (int i = 0; i < 4; i++) lista[4 + i] = i < c.Apoyos.Count ? c.Apoyos[i] : i < c.Puntas.Count ? c.Puntas[c.Puntas.Count - 1 - i] : null;
            lista[8] = P(H("ala0_3", "brazo0_c", "brazo0_b", "aleta0", "antenaI", "orejaI", "br2_4", "s6", "trompa4"));
            lista[9] = P(H("ala1_3", "brazo1_c", "brazo1_b", "aleta1", "antenaD", "orejaD", "br5_4", "s9", "cuernos"));
            lista[10] = H("cuello2", "cuello1", "pecho", "columna2", "s3", "v3", "br3_1");
            lista[11] = H("cola2", "cola1", "cola", "aguijon3", "dorsal", "br4_3", "s10", "v5");
            for (int s = 0; s < Muestras; s++)
            {
                float t = s * 3.2f / Muestras;
                var quieto = new Vector3[Puntos]; var rq = new Quaternion[Puntos];
                c.Posar(SP.Vida.Clips.Quieto, t, 0f);
                for (int i = 0; i < Puntos; i++) if (lista[i] != null) { quieto[i] = c.Raiz.InverseTransformPoint(lista[i].position); rq[i] = lista[i].rotation; }
                c.Posar(c.Ficha.ClipPropio, t, 0f);
                for (int i = 0; i < Puntos; i++)
                    if (lista[i] != null)
                    {
                        var d = (c.Raiz.InverseTransformPoint(lista[i].position) - quieto[i]) / c.Ficha.Alto;
                        // el giro propio de la punta tambien cuenta (cabezas que niegan no mueven la punta)
                        var giro = lista[i].rotation * Quaternion.Inverse(rq[i]);
                        d += new Vector3(giro.x, giro.y, giro.z) * 0.35f;
                        v[(s * Puntos + i) * 3] = d.x; v[(s * Puntos + i) * 3 + 1] = d.y; v[(s * Puntos + i) * 3 + 2] = d.z;
                    }
            }
            return v;
        }

        public static float Parecido(float[] a, float[] b)
        {
            double ma = a.Average(), mb = b.Average(), ab = 0, aa = 0, bb = 0;
            for (int i = 0; i < a.Length; i++) { double x = a[i] - ma, y = b[i] - mb; ab += x * y; aa += x * x; bb += y * y; }
            return aa < 1e-9 || bb < 1e-9 ? 0f : (float)(ab / Math.Sqrt(aa * bb));
        }

        public static bool SinGesto(float[] a) { double s = 0; foreach (var x in a) s += x * x; return Math.Sqrt(s / a.Length) < 0.006; }

        // ------------------------------------------------------------- siluetas 64x64 normalizadas a la dimension mayor
        static void Siluetas(CuerpoAnimal c, Medida m, int desde)
        {
            var tris = new List<Vector3>();
            foreach (var r in c.Renderers)
            {
                var malla = r.GetComponent<MeshFilter>().sharedMesh;
                var v = malla.vertices; var mat = c.Raiz.worldToLocalMatrix * r.transform.localToWorldMatrix;
                foreach (var i in malla.triangles) tris.Add(mat.MultiplyPoint3x4(v[i]));
            }
            var min = tris[0]; var max = tris[0];
            foreach (var p in tris) { min = Vector3.Min(min, p); max = Vector3.Max(max, p); }
            var tam = max - min; float mayor = Mathf.Max(tam.x, Mathf.Max(tam.y, tam.z)); var centro = (min + max) * 0.5f;
            for (int vista = 0; vista < 3; vista++)
            {
                var mk = new ulong[Lado];
                for (int i = 0; i < tris.Count; i += 3)
                    Rasterizar(mk, Proy(tris[i]), Proy(tris[i + 1]), Proy(tris[i + 2]));
                m.Mascaras[desde + vista] = mk;
                Vector2 Proy(Vector3 p)
                {
                    var q = (p - centro) / mayor * (Lado - 2);
                    var uv = vista == 0 ? new Vector2(q.x, q.y) : vista == 1 ? new Vector2(q.z, q.y) : new Vector2(q.x, q.z);
                    return uv + new Vector2(Lado * 0.5f, Lado * 0.5f);
                }
            }
        }

        static float Borde(Vector2 a, Vector2 b, float x, float y) => (b.x - a.x) * (y - a.y) - (b.y - a.y) * (x - a.x);

        static void Rasterizar(ulong[] m, Vector2 a, Vector2 b, Vector2 c)
        {
            int x0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.x, b.x, c.x))), x1 = Mathf.Min(Lado - 1, Mathf.FloorToInt(Mathf.Max(a.x, b.x, c.x)));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.y, b.y, c.y))), y1 = Mathf.Min(Lado - 1, Mathf.FloorToInt(Mathf.Max(a.y, b.y, c.y)));
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    float px = x + 0.5f, py = y + 0.5f;
                    float d0 = Borde(a, b, px, py), d1 = Borde(b, c, px, py), d2 = Borde(c, a, px, py);
                    if ((d0 >= 0 && d1 >= 0 && d2 >= 0) || (d0 <= 0 && d1 <= 0 && d2 <= 0)) m[y] |= 1UL << x;
                }
        }

        static int Bits(ulong v) { int n = 0; while (v != 0) { v &= v - 1; n++; } return n; }
        static float Comun(ulong[] a, ulong[] b)
        {
            int i = 0, u = 0;
            for (int k = 0; k < a.Length; k++) { i += Bits(a[k] & b[k]); u += Bits(a[k] | b[k]); }
            return u == 0 ? 1f : (float)i / u;
        }

        // Se confunden si IoU > 0,80 en 2 de las 3 vistas, tanto quieto como a media zancada.
        public static bool MismaSilueta(Medida a, Medida b)
        {
            for (int pose = 0; pose < 6; pose += 3)
            {
                int n = 0;
                for (int v = 0; v < 3; v++) if (Comun(a.Mascaras[pose + v], b.Mascaras[pose + v]) > IoU) n++;
                if (n < 2) return false;
            }
            return true;
        }

        public static int ProporcionesDistintas(FichaAnimal a, FichaAnimal b)
        {
            int n = 0;
            for (int i = 0; i < Math.Max(a.Props.Length, b.Props.Length); i++)
            {
                float x = a.P(i), y = b.P(i), may = Mathf.Max(Mathf.Abs(x), Mathf.Abs(y));
                if (may > 0.001f && Mathf.Abs(x - y) / may >= DeltaProporcion - 0.0001f) n++;
            }
            return n;
        }

        public static int CasillasDistintas(FichaAnimal a, FichaAnimal b)
        {
            var x = a.Firma.Split('+'); var y = b.Firma.Split('+'); int n = 0;
            for (int i = 0; i < x.Length; i++) if (x[i] != y[i]) n++;
            return n;
        }

        static string Grupo(FichaAnimal f) => FamiliasAnimales.Por(f.Familia).Grupo;

        // Compara en orden de catalogo: el que se confunde con uno anterior aceptado es la variante.
        public static void Distinguir(List<Medida> medidas)
        {
            var aceptadas = new List<Medida>();
            var firmas = new Dictionary<string, string>(); var bases = new Dictionary<string, int>();
            foreach (var m in medidas)
            {
                var f = m.Ficha; int antes = m.Problemas.Count;
                if (firmas.TryGetValue(f.Firma, out var otro)) m.Mal("firma", "firma repetida con " + otro); else firmas[f.Firma] = f.Id;
                bases.TryGetValue(f.FirmaBase, out var veces); bases[f.FirmaBase] = veces + 1;
                if (veces >= 4) m.Mal("firma", "mas de 4 animales con " + f.FirmaBase);
                if (m.Propio != null && SinGesto(m.Propio)) m.Mal("clip", "el clip propio casi no se distingue de quieto");
                foreach (var o in aceptadas)
                {
                    bool familia = o.Ficha.Familia == f.Familia;
                    if (familia && CasillasDistintas(f, o.Ficha) < 2) m.Mal("firma", "difiere en menos de 2 casillas de " + o.Ficha.Id);
                    if (familia && ProporcionesDistintas(f, o.Ficha) < 2) m.Mal("proporcion", "menos de 2 proporciones a 15% de " + o.Ficha.Id);
                    if (m.Mascaras[0] != null && o.Mascaras[0] != null && MismaSilueta(m, o)) m.Mal("silueta", "misma silueta que " + o.Ficha.Id);
                    if (m.Propio != null && o.Propio != null && o.Ficha.Esqueleto == f.Esqueleto && Grupo(o.Ficha) == Grupo(f) && !SinGesto(m.Propio))
                    {
                        float r = Parecido(m.Propio, o.Propio);
                        if (r > Correlacion) m.Mal("clip", $"clip propio casi igual al de {o.Ficha.Id} (r={r:0.00})");
                    }
                }
                if (!m.Problemas.Skip(antes).Any(p => p.Key == "silueta" || p.Key == "proporcion" || p.Key == "clip" || p.Key == "firma")) aceptadas.Add(m);
            }
        }

        public static bool EsVariante(Medida m) => m.Problemas.Any(p => p.Key == "silueta" || p.Key == "proporcion" || p.Key == "clip" || p.Key == "firma" || p.Key == "error");

        static List<Medida> cache;
        public static List<Medida> Todas()
        {
            if (cache != null) return cache;
            FabricaAnimales.Recargar(); CuerpoAnimal.VaciarCache();
            var cat = FabricaAnimales.Cargar();
            cache = new List<Medida>();
            foreach (var f in cat.Todos) cache.Add(Medir(f));
            Distinguir(cache);
            return cache;
        }

        public static void Informe()
        {
            var args = Environment.GetCommandLineArgs(); int i = Array.IndexOf(args, "-vidafam");
            var fams = i >= 0 ? new HashSet<string>(args[i + 1].Split(',')) : null;
            var todas = Todas();
            var sb = new StringBuilder("id\tcategoria\tdetalle\n");
            foreach (var e in FabricaAnimales.Cargar().Errores) sb.Append("-\tlectura\t").Append(e).Append('\n');
            int ok = 0, variantes = 0;
            foreach (var m in todas)
            {
                if (EsVariante(m)) variantes++;
                if (m.Problemas.Count == 0) ok++;
                if (fams == null || fams.Contains(m.Ficha.Familia)) foreach (var p in m.Problemas) sb.Append(m.Ficha.Id).Append('\t').Append(p.Key).Append('\t').Append(p.Value).Append('\n');
            }
            Directory.CreateDirectory("Logs/vida");
            File.WriteAllText("Logs/vida/informe.tsv", sb.ToString());
            Debug.Log($"[VIDA] escritos {todas.Count} limpios {ok} variantes {variantes}");
        }
    }
}
