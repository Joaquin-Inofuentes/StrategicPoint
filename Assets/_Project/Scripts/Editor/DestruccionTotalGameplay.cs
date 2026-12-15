using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Presentation;

namespace SP.EditorTools
{
    // Bug #037/#038 (2026-12-14): SC_Gameplay "muy muy destruible": muros, casas, torres, contenedores, arboles, farolas y adornos con collider se rompen.
    // Idempotente: se puede volver a correr sobre la escena abierta. Los muros fisicos invisibles del borde, los cierres y las compuertas NO se tocan.
    public static class DestruccionTotalGameplay
    {
        const int VidaMuro = 420, VidaEdificio = 650, VidaTorre = 520, VidaContenedor = 380, VidaArbolBase = 55, VidaAdorno = 70, VidaMatorral = 35, BloqueX = 3;

        [MenuItem("Strategic Point/Nivel/Hacer todo destruible (escena abierta)")]
        public static void Menu() { Debug.Log(Aplicar()); }

        static void Poner(ObstacleMarker m, int vida, bool sinNav, bool sinReg)
        {
            var so = new SerializedObject(m);
            so.FindProperty("maxHealth").intValue = vida;
            so.FindProperty("currentHealth").intValue = -1;
            if (sinNav) so.FindProperty("sinNavMesh").boolValue = true;
            if (sinReg) so.FindProperty("sinRegistro").boolValue = true;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(m);
        }

