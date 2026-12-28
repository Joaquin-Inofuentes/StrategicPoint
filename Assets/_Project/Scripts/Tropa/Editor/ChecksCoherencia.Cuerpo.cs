using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Enemigos;
using SP.Tropa;
using Object = UnityEngine.Object;

namespace SP.EditorTools
{
    // UNI-CUERPO-*: todos los que son soldados se dibujan con los modelos originales.
    public static partial class ChecksCoherencia
    {
        static List<(string nombre, Transform raiz)> UniDesfile()
        {
            var l = new List<(string, Transform)>();
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/P_Soldier_Enemy.prefab");
            void Especial(string n, Action<Soldier> aplicar)
            {
                var s = FabricaDeSoldados.Crear(new PedidoDeSoldado { Prefab = prefab, Nombre = "Cuerpo_" + n, Bando = TeamId.Enemy, Vida = 100, Rumbo = Quaternion.identity });
                aplicar(s);
                s.GetComponent<EnemigoDeCampo>().Tick(0.02f);   // una pose de verdad (el del mortero se arrodilla)
                l.Add((n, s.transform));
            }
            Especial("Oficial", s => EnemigoOficial.Aplicar(s)); Especial("Zapador", s => EnemigoZapador.Aplicar(s));
            Especial("Fogonero", s => EnemigoFogonero.Aplicar(s)); Especial("Mortero", s => EnemigoMortero.Aplicar(s));
            for (int i = 0; i < 4; i++)
            {
                var g = new GameObject("Superviviente_" + i);
                g.transform.position = Vector3.up * 1.03f;
                g.AddComponent<SP.Zombis.CuerpoDeSuperviviente>().Armar(g.AddComponent<SP.Zombis.SupervivienteZombi>(), i);
                l.Add(("Superviviente " + i, g.transform));
            }
            var vera = new GameObject("Vera").transform;
            new SP.Zombis.PersonajeDeHistoria(vera, "Vera", new Color(0.3f, 0.5f, 0.6f), false, Color.black).Poner(Vector3.zero, 0f, 0.5f, 0.02f);
            l.Add(("Personaje", vera));
            var p = new GameObject("Tripulantes").transform;
            SP.Secuencias.Piezas.Persona(p, SP.Secuencias.Piezas.Rojo, false, Vector3.zero); SP.Secuencias.Piezas.Persona(p, SP.Secuencias.Piezas.Azul, true, new Vector3(1.2f, 0.5f, 0f));
            l.Add(("Tripulantes", p));
            return l;
        }

        static bool UniEsOriginal(Transform t)
        {
            foreach (var s in t.GetComponentsInChildren<SkinnedMeshRenderer>())
                if (s.enabled && s.sharedMesh != null && s.sharedMesh.name.StartsWith("Mesh_", StringComparison.Ordinal) && MallasOriginales.Contains(s.sharedMesh.name.Substring(5))) return true;
            foreach (var m in t.GetComponentsInChildren<MeshFilter>())
                if (m.sharedMesh != null && m.sharedMesh.name.StartsWith("Horneada_", StringComparison.Ordinal)) return true;
            return false;
        }

        [Coherencia("UNI-CUERPO-01")]
        static List<string> UniTodosConElModeloOriginal()
        {
            var f = new List<string>();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            ActorRegistry.Invalidate();
            try
            {
                foreach (var (nombre, raiz) in UniDesfile())
                {
                    if (!UniEsOriginal(raiz)) f.Add($"{nombre}: no usa el modelo original");
                    var piel = raiz.GetComponentInChildren<PielDeSoldado>();
                    if (piel == null) continue;
                    var b = piel.Malla.bounds;
                    float pies = piel.transform.parent.position.y;
                    piel.Seguir();
                    // De pie mide como una persona y no flota ni se entierra (el del mortero esta arrodillado).
                    var malla = new Mesh(); piel.Malla.BakeMesh(malla, true);
                    var t = piel.Malla.transform.localToWorldMatrix; float min = float.MaxValue, max = float.MinValue;
                    var vs = malla.vertices; int bajo = 0;
                    for (int i = 0; i < vs.Length; i++) { float y = t.MultiplyPoint3x4(vs[i]).y; if (y < min) { min = y; bajo = i; } max = Mathf.Max(max, y); }
                    var hueso = piel.Malla.bones[piel.Malla.sharedMesh.boneWeights[bajo].boneIndex0];
                    Object.DestroyImmediate(malla);
                    if (min < pies - 0.15f || min > pies + 0.2f) f.Add($"{nombre}: {hueso.name} a {min - pies:0.00} m del piso (hueso en {hueso.position.y - pies:0.00})");
                    if (max - pies < (nombre == "Mortero" ? 0.9f : 1.5f) || max - pies > 2.2f) f.Add($"{nombre}: mide {max - pies:0.00} m");
                }
            }
            finally { EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); ActorRegistry.Clear(); }
            return f;
        }

