using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Presentation;
using SP.Zombis;

namespace SP.EditorTools
{
    // Interiores (sub35): recorre una escena, encuentra cada pieza que hace de techo sobre un lugar donde se puede estar parado, pone un soldado
    // imaginario debajo con la camara arriba y anota si el sistema (ControladorDeInteriores) la deja de dibujar y si la devuelve al salir.
    // Lo usan las pruebas COH-INT y el inventario del informe:  -executeMethod SP.EditorTools.InventarioDeInteriores.Escribir
    public static class InventarioDeInteriores
    {
        public struct Lugar
        {
            public string Escena, Nombre, Grupo, Como, Falla;   // Como: registrado | detectado | NO SE OCULTA
            public Vector3 Pies; public float Altura, Ancho, Largo; public bool ConChoque;
        }

        public const float AlturaMinima = 1.9f, AlturaMaxima = 14f, LadoMinimo = 2f;

        public static string[] EscenasDeLaBuild() => EditorBuildSettings.scenes.Where(e => e.enabled).Select(e => e.path).ToArray();

        static bool EsCandidato(MeshRenderer r)
        {
            if (r == null || !r.enabled || !r.gameObject.activeInHierarchy) return false;
            var b = r.bounds; var s = b.size;
            if (s.x < LadoMinimo || s.z < LadoMinimo || s.x > Interiores.LadoMaximo || s.z > Interiores.LadoMaximo) return false;   // mas de 60 m de lado es paisaje, no techo
            if (s.y > 0.6f * Mathf.Min(s.x, s.z)) return false;   // un techo es mas ancho que alto (una copa de arbol o un tanque no)
            if (r.GetComponentInParent<SP.Actors.Soldier>() != null || r.GetComponentInParent<SP.Vehicles.Vehicle>() != null || r.GetComponentInParent<Rigidbody>() != null) return false;
            if (r.GetComponentInParent<Animator>() != null) return false;
            // Mallas combinadas (el decorado de una celda entera de 24 m, el paisaje): su caja no dice donde tapan; no son "un techo".
            if (r.name.StartsWith("Atrezzo_", System.StringComparison.Ordinal) && r.GetComponentInParent<TechoOcultable>() == null && !EsDeUnTechoRegistrado(r)) return false;
            var f = r.GetComponent<MeshFilter>();
            if (f == null || f.sharedMesh == null) return false;
            if (f.sharedMesh.vertexCount > Interiores.VerticesMaximos && !EsDeUnTechoRegistrado(r)) return false;
            var m = r.sharedMaterial;
            if (m == null || m.renderQueue >= 2500) return false;   // transparente: no tapa
            return true;
        }

        static bool EsDeUnTechoRegistrado(Renderer r)
        {
            foreach (var t in TechoOcultable.Todos) if (t != null && System.Array.IndexOf(t.Piezas, r) >= 0) return true;
            return false;
        }

        // Piso caminable bajo la pieza (el centro y, si no, cuatro puntos interiores): null si no hay donde pararse.
        static Vector3? PisoBajo(MeshRenderer r)
        {
            var b = r.bounds;
            foreach (var d in new[] { Vector2.zero, new Vector2(0.3f, 0.3f), new Vector2(-0.3f, 0.3f), new Vector2(0.3f, -0.3f), new Vector2(-0.3f, -0.3f) })
            {
                var desde = new Vector3(b.center.x + d.x * b.size.x, b.min.y - 0.05f, b.center.z + d.y * b.size.z);
                if (!Physics.Raycast(desde, Vector3.down, out var h, AlturaMaxima, ~0, QueryTriggerInteraction.Ignore)) continue;
                if (h.distance < AlturaMinima || h.normal.y < 0.7f) continue;
                if (h.collider.GetComponentInParent<SP.Vehicles.Vehicle>() != null) continue;
                // Tiene que entrar un soldado de pie.
                if (Physics.CheckCapsule(h.point + Vector3.up * 0.45f, h.point + Vector3.up * 1.5f, 0.3f, ~0, QueryTriggerInteraction.Ignore)) continue;
                return h.point;
            }
            return null;
        }

        public static Vector3 CamaraSobre(Vector3 pies, float altura) => pies + new Vector3(0f, altura + 6f, -4f);