        public static string Aplicar()
        {
            int edificios = 0, arboles = 0, adornos = 0, yaEran = 0;
            // 1) Los obstaculos del blockout marcados como indestructibles (con arte visible) pasan a tener vida segun lo que son.
            foreach (var m in Object.FindObjectsByType<ObstacleMarker>(FindObjectsInactive.Include))
            {
                if (m.EsDestruible) { yaEran++; continue; }
                if (m.GetComponent<MeshRenderer>() == null && m.GetComponentInChildren<Renderer>(true) == null) continue;   // muros invisibles / cierres / compuertas: se quedan
                string n = m.name;
                int vida = VidaMuro;
                if (n.StartsWith("Casa") || n.StartsWith("Cuartel") || n.StartsWith("Galpon") || n.StartsWith("Casilla")) vida = VidaEdificio;
                else if (n.StartsWith("Torre")) vida = VidaTorre;
                else if (n.StartsWith("Contenedor")) vida = VidaContenedor;
                Poner(m, vida, false, false);
                edificios++;
            }
            // 2) Arboles del Terrain: cada capsula de ArbolesColliders se enlaza con su TreeInstance y se vuelve un obstaculo que cae.
            var raizArboles = GameObject.Find("ArteMundo/ArbolesColliders");
            var terrenos = Terrain.activeTerrains;
            if (raizArboles != null && terrenos.Length > 0)
            {
                Terrain principal = null;
                foreach (var t in terrenos) if (t.name == "Terrain_Main") principal = t;
                if (principal == null) principal = terrenos[0];
                var td = principal.terrainData; var size = td.size; var org = principal.transform.position;
                var inst = td.treeInstances;
                foreach (Transform hijo in raizArboles.transform)
                {
                    int mejor = -1; float mejorD = 1.2f * 1.2f;
                    for (int i = 0; i < inst.Length; i++)
                    {
                        float dx = inst[i].position.x * size.x + org.x - hijo.position.x, dz = inst[i].position.z * size.z + org.z - hijo.position.z;
                        float d = dx * dx + dz * dz; if (d < mejorD) { mejorD = d; mejor = i; }
                    }
                    if (mejor < 0) continue;
                    var a = hijo.GetComponent<ArbolDeTerreno>() ?? hijo.gameObject.AddComponent<ArbolDeTerreno>();
                    a.Terreno = principal; a.Prototipo = inst[mejor].prototypeIndex; a.Ancho = inst[mejor].widthScale; a.Alto = inst[mejor].heightScale;
                    var mk = hijo.GetComponent<ObstacleMarker>() ?? hijo.gameObject.AddComponent<ObstacleMarker>();
                    Poner(mk, Mathf.RoundToInt(VidaArbolBase * Mathf.Clamp(inst[mejor].heightScale, 0.7f, 1.8f)), true, true);
                    EditorUtility.SetDirty(a);
                    arboles++;
                }
            }
            // 3) Adornos con collider (farolas, campamentos, arboledas sueltas, vegetacion del borde): obstaculo chico sin registro ni rehorneado.
            var grupos = new HashSet<string> { "Farolas", "Campamentos", "Arboledas", "Ambiente", "Refugio" };
            foreach (var c in Object.FindObjectsByType<Collider>(FindObjectsInactive.Exclude))
            {
                if (c is TerrainCollider || c.isTrigger) continue;
                if (c.GetComponentInParent<ObstacleMarker>() != null) continue;
                if (c.GetComponentInParent<SP.Actors.Soldier>() != null || c.GetComponentInParent<SP.Vehicles.Vehicle>() != null) continue;
                if (raizArboles != null && c.transform.IsChildOf(raizArboles.transform)) continue;
                var p = c.transform; bool enGrupo = false;
                while (p != null) { if (grupos.Contains(p.name)) { enGrupo = true; break; } p = p.parent; }
                if (!enGrupo) continue;
                if (c.GetComponentInChildren<Renderer>(true) == null && c.GetComponentInParent<Renderer>() == null) continue;   // sin arte = no hay que romper nada
                var mk = c.gameObject.AddComponent<ObstacleMarker>();
                Poner(mk, VidaAdorno, true, true);
                adornos++;
            }
            // 4) Bug #046: los arbustos son DETALLES del Terrain (sin GameObject): cada bloque de BloqueX x 1 celdas con arbustos recibe un collider + marker que, al caer, borra esas celdas.
            int matorrales = 0;
            var raizM = GameObject.Find("ArteMundo/MatorralesColliders");
            if (raizM != null) Object.DestroyImmediate(raizM);
            var arte = GameObject.Find("ArteMundo");
            Terrain tm = null; foreach (var t in terrenos) if (t.name == "Terrain_Main") tm = t;
            if (arte != null && tm != null && tm.terrainData.detailPrototypes.Length > 0)
            {
                var tdm = tm.terrainData; var orgM = tm.transform.position;
                raizM = new GameObject("MatorralesColliders"); raizM.transform.SetParent(arte.transform, false);
                float celdaX = tdm.size.x / tdm.detailWidth, celdaZ = tdm.size.z / tdm.detailHeight;
                for (int capa = 0; capa < tdm.detailPrototypes.Length; capa++)
                {
                    var mapa = tdm.GetDetailLayer(0, 0, tdm.detailWidth, tdm.detailHeight, capa);
                    for (int y = 0; y < tdm.detailHeight; y++)
                        for (int x0 = 0; x0 < tdm.detailWidth; x0 += BloqueX)
                        {
                            int suma = 0, w = Mathf.Min(BloqueX, tdm.detailWidth - x0);
                            for (int i = 0; i < w; i++) suma += mapa[y, x0 + i];
                            if (suma <= 0) continue;
                            float cx = orgM.x + (x0 + w * 0.5f) * celdaX, cz = orgM.z + (y + 0.5f) * celdaZ;
                            float cy = tm.SampleHeight(new Vector3(cx, 0f, cz)) + orgM.y;
                            var go = new GameObject("Matorral_c" + capa + "_" + x0 + "_" + y);
                            go.transform.SetParent(raizM.transform, false);
                            go.transform.position = new Vector3(cx, cy + 0.55f, cz);
                            new GameObject("Adjuntos").transform.SetParent(go.transform, false);   // sin aplastar: conserva la altura sobre el terreno
                            var bc = go.AddComponent<BoxCollider>(); bc.size = new Vector3(w * celdaX, 1.1f, celdaZ);
                            var m = go.AddComponent<MatorralDeTerreno>();
                            m.Terreno = tm; m.Capa = capa; m.X = x0; m.Y = y; m.Ancho = w; m.Alto = 1;
                            var mk = go.AddComponent<ObstacleMarker>();
                            Poner(mk, VidaMatorral, true, true);
                            matorrales++;
                        }
                }
            }
            var esc = EditorSceneManager.GetActiveScene();
            EditorSceneManager.MarkSceneDirty(esc);
            return $"[DestruccionTotal] ya destruibles={yaEran} edificios/muros nuevos={edificios} arboles={arboles} matorrales={matorrales} adornos={adornos}";
        }
    }
}
