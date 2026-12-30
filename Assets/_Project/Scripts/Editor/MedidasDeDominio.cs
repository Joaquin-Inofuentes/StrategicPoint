using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using SP.Dominio;

namespace SP.EditorTools
{
    // Medidas de equilibrio de un mapa de Dominio sobre su escena generada: recorridos por NavMesh, lineas de tiro,
    // cobertura junto a cada bandera y una planta cenital. CLI:
    //   XVFB=1 ... -quit -executeMethod SP.EditorTools.MedidasDeDominio.MedirDesdeCli -salida <carpeta>
    public static class MedidasDeDominio
    {
        public const float VelocidadAPie = 5f;            // agent.speed de AiBrain y SoldierMotor
        public static readonly string[] Escenas = { "SC_Dominio", "SC_DominioBruma" };

        public sealed class Mapa
        {
            public DominioDirector Director;
            public Vector3[] Cuarteles = new Vector3[2], Banderas = new Vector3[ReglasDeDominio.CantidadDeBanderas];
        }

        public static Mapa Abrir(string escena)
        {
            var s = EditorSceneManager.OpenScene($"Assets/_Project/Scenes/{escena}.unity", OpenSceneMode.Single);
            var m = new Mapa();
            foreach (var raiz in s.GetRootGameObjects()) if (m.Director == null) m.Director = raiz.GetComponentInChildren<DominioDirector>(true);
            m.Cuarteles[0] = m.Director.cuartelAliado.transform.position;
            m.Cuarteles[1] = m.Director.cuartelEnemigo.transform.position;
            foreach (var b in m.Director.banderas) m.Banderas[b.id] = b.Posicion;
            Physics.SyncTransforms();
            return m;
        }

        // Metros a pie por la NavMesh; -1 si no hay camino completo.
        public static float Recorrido(Vector3 a, Vector3 b)
        {
            var camino = new NavMeshPath();
            if (!NavMesh.SamplePosition(a, out var ha, 4f, NavMesh.AllAreas) || !NavMesh.SamplePosition(b, out var hb, 4f, NavMesh.AllAreas)
                || !NavMesh.CalculatePath(ha.position, hb.position, NavMesh.AllAreas, camino) || camino.status != NavMeshPathStatus.PathComplete) return -1f;
            float d = 0f;
            for (int i = 1; i < camino.corners.Length; i++) d += Vector3.Distance(camino.corners[i - 1], camino.corners[i]);
            return d;
        }

        // Distancia libre a la altura de los ojos en 72 direcciones (tope 80 m).
        public static float[] Lineas(Vector3 p)
        {
            var r = new float[72];
            for (int i = 0; i < r.Length; i++)
            {
                var dir = Quaternion.Euler(0f, i * 5f, 0f) * Vector3.forward;
                r[i] = Physics.Raycast(p + Vector3.up * 1.5f, dir, out var hit, 80f, ~0, QueryTriggerInteraction.Ignore) ? hit.distance : 80f;
            }
            return r;
        }

        public static bool SeVen(Vector3 a, Vector3 b) => !Physics.Linecast(a + Vector3.up * 1.5f, b + Vector3.up * 1.5f, ~0, QueryTriggerInteraction.Ignore);

        // Piezas solidas de al menos 0,8 m a menos de "radio" de un punto (sin contar el terreno ni el piso).
        public static int Coberturas(Vector3 p, float radio)
            => Physics.OverlapSphere(p + Vector3.up * 0.9f, radio, ~0, QueryTriggerInteraction.Ignore)
                .Count(c => !(c is TerrainCollider) && c.bounds.max.y >= p.y + 0.8f && c.bounds.size.x < 30f && c.bounds.size.z < 30f);

        static string F(float v) => v.ToString("0.0", CultureInfo.InvariantCulture);

