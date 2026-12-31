using System.Linq;
using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using SP.Actors;
using SP.Core;
using SP.Combat;
using Unity.Collections;
using SP.Player;
using SP.Tutorial;
using SP.Mision;
using SP.Niveles;
using SP.Operacion;
using SP.Vehicles;
using SP.Dominio;
using SP.Interaction;
using SP.CameraSystem;
using SP.Zombis;
using SP.Zombis.Olas;
using Debug = UnityEngine.Debug;

// Solo para la copia de compilacion: -bot menu|tutorial|n1|n2|n3|n4|n5|dominio|tipos|z1..z7|zolas[_Arena] -video salida.mp4 [-tope segundos]
public partial class Grabador : MonoBehaviour
{
    int Fps = 12;
    string modo, salida; float tope = 1500f; int cuadros; Process ff; bool fin;
    TutorialAutoPlayer auto;
    static string Arg(string n) { var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Arrancar()
    {
        if (Arg("-bot") == null || Arg("-bot").StartsWith("vida") || FindFirstObjectByType<Grabador>() != null) return;   // [vida] esos bots tienen su grabador
        var g = new GameObject("Grabador"); DontDestroyOnLoad(g); var c = g.AddComponent<Grabador>();
        c.modo = ModoMil(Arg("-bot")); c.salida = Arg("-video"); if (Arg("-tope") != null) c.tope = float.Parse(Arg("-tope"));
    }
    string T => $"{cuadros / Fps / 60:00}:{cuadros / Fps % 60:00}";
    void Log(string s) => Debug.Log($"[BOT] {s}");
    StreamWriter logv; FileStream pcm; int canales, hz;
    string TV => $"{cuadros / Fps / 60:00}:{cuadros / Fps % 60:00}.{cuadros % Fps * 1000 / Fps:000}";
    void AlLog(string msg, string pila, LogType tipo)
    {
        if (logv == null) return;
        logv.WriteLine($"[video {TV}] [juego {Time.time:0.00}s] [{tipo}] {msg}");
        if (tipo == LogType.Exception || tipo == LogType.Error) logv.WriteLine(pila);
    }

    void Start()
    {
        if (sinGrabar) return;   // solo se usa su piloto (recorrido de la historia, GrabadorHistoria.cs)
        Application.runInBackground = true;
        Application.SetStackTraceLogType(LogType.Log, StackTraceLogType.None);
        Application.SetStackTraceLogType(LogType.Warning, StackTraceLogType.None);
        if (modo == "exhibicion") Fps = int.Parse(Environment.GetEnvironmentVariable("SP_FPS") ?? "24");
        if (Arg("-fps") != null) Fps = int.Parse(Arg("-fps"));
        limpio = Environment.GetCommandLineArgs().Contains("-limpio");
        Time.captureFramerate = Fps;
        logv = new StreamWriter(salida + ".log") { AutoFlush = true };
        Application.logMessageReceived += AlLog;
        hz = AudioSettings.outputSampleRate; canales = AudioSettings.speakerMode == AudioSpeakerMode.Mono ? 1 : 2;
        pcm = File.Create(salida + ".f32");
        bool audio = AudioRenderer.Start();
        File.WriteAllText(salida + ".audio", $"{hz} {canales}");
        Log($"Audio offline={audio} {hz} Hz {canales} canales");
        StartCoroutine(Grabar()); StartCoroutine(Jugar());
    }

    // "-limpio": capturas sin interfaz para el material de prensa (los botones siguen respondiendo al bot).
    bool limpio;
    void LateUpdate()
    {
        if (!limpio) return;
        foreach (var c in FindObjectsByType<Canvas>(FindObjectsSortMode.None)) if (c.renderMode != RenderMode.WorldSpace) c.enabled = false;
    }

    Texture2D cuadro;
    IEnumerator Grabar()
    {
        while (!fin)
        {
            yield return new WaitForEndOfFrame();
            // Captura con ReadPixels a una textura RGB24 propia: con OpenGL, CaptureScreenshotAsTexture devuelve un formato que no es
            // rgb24/argb/rgba y el video salia triplicado y rayado. (Arreglo tomado del grabador de sub21.)
            if (cuadro == null) cuadro = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
            var t = cuadro; t.ReadPixels(new Rect(0, 0, t.width, t.height), 0, 0, false);
            if (ff == null)
            {
                var pix = t.format == TextureFormat.RGB24 ? "rgb24" : t.format == TextureFormat.ARGB32 ? "argb" : "rgba";
                ff = Process.Start(new ProcessStartInfo("/usr/local/bin/ffmpeg", $"-loglevel error -y -f rawvideo -pix_fmt {pix} -s {t.width}x{t.height} -r {Fps} -i - -vf vflip -c:v libx264 -preset veryfast -crf 27 -pix_fmt yuv420p -g {Fps * 4} -movflags +frag_keyframe+empty_moov \"{salida}\"") { UseShellExecute = false, RedirectStandardInput = true });
                Log("Grabando " + t.width + "x" + t.height + " " + pix);
            }
            int n = AudioRenderer.GetSampleCountForCaptureFrame();
            using (var buf = new NativeArray<float>(n * canales, Allocator.Temp))
            {
                AudioRenderer.Render(buf);
                var bytes = new byte[buf.Length * 4]; Buffer.BlockCopy(buf.ToArray(), 0, bytes, 0, bytes.Length); pcm.Write(bytes, 0, bytes.Length);
            }
            var d = t.GetRawTextureData(); ff.StandardInput.BaseStream.Write(d, 0, d.Length);
            if (++cuadros % (Fps * 30) == 0) Log("marca de tiempo del video; escena=" + SceneManager.GetActiveScene().name + EstadoTxt());
        }
    }

    static string EscenaDe(string modo)
    {
        if (modo.StartsWith("zolas")) return MenuDeOlas.Escena(modo.Length > 6 ? modo.Substring(6) : "Estacion");
        if (modo.Length == 2 && modo[0] == 'z') return ModoZombi.Escena(modo[1] - '0');
        switch (modo)
        {
            case "tutorial": return "SC_Tutorial";
            case "mision": return SP.Campana.MisionActiva.Actual != null ? SP.Campana.MisionActiva.Actual.Mapa : SP.Campana.Libreta.Por(0).Mapa;   // con "-mision a1c1m1"
            case "moba": return SP.Moba.JuegoMoba.Escena;
            case "historia": return "SC_Gameplay";   // el primer capitulo que muestra; el recorrido lo hace Historia()
            case "n1": return "SC_Gameplay";
            case "n3": return "SC_Nivel3";
            case "n4": return "SC_Nivel4";
            case "n5": return "SC_Nivel5";
            case "dominio": case "tipos": return "SC_Dominio"; case "exhibicion": case "bruma": return "SC_DominioBruma";
            case "desfile": return SP.Bestiario.DesfileDeBestiario.Escena;
            case "poligono": return MenuDeOlas.Escena(MenuDeOlas.Arenas[0]);
            case "vias": case "temporal": return EscenaDeClima(modo);   // [sub12]
            case "moto": case "lancha": case "artillero": return EscenaDeVehiculo(modo);   // [sub16]
            case "rts": return SP.Rts.RtsDirector.Escena;   // [sub15]
            case "bandera": case "cantera": return EscenaDeBandera(modo);   // [sub13]
            case "n2": case "operacion": case "vidaani": return "SC_Operacion";   // vidaani arma su propia escena
            default: return null;   // A09-02: un modo que no existe ya no graba la Operacion sin avisar
        }
    }

    string EstadoTxt()
    {
        var sn = SalNegraDirector.Activo;
        if (sn != null && sn.Nivel != null) return $" fase={(sn.Terminado ? (sn.Victoria ? "victoria" : "derrota") : sn.Nivel.Fase.ToString())} {sn.Nivel.TextoDelObjetivo()} bajas={sn.Nivel.Bajas}";
        if (juegoZ != null) return $" fase={juegoZ.Nivel.Fase} {juegoZ.Nivel.TextoDelObjetivo()} bajas={juegoZ.Nivel.Bajas}";
        if (juegoO != null) return $" estado={juegoO.Arena.Estado} ola={juegoO.Arena.Ola} bajas={juegoO.Arena.Bajas} chapas={juegoO.Arena.Chapas}";
        var gn = GuiaDeNivel.Actual; if (gn != null) return $" fase={gn.Clave}";
        var o = OperacionDirector.Instancia; if (o != null) return $" fase={o.Fase} sub={o.Subfase}";
        var m = MisionDirector.Instancia; if (m != null) return $" fase={m.Fase}";
        var tm = TutorialManager.Instance; return tm != null ? $" paso={tm.Indice + 1}/{tm.Total}" : "";
    }

    IEnumerator Espera(float s) { yield return new WaitForSeconds(s); }

    IEnumerator Jugar()
    {
        yield return new WaitForSecondsRealtime(1f);
        yield return Espera(3f);
        if (modo == "menu") { yield return Menu(); yield return Cerrar(); yield break; }
        if (modo == "galerias") { yield return Galerias(); yield return Cerrar(); yield break; }   // [sub22]
        var escena = EscenaDe(modo);
        if (escena == null)
        {
            Log("ERROR: modo desconocido '" + modo + "': no se graba ningun nivel");
            UnityEngine.Debug.LogError("[BOT] modo desconocido: " + modo);
            yield return Cerrar(); yield break;
        }
        Log("Cargando " + escena);
        if (modo.StartsWith("z")) { yield return Zombi(escena); yield return Cerrar(); yield break; }
        if (modo == "desfile" || modo == "poligono") { yield return Bestiario(escena); yield return Cerrar(); yield break; }
        if (modo == "vidaani") { yield return VidaAnimales(); yield return Cerrar(); yield break; }
        if (modo == "moba") { yield return Moba(); yield return Cerrar(); yield break; }
        if (modo == "rts") { yield return Rts(); yield return Cerrar(); yield break; }   // [sub15]
        if (modo == "vias" || modo == "temporal") { yield return Clima(escena); yield return Cerrar(); yield break; }   // [sub12]
        if (modo == "moto" || modo == "lancha" || modo == "artillero") { yield return Vehiculo(escena); yield return Cerrar(); yield break; }   // [sub16]
        if (modo == "bandera" || modo == "cantera") { yield return Bandera(escena); yield return Cerrar(); yield break; }   // [sub13]
        if (modo == "historia") { yield return Historia(); yield return Cerrar(); yield break; }
        SceneLoader.Cargar(escena);
        float l = Time.time + 120f;
        float tEnter = Time.time + 4f;
        while ((SceneManager.GetActiveScene().name != escena || PlayerInputDriver.Activo == null) && Time.time < l + 200f)
        {
            // Las intros apagan el driver; la del nivel 1 espera "una tecla". Enter no saltea las tomas, solo cierra el cartel final.
            if (modo != "tutorial" && SceneManager.GetActiveScene().name == escena && Time.time > tEnter)
            { tEnter = Time.time + 2f; In.Apretar(Key.Enter); yield return null; In.Soltar(Key.Enter); }
            yield return null;
        }
        Log("Jugador listo: " + (PlayerInputDriver.Activo != null));
        yield return Espera(3f);
        if (modo == "exhibicion") yield return Desfile(); else if (modo == "tipos") yield return Tipos(); else if (modo == "tutorial") yield return Tutorial(); else if (modo == "dominio" || modo == "bruma") yield return Dominio(); else yield return Nivel();
        yield return Cerrar();
    }

    IEnumerator Cerrar()
    {
        int hasta = cuadros + Fps * (modo == "exhibicion" ? 1 : 8); while (cuadros < hasta) yield return null;
        fin = true; yield return null; yield return null;
        if (ff != null) { ff.StandardInput.Close(); ff.WaitForExit(30000); }
        AudioRenderer.Stop(); pcm.Close();
        Log("FIN"); Application.logMessageReceived -= AlLog; logv.Close(); logv = null; Application.Quit();
    }

    // ---------------- modo zombi: el lider automatico de las comprobaciones (Nivel/Arena.Automatico) mueve al jugador local ----------------
    JuegoZombi juegoZ; JuegoDeOlas juegoO;

    IEnumerator Zombi(string escena)
    {
        GuardadoZombi.RutaDePrueba = salida + ".partida.json";
        // Los capitulos los juega la escuadra (SalNegraDirector): su bot maneja el cuerpo de la persona, igual que con "-salnegra".
        // Antes este piloto solo conocia el motor viejo (JuegoZombi): sin "-salnegra" no jugaba nadie, y con "-salnegra" esperaba 400 s
        // de reloj al motor viejo y cortaba ahi, sin mirar "-tope" ni si el capitulo habia terminado.
        if (modo.Length == 2) { SalNegraDirector.Automatica = true; SalNegraDirector.SinCine = Array.IndexOf(Environment.GetCommandLineArgs(), "-concine") < 0; }
        SceneLoader.Cargar(escena);
        float l = Time.realtimeSinceStartup + 400f;
        while (juegoZ == null && juegoO == null && Time.realtimeSinceStartup < l)
        {
            yield return null;
            if (SceneManager.GetActiveScene().name != escena) continue;
            if (SalNegraDirector.Activo != null) { yield return Escuadra(); yield break; }
            var z = FindFirstObjectByType<JuegoZombi>(); if (z != null && z.Hud != null) juegoZ = z;
            var o = FindFirstObjectByType<JuegoDeOlas>(); if (o != null && o.Hud != null) juegoO = o;
        }
        if (juegoZ != null) yield return Capitulo(); else if (juegoO != null) yield return Olas(); else Log("ERROR: no aparecio el juego zombi");
    }

    // Sal Negra con la escuadra. Corta en la victoria, en la derrota o en el tope, y deja dicho como quedo cada uno.
    //   -tumbar <s>: a los s segundos de capitulo caen los cuatro (para ver la derrota).   -reintentar <n>: aprieta REINTENTAR n veces tras perder.
    IEnumerator Escuadra()
    {
        var d = SalNegraDirector.Activo;
        while (d.Nivel == null || d.Hud == null) yield return null;
        var n = d.Nivel;
        float tumbar = Arg("-tumbar") != null ? float.Parse(Arg("-tumbar"), System.Globalization.CultureInfo.InvariantCulture) : -1f;
        int reintentos = Arg("-reintentar") != null ? int.Parse(Arg("-reintentar")) : 0;
        Log($"Capitulo {n.Capitulo} con la escuadra: {n.TituloDelCapitulo}; semilla {n.Semilla}; tope {tope:0} s");
        float tFase = Time.time, tAviso = 0f; string clave = "", gente = ""; int c0 = cuadros; string resultado = null;
        while (resultado == null && (cuadros - c0) / Fps < tope)
        {
            yield return null;
            if (d.Terminado)
            {
                resultado = d.Victoria ? "VICTORIA" : "DERROTA (" + d.MotivoDeDerrota + ")";
                var res = SP.Presentation.GameOutcomeController.Activo;
                if (d.Victoria || reintentos <= 0 || res == null) break;
                Log($"Capitulo {n.Capitulo} {resultado} en {Etapa(n)}, punto de control {n.PuntoAlcanzado}; {Gente(n)}. Se aprieta REINTENTAR");
                for (int i = 0; i < Fps * 3; i++) yield return null;   // que la pantalla de derrota se vea
                reintentos--; resultado = null; tumbar = -1f;
                var viejo = d; res.OnRetryClicked();
                float limite = Time.realtimeSinceStartup + 120f;
                while ((SalNegraDirector.Activo == null || SalNegraDirector.Activo == viejo || SalNegraDirector.Activo.Hud == null) && Time.realtimeSinceStartup < limite) yield return null;
                d = SalNegraDirector.Activo;
                if (d == null || d == viejo) { resultado = "REINTENTAR NO CARGO EL CAPITULO"; break; }
                n = d.Nivel; clave = gente = ""; posValida = false;
                Log($"Capitulo {n.Capitulo} retomado en {Etapa(n)}, punto de control {n.PuntoAlcanzado}; {Gente(n)}");
                continue;
            }
            if (d.Cine.Activa) { posValida = false; continue; }
            if (tumbar >= 0f && n.Tiempo >= tumbar)
            {
                tumbar = -1f; Log("PRUEBA -tumbar: caen los cuatro");
                foreach (var s in n.Supervivientes) { s.Salud.Invulnerable = false; s.Salud.TakeDamage(1000000, -1); }
            }
            string k = Etapa(n);
            if (k != clave) { clave = k; tFase = Time.time; Log($"Fase: {k} -> {n.TextoDelObjetivo()} (bajas {n.Bajas}, caidas {n.Caidas}, reanimados {n.Reanimados})"); }
            string g = Gente(n);
            if (g != gente) { gente = g; Log("Escuadra: " + g); }
            if (Time.time - tFase > 120f && Time.time > tAviso) { tAviso = Time.time + 30f; Log($"ATASCO? {Time.time - tFase:0}s en {k}; lider en {d.Yo.transform.position}; {n.TextoDelObjetivo()}"); }
        }
        Log($"Capitulo {n.Capitulo} resultado={resultado ?? "TOPE DE TIEMPO, sin victoria ni derrota"} fase={Etapa(n)} tiempo={n.Tiempo:0}s bajas={n.Bajas} caidas={n.Caidas} reanimados={n.Reanimados}; {Gente(n)}");
    }

    static string Etapa(NivelZombi n) => n.Fase + (n is NivelDePuzles dp ? " etapa " + dp.EtapaActual : "");
    static string Gente(NivelZombi n)
    {
        string t = "";
        foreach (var s in n.Supervivientes) t += (t.Length > 0 ? ", " : "") + s.Nombre + " " + (s.EnPie ? (s.AgarradoPor != null ? "agarrado" : "en pie") : s.Vivo ? "caido" : "muerto");
        return t;
    }

    Vector3 posPrevia; bool posValida;
    void VigilarSalto(SupervivienteZombi yo)
    {
        var p = yo.transform.position;
        if (posValida && Vector3.Distance(p, posPrevia) > 2.5f) Log($"TELEPORT del lider de {posPrevia} a {p}");
        posPrevia = p; posValida = true;
    }

    IEnumerator Capitulo()
    {
        var n = juegoZ.Nivel; n.Automatico = true;
        Log($"Capitulo {n.Capitulo}: {n.TituloDelCapitulo}; intro de {n.Intro.Length} tomas");
        float tFase = Time.time, tAviso = 0f; string clave = ""; bool cine = false, final = false;
        int c0 = cuadros;
        while (!(n.Fase == FaseDelNivel.Completado && !juegoZ.EnCinematica) && (cuadros - c0) / Fps < tope)
        {
            yield return null;
            if (juegoZ.EnCinematica != cine)
            {
                cine = juegoZ.EnCinematica; posValida = false; tFase = Time.time;
                if (n.Fase == FaseDelNivel.Completado) final = true;
                Log((cine ? "Empieza" : "Termina") + " cinematica " + (final ? "final" : "de entrada"));
            }
            if (cine) continue;
            VigilarSalto(juegoZ.Yo);
            string k = n.Fase + " | " + n.TextoDelObjetivo().Split('(')[0];
            if (n.Fase != FaseDelNivel.Alarma) k = n.Fase.ToString() + (n is NivelDePuzles dp ? " etapa " + dp.EtapaActual : "");
            else k = "Alarma";
            if (k != clave) { clave = k; tFase = Time.time; Log($"Fase: {k} -> {n.TextoDelObjetivo()} (bajas {n.Bajas}, caidas {n.Caidas}, derrotas {n.Derrotas})"); }
            if (Time.time - tFase > 120f && Time.time > tAviso) { tAviso = Time.time + 30f; Log($"ATASCO? {Time.time - tFase:0}s en {k}; lider en {juegoZ.Yo.transform.position}; {n.TextoDelObjetivo()}"); }
        }
        Log($"Capitulo {n.Capitulo} terminado={n.Fase == FaseDelNivel.Completado} fase={n.Fase} tiempo={n.Tiempo:0}s bajas={n.Bajas} caidas={n.Caidas} reanimados={n.Reanimados} derrotas={n.Derrotas}");
    }

    float proximaCola;
    IEnumerator Olas()
    {
        var a = juegoO.Arena; a.ClaveDeRecord = AutoPartidaOlas.ClaveDeRecord; a.Automatico = true;
        var estado = a.Estado; int c0 = cuadros;
        Log($"Supervivencia en {a.Id}");
        // Quien tira: disparos por soldado de la escuadra (para ver si rinde el que maneja el piloto o los companeros).
        var tiros = new System.Collections.Generic.Dictionary<int, int>();
        using var escucha = SP.Core.EventBus.Instance.Subscribe<SP.Core.ShotFiredEvent>(e => { tiros.TryGetValue(e.ShooterId, out int n); tiros[e.ShooterId] = n + 1; });
        string Tiros()
        {
            var sb = new System.Text.StringBuilder();
            foreach (var s in a.Supervivientes)
            {
                int id = s.Cuerpo != null ? s.Cuerpo.Id : -1; tiros.TryGetValue(id, out int n);
                sb.Append($" {s.Nombre}{(s == juegoO.Yo ? "*" : "")}={n}");
            }
            return sb.ToString();
        }
        while (a.Estado != EstadoDeOlas.Terminada && (cuadros - c0) / Fps < tope)
        {
            yield return null;
            VigilarSalto(juegoO.Yo);
            if (a.Estado != estado) { estado = a.Estado; Log($"{a.Estado} ola {a.Ola} (chapas {a.Chapas}, bajas {a.Bajas}, reanimados {a.Reanimados}, compras {a.Compras}); tiros{Tiros()}; impactos en infectados {SP.Combat.Projectile.SerieDeImpactosEnSoldado}, en el mundo {SP.Combat.Projectile.SerieDeImpactosDelMundo}"); }
            // Ola larga: pasados 45 s se anota cada 15 s cuantos faltan y donde esta cada especial (los comunes, solo si quedan pocos).
            if (a.Estado == EstadoDeOlas.Ola && a.TiempoDeLaOla > 45f && Time.time > proximaCola)
            {
                proximaCola = Time.time + 15f;
                var ojos = juegoO.Yo.transform.position + Vector3.up * SupervivienteZombi.AlturaDeOjos;
                Log($"OLA LARGA {a.TiempoDeLaOla:0}s: por salir {a.Pendientes}, vivos {a.VivosDeLaOla}, especiales {a.Especiales.Count}, bajas {a.Bajas}, balas {juegoO.Yo.Balas}/{juegoO.Yo.Reserva}");
                var pared = SP.Combat.Projectile.UltimoColliderDelMundo; var pegado = SP.Combat.Projectile.UltimoSoldadoImpactado;
                Log($"BALAS: contra el mundo {SP.Combat.Projectile.SerieDeImpactosDelMundo} (ultimo {(pared != null ? pared.name + " de " + pared.transform.root.name + " en " + SP.Combat.Projectile.UltimoPuntoDelMundo : "nada")}), en soldados {SP.Combat.Projectile.SerieDeImpactosEnSoldado} (ultimo {(pegado != null ? pegado.name : "nadie")}), invisibles atravesados {SP.Combat.Projectile.InvisiblesAtravesados}; jugador en {juegoO.Yo.transform.position} rumbo {juegoO.Yo.transform.eulerAngles.y:0}");
                // Geometria del ultimo tiro del piloto contra cada infectado cercano: si el rayo cruza su cuerpo y la bala no le pego, se ve aca.
                var arma = juegoO.Yo.Cuerpo != null ? juegoO.Yo.Cuerpo.Weapon : null;
                if (arma != null)
                    foreach (var v in Infectado.Vivos)
                    {
                        if (!v.Salud.IsAlive || v.Anfitrion == null || Vector3.Distance(v.transform.position, ojos) > (a.VivosDeLaOla <= 4 ? 30f : 4f)) continue;
                        var col = v.Anfitrion.GetComponent<Collider>();
                        var rayo = new Ray(arma.UltimaBoca, arma.UltimaDireccion);
                        RaycastHit hc = default; bool cruza = col != null && col.Raycast(rayo, out hc, 50f);
                        Log($"TIRO a {v.name}: boca {arma.UltimaBoca} dir {arma.UltimaDireccion} | collider {(col != null ? col.GetType().Name + " activo=" + col.enabled + " caja " + col.bounds.center + " tam " + col.bounds.size : "NO HAY")} | pies {v.transform.position} anfitrion {v.Anfitrion.transform.position} alturaBlanco {v.AlturaDeBlanco:0.00} | el rayo {(cruza ? "CRUZA a " + hc.distance.ToString("0.00") + " m" : "no cruza")} | capa {v.Anfitrion.gameObject.layer} activo {v.Anfitrion.gameObject.activeInHierarchy} bando {v.Anfitrion.Team} vivo {v.Anfitrion.Health.IsAlive} enRegistro {SP.Core.ActorRegistry.FindById(v.Anfitrion.Id) == v.Anfitrion}");
                    }
                foreach (var v in Infectado.Vivos)
                    if (v.Salud.IsAlive && (a.Especiales.Contains(v) || a.VivosDeLaOla <= 4))
                        Log($"QUEDA {v.name} ({v.GetType().Name}) en {v.transform.position} vida {v.Salud.Current} a {Vector3.Distance(v.transform.position, ojos):0} m, a la vista={Vision.Libre(ojos, v.transform.position + Vector3.up * v.AlturaDeBlanco)}, alerta={v.Alerta}, blanco de campaña={(v.Anfitrion != null ? (SP.Core.ActorRegistry.FindById(v.Anfitrion.Id) == v.Anfitrion ? "registrado" : "SIN REGISTRAR") + (v.Anfitrion.GetComponent<Collider>().enabled ? "" : " sin collider") + " en y " + v.Anfitrion.transform.position.y.ToString("0.0") : "no tiene")}");
            }
        }
        Log($"Olas superadas={a.Superadas} tiempo={a.Tiempo:0}s bajas={a.Bajas} estado={a.Estado}");
        Log($"TIROS (el * es el que maneja el piloto):{Tiros()}; impactos en infectados {SP.Combat.Projectile.SerieDeImpactosEnSoldado}, en el mundo {SP.Combat.Projectile.SerieDeImpactosDelMundo}");
    }

    IEnumerator Tutorial()
    {
        auto = TutorialAutoPlayer.Lanzar(0, true, false);
        float l = Time.time + tope;
        int c0 = cuadros; while (!auto.Cerrada && Time.time < l && (cuadros - c0) / Fps < tope) yield return null;
        Log($"Tutorial: cerrado={auto.Cerrada} ok={auto.PasosOk} reintento={auto.PasosConReintento} saltados={auto.PasosSaltados} fallidos={auto.PasosFallidos} carpeta={auto.Carpeta}");
    }

    // ---------------- Dominio: juega PilotoDeDominio (lo agrega el director con -bot dominio) y la camara tactica sigue la accion ----------------
    static Vector3 PuntoCaliente(DominioDirector d, int turno)
    {
        int mejor = -1; float puntaje = 0f;
        foreach (var b in d.Banderas)
        {
            if (b == null || b.Estado == null) continue;
            b.Medir(out int j, out int e);
            float p = j + e + (j > 0 && e > 0 ? 10f : 0f);
            if (p > puntaje) { puntaje = p; mejor = b.id; }
        }
        return d.PosicionDe(mejor >= 0 ? mejor : turno % 5);
    }

    IEnumerator Dominio()
    {
        var d = DominioDirector.Activo;
        if (d == null) { Log("No hay DominioDirector en la escena"); yield break; }
        if (d.GetComponent<PilotoDeDominio>() == null) d.gameObject.AddComponent<PilotoDeDominio>();
        EntradaVirtual.IgnorarHumano = true;
        float inicio = Time.time, tFoco = 0f, tTienda = Time.time + 20f, tEstado = 0f; int turno = 0; bool centrada = false;
        while (!d.Tablero.Fase.Equals(FaseDePartida.Terminada) && Time.time - inicio < tope)
        {
            yield return null;
            var drv = PlayerInputDriver.Activo; if (drv == null || drv.Rig == null) continue;
            var rig = drv.Rig;
            if (rig.Mode != ControlMode.Rts) { rig.SetMode(ControlMode.Rts, PuntoCaliente(d, turno)); centrada = false; continue; }
            if (Time.time > tFoco)
            {
                tFoco = Time.time + 7f;
                var p = PuntoCaliente(d, turno++);
                if (!centrada) { rig.CentrarRtsEn(p, 14f); centrada = true; } else rig.RecenterOn(p);
            }
            // La tienda se muestra unos segundos cada tanto, para que se vean precios y topes.
            var hud = DominioHud.Activo;
            if (hud != null && Time.time > tTienda)
            {
                bool abrir = !hud.TiendaAbierta;
                hud.AbrirTienda(abrir);
                tTienda = Time.time + (abrir ? 4f : 45f);
            }
            if (Time.time > tEstado) { tEstado = Time.time + 30f; Log($"Dominio: {d.Tablero.Puntos(TeamId.Player)} a {d.Tablero.Puntos(TeamId.Enemy)}, banderas {d.Tablero.BanderasDe(TeamId.Player)}-{d.Tablero.BanderasDe(TeamId.Enemy)}"); }
        }
        if (DominioHud.Activo != null) DominioHud.Activo.AbrirTienda(false);
        EntradaVirtual.IgnorarHumano = false;
        Log($"Dominio terminado: ganador={(d.Tablero.Fase == FaseDePartida.Terminada ? d.Tablero.Ganador.ToString() : "nadie (tope)")} {d.Tablero.Puntos(TeamId.Player)} a {d.Tablero.Puntos(TeamId.Enemy)}");
    }

    // ---------------- piloto de niveles (modo dios) ----------------
    EntradaVirtual In => EntradaVirtual.Asegurar(gameObject);
    void Teclas(bool on, params Key[] k) { if (on) In.Apretar(k); else In.Soltar(k); }

    // Con "firme" el blanco se elige con PunteriaDelPiloto (se sostiene el que ya se tiene); sin el, el mas cercano de este cuadro.
    readonly System.Collections.Generic.List<PunteriaDelPiloto.Candidato> candidatos = new System.Collections.Generic.List<PunteriaDelPiloto.Candidato>(32);
    Soldier Enemigo(Vector3 ojo, Transform yo, float alcance, out Vector3 punto, PunteriaDelPiloto firme = null, float maxDesdeYo = float.MaxValue)
    {
        Soldier mejor = null; punto = default; float md = alcance;
        candidatos.Clear();
        float tope = firme != null ? alcance * PunteriaDelPiloto.MargenDeAlcance : alcance;
        foreach (var a in ActorRegistry.All)
        {
            if (a == null || a.Team != TeamId.Enemy || a.Health == null || !a.Health.IsAlive || !a.gameObject.activeInHierarchy) continue;
            // Con blanco firme la distancia se mide desde el soldado, no desde la camara: la camara va unos metros detras y gira con el,
            // asi que con un enemigo a cada lado el "mas cercano" era siempre el que quedaba a la espalda, y el blanco cambiaba cada
            // medio segundo sin llegar a apuntarle a ninguno (rastro de sub32, 1.er piso de la mansion: 23 s quieto entre dos enemigos).
            var p = a.transform.position + Vector3.up * 0.3f; float d = Vector3.Distance(firme != null ? yo.position + Vector3.up * 0.7f : ojo, p); if (d > (firme != null ? tope : md)) continue;
            if (Vector3.Distance(p, yo.position) > maxDesdeYo) continue;
            var desde = yo.position + Vector3.up * 0.7f;
            bool tapado = Physics.Linecast(desde, p, out var h, ~0, QueryTriggerInteraction.Ignore) && h.collider.GetComponentInParent<Soldier>() == null && h.collider.GetComponentInParent<Vehicle>() == null;
            if (firme != null) { candidatos.Add(new PunteriaDelPiloto.Candidato(a.Id, d, !tapado)); continue; }
            if (tapado) continue;
            md = d; mejor = a; punto = p;
        }
        if (firme == null) return mejor;
        int id = firme.Elegir(candidatos, alcance, Time.deltaTime);
        if (id == PunteriaDelPiloto.Nadie) return null;
        foreach (var a in ActorRegistry.All) if (a != null && a.Id == id) { punto = a.transform.position + Vector3.up * 0.3f; return a; }
        firme.Soltar(); return null;
    }

    bool Objetivo(out Vector3 g)
    {
        g = default;
        var gn = GuiaDeNivel.Actual;
        if (gn != null) { g = gn.PuntoObjetivo(); return !gn.Terminado; }
        var m = MisionDirector.Instancia;
        if (m != null) { g = m.Fase == FaseDeMision.Escapar ? m.Helipuerto : m.PuntoObjetivoActual(); return true; }
        var o = OperacionDirector.Instancia;
        if (o != null)
        {
            if (o.Fase == FaseOperacion.Resistir && o.MansionActiva) { g = MetaEnLaMansion(o); return true; }
            if (o.GuiaPermitida(out g)) return true;
            if (o.ObjetivoDelAnillo(out var tr, out _, out _)) { g = tr.position; return true; }
            if (o.Fase == FaseOperacion.Extraer && o.heli != null) { g = o.heli.position; return true; }
            if (o.plaza != null) { g = o.plaza.position; return true; }
        }
        return false;
    }
    // Un escudero de frente no muere nunca: si en SegundosEnVano el blanco no pierde vida, se deja de pelear un rato y se sigue camino.
    const float SegundosEnVano = 8f, SegundosSinPelear = 5f;
    Soldier blancoDeAhora; int vidaDelBlanco; float tDano, sinPelearHasta;
    bool EnVano(Soldier s)
    {
        if (s == null || s.Health == null) return false;
        if (s != blancoDeAhora || s.Health.Current < vidaDelBlanco) { blancoDeAhora = s; tDano = Time.time; }
        vidaDelBlanco = s.Health.Current;
        if (Time.time - tDano > SegundosEnVano) { sinPelearHasta = Time.time + SegundosSinPelear; tDano = Time.time; }
        return Time.time < sinPelearHasta;
    }
    // Objetivo 5: la mansion no tiene guia (GuiaPermitida da false) y el piloto se quedaba en la planta baja. Primero los enemigos; si no quedan, la escalera o la terminal.
    Vector3 MetaEnLaMansion(OperacionDirector o)
    {
        var drv = PlayerInputDriver.Activo;
        var yo = drv != null && drv.Brain != null && drv.Brain.Current != null ? drv.Brain.Current.transform.position : MansionGeometria.Centro(0);
        Soldier mejor = null; float md = float.MaxValue;
        foreach (var a in ActorRegistry.All)
        {
            if (a == null || a.Team != TeamId.Enemy || !a.name.StartsWith("Mansion_Enemigo_") || a.Health == null || !a.Health.IsAlive || !a.gameObject.activeInHierarchy) continue;
            var d = a.transform.position - yo; d.y *= 4f;
            if (d.sqrMagnitude < md) { md = d.sqrMagnitude; mejor = a; }
        }
        // Adentro alcanza con llegar al piso siguiente (como PartidaDeResistir): a los que se cruzan los pelea igual, pero no sale a buscar al
        // que quedo escondido en otro cuarto. La plaza y la azotea si hay que limpiarlas.
        bool limpiar = o.EtapaMansion == OperacionDirector.EtapaDeLaMansion.Plaza || o.EtapaMansion == OperacionDirector.EtapaDeLaMansion.Azotea;
        if (mejor != null && limpiar) return mejor.transform.position;
        switch (o.EtapaMansion)
        {
            case OperacionDirector.EtapaDeLaMansion.PlantaBaja: return MansionGeometria.SalidaDeTorre(0);
            case OperacionDirector.EtapaDeLaMansion.PrimerPiso: return MansionGeometria.SalidaDeTorre(1);
            case OperacionDirector.EtapaDeLaMansion.SegundoPiso: return o.MilicianosLiberados ? MansionGeometria.SalidaDeTorre(2) : o.PosDeUsoDeLaTerminal;
            case OperacionDirector.EtapaDeLaMansion.Azotea: return MansionGeometria.CentroDeLaAzotea;
            default: return o.plaza != null ? o.plaza.position : yo;
        }
    }
    float tMandar; string mandado;
    IOrdenableAAliados OrdenableAjeno(Soldier yo)
    {
        foreach (var m in FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
            if (m is IOrdenableAAliados o && o.Habilitado && !o.Completo && !o.PuedeOperar(yo) && o.Raiz != null
                && Vector3.ProjectOnPlane(o.Raiz.position - yo.transform.position, Vector3.up).magnitude < 40f) return o;
        return null;
    }
    bool Terminado()
    {
        var gn = GuiaDeNivel.Actual; if (gn != null) return gn.Terminado;
        var m = MisionDirector.Instancia; if (m != null) return m.Fase == FaseDeMision.Victoria || m.Fase == FaseDeMision.Derrota;
        var o = OperacionDirector.Instancia; return o != null && (o.Fase == FaseOperacion.Victoria || o.Fase == FaseOperacion.Derrota);
    }
    string Clave() { var gn = GuiaDeNivel.Actual; if (gn != null) return gn.Clave; var o = OperacionDirector.Instancia; if (o != null) return o.Fase + "/" + o.Subfase + (o.Fase == FaseOperacion.Resistir && o.MansionActiva ? "/" + o.EtapaMansion : ""); var m = MisionDirector.Instancia; return m != null ? m.Fase.ToString() : "?"; }

    void Forzar()
    {
        // Sin grabar (prueba de la campana) no se fuerza ninguna fase: el piloto abandona y queda anotado donde.
        if (sinGrabar) { trabadoEn = Clave(); tope = 0; return; }
        var gn = GuiaDeNivel.Actual;
        if (gn != null) { Log($"SALTADO: no pude completar {gn.Clave}; paso a la siguiente fase"); gn.ForzarSiguiente(); return; }
        var o = OperacionDirector.Instancia;
        if (o != null)
        {
            int i = OperacionDirector.Indice(o.Fase);
            if (i >= 0 && i + 1 < OperacionDirector.Orden.Length) { Log($"SALTADO: no pude completar {o.Fase}/{o.Subfase}; paso a {OperacionDirector.Orden[i + 1]}"); o.SaltarA(OperacionDirector.Orden[i + 1]); }
            else { Log("SALTADO: no pude completar la ultima fase"); tope = 0; }
            return;
        }
        var m = MisionDirector.Instancia;
        if (m != null && m.Fase < FaseDeMision.Escapar) { var s = m.Fase + 1; Log($"SALTADO: no pude completar {m.Fase}; paso a {s}"); m.SaltarAFase(s); }
        else { Log("SALTADO: no pude completar la ultima fase"); tope = 0; }
    }

    // Metros que avanza el soldado en un cuadro si corre (con modo dios, el que se maneja corre x4: 34 m/s, 2,8 m por cuadro a 12 cps).
    static float PasoCorriendo(Soldier yo)
    {
        float v = yo.Motor.MoveSpeed;
        if (!yo.Motor.Corriendo) v *= SoldierMotor.FactorDeCarrera * (ModoDios.Activo ? ModoDios.FactorDeCarreraDelModoDios : 1f);
        return v * Time.deltaTime;
    }

    // Donde termina el camino hacia la meta. NavMesh.SamplePosition con 12 m de radio devuelve a veces un punto de OTRO piso (rastro de
    // sub32: con la meta en la terminal de las celdas, 2.o piso, dio un punto del 1.er piso, 6,5 m abajo; el piloto bajo la escalera tras
    // el y se quedo 232 s debajo de la terminal). Si la muestra cae en otro piso se busca malla a la altura de la meta, acercandose al
    // piloto de a 1,5 m. Devuelve true cuando hubo que hacerlo. Si no aparece nada, queda la muestra de siempre.
    static bool MuestraDeLaMeta(Vector3 meta, Vector3 yo, out NavMeshHit b)
    {
        if (!NavMesh.SamplePosition(meta, out b, 12f, NavMesh.AllAreas) || Mathf.Abs(b.position.y - meta.y) <= CaminoDelPiloto.AlturaDelMismoPiso) return false;
        var hacia = yo - meta; hacia.y = 0f; float largo = hacia.magnitude; if (largo > 0.01f) hacia /= largo;
        for (float k = 0f; k <= Mathf.Min(largo, 18f); k += 1.5f)
            if (NavMesh.SamplePosition(meta + hacia * k, out var h, 1.5f, NavMesh.AllAreas) && Mathf.Abs(h.position.y - meta.y) <= 1.5f) { b = h; return true; }
        return true;
    }

    // ¿La meta esta en el piso del soldado, a menos de 20 m y sin una pared en el medio?
    static bool MetaALaVista(Soldier yo, Vector3 meta)
    {
        var pies = yo.transform.position + Vector3.down * SoldierMotor.PivoteSobrePiso;
        if (Mathf.Abs(pies.y - meta.y) > 1.5f || CaminoDelPiloto.DistanciaEnElPlano(meta, pies) > 20f) return false;
        var desde = pies + Vector3.up * 0.7f;
        return !Physics.Linecast(desde, new Vector3(meta.x, desde.y, meta.z), out var h, ~0, QueryTriggerInteraction.Ignore) || h.collider.GetComponentInParent<Soldier>() != null;
    }

    IEnumerator Nivel()
    {
        // -sindios: la misma partida sin modo dios, para medir hasta donde llega el piloto (A09-03).
        bool sinDios = Array.IndexOf(Environment.GetCommandLineArgs(), "-sindios") >= 0;
        ModoDios.VelocidadActiva = false; ModoDios.Poner(!sinDios); EntradaVirtual.IgnorarHumano = true;
        Log(sinDios ? "SIN modo dios: el piloto puede caer" : "Modo dios ACTIVADO para el piloto automatico");
        float tEstadoEscuadra = 0f, tTajo = 0f; bool llamada = false, sigiloContado = false;
        var path = new NavMeshPath(); float inicio = Time.time, tClave = Time.time, tAvance = Time.time, tE = 0, tPath = 0, tSkip = 0; string clave = "";
        Vector3 ultima = default, metaDelCamino = default, conRuta = default; int esquina = 1, trabas = 0; float sinRutaDesde = -1f, sinRutaTotal = -1f, volviendoHasta = 0f, tAvisoDeMuestra = 0f; bool hayConRuta = false;
        var frenados = new System.Collections.Generic.HashSet<Soldier>();
        int cuadroInicio = cuadros;
        int cajasUsadas = CajaDeSuministros.Recogidas; float tArma = 0f; Soldier caidoAntes = null;
        // Punteria firme (PunteriaDelPiloto) y su medida: un "vaiven" es la camara girando mas de 8 grados para un lado y, al cuadro
        // siguiente, mas de 8 para el otro. Queda en el log del clip.
        var punteria = new PunteriaDelPiloto(); int vaivenes = 0; float rumboAntes = float.NaN, giroAntes = 0f;
        // -rastro <archivo>: una linea por cuadro (cuadro; t; fase; rumbo de camara; giro; lugar y rumbo del soldado; camina; pelea; blanco;
        // esquina del camino; punto al que mira; meta; distancia). Con eso se midio el giro de 180 grados de la Operacion (sub32).
        StreamWriter rastro = Arg("-rastro") != null ? new StreamWriter(Arg("-rastro")) { AutoFlush = true } : null; string rastroCtx = "";
        while (!Terminado() && Time.time - inicio < tope && (cuadros - cuadroInicio) / Fps < tope)
        {
            yield return null;
            { var camV = PlayerInputDriver.Activo != null && PlayerInputDriver.Activo.Rig != null ? PlayerInputDriver.Activo.Rig.Cam : null;
              if (camV != null) { float rumbo = camV.transform.eulerAngles.y; if (!float.IsNaN(rumboAntes)) { float giro = Mathf.DeltaAngle(rumboAntes, rumbo); if (PunteriaDelPiloto.EsVaiven(giroAntes, giro)) vaivenes++; giroAntes = giro; } rumboAntes = rumbo;
                if (rastro != null) rastro.WriteLine($"{cuadros};{Time.time:0.000};{Clave()};{rumbo:0.0};{giroAntes:0.0};{rastroCtx}"); } }
            if (Time.time > tSkip) { tSkip = Time.time + 2.5f; In.Apretar(Key.Enter); yield return null; In.Soltar(Key.Enter); }
            var drv = PlayerInputDriver.Activo; if (drv == null || drv.Brain == null || drv.Brain.Current == null || drv.Rig == null) continue;
            var yo = drv.Brain.Current; var cam = drv.Rig.Cam.transform;
            // Modo dios corre x4 (34 m/s, 2,8 m por cuadro): el piloto se salia de las rampas de N5 y nunca llegaba a la cima.
            if (!sinDios && GuiaDeNivel.Actual != null && frenados.Add(yo)) yo.Motor.FactorDeClase /= ModoDios.FactorDeCarreraDelModoDios;
            if (Clave() != clave) { clave = Clave(); tClave = Time.time; trabas = 0; Log("Objetivo nuevo: " + clave); }
            float limite = clave.StartsWith("Resistir") || clave.StartsWith("Huir") || GuiaDeNivel.Actual != null ? 240f : 150f;
            if (Time.time - tClave > limite) { Teclas(false, Key.W, Key.LeftShift, Key.E); Forzar(); tClave = Time.time; clave = Clave(); continue; }

            bool enVehiculo = drv.Vehicle != null && drv.CurrentSeat.HasValue;
            // -sindios raciona las balas: no se elige a nadie a mas de 30 m (antes se elegia y despues se descartaba, y con el
            // blanco sostenido eso dejaba al piloto mirando a uno lejano sin tirarle).
            bool raciona = sinDios && !enVehiculo && yo.Weapon != null && yo.Weapon.UsaReservas && yo.Weapon.Loadout.Count > 0;
            var enemigo = Enemigo(cam.position, enVehiculo ? drv.Vehicle.transform : yo.transform, enVehiculo ? 90f : 45f, out var blanco, punteria, raciona ? 30f : float.MaxValue);
            if (enVehiculo && enemigo == null)
            {
                float md = 120f;
                foreach (var v in FindObjectsByType<Vehicle>(FindObjectsSortMode.None))
                    if (v.Bando == TeamId.Enemy && v.Health != null && v.Health.IsAlive) { float d = Vector3.Distance(cam.position, v.transform.position); if (d < md) { md = d; blanco = v.transform.position + Vector3.up; enemigo = yo; } }
            }
            bool hayGol = Objetivo(out var meta);
            // N4 en silencio (A09-06): hasta silenciar a los vigias no se tira; se les llega y se usa el cuchillo.
            bool sigilo = clave == "N4/infiltrar" || clave == "N4/vigias";
            var n4 = GuiaDeNivel.Actual as Nivel4_RefineriaEnLlamas;
            // -sindios: sin municion infinita el piloto va a las cajas, como haria una persona, y no tira a mas de 30 m.
            bool aLaCaja = false;
            if (sinDios && !enVehiculo && yo.Weapon != null && yo.Weapon.UsaReservas && yo.Weapon.Loadout.Count > 0)
            {
                var principal = yo.Weapon.Loadout[0];
                if (enemigo != null && Vector3.Distance(blanco, yo.transform.position) > 30f) enemigo = null;
                if (yo.Weapon.ReservaDe(principal) <= 0)
                {
                    CajaDeSuministros caja = null; float md = 150f;
                    foreach (var c in CajaDeSuministros.Todas) if (c != null && c.Disponible) { float d = Vector3.Distance(c.transform.position, yo.transform.position); if (d < md) { md = d; caja = c; } }
                    if (caja != null) { aLaCaja = true; meta = caja.transform.position; hayGol = true; }
                }
                else if (yo.Weapon.CurrentWeaponKind != principal && Time.time > tArma) { tArma = Time.time + 3f; In.Apretar(Key.Digit1); yield return null; In.Soltar(Key.Digit1); }
                if (CajaDeSuministros.Recogidas != cajasUsadas) { cajasUsadas = CajaDeSuministros.Recogidas; tClave = Time.time; Log($"Caja de suministros usada ({cajasUsadas}) a los {Time.time - inicio:0} s"); }
            }
            if (sigilo)
            {
                enemigo = null;
                // La distancia se mide desde el soldado (la camara va varios metros atras).
                var cerca = Enemigo(cam.position, yo.transform, 12f, out _);
                if (cerca != null && Vector3.ProjectOnPlane(cerca.transform.position - yo.transform.position, Vector3.up).magnitude <= 2.1f && Time.time > tTajo)
                {
                    tTajo = Time.time + 0.6f;
                    yo.Motor.RotateYaw(Vector3.SignedAngle(Vector3.ProjectOnPlane(yo.transform.forward, Vector3.up), Vector3.ProjectOnPlane(cerca.transform.position - yo.transform.position, Vector3.up), Vector3.up));
                    In.Apretar(Key.F); yield return null; In.Soltar(Key.F);
                }
            }
            if (n4 != null && !sigiloContado && clave.StartsWith("N4/sabotear")) { sigiloContado = true; Log("N4 entrada en silencio: " + (n4.Alarma ? "NO, sono la alarma" : "SI, sin alarma")); }
            // Con la alarma ya sonando se llama a la escuadra, que habia quedado esperando.
            if (n4 != null && !llamada && n4.Alarma) { llamada = true; In.Apretar(Key.Y); yield return null; In.Soltar(Key.Y); }
            if (sinDios && Time.time > tEstadoEscuadra)
            {
                tEstadoEscuadra = Time.time + 20f;
                int vivos = 0, total = 0;
                foreach (var s in ActorRegistry.All) if (s != null && s.Team == TeamId.Player && s.Role != RoleType.Civilian) { total++; if (s.Health != null && s.Health.IsAlive) vivos++; }
                Log($"Sin dios: escuadra {vivos}/{total} en {clave} a los {Time.time - inicio:0} s");
            }
            // N3/avanzar ahora exige el blindado en la zona y el piloto no maneja: al llegar a pie, se lo acerca.
            if (hayGol && clave == "N3/avanzar" && GuiaDeNivel.Actual is Nivel3_PuenteCortado n3 && n3.blindado != null && Vector3.ProjectOnPlane(meta - yo.transform.position, Vector3.up).magnitude < 5f)
            { n3.blindado.transform.position = new Vector3(meta.x - 4f, n3.blindado.transform.position.y, meta.z); Physics.SyncTransforms(); Log("Blindado llevado a la zona"); }
            Vector3 mirar = default; bool quiereMirar = false, disparar = false, caminar = false, correr = true, quieto = false;
            if (enemigo != null) { mirar = blanco; quiereMirar = true; }
            float dist = hayGol ? Vector3.ProjectOnPlane(meta - yo.transform.position, Vector3.up).magnitude : 0f;
            // En la mansion, estar debajo del objetivo (otro piso) no es haber llegado.
            var om = OperacionDirector.Instancia;
            if (hayGol && om != null && om.MansionActiva && Mathf.Abs(meta.y - yo.transform.position.y) > 3f) dist += Mathf.Abs(meta.y - yo.transform.position.y);
            // -sindios: un caido cerca se revive antes que nada (sin Kes, por ejemplo, el blindado de N2 no se repara).
            Soldier caido = null;
            if (sinDios && !enVehiculo)
            {
                float md = 45f;
                foreach (var s in ActorRegistry.All) if (s != null && s != yo && s.Team == TeamId.Player && s.Role != RoleType.Civilian && s.gameObject.activeInHierarchy && s.Health != null && !s.Health.IsAlive)
                { float d = Vector3.Distance(s.transform.position, yo.transform.position); if (d < md) { md = d; caido = s; } }
                if (caido != null) { meta = caido.transform.position; hayGol = true; aLaCaja = true; dist = Vector3.ProjectOnPlane(meta - yo.transform.position, Vector3.up).magnitude; }
                if (caido == null && caidoAntes != null && caidoAntes.Health.IsAlive) { Log($"Revivido {caidoAntes.name} a los {Time.time - inicio:0} s"); tClave = Time.time; }
                caidoAntes = caido;
            }
            var mm = MisionDirector.Instancia;
            bool esperarCivil = mm != null && mm.Fase == FaseDeMision.Escapar && mm.Civil != null && Vector3.Distance(mm.Civil.transform.position, yo.transform.position) > 18f;
            // Pelear o caminar se decide con margen (entra a 22 m, sale a 28): en la raya de los 22 m alternaba cuadro por medio.
            bool pelea = enemigo != null && punteria.EnCombate(Vector3.Distance(blanco, yo.transform.position)) && !EnVano(enemigo);
            if (!enVehiculo && hayGol && dist > (aLaCaja ? 1.2f : sigilo ? 1.3f : 2.5f) && (aLaCaja || !esperarCivil) && (aLaCaja || !pelea))
            {
                if (Time.time > tPath)
                {
                    // Cuatro veces por segundo (antes una): corriendo a 34 m/s, en un segundo el piloto subia por la escalera exterior de
                    // servicio de la mansion y seguia en el 1.er piso, en planta, el camino calculado para la planta baja.
                    tPath = Time.time + 0.25f; esquina = 1;
                    if (!NavMesh.SamplePosition(yo.transform.position + Vector3.down * 0.8f, out var a, 2f, NavMesh.AllAreas)) NavMesh.SamplePosition(yo.transform.position, out a, 8f, NavMesh.AllAreas);   // desde los pies: con 8 m tomaba el piso de abajo
                    bool otroPiso = MuestraDeLaMeta(meta, yo.transform.position, out var b);
                    if (otroPiso && Time.time > tAvisoDeMuestra) { tAvisoDeMuestra = Time.time + 5f; NavMesh.SamplePosition(meta, out var b12, 12f, NavMesh.AllAreas); Log($"La meta {meta} no tiene malla en su piso (la muestra de 12 m cae en {b12.position}): se va hacia {(b.hit ? b.position.ToString() : "nada")}"); }
                    if (a.hit && b.hit) NavMesh.CalculatePath(a.position, b.position, NavMesh.AllAreas, path);
                    metaDelCamino = meta;
                    if (a.hit && b.hit && path.status == NavMeshPathStatus.PathComplete && Time.time >= volviendoHasta) { conRuta = yo.transform.position; hayConRuta = true; sinRutaTotal = -1f; }
                }
                var cs = path.corners; var sig = meta;
                // Las esquinas se siguen con CaminoDelPiloto: la que quedo atras esta pasada (antes se la volvia a buscar girando 180
                // grados, cuadro por medio) y a una esquina cerrada o a la ultima se llega caminando, no corriendo.
                if (Time.time < volviendoHasta)
                {
                    sig = conRuta; correr = false;
                    if (CaminoDelPiloto.DistanciaEnElPlano(conRuta, yo.transform.position) < 0.5f) { volviendoHasta = 0f; tPath = 0f; }
                }
                else if (cs.Length > 1)
                {
                    esquina = CaminoDelPiloto.Esquina(cs, esquina, yo.transform.position);
                    if (CaminoDelPiloto.Terminado(cs, esquina, yo.transform.position))
                    {
                        // Fin del camino y la meta sigue lejos. Si es la misma meta, desde aca no hay por donde acercarse mas: se espera
                        // ahi, sin empujar contra el obstaculo (el centro de la plaza esta fuera de la malla, bajo el monumento). Si la
                        // meta se movio, derecho a ella y camino nuevo enseguida.
                        if (CaminoDelPiloto.DistanciaEnElPlano(metaDelCamino, meta) < 0.5f && MetaALaVista(yo, meta))
                        {
                            // La meta esta en este piso, cerca y sin nada en el medio, pero fuera de la malla (rastro de sub32: la terminal
                            // de las celdas): se camina derecho a ella, como una persona.
                            sinRutaDesde = -1f;
                            correr = CaminoDelPiloto.DistanciaEnElPlano(meta, yo.transform.position) > PasoCorriendo(yo) * CaminoDelPiloto.MargenDePaso;
                        }
                        else if (CaminoDelPiloto.DistanciaEnElPlano(metaDelCamino, meta) < 0.5f)
                        {
                            quieto = true; if (sinRutaDesde < 0f) sinRutaDesde = Time.time;
                            // Y si el camino quedo cortado (una isla de la malla: la losa sobre la torre A de la mansion, a la que se entra
                            // desde la escalera de servicio, o el hueco bajo un tramo de escalera al que se cae si lo empujan en plena
                            // pelea; rastros de sub32, 232 s parado en cada uno), a los 2 s se vuelve caminando al ultimo lugar desde
                            // el que habia camino entero, como haria una persona que se metio en un rincon sin salida. Si a los 10 s
                            // sigue sin ruta (hay una pared en el medio), se lo lleva a ese lugar con el mismo teletransporte de las
                            // trabas, que queda anotado.
                            if (path.status != NavMeshPathStatus.PathComplete && hayConRuta)
                            {
                                if (sinRutaTotal < 0f) sinRutaTotal = Time.time;
                                if (Time.time - sinRutaTotal > 10f)
                                {
                                    Log($"TELEPORT por traba (sin ruta 10 s en {yo.transform.position}) hacia {conRuta}");
                                    yo.transform.position = conRuta; Physics.SyncTransforms();
                                    sinRutaTotal = -1f; sinRutaDesde = -1f; volviendoHasta = 0f; tPath = 0f; tAvance = Time.time;
                                }
                                else if (Time.time - sinRutaDesde > 2f)
                                {
                                    volviendoHasta = Time.time + 4f; sinRutaDesde = -1f; sig = conRuta; correr = false; quieto = false;
                                    Log($"Sin ruta en {yo.transform.position}: vuelve a {conRuta}");
                                }
                            }
                        }
                        else
                        {
                            sinRutaDesde = -1f; tPath = Mathf.Min(tPath, Time.time + 0.25f);
                            correr = CaminoDelPiloto.DistanciaEnElPlano(meta, yo.transform.position) > PasoCorriendo(yo) * CaminoDelPiloto.MargenDePaso;
                        }
                    }
                    else { sinRutaDesde = -1f; sig = cs[esquina]; correr = CaminoDelPiloto.Correr(cs, esquina, yo.transform.position, PasoCorriendo(yo)); }
                }
                mirar = sig + Vector3.up * 1.4f; quiereMirar = true; caminar = true;
                // Parado justo encima del punto no hay direccion que seguir (cualquier giro seria ruido): quieto, mirando al blanco si lo hay.
                if (quieto || CaminoDelPiloto.DistanciaEnElPlano(sig, yo.transform.position) <= 0.15f) { caminar = false; quiereMirar = enemigo != null; mirar = blanco; }
            }
            if (quiereMirar)
            {
                var dir = mirar - cam.position;
                float yaw = Vector3.SignedAngle(Vector3.ProjectOnPlane(cam.forward, Vector3.up), Vector3.ProjectOnPlane(dir, Vector3.up), Vector3.up);
                float dp = (Mathf.Asin(Mathf.Clamp(dir.normalized.y, -1, 1)) - Mathf.Asin(Mathf.Clamp(cam.forward.y, -1, 1))) * Mathf.Rad2Deg;
                if (enVehiculo) In.Mover(new Vector2(Mathf.Clamp(yaw * 4f, -60, 60), Mathf.Clamp(dp * 4f, -40, 40)));
                // Caminando se gira el cuerpo hacia la esquina desde los pies (no desde la camara, que va corrida al hombro) y sin tope.
                else { yo.Motor.RotateYaw(caminar ? Vector3.SignedAngle(Vector3.ProjectOnPlane(yo.transform.forward, Vector3.up), Vector3.ProjectOnPlane(mirar - yo.transform.position, Vector3.up), Vector3.up) : Mathf.Clamp(yaw, -18, 18)); drv.Rig.AddPitch(Mathf.Clamp(dp, -8, 8) * 0.5f); }
                // Solo se tira apuntando al blanco: caminando "yaw" es hacia la esquina del camino, y antes se tiraba a la nada.
                disparar = enemigo != null && !caminar && Mathf.Abs(yaw) < 6f;
            }
            if (rastro != null) rastroCtx = $"{yo.transform.position.x:0.00};{yo.transform.position.y:0.00};{yo.transform.position.z:0.00};{yo.transform.eulerAngles.y:0.0};{(caminar ? 1 : 0)};{(pelea ? 1 : 0)};{(enemigo != null ? enemigo.Id : -1)};{esquina}/{path.corners.Length};{mirar.x:0.00};{mirar.y:0.00};{mirar.z:0.00};{meta.x:0.0};{meta.y:0.0};{meta.z:0.0};{dist:0.0}";
            In.BotonIzquierdo(disparar && Time.time % 2.5f < 1.9f);
            if (!enVehiculo && yo.Weapon != null && yo.Weapon.CurrentAmmo <= 0 && !yo.Weapon.IsReloading) { In.Apretar(Key.R); yield return null; In.Soltar(Key.R); }
            Teclas(caminar, Key.W); Teclas(caminar && correr, Key.LeftShift);
            // usar: [E] mantenida 4 s y soltada 1 s cuando estamos junto al objetivo
            bool usar = !sigilo && hayGol && dist < 6.5f && !enVehiculo && (Time.time % 5f) < 4f;
            // Objetivo de otro rol (la carga solo la pone el Asalto): como un jugador, se manda al que puede ([Q] sobre el objeto).
            var ajeno = enVehiculo ? null : OrdenableAjeno(yo);
            if (ajeno != null)
            {
                usar = false;
                bool yaAsignado = ajeno is CargaExplosiva c && c.Asignado != null;
                if (!yaAsignado && Time.time > tMandar)
                {
                    tMandar = Time.time + 10f; bool ok = drv.EnviarAInteractuar(ajeno, 0); Log($"Mandar al {ajeno.QuienDebe} a {ajeno.NombreParaOrden}: {ok}");
                    // El aliado viene caminando: el limite del objetivo se cuenta de nuevo desde la primera orden (una sola vez).
                    if (ok && mandado != clave) { mandado = clave; tClave = Time.time; }
                }
            }
            if (caido != null) usar = dist < 1.6f;   // [E] sostenida sin soltar hasta que se levanta
            Teclas(usar, Key.E);

            if (!caminar) { tAvance = Time.time; ultima = yo.transform.position; }
            else if (Vector3.Distance(yo.transform.position, ultima) > 2f) { ultima = yo.transform.position; tAvance = Time.time; }
            else if (Time.time - tAvance > 6f && path.corners.Length > 0)
            {
                if (OperacionDirector.Instancia != null) Log($"Traba en {yo.transform.position}, esquina {esquina} de {path.corners.Length}, meta {meta}");
                var cs = path.corners; var p = cs[Mathf.Min(esquina + (trabas++ > 1 ? 1 : 0), cs.Length - 1)];
                Log($"TELEPORT por traba hacia {p} (objetivo a {dist:0} m)");
                var o = OperacionDirector.Instancia;
                if (o != null) o.TeletransportarEscuadra(p, yo.transform.rotation); else yo.transform.position = p + Vector3.up * SP.Actors.SoldierMotor.PivoteSobrePiso;
                Physics.SyncTransforms(); tAvance = Time.time; tPath = 0;
            }
        }
        In.SoltarTodo(); EntradaVirtual.IgnorarHumano = false; if (rastro != null) rastro.Close();
        Log($"Punteria: {punteria.Tomas} blancos tomados, {punteria.Cambios} cambios entre blancos vivos y {vaivenes} vaivenes de camara en {cuadros - cuadroInicio} cuadros");
        Log($"Nivel terminado: {Clave()} terminado={Terminado()}");
        if (sinDios)
        {
            var gn = GuiaDeNivel.Actual as DirectorDeNivelBase; var md = MisionDirector.Instancia;
            string res = gn != null ? (gn.Victoria ? "VICTORIA" : gn.Terminado ? "DERROTA (" + gn.MotivoDeDerrota + ")" : "sin terminar al tope")
                : md != null ? (md.Fase == FaseDeMision.Victoria ? "VICTORIA" : md.Fase == FaseDeMision.Derrota ? "DERROTA" : "sin terminar al tope") : "?";
            Log($"RESULTADO SIN DIOS: {res}; fase {Clave()}; {Time.time - inicio:0} s de juego");
        }
    }
}
