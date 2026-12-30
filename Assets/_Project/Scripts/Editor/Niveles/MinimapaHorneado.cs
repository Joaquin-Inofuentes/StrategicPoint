using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace SP.EditorTools
{
    // Hornea la vista cenital de cada nivel para el minimapa (FondoDeMinimapa). No guarda las escenas.
    // Correr de nuevo cada vez que cambie la geometria de un nivel. CLI: -executeMethod SP.EditorTools.MinimapaHorneado.Correr
    public static class MinimapaHorneado
    {
        const string Dir = "Assets/_Project/Resources/Minimapas";
        const int Lado = 1024;
        const float Altura = 0.2f;

        public static readonly string[] Escenas = { "SC_Tutorial", "SC_Gameplay", "SC_Operacion", "SC_Nivel3", "SC_Nivel4", "SC_Nivel5", "SC_Dominio", "SC_DominioBruma", "SC_Bandera_Rio", "SC_Bandera_Cantera" };

        public static void Correr()
        {
            KitDeTerreno.Carpeta(Dir);
            foreach (var nombre in Escenas) Hornear(nombre);
            AssetDatabase.SaveAssets();
        }

        // Solo los capitulos de Sal Negra.
        public static void CorrerSalNegra()
        {
            for (int i = 1; i <= SP.Zombis.ModoZombi.CantidadDeCapitulos; i++) Hornear(SP.Zombis.ModoZombi.Escena(i));
            AssetDatabase.SaveAssets();
            if (Application.isBatchMode) EditorApplication.Exit(0);
        }

        // Sal Negra pasa por casas, galerias y sotanos: se corta el techo y las paredes se pintan donde hay algo solido a la altura del pecho.
        const float CorteDeTecho = 2.6f, AlturaDePecho = 1.2f;
        static readonly Color ColorDePared = new Color(0.62f, 0.66f, 0.70f);

        static void PintarParedes(Texture2D foto, Vector3 centro, float medio)
        {
            Physics.SyncTransforms();
            var px = foto.GetPixels();
            float paso = medio * 2f / Lado;
            for (int y = 0; y < Lado; y++)
                for (int x = 0; x < Lado; x++)
                {
                    var p = new Vector3(centro.x - medio + (x + 0.5f) * paso, AlturaDePecho, centro.z - medio + (y + 0.5f) * paso);
                    if (Physics.CheckSphere(p, paso * 0.6f, ~0, QueryTriggerInteraction.Ignore)) px[y * Lado + x] = ColorDePared;
                }
            foto.SetPixels(px); foto.Apply();
        }

        static void Hornear(string nombre)
        {
            bool salNegra = SP.Zombis.ModoZombi.EsEscena(nombre);
            var ruta = salNegra ? $"Assets/_Project/Scenes/Zombis/{nombre}.unity" : $"Assets/_Project/Scenes/{nombre}.unity";
            if (!System.IO.File.Exists(ruta)) ruta = $"Assets/_Project/Scenes/Estandarte/{nombre}.unity";
            if (!System.IO.File.Exists(ruta)) return;
            EditorSceneManager.OpenScene(ruta, OpenSceneMode.Single);
            if (nombre == "SC_Operacion")
                foreach (var parte in new[] { "Cuarteles", "Ruta", "Ciudad" })
                    EditorSceneManager.OpenScene($"Assets/_Project/Scenes/Operacion/SC_Operacion_{parte}.unity", OpenSceneMode.Additive);

            // La malla de Sal Negra se hornea al jugar: la zona sale del recorrido del capitulo.
            var nav = salNegra ? Object.FindAnyObjectByType<SP.Zombis.NivelZombi>().Recorrido : NavMesh.CalculateTriangulation().vertices;
            if (nav.Length == 0) { Debug.LogWarning("[minimapa] " + nombre + " sin NavMesh"); return; }
            var zona = new Bounds(nav[0], Vector3.zero);
            foreach (var v in nav) zona.Encapsulate(v);
            float medio = Mathf.Max(zona.extents.x, zona.extents.z) + 30f;

            int capa = LayerMask.NameToLayer("Minimap");
            if (capa < 0) capa = 8;
            foreach (var r in Object.FindObjectsByType<Renderer>())
                if (r.gameObject.layer == capa) Debug.Log($"[minimapa] {nombre} capa: {r.name} y={r.bounds.center.y:0.0} {r.bounds.size.x:0}x{r.bounds.size.z:0}");

            // Solo lo fijo del nivel: sin unidades, vehiculos, particulas ni textos.
            foreach (var r in Object.FindObjectsByType<Renderer>())
                if (r is ParticleSystemRenderer || r is LineRenderer || r.GetComponent<TextMesh>() != null
                    || r.GetComponentInParent<SP.Actors.Soldier>() != null || r.GetComponentInParent<SP.Vehicles.Vehicle>() != null)
                    r.enabled = false;

            // Luz pareja de "plano": el juego es de noche y horneado con sus luces no se leeria.
            foreach (var l in Object.FindObjectsByType<Light>()) l.enabled = false;
            foreach (var v in Object.FindObjectsByType<Volume>()) v.enabled = false;
            RenderSettings.fog = false;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.55f, 0.57f, 0.6f);
            var sol = new GameObject("SolDePlano").AddComponent<Light>();
            sol.type = LightType.Directional;
            sol.intensity = 0.9f;
            sol.transform.rotation = Quaternion.Euler(50f, -35f, 0f);
            RenderSettings.sun = sol;

            var go = new GameObject("CamaraDePlano");
            var cam = go.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = medio;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.07f, 0.09f, 0.08f);
            cam.cullingMask = ~((1 << capa) | (1 << 5));
            cam.nearClipPlane = salNegra ? 300f - CorteDeTecho : 1f;
            cam.farClipPlane = 600f;
            go.transform.SetPositionAndRotation(new Vector3(zona.center.x, 300f, zona.center.z), Quaternion.Euler(90f, 0f, 0f));
            var datos = go.AddComponent<UniversalAdditionalCameraData>();
            datos.renderShadows = false;
            datos.renderPostProcessing = false;

            var rt = new RenderTexture(Lado, Lado, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            cam.targetTexture = rt;
            cam.Render();
            cam.Render();   // el primer dibujo puede salir sin las texturas del terreno
            RenderTexture.active = rt;
            var foto = new Texture2D(Lado, Lado, TextureFormat.RGB24, false);
            foto.ReadPixels(new Rect(0, 0, Lado, Lado), 0, 0);
            if (salNegra) PintarParedes(foto, zona.center, medio);
            RenderTexture.active = null;
            cam.targetTexture = null;

            var png = $"{Dir}/{nombre}.png";
            System.IO.File.WriteAllBytes(png, foto.EncodeToPNG());
            AssetDatabase.ImportAsset(png);
            var imp = (TextureImporter)AssetImporter.GetAtPath(png);
            imp.maxTextureSize = Lado;
            imp.wrapMode = TextureWrapMode.Clamp;
            imp.SaveAndReimport();

            var rutaMat = $"{Dir}/{nombre}_fondo.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(rutaMat);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
                AssetDatabase.CreateAsset(mat, rutaMat);
            }
            mat.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(png));
            mat.SetColor("_BaseColor", new Color(0.85f, 0.85f, 0.85f));   // un poco apagado: los iconos mandan
            EditorUtility.SetDirty(mat);

            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = "FondoDeMinimapa";
            Object.DestroyImmediate(quad.GetComponent<Collider>());
            quad.layer = capa;
            quad.transform.SetPositionAndRotation(new Vector3(zona.center.x, Altura, zona.center.z), Quaternion.Euler(90f, 0f, 0f));
            quad.transform.localScale = new Vector3(medio * 2f, medio * 2f, 1f);
            var mr = quad.GetComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;
            PrefabUtility.SaveAsPrefabAsset(quad, $"{Dir}/{nombre}.prefab");
            Debug.Log($"[minimapa] {nombre}: {medio * 2f:0} m");
        }
    }
}
