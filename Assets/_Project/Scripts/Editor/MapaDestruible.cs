using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Presentation;

namespace SP.EditorTools
{
    // G2 (2026-12-15): exporta, por escena, cada collider solido con su huella, categoria y estado REAL (la misma logica que el juego: DestructibilidadDelNivel.Aplicar
    // + AuditoriaDeDestruccion) a CSV, y renderiza bases cenitales para el script Python que dibuja los mapas verde/rojo. No guarda escenas.
    public static class MapaDestruible
    {
        static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        static readonly Regex RxArbol = new Regex(@"(arbol|tree|pino|palmera|cipres|eucalipto|tronco|copa)", RegexOptions.IgnoreCase);
        static readonly Regex RxArbusto = new Regex(@"(arbusto|matorral|seto|bush|hedge|planta|jardinera|maceta)", RegexOptions.IgnoreCase);
        static readonly Regex RxValla = new Regex(@"(valla|cerca|alambr|reja|fence|baranda|poste|jersey|barricada|saco|sandbag)", RegexOptions.IgnoreCase);
        static readonly Regex RxMuroPerim = new Regex(@"(perimetr|cerco|muro_ext|muro_borde|contencion)", RegexOptions.IgnoreCase);

        [MenuItem("Strategic Point/Validacion/Exportar mapa destructible (G2)")]
        public static void Menu() { Debug.Log(ExportarTodo(@"C:\_Proyectos privados\DV_C6_Consignas\_Bugs_2026-12-14\mapas\datos")); }

        static string Ruta(Transform t) { var sb = new StringBuilder(t.name); for (var p = t.parent; p != null; p = p.parent) sb.Insert(0, p.name + "/"); return sb.ToString(); }

        public static string Categoria(Collider c, string estado, string motivo)
        {
            if (c is TerrainCollider) return "terreno / limite del mundo";
            if (c.GetComponentInParent<SP.Vehicles.Vehicle>() != null) return "vehiculo";
            if (c.GetComponentInParent<SP.Operacion.TorreDestruible>() != null) return "torre";
            string n = c.name; string ruta = Ruta(c.transform);
            if (motivo != null)
            {
                if (motivo.Contains("logica propia")) return "objetivo / rampa con logica propia";
                if (motivo.Contains("terreno") || motivo.Contains("limite del mundo") || motivo.Contains("suelo base") || motivo.Contains("sin arte")) return "terreno / limite del mundo";
                if (motivo.Contains("perimetral")) return "mansion: muro perimetral";
                if (motivo.Contains("escalera") || motivo.Contains("losa")) return "mansion: escalera / losa base";
                if (motivo.Contains("casa")) return "casa / edificio con techo";
                if (motivo.Contains("celda")) return "celda y cercado";
                if (motivo.Contains("muro/porton")) return "muro de objetivo";
            }
            if (SP.Operacion.MansionGeometria.Dentro(c.bounds.center, 3f) && c.bounds.center.y < 30f) return "mansion: columna / tabique / mobiliario";
            if (n.StartsWith("Torre", System.StringComparison.OrdinalIgnoreCase) || ruta.IndexOf("/Torre_", System.StringComparison.OrdinalIgnoreCase) >= 0) return "torre";
            if (RxMuroPerim.IsMatch(ruta)) return "muro perimetral";
            if (RxArbol.IsMatch(ruta)) return "arbol / arbusto";
            if (RxArbusto.IsMatch(ruta)) return "arbol / arbusto";
            if (RxValla.IsMatch(ruta)) return "valla / cerca";
            if (n.StartsWith("Muro", System.StringComparison.OrdinalIgnoreCase) || n.StartsWith("Pared", System.StringComparison.OrdinalIgnoreCase)) return "muro (nivel)";
            if (DestructibilidadDelNivel.PorDiseno(c) != null) return "muro de objetivo";
            return "mobiliario / prop";
        }

