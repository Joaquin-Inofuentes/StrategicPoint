using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using SP.Combat;
using SP.Core;
using SP.Vida.Gente;
using Debug = UnityEngine.Debug;

namespace SP.Vida.Gente
{
    // Banco de prueba en Play (SC_Vida_Civiles_Banco se arma por codigo): 8 carriles; cada tipo hace
    // aparece → quieto → camina 5 m → corre → disparo → reaccion → rutina junto a un maniqui → dano → muerte.
    // Escribe una fila por tipo en play.tsv y graba un video de lo que se ve.
    [DefaultExecutionOrder(1000)]
    public sealed class BancoCiviles : MonoBehaviour
    {
        public string[] ids = new string[0];
        public string tsv = "Docs/FASE_VIDA/civiles/play.tsv";
        public string video = "";
        public bool medirRendimiento;
        public const string Cabecera = "id\tresultado\texcepciones\tmetros\tvel_caminar\tvel_correr\testados\tpiso_min_cm\tdesliz_pct\tsalto_grados\treaccion\treaccion_ok\trutina_mov\tdano_ok\tmuerte_ok\tms_cuadro\tmotivo";

        sealed class Carril
        {
            public FichaCivil f; public CivilVida c; public GameObject go; public Health maniqui; public Vector3 origen;
            public readonly HashSet<string> estados = new HashSet<string>();
            public float metros, velCam, velCor, pisoMin = 1f, desliz, salto, rutinaMov, ms; public int apoyos, muestrasMs;
            public bool reaccionOk, danoOk, muerteOk, flota; public string detalle = "";
            public Vector3 aI, aD; public float fI, fD; public string clipPrevio; public Quaternion[] prev;
            public string dondeSalto = "", dondePiso = ""; public Vector3 manoMin, manoMax; public bool vigilar;
        }

        readonly List<Carril> carriles = new List<Carril>();
        int errores; string primerError = "";
        Camera cam; RenderTexture rt; Texture2D lectura; Process ff;
        const int Ancho = 1600, Alto = 720;
        int cuadrosGrabados;
        readonly List<string> subtitulos = new List<string>();

        IEnumerator Start()
        {
            Application.logMessageReceived += AlLog;
            Time.captureFramerate = 30;
            Escenario();
            yield return null;
            var catalogo = CargaCiviles.Catalogo;
            var fabrica = new FabricaCiviles(catalogo);
            var fichas = ids.Select(i => catalogo.Buscar(i)).Where(f => f != null).ToList();
            for (int k = 0; k < fichas.Count; k += 8)
            {
                yield return Grupo(fabrica, fichas.GetRange(k, Mathf.Min(8, fichas.Count - k)));
                Debug.Log($"[BANCO] {Mathf.Min(k + 8, fichas.Count)}/{fichas.Count}");
            }
            if (medirRendimiento) yield return Rendimiento(fabrica);
            if (ff != null) { ff.StandardInput.Close(); ff.WaitForExit(120000); }
            GuardarSubtitulos();
            Debug.Log("[BANCO] FIN errores=" + errores);
            Application.logMessageReceived -= AlLog;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.Exit(0);
#else
            Application.Quit();
#endif
        }

        void AlLog(string msg, string pila, LogType tipo)
        {
            if (tipo == LogType.Exception || tipo == LogType.Error || tipo == LogType.Assert) { errores++; if (primerError.Length == 0) primerError = msg.Replace('\n', ' ').Replace('\t', ' '); }
        }

