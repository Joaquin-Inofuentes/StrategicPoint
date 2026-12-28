using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using SP.Vida;
using SP.Vida.Plaga;
using SP.Zombis;
using UnityEditor;
using UnityEngine;

namespace SP.EditorTools
{
    // VIDA-ZOM-*: calidad en edicion de la plaga (PLAN_FASE_VIDA §4 y §5). Lo que no se ve en Play no cuenta: esto solo filtra.
    public static partial class ChecksCoherencia
    {
        const string VzDocs = "Docs/FASE_VIDA/zombis/";
        static readonly CultureInfo VzInv = CultureInfo.InvariantCulture;
        static IReadOnlyList<FichaZombi> VzFichas => FabricaZombi.Fichas.Todos;

        static CuerpoPlaga VzArmar(FichaZombi f, out GameObject raiz)
        {
            raiz = new GameObject("vz");
            return (CuerpoPlaga)FabricaZombi.Actual.Armar(f, raiz.transform);
        }

        // ---------------------------------------------------------------- catalogo y cuerpos
        // El numero sale de las fichas leidas y queda escrito: con un catalogo vacio o a medias, falla.
        [Coherencia("VIDA-ZOM-CONTEO")]
        static List<string> VzConteo()
        {
            var mal = new List<string>();
            int total = VzFichas.Count, distintos = VzFichas.Select(f => f.Entrega + "+" + f.Efecto).Distinct().Count();
            if (total < 60) mal.Add($"{total} fichas (van 60)");
            if (distintos < 50) mal.Add($"{distintos} ataques distintos (el pedido son 50)");
            foreach (var g in VzFichas.GroupBy(f => f.Nombre).Where(g => g.Count() > 1)) mal.Add("nombre repetido " + g.Key);
            var delBestiario = new HashSet<string>(SP.Bestiario.CatalogoDeEnemigos.Todos.Select(e => e.Nombre), StringComparer.OrdinalIgnoreCase);
            foreach (var f in VzFichas) if (delBestiario.Contains(f.Nombre)) mal.Add($"{f.Codigo}: '{f.Nombre}' ya es un enemigo del bestiario");
            Directory.CreateDirectory("Assets/_Project/Resources/Vida/Zombis");
            var texto = $"fichas {total}\nataques_distintos {distintos}\n";
            const string ruta = "Assets/_Project/Resources/Vida/Zombis/conteo.txt";
            if (!File.Exists(ruta) || File.ReadAllText(ruta) != texto) File.WriteAllText(ruta, texto);
            return mal;
        }

        [Coherencia("VIDA-ZOM-FICHAS")]
        static List<string> VzCatalogo()
        {
            var mal = new List<string>();
            foreach (var g in VzFichas.GroupBy(f => f.Codigo).Where(g => g.Count() > 1)) mal.Add("codigo repetido " + g.Key);
            foreach (var g in VzFichas.GroupBy(f => f.Ataque).Where(g => g.Count() > 1)) mal.Add("ataque repetido " + g.Key);
            foreach (var g in VzFichas.GroupBy(f => f.Entrega + "+" + f.Efecto).Where(g => g.Count() > 1)) mal.Add("entrega+efecto repetido " + g.Key);
            foreach (var g in VzFichas.GroupBy(f => f.Firma).Where(g => g.Count() > 1)) mal.Add("firma repetida " + g.Key);
            foreach (var g in VzFichas.GroupBy(f => f.Familia).Where(g => g.Count() > 8)) mal.Add("familia con mas de 8 " + g.Key);
            foreach (var f in VzFichas)
            {
                int largo = f.Esqueleto == Esqueleto.Cadena ? 4 : 8;
                if (f.Proporciones.Count != largo) mal.Add($"{f.Id}: {f.Proporciones.Count} proporciones (van {largo})");
                if (Array.IndexOf(Clips.Base, f.ClipPropio) >= 0) mal.Add(f.Id + ": clip propio repite uno base");
            }
            return mal;
        }

