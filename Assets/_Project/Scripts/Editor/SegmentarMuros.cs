using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Presentation;

namespace SP.EditorTools
{
    // Bug #047 (2026-12-14): "los muros no deben romperse todos, toda la hilada entera, sino por tramos". Cada muro largo del blockout era UN ObstacleMarker
    // (caja invisible de hasta 100 m con un hijo ArteBloque con los modulos P_Mod_*): al colapsar caia la hilada completa.
    // Esta herramienta parte cada muro largo en tramos independientes: cada tramo es un clon del muro con su propia vida, su collider, su NavMeshModifierVolume
    // y SOLO los modulos de arte que le corresponden. Idempotente (los tramos terminan en _T<n> y no se vuelven a partir).
    public static class SegmentarMuros
    {
        public const float LargoMinimo = 8.5f, LargoDeTramo = 4.5f, GrosorMaximo = 3.6f;
        static readonly string[] Prefijos = { "Muro", "Muralla", "Valla", "Base_Muro" };

        [MenuItem("Strategic Point/Nivel/Bug 47 - Romper muros por tramos (escena abierta)")]
        public static void Menu() { Debug.Log(Aplicar()); }

        static bool EsTramo(string n)
        {
            int i = n.LastIndexOf("_T");
            return i > 0 && i + 2 < n.Length && int.TryParse(n.Substring(i + 2), out _);
        }

        public static string Aplicar()
        {
            var sb = new StringBuilder();
            int muros = 0, tramos = 0, antes = 0;
            var lista = new List<ObstacleMarker>(Object.FindObjectsByType<ObstacleMarker>(FindObjectsInactive.Include));
            foreach (var m in lista)
            {
                if (m == null) continue;
                antes++;
                string n = m.name;
                bool candidato = false; foreach (var p in Prefijos) if (n.StartsWith(p)) { candidato = true; break; }
                if (!candidato || EsTramo(n) || !m.EsDestruible) continue;
                var t = m.transform; var s = t.localScale;
                // eje largo: x o z local
                int eje = s.x >= s.z ? 0 : 2; float L = eje == 0 ? s.x : s.z, grosor = eje == 0 ? s.z : s.x;
                if (L < LargoMinimo || grosor > GrosorMaximo || t.childCount > 3) continue;
                if (t.GetComponent<MeshFilter>() == null || t.GetComponent<BoxCollider>() == null) continue;
                var arte = t.Find("ArteBloque");
                // modulos ordenados por su coordenada sobre el eje (metros, en el espacio local del ArteBloque, que compensa la escala del muro)
                var modulos = new List<Transform>();
                if (arte != null) foreach (Transform k in arte) modulos.Add(k);
                modulos.Sort((a, b) => Coord(a, eje).CompareTo(Coord(b, eje)));
                int n1 = Mathf.Max(2, Mathf.RoundToInt(L / LargoDeTramo));
                if (modulos.Count > 0) n1 = Mathf.Clamp(n1, 2, Mathf.Max(2, modulos.Count));
                // fronteras: por defecto equiespaciadas; con modulos, a mitad de camino entre el ultimo modulo de un grupo y el primero del siguiente
                var fronteras = new float[n1 + 1]; fronteras[0] = -L * 0.5f; fronteras[n1] = L * 0.5f;
                var grupos = new List<List<Transform>>(); for (int i = 0; i < n1; i++) grupos.Add(new List<Transform>());
                if (modulos.Count > 0)
                {
                    for (int i = 0; i < modulos.Count; i++) grupos[Mathf.Min(n1 - 1, i * n1 / modulos.Count)].Add(modulos[i]);
                    for (int g = 1; g < n1; g++)
                    {
                        if (grupos[g - 1].Count == 0 || grupos[g].Count == 0) { fronteras[g] = -L * 0.5f + L * g / n1; continue; }
                        fronteras[g] = (Coord(grupos[g - 1][grupos[g - 1].Count - 1], eje) + Coord(grupos[g][0], eje)) * 0.5f;
                    }
                }
                else for (int g = 1; g < n1; g++) fronteras[g] = -L * 0.5f + L * g / n1;

                var padre = t.parent; int indice = t.GetSiblingIndex();
                var clones = new List<GameObject>();
                for (int g = 0; g < n1; g++)
                {
                    float a = fronteras[g], b = fronteras[g + 1], largo = b - a, centro = (a + b) * 0.5f;
                    if (largo < 0.5f) continue;
                    var c = Object.Instantiate(m.gameObject, padre);
                    c.name = n + "_T" + (g + 1);
                    var ct = c.transform;
                    var eje3 = eje == 0 ? Vector3.right : Vector3.forward;
                    ct.localPosition = t.localPosition; ct.localRotation = t.localRotation;
                    var ns = s; if (eje == 0) ns.x = largo; else ns.z = largo; ct.localScale = ns;
                    ct.position = t.TransformPoint(eje3 * (centro / L));   // desplazamiento sobre el eje largo del muro original
                    var arteC = ct.Find("ArteBloque");
                    if (arteC != null)
                    {
                        var ls = arteC.localScale; if (eje == 0) ls.x *= L / largo; else ls.z *= L / largo; arteC.localScale = ls;
                        // quedan solo los modulos de este grupo, recentrados
                        var usados = new HashSet<int>(); foreach (var mo in grupos[g]) usados.Add(mo.GetSiblingIndex());
                        var borrar = new List<GameObject>();
                        foreach (Transform k in arteC) { if (!usados.Contains(k.GetSiblingIndex())) borrar.Add(k.gameObject); }
                        foreach (var d in borrar) Object.DestroyImmediate(d);
                        foreach (Transform k in arteC) { var lp = k.localPosition; if (eje == 0) lp.x -= centro; else lp.z -= centro; k.localPosition = lp; }
                        if (arteC.childCount == 0) Object.DestroyImmediate(arteC.gameObject);
                    }
                    var mk = c.GetComponent<ObstacleMarker>();
                    if (mk != null) { var so = new SerializedObject(mk); so.FindProperty("currentHealth").intValue = -1; so.ApplyModifiedPropertiesWithoutUndo(); }
                    ct.SetSiblingIndex(indice + g);
                    clones.Add(c); tramos++;
                }
                if (clones.Count == 0) continue;
                Object.DestroyImmediate(m.gameObject);
                muros++;
                sb.AppendLine($"  {n}: {L:0.#} m -> {clones.Count} tramos");
            }
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            return $"[SegmentarMuros] marcadores antes={antes} muros partidos={muros} tramos creados={tramos}\n" + sb;
        }

        static float Coord(Transform k, int eje) => eje == 0 ? k.localPosition.x : k.localPosition.z;
    }
}
