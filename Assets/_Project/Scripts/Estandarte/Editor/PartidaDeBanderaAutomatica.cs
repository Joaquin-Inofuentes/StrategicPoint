using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Dominio;
using SP.Estandarte;

namespace SP.EditorTools
{
    // Juega CAPTURA LA BANDERA entera en modo Play, con la IA en los dos bandos, y deja fotos:
    //   XVFB=1 Tools/Linux/unity_cola.sh bandera -executeMethod SP.EditorTools.PartidaDeBanderaAutomatica.Correr -pilotobandera
    //       [-escena SC_Bandera_Cantera] [-salida carpeta] [-fotos] [-semilla N] [-paso 0.1] [-exigir]     (sin -quit)
    public static class PartidaDeBanderaAutomatica
    {
        const string Clave = "sp_partida_bandera";
        static float informe, limite, foto, paso;
        static int fotos;
        static bool sembrada;
        // Medicion: cuantos soldados a pie (sin los defensores) no se movieron en la ventana, y el mayor rato sin novedades.
        const float Ventana = 5f, SequiaMaxima = 90f;
        static float muestra, ultimaNovedad, mayorSequia, trabadaDesde = -1f, mayorTrabada;
        static int plantados, medidos, novedades;
        static readonly float[] avance = new float[2];   // metros por segundo: [0] sin blanco, [1] con blanco
        static readonly int[] muestras = new int[2];
        static bool perfilInformado;
        static readonly System.Collections.Generic.Dictionary<int, Vector3> antesEn = new System.Collections.Generic.Dictionary<int, Vector3>();

        static void Medir(BanderaDirector d, float t)
        {
            var p = d.Partida;
            int n = p.Tomas(TeamId.Player) + p.Tomas(TeamId.Enemy) + p.Devoluciones(TeamId.Player) + p.Devoluciones(TeamId.Enemy)
                  + p.CapturasTotales(TeamId.Player) + p.CapturasTotales(TeamId.Enemy);
            if (n != novedades || p.Fase == FaseDeBandera.Intermedio) { novedades = n; ultimaNovedad = t; }
            mayorSequia = Mathf.Max(mayorSequia, t - ultimaNovedad);
            bool trabada = p.De(TeamId.Player).Estado == EstadoDeEstandarte.Llevado && p.De(TeamId.Enemy).Estado == EstadoDeEstandarte.Llevado;
            if (!trabada) trabadaDesde = -1f;
            else { if (trabadaDesde < 0f) trabadaDesde = t; mayorTrabada = Mathf.Max(mayorTrabada, t - trabadaDesde); }
            if (t < muestra) return;
            muestra = t + Ventana;
            var ahora = new System.Collections.Generic.Dictionary<int, Vector3>();
            foreach (var s in ActorRegistry.All)
            {
                if (s == null || s.Role == RoleType.Civilian || s.Health == null || !s.Health.IsAlive || !s.gameObject.activeInHierarchy) continue;
                if (s.Brain != null && s.Brain.MontadoEnVehiculo) continue;
                ahora[s.Id] = s.transform.position;
                if (p.Fase == FaseDeBandera.Intermedio || d.RolDe(s) == RolDeBandera.Defensor || !antesEn.TryGetValue(s.Id, out var antes)) continue;
                medidos++;
                if (s.Brain != null) { int c = s.Brain.CurrentTarget != null ? 1 : 0; avance[c] += Vector3.Distance(s.transform.position, antes) / Ventana; muestras[c]++; }
                if ((s.transform.position - antes).sqrMagnitude < 1f) plantados++;
            }
            if (!perfilInformado && t > 30f)
            {
                perfilInformado = true;
                foreach (var s in ActorRegistry.All)
                    if (s != null && s.Brain != null && s.Weapon != null && s.Health.IsAlive && s.gameObject.activeInHierarchy && s.Role != RoleType.Civilian)
                        Debug.Log($"[Perfil] {s.Team} {s.Role} vida={s.Health.MaxHealth} alcance={s.Brain.EffectiveAttackRange:0.0} vision={s.Brain.EffectiveVisionRange:0.0} velocidad={s.Motor.MoveSpeed:0.00} arma={s.Weapon.CurrentWeaponKind}");
            }
            antesEn.Clear();
            foreach (var par in ahora) antesEn[par.Key] = par.Value;
        }
        static readonly System.Collections.Generic.HashSet<string> vistas = new System.Collections.Generic.HashSet<string>();