        static int VzTriangulos(GameObject go) => go.GetComponentsInChildren<MeshFilter>().Sum(m => m.sharedMesh == null ? 0 : (int)(m.sharedMesh.GetIndexCount(0) / 3));

        [Coherencia("VIDA-ZOM-MALLAS")]
        static List<string> VzMallas()
        {
            var mal = new List<string>();
            var informe = new StringBuilder("id\ttriangulos\tmateriales\thuesos\n");
            var materiales = new HashSet<Material>();
            foreach (var f in VzFichas)
            {
                var c = VzArmar(f, out var raiz);
                int tris = VzTriangulos(raiz);
                var mats = raiz.GetComponentsInChildren<MeshRenderer>().Select(r => r.sharedMaterial).Distinct().ToList();
                materiales.UnionWith(mats);
                informe.AppendLine($"{f.Id}\t{tris}\t{mats.Count}\t{c.Huesos.Count}");
                if (tris < 500 || tris > 8000) mal.Add($"{f.Id}: {tris} triangulos");
                foreach (var r in raiz.GetComponentsInChildren<MeshRenderer>())
                {
                    if (r.sharedMaterial == null || r.sharedMaterial.shader.name.Contains("Error")) mal.Add(f.Id + ": material roto");
                    var m = r.GetComponent<MeshFilter>().sharedMesh;
                    if (m.normals.Any(n => !float.IsFinite(n.x) || n.sqrMagnitude < 0.5f)) mal.Add(f.Id + ": normales malas");
                }
                if (raiz.GetComponentsInChildren<Collider>().Length > 0) mal.Add(f.Id + ": la vista trae colisiones");
                UnityEngine.Object.DestroyImmediate(raiz);
            }
            if (materiales.Count > 64) mal.Add($"{materiales.Count} materiales compartidos (tope 64)");
            informe.AppendLine($"# materiales compartidos: {materiales.Count}");
            Directory.CreateDirectory(VzDocs); File.WriteAllText(VzDocs + "mallas.tsv", informe.ToString());
            return mal;
        }

        [Coherencia("VIDA-ZOM-ANIM")]
        static List<string> VzAnim()
        {
            var mal = new List<string>();
            foreach (var f in VzFichas)
            {
                var c = VzArmar(f, out var raiz);
                int minimo = f.Esqueleto == Esqueleto.Cadena ? 2 : 3;
                c.Posar(Clips.Quieto, 0f, 0f);
                var largos = c.Huesos.Select(h => h.localPosition.magnitude).ToArray();
                foreach (var clip in c.Clips)
                {
                    var rot0 = new Quaternion[c.Huesos.Count];
                    var movidos = new bool[c.Huesos.Count];
                    float dur = c.Duracion(clip); if (dur <= 0f) dur = 2.4f;
                    bool fino = true, firme = true;
                    for (int k = 0; k < 16; k++)
                    {
                        float t = dur * k / 15f;
                        c.Posar(clip, t, t * f.Velocidad);
                        for (int i = 0; i < c.Huesos.Count; i++)
                        {
                            var h = c.Huesos[i];
                            var p = h.position;
                            if (!float.IsFinite(p.x) || !float.IsFinite(p.y) || !float.IsFinite(p.z)) fino = false;
                            if (k == 0) rot0[i] = h.localRotation; else if (Quaternion.Angle(rot0[i], h.localRotation) >= 5f) movidos[i] = true;
                            bool raizDeCadera = h == c.Cadera;
                            if (!raizDeCadera && largos[i] > 0.01f && h.parent != null && !h.name.StartsWith("Humo") && Mathf.Abs(h.localPosition.magnitude - largos[i]) > largos[i] * 0.02f) firme = false;
                        }
                        if ((clip == Clips.Quieto || clip == Clips.Caminar || clip == Clips.Correr) && f.Esqueleto != Esqueleto.Cadena)
                            foreach (var a in c.Apoyos) if (a.position.y - c.AltoDePie < -0.035f) { mal.Add($"{f.Id} {clip}: pie bajo el piso {a.position.y - c.AltoDePie:0.00}"); k = 99; break; }
                    }
                    if (!fino) mal.Add($"{f.Id} {clip}: pose no finita");
                    if (!firme) mal.Add($"{f.Id} {clip}: un hueso cambia de largo");
                    if (movidos.Count(x => x) < minimo) mal.Add($"{f.Id} {clip}: mueve {movidos.Count(x => x)} huesos");
                }
                // Misma entrada, misma pose.
                c.Posar(f.ClipPropio, 0.37f, 0f); var a1 = c.Huesos.Select(h => h.position).ToArray();
                c.Posar(Clips.Correr, 0.9f, 2f); c.Posar(f.ClipPropio, 0.37f, 0f);
                for (int i = 0; i < a1.Length; i++) if ((a1[i] - c.Huesos[i].position).sqrMagnitude > 1e-6f) { mal.Add(f.Id + ": Posar no es puro"); break; }
                UnityEngine.Object.DestroyImmediate(raiz);
            }
            return mal;
        }