        [Coherencia("UNI-CUERPO-02")]
        static List<string> UniHorno()
        {
            var f = new List<string>();
            foreach (var clase in new[] { ClaseDeTropa.Fusilero, ClaseDeTropa.Asalto, ClaseDeTropa.Medico, ClaseDeTropa.Francotirador, ClaseDeTropa.Explorador })
                foreach (PoseHorneada pose in Enum.GetValues(typeof(PoseHorneada)))
                {
                    var m = HornoDeSoldados.Malla(clase, pose);
                    if (m == null || m.vertexCount == 0) { f.Add($"{clase}/{pose}: vacia"); continue; }
                    if (m != HornoDeSoldados.Malla(clase, pose)) f.Add($"{clase}/{pose}: se hornea dos veces");
                    var b = m.bounds;
                    if (pose == PoseHorneada.Sentado) { if (b.max.y > 1.35f || b.min.y > -0.3f) f.Add($"{clase} sentado va de {b.min.y:0.00} a {b.max.y:0.00}"); }
                    else if (b.size.y < 1.5f || b.size.y > 2.2f || Mathf.Abs(b.min.y) > 0.2f) f.Add($"{clase}/{pose}: alto {b.size.y:0.00}, pies {b.min.y:0.00}");
                }
            return f;
        }

        // Lamina para mirar: unity_cola con XVFB=1 y -executeMethod SP.EditorTools.ChecksCoherencia.LaminaDeCuerpos (escribe Logs/cuerpos.png)
        public static void LaminaDeCuerpos()
        {
            EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            ActorRegistry.Invalidate();
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.6f, 0.6f, 0.62f);
            float x = 0f;
            foreach (var (_, raiz) in UniDesfile()) { raiz.position = new Vector3(x, raiz.position.y, 0f); raiz.rotation = Quaternion.Euler(0f, 30f, 0f); x += 2.2f; }
            foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.type == LightType.Directional) l.transform.rotation = Quaternion.Euler(35f, 200f, 0f);
            foreach (var piel in Object.FindObjectsByType<PielDeSoldado>(FindObjectsSortMode.None)) piel.Seguir();
            int i = 0;
            foreach (var ficha in CatalogoDeTropa.Todas)
                foreach (var pose in new[] { PoseHorneada.Quieto, PoseHorneada.Paso1 })
                    KitDeEnemigo.Pieza(new GameObject("H").transform, "S", HornoDeSoldados.Malla(ficha.Clase, pose), HornoDeSoldados.Uniforme(Color.Lerp(ficha.Color, Color.white, 0.4f)), new Vector3(1.1f * i++, -3f, 0f), new Vector3(0f, i % 2 == 0 ? 30f : 70f, 0f));
            var cam = Camera.main != null ? Camera.main : new GameObject("C").AddComponent<Camera>();
            cam.orthographic = true; cam.orthographicSize = 3.1f; cam.backgroundColor = new Color(0.55f, 0.6f, 0.66f); cam.clearFlags = CameraClearFlags.SolidColor;
            cam.transform.SetPositionAndRotation(new Vector3(x * 0.5f - 1.1f, -0.1f, 12f), Quaternion.Euler(2f, 180f, 0f));
            var rt = new RenderTexture(2200, 620, 24); cam.targetTexture = rt; cam.aspect = 2200f / 620f; cam.Render();
            RenderTexture.active = rt;
            var tx = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false); tx.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0); tx.Apply();
            Directory.CreateDirectory("Logs"); File.WriteAllBytes("Logs/cuerpos.png", tx.EncodeToPNG());
            RenderTexture.active = null;
            EditorApplication.Exit(0);
        }
    }
}
