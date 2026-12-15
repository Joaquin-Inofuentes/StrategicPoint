using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SP.EditorTools
{
    // Bugs 21, 22, 27(no, es runtime), 29 y 30 del reporte del 14/12 sobre las escenas de Operacion ya construidas (se corre con las 4 abiertas).
    //   #21  "quita estas 2 lineas amarillas": quedaban 2 trazos de la linea central de la calle de aproximacion (R13 solo recortaba |x| < 0,6).
    //   #22  "quita estas 2 barricadas": las vallas de tablones que planta BosqueDeInicioR18 (R18_DecoradoDelValle) cruzando el comienzo.
    //   #29  "quita este arbusto": la maceta con follaje de la mansion en (344, 262), 1.er piso.
    //   #30  "quita estas 2 piezas": la mesa alta de coctel y el sofa en (338, 262/264), 2.o piso.
    // El builder queda igual de coherente: BosqueDeInicioR18 ya no planta tablones y MansionLujo/Mansion no arman esas piezas.
    // Idempotente: una segunda corrida no encuentra nada que sacar.
    public static partial class OperacionBuilder
    {
        public static string CorregirLoteA1214EscenaAbierta(bool soloInforme = false)
        {
            var sb = new StringBuilder();
            if (!EscenasR13.Asegurar(sb, soloInforme)) return EscenasR13.Cerrar(sb, "LoteA1214.txt");

            if (!soloInforme)
            {
                // respaldo de las 4 escenas antes de tocarlas (Temp/, fuera del repo)
                Directory.CreateDirectory("Temp/LoteA1214_respaldo");
                var rutas = new List<string> { EscenasR13.Operacion };
                foreach (var s in EscenasR13.Sectores) rutas.Add(EscenasR13.RutaSector(s));
                foreach (var r in rutas)
                {
                    string d = Path.Combine("Temp/LoteA1214_respaldo", Path.GetFileName(r));
                    if (!File.Exists(d)) File.Copy(r, d);
                }
            }

            var tocadas = new HashSet<Scene>();
            var todos = EscenasR13.Todos();

            // ---- #21: lineas amarillas del comienzo
            foreach (var t in todos)
            {
                if (t == null) continue;
                var mf = t.GetComponent<MeshFilter>(); var mr = t.GetComponent<MeshRenderer>();
                if (mf == null || mr == null || mf.sharedMesh == null || mr.sharedMaterial == null || mr.sharedMaterial.name != "M_Op_Amarillo") continue;
                if (!t.name.StartsWith("Amarillo_")) continue;
                var m = mf.sharedMesh; if (!m.isReadable || m.subMeshCount != 1) continue;
                var vs = m.vertices; var tr = m.triangles; var mat = t.localToWorldMatrix;
                int dentro = 0, total = tr.Length / 3;
                for (int i = 0; i < tr.Length; i += 3)
                {
                    var c = (mat.MultiplyPoint3x4(vs[tr[i]]) + mat.MultiplyPoint3x4(vs[tr[i + 1]]) + mat.MultiplyPoint3x4(vs[tr[i + 2]])) / 3f;
                    if (RegionDeLineasQuitadasR13(c)) dentro++;
                }
                if (dentro == 0) continue;
                sb.AppendLine($"#21 {EscenasR13.Ruta(t)}: {dentro} de {total} triangulos en la region de las lineas del comienzo");
                if (dentro == total)
                {
                    sb.AppendLine("   -> la malla entera son esos trazos: se saca el objeto");
                    if (!soloInforme) { tocadas.Add(t.gameObject.scene); if (PrefabUtility.IsPartOfPrefabInstance(t.gameObject)) t.gameObject.SetActive(false); else Object.DestroyImmediate(t.gameObject); }
                }
                else if (!soloInforme)
                {
                    int recortados = RecortarFusionR13("M_Op_Amarillo", RegionDeLineasQuitadasR13, true, sb);
                    sb.AppendLine($"   -> recorte: {recortados} triangulos");
                    tocadas.Add(t.gameObject.scene);
                }
            }

            // ---- #22: vallas de tablones del decorado del valle
            foreach (var t in todos)
            {
                if (t == null || t.name != "P_Env_Barricada_Tablones" || t.parent == null || t.parent.name != "R18_DecoradoDelValle") continue;
                sb.AppendLine($"#22 vallas de tablones {EscenasR13.P(t.position)}");
                if (!soloInforme) { tocadas.Add(t.gameObject.scene); Object.DestroyImmediate(t.gameObject); }
            }

            // ---- #29 / #30: mansion (1.er piso: planta en (344,262); 2.o piso: mesa alta en (338,262) y sofa en (338,264))
            foreach (var t in todos)
            {
                if (t == null || t.gameObject == null) continue;
                string n = t.name; var p = t.position;
                bool quitar = false;
                if ((n == "Maceta" || n == "Tallo" || n.StartsWith("Follaje_")) && Mathf.Abs(p.x - 344f) < 1f && Mathf.Abs(p.z - 262f) < 1f && p.y > 6f && p.y < 10f) quitar = true;
                else if ((n == "Mesa_Alta_Pie" || n == "Mesa_Alta_Tapa" || n == "Copa") && Mathf.Abs(p.x - 338f) < 1f && Mathf.Abs(p.z - 262f) < 1f && p.y > 12.5f && p.y < 16f) quitar = true;
                else if (n == "P2_Sofa" && Mathf.Abs(p.x - 338f) < 0.5f && Mathf.Abs(p.z - 264f) < 0.5f && p.y > 12.5f) quitar = true;
                if (!quitar) continue;
                sb.AppendLine($"#29/#30 {EscenasR13.Ruta(t)} {EscenasR13.P(p)}");
                if (!soloInforme) { tocadas.Add(t.gameObject.scene); Object.DestroyImmediate(t.gameObject); }
            }

            if (!soloInforme)
            {
                foreach (var sc in tocadas) { EditorSceneManager.MarkSceneDirty(sc); EditorSceneManager.SaveScene(sc); sb.AppendLine("guardada " + sc.path); }
                AssetDatabase.SaveAssets();
            }
            sb.AppendLine($"escenas tocadas: {tocadas.Count}");
            return EscenasR13.Cerrar(sb, "LoteA1214.txt");
        }
    }
}