        // Escribe filas de la(s) escena(s) abierta(s). Devuelve resumen.
        static string Volcar(string nombre, StringBuilder csv, Dictionary<string, int[]> cuenta)
        {
            int n = 0;
            foreach (var c in Object.FindObjectsByType<Collider>(FindObjectsInactive.Exclude))
            {
                if (c == null || c.isTrigger || !c.enabled) continue;
                if (c.GetComponentInParent<SP.Actors.Soldier>() != null) continue;
                if (c.GetComponentInParent<Fragmento>() != null) continue;
                string estado, motivo = null;
                if (AuditoriaDeDestruccion.EsDestructible(c))
                {
                    var pd = DestructibilidadDelNivel.PorDiseno(c);
                    if (pd != null && c.GetComponentInParent<SP.Operacion.TorreDestruible>() == null && c.GetComponentInParent<SP.Vehicles.Vehicle>() == null) { estado = "NO"; motivo = pd; }
                    else estado = "SI";
                }
                else
                {
                    var ex = AuditoriaDeDestruccion.Excepcion(c);
                    estado = "NO"; motivo = ex ?? "sin vida (hallazgo)";
                }
                string cat = Categoria(c, estado, motivo);
                var b = c.bounds;
                string poly = "";
                if (c is BoxCollider bc)
                {
                    var t = bc.transform; var s = bc.size; var ce = bc.center;
                    var pts = new List<string>();
                    foreach (var (sx, sz) in new[] { (-1, -1), (1, -1), (1, 1), (-1, 1) })
                    { var w = t.TransformPoint(ce + new Vector3(sx * s.x * 0.5f, 0, sz * s.z * 0.5f)); pts.Add(w.x.ToString("0.00", Inv) + ":" + w.z.ToString("0.00", Inv)); }
                    poly = string.Join("|", pts);
                }
                csv.AppendLine(string.Join(";", nombre, c.name.Replace(";", ","), Ruta(c.transform).Replace(";", ","), cat, estado, (motivo ?? "").Replace(";", ","),
                    b.min.x.ToString("0.00", Inv), b.min.y.ToString("0.00", Inv), b.min.z.ToString("0.00", Inv), b.max.x.ToString("0.00", Inv), b.max.y.ToString("0.00", Inv), b.max.z.ToString("0.00", Inv), poly));
                string key = nombre + "|" + cat;
                if (!cuenta.TryGetValue(key, out var a)) cuenta[key] = a = new int[2];
                a[estado == "SI" ? 0 : 1]++; n++;
            }
            return nombre + ": " + n;
        }