        void Escenario()
        {
            var piso = GameObject.CreatePrimitive(PrimitiveType.Plane);
            piso.transform.localScale = new Vector3(8f, 1f, 8f);
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit")); mat.color = new Color(0.36f, 0.38f, 0.34f);
            piso.GetComponent<Renderer>().sharedMaterial = mat;
            var sol = new GameObject("Sol").AddComponent<Light>(); sol.type = LightType.Directional; sol.intensity = 1.25f; sol.shadows = LightShadows.Soft;
            sol.transform.rotation = Quaternion.Euler(45f, 25f, 0f);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.55f, 0.57f, 0.62f);
            cam = new GameObject("Camara").AddComponent<Camera>(); cam.tag = "MainCamera";
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.62f, 0.72f, 0.82f);
            cam.fieldOfView = 30f;
            cam.transform.position = new Vector3(0f, 4.6f, -17f); cam.transform.LookAt(new Vector3(0f, 0.9f, -1.5f));
            rt = new RenderTexture(Ancho, Alto, 24); cam.targetTexture = rt;
            lectura = new Texture2D(Ancho, Alto, TextureFormat.RGB24, false);
            if (!string.IsNullOrEmpty(video))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(video)));
                ff = Process.Start(new ProcessStartInfo("/usr/local/bin/ffmpeg", $"-loglevel error -y -f rawvideo -pix_fmt rgb24 -s {Ancho}x{Alto} -r 30 -i - -vf vflip -r 15 -c:v libx264 -preset veryfast -crf 30 -pix_fmt yuv420p -movflags +faststart \"{Path.GetFullPath(video)}\"") { UseShellExecute = false, RedirectStandardInput = true });
            }
        }

        void Capturar()
        {
            if (ff == null) return;
            cam.Render();
            var antes = RenderTexture.active; RenderTexture.active = rt;
            lectura.ReadPixels(new Rect(0, 0, Ancho, Alto), 0, 0, false);
            RenderTexture.active = antes;
            var d = lectura.GetRawTextureData();
            ff.StandardInput.BaseStream.Write(d, 0, d.Length);
            cuadrosGrabados++;
        }

        static string Reloj(int cuadro)
        {
            float s = cuadro / 30f;
            return $"{(int)s / 3600}:{(int)s / 60 % 60:00}:{(s % 60f).ToString("00.00", System.Globalization.CultureInfo.InvariantCulture)}";
        }

        void Subtitulo(int desde, int hasta, float x, float y, string texto, int tam) =>
            subtitulos.Add($"Dialogue: 0,{Reloj(desde)},{Reloj(hasta)},R,,0,0,0,,{{\\pos({(int)x},{(int)y})\\fs{tam}}}{texto}");

        void Rotular(Vector3 mundo, string texto, int desde, int tam)
        {
            var p = cam.WorldToScreenPoint(mundo);
            Subtitulo(desde, cuadrosGrabados, p.x, Alto - p.y, texto, tam);
        }

        void Titulo(string texto)
        {
            if (tituloActual != null && cuadrosGrabados > tituloDesde) Subtitulo(tituloDesde, cuadrosGrabados, Ancho * 0.5f, 60f, tituloActual, 40);
            tituloActual = texto; tituloDesde = cuadrosGrabados;
        }
        string tituloActual; int tituloDesde;

        void GuardarSubtitulos()
        {
            if (string.IsNullOrEmpty(video)) return;
            var cabeza = "[Script Info]\nScriptType: v4.00+\nPlayResX: " + Ancho + "\nPlayResY: " + Alto +
                "\n\n[V4+ Styles]\nFormat: Name, Fontname, Fontsize, PrimaryColour, OutlineColour, BorderStyle, Outline, Alignment\nStyle: R,DejaVu Sans,22,&H00FFFFFF,&H00000000,1,2,5\n\n[Events]\nFormat: Layer, Start, End, Style, Name, MarginL, MarginR, MarginV, Effect, Text\n";
            File.WriteAllText(video + ".ass", cabeza + string.Join("\n", subtitulos) + "\n");
        }

        // ---------------- un grupo
        IEnumerator Grupo(FabricaCiviles fabrica, List<FichaCivil> fichas)
        {
            carriles.Clear(); RefugiosCiviles.Puntos.Clear(); CivilVida.Heridos.Clear();
            errores = 0; primerError = "";
            int desde = cuadrosGrabados;
            for (int i = 0; i < fichas.Count; i++)
            {
                var car = new Carril { f = fichas[i] };
                car.origen = new Vector3((i - (fichas.Count - 1) * 0.5f) * 2.35f, 0f, 0f);
                try
                {
                    car.go = fabrica.Crear(car.f.Id, car.origen, Quaternion.Euler(0f, 180f, 0f), transform);
                    car.c = car.go.GetComponent<CivilVida>();
                    car.c.AutoPaso = false; car.c.Ambulante = false;
                    car.prev = new Quaternion[car.c.Cuerpo.Huesos.Count];
                }
                catch (System.Exception e) { Debug.LogException(e); }
                var man = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                man.name = "maniqui"; man.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
                man.transform.position = car.origen + new Vector3(0.75f, 0.3f, 0.2f); man.transform.SetParent(transform, true);
                car.maniqui = man.AddComponent<Health>(); car.maniqui.Initialize(800000 + i, 100);
                carriles.Add(car);
            }

            // quieto
            Titulo("aparece · quieto");
            foreach (var k in carriles) if (k.c != null) { k.c.Ambulante = false; }
            yield return Correr(1.0f, null);
            // camina 5 m hacia la camara
            Titulo("camina 5 m");
            foreach (var k in carriles) if (k.c != null) Forzar(k.c, "caminar", Clips.Caminar, k.origen + new Vector3(0f, 0f, -5f), k.f.VelocidadCaminar);
            var inicio = carriles.Select(k => k.c != null ? k.c.transform.position : Vector3.zero).ToArray();
            float tCam = 0f;
            yield return Correr(8f, k =>
            {
                if (k.c.Estado == "caminar") { var d = k.c.transform.position - inicio[carriles.IndexOf(k)]; d.y = 0f; k.velCam = d.magnitude / Mathf.Max(0.1f, tCam); k.metros = Mathf.Max(k.metros, d.magnitude); }
            }, () => { tCam += Time.deltaTime; return carriles.All(k => k.c == null || k.c.Estado != "caminar"); });
            // corre de vuelta
            Titulo("corre");
            foreach (var k in carriles) if (k.c != null) { k.c.transform.rotation = Quaternion.identity; Forzar(k.c, "volver", Clips.Correr, k.origen, k.f.VelocidadCorrer); }
            inicio = carriles.Select(k => k.c != null ? k.c.transform.position : Vector3.zero).ToArray(); float tCor = 0f;
            yield return Correr(4f, k =>
            {
                if (k.c.Estado == "volver") { var d = k.c.transform.position - inicio[carriles.IndexOf(k)]; d.y = 0f; k.velCor = d.magnitude / Mathf.Max(0.1f, tCor); }
            }, () => { tCor += Time.deltaTime; return carriles.All(k => k.c == null || k.c.Estado != "volver"); });
            foreach (var k in carriles) if (k.c != null) { k.c.transform.rotation = Quaternion.Euler(0f, 180f, 0f); }
            yield return Correr(0.6f, null);

            // disparo
            Titulo("disparo → reaccion");
            foreach (var k in carriles)
            {
                if (k.c == null) continue;
                if (k.f.Reaccion == "socorre") { k.maniqui.TakeDamage(40, -1); CivilVida.Heridos.Add(k.maniqui); }
            }
            var amenazas = carriles.Select(k => k.origen + new Vector3(-0.8f, 0f, -9f)).ToArray();
            var antesReac = carriles.Select(k => k.c != null ? k.c.transform.position : Vector3.zero).ToArray();
            for (int i = 0; i < carriles.Count; i++)
            {
                var k = carriles[i]; if (k.c == null) continue;
                // cada carril ve solo SU refugio (si no, se va al del vecino)
                RefugiosCiviles.Puntos.Clear();
                if (k.f.Reaccion == "corre" || k.f.Reaccion == "esconde") RefugiosCiviles.Puntos.Add(k.origen + new Vector3(0f, 0f, k.f.Reaccion == "corre" ? 3.6f : Mathf.Min(2.5f, k.f.VelocidadCaminar * 2.4f)));
                k.c.Estimular(Estimulo.Disparo, amenazas[i], 1f);
            }
            yield return Correr(4.5f, k => Reaccion(k, amenazas[carriles.IndexOf(k)], antesReac[carriles.IndexOf(k)]));

            // rutina junto al maniqui
            Titulo("rutina");
            CivilVida.Heridos.Clear();
            foreach (var k in carriles)
            {
                if (k.c == null) continue;
                k.c.Reiniciar(k.origen, Quaternion.Euler(0f, 180f, 0f)); k.c.Ambulante = false;
                k.vigilar = false; k.manoMin = Vector3.one * 99f; k.manoMax = -k.manoMin;
            }
            yield return Correr(5f, k =>
            {
                if (k.c.Estado != "rutina") return;
                var cu = k.c.Cuerpo;
                var p = cu.Raiz.InverseTransformPoint(cu.Nodo(Hueso.ManoD).position) + cu.Raiz.InverseTransformPoint(cu.Nodo(Hueso.ManoI).position) * 0.73f
                    + cu.Raiz.InverseTransformPoint(cu.Nodo(Hueso.Cabeza).TransformPoint(new Vector3(0f, cu.HCabeza, 0f))) * 0.51f;
                k.manoMin = Vector3.Min(k.manoMin, p); k.manoMax = Vector3.Max(k.manoMax, p);
                k.rutinaMov = (k.manoMax - k.manoMin).magnitude;
            });

            // dano y muerte
            Titulo("recibe daño");
            foreach (var k in carriles) if (k.c != null) { int v = k.c.Salud.Current; k.c.Salud.TakeDamage(10, -1); k.danoOk = k.c.Salud.Current < v; }
            yield return Correr(0.5f, k => { if (k.c.Estado == "herido") k.estados.Add("herido"); });
            Titulo("muere");
            foreach (var k in carriles) if (k.c != null) k.c.Salud.TakeDamage(999, -1);
            yield return Correr(2.0f, null);
            var cabezas = carriles.Select(k => k.c != null ? k.c.Cuerpo.Nodo(Hueso.Cabeza).position : Vector3.zero).ToArray();
            yield return Correr(0.6f, null);
            for (int i = 0; i < carriles.Count; i++)
            {
                var k = carriles[i]; if (k.c == null) continue;
                var cu = k.c.Cuerpo;
                float y = cu.Raiz.InverseTransformPoint(cu.Nodo(Hueso.Cabeza).position).y;
                k.muerteOk = k.c.Estado == "muerto" && y < 0.3f * cu.H && (cu.Nodo(Hueso.Cabeza).position - cabezas[i]).magnitude < 0.02f && k.danoOk && k.estados.Contains("herido");
            }

            Escribir();
            Titulo(null);
            for (int i = 0; i < carriles.Count; i++)
            {
                var k = carriles[i];
                Rotular(k.origen + new Vector3(0f, 2.45f + (i % 2) * 0.45f, 0f), k.f.Codigo + "\\N" + k.f.Nombre, desde, 22);
                if (k.go != null) Destroy(k.go); if (k.maniqui != null) Destroy(k.maniqui.gameObject);
            }
            yield return null;
        }

        // Ordena al civil ir a un punto con un clip (el banco maneja caminar y correr sin estimulo).
        static void Forzar(CivilVida c, string estado, string clip, Vector3 destino, float vel)
        {
            c.Ordenar(estado, clip);
            c.Ir(destino, vel);
        }

        IEnumerator Correr(float segundos, System.Action<Carril> cadaCuadro, System.Func<bool> cortar = null)
        {
            float t = 0f;
            while (t < segundos)
            {
                yield return null;
                float dt = Time.deltaTime; t += dt;
                foreach (var k in carriles)
                {
                    if (k.c == null) continue;
                    var reloj = Stopwatch.StartNew();
                    k.c.Paso(dt);
                    reloj.Stop(); k.ms += (float)reloj.Elapsed.TotalMilliseconds; k.muestrasMs++;
                    Vigilar(k);
                    k.estados.Add(k.c.Estado);
                    cadaCuadro?.Invoke(k);
                }
                Capturar();
                if (cortar != null && cortar()) break;
            }
        }

        // Reglas de animacion medidas en vivo.
        void Vigilar(Carril k)
        {
            var cu = k.c.Cuerpo; var clip = k.c.ClipActual;
            var h = cu.Huesos;
            for (int i = 0; i < h.Count; i++)
            {
                var q = h[i].localRotation;
                if (k.vigilar) { float a = Quaternion.Angle(k.prev[i], q); if (a > k.salto) { k.salto = a; k.dondeSalto = h[i].name + " " + k.clipPrevio + ">" + clip + " t=" + k.c.TiempoDeClip.ToString("F2"); } }
                k.prev[i] = q;
            }
            k.vigilar = true;
            bool acostado = k.c.Estado == "tirado" || k.c.Estado == "muerto" || k.c.Estado == "herido";
            var pi = cu.Apoyos[0].position; var pd = cu.Apoyos[1].position;
            if (!acostado)
            {
                if (Mathf.Min(pi.y, pd.y) < k.pisoMin) { k.pisoMin = Mathf.Min(pi.y, pd.y); k.dondePiso = k.clipPrevio + ">" + clip + " t=" + k.c.TiempoDeClip.ToString("F2"); }
                bool loco = clip == Clips.Caminar || clip == Clips.Correr || clip == CuerpoCivil.Agachado;
                float fa = loco ? cu.Fase(clip, k.c.Metros) : 0f, ap = cu.Apoyo(clip);
                if ((!loco || fa < ap || Mathf.Repeat(fa + 0.5f, 1f) < ap) && k.c.TiempoDeClip > k.c.DuracionDeMezcla && Mathf.Min(pi.y, pd.y) > 0.03f) k.flota = true;
                if (loco && k.clipPrevio == clip && k.c.TiempoDeClip > k.c.DuracionDeMezcla + 0.1f)
                {
                    float z = cu.Zancada(clip), fI = cu.Fase(clip, k.c.Metros), fD = Mathf.Repeat(fI + 0.5f, 1f);
                    if (fI < ap && k.fI < ap && fI > k.fI) { var d = pi - k.aI; d.y = 0f; k.desliz += d.magnitude / z; k.apoyos++; }
                    if (fD < ap && k.fD < ap && fD > k.fD) { var d = pd - k.aD; d.y = 0f; k.desliz += d.magnitude / z; k.apoyos++; }
                }
                if (loco) { k.fI = cu.Fase(clip, k.c.Metros); k.fD = Mathf.Repeat(k.fI + 0.5f, 1f); }
            }
            k.aI = pi; k.aD = pd; k.clipPrevio = clip;
        }

        void Reaccion(Carril k, Vector3 amenaza, Vector3 antes)
        {
            var c = k.c; var cu = c.Cuerpo;
            float cabeza = cu.Raiz.InverseTransformPoint(cu.Nodo(Hueso.Cabeza).position).y;
            float manoI = cu.Raiz.InverseTransformPoint(cu.Nodo(Hueso.ManoI).position).y, manoD = cu.Raiz.InverseTransformPoint(cu.Nodo(Hueso.ManoD).position).y;
            var mov = c.transform.position - antes; mov.y = 0f;
            float lejos = Vector3.Distance(c.transform.position, amenaza) - Vector3.Distance(antes, amenaza);
            bool ok = false; string d = "";
            switch (k.f.Reaccion)
            {
                case "corre": ok = lejos > 3f && (c.Estado == "huir" || c.Estado == "refugio"); d = "se aleja " + lejos.ToString("F1") + " m"; break;
                case "tirado": ok = cabeza < 0.35f * cu.H && mov.magnitude < 0.6f; d = "cabeza a " + cabeza.ToString("F2"); break;
                case "congela": ok = c.Estado == "congelado" && mov.magnitude < 0.2f; d = "se movio " + mov.magnitude.ToString("F2"); break;
                case "manos": ok = manoI > cu.AltoHombro && manoD > cu.AltoHombro; d = "manos a " + manoD.ToString("F2"); break;
                case "socorre": { var dist = c.transform.position - k.maniqui.transform.position; dist.y = 0f; ok = c.Estado == "socorrer" && dist.magnitude < 1.2f && cabeza < 0.85f * cu.H; d = "a " + dist.magnitude.ToString("F2") + " m del herido"; break; }
                case "esconde": ok = c.Estado == "esconder" && cabeza < 0.75f * cu.H; d = c.Estado + " cabeza a " + cabeza.ToString("F2"); break;
                case "grita": ok = c.Estado == "gritar" && manoD > cu.AltoHombro + 0.05f; d = "avisos " + c.AvisosDados; break;
                case "filma":
                    {
                        var hacia = amenaza - c.transform.position; hacia.y = 0f;
                        ok = c.Estado == "filmar" && cu.Nodo(Hueso.Telefono).gameObject.activeSelf && Vector3.Angle(c.transform.forward, hacia) < 25f && manoD > cu.AltoHombro - 0.1f * cu.H;
                        d = "angulo " + Vector3.Angle(c.transform.forward, hacia).ToString("F0"); break;
                    }
            }
            if (ok) k.reaccionOk = true;
            k.detalle = d;
        }

        void Escribir()
        {
            var filas = new Dictionary<string, string>();
            if (File.Exists(tsv)) foreach (var l in File.ReadAllLines(tsv).Skip(1)) { var i = l.IndexOf('\t'); if (i > 0) filas[l.Substring(0, i)] = l; }
            foreach (var k in carriles)
            {
                var mal = new List<string>();
                if (k.c == null) mal.Add("no se armo");
                float desliz = k.apoyos > 0 ? k.desliz / k.apoyos * 100f : 100f, ms = k.muestrasMs > 0 ? k.ms / k.muestrasMs : 99f;
                if (errores > 0) mal.Add("errores de consola: " + primerError);
                if (k.metros < 4f) mal.Add("camino " + k.metros.ToString("F1"));
                if (Mathf.Abs(k.velCam - k.f.VelocidadCaminar) > 0.2f * k.f.VelocidadCaminar) mal.Add("vel caminar");
                if (Mathf.Abs(k.velCor - k.f.VelocidadCorrer) > 0.2f * k.f.VelocidadCorrer) mal.Add("vel correr");
                if (k.pisoMin < -0.03f) mal.Add("pie bajo el piso (" + k.dondePiso + ")");
                if (k.flota) mal.Add("flota");
                if (desliz > 10f) mal.Add("desliza");
                if (k.salto > 20f) mal.Add("salto de pose (" + k.dondeSalto + ")");
                if (!k.reaccionOk) mal.Add("reaccion: " + k.detalle);
                if (k.rutinaMov < 0.04f) mal.Add("rutina quieta");
                if (!k.danoOk) mal.Add("sin dano");
                if (!k.muerteOk) mal.Add("muerte incompleta");
                var c = System.Globalization.CultureInfo.InvariantCulture;
                filas[k.f.Id] = string.Join("\t", k.f.Id, mal.Count == 0 ? "OK" : "FALLA", errores.ToString(), k.metros.ToString("F1", c), k.velCam.ToString("F2", c), k.velCor.ToString("F2", c),
                    string.Join(",", k.estados), (k.pisoMin * 100f).ToString("F1", c), desliz.ToString("F1", c), k.salto.ToString("F0", c), k.f.Reaccion, k.reaccionOk ? "si" : "no",
                    k.rutinaMov.ToString("F2", c), k.danoOk ? "si" : "no", k.muerteOk ? "si" : "no", ms.ToString("F3", c), string.Join("; ", mal));
                Debug.Log("[BANCO] " + k.f.Id + " " + (mal.Count == 0 ? "OK" : "FALLA " + string.Join("; ", mal)));
            }
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(tsv)));
            File.WriteAllLines(tsv, new[] { Cabecera }.Concat(filas.OrderBy(x => x.Key, System.StringComparer.Ordinal).Select(x => x.Value)));
        }

        // 100 civiles a la vez: ms de CPU y basura por cuadro de su logica y animacion.
        IEnumerator Rendimiento(FabricaCiviles fabrica)
        {
            var todos = fabrica.Catalogo.Todos; var lista = new List<CivilVida>();
            for (int i = 0; i < 100; i++)
            {
                var go = fabrica.Crear(todos[i % todos.Count].Id, new Vector3((i % 20 - 9.5f) * 1.3f, 0f, (i / 20) * 1.6f - 3f), Quaternion.Euler(0f, 180f, 0f), transform);
                var c = go.GetComponent<CivilVida>(); c.AutoPaso = false; c.Ambulante = false; lista.Add(c);
            }
            for (int i = 0; i < 30; i++) { yield return null; foreach (var c in lista) c.Paso(Time.deltaTime); }
            double ms = 0; long basura = 0; int n = 90;
            for (int i = 0; i < n; i++)
            {
                yield return null;
                long b = System.GC.GetAllocatedBytesForCurrentThread();
                var reloj = Stopwatch.StartNew();
                for (int j = 0; j < lista.Count; j++) lista[j].Paso(Time.deltaTime);
                reloj.Stop();
                basura += System.GC.GetAllocatedBytesForCurrentThread() - b; ms += reloj.Elapsed.TotalMilliseconds;
                Capturar();
            }
            var texto = $"instancias=100\tms_por_cuadro={ms / n:F2}\tbytes_por_cuadro={basura / n}\n";
            File.WriteAllText(Path.Combine(Path.GetDirectoryName(Path.GetFullPath(tsv)), "rendimiento.tsv"), texto);
            Debug.Log("[BANCO] rendimiento " + texto);
            foreach (var c in lista) Destroy(c.gameObject);
        }
    }
}