        // Deja la escena abierta y vestida (los niveles de Sal Negra arman su decorado y registran sus techos al entrar).
        public static void Abrir(string ruta)
        {
            EditorSceneManager.OpenScene(ruta, OpenSceneMode.Single);
            TechoOcultable.Todos.Clear(); OcultacionDeRenders.SoltarTodo();
            foreach (var v in Object.FindObjectsByType<VestuarioDeEscena>(FindObjectsInactive.Exclude)) VestuarioZombi.Vestir(v);
            foreach (var t in Object.FindObjectsByType<TechoOcultable>(FindObjectsInactive.Exclude)) TechoOcultable.Registrar(t);
            Physics.SyncTransforms();
        }

        public static void Cerrar() { OcultacionDeRenders.SoltarTodo(); TechoOcultable.Todos.Clear(); }

        static int CollidersActivos() { int n = 0; foreach (var c in Object.FindObjectsByType<Collider>(FindObjectsInactive.Exclude)) if (c.enabled) n++; return n; }

        public static List<Lugar> Revisar(string ruta)
        {
            Abrir(ruta);
            var lista = new List<Lugar>();
            string escena = Path.GetFileNameWithoutExtension(ruta);
            int choquesAntes = CollidersActivos();
            var logica = new Interiores();
            var todos = Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude);
            logica.Indexar(todos);
            foreach (var r in todos)
            {
                if (!EsCandidato(r)) continue;
                var piso = PisoBajo(r);
                if (piso == null) continue;
                var pies = piso.Value; float altura = r.bounds.min.y - pies.y;
                var l = new Lugar
                {
                    Escena = escena, Nombre = r.name, Grupo = r.transform.parent != null ? r.transform.parent.name : "(raiz)", Pies = pies, Altura = altura,
                    Ancho = r.bounds.size.x, Largo = r.bounds.size.z, ConChoque = r.GetComponent<Collider>() != null
                };
                var sombra = r.shadowCastingMode; bool forzado = r.forceRenderingOff;
                // Adentro, con la camara arriba: no se tiene que dibujar.
                logica.Sondear(pies, true, CamaraSobre(pies, altura), true, false, 0f);
                var reg = r.GetComponentInParent<TechoOcultable>();
                if (reg == null) foreach (var t in TechoOcultable.Todos) if (t != null && System.Array.IndexOf(t.Piezas, r) >= 0) reg = t;
                // Las piezas de un techo registrado se prueban con el soldado dentro de SU zona (el decorado de arriba puede sobresalir de la casa).
                if (reg != null && reg.ConZona)
                {
                    pies = new Vector3(reg.Zona.center.x, pies.y < reg.Zona.max.y - 1f && pies.y > reg.Zona.min.y - 0.6f ? pies.y : reg.Zona.max.y - 3.2f, reg.Zona.center.z);
                    l.Pies = pies; altura = reg.Zona.max.y - pies.y;
                    logica.Sondear(pies, true, CamaraSobre(pies, altura), true, false, 0f);
                }
                if (OcultacionDeRenders.EstaOculto(r, OcultacionDeRenders.PorTechoRegistrado)) l.Como = "registrado";
                else if (OcultacionDeRenders.EstaOculto(r)) l.Como = "detectado";
                else if (reg != null && !reg.ConZona) l.Como = "registrado (vista alta)";   // el del centro de datos: lo decide la altura de la camara
                // Sobre el soldado hay una cubierta ancha de una sola malla con el piso (un puente): no se puede quitar, y entonces lo que esta por
                // encima de ella no se toca (ocultarlo dejaria el puente pelado y al soldado igual de tapado). No cuenta como falla: no es un techo que
                // el sistema pueda quitar; la pieza fija la sigue aclarando TransparenciaDeOclusores.
                else if (logica.TapaFija - 0.3f <= r.bounds.min.y) l.Como = "sobre una cubierta fija (no se toca)";
                else l.Como = "NO SE OCULTA";
                // Con la camara adentro (primera persona) no se toca.
                logica.Sondear(pies, true, pies + Vector3.up * 1.6f, true, false, 5f);
                logica.Sondear(pies, true, pies + Vector3.up * 1.6f, true, false, 6f);
                if (OcultacionDeRenders.EstaOculto(r) && !(reg != null && !reg.ConZona)) l.Falla = "sigue oculto con la camara adentro";
                // Afuera (sin soldado): todo vuelve.
                logica.Sondear(pies, true, CamaraSobre(pies, altura), true, false, 10f);
                logica.Sondear(Vector3.zero, false, new Vector3(pies.x + 300f, 2f, pies.z + 300f), true, false, 20f);
                logica.Sondear(Vector3.zero, false, new Vector3(pies.x + 300f, 2f, pies.z + 300f), true, false, 21f);
                if (OcultacionDeRenders.Ocultos != 0) { l.Falla = (l.Falla ?? "") + $" quedan {OcultacionDeRenders.Ocultos} piezas ocultas al salir"; logica.Vaciar(); OcultacionDeRenders.SoltarTodo(); }
                if (r.shadowCastingMode != sombra || r.forceRenderingOff != forzado) l.Falla = (l.Falla ?? "") + " no vuelve a dibujarse igual";
                lista.Add(l);
            }
            logica.Vaciar();
            int choquesDespues = CollidersActivos();
            if (choquesDespues != choquesAntes)
                lista.Add(new Lugar { Escena = escena, Nombre = "(colliders)", Grupo = "", Como = "", Falla = $"colliders activos {choquesAntes} -> {choquesDespues}" });
            Cerrar();
            return lista;
        }

