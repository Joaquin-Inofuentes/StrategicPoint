using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Presentation;
using SP.Operacion;

namespace SP.EditorTools
{
    // D2 (2026-12-15): regla de la mansion pedida por el usuario. Indestructible = muro perimetral (Casco) + escaleras + losas base + limites invisibles.
    // Todo lo demas dentro de la huella de la mansion debe ser destructible. Esta herramienta clasifica cada collider solido de la huella (con la regla
    // de runtime ya aplicada: DestructibilidadDelNivel.AplicarEnEditor) y devuelve las VIOLACIONES:
    //   (1) pieza de estructura (perimetro/escalera/losa) que resulta destructible  -> se podria romper el casco o la escalera.
    //   (2) pieza que NO es estructura, no es objetivo de mision y no es destructible -> deberia romperse.
    public static class AuditoriaDeMansion
    {
        static readonly Regex Num = new Regex(@"[\d_]+$|\(\d+\)|\s+\d+$");

        public class Fila { public string categoria, clase, motivo, muestra; public int n; }

        static string Ruta(Transform t) { var sb = new StringBuilder(t.name); for (var p = t.parent; p != null; p = p.parent) sb.Insert(0, p.name + "/"); return sb.ToString(); }

        // Debe llamarse con las escenas de la Operacion abiertas (Single SC_Operacion + Additive Cuarteles/Ciudad/Ruta) o en Play.
        public static List<Fila> Clasificar(List<string> violaciones)
        {
            var filas = new Dictionary<string, Fila>();
            foreach (var c in Object.FindObjectsByType<Collider>(FindObjectsInactive.Exclude))
            {
                if (c == null || c.isTrigger || !c.enabled) continue;
                if (c.GetComponentInParent<SP.Actors.Soldier>() != null || c.GetComponentInParent<SP.Vehicles.Vehicle>() != null) continue;
                var b = c.bounds;
                if (!MansionGeometria.Dentro(b.center, 3f) || b.center.y > 30f) continue;
                string estr = DestructibilidadDelNivel.EstructuraDeMansion(c);
                bool des = AuditoriaDeDestruccion.EsDestructible(c);
                string clase, motivo = "";
                if (estr != null)
                {
                    clase = des ? "VIOLACION: estructura destructible" : "indestructible"; motivo = estr;
                    if (des) violaciones?.Add("estructura destructible :: " + Ruta(c.transform));
                }
                else if (des) clase = "destructible";
                else
                {
                    var ex = AuditoriaDeDestruccion.Excepcion(c);
                    if (ex == "destruccion por logica propia (objetivo de mision)") { clase = "objetivo de mision (logica propia)"; motivo = ex; }
                    else if (ex != null) { clase = "indestructible"; motivo = ex; }
                    else { clase = "VIOLACION: deberia romperse"; motivo = "solido con arte sin vida"; violaciones?.Add("no destructible :: " + Ruta(c.transform)); }
                }
                string cat = Num.Replace(c.name, "");
                string clave = clase + "|" + motivo + "|" + cat;
                if (!filas.TryGetValue(clave, out var f)) filas[clave] = f = new Fila { categoria = cat, clase = clase, motivo = motivo, muestra = Ruta(c.transform) };
                f.n++;
            }
            return filas.Values.OrderBy(f => f.clase).ThenByDescending(f => f.n).ToList();
        }

