using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.AI;
using SP.Red;
using SP.Vida;
using SP.Vida.Plaga;
using SP.Zombis;
using Debug = UnityEngine.Debug;

// -botvida zombis [-tipos id,id] [-video x.mp4] [-atlas x.jpg] [-tsv play.tsv]: banco en Play de la plaga. Una fila por tipo en el tsv;
// falla una columna y el tipo no cuenta. Funciona en el editor en modo Play (VidaZombisPlay.Correr) o en una build.
public sealed class GrabadorVidaZombis : MonoBehaviour
{
    const int Fps = 30;
    static string Arg(string n) { var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Arrancar()
    {
        if (Arg("-botvida") != "zombis") return;
        new GameObject("BancoPlaga").AddComponent<GrabadorVidaZombis>();
    }

    Camera camara; RenderTexture lienzo; Texture2D foto; Process ff; TextMesh cartel;
    int cuadro, errores; string video, atlas, tsv, ultimoError = "";
    readonly List<SupervivienteZombi> objetivos = new List<SupervivienteZombi>();
    SupervivienteZombi victima;

    void AlLog(string msg, string pila, LogType t)
    {
        if (t != LogType.Error && t != LogType.Exception && t != LogType.Assert) return;
        errores++; ultimoError = msg.Replace('\n', ' ').Replace('\t', ' ');
    }

    IEnumerator Start()
    {
        Application.runInBackground = true;
        Time.captureFramerate = Fps;
        video = Arg("-video"); atlas = Arg("-atlas"); tsv = Arg("-tsv") ?? "Docs/FASE_VIDA/zombis/play.tsv";
        Application.logMessageReceived += AlLog;
        var argumentos = Environment.GetCommandLineArgs();
        if (Array.IndexOf(argumentos, "-capitulo") >= 0) { yield return Capitulo(int.Parse(Arg("-capitulo"))); Salir(); yield break; }
        if (Array.IndexOf(argumentos, "-partida") >= 0) { yield return Partida(Arg("-partida")); Salir(); yield break; }
        Escenario();
        yield return null;
        if (Array.IndexOf(argumentos, "-rendimiento") >= 0) { yield return Rendimiento(); Salir(); yield break; }
        var todas = FabricaZombi.Fichas.Todos.OrderBy(f => f.Ataque).ToList();
        var pedidos = Arg("-tipos");
        var lista = pedidos == null ? todas : todas.Where(f => pedidos.Split(',').Any(p => p == f.Id || p == f.Familia)).ToList();
        Debug.Log($"[BOT] banco de la plaga: {lista.Count} tipos");
        var filas = new Dictionary<string, string>();
        if (File.Exists(tsv)) foreach (var l in File.ReadAllLines(tsv).Skip(1)) { var k = l.Split('\t')[0]; if (todas.Any(f => f.Id == k)) filas[k] = l; }
        foreach (var f in lista)
        {
            yield return Probar(f, filas);
            Escribir(filas);   // por tipo: si algo se corta, queda lo medido
        }
        if (ff != null) { ff.StandardInput.Close(); ff.WaitForExit(); }
        if (atlas != null) yield return Atlas(lista);
        Debug.Log("[BOT] FIN banco");
        Salir();
    }

    static void Salir()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.Exit(0);
#else
        Application.Quit();
#endif
    }

