using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using SP.Vida;
using SP.Vida.Gente;
using Object = UnityEngine.Object;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        const string CarpetaCiv = "Assets/_Project/Scripts/Vida/Civiles/";
        const string ConteoCiv = "Assets/_Project/Resources/Vida/Civiles/conteo.txt";

        static IReadOnlyList<FichaCivil> Civiles { get { CargaCiviles.Vaciar(); return CargaCiviles.Catalogo.Todos; } }

        static string Juntar(List<string> mal) => mal.Count == 0 ? null : mal.Count + " fallas: " + string.Join(" | ", mal.Take(25));

        static void ConCivil(Action<FichaCivil, CuerpoCivil, List<string>> accion, List<string> mal)
        {
            var padre = new GameObject("vidaciv").transform;
            foreach (var f in Civiles)
            {
                try { var c = AnalisisCivil.Armar(f, padre); accion(f, c, mal); Object.DestroyImmediate(c.Raiz.gameObject); }
                catch (Exception e) { mal.Add(f.Id + ": " + e.Message); }
            }
            Object.DestroyImmediate(padre.gameObject);
        }

        [Coherencia("VIDA-CIV-INST")]
        static string VidaCivInst()
        {
            var mal = new List<string>(); var fabrica = new FabricaCiviles();
            var padre = new GameObject("inst").transform;
            foreach (var f in Civiles)
            {
                try { var go = fabrica.Crear(f.Id, Vector3.zero, Quaternion.identity, padre); if (go == null) mal.Add(f.Id + ": null"); else fabrica.Devolver(go); }
                catch (Exception e) { mal.Add(f.Id + ": " + e.Message); }
            }
            if (Civiles.Count == 0) mal.Add("catalogo vacio");
            Object.DestroyImmediate(padre.gameObject);
            return Juntar(mal);
        }

        [Coherencia("VIDA-CIV-POOL")]
        static string VidaCivPool()
        {
            var fabrica = new FabricaCiviles(); var padre = new GameObject("pool").transform; var lista = Civiles;
            if (lista.Count == 0) return "catalogo vacio";
            for (int i = 0; i < 200; i++) fabrica.Devolver(fabrica.Crear(lista[i % 4].Id, Vector3.zero, Quaternion.identity, padre));
            int hijos = padre.childCount; Object.DestroyImmediate(padre.gameObject);
            return hijos <= 4 ? null : "crecio a " + hijos;
        }

        [Coherencia("VIDA-CIV-MALLA")]   // ROSA, NORMALES, TOPE, PIVOTE
        static string VidaCivMalla()
        {
            var mal = new List<string>(); var materiales = new HashSet<Material>();
            ConCivil((f, c, m) =>
            {
                int tris = 0; var propios = new HashSet<Material>();
                foreach (var r in c.Raiz.GetComponentsInChildren<MeshRenderer>(true))
                {
                    if (r.sharedMaterial == null || r.sharedMaterial.shader == null || r.sharedMaterial.shader.name.Contains("InternalError")) m.Add(f.Id + ": material rosa");
                    propios.Add(r.sharedMaterial); materiales.Add(r.sharedMaterial);
                    var malla = r.GetComponent<MeshFilter>().sharedMesh;
                    if (r.gameObject.activeInHierarchy) tris += malla.triangles.Length / 3;
                    if (malla.normals.Any(n => float.IsNaN(n.x) || n.sqrMagnitude < 0.5f)) m.Add(f.Id + ": normal mala en " + malla.name);
                }
                if (tris < 1200 || tris > 3500) m.Add(f.Id + ": " + tris + " triangulos");
                if (propios.Count > 3) m.Add(f.Id + ": " + propios.Count + " materiales");
                var v = AnalisisCivil.Triangulos(c);
                float min = v.Min(t => Mathf.Min(t[0].y, t[1].y, t[2].y));
                if (min < -0.03f || min > 0.02f) m.Add(f.Id + ": pivote, punto mas bajo " + min.ToString("F3"));
                float cima = c.Raiz.InverseTransformPoint(c.Nodo(Hueso.Cabeza).TransformPoint(new Vector3(0f, c.HCabeza, 0f))).y;
                if (cima < f.Alto * 0.86f || cima > f.Alto * 1.08f) m.Add(f.Id + ": la coronilla queda a " + cima.ToString("F2") + " y el alto es " + f.Alto);
            }, mal);
            if (materiales.Count > 32) mal.Add(materiales.Count + " materiales compartidos");
            return Juntar(mal);
        }

        [Coherencia("VIDA-CIV-COLISION")]
        static string VidaCivColision()
        {
            var mal = new List<string>(); var fabrica = new FabricaCiviles(); var padre = new GameObject("col").transform;
            foreach (var f in Civiles)
            {
                var go = fabrica.Crear(f.Id, Vector3.zero, Quaternion.identity, padre);
                var col = go.GetComponentsInChildren<Collider>(true);
                if (col.Length != 1 || !(col[0] is CapsuleCollider)) mal.Add(f.Id + ": " + col.Length + " colisionadores");
                Object.DestroyImmediate(go);
            }
            Object.DestroyImmediate(padre.gameObject);
            return Juntar(mal);
        }

        [Coherencia("VIDA-CIV-ANIM")]
        static string VidaCivAnim()
        {
            var mal = new List<string>(); var padre = new GameObject("anim").transform;
            foreach (var f in Civiles) mal.AddRange(AnalisisCivil.Animacion(f, padre));
            Object.DestroyImmediate(padre.gameObject);
            return Juntar(mal);
        }

        [Coherencia("VIDA-CIV-COSTO")]
        static string VidaCivCosto()
        {
            var padre = new GameObject("costo").transform; var mal = new List<string>(); var lista = Civiles;
            var cuerpos = new List<CuerpoCivil>();
            foreach (var f in lista) Object.DestroyImmediate(AnalisisCivil.Armar(f, padre).Raiz.gameObject);   // calienta mallas
            var reloj = Stopwatch.StartNew();
            foreach (var f in lista) cuerpos.Add(AnalisisCivil.Armar(f, padre));
            double armar = reloj.Elapsed.TotalMilliseconds / Math.Max(1, lista.Count);
            reloj.Restart(); int n = 0;
            for (int i = 0; i < 100; i++) foreach (var c in cuerpos) { c.Posar(i % 2 == 0 ? Clips.Caminar : c.Ficha.ClipPropio, i / 30f, i * 0.05f); n++; }
            double posar = reloj.Elapsed.TotalMilliseconds / Math.Max(1, n);
            Object.DestroyImmediate(padre.gameObject);
            UnityEngine.Debug.Log($"[VIDA-CIV-COSTO] armar {armar:F2} ms, posar {posar:F4} ms");
            if (armar > 3.0) mal.Add("armar " + armar.ToString("F2") + " ms");
            if (posar > 0.03) mal.Add("posar " + posar.ToString("F4") + " ms");
            return Juntar(mal);
        }

        [Coherencia("VIDA-CIV-MVC")]
        static string VidaCivMvc()
        {
            var mal = new List<string>();
            void Escanear(string carpeta, params string[] prohibido)
            {
                foreach (var f in Directory.GetFiles(CarpetaCiv + carpeta, "*.cs", SearchOption.AllDirectories))
                {
                    var codigo = System.Text.RegularExpressions.Regex.Replace(File.ReadAllText(f), "//.*", "");
                    foreach (var p in prohibido) if (codigo.Contains(p)) mal.Add(Path.GetFileName(f) + " usa " + p);
                }
            }
            Escanear("Modelo", "UnityEngine", "CivilVida", "CuerpoCivil");
            Escanear("Vista", "CivilVida", "FabricaCiviles", "CargaCiviles", "SP.Combat", "SP.Ai", "SP.Zombis", "Physics.");
            return Juntar(mal);
        }

        [Coherencia("VIDA-CIV-FIRMA")]   // F, S, P, A contra todos; sin rejillas (maximo 8 por familia)
        static string VidaCivFirma()
        {
            var lista = Civiles; var mal = new List<string>();
            foreach (var g in lista.GroupBy(f => f.Familia)) if (g.Count() > 8) mal.Add(g.Key + ": " + g.Count() + " tipos");
            if (lista.Select(f => f.Codigo).Distinct().Count() != lista.Count) mal.Add("codigos repetidos");
            var v = AnalisisCivil.Variantes(lista, AnalisisCivil.MedirTodas(lista));
            foreach (var x in v) mal.Add(x.Key + " " + x.Value);
            UnityEngine.Debug.Log($"[VIDA-CIV-FIRMA] {lista.Count} escritos, {lista.Count - v.Count} distintos, {v.Count} variantes");
            foreach (var x in v) UnityEngine.Debug.Log("[VIDA-CIV-VARIANTE] " + x.Key + " " + x.Value);
            return Juntar(mal);
        }

        [Coherencia("VIDA-CIV-CONTROL")]   // un recolor, una escala x1,2 y un clon con un numero cambiado deben salir como variante
        static string VidaCivControl()
        {
            var mal = new List<string>(); var padre = new GameObject("control").transform;
            foreach (var g in Civiles.GroupBy(f => f.Familia))
            {
                var f = g.First(); var h = AnalisisCivil.Medir(f, padre);
                var clones = new[]
                {
                    f.Clonar(f.Id + "-recolor", colores: new[] { "8d5a3b", "22aa55", "aa2277", "ffffff", "101010" }),
                    f.Clonar(f.Id + "-escala", alto: f.Alto * 1.2f),
                    f.Clonar(f.Id + "-numero", proporcion: 4, factor: 1.3f)
                };
                foreach (var c in clones) if (AnalisisCivil.Conflicto(h, AnalisisCivil.Medir(c, padre)) == null) mal.Add(c.Id + " paso como tipo nuevo");
            }
            Object.DestroyImmediate(padre.gameObject);
            return Juntar(mal);
        }

        [Coherencia("VIDA-CIV-CONTEO")]
        static string VidaCivConteo()
        {
            var lista = Civiles;
            var v = AnalisisCivil.Variantes(lista, AnalisisCivil.MedirTodas(lista));
            var sb = new StringBuilder("# Escrito solo por VIDA-CIV-CONTEO -escribirConteo\n");
            sb.Append("escritos\t").Append(lista.Count).Append('\n').Append("distintos\t").Append(lista.Count - v.Count).Append('\n');
            foreach (var x in v.Keys.OrderBy(k => k)) sb.Append("variante\t").Append(x).Append('\n');
            string nuevo = sb.ToString();
            if (Environment.GetCommandLineArgs().Contains("-escribirConteo")) { File.WriteAllText(ConteoCiv, nuevo); return null; }
            string viejo = File.Exists(ConteoCiv) ? File.ReadAllText(ConteoCiv) : "";
            return viejo.Replace("\r", "") == nuevo ? null : "conteo.txt desactualizado: correr con -escribirConteo";
        }
    }
}