        // ---------------------------------------------------------------- distincion (§4)
        // Mascara 64x64 de la silueta en una vista (0 frente, 1 perfil, 2 planta), normalizada a la dimension mayor.
        static bool[] VzMascara(GameObject go, int vista)
        {
            var tris = new List<Vector2>();
            foreach (var mf in go.GetComponentsInChildren<MeshFilter>())
            {
                var v = mf.sharedMesh.vertices; var t = mf.sharedMesh.triangles;
                for (int i = 0; i < t.Length; i++)
                {
                    var p = mf.transform.TransformPoint(v[t[i]]);
                    tris.Add(vista == 0 ? new Vector2(p.x, p.y) : vista == 1 ? new Vector2(p.z, p.y) : new Vector2(p.x, p.z));
                }
            }
            Vector2 min = tris[0], max = tris[0];
            foreach (var p in tris) { min = Vector2.Min(min, p); max = Vector2.Max(max, p); }
            float lado = Mathf.Max(max.x - min.x, max.y - min.y);
            var centro = (min + max) * 0.5f;
            var m = new bool[64 * 64];
            for (int i = 0; i < tris.Count; i += 3)
            {
                Vector2 a = (tris[i] - centro) / lado * 63f + new Vector2(31.5f, 31.5f), b = (tris[i + 1] - centro) / lado * 63f + new Vector2(31.5f, 31.5f), c = (tris[i + 2] - centro) / lado * 63f + new Vector2(31.5f, 31.5f);
                float area = (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
                if (Mathf.Abs(area) < 1e-6f) continue;
                int x0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.x, b.x, c.x))), x1 = Mathf.Min(63, Mathf.CeilToInt(Mathf.Max(a.x, b.x, c.x)));
                int y0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.y, b.y, c.y))), y1 = Mathf.Min(63, Mathf.CeilToInt(Mathf.Max(a.y, b.y, c.y)));
                for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++)
                    {
                        float w0 = ((b.x - x) * (c.y - y) - (b.y - y) * (c.x - x)) / area, w1 = ((c.x - x) * (a.y - y) - (c.y - y) * (a.x - x)) / area;
                        if (w0 >= -0.01f && w1 >= -0.01f && w0 + w1 <= 1.01f) m[y * 64 + x] = true;
                    }
            }
            return m;
        }

        static bool[][] VzSilueta(GameObject raiz, CuerpoPlaga c)
        {
            var r = new bool[6][];
            for (int pose = 0; pose < 2; pose++)
            {
                if (pose == 0) c.Posar(Clips.Quieto, 0f, 0f); else c.Posar(Clips.Caminar, 0f, c.Zancada * 0.5f);
                for (int v = 0; v < 3; v++) r[pose * 3 + v] = VzMascara(raiz, v);
            }
            return r;
        }

        static float VzIoU(bool[] a, bool[] b)
        {
            int y = 0, o = 0;
            for (int i = 0; i < a.Length; i++) { if (a[i] && b[i]) y++; if (a[i] || b[i]) o++; }
            return o == 0 ? 1f : y / (float)o;
        }

        static bool VzSeConfunden(bool[][] a, bool[][] b)
        {
            int vistas = 0;
            for (int v = 0; v < 3; v++) if ((VzIoU(a[v], b[v]) + VzIoU(a[v + 3], b[v + 3])) * 0.5f > 0.80f) vistas++;
            return vistas >= 2;
        }

        static int VzProporcionesDistintas(IReadOnlyList<float> a, IReadOnlyList<float> b)
        {
            int n = 0;
            for (int i = 0; i < a.Count; i++) if (Mathf.Abs(a[i] - b[i]) >= 0.15f * Mathf.Max(0.01f, Mathf.Min(Mathf.Abs(a[i]), Mathf.Abs(b[i])))) n++;
            return n;
        }

        // Trayectorias normalizadas de las puntas en el clip propio (16 muestras).
        static float[] VzTrayectoria(CuerpoPlaga c, FichaZombi f)
        {
            var puntas = new List<Transform> { c.Cabeza };
            puntas.AddRange(c.Apoyos.Take(2));
            puntas.AddRange(c.Huesos.Where(h => h.name.StartsWith("Brazo") && h.name.EndsWith("_Pie")));
            while (puntas.Count < 5) puntas.Add(c.Cadera);
            var r = new List<float>();
            foreach (var p in puntas.Take(5))
            {
                var pts = new Vector3[16];
                for (int k = 0; k < 16; k++) { c.Posar(f.ClipPropio, k * 0.16f, 0f); pts[k] = p.position / c.Alto; }
                var media = pts.Aggregate(Vector3.zero, (s, x) => s + x) / 16f;
                foreach (var q in pts) { var d = q - media; r.Add(d.x); r.Add(d.y); r.Add(d.z); }
            }
            return r.ToArray();
        }

        static float VzCorrelacion(float[] a, float[] b)
        {
            double ab = 0, aa = 0, bb = 0;
            for (int i = 0; i < a.Length; i++) { ab += a[i] * b[i]; aa += a[i] * a[i]; bb += b[i] * b[i]; }
            return aa < 1e-9 || bb < 1e-9 ? 1f : (float)(ab / Math.Sqrt(aa * bb));
        }

        [Coherencia("VIDA-ZOM-DISTINTOS")]
        static List<string> VzDistintos()
        {
            var mal = new List<string>();
            var fichas = VzFichas;
            var sil = new List<bool[][]>(); var tray = new List<float[]>();
            foreach (var f in fichas)
            {
                var c = VzArmar(f, out var raiz);
                sil.Add(VzSilueta(raiz, c)); tray.Add(VzTrayectoria(c, f));
                UnityEngine.Object.DestroyImmediate(raiz);
            }
            float peorS = 0f;
            for (int i = 0; i < fichas.Count; i++)
                for (int j = i + 1; j < fichas.Count; j++)
                {
                    var a = fichas[i]; var b = fichas[j];
                    if (VzSeConfunden(sil[i], sil[j])) mal.Add($"silueta: {a.Id} ~ {b.Id}");
                    if (a.Familia == b.Familia)
                    {
                        if (a.Esqueleto == b.Esqueleto && VzProporcionesDistintas(a.Proporciones, b.Proporciones) < 2) mal.Add($"proporciones: {a.Id} ~ {b.Id}");
                        var x = a.Firma.Split('+'); var y = b.Firma.Split('+');
                        if (x.Where((s, k) => k >= y.Length || s != y[k]).Count() < 2) mal.Add($"firma: {a.Id} ~ {b.Id}");
                    }
                    if (a.Esqueleto == b.Esqueleto)
                    {
                        float co = VzCorrelacion(tray[i], tray[j]);
                        if (co >= 0.85f) mal.Add($"animacion: {a.Id} ~ {b.Id} ({co:0.00})");
                    }
                }
            return mal;
        }

        // Cada familia: un recolor, una escala x1,2 y un clon con un numero cambiado deben salir como variante.
        [Coherencia("VIDA-ZOM-CONTROL")]
        static List<string> VzControl()
        {
            var mal = new List<string>();
            foreach (var f in VzFichas.GroupBy(x => x.Familia).Select(g => g.First()))
            {
                var c = VzArmar(f, out var raiz); var original = VzSilueta(raiz, c);
                foreach (var r in raiz.GetComponentsInChildren<MeshRenderer>()) r.sharedMaterial = SP.Enemigos.KitDeEnemigo.Material("plaga_control", Color.magenta);
                if (!VzSeConfunden(original, VzSilueta(raiz, c))) mal.Add(f.Id + ": un recolor pasa como distinto");
                raiz.transform.localScale = Vector3.one * 1.2f;
                if (!VzSeConfunden(original, VzSilueta(raiz, c))) mal.Add(f.Id + ": una escala pasa como distinta");
                UnityEngine.Object.DestroyImmediate(raiz);
                // Duplicado plantado con geometria de verdad (todas las proporciones 3 % mas grandes): el detector tiene que cazarlo.
                var copia = VzFicha(f, f.Proporciones.Select(x => x * 1.03f));
                var cc = VzArmar(copia, out var otra);
                if (!VzSeConfunden(original, VzSilueta(otra, cc))) mal.Add(f.Id + ": un casi duplicado pasa como distinto (umbral flojo)");
                UnityEngine.Object.DestroyImmediate(otra);
                // Y al reves: uno de otro esqueleto no puede confundirse.
                var distinto = VzFichas.First(x => x.Esqueleto != f.Esqueleto);
                var cd = VzArmar(distinto, out var ajena);
                if (VzSeConfunden(original, VzSilueta(ajena, cd))) mal.Add($"{f.Id} ~ {distinto.Id}: el detector confunde esqueletos distintos");
                UnityEngine.Object.DestroyImmediate(ajena);
            }
            return mal;
        }

        static FichaZombi VzFicha(FichaZombi f, IEnumerable<float> proporciones) => FichaZombi.Leer(string.Join("|", f.Id, f.Codigo, f.Nombre,
            f.Ataque.ToString(VzInv), f.Esqueleto.ToString(), f.Alto.ToString(VzInv), string.Join(";", proporciones.Select(x => x.ToString(VzInv))), f.Firma, f.ClipPropio,
            f.Vida.ToString(VzInv), f.Velocidad.ToString(VzInv), f.Dano.ToString(VzInv), f.Contra.ToString(), f.Rasgo, f.ComoGanarle), f.Familia);

        [Coherencia("VIDA-ZOM-MVC")]
        static List<string> VzMvc()
        {
            var mal = new List<string>();
            const string raiz = "Assets/_Project/Scripts/Vida/Zombis/";
            foreach (var a in Directory.GetFiles(raiz + "Modelo", "*.cs", SearchOption.AllDirectories))
                if (File.ReadAllText(a).Contains("using UnityEngine")) mal.Add("el modelo usa Unity: " + a);
            foreach (var a in Directory.GetFiles(raiz + "Vista", "*.cs", SearchOption.AllDirectories))
            {
                var t = File.ReadAllText(a);
                foreach (var no in new[] { "SP.Combat", "SP.Ai", "SP.Zombis", "Physics.", "ZombiVida", "CampoDeEfectos", "AtaqueZombi" })
                    if (t.Contains(no)) mal.Add($"la vista usa {no}: {Path.GetFileName(a)}");
            }
            return mal;
        }
    }
}