    // La plaga dentro de una partida real de olas: bots jugando solos.
    IEnumerator Partida(string arena)
    {
        bool antes = PlagaEnJuego.Activa;
        PlagaEnJuego.Activa = true;
        DontDestroyOnLoad(gameObject);
        SP.Core.SceneLoader.Cargar(SP.Zombis.Olas.MenuDeOlas.Escena(arena));
        SP.Zombis.Olas.JuegoDeOlas juego = null;
        for (int i = 0; i < 900 && (juego == null || juego.Hud == null); i++) { juego = FindFirstObjectByType<SP.Zombis.Olas.JuegoDeOlas>(); yield return null; }
        if (juego == null) { Debug.Log("[BOT] PARTIDA FALLA: no cargo la arena"); PlagaEnJuego.Activa = antes; yield break; }
        errores = 0;
        var a = juego.Arena; a.Automatico = true;
        var vistos = new HashSet<int>(); var tipos = new HashSet<string>();
        lienzo = new RenderTexture(960, 540, 24); foto = new Texture2D(960, 540, TextureFormat.RGB24, false);
        camara = new GameObject("CamaraDelBanco").AddComponent<Camera>(); camara.enabled = false; camara.fieldOfView = 55f;
        video = Arg("-video");
        int ataques = 0;
        var porId = new Dictionary<int, int>();
        var vida = new Dictionary<ZombiVida, float[]>();   // nacio, distancia minima, recorrido
        for (float t = 0f; t < 200f && a.Estado != SP.Zombis.Olas.EstadoDeOlas.Terminada; t += 1f / Fps)
        {
            if (a.Estado == SP.Zombis.Olas.EstadoDeOlas.Preparacion && !a.Automatico) a.EmpezarOla();
            if (a.Estado == SP.Zombis.Olas.EstadoDeOlas.Preparacion && a.Reloj > 1f && t > 1f) a.EmpezarOla();
            ZombiVida foco = null;
            foreach (var e in a.Especiales)
                if (e is ZombiVida z && z.Salud.IsAlive) { vistos.Add(z.Id); tipos.Add(z.Ficha.Codigo); porId[z.Id] = z.Ataques; if (foco == null) foco = z; }
            foreach (var e in a.Especiales)
                if (e is ZombiVida q)
                {
                    if (!vida.TryGetValue(q, out var d)) vida[q] = d = new[] { t, 999f, 0f, 0f };
                    if (!q.Salud.IsAlive) { if (d[3] == 0f) { d[3] = 1f; Debug.Log($"[BOT] murio {q.Ficha.Codigo} vivio={t - d[0]:0.0}s cerca_min={d[1]:0.0}m camino={q.Metros:0.0}m ataques={q.Ataques} pos={q.transform.position}"); } continue; }
                    foreach (var s in a.Supervivientes) if (s.Vivo) d[1] = Mathf.Min(d[1], Vector3.Distance(s.transform.position, q.transform.position));
                }
            var yo = a.Supervivientes[0].transform.position;
            var mira = foco != null ? foco.transform.position : yo;
            camara.transform.position = Vector3.Lerp(camara.transform.position, (yo + mira) * 0.5f + new Vector3(0f, 11f, -11f), 0.05f);
            camara.transform.LookAt((yo + mira) * 0.5f);
            Grabar();
            yield return null;
        }
        foreach (var v in porId.Values) ataques += v;
        foreach (var p in vida) if (p.Key != null && p.Key.Salud.IsAlive) Debug.Log($"[BOT] vivo {p.Key.Ficha.Codigo} cerca_min={p.Value[1]:0.0}m camino={p.Key.Metros:0.0}m ataques={p.Key.Ataques} estado={p.Key.Estado} pos={p.Key.transform.position}");
        int dano = EstadosDeVictima.DanoPorAutor.Where(p => porId.ContainsKey(p.Key)).Sum(p => p.Value);
        if (ff != null) { ff.StandardInput.Close(); ff.WaitForExit(); ff = null; }
        PlagaEnJuego.Activa = antes;
        Debug.Log($"[BOT] PARTIDA arena={arena} ola={a.Ola} zombis_plaga={vistos.Count} tipos={string.Join(",", tipos)} ataques={ataques} dano_plaga={dano} errores={errores} {ultimoError}");
    }

    // Un capitulo de Sal Negra con la plaga prendida: el lider automatico juega.
    IEnumerator Capitulo(int n)
    {
        bool antes = PlagaEnJuego.Activa;
        PlagaEnJuego.Activa = true;
        DontDestroyOnLoad(gameObject);
        SP.Core.SceneLoader.Cargar(SP.Zombis.ModoZombi.Escena(n));
        JuegoZombi juego = null;
        for (int i = 0; i < 900 && (juego == null || juego.Hud == null); i++) { juego = FindFirstObjectByType<JuegoZombi>(); yield return null; }
        if (juego == null) { Debug.Log("[BOT] CAPITULO FALLA: no cargo"); PlagaEnJuego.Activa = antes; yield break; }
        errores = 0; ultimoError = "";
        var nivel = juego.Nivel; nivel.Automatico = true;
        var vistos = new Dictionary<ZombiVida, int>(); var fases = new HashSet<string>();
        for (float t = 0f; t < 300f && nivel.Fase != FaseDelNivel.Completado; t += 1f / Fps)
        {
            fases.Add(nivel.Fase.ToString());
            foreach (var e in nivel.Especiales) if (e is ZombiVida z) vistos[z] = Mathf.Max(z.Ataques, vistos.TryGetValue(z, out var v) ? v : 0);
            yield return null;
        }
        int dano = 0, ataques = vistos.Values.Sum();
        foreach (var p in EstadosDeVictima.DanoPorAutor) dano += p.Value;
        PlagaEnJuego.Activa = antes;
        Debug.Log($"[BOT] CAPITULO {n} fases={string.Join(",", fases)} zombis_plaga={vistos.Count} ataques={ataques} dano_plaga={dano} bajas={nivel.Bajas} derrotas={nivel.Derrotas} errores={errores} {ultimoError}");
    }

