using System.Collections.Generic;
using System.IO;
using System.Linq;
using SP.Mil.Geo.Controlador;
using SP.Mil.Geo.Modelo;
using SP.Mil.Geo.Vista;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SP.EditorTools
{
    // Renderiza cada id contado en una celda (vista 3/4, misma luz). Requiere XVFB=1.
    //   -executeMethod SP.EditorTools.AtlasMilGeo.Generar
    // Deja PNG por id en Logs/mil_geo_celdas/; Docs/FASE_MIL/geo/armar_atlas.py arma las hojas de 100.
    public static class AtlasMilGeo
    {
        const string Celdas = "Logs/mil_geo_celdas";

        public static void Generar()
        {
            FuenteDeFichas.Conectar();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Directory.CreateDirectory(Celdas);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.55f, 0.58f, 0.66f);
            var sol = new GameObject("Sol").AddComponent<Light>();
            sol.type = LightType.Directional; sol.intensity = 1.8f; sol.color = new Color(1f, 0.95f, 0.86f); sol.shadows = LightShadows.Soft;
            sol.transform.rotation = Quaternion.Euler(42f, -25f, 0f);
            var camara = new GameObject("Camara").AddComponent<Camera>();
            camara.clearFlags = CameraClearFlags.SolidColor; camara.backgroundColor = new Color(0.10f, 0.12f, 0.16f);
            camara.fieldOfView = 24f; camara.allowHDR = false;
            var rt = new RenderTexture(256, 256, 24) { antiAliasing = 4 };
            camara.targetTexture = rt;
            var tex = new Texture2D(256, 256, TextureFormat.RGB24, false);
            var catalogo = CatalogoGeo.Actual;
            var vista = new VistaGeo();
            bool primero = true;
            var ids = new List<string>();
            foreach (var f in catalogo.Todos)
            {
                if (catalogo.EsVariante(f.Id)) continue;
                ids.Add(f.Id);
                string ruta = Path.Combine(Celdas, f.Id + ".png");
                var go = vista.Armar(f, null, 0);
                var b = go.GetComponentInChildren<MeshRenderer>().bounds;
                var dir = Quaternion.Euler(24f, -145f, 0f) * Vector3.forward;
                float dist = b.extents.magnitude / Mathf.Sin(camara.fieldOfView * 0.5f * Mathf.Deg2Rad) * 0.98f;
                camara.transform.position = b.center - dir * dist;
                camara.transform.rotation = Quaternion.LookRotation(dir);
                camara.nearClipPlane = 0.05f; camara.farClipPlane = dist * 3f + 10f;
                if (primero) { camara.Render(); primero = false; }
                camara.Render();
                RenderTexture.active = rt;
                tex.ReadPixels(new Rect(0, 0, 256, 256), 0, 0); tex.Apply();
                RenderTexture.active = null;
                File.WriteAllBytes(ruta, tex.EncodeToPNG());
                Object.DestroyImmediate(go);
                if (ids.Count % 100 == 0) VistaGeo.Vaciar();
            }
            File.WriteAllLines(ChecksCoherencia.IndiceDeAtlasGeo, ids);
            Debug.Log($"[MilGeo] atlas: {ids.Count} celdas");
        }
    }
}