        static string Arg(string nombre, string porDefecto = null)
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, nombre);
            return i >= 0 && i + 1 < a.Length ? a[i + 1] : porDefecto;
        }

        public static void Correr()
        {
            SessionState.SetBool(Clave, true);
            EditorSceneManager.OpenScene(Plano_Estandarte.Ruta(Arg("-escena", AjustesDeBandera.EscenaDeRio)));
            EditorApplication.isPlaying = true;
        }

        [InitializeOnLoadMethod]
        static void Enganchar()
        {
            if (!SessionState.GetBool(Clave, false)) return;
            EditorApplication.update -= Paso;
            EditorApplication.update += Paso;
        }

        static void Paso()
        {
            if (limite == 0f) limite = (float)EditorApplication.timeSinceStartup + 1500f;
            var d = EditorApplication.isPlaying ? BanderaDirector.Activo : null;
            if (d != null && d.Partida != null)
            {
                var p = d.Partida;
                Application.runInBackground = true;
                Time.captureDeltaTime = paso > 0f ? paso : paso = float.Parse(Arg("-paso", "0.05"), System.Globalization.CultureInfo.InvariantCulture);
                SinDibujar();
                EditorApplication.QueuePlayerLoopUpdate();
                if (!sembrada) { sembrada = true; UnityEngine.Random.InitState(int.TryParse(Arg("-semilla"), out var sm) ? sm : 1234); PonerFondoDeMinimapa(); }
                float t = Time.timeSinceLevelLoad;
                Medir(d, t);
                if (t >= informe) { informe = t + 20f; Informar(d, "[Partida]"); if (t - ultimaNovedad > 45f) Volcar(d, t); }
                if (Array.IndexOf(Environment.GetCommandLineArgs(), "-fotos") >= 0) Fotos(d, t);
                // La pantalla de victoria detiene el tiempo del juego: la espera va por reloj real.
                float real = (float)EditorApplication.timeSinceStartup;
                if (p.Fase == FaseDeBandera.Terminada)
                {
                    if (foto == 0f) { foto = real; return; }
                    if (real < foto + 2f) return;
                    Informar(d, $"[Partida] FIN gana {p.Ganador}");
                    Debug.Log($"[Partida] MEDIDA caidos={d.Caidos[(int)TeamId.Player]}-{d.Caidos[(int)TeamId.Enemy]} plantados={(medidos > 0 ? 100f * plantados / medidos : 0f):0}% mayorSequia={mayorSequia:0}s mayorEmpateTrabado={mayorTrabada:0}s avanceSinBlanco={avance[0] / Mathf.Max(1, muestras[0]):0.00} avanceConBlanco={avance[1] / Mathf.Max(1, muestras[1]):0.00} aguanteRival={d.aguanteDelRival}");
                    if (Array.IndexOf(Environment.GetCommandLineArgs(), "-fotos") >= 0) Foto(d, "fin", false);
                    // -exigir: la partida REAL tiene que jugarse (sale con 1 si no).
                    int falla = 0;
                    if (Array.IndexOf(Environment.GetCommandLineArgs(), "-exigir") >= 0)
                    {
                        int capturas = p.CapturasTotales(TeamId.Player) + p.CapturasTotales(TeamId.Enemy);
                        string mal = (d.Robos[0] == 0 || d.Robos[1] == 0 ? " un bando nunca robo;" : "")
                            + (capturas < 2 ? " menos de 2 capturas;" : "") + (mayorSequia > SequiaMaxima ? $" {mayorSequia:0} s sin novedades;" : "");
                        Debug.Log(mal.Length == 0 ? "[Partida] EXIGENCIA OK" : "[Partida] EXIGENCIA FALLA:" + mal);
                        falla = mal.Length == 0 ? 0 : 1;
                    }
                    Salir(falla);
                    return;
                }
            }
            if (EditorApplication.timeSinceStartup > limite) { Debug.Log("[Partida] sin terminar"); Salir(2); }
        }

        // Al entrar en Play desde el editor la primera escena no llega como Single y el fondo no se pone solo (en el juego si).
        static void PonerFondoDeMinimapa()
        {
            var nombre = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            var fondo = Resources.Load<GameObject>(SP.Presentation.FondoDeMinimapa.Carpeta + nombre);
            if (fondo != null && GameObject.Find(nombre) == null) UnityEngine.Object.Instantiate(fondo).name = fondo.name;
        }

        // Sin dispositivo grafico (-nographics) la camara del minimapa tira el Editor abajo al dibujar lineas y estelas:
        // ninguna camara dibuja nada (solo en memoria, no se guarda). La partida no usa las camaras.
        internal static void SinDibujar()
        {
            if (SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null) return;
            foreach (var c in Resources.FindObjectsOfTypeAll<Camera>()) { c.cullingMask = 0; c.enabled = false; }
            foreach (var l in UnityEngine.Object.FindObjectsByType<LineRenderer>()) l.forceRenderingOff = true;
            foreach (var l in UnityEngine.Object.FindObjectsByType<TrailRenderer>()) l.forceRenderingOff = true;
        }

        // Partida trabada: donde esta cada uno, que orden tiene y a quien le tira.
        internal static void Volcar(BanderaDirector d, float t)
        {
            var linea = new System.Text.StringBuilder($"[Trabada] {t:0}s\n");
            foreach (var s in ActorRegistry.All)
            {
                if (s == null || s.Role == RoleType.Civilian || s.Health == null || !s.Health.IsAlive || s.Brain == null) continue;
                var p = s.transform.position;
                antesEn.TryGetValue(s.Id, out var antes);
                var blanco = s.Brain.CurrentTarget;
                linea.Append($"  {s.Team} {s.Id} {d.RolDe(s)} en {p} avanzo {(antes == Vector3.zero ? -1f : Vector3.Distance(p, antes)):0.0} va a {d.DestinoDe(s)} orden {s.Brain.CurrentOrderDestination} ")
                    .Append(blanco != null ? $"blanco {blanco.Team} {blanco.Id} a {Vector3.Distance(blanco.transform.position, p):0.0} m" : "sin blanco")
                    .Append(s.Brain.MontadoEnVehiculo ? " montado" : "").Append('\n');
            }
            foreach (var v in SP.Vehicles.Vehicle.Todos) if (v != null && !v.IsDestroyed) linea.Append($"  VEHICULO {v.name} {v.Bando} en {v.transform.position} chofer {v.Driver != null}\n");
            Debug.Log(linea.ToString());
        }

        static void Informar(BanderaDirector d, string que)
        {
            var p = d.Partida;
            int a = 0, e = 0;
            foreach (var s in ActorRegistry.All)
                if (s != null && s.Role != RoleType.Civilian && s.Health != null && s.Health.IsAlive) { if (s.Team == TeamId.Player) a++; else e++; }
            Debug.Log($"{que} t={Time.timeSinceLevelLoad:0}s ronda={p.Ronda} rondas={p.Rondas(TeamId.Player)}-{p.Rondas(TeamId.Enemy)} capturas={p.CapturasTotales(TeamId.Player)}-{p.CapturasTotales(TeamId.Enemy)} " +
                      $"robos={p.Tomas(TeamId.Player)}-{p.Tomas(TeamId.Enemy)} banderas={p.De(TeamId.Player).Estado}/{p.De(TeamId.Enemy).Estado} tropa={a}-{e} " +
                      $"compras={d.Compras} reapariciones={d.Reapariciones} ordenes={d.Ordenes}");
        }

        // Una foto general cada tanto y una la primera vez que pasa algo con una bandera.
        static void Fotos(BanderaDirector d, float t)
        {
            var p = d.Partida;
            if (t > 4f && vistas.Add("inicio")) { Foto(d, "inicio", true); Foto(d, "inicio_juego", false); }
            if (t > 25f && vistas.Add("t25")) Foto(d, "combate", false);
            var llevado = d.Portador(TeamId.Enemy) ?? d.Portador(TeamId.Player);
            if (llevado != null && vistas.Add("llevada")) Foto(d, "llevada", false, llevado.transform.position);
            if (llevado != null && vistas.Count > 2 && t > 45f && vistas.Add("llevada_mapa")) Foto(d, "llevada_mapa", true);
            if (p.Fase == FaseDeBandera.Intermedio && vistas.Add("ronda")) Foto(d, "ronda", false);
        }

        // cenital: el mapa entero; si no, la camara del juego (o una puesta sobre "mira"). La interfaz va incluida.
        static void Foto(BanderaDirector d, string nombre, bool cenital, Vector3? mira = null)
        {
            const int w = 1280, h = 720;
            var go = new GameObject("CamaraDeFoto");
            var cam = go.AddComponent<Camera>();
            var principal = Camera.main;
            if (principal != null) cam.CopyFrom(principal);
            if (cenital)
            {
                go.transform.SetPositionAndRotation(new Vector3(0f, 150f, 0f), Quaternion.Euler(90f, 90f, 0f));
                cam.orthographic = true;
                cam.orthographicSize = 50f;
                cam.farClipPlane = 400f;
            }
            else if (mira.HasValue)
            {
                go.transform.position = mira.Value + new Vector3(9f, 9f, -11f);
                go.transform.LookAt(mira.Value + Vector3.up);
            }
            var rt = new RenderTexture(w, h, 24);
            cam.targetTexture = rt;
            var lienzos = UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Exclude);
            var antes = new System.Collections.Generic.List<Canvas>();
            if (!cenital)
                foreach (var c in lienzos)
                    if (c.isRootCanvas && c.renderMode == RenderMode.ScreenSpaceOverlay)
                    { antes.Add(c); c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = cam; c.planeDistance = cam.nearClipPlane + 0.2f; }
            d.GetComponent<HudDeBandera>()?.Refrescar();
            Canvas.ForceUpdateCanvases();
            cam.Render();
            var activa = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            RenderTexture.active = activa;
            foreach (var c in antes) { c.renderMode = RenderMode.ScreenSpaceOverlay; c.worldCamera = null; }
            var carpeta = Arg("-salida", "Logs/bandera");
            Directory.CreateDirectory(carpeta);
            var escena = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            File.WriteAllBytes($"{carpeta}/{escena}_{++fotos:00}_{nombre}.png", tex.EncodeToPNG());
            cam.targetTexture = null;
            UnityEngine.Object.Destroy(tex);
            UnityEngine.Object.Destroy(rt);
            UnityEngine.Object.Destroy(go);
        }

        static void Salir(int codigo)
        {
            SessionState.SetBool(Clave, false);
            EditorApplication.update -= Paso;
            EditorApplication.Exit(codigo);
        }
    }
}