        public static string Informe(string escena)
        {
            var m = Abrir(escena);
            var t = new StringBuilder($"== {escena}\n");
            t.Append($"cuarteles: aliado {m.Cuarteles[0]} rival {m.Cuarteles[1]}, entre si {F(Recorrido(m.Cuarteles[0], m.Cuarteles[1]))} m\n");
            t.Append("bandera | pos | aliado m (s) | rival m (s) | lineas media m | % >30 m | coberturas 7 m | 14 m | ve cuartel A/R\n");
            for (int i = 0; i < m.Banderas.Length; i++)
            {
                var p = m.Banderas[i];
                float a = Recorrido(m.Cuarteles[0], p), r = Recorrido(m.Cuarteles[1], p);
                var l = Lineas(p);
                t.Append($"{ReglasDeDominio.Letra(i)} | ({F(p.x)}, {F(p.z)}) | {F(a)} ({F(a / VelocidadAPie)}) | {F(r)} ({F(r / VelocidadAPie)}) | {F(l.Average())} | "
                    + $"{l.Count(v => v > 30f) * 100 / l.Length} | {Coberturas(p, 7f)} | {Coberturas(p, 14f)} | {SeVen(p, m.Cuarteles[0])}/{SeVen(p, m.Cuarteles[1])}\n");
            }
            t.Append("entre banderas (m):\n");
            for (int i = 0; i < m.Banderas.Length; i++)
                for (int j = i + 1; j < m.Banderas.Length; j++)
                    t.Append($"{ReglasDeDominio.Letra(i)}{ReglasDeDominio.Letra(j)}={F(Recorrido(m.Banderas[i], m.Banderas[j]))}{(SeVen(m.Banderas[i], m.Banderas[j]) ? "*" : "")} ");
            t.Append("\nentregas de cuartel visibles desde alguna bandera:");
            foreach (var c in new[] { m.Director.cuartelAliado, m.Director.cuartelEnemigo })
                for (int k = 0; k < c.entregas.Length; k++)
                    for (int i = 0; i < m.Banderas.Length; i++)
                        if (SeVen(c.entregas[k].position, m.Banderas[i])) t.Append($" {c.bando}{k}<-{ReglasDeDominio.Letra(i)}({F(Vector3.Distance(c.entregas[k].position, m.Banderas[i]))})");
            return t.Append('\n').ToString();
        }

        // Planta ortografica con banderas (letras por color) y cuarteles.
        public static void Planta(string escena, string ruta)
        {
            var m = Abrir(escena);
            float mitad = m.Banderas.Concat(m.Cuarteles).Max(p => Mathf.Max(Mathf.Abs(p.x), Mathf.Abs(p.z))) + 18f;
            var marcas = new List<GameObject>();
            void Marca(Vector3 p, Color c, float r)
            {
                var g = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                Object.DestroyImmediate(g.GetComponent<Collider>());
                g.transform.position = p + Vector3.up * 14f;
                g.transform.localScale = new Vector3(r * 2f, 0.1f, r * 2f);
                var mat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
                mat.SetColor("_BaseColor", c);
                g.GetComponent<MeshRenderer>().sharedMaterial = mat;
                marcas.Add(g);
            }
            var colores = new[] { Color.cyan, Color.green, Color.white, Color.yellow, new Color(1f, 0.5f, 0f) };
            float radio = mitad * 0.022f;
            for (int i = 0; i < m.Banderas.Length; i++) Marca(m.Banderas[i], colores[i], radio);
            Marca(m.Cuarteles[0], Color.blue, radio * 1.6f);
            Marca(m.Cuarteles[1], Color.red, radio * 1.6f);

            var go = new GameObject("__planta");
            var cam = go.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = mitad;
            cam.farClipPlane = 1500f;
            go.transform.SetPositionAndRotation(new Vector3(0f, 400f, 0f), Quaternion.Euler(90f, 0f, 0f));
            bool niebla = RenderSettings.fog;
            var ambiente = RenderSettings.ambientLight;
            var modo = RenderSettings.ambientMode;
            RenderSettings.fog = false;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.75f, 0.75f, 0.75f);
            var luz = new GameObject("__luz").AddComponent<Light>();   // planta de dia, solo para la foto
            luz.type = LightType.Directional;
            luz.intensity = 2f;
            luz.transform.rotation = Quaternion.Euler(60f, 30f, 0f);
            var rt = new RenderTexture(1200, 1200, 24);
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(1200, 1200, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 1200, 1200), 0, 0);
            tex.Apply();
            Directory.CreateDirectory(Path.GetDirectoryName(ruta));
            File.WriteAllBytes(ruta, tex.EncodeToPNG());
            RenderTexture.active = null;
            cam.targetTexture = null;
            Object.DestroyImmediate(go);
            Object.DestroyImmediate(luz.gameObject);
            foreach (var g in marcas) Object.DestroyImmediate(g);
            RenderSettings.fog = niebla;
            RenderSettings.ambientMode = modo;
            RenderSettings.ambientLight = ambiente;
        }

        public static void MedirDesdeCli()
        {
            var args = System.Environment.GetCommandLineArgs();
            int i = System.Array.IndexOf(args, "-salida");
            string salida = i >= 0 ? args[i + 1] : "Logs/medidas";
            Directory.CreateDirectory(salida);
            var t = new StringBuilder();
            foreach (var e in Escenas)
            {
                if (!File.Exists($"Assets/_Project/Scenes/{e}.unity")) continue;
                t.Append(Informe(e));
                Planta(e, $"{salida}/{e}_planta.png");
            }
            File.WriteAllText($"{salida}/medidas.txt", t.ToString());
            Debug.Log(t.ToString());
        }
    }
}