        // Camara ortografica cenital -> PNG. yTecho/yBase: planos de recorte (pisos de la mansion).
        public static string Capturar(string png, float cx, float cz, float mitad, int px, float yCam, float yBase)
        {
            var go = new GameObject("__mapacam"); var cam = go.AddComponent<Camera>();
            cam.orthographic = true; cam.orthographicSize = mitad; cam.transform.position = new Vector3(cx, yCam, cz); cam.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            cam.nearClipPlane = 0.1f; cam.farClipPlane = Mathf.Max(1f, yCam - yBase); cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.12f, 0.13f, 0.15f);
            cam.cullingMask = ~((1 << 5) | (1 << 8)); cam.allowMSAA = true;
            var rt = new RenderTexture(px, px, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
            cam.targetTexture = rt;
            var ambMode = RenderSettings.ambientMode; var ambLight = RenderSettings.ambientLight; var fog = RenderSettings.fog;
            RenderSettings.fog = false; RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.62f, 0.62f, 0.64f);
            cam.Render();
            RenderSettings.fog = fog; RenderSettings.ambientMode = ambMode; RenderSettings.ambientLight = ambLight;
            RenderTexture.active = rt; var tex = new Texture2D(px, px, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, px, px), 0, 0); tex.Apply();
            File.WriteAllBytes(png, tex.EncodeToPNG());
            RenderTexture.active = null; cam.targetTexture = null; rt.Release(); Object.DestroyImmediate(rt); Object.DestroyImmediate(tex); Object.DestroyImmediate(go);
            return png;
        }

        static void AbrirOperacion()
        {
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/SC_Operacion.unity", OpenSceneMode.Single);
            foreach (var s in new[] { "Cuarteles", "Ciudad", "Ruta" })
            { var p = "Assets/_Project/Scenes/Operacion/SC_Operacion_" + s + ".unity"; if (File.Exists(p)) EditorSceneManager.OpenScene(p, OpenSceneMode.Additive); }
            DestructibilidadDelNivel.AplicarEnEditor();
        }

        public static string ExportarTodo(string dir)
        {
            Directory.CreateDirectory(dir);
            string original = EditorSceneManager.GetActiveScene().path;
            var csv = new StringBuilder("escena;nombre;ruta;categoria;destructible;motivo;minx;miny;minz;maxx;maxy;maxz;poligono_xz\n");
            var cuenta = new Dictionary<string, int[]>(); var log = new StringBuilder();
            // Operacion
            AbrirOperacion();
            log.AppendLine(Volcar("Operacion", csv, cuenta));
            // limites de la Operacion: de las cajas no-terreno
            var bb = new Bounds(); bool primero = true;
            foreach (var c in Object.FindObjectsByType<Collider>(FindObjectsInactive.Exclude)) { if (c.isTrigger || c is TerrainCollider) continue; var b = c.bounds; if (Mathf.Max(b.size.x, b.size.z) > 400f) continue; if (primero) { bb = b; primero = false; } else bb.Encapsulate(b); }
            var terr = Terrain.activeTerrain; string tinfo = terr != null ? $"terreno pos={terr.transform.position} size={terr.terrainData.size}" : "sin terreno";
            log.AppendLine("Operacion bounds no-terreno: c=" + bb.center + " size=" + bb.size + " | " + tinfo);
            File.WriteAllText(Path.Combine(dir, "operacion_info.txt"), log.ToString());
            Capturar(Path.Combine(dir, "base_operacion.png"), 0f, 0f, 395f, 5120, 120f, -5f);
            // Mansion: pisos
            float cx = (SP.Operacion.MansionGeometria.X0 + SP.Operacion.MansionGeometria.X1) * 0.5f, cz = (SP.Operacion.MansionGeometria.Z0 + SP.Operacion.MansionGeometria.Z1) * 0.5f;
            Capturar(Path.Combine(dir, "base_mansion_techo.png"), cx, cz, 40f, 3000, 60f, -1f);
            Capturar(Path.Combine(dir, "base_mansion_p0.png"), cx, cz, 40f, 3000, 6.0f, -1f);
            Capturar(Path.Combine(dir, "base_mansion_p1.png"), cx, cz, 40f, 3000, 12.5f, 6.0f);
            Capturar(Path.Combine(dir, "base_mansion_p2.png"), cx, cz, 40f, 3000, 19.0f, 12.5f);
            Capturar(Path.Combine(dir, "base_mansion_azotea.png"), cx, cz, 40f, 3000, 28f, 19.0f);
            // Nivel 1
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/SC_Gameplay.unity", OpenSceneMode.Single);
            DestructibilidadDelNivel.AplicarEnEditor();
            var l1 = new StringBuilder(Volcar("Nivel1", csv, cuenta));
            PrepararYCapturar("Nivel1", dir, l1);
            File.AppendAllText(Path.Combine(dir, "operacion_info.txt"), l1 + "\n");
            // Tutorial
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/SC_Tutorial.unity", OpenSceneMode.Single);
            DestructibilidadDelNivel.AplicarEnEditor();
            var l2 = new StringBuilder(Volcar("Tutorial", csv, cuenta));
            PrepararYCapturar("Tutorial", dir, l2);
            File.AppendAllText(Path.Combine(dir, "operacion_info.txt"), l2 + "\n");
            File.WriteAllText(Path.Combine(dir, "colliders.csv"), csv.ToString(), new UTF8Encoding(true));
            var sb = new StringBuilder("escena|categoria|destructibles|indestructibles\n");
            foreach (var kv in cuenta.OrderBy(k => k.Key)) sb.AppendLine(kv.Key + "|" + kv.Value[0] + "|" + kv.Value[1]);
            File.WriteAllText(Path.Combine(dir, "conteos.txt"), sb.ToString());
            if (!string.IsNullOrEmpty(original) && File.Exists(original)) EditorSceneManager.OpenScene(original, OpenSceneMode.Single);
            return log + "\n" + sb;
        }

        static void PrepararYCapturar(string nombre, string dir, StringBuilder log)
        {
            var bb = new Bounds(); bool primero = true;
            foreach (var c in Object.FindObjectsByType<Collider>(FindObjectsInactive.Exclude)) { if (c.isTrigger || c is TerrainCollider) continue; var b = c.bounds; if (Mathf.Max(b.size.x, b.size.z) > 400f) continue; if (primero) { bb = b; primero = false; } else bb.Encapsulate(b); }
            var terr = Terrain.activeTerrain;
            log.Append(" | bounds c=" + bb.center + " size=" + bb.size + (terr != null ? " terreno pos=" + terr.transform.position + " size=" + terr.terrainData.size : ""));
            float mitad = Mathf.Ceil(Mathf.Max(bb.size.x, bb.size.z) * 0.55f / 5f) * 5f; mitad = Mathf.Max(mitad, 30f);
            Capturar(Path.Combine(dir, "base_" + nombre.ToLowerInvariant() + ".png"), bb.center.x, bb.center.z, mitad, 4096, 150f, -5f);
            log.Append(" | captura cx=" + bb.center.x + " cz=" + bb.center.z + " mitad=" + mitad);
        }
    }
}