    // 100 a la vez: milisegundos de CPU por cuadro (logica + pose) y basura.
    IEnumerator Rendimiento()
    {
        var todas = FabricaZombi.Fichas.Todos;
        var v = new[] { Victima(new Vector3(-3f, 0f, 0f), Vector3.forward), Victima(new Vector3(3f, 0f, 0f), Vector3.forward) };
        foreach (var x in v) { x.Salud.Initialize(x.Salud.ActorId, 10000000); objetivos.Add(x); }
        var zs = new List<ZombiVida>();
        for (int i = 0; i < 100; i++)
        {
            var z = ZombiVida.Crear(null, todas[i % todas.Count], i);
            z.Aparecer(new Vector3((i % 10 - 4.5f) * 2.2f, 0f, 6f + i / 10 * 2.2f));
            z.Alerta = true; z.enabled = false; zs.Add(z);
        }
        float total = 0f, peor = 0f; long basura = 0; int cuadros = 0;
        var reloj = new Stopwatch();
        for (int k = 0; k < Fps * 12; k++)
        {
            long b0 = GC.GetAllocatedBytesForCurrentThread();
            reloj.Restart();
            foreach (var z in zs) if (z.Salud.IsAlive) { z.Paso(1f / Fps, objetivos); z.Animar(1f / Fps); }
            CampoDeEfectos.Paso(1f / Fps, objetivos);
            reloj.Stop();
            if (k > Fps) { float ms = (float)reloj.Elapsed.TotalMilliseconds; total += ms; peor = Mathf.Max(peor, ms); basura += GC.GetAllocatedBytesForCurrentThread() - b0; cuadros++; }
            yield return null;
        }
        Debug.Log($"[BOT] RENDIMIENTO 100 zombis: {total / cuadros:0.00} ms/cuadro, peor {peor:0.0} ms, {basura / cuadros} B/cuadro, errores={errores} {ultimoError}");
    }

