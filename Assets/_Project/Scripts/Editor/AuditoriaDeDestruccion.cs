using System.Collections.Generic;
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
    // C2 (2026-12-14): auditoria de destruccion de TODAS las escenas jugables. "Todo destruible salvo los limites del mundo".
    // Clasifica cada collider solido no-trigger: destructible (ObstacleMarker con vida / Health propio / arbol-matorral de Terrain) o
    // EXCEPCION con motivo (limite del mundo, suelo base, terreno, sin arte). Todo lo demas es un HALLAZGO que debe quedar en 0.
    public static class AuditoriaDeDestruccion
    {
        public static readonly string[] Escenas =
        {
            "Assets/_Project/Scenes/SC_Operacion.unity", "Assets/_Project/Scenes/Operacion/SC_Operacion_Cuarteles.unity",
            "Assets/_Project/Scenes/Operacion/SC_Operacion_Ciudad.unity", "Assets/_Project/Scenes/Operacion/SC_Operacion_Ruta.unity",
            "Assets/_Project/Scenes/SC_Tutorial.unity", "Assets/_Project/Scenes/SC_Gameplay.unity",
            "Assets/_Project/Scenes/SC_Blockout_01.unity", "Assets/_Project/Scenes/SC_Blockout_02.unity", "Assets/_Project/Scenes/SC_Blockout_03.unity",
            "Assets/_Project/Scenes/SC_Blockout_04.unity", "Assets/_Project/Scenes/SC_Blockout_05.unity",
        };

        static readonly Regex Limite = new Regex(@"(limite|borde|bound|killzone|kill_zone|invisible|muro_?fisico|pared_?mapa|techo_?mapa|worldedge|cierre|compuerta|barrera_?mapa|perimetro_?mapa|contencion_?mapa|no_?pasar|fronter|techo_?invisible|colision_?borde)", RegexOptions.IgnoreCase);
        static readonly Regex SueloBase = new Regex(@"(^|_|/)(suelo|piso_?base|ground|terreno|terrain|plano_?base|calzada_?base|asfalto_?base|losa_?base|base_?mapa)", RegexOptions.IgnoreCase);

        public class Fila { public string escena, categoria, estado, motivo, muestra; public int n; }

        public static bool EsDestructible(Collider c)
        {
            var mk = c.GetComponentInParent<ObstacleMarker>();
            if (mk != null && mk.EsDestruible) return true;
            if (c.GetComponentInParent<SP.Combat.Health>() != null) return true;
            if (c.GetComponentInParent<SP.Actors.Soldier>() != null || c.GetComponentInParent<SP.Vehicles.Vehicle>() != null) return true;
            return false;
        }

        static string Ruta(Transform t) { var sb = new StringBuilder(t.name); for (var p = t.parent; p != null; p = p.parent) sb.Insert(0, p.name + "/"); return sb.ToString(); }

        // Devuelve (motivo de excepcion) o null si deberia ser destructible. Usa las MISMAS reglas que el juego (DestructibilidadDelNivel).
        public static string Excepcion(Collider c)
        {
            var lim = DestructibilidadDelNivel.LimiteODeSuelo(c);
            if (lim != null) return lim;
            bool conArte = c.GetComponentInChildren<Renderer>(true) != null || c.GetComponentInParent<Renderer>() != null;
            if (!conArte) return "colisionador sin arte (limite/guia)";
            if (Limite.IsMatch(Ruta(c.transform))) return "limite del mundo";
            if (DestructibilidadDelNivel.TieneLogicaPropia(c)) return "destruccion por logica propia (objetivo de mision)";
            return null;
        }

        public static int UltimosHallazgos { get; private set; }
        public static List<Fila> AuditarEscenaAbierta(string nombre, List<string> hallazgos)
        {
            var filas = new Dictionary<string, Fila>();
            foreach (var c in Object.FindObjectsByType<Collider>(FindObjectsInactive.Exclude))
            {
                if (c == null || c.isTrigger || !c.enabled) continue;
                if (c.GetComponentInParent<SP.Actors.Soldier>() != null) continue;
                string cat = Regex.Replace(c.transform.root == c.transform ? c.name : c.transform.root.name + "/" + Regex.Replace(c.name, @"[\d_]+$|\(\d+\)|\s+\d+$", ""), @"\s+", "");
                if (cat.Length > 60) cat = cat.Substring(0, 60);
                string estado, motivo = "";
                if (EsDestructible(c))
                {
                    // G1: casas/edificios con techo, muros de objetivo y celdas de la Operacion NO pueden ser destructibles (fuera de la mision, que los derriba con Demoler).
                    var pd = DestructibilidadDelNivel.PorDiseno(c);
                    if (pd != null && c.GetComponentInParent<SP.Operacion.TorreDestruible>() == null && c.GetComponentInParent<SP.Actors.Soldier>() == null && c.GetComponentInParent<SP.Vehicles.Vehicle>() == null)
                    { estado = "HALLAZGO"; motivo = "G1: debia ser indestructible (" + pd + ")"; hallazgos?.Add(nombre + " :: " + Ruta(c.transform) + " [G1]"); }
                    else estado = "destructible";
                }
                else
                {
                    var ex = Excepcion(c);
                    if (ex != null) { estado = "excepcion"; motivo = ex; }
                    else { estado = "HALLAZGO"; motivo = "solido con arte sin vida"; hallazgos?.Add(nombre + " :: " + Ruta(c.transform)); }
                }
                string clave = estado + "|" + motivo + "|" + cat;
                if (!filas.TryGetValue(clave, out var f)) filas[clave] = f = new Fila { escena = nombre, categoria = cat, estado = estado, motivo = motivo, muestra = Ruta(c.transform) };
                f.n++;
            }
            return filas.Values.OrderBy(f => f.estado).ThenByDescending(f => f.n).ToList();
        }

        [MenuItem("Strategic Point/Validacion/Auditar destruccion (todas las escenas)")]
        public static void Menu() { Debug.Log(Auditar(null)); }

        // dir != null: escribe csv + md. Reabre la escena activa original al terminar. No guarda nada.
        public static string Auditar(string dir)
        {
            string original = EditorSceneManager.GetActiveScene().path;
            var sb = new StringBuilder(); var csv = new StringBuilder("escena;categoria;estado;motivo;n;muestra\n");
            var hall = new List<string>(); int tot = 0, des = 0, exc = 0, hal = 0, convertidos = 0;
            sb.AppendLine("| Escena | Colliders solidos | Destructibles | Excepciones | HALLAZGOS |\n|---|---|---|---|---|");
            var porMotivo = new Dictionary<string, int>();
            foreach (var path in Escenas)
            {
                if (!File.Exists(path)) continue;
                EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                string nom = Path.GetFileNameWithoutExtension(path);
                int conv = SP.Presentation.DestructibilidadDelNivel.AplicarEnEditor();   // lo mismo que hace el juego al cargar la escena (no se guarda)
                convertidos += conv;
                var filas = AuditarEscenaAbierta(nom, hall);
                int t = filas.Sum(f => f.n), d = filas.Where(f => f.estado == "destructible").Sum(f => f.n), e = filas.Where(f => f.estado == "excepcion").Sum(f => f.n), h = filas.Where(f => f.estado == "HALLAZGO").Sum(f => f.n);
                tot += t; des += d; exc += e; hal += h;
                sb.AppendLine($"| {nom} | {t} | {d} | {e} | {h} |");
                foreach (var f in filas) { csv.AppendLine($"{f.escena};{f.categoria};{f.estado};{f.motivo};{f.n};{f.muestra}"); if (f.estado == "excepcion") { porMotivo.TryGetValue(nom + " :: " + f.motivo, out int k); porMotivo[nom + " :: " + f.motivo] = k + f.n; } }
            }
            UltimosHallazgos = hal;
            sb.AppendLine($"| TOTAL | {tot} | {des} | {exc} | {hal} |"); sb.AppendLine("Convertidos por la regla total al cargar (sin guardar): " + convertidos);
            sb.AppendLine("\nExcepciones por motivo:");
            foreach (var kv in porMotivo.OrderBy(k => k.Key)) sb.AppendLine($"- {kv.Key}: {kv.Value}");
            if (hall.Count > 0) { sb.AppendLine("\nHALLAZGOS (muestra):"); foreach (var h in hall.Take(60)) sb.AppendLine("- " + h); }
            if (!string.IsNullOrEmpty(original) && File.Exists(original)) EditorSceneManager.OpenScene(original, OpenSceneMode.Single);
            if (dir != null) { Directory.CreateDirectory(dir); File.WriteAllText(Path.Combine(dir, "destruccion_auditoria.csv"), csv.ToString(), new UTF8Encoding(true)); File.WriteAllText(Path.Combine(dir, "destruccion_auditoria.md"), sb.ToString(), new UTF8Encoding(true)); }
            return sb.ToString();
        }

        public static int ContarHallazgosEscenaAbierta() { var h = new List<string>(); AuditarEscenaAbierta("x", h); return h.Count; }
    }
}
