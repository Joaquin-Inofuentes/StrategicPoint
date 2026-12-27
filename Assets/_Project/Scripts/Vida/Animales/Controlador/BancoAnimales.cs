using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using SP.Combat;
using SP.Core;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace SP.Vida.Fauna
{
    // Banco de prueba en Play (VIDA-ANI-PLAY): cada tipo recorre en su carril el guion quieto -> caminar 5 m -> correr -> disparo ->
    // ataque a un maniqui con Health -> dano -> muerte, y se mide en vivo. Escribe una fila por tipo en play.tsv y, con -vidavideo, un video.
    // Argumentos: -vidaids a,b,c | -vidafam x,y (vacio = todos) -vidatsv ruta -vidavideo ruta.mp4
    public sealed class BancoAnimales : MonoBehaviour
    {
        public const int Carriles = 6, Cps = 30;
        public const string Tsv = "Docs/FASE_VIDA/animales/play.tsv";
        public const string Cabecera = "id\tcodigo\tnombre\tresultado\tfallas\terrores\tmetros\tvelPaso\testados\tfloto_cm\thundio_cm\tpatina_pct\tsalto_grados\tdano\tmuerte\tms_medio\tsegundos";
        public Action Terminado;

        sealed class Carril
        {
            public AnimalVida a; public Health maniqui; public TextMesh cartel; public Vector3 origen;
            public int fase; public float t; public Quaternion[] rot; public Vector3[] apoyo; public bool[] apoyado;
            public float floto, hundio, patina, patinaBase, salto, total, ms; public int cuadros, errores;
            public readonly HashSet<string> estados = new HashSet<string>(); public float metrosPaso, segPaso, metrosAntes; public readonly List<string> fallas = new List<string>();
            public Quaternion rumbo; public string clipPrevio; public float estable; public float yMin; public string salto_en = "";
        }

        readonly List<Carril> carriles = new List<Carril>();
        readonly Queue<FichaAnimal> cola = new Queue<FichaAnimal>();
        readonly Dictionary<string, string> filas = new Dictionary<string, string>();
        readonly FabricaAnimales fabrica = new FabricaAnimales();
        Camera camara; Process ff; RenderTexture rt; Texture2D foto; string video;
        int hechos, total;

        static string Arg(string n) { var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }

        IEnumerator Start()
        {
            Time.captureFramerate = Cps;
            Application.logMessageReceived += AlLog;
            var cat = FabricaAnimales.Cargar();
            var ids = Arg("-vidaids"); var fams = Arg("-vidafam");
            var listaIds = ids != null ? new HashSet<string>(ids.Split(',')) : null;
            var listaFam = fams != null ? new HashSet<string>(fams.Split(',')) : null;
            foreach (var f in cat.Todos)
                if ((listaIds == null || listaIds.Contains(f.Id)) && (listaFam == null || listaFam.Contains(f.Familia))) cola.Enqueue(f);
            total = cola.Count;
            video = Arg("-vidavideo");
            Escena();
            for (int i = 0; i < Carriles; i++) carriles.Add(new Carril { origen = new Vector3((i % 3 - 1) * 16f, 0f, (i / 3) * 18f) });
            foreach (var c in carriles) Siguiente(c);
            yield return null;
            int cuadro = 0;
            var reloj = new Stopwatch();
            while (hechos < total)
            {
                float dt = 1f / Cps;
                foreach (var c in carriles)
                {
                    if (c.a == null) continue;
                    Guion(c, dt);
                    if (c.a == null) continue;
                    reloj.Restart();
                    try { c.a.Paso(dt); }
                    catch (Exception e) { Debug.LogException(e); c.errores++; }
                    reloj.Stop(); c.ms += (float)reloj.Elapsed.TotalMilliseconds; c.cuadros++; c.total += dt;
                    Medir(c, dt);
                }
                if (video != null && cuadro % 3 == 0) Cuadro(cuadro);
                cuadro++;
                yield return null;
            }
            Guardar();
            if (ff != null) { ff.StandardInput.Close(); ff.WaitForExit(60000); }
            Application.logMessageReceived -= AlLog;
            Debug.Log($"[BANCO] FIN {hechos} tipos");
            Terminado?.Invoke();
        }

        void AlLog(string msg, string pila, LogType tipo)
        {
            if (tipo != LogType.Exception && tipo != LogType.Error && tipo != LogType.Assert) return;
            if (pila.Contains("UnityEditor.Search") || msg.Contains("SearchDatabase")) return;   // indexador del Editor, no es del juego
            foreach (var c in carriles) if (c.a != null) c.errores++;
        }

        void Escena()
        {
            var piso = GameObject.CreatePrimitive(PrimitiveType.Plane);
            piso.transform.localScale = new Vector3(40f, 1f, 40f);
            piso.GetComponent<Renderer>().sharedMaterial = SP.Enemigos.KitDeEnemigo.Material("fauna_piso", new Color(0.36f, 0.42f, 0.33f), 0.02f);
            var sol = new GameObject("Sol").AddComponent<Light>();
            sol.type = LightType.Directional; sol.intensity = 1.25f; sol.transform.rotation = Quaternion.Euler(48f, -35f, 0f);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.5f, 0.52f, 0.56f); RenderSettings.fog = false;
            camara = new GameObject("CamaraBanco").AddComponent<Camera>();
            camara.gameObject.AddComponent<AudioListener>();
            camara.clearFlags = CameraClearFlags.SolidColor; camara.backgroundColor = new Color(0.62f, 0.72f, 0.82f); camara.fieldOfView = 40f;
        }

        static TextMesh Cartel(Transform padre, float tam)
        {
            var t = new GameObject("Cartel", typeof(TextMesh)).GetComponent<TextMesh>();
            t.transform.SetParent(padre, false);
            t.font = SP.Presentation.FuentesBelicas.Para(0);
            t.GetComponent<MeshRenderer>().sharedMaterial = t.font.material;
            t.fontSize = 64; t.characterSize = tam; t.anchor = TextAnchor.MiddleCenter; t.color = Color.black;
            return t;
        }

        void Siguiente(Carril c)
        {
            if (c.a != null) { fabrica.Devolver(c.a.gameObject); c.a = null; }
            if (c.maniqui != null) Destroy(c.maniqui.gameObject);
            if (c.cartel != null) Destroy(c.cartel.gameObject);
            if (cola.Count == 0) return;
            var f = cola.Dequeue();
            c.fase = 0; c.t = 0f; c.floto = c.hundio = c.patina = c.patinaBase = c.salto = c.total = c.ms = 0f; c.cuadros = c.errores = 0;
            c.estados.Clear(); c.fallas.Clear(); c.metrosPaso = c.segPaso = 0f; c.clipPrevio = null; c.rot = null; c.salto_en = "";
            try
            {
                var go = fabrica.Crear(f.Id, c.origen, Quaternion.identity, transform);
                c.a = go.GetComponent<AnimalVida>();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                filas[f.Id] = string.Join("\t", f.Id, f.Codigo, f.Nombre, "FALLA", "no se pudo crear: " + e.Message.Replace('\n', ' ').Replace('\t', ' '));
                hechos++; Siguiente(c); return;
            }
            c.a.Autonomo = false; c.a.Manual = true;
            if (f.Acuatico) c.a.NivelDelAgua = c.origen.y;
            c.rot = new Quaternion[c.a.Cuerpo.Huesos.Count];
            c.apoyo = new Vector3[c.a.Cuerpo.Apoyos.Count]; c.apoyado = new bool[c.apoyo.Length];
            c.cartel = Cartel(transform, 0.1f);
            c.cartel.text = f.Codigo + "  " + f.Nombre;
            c.cartel.transform.position = c.origen + new Vector3(0f, 0.05f, -2.2f);
        }

        // fases: 0 quieto 1.2 s, 1 rutina (clip propio se ve aparte), 2 camina 5 m, 3 corre, 4 disparo, 5 ataca, 6 dano, 7 muere
        void Guion(Carril c, float dt)
        {
            var a = c.a; c.t += dt;
            var f = a.Ficha;
            switch (c.fase)
            {
                case 0: if (c.t > 1.2f) Pasar(c, 1); break;
                case 1:
                    if (c.t > 1.8f) { c.metrosAntes = a.MetrosTotales; a.IrA(c.origen + a.transform.forward * 60f, false); Pasar(c, 2); }
                    break;
                case 2:
                {
                    float m = a.MetrosTotales - c.metrosAntes;
                    if (m > 0f) c.segPaso += dt;
                    c.metrosPaso = m;
                    if (m >= 5f || c.t > Mathf.Max(4f, 7f / Mathf.Max(0.02f, f.VelPaso))) { a.IrA(a.transform.position + a.transform.forward * 60f, true); Pasar(c, 3); }
                    break;
                }
                case 3:
                    if (c.t > 1.4f) { a.Parar(); Volver(c); a.Estimular(Estimulo.Disparo, a.transform.position + a.transform.forward * 6f, 1f); Pasar(c, 4); }
                    break;
                case 4:
                    if (c.t > 2f)
                    {
                        if (!c.estados.Contains(AnimalVida.EstadoDeReaccion(f.Reaccion))) c.fallas.Add("reaccion " + f.Reaccion + " no vista");
                        a.Calmar(); Volver(c);
                        var m = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                        m.name = "Maniqui"; m.transform.localScale = new Vector3(0.4f, 0.5f, 0.4f);
                        m.transform.position = a.transform.position + a.transform.forward * (a.Alcance * 0.8f) + Vector3.up * 0.5f;
                        m.GetComponent<Renderer>().sharedMaterial = SP.Enemigos.KitDeEnemigo.Material("fauna_maniqui", new Color(0.8f, 0.3f, 0.2f), 0.1f);
                        c.maniqui = m.AddComponent<Health>(); c.maniqui.Initialize(800000 + hechos, 1000);
                        a.Atacar(c.maniqui); Pasar(c, 5);
                    }
                    break;
                case 5:
                    if (c.t > CuerpoAnimal.SegundosDeAtaque + 0.2f)
                    {
                        float hecho = 1000 - c.maniqui.Current;
                        if (f.Dano > 0 && Mathf.Abs(hecho - f.Dano) > f.Dano * 0.2f) c.fallas.Add($"dano {hecho} de {f.Dano}");
                        a.Vida.TakeDamage(Mathf.Max(1, a.Vida.MaxHealth / 5), -1); Pasar(c, 6);
                    }
                    break;
                case 6:
                    if (c.t > 0.9f) { a.Vida.TakeDamage(100000, -1); Pasar(c, 7); }
                    break;
                case 7:
                    if (c.t > 2f) { Cerrar(c); hechos++; Siguiente(c); }
                    break;
            }
        }

        void Volver(Carril c)
        {
            var p = c.a.transform.position; var d = c.origen - p; d.y = 0f;
            c.a.transform.position = new Vector3(c.origen.x, p.y, c.origen.z);
            c.clipPrevio = null; for (int i = 0; i < c.apoyado.Length; i++) c.apoyado[i] = false;   // el traslado no es patinar
        }

        static void Pasar(Carril c, int fase) { c.fase = fase; c.t = 0f; }

        void Medir(Carril c, float dt)
        {
            var a = c.a; var cuerpo = a.Cuerpo;
            c.estados.Add(a.Estado);
            bool cambio = a.Clip != c.clipPrevio; c.clipPrevio = a.Clip;
            // el patinaje se mide andando derecho: al girar en redondo los apoyos pivotan
            bool girando = Quaternion.Angle(c.rumbo, a.transform.rotation) > 0.5f; c.rumbo = a.transform.rotation;
            // saltos de pose entre cuadros (30 cps)
            for (int i = 0; i < cuerpo.Huesos.Count; i++)
            {
                var q = cuerpo.Huesos[i].localRotation;
                if (c.cuadros > 2 && a.Clip != SP.Vida.Clips.Morir && a.Clip != SP.Vida.Clips.Dano && a.Clip != SP.Vida.Clips.Atacar)
                {
                    float g = Quaternion.Angle(q, c.rot[i]);
                    if (g > c.salto) { c.salto = g; c.salto_en = cuerpo.Huesos[i].name + " en " + a.Clip; }
                }
                c.rot[i] = q;
            }
            bool enPiso = a.AlturaDeVuelo < 0.01f && a.SegundosEnClip > 0.25f && a.Vida.IsAlive;
            bool marcha = a.Clip == SP.Vida.Clips.Caminar || a.Clip == SP.Vida.Clips.Correr;
            float avance = a.Clip == SP.Vida.Clips.Caminar ? a.Ficha.VelPaso * dt : a.Ficha.VelCorre * dt;
            for (int i = 0; i < c.apoyo.Length && i < Postura.MaxPies; i++)
            {
                var p = cuerpo.Apoyos[i].position; bool planta = cuerpo.Apoyado[i];
                if (enPiso && planta)
                {
                    float y = p.y - c.origen.y;
                    c.floto = Mathf.Max(c.floto, y); c.hundio = Mathf.Max(c.hundio, -y);
                    if (marcha && c.apoyado[i] && !cambio && !girando && a.Ficha.Esqueleto != Esqueleto.Cadena)
                    {
                        var d = p - c.apoyo[i]; d.y = 0f;
                        c.patina += d.magnitude; c.patinaBase += avance;

                    }
                }
                c.apoyo[i] = p; c.apoyado[i] = enPiso && planta;
            }
        }

        void Cerrar(Carril c)
        {
            var a = c.a; var f = a.Ficha;
            var caja = a.Cuerpo.Caja_(); float fondo = caja.min.y + a.transform.position.y - c.origen.y;
            bool muerte = !a.Vida.IsAlive && a.Estado == "muerto" && Mathf.Abs(fondo) < 0.06f;
            float vel = c.segPaso > 0.3f ? c.metrosPaso / c.segPaso : 0f;
            float patina = c.patinaBase > 0.01f ? 100f * c.patina / c.patinaBase : 0f;
            float ms = c.cuadros > 0 ? c.ms / c.cuadros : 0f;
            if (c.errores > 0) c.fallas.Add("errores de consola " + c.errores);
            if (c.metrosPaso < 4f) c.fallas.Add($"camino {c.metrosPaso:0.0} m");
            if (Mathf.Abs(vel - f.VelPaso) > f.VelPaso * 0.2f) c.fallas.Add($"velocidad {vel:0.00} de {f.VelPaso:0.00}");
            foreach (var e in new[] { "quieto", "caminando", "corriendo", "atacando", "herido", "muerto" }) if (!c.estados.Contains(e)) c.fallas.Add("sin estado " + e);
            if (c.floto > 0.031f) c.fallas.Add($"flota {c.floto * 100f:0.0} cm");
            if (c.hundio > 0.031f) c.fallas.Add($"se hunde {c.hundio * 100f:0.0} cm");
            if (patina > 10f) c.fallas.Add($"patina {patina:0}%");
            if (c.salto > 20.5f) c.fallas.Add($"salto de pose {c.salto:0} grados ({c.salto_en})");
            if (!muerte) c.fallas.Add($"muerte incompleta (fondo {fondo * 100f:0} cm)");
            var inv = CultureInfo.InvariantCulture;
            filas[f.Id] = string.Join("\t", f.Id, f.Codigo, f.Nombre, c.fallas.Count == 0 ? "OK" : "FALLA", c.fallas.Count == 0 ? "-" : string.Join("; ", c.fallas),
                c.errores.ToString(), c.metrosPaso.ToString("0.0", inv), vel.ToString("0.00", inv), string.Join(",", c.estados), (c.floto * 100f).ToString("0.0", inv),
                (c.hundio * 100f).ToString("0.0", inv), patina.ToString("0", inv), c.salto.ToString("0", inv), a.DanoHecho.ToString("0", inv), muerte ? "si" : "no",
                ms.ToString("0.000", inv), c.total.ToString("0.0", inv));
            Debug.Log("[BANCO] " + filas[f.Id]);
            if (hechos % 12 == 11) Guardar();
        }

        void Guardar()
        {
            var ruta = Arg("-vidatsv") ?? Tsv;
            var todo = new SortedDictionary<string, string>(StringComparer.Ordinal);
            if (File.Exists(ruta))
                foreach (var l in File.ReadAllLines(ruta)) { var t = l.IndexOf('\t'); if (t > 0 && !l.StartsWith("id\t")) todo[l.Substring(0, t)] = l; }
            foreach (var kv in filas) todo[kv.Key] = kv.Value;
            var sb = new StringBuilder(Cabecera + "\n");
            foreach (var l in todo.Values) sb.Append(l).Append('\n');
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(ruta)));
            File.WriteAllText(ruta, sb.ToString());
        }

        // ------------------------------------------------------------- video: la camara pasa por los 6 carriles en una grilla fija
        void Cuadro(int cuadro)
        {
            const int An = 1280, Al = 720, Cw = An / 3, Ch = Al / 2;
            if (rt == null) { rt = new RenderTexture(Cw, Ch, 24); foto = new Texture2D(An, Al, TextureFormat.RGB24, false); camara.enabled = false; }
            var activa = RenderTexture.active;
            for (int i = 0; i < carriles.Count; i++)
            {
                var c = carriles[i];
                var foco = c.a != null ? c.a.transform.position : c.origen;
                float alto = c.a != null ? c.a.Cuerpo.Alto : 1f, largo = c.a != null ? Mathf.Max(c.a.Cuerpo.Largo, c.a.Cuerpo.Radio * 2f) : 1f;
                float d = Mathf.Max(0.5f, Mathf.Max(alto * 1.9f, largo * 1.35f));
                var mira = foco + Vector3.up * alto * 0.45f;
                camara.transform.position = mira + new Vector3(d * 0.95f, d * 0.45f, d * 0.75f);
                camara.transform.LookAt(mira);
                camara.targetTexture = rt; camara.nearClipPlane = 0.02f; camara.farClipPlane = d * 4.5f;
                if (c.cartel != null)
                {
                    float h = 2f * Vector3.Distance(camara.transform.position, mira) * Mathf.Tan(camara.fieldOfView * 0.5f * Mathf.Deg2Rad);
                    c.cartel.transform.position = mira + camara.transform.up * (h * 0.43f) - camara.transform.forward * 0f;
                    c.cartel.transform.rotation = camara.transform.rotation; c.cartel.characterSize = h * 0.0095f;
                }
                camara.Render();
                RenderTexture.active = rt;
                foto.ReadPixels(new Rect(0, 0, Cw, Ch), (i % 3) * Cw, (1 - i / 3) * Ch, false);
            }
            RenderTexture.active = activa; camara.targetTexture = null;
            if (ff == null)
            {
                ff = Process.Start(new ProcessStartInfo("ffmpeg", $"-loglevel error -y -f rawvideo -pix_fmt rgb24 -s {An}x{Al} -r 10 -i - -vf vflip -c:v libx264 -preset veryfast -crf 28 -pix_fmt yuv420p \"{video}\"") { UseShellExecute = false, RedirectStandardInput = true });
            }
            var b = foto.GetRawTextureData(); ff.StandardInput.BaseStream.Write(b, 0, b.Length);
        }
    }
}