        // Una linea por grupo de piezas iguales (misma escena, padre, nombre sin numeros y resultado).
        public static IEnumerable<string> Resumen(List<Lugar> lugares)
        {
            string Base(string n) => new string(n.Where(c => !char.IsDigit(c)).ToArray()).TrimEnd('_', ' ', '(', ')');
            foreach (var g in lugares.GroupBy(l => (l.Escena, l.Grupo, Base(l.Nombre), l.Como, l.ConChoque, l.Falla)))
            {
                var p = g.First();
                yield return string.Join("\t", g.Key.Escena, g.Key.Grupo, g.Key.Item3, g.Count(), g.Key.ConChoque ? "con choque" : "sin choque", g.Key.Como,
                    $"{p.Altura:0.0}", $"{p.Ancho:0.0}x{p.Largo:0.0}", $"({p.Pies.x:0.0}, {p.Pies.y:0.0}, {p.Pies.z:0.0})", g.Key.Falla ?? "");
            }
        }

        // CLI: escribe Docs/FASE_TOTAL/sub/sub35_inventario.tsv con todas las escenas de la build (o solo las de -escenas a,b,c).
        public static void Escribir()
        {
            var args = System.Environment.GetCommandLineArgs();
            int i = System.Array.IndexOf(args, "-escenas");
            var filtro = i >= 0 && i + 1 < args.Length ? args[i + 1].Split(',') : null;
            var sb = new StringBuilder("escena\tgrupo\tpieza\tcantidad\tchoque\tresultado\taltura\tmedida\tpies de la prueba\tfalla\n");
            foreach (var ruta in EscenasDeLaBuild())
            {
                if (filtro != null && !filtro.Any(f => ruta.Contains(f))) continue;
                List<Lugar> l;
                try { l = Revisar(ruta); }
                catch (System.Exception e) { sb.Append(Path.GetFileNameWithoutExtension(ruta)).Append("\t\t\t0\t\tNO SE PUDO REVISAR\t\t\t\t").Append(e.GetType().Name + ": " + e.Message.Replace('\n', ' ')).Append('\n'); continue; }
                if (l.Count == 0) sb.Append(Path.GetFileNameWithoutExtension(ruta)).Append("\t\t(sin lugares techados en la escena guardada)\t0\t\t\t\t\t\t\n");
                foreach (var linea in Resumen(l)) sb.Append(linea).Append('\n');
            }
            string salida = i >= 0 ? "Temp/sub35_inventario.tsv" : "Docs/FASE_TOTAL/sub/sub35_inventario.tsv";
            File.WriteAllText(salida, sb.ToString());
            Debug.Log("[Interiores] inventario en " + salida);
            if (Application.isBatchMode) EditorApplication.Exit(0);
        }
    }
}
