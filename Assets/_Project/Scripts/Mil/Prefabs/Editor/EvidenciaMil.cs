using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Combat;
using SP.Mil.Piezas.Modelo;
using SP.Mil.Piezas.Vista;
using SP.Mil.Piezas.Controlador;

namespace SP.Mil.Piezas.EditorMil
{
    // Evidencia visual renderizada por Unity (XVFB=1): atlas 10x10 cada 100 distintos y cuadros de video de piezas en uso.
    //   -executeMethod SP.Mil.Piezas.EditorMil.EvidenciaMil.Atlas [-milDesde 1]
    //   -executeMethod SP.Mil.Piezas.EditorMil.EvidenciaMil.Video
    public static class EvidenciaMil
    {
        public const string Salida = "Docs/FASE_MIL/prefabs";
        const int Lado = 256;

        static List<string> Aceptados()
        {
            FuenteDeFichas.Registrar(); ArmadoDePieza.Vaciar();
            return Conteo.Medir(CatalogoDePiezas.Actual.Todos).Aceptados;
        }

        static Camera Escenario()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.45f, 0.47f, 0.52f);
            var sol = new GameObject("Sol").AddComponent<Light>();
            sol.type = LightType.Directional; sol.intensity = 1.5f; sol.color = new Color(1f, 0.96f, 0.9f); sol.transform.rotation = Quaternion.Euler(45f, -30f, 0f);
            var relleno = new GameObject("Relleno").AddComponent<Light>();
            relleno.type = LightType.Directional; relleno.intensity = 0.5f; relleno.color = new Color(0.7f, 0.8f, 1f); relleno.transform.rotation = Quaternion.Euler(20f, 140f, 0f);
            var cam = new GameObject("Camara").AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.23f, 0.25f, 0.29f);
            cam.orthographic = true; cam.nearClipPlane = 0.01f; cam.farClipPlane = 500f;
            return cam;
        }

        static Bounds Limites(GameObject go)
        {
            var rs = go.GetComponentsInChildren<MeshRenderer>(false);
            var b = rs.Length > 0 ? rs[0].bounds : new Bounds(go.transform.position, Vector3.one);
            foreach (var r in rs) b.Encapsulate(r.bounds);
            return b;
        }

        static void Encuadrar(Camera cam, Bounds b, float aspecto, float margen = 1.08f)
        {
            var giro = Quaternion.Euler(24f, -125f, 0f);
            cam.transform.rotation = giro;
            var inv = Quaternion.Inverse(giro);
            float ex = 0f, ey = 0f;
            for (int i = 0; i < 8; i++)
            {
                var p = inv * Vector3.Scale(b.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                ex = Mathf.Max(ex, Mathf.Abs(p.x)); ey = Mathf.Max(ey, Mathf.Abs(p.y));
            }
            cam.orthographicSize = Mathf.Max(ey, ex / aspecto) * margen;
            cam.transform.position = b.center - cam.transform.forward * (b.size.magnitude + 10f);
        }

        static Texture2D Foto(Camera cam, RenderTexture rt)
        {
            cam.targetTexture = rt; cam.Render();
            var antes = RenderTexture.active; RenderTexture.active = rt;
            var t = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
            t.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0); t.Apply();
            RenderTexture.active = antes; cam.targetTexture = null;
            return t;
        }

        public static void Atlas()
        {
            var args = Environment.GetCommandLineArgs();
            int i0 = Array.IndexOf(args, "-milDesde");
            int desde = i0 >= 0 && i0 + 1 < args.Length && int.TryParse(args[i0 + 1], out var d) ? d : 1;
            var ids = Aceptados();
            var cam = Escenario();
            var rt = new RenderTexture(Lado, Lado - 20, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
            Directory.CreateDirectory(Salida);
            for (int bloque = (desde - 1) / 100; bloque * 100 < ids.Count; bloque++)
            {
                var lote = ids.Skip(bloque * 100).Take(100).ToList();
                if (lote.Count < 100 && ids.Count >= 1000) { }   // el ultimo puede ser parcial
                var atlas = new Texture2D(Lado * 10, Lado * 10, TextureFormat.RGB24, false);
                atlas.SetPixels32(Enumerable.Repeat(new Color32(30, 32, 38, 255), atlas.width * atlas.height).ToArray());
                for (int n = 0; n < lote.Count; n++)
                {
                    var go = new VistaDePiezas().Armar(CatalogoDePiezas.Actual.Buscar(lote[n]), null);
                    Encuadrar(cam, Limites(go), Lado / (float)(Lado - 20));
                    var foto = Foto(cam, rt);
                    int x = n % 10 * Lado, y = (9 - n / 10) * Lado;
                    atlas.SetPixels(x, y + 20, Lado, Lado - 20, foto.GetPixels());
                    Escribir(atlas, x + 4, y + 4, $"{bloque * 100 + n + 1} {lote[n]}", Lado - 6);
                    UnityEngine.Object.DestroyImmediate(foto); UnityEngine.Object.DestroyImmediate(go);
                }
                atlas.Apply();
                int numero = bloque * 100 + lote.Count;
                var ruta = $"{Salida}/atlas_{numero:0000}.jpg";
                File.WriteAllBytes(ruta, atlas.EncodeToJPG(85));
                UnityEngine.Object.DestroyImmediate(atlas);
                Debug.Log("[MIL-PRE] " + ruta);
                ArmadoDePieza.Vaciar();
            }
        }

        static readonly Dictionary<char, string> Fuente = new Dictionary<char, string>
        {
            {'a',"010101111101101"},{'b',"110101110101110"},{'c',"011100100100011"},{'d',"110101101101110"},{'e',"111100110100111"},{'f',"111100110100100"},{'g',"011100101101011"},
            {'h',"101101111101101"},{'i',"111010010010111"},{'j',"001001001101010"},{'k',"101101110101101"},{'l',"100100100100111"},{'m',"101111111101101"},{'n',"110101101101101"},
            {'o',"010101101101010"},{'p',"110101110100100"},{'q',"010101101111011"},{'r',"110101110101101"},{'s',"011100010001110"},{'t',"111010010010010"},{'u',"101101101101111"},
            {'v',"101101101101010"},{'w',"101101111111101"},{'x',"101101010101101"},{'y',"101101010010010"},{'z',"111001010100111"},{'-',"000000111000000"},{'_',"000000000000111"},
            {'0',"111101101101111"},{'1',"010110010010111"},{'2',"111001111100111"},{'3',"111001111001111"},{'4',"101101111001001"},{'5',"111100111001111"},{'6',"111100111101111"},
            {'7',"111001001001001"},{'8',"111101111101111"},{'9',"111101111001111"}
        };

        static void Escribir(Texture2D t, int x, int y, string s, int ancho)
        {
            int paso = Mathf.Min(8, ancho / Mathf.Max(1, s.Length));
            int e = paso >= 8 ? 2 : 1;
            foreach (var c in s.ToLowerInvariant())
            {
                if (Fuente.TryGetValue(c, out var bits))
                    for (int i = 0; i < 15; i++)
                        if (bits[i] == '1')
                            for (int dx = 0; dx < e; dx++) for (int dy = 0; dy < 2; dy++) t.SetPixel(x + i % 3 * e + dx, y + (4 - i / 3) * 2 + dy, Color.white);
                x += paso;
            }
        }

        // Cuadros 1280x720 de 10 piezas en uso por cada bloque de 100 (Temp/mil_video/<bloque>/f0000.jpg); ffmpeg los une despues.
        public static void Video()
        {
            var ids = Aceptados();
            var rt = new RenderTexture(1280, 720, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4, hideFlags = HideFlags.HideAndDontSave };   // sobrevive a NewScene
            for (int bloque = 0; bloque * 100 < ids.Count; bloque++)
            {
                var lote = ids.Skip(bloque * 100).Take(100).ToList();
                var elegidas = Enumerable.Range(0, Math.Min(10, lote.Count)).Select(k => lote[k * lote.Count / Math.Min(10, lote.Count)]).ToList();
                var carpeta = $"Temp/mil_video/{bloque * 100 + lote.Count:0000}";
                Directory.CreateDirectory(carpeta);
                int cuadro = 0;
                foreach (var id in elegidas) cuadro = Escena(id, rt, carpeta, cuadro);
                Debug.Log($"[MIL-PRE] video {carpeta}: {cuadro} cuadros");
            }
        }

        static int Escena(string id, RenderTexture rt, string carpeta, int cuadro)
        {
            const int cuadros = 36; const float dt = 1f / 12f;
            var cam = Escenario();
            var piso = GameObject.CreatePrimitive(PrimitiveType.Cube);
            piso.transform.position = new Vector3(0f, -0.52f, 0f); piso.transform.localScale = new Vector3(200f, 1f, 200f);
            piso.GetComponent<MeshRenderer>().sharedMaterial = SP.Ambiente.KitDeAmbiente.Solido("mil_piso", new Color(0.33f, 0.34f, 0.3f));
            ArmadoDePieza.Vaciar();
            var ficha = CatalogoDePiezas.Actual.Buscar(id);
            var fab = FabricaDePiezas.Actual; fab.Vaciar();
            var go = fab.Crear(id, Vector3.zero, Quaternion.identity);
            var bala = new GameObject("Bala"); var proj = bala.AddComponent<Projectile>();
            var mf = GameObject.CreatePrimitive(PrimitiveType.Cube); mf.transform.SetParent(bala.transform, false);
            UnityEngine.Object.DestroyImmediate(mf.GetComponent<Collider>()); bala.SetActive(false);
            var pool = new GameObject("Pool").AddComponent<ProjectilePool>(); pool.Registrar(); pool.Configure(proj, 24);
            var arma = go.GetComponent<ArmaMil>(); var veh = go.GetComponent<VehiculoMil>(); var it = go.GetComponent<InteractuableMil>();
            var vista = go.GetComponent<VistaPiezaMil>();
            var inicial = Limites(go);
            var cartel = ficha.Texto("nombre", id);
            for (int n = 0; n < cuadros; n++)
            {
                if (arma != null && n >= 6) { arma.TryFire(vista.Boca.position, go.transform.forward); if (arma.Municion == 0) arma.Recargar(); arma.Tick(dt); foreach (var p in Projectile.ActiveInstances.ToArray()) if (p.gameObject.activeSelf) p.Tick(dt * 0.02f); }
                if (veh != null) { veh.Motor.Drive(1f, n > 18 ? 0.8f : 0f, dt); vista.Tick(dt, veh.Motor.CurrentSpeed); if (ficha.Texto("traccion") == "aire" && n < 18) go.transform.position += Vector3.up * dt * 2f; }
                if (it != null && arma == null) { if (n == 8 || n == 22) { if (ficha.Clase == ClaseDePieza.Destructible && n == 22) it.Danar(100000); else it.Interact(null); } float t = n < 22 ? (n - 8) / 6f : 1f; if (n >= 8) vista.Estado(it.Estado, Mathf.Clamp01(t)); vista.Tick(dt); }
                var b = inicial; b.center += new Vector3(go.transform.position.x, go.transform.position.y, go.transform.position.z);
                Encuadrar(cam, b, 16f / 9f, 1.5f);
                var foto = Foto(cam, rt);
                var rotulo = new Color(0.08f, 0.09f, 0.11f);
                for (int y = 0; y < 34; y++) for (int x = 0; x < 640; x++) foto.SetPixel(x, y, rotulo);
                Escribir(foto, 12, 10, $"{id}  {cartel}  {ficha.Clase}".Replace(' ', '_'), 620);
                foto.Apply();
                File.WriteAllBytes($"{carpeta}/f{cuadro:0000}.jpg", foto.EncodeToJPG(80));
                UnityEngine.Object.DestroyImmediate(foto);
                cuadro++;
            }
            foreach (var p in Projectile.ActiveInstances.ToArray()) if (p.gameObject.activeSelf) pool.Release(p);
            Projectile.ActiveInstances.Clear(); ProjectilePool.ReiniciarActivo();
            if (veh != null) SP.Vehicles.Vehicle.Todos.Remove(veh.Vehiculo);
            fab.Vaciar();
            return cuadro;
        }
    }
}
