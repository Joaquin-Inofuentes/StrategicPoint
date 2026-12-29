using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SP.EditorTools
{
    // Marca una comprobacion de la Fase Coherencia. El metodo es estatico y sin parametros; falla si lanza una excepcion,
    // si devuelve un string no vacio o si devuelve una lista de fallas no vacia (void, null y lista vacia = pasa).
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
    public sealed class CoherenciaAttribute : Attribute
    {
        public readonly string Id;
        public CoherenciaAttribute(string id) => Id = id;
    }

    // Corredor de las comprobaciones COH-* (cada paquete agrega las suyas en su archivo parcial). CLI:
    //   -batchmode -nographics -executeMethod SP.EditorTools.ChecksCoherencia.CorrerTodos   (-coh COH-KIT filtra por prefijo)
    // -rapida saltea las de ArchivoDeLentas (porton de cada rama); sin -rapida corren todas.
    public static partial class ChecksCoherencia
    {
        public const string ArchivoDeResultado = "Temp/coherencia_result.txt";
        public const string ArchivoDeLentas = "Docs/FASE_TOTAL/coherencia_lentas.txt", ArchivoDeTiempos = "Logs/coherencia_tiempos.tsv";

        // Un id por linea (lo que sigue al primer espacio y las lineas con # son comentario).
        public static HashSet<string> Lentas() => new HashSet<string>(!File.Exists(ArchivoDeLentas) ? Enumerable.Empty<string>() :
            File.ReadAllLines(ArchivoDeLentas).Where(l => l.Length > 0 && l[0] != '#').Select(l => l.Split(' ', '\t')[0]), StringComparer.Ordinal);

        public static List<KeyValuePair<CoherenciaAttribute, MethodInfo>> Todas()
        {
            var lista = new List<KeyValuePair<CoherenciaAttribute, MethodInfo>>();
            foreach (var metodo in TypeCache.GetMethodsWithAttribute<CoherenciaAttribute>())
                lista.Add(new KeyValuePair<CoherenciaAttribute, MethodInfo>(metodo.GetCustomAttribute<CoherenciaAttribute>(), metodo));
            return lista.OrderBy(x => x.Key.Id, StringComparer.Ordinal).ToList();
        }

        // Null si pasa; si no, el motivo.
        public static string Correr(MethodInfo metodo)
        {
            if (!metodo.IsStatic || metodo.GetParameters().Length != 0) return "firma invalida: debe ser estatico y sin parametros";
            try
            {
                object r = metodo.Invoke(null, null);
                if (metodo.ReturnType == typeof(void) || r == null) return null;
                if (r is string texto) return texto.Length == 0 ? null : texto;
                if (r is IEnumerable fallas)
                {
                    var todas = fallas.Cast<object>().Select(x => Convert.ToString(x)).ToList();
                    return todas.Count == 0 ? null : string.Join("; ", todas);
                }
                return "tipo de retorno no admitido: " + metodo.ReturnType.Name;
            }
            catch (TargetInvocationException e) { return (e.InnerException ?? e).ToString(); }
            catch (Exception e) { return e.ToString(); }
        }

        // Correr entre la guarda de estado: la que deja un interruptor cambiado falla aunque su comprobacion haya pasado.
        public static string CorrerAislada(string id, MethodInfo metodo)
        {
            GuardaDeEstado.Antes();
            var foto = RastroDeArchivos.Sacar();
            string falla = Correr(metodo);
            RastroDeArchivos.Anotar(id, foto);
            string estado = GuardaDeEstado.Despues(out var restos);
            if (restos.Length > 0) Debug.Log($"[Estado] {id} deja:{restos}");
            if (estado == null) return falla;
            return falla == null ? estado : falla + "; " + estado;
        }

        public static void CorrerTodos()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-coh");
            string filtro = i >= 0 && i + 1 < args.Length ? args[i + 1] : "";
            var informe = new StringBuilder();
            var lentas = Array.IndexOf(args, "-rapida") >= 0 ? Lentas() : new HashSet<string>();
            var tiempos = new StringBuilder("id\tms\n");
            int total = 0, mal = 0, salteadas = 0;
            bool enPlay = false;
            SessionState.EraseString(CaidaClave + "ids");
            foreach (var x in Todas())
            {
                if (!x.Key.Id.StartsWith(filtro, StringComparison.OrdinalIgnoreCase)) continue;
                if (lentas.Contains(x.Key.Id.Split(' ')[0])) { salteadas++; continue; }
                // Necesita el juego en marcha (los NavMeshAgent no caminan fuera de Play): queda para el final y ella cierra.
                if (Application.isBatchMode && (CtfDiferir(x.Key.Id) || CaidaDiferir(x.Key.Id))) { enPlay = true; continue; }
                // Cada comprobacion arranca en una escena vacia: no hereda objetos de la anterior.
                if (Application.isBatchMode) EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var reloj = System.Diagnostics.Stopwatch.StartNew();
                string falla = CorrerAislada(x.Key.Id, x.Value);
                tiempos.Append(x.Key.Id.Split(' ')[0]).Append('\t').Append(reloj.ElapsedMilliseconds).Append('\n');
                total++;
                if (falla != null) mal++;
                string linea = falla == null ? "OK    " + x.Key.Id : "FALLA " + x.Key.Id + ": " + falla;
                informe.AppendLine(linea);
                Debug.Log("[Coherencia] " + linea);
            }
            if (enPlay)
            {
                Directory.CreateDirectory("Logs");
                File.WriteAllText(ArchivoDeTiempos, tiempos.ToString());
                if (salteadas > 0) Debug.Log("[Coherencia] salteadas " + salteadas + " lentas");
                if (ctfPendientes.Count > 0) CtfEmpezarEnPlay(total, mal, informe.ToString()); else CaidaEmpezarEnPlay(total, mal, informe.ToString());
                return;
            }
            if (total == 0) { mal = 1; informe.AppendLine("FALLA no se encontro ninguna comprobacion"); }
            if (salteadas > 0) Debug.Log("[Coherencia] salteadas " + salteadas + " lentas");
            Directory.CreateDirectory("Logs");
            File.WriteAllText(ArchivoDeTiempos, tiempos.ToString());
            informe.Insert(0, (mal == 0 ? "OK" : "FALLO") + $" {total} comprobaciones, {mal} fallas\n");
            Directory.CreateDirectory(Path.GetDirectoryName(ArchivoDeResultado));
            File.WriteAllText(ArchivoDeResultado, informe.ToString());
            if (Application.isBatchMode) EditorApplication.Exit(mal == 0 ? 0 : 1);
        }

        // Colliders solidos que no se ven (paredes invisibles). El vestidor apaga el cubo del blockout y cuelga el arte como
        // hijo, asi que cuenta todo renderer encendido del collider y sus hijos; juntos tienen que cubrir al menos la mitad
        // de la caja del collider en cada eje (un arte testimonial o corrido no alcanza).
        static void CollidersSinDibujo(GameObject raiz, List<string> fallas)
        {
            foreach (var c in raiz.GetComponentsInChildren<Collider>(false))
            {
                if (c.isTrigger || !c.enabled || c is TerrainCollider) continue;
                if (c.GetComponentInParent<SP.Actors.Soldier>() != null || c.GetComponentInParent<SP.Vehicles.Vehicle>() != null) continue;
                if (c.GetComponentInParent<SP.Combat.WeaponPickup>() != null) continue;   // arma tirada: se junta, no es pared (la caja es la zona de agarre, igual que en N1)
                Bounds dibujo = default;
                bool hay = false;
                foreach (var r in c.GetComponentsInChildren<MeshRenderer>(false))
                {
                    var mf = r.GetComponent<MeshFilter>();
                    if (!r.enabled || r.sharedMaterial == null || mf == null || mf.sharedMesh == null) continue;
                    if (!hay) { dibujo = r.bounds; hay = true; }
                    else dibujo.Encapsulate(r.bounds);
                }
                if (!hay) { fallas.Add("collider sin dibujo: " + c.name); continue; }
                var caja = c.bounds;
                dibujo.Expand(0.05f);
                var comun = Vector3.Min(caja.max, dibujo.max) - Vector3.Max(caja.min, dibujo.min);
                if (comun.x < caja.size.x * 0.5f || comun.y < caja.size.y * 0.5f || comun.z < caja.size.z * 0.5f)
                    fallas.Add($"collider mal cubierto por su dibujo: {c.name} (caja {caja.size}, cubierto {comun})");
            }
        }

        // COH-NIV-VIS-01: en los cuatro niveles nuevos no hay paredes invisibles.
        [Coherencia("COH-NIV-VIS-01")]
        public static List<string> NivVis01_SinParedesInvisibles()
        {
            var fallas = new List<string>();
            foreach (var escena in NivelesNuevosBuilder.Escenas)
            {
                string ruta = KitDePlano.Dir + escena + ".unity";
                if (!File.Exists(ruta)) { fallas.Add(escena + ": no esta generada"); continue; }
                var propias = new List<string>();
                foreach (var go in EditorSceneManager.OpenScene(ruta, OpenSceneMode.Single).GetRootGameObjects())
                    CollidersSinDibujo(go, propias);
                foreach (var f in propias) fallas.Add(escena + ": " + f);
            }
            return fallas;
        }

        // COH-NIV-00 (P1.4): las cuatro escenas generadas (J2) cargan jugables. Abre escenas: queda al final por orden de id.
        [Coherencia("COH-NIV-00")]
        public static List<string> Niv00_EscenasNuevas()
        {
            var fallas = new List<string>();
            foreach (var escena in NivelesNuevosBuilder.Escenas)
            {
                if (!File.Exists(KitDePlano.Dir + escena + ".unity")) { fallas.Add(escena + ": no esta generada"); continue; }
                foreach (var f in NivelesNuevosBuilder.Comprobar(escena)) fallas.Add(escena + ": " + f);
            }
            return fallas;
        }
    }
}