        // Azotea sin salida al vacio: a cada metro del perimetro y a 3 alturas por encima del parapeto, un rayo desde 1,5 m afuera hacia adentro tiene que
        // chocar con un collider (el parapeto de 1,2 m solo no alcanza: TryVault lo trepa). Devuelve los huecos.
        public static int AzoteaAbiertos(List<string> huecos = null)
        {
            float yBase = MansionGeometria.Nivel(3) + MansionGeometria.Parapeto;
            int abiertos = 0;
            // Sin consultas de fisica (en una escena recien abierta el motor aun no las registro): se prueba contra los bounds de los colliders solidos altos.
            var altos = new List<Collider>();
            foreach (var c in Object.FindObjectsByType<Collider>(FindObjectsInactive.Exclude))
                if (c != null && c.enabled && !c.isTrigger && MansionGeometria.Dentro(c.transform.position, 3f) && c.transform.position.y > yBase - 1f) altos.Add(c);
            bool Cubierto(Vector3 p) { foreach (var c in altos) { if (c is BoxCollider bc) { var l = c.transform.InverseTransformPoint(p) - bc.center; if (Mathf.Abs(l.x) <= bc.size.x * 0.5f && Mathf.Abs(l.y) <= bc.size.y * 0.5f && Mathf.Abs(l.z) <= bc.size.z * 0.5f) return true; } else if (c.bounds.Contains(p)) return true; } return false; }
            void Lado(string n, Vector3 inicio, Vector3 paso, int cantidad, Vector3 haciaAdentro)
            {
                for (int i = 0; i <= cantidad; i++)
                    foreach (float h in new[] { 0.5f, 2f, 4f })
                    {
                        var o = inicio + paso * i + haciaAdentro * (MansionGeometria.Muro * 0.5f); o.y = yBase + h;
                        if (!Cubierto(o)) { abiertos++; huecos?.Add($"{n} i={i} h={h}"); }
                    }
            }
            float x0 = MansionGeometria.X0, x1 = MansionGeometria.X1, z0 = MansionGeometria.Z0, z1 = MansionGeometria.Z1;
            Lado("Sur", new Vector3(x0, 0, z0), Vector3.right, (int)(x1 - x0), Vector3.forward);
            Lado("Norte", new Vector3(x0, 0, z1), Vector3.right, (int)(x1 - x0), Vector3.back);
            Lado("Oeste", new Vector3(x0, 0, z0), Vector3.forward, (int)(z1 - z0), Vector3.right);
            Lado("Este", new Vector3(x1, 0, z0), Vector3.forward, (int)(z1 - z0), Vector3.left);
            return abiertos;
        }

        public static int UltimasViolaciones { get; private set; }
        public static int UltimosAbiertosAzotea { get; private set; }
        public static List<string> UltimosHuecosAzotea { get; private set; } = new List<string>();

        public static string Informe(out int violaciones)
        {
            var vio = new List<string>();
            DestructibilidadDelNivel.AplicarEnEditor();
            var filas = Clasificar(vio);
            violaciones = vio.Count; UltimasViolaciones = violaciones;
            var sb = new StringBuilder();
            sb.AppendLine("| Clase | Motivo | Categoria | Cantidad | Ejemplo |\n|---|---|---|---|---|");
            foreach (var f in filas) sb.AppendLine($"| {f.clase} | {f.motivo} | {f.categoria} | {f.n} | {f.muestra} |");
            sb.AppendLine($"\nTotal colliders en la huella: {filas.Sum(f => f.n)}; destructibles: {filas.Where(f => f.clase == "destructible").Sum(f => f.n)}; indestructibles (perimetro/escalera/losa/limite): {filas.Where(f => f.clase == "indestructible").Sum(f => f.n)}; objetivos de mision: {filas.Where(f => f.clase.StartsWith("objetivo")).Sum(f => f.n)}; VIOLACIONES: {violaciones}");
            foreach (var v in vio.Take(40)) sb.AppendLine("- " + v);
            return sb.ToString();
        }

        // Abre la Operacion completa (sin guardar) y escribe la tabla.
        [MenuItem("Strategic Point/Validacion/Auditar mansion (regla D2)")]
        public static void Menu() { Debug.Log(AbrirYAuditar(null, out _)); }

        public static string AbrirYAuditar(string dirSalida, out int violaciones)
        {
            string original = EditorSceneManager.GetActiveScene().path;
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/SC_Operacion.unity", OpenSceneMode.Single);
            foreach (var p in new[] { "Cuarteles", "Ciudad", "Ruta" })
                EditorSceneManager.OpenScene("Assets/_Project/Scenes/Operacion/SC_Operacion_" + p + ".unity", OpenSceneMode.Additive);
            string md = Informe(out violaciones);
            UltimosHuecosAzotea = new List<string>(); UltimosAbiertosAzotea = AzoteaAbiertos(UltimosHuecosAzotea);
            if (dirSalida != null) { Directory.CreateDirectory(dirSalida); File.WriteAllText(Path.Combine(dirSalida, "mansion_destruccion.md"), "# Mansion: destructibilidad (regla D2)\n\n" + md, new UTF8Encoding(true)); }
            if (!string.IsNullOrEmpty(original) && File.Exists(original)) EditorSceneManager.OpenScene(original, OpenSceneMode.Single);
            return md;
        }
    }
}