    void Escribir(Dictionary<string, string> filas)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(tsv));
        var sb = new StringBuilder("id\tcodigo\tnombre\tataque\tpasa\terrores\tmetros\testados\tpie_min_cm\tsalto_max_grados\tataques\tdano\testados_victima\tefecto_medido\tmuerte\tms_pose\tfalla\n");
        foreach (var f in FabricaZombi.Fichas.Todos.OrderBy(f => f.Ataque)) if (filas.TryGetValue(f.Id, out var l)) sb.Append(l).Append('\n');
        File.WriteAllText(tsv, sb.ToString());
    }

    void Escenario()
    {
        var piso = GameObject.CreatePrimitive(PrimitiveType.Cube);
        piso.name = "Piso"; piso.transform.position = new Vector3(0f, -0.5f, 0f); piso.transform.localScale = new Vector3(80f, 1f, 80f);
        var mat = new Material(Shader.Find("Universal Render Pipeline/Lit")); mat.SetColor("_BaseColor", new Color(0.36f, 0.34f, 0.31f)); mat.SetFloat("_Smoothness", 0f);
        piso.GetComponent<Renderer>().sharedMaterial = mat;
        var rayas = new Material(mat); rayas.SetColor("_BaseColor", new Color(0.3f, 0.29f, 0.27f));
        for (int i = -15; i <= 15; i++)
            foreach (var cruz in new[] { false, true })
            {
                var r = GameObject.CreatePrimitive(PrimitiveType.Cube); DestroyImmediate(r.GetComponent<Collider>());
                r.transform.position = cruz ? new Vector3(0f, 0.001f, i * 2f) : new Vector3(i * 2f, 0.001f, 0f);
                r.transform.localScale = cruz ? new Vector3(60f, 0.004f, 0.04f) : new Vector3(0.04f, 0.004f, 60f);
                r.GetComponent<Renderer>().sharedMaterial = rayas;
            }
        var sol = new GameObject("Sol").AddComponent<Light>(); sol.type = LightType.Directional; sol.intensity = 1.25f; sol.shadows = LightShadows.Soft;
        sol.transform.rotation = Quaternion.Euler(48f, -35f, 0f);
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.45f, 0.46f, 0.5f);

        var fuentes = new List<NavMeshBuildSource> { new NavMeshBuildSource { shape = NavMeshBuildSourceShape.Box, size = new Vector3(80f, 1f, 80f), transform = Matrix4x4.Translate(new Vector3(0f, -0.5f, 0f)) } };
        NavMesh.AddNavMeshData(NavMeshBuilder.BuildNavMeshData(NavMesh.GetSettingsByID(0), fuentes, new Bounds(Vector3.zero, new Vector3(100f, 10f, 100f)), Vector3.zero, Quaternion.identity));

        camara = new GameObject("Camara").AddComponent<Camera>(); camara.fieldOfView = 32f; camara.clearFlags = CameraClearFlags.SolidColor;
        camara.backgroundColor = new Color(0.16f, 0.17f, 0.2f); camara.enabled = false;
        camara.gameObject.AddComponent<AudioListener>();
        lienzo = new RenderTexture(960, 540, 24); foto = new Texture2D(960, 540, TextureFormat.RGB24, false);
        cartel = Rotulo(camara.transform, new Vector3(-0.98f, 0.55f, 2.8f), 0.011f);
    }

    static TextMesh Rotulo(Transform padre, Vector3 pos, float tam)
    {
        var fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        var t = new GameObject("Rotulo").AddComponent<TextMesh>();
        t.transform.SetParent(padre, false); t.transform.localPosition = pos;
        t.font = fuente; t.GetComponent<MeshRenderer>().sharedMaterial = fuente.material;
        t.fontSize = 64; t.characterSize = tam; t.color = Color.white; t.anchor = TextAnchor.UpperLeft;
        return t;
    }

    void Grabar()
    {
        if (video == null || (cuadro++ & 1) != 0) return;
        if (ff == null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(video)));
            ff = Process.Start(new ProcessStartInfo("/usr/local/bin/ffmpeg", $"-loglevel error -y -f rawvideo -pix_fmt rgb24 -s 960x540 -r {Fps / 2} -i - -vf vflip -c:v libx264 -preset veryfast -crf 28 -pix_fmt yuv420p -movflags +faststart \"{video}\"") { UseShellExecute = false, RedirectStandardInput = true });
        }
        camara.targetTexture = lienzo; camara.Render();
        RenderTexture.active = lienzo; foto.ReadPixels(new Rect(0, 0, 960, 540), 0, 0, false); RenderTexture.active = null;
        var d = foto.GetRawTextureData(); ff.StandardInput.BaseStream.Write(d, 0, d.Length);
    }

    void Encuadrar(Vector3 a, Vector3 b, float alto)
    {
        Vector3 medio = (a + b) * 0.5f;
        float d = Mathf.Clamp(Vector3.Distance(a, b) * 1.15f + alto * 1.6f, 5f, 17f);
        var quiero = medio + new Vector3(d * 0.92f, d * 0.42f + 0.6f, -d * 0.12f);
        camara.transform.position = Vector3.Lerp(camara.transform.position, quiero, 0.12f);
        camara.transform.LookAt(medio + Vector3.up * alto * 0.45f);
    }

    SupervivienteZombi Victima(Vector3 donde, Vector3 miraA)
    {
        var go = new GameObject("Victima", typeof(CharacterController));
        go.transform.position = donde + Vector3.up;
        var v = go.AddComponent<SupervivienteZombi>();
        v.Preparar(); v.Salud.Initialize(SupervivienteZombi.PrimerId, 1000); v.SeLevantaSolo = false;
        var cuerpo = GameObject.CreatePrimitive(PrimitiveType.Capsule); DestroyImmediate(cuerpo.GetComponent<Collider>());
        cuerpo.transform.SetParent(go.transform, false); cuerpo.transform.localScale = new Vector3(0.6f, 0.9f, 0.6f);
        var m = new Material(Shader.Find("Universal Render Pipeline/Lit")); m.SetColor("_BaseColor", new Color(0.15f, 0.55f, 0.95f)); cuerpo.GetComponent<Renderer>().sharedMaterial = m;
        var nariz = GameObject.CreatePrimitive(PrimitiveType.Cube); DestroyImmediate(nariz.GetComponent<Collider>());
        nariz.transform.SetParent(go.transform, false); nariz.transform.localPosition = new Vector3(0f, 0.55f, 0.32f); nariz.transform.localScale = new Vector3(0.35f, 0.12f, 0.12f);
        var dir = miraA - donde; dir.y = 0f; go.transform.rotation = Quaternion.LookRotation(dir);
        return v;
    }

    IEnumerator Probar(FichaZombi f, Dictionary<string, string> filas)
    {
        float dt = 1f / Fps;
        errores = 0; ultimoError = "";
        CampoDeEfectos.Limpiar(); EstadosDeVictima.Limpiar();
        ZombiVida z = null;
        try { z = FabricaZombi.Actual.Nuevo(f, Vector3.zero); }
        catch (Exception e) { Debug.LogError(e.ToString()); }
        if (z == null) { filas[f.Id] = $"{f.Id}\t{f.Codigo}\t{f.Nombre}\t{f.Ataque}\tNO\t{errores}\t0\t\t0\t0\t0\t0\t\t\tno\t0\tno se armo: {ultimoError}"; yield break; }
        objetivos.Clear();
        var estados = new HashSet<string>();
        float pieMin = float.MaxValue, salto = 0f;
        var previas = new Dictionary<Transform, Quaternion>(); string clipPrevio = "";
        string efecto = "";

        void Medir()
        {
            estados.Add(z.Estado);
            if (z.Salud.IsAlive && (z.Estado == Clips.Caminar || z.Estado == Clips.Correr || z.Estado == Clips.Quieto) && z.AlturaExtra == 0f)
                foreach (var a in z.Cuerpo.Apoyos)
                {
                    float suela = a.position.y - z.Cuerpo.AltoDePie;
                    if (f.Esqueleto == Esqueleto.Cadena) suela = a.position.y - 0.5f * f.Proporciones[1] * f.Alto * (1f - f.Proporciones[2] * (a.name[a.name.Length - 1] - '0') / CuerpoPlagaCadena.Eslabones);   // cada eslabon tiene su radio
                    if (suela < -0.035f && suela < pieMin) Debug.Log($"[BOT] pie {f.Id} {suela:0.000} estado={z.Estado} apoyo={a.name} y={z.transform.position.y:0.000} modelo={z.transform.GetChild(0).localPosition.y:0.000}");
                    pieMin = Mathf.Min(pieMin, suela);
                }
            foreach (var h in z.Cuerpo.Huesos)
            {
                // Salto de pose entre cuadros en la marcha y en reposo (el golpe y la muerte son rapidos a proposito).
                if (z.Estado == clipPrevio && (z.Estado == Clips.Caminar || z.Estado == Clips.Quieto) && previas.TryGetValue(h, out var q) && h.name.StartsWith("Pierna")) salto = Mathf.Max(salto, Quaternion.Angle(q, h.localRotation));
                previas[h] = h.localRotation;
            }
            clipPrevio = z.Estado;
        }

        IEnumerator Correr(float segundos, string fase, Func<bool> hasta = null)
        {
            for (float t = 0f; t < segundos && (hasta == null || !hasta()); t += dt)
            {
                z.Paso(dt, objetivos);
                CampoDeEfectos.Paso(dt, objetivos);
                if (victima != null)
                {
                    var cmd = new ComandoDeJugador { Mover = new Vector2(0f, 1f), Disparar = true, Habilidad = true, Rumbo = victima.transform.eulerAngles.y };
                    var antes = cmd;
                    EstadosDeVictima.Filtrar(victima, ref cmd);
                    if (cmd.Mover != antes.Mover && !efecto.Contains("movimiento")) efecto += "movimiento ";
                    if (cmd.Disparar != antes.Disparar && !efecto.Contains("arma")) efecto += "arma ";
                    if (Mathf.Abs(Mathf.DeltaAngle(cmd.Rumbo, antes.Rumbo)) > 3f && !efecto.Contains("mira")) efecto += "mira ";
                    if (cmd.Habilidad != antes.Habilidad && !efecto.Contains("curacion")) efecto += "curacion ";
                }
                cartel.text = $"{f.Codigo}  {f.Nombre.ToUpperInvariant()}\n{f.Entrega} + {f.Efecto}\n{fase}" + (victima != null ? $"   dano a la victima: {1000 - victima.Salud.Current}" : "");
                Encuadrar(z.transform.position, victima != null ? victima.transform.position : z.transform.position, f.Alto);
                Grabar();
                yield return null;
                Medir();
            }
        }

        camara.transform.position = new Vector3(7f, 4f, -1f);
        z.Alerta = false; z.DistanciaDeDespertar = 0f; z.SinAtaque = true;
        yield return Correr(1.6f, "en reposo (animacion propia)");
        z.Alerta = true; z.Destino = new Vector3(0f, 0f, 5.2f);
        float m0 = z.Metros;
        yield return Correr(6f, "camina", () => z.Metros - m0 >= 5f);
        z.Corriendo = true; z.Destino = new Vector3(0f, 0f, 9f);
        yield return Correr(1.2f, "corre");
        float metros = z.Metros;

        z.Destino = Vector3.zero; z.Corriendo = false;
        float dist = Mathf.Clamp(z.Ataque.Distancia, 1.2f, 9f);
        z.transform.rotation = Quaternion.identity;
        victima = Victima(z.transform.position + Vector3.forward * dist, z.transform.position);
        objetivos.Add(victima);
        z.Estimular(Estimulo.Disparo, victima.transform.position, 1f);
        z.SinAtaque = false; z.Recarga = 0.6f;
        if (z.Ataque.Disparador == Disparador.AlSerHerido) z.Salud.TakeDamage(5, victima.Salud.ActorId);
        if (z.Ataque.Disparador != Disparador.AlMorir)
        {
            yield return Correr(8f, "ataca", () => z.Ataques > 0 || !z.Salud.IsAlive);
            yield return Correr(3.5f, "efecto");
            bool Nada() { EstadosDeVictima.DanoPorAutor.TryGetValue(z.Id, out var d0); EstadosDeVictima.EstadosPorAutor.TryGetValue(z.Id, out var m0e); return d0 <= 0 && m0e == 0; }
            if (Nada()) yield return Correr(8f, "efecto tardio", () => !Nada());   // huevos, trampas
        }
        else yield return Correr(1f, "se acerca");
        if (z.Salud.IsAlive)
        {
            z.SinAtaque = true; z.Invisible = false;
            z.Salud.TakeDamage(Mathf.Min(10, z.Salud.Current - 1), victima.Salud.ActorId);
            yield return Correr(0.7f, "recibe dano");
            z.Salud.TakeDamage(1000000, victima.Salud.ActorId);
        }
        yield return Correr(z.Ataque.Disparador == Disparador.AlMorir ? 4f : 1.6f, "muere");

        bool muerte = !z.Salud.IsAlive && z.Estado == Clips.Morir;
        int ataques = z.Ataques + (z.Ataque.Disparador == Disparador.AlMorir && muerte ? 1 : 0);
        EstadosDeVictima.DanoPorAutor.TryGetValue(z.Id, out var dano);
        EstadosDeVictima.EstadosPorAutor.TryGetValue(z.Id, out var mascara);
        var nombres = string.Join(",", Enum.GetValues(typeof(EstadoV)).Cast<EstadoV>().Where(e => (mascara & (1 << (int)e)) != 0));
        var reloj = Stopwatch.StartNew();
        for (int i = 0; i < 300; i++) z.Cuerpo.Posar(Clips.Caminar, i * dt, i * 0.04f);
        float ms = (float)reloj.Elapsed.TotalMilliseconds / 300f;

        var fallas = new List<string>();
        if (errores > 0) fallas.Add("errores: " + ultimoError);
        if (metros < 4f) fallas.Add("no camino");
        foreach (var e in new[] { Clips.Caminar, Clips.Correr, Clips.Morir }) if (!estados.Contains(e)) fallas.Add("sin clip " + e);
        if (z.Ataque.Disparador == Disparador.Cercania && !estados.Contains(Clips.Atacar)) fallas.Add("sin clip atacar");
        if (!estados.Contains(f.ClipPropio)) fallas.Add("sin clip propio");
        if (pieMin < -0.035f) fallas.Add("pie bajo el piso");
        if (pieMin > 0.035f) fallas.Add("flota");
        if (salto > 40f) fallas.Add("salto de pose");
        if (ataques < 1) fallas.Add("no ataco");
        if (dano <= 0 && mascara == 0) fallas.Add("sin efecto en la victima");
        if (!muerte) fallas.Add("no murio");
        if (ms > 0.3f) fallas.Add("pose cara");
        var inv = CultureInfo.InvariantCulture;
        filas[f.Id] = string.Join("\t", f.Id, f.Codigo, f.Nombre, f.Ataque, fallas.Count == 0 ? "SI" : "NO", errores, metros.ToString("0.0", inv), string.Join(",", estados.OrderBy(x => x, StringComparer.Ordinal)),
            (pieMin * 100f).ToString("0.0", inv), salto.ToString("0.0", inv), ataques, dano, nombres, efecto.Trim(), muerte ? "si" : "no", ms.ToString("0.000", inv), string.Join("; ", fallas));
        Debug.Log($"[BOT] {f.Codigo} {f.Nombre}: {(fallas.Count == 0 ? "PASA" : "FALLA " + string.Join("; ", fallas))} dano={dano} estados={nombres}");

        CampoDeEfectos.Limpiar(); EstadosDeVictima.Limpiar();
        objetivos.Clear();
        Destroy(victima.gameObject); victima = null;
        z.Retirar(); Destroy(z.gameObject);
        yield return null;
    }

    // Atlas: cada tipo en su animacion propia, id y codigo bajo cada celda. 2560 px de ancho, 5 columnas.
    IEnumerator Atlas(List<FichaZombi> lista)
    {
        const int Col = 5, W = 512, H = 540;
        int filas = (lista.Count + Col - 1) / Col;
        var hoja = new Texture2D(W * Col, H * Mathf.Max(1, filas), TextureFormat.RGB24, false);
        hoja.SetPixels32(Enumerable.Repeat(new Color32(30, 32, 38, 255), hoja.width * hoja.height).ToArray());
        var rt = new RenderTexture(W, H, 24);
        var celda = new Texture2D(W, H, TextureFormat.RGB24, false);
        cartel.gameObject.SetActive(false);
        var rotulo = Rotulo(camara.transform, new Vector3(-0.66f, -0.6f, 2.8f), 0.0095f);
        for (int i = 0; i < lista.Count; i++)
        {
            var f = lista[i];
            var raiz = new GameObject("atlas");
            var c = FabricaZombi.Actual.Armar(f, raiz.transform);
            c.Posar(f.ClipPropio, 0.55f, 0f);
            raiz.transform.rotation = Quaternion.Euler(0f, 35f, 0f);
            float alto = Mathf.Max(f.Alto, f.Esqueleto == Esqueleto.Bipedo ? 1.9f : 2.3f);
            camara.fieldOfView = 30f;
            // Encuadre por lo que ocupa de verdad: nada cortado y con lugar para el rotulo.
            var limites = new Bounds(Vector3.up, Vector3.one * 0.5f); bool primero = true;
            foreach (var r in raiz.GetComponentsInChildren<Renderer>()) { if (primero) { limites = r.bounds; primero = false; } else limites.Encapsulate(r.bounds); }
            float radio = Mathf.Max(limites.extents.y * 1.22f, Mathf.Max(limites.extents.x, limites.extents.z) * 1.12f);
            float lejos = radio / Mathf.Tan(15f * Mathf.Deg2Rad) + limites.extents.z;
            var centro = limites.center - Vector3.up * radio * 0.1f;
            camara.transform.position = centro + new Vector3(0f, lejos * 0.14f, lejos);
            camara.transform.LookAt(centro);
            rotulo.text = $"{f.Codigo}  {f.Nombre}\n{f.Id} · {f.Entrega}+{f.Efecto}";
            yield return null;
            c.Posar(f.ClipPropio, 0.55f, 0f);
            camara.targetTexture = rt; camara.Render();
            RenderTexture.active = rt; celda.ReadPixels(new Rect(0, 0, W, H), 0, 0, false); RenderTexture.active = null;
            hoja.SetPixels32((i % Col) * W, (filas - 1 - i / Col) * H, W, H, celda.GetPixels32());
            DestroyImmediate(raiz);
        }
        hoja.Apply();
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(atlas)));
        File.WriteAllBytes(atlas, hoja.EncodeToJPG(88));
    }
}
