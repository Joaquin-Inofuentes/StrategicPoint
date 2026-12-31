using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using SP.Ambiente;
using SP.Secuencias;

namespace SP.Historia
{
    // Solo con "-historiaauto <carpeta>": juega la campana entera en Play, capitulo por capitulo, y anota lo que pasa. Las misiones en
    // vehiculo y las de clima las juegan sus propios pilotos; en las de escuadra no hay piloto aca y la victoria se fuerza.
    public sealed class RecorridoDeHistoria : MonoBehaviour
    {
        public const string Argumento = "-historiaauto";
        const float Dt = 1f / 30f;

        static readonly StringBuilder informe = new StringBuilder();
        string carpeta;
        Keyboard teclado;
        int fallas;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Crear()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, Argumento);
            if (i < 0) return;
            var go = new GameObject("RecorridoDeHistoria");
            DontDestroyOnLoad(go);
            go.AddComponent<RecorridoDeHistoria>().carpeta = i + 1 < args.Length ? args[i + 1] : "Temp/historiaauto";
        }

        void Anotar(string s) { informe.AppendLine(s); Debug.Log("[RecorridoDeHistoria] " + s); }
        void Exigir(bool bien, string que) { if (!bien) { fallas++; Anotar("FALLA " + que); } }

        static IEnumerator Segundos(float s) { float fin = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < fin) yield return null; }
        static IEnumerator Hasta(Func<bool> listo, float tope) { float fin = Time.realtimeSinceStartup + tope; while (!listo() && Time.realtimeSinceStartup < fin) yield return null; }

        IEnumerator Tecla(Key k)
        {
            InputSystem.QueueStateEvent(teclado, new KeyboardState(k)); yield return null; yield return null;
            InputSystem.QueueStateEvent(teclado, new KeyboardState()); yield return null;
        }

        static T EnLaEscena<T>() where T : Component
        {
            foreach (var raiz in SceneManager.GetActiveScene().GetRootGameObjects()) { var c = raiz.GetComponentInChildren<T>(true); if (c != null) return c; }
            return null;
        }

        // Los lienzos se dibujan con una camara aparte, lejos del mapa, sobre una textura: sirve con y sin pantalla. No se usa la camara
        // de la mision: hacerlo cerraba el Editor. Que la radio no tape el HUD se mide aparte (LoQueTapa).
        void Foto(string nombre)
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return;
            var cam = new GameObject("CamaraDeFoto").AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.black;
            cam.transform.position = new Vector3(0f, 5000f, 0f);
            var rt = new RenderTexture(960, 540, 24); cam.targetTexture = rt;
            var lienzos = DeTodas<Canvas>().Where(c => c.isRootCanvas && c.renderMode == RenderMode.ScreenSpaceOverlay).ToArray();
            foreach (var c in lienzos) { c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = cam; c.planeDistance = 1f; }
            Canvas.ForceUpdateCanvases(); cam.Render(); Canvas.ForceUpdateCanvases(); cam.Render();
            var antes = RenderTexture.active; RenderTexture.active = rt;
            var tex = new Texture2D(960, 540, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, 960, 540), 0, 0); tex.Apply();
            RenderTexture.active = antes;
            File.WriteAllBytes(Path.Combine(carpeta, nombre + ".png"), tex.EncodeToPNG());
            foreach (var c in lienzos) { c.renderMode = RenderMode.ScreenSpaceOverlay; c.worldCamera = null; }
            cam.targetTexture = null; Destroy(cam.gameObject); Destroy(rt); Destroy(tex);
        }

        static Rect EnPantalla(Graphic g)
        {
            if (g == null || g.canvas == null) return default;
            var e = new Vector3[4]; g.rectTransform.GetWorldCorners(e);
            var lienzo = g.canvas.rootCanvas;
            var cam = lienzo.renderMode == RenderMode.ScreenSpaceOverlay ? null : lienzo.worldCamera;
            Vector2 a = RectTransformUtility.WorldToScreenPoint(cam, e[0]), b = RectTransformUtility.WorldToScreenPoint(cam, e[2]);
            return Rect.MinMaxRect(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y));
        }

        // Textos e imagenes visibles de otros lienzos que quedan debajo de la tarjeta de radio (sin contar velos de pantalla entera).
        string LoQueTapa()
        {
            var radio = GrupoDeRadio();
            if (radio == null || radio.GetComponent<Image>() == null || radio.GetComponent<Image>().canvas == null) return "sin radio";
            var tarjeta = EnPantalla(radio.GetComponent<Image>());
            var tapados = DeTodas<Graphic>()
                .Where(g => g.enabled && g.canvas != null && g.canvas.enabled && g.canvas.renderMode != RenderMode.WorldSpace && !g.transform.IsChildOf(radio.transform.parent)
                    && g.color.a * g.canvasRenderer.GetInheritedAlpha() > 0.05f && (!(g is Text t) || t.text.Length > 0))
                .Where(g => { var r = EnPantalla(g); return r.width * r.height < Screen.width * Screen.height * 0.5f && r.Overlaps(tarjeta); })
                .Select(g => { var r = EnPantalla(g); return $"{g.canvas.rootCanvas.name}/{g.name}(x {r.xMin / Screen.width:0.00}-{r.xMax / Screen.width:0.00}, y {r.yMin / Screen.height:0.00}-{r.yMax / Screen.height:0.00})"; }).Distinct().ToArray();
            string donde = $"tarjeta x {tarjeta.xMin / Screen.width:0.00}-{tarjeta.xMax / Screen.width:0.00}, y {tarjeta.yMin / Screen.height:0.00}-{tarjeta.yMax / Screen.height:0.00}, pantalla {Screen.width}x{Screen.height}";
            return (tapados.Length == 0 ? "nada" : string.Join(", ", tapados)) + " [" + donde + "]";
        }

        // La escena abierta: foto, SALTAR y afuera ([Esc] ahora es la pausa).
        IEnumerator Escena(string foto, string id, Momento m)
        {
            yield return Hasta(() => EscenaDeHistoria.Activa != null, 30f);
            var e = EscenaDeHistoria.Activa;
            Exigir(e != null && e.Capitulo.Id == id && e.Momento == m, $"{foto}: se esperaba {id}/{m}, hay {(e == null ? "nada" : e.Capitulo.Id + "/" + e.Momento)}");
            if (e == null) yield break;
            yield return Segundos(1.5f); Foto(foto);
            e.Saltar();
            yield return Segundos(0.3f);
        }

        bool RadioVisible()
        {
            var r = GrupoDeRadio();
            return r != null && r.alpha > 0.99f;
        }

        static CanvasGroup GrupoDeRadio()
        {
            var r = DirectorDeHistoria.Instancia != null ? DirectorDeHistoria.Instancia.Radio : null;
            return r != null ? r.GetComponentInChildren<CanvasGroup>() : null;
        }

        // Todo lo que cuelga de las escenas cargadas y de lo que sobrevive a los cambios de escena (sin barrer el juego entero).
        System.Collections.Generic.IEnumerable<T> DeTodas<T>() where T : Component
        {
            var raices = SceneManager.GetActiveScene().GetRootGameObjects().Concat(gameObject.scene.GetRootGameObjects());
            return raices.SelectMany(r => r.GetComponentsInChildren<T>(false));
        }

        // El piloto de los niveles vive en Editor: lo enchufa SP.EditorTools.JugarCampana. 'soltar' olvida el nivel anterior.
        public static Action<float> PilotoDeSuelo;
        public static Action SoltarPiloto;
        // El piloto de la Operacion es el del grabador de video (Assets/ZzGrabador); tambien lo enchufa JugarCampana.
        public static Func<float, Action<string>, IEnumerator> PilotoDeOperacion;
        const float TopeDeNivel = 900f;   // segundos de juego

        readonly System.Collections.Generic.Dictionary<string, string> resultados = new System.Collections.Generic.Dictionary<string, string>();
        void Resultado(string id, string r) { resultados[id] = r; EscribirRegistro(); }

        public const string Registro = "Docs/FASE_TOTAL/historia_campana.tsv";
        static readonly string[] CarpetasDeCapitulos = { "Historia", "Niveles", "Operacion", "Mision", "Tutorial", "Secuencias", "Ambiente", "Dominio" };

        // Huella del codigo de runtime de los capitulos: un resultado de otra version no vale.
        public static string Huella()
        {
            var raiz = Path.Combine(Application.dataPath, "_Project/Scripts");
            var texto = new StringBuilder();
            foreach (var carpeta in CarpetasDeCapitulos)
                foreach (var f in Directory.GetFiles(Path.Combine(raiz, carpeta), "*.cs", SearchOption.AllDirectories).Where(f => !f.Replace('\\', '/').Contains("/Editor/")).OrderBy(f => f, StringComparer.Ordinal))
                    texto.Append(File.ReadAllText(f).Replace("\r", ""));
            using (var md5 = System.Security.Cryptography.MD5.Create())
                return BitConverter.ToString(md5.ComputeHash(Encoding.UTF8.GetBytes(texto.ToString()))).Replace("-", "").ToLowerInvariant();
        }

        void EscribirRegistro()
        {
            if (!Application.isEditor || Soloestos != null) return;   // una corrida parcial no pisa el registro de la campana
            var t = new StringBuilder("# huella\t" + Huella() + "\n");
            foreach (var par in resultados) t.Append(par.Key).Append('\t').Append(par.Value).Append('\n');
            File.WriteAllText(Path.Combine(Application.dataPath, "..", Registro), t.ToString());
        }

        // "-capitulos n5,tutorial": juega solo esos, para reproducir una falla sin recorrer la campana entera.
        static string[] Soloestos
        {
            get { var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, "-capitulos"); return i >= 0 && i + 1 < a.Length ? a[i + 1].Split(',') : null; }
        }

        static bool Victoria()
        {
            var r = SP.Presentation.GameOutcomeController.Activo;
            return r != null && r.VictoriaEnPantalla;
        }

        static bool GanoDominio()
        {
            var d = SP.Dominio.DominioDirector.Activo;
            return d != null && d.Tablero.Fase == SP.Dominio.FaseDePartida.Terminada && d.Tablero.Ganador == SP.Combat.TeamId.Player;
        }

        string trabado;

        IEnumerator Operacion(string n)
        {
            trabado = null;
            bool vista = false, listo = false;
            var vigia = StartCoroutine(VigilarRadio(v => vista = v));
            yield return PilotoDeOperacion(1800f, donde => { trabado = donde; listo = true; });
            Time.captureDeltaTime = 0f;
            StopCoroutine(vigia);
            SP.Core.ModoDios.Poner(false);
            // La Operacion cierra con una toma antes de la pantalla de victoria.
            if (trabado == null) yield return Hasta(Victoria, 120f);
            Anotar($"{n}: piloto de la Operacion {(listo ? "termino" : "no termino")}, trabado={trabado ?? "-"}");
            Exigir(vista, n + ": no se vio la radio");
        }

        IEnumerator VigilarRadio(Action<bool> vista)
        {
            while (true)
            {
                // Sin dispositivo grafico, dibujar estelas cierra el Editor.
                foreach (var cam in Camera.allCameras) cam.cullingMask = 0;
                if (RadioVisible()) vista(true);
                yield return null;
            }
        }

        // Por que una fase no termina, con numeros (hoy solo interesa la antena del Nivel 5).
        void Medir(string n, float segundos)
        {
            var antena = SP.Niveles.GuiaDeNivel.Actual as SP.Niveles.Nivel5_LaAntena;
            var d = SP.Player.PlayerInputDriver.Activo;
            var yo = d != null && d.Brain != null ? d.Brain.Current : null;
            if (antena == null || yo == null) return;
            int vivos = SP.Core.ActorRegistry.CountAlive(SP.Combat.TeamId.Player);
            var meta = antena.PuntoObjetivo(); var p = yo.transform.position;
            Anotar($"{n}: t={segundos:0}s fase={antena.Clave} transmision={antena.Transmision:0}/{SP.Niveles.Nivel5_LaAntena.SegundosDeTransmision:0} generadorCaido={antena.GeneradorCaido} " +
                $"distancia={Vector2.Distance(new Vector2(p.x, p.z), new Vector2(meta.x, meta.z)):0.0}m altura={p.y - meta.y:0.0}m vivos={vivos}");
        }

        // Niveles de escuadra: el piloto camina, tira y usa. Nadie fuerza fases ni la victoria.
        IEnumerator Suelo(string n)
        {
            SoltarPiloto?.Invoke();
            Time.captureDeltaTime = Dt;
            float inicio = Time.time, pared = Time.realtimeSinceStartup;
            bool vista = false;
            float medicion = 60f;
            while (Time.time - inicio < TopeDeNivel && Time.realtimeSinceStartup - pared < 1500f)
            {
                var r = SP.Presentation.GameOutcomeController.Activo;
                if (r != null && r.IsShowing) break;
                PilotoDeSuelo(Time.deltaTime);
                if (Time.time - inicio >= medicion) { medicion += 60f; Medir(n, Time.time - inicio); }
                if (!vista && RadioVisible()) { vista = true; Anotar($"{n}: la radio tapa: {LoQueTapa()}"); }
                yield return null;
            }
            Time.captureDeltaTime = 0f;
            SoltarPiloto?.Invoke();
            Exigir(vista, n + ": no se vio la radio");
        }

        bool tutorialEntero;

        IEnumerator Tutorial(string n)
        {
            yield return Hasta(() => SP.Tutorial.TutorialManager.Instance != null && SP.Player.PlayerInputDriver.Activo != null, 60f);
            var auto = SP.Tutorial.TutorialAutoPlayer.Lanzar(0, true, false);
            bool vista = false;
            float fin = Time.realtimeSinceStartup + 1200f;
            while (!auto.Cerrada && Time.realtimeSinceStartup < fin) { vista |= RadioVisible(); yield return null; }
            Anotar($"{n}: pasos ok={auto.PasosOk} reintento={auto.PasosConReintento} saltados={auto.PasosSaltados} fallidos={auto.PasosFallidos}");
            tutorialEntero = auto.Cerrada && auto.PasosSaltados == 0 && auto.PasosFallidos == 0;   // un paso saltado no es haberlo jugado
            Exigir(vista, n + ": no se vio la radio");
            SP.Tutorial.EntradaVirtual.IgnorarHumano = false;
        }

        const int IntentosDeDominio = 6;

        IEnumerator Dominio(string n)
        {
            var d = SP.Dominio.DominioDirector.Activo;
            if (d == null) yield break;
            if (d.GetComponent<SP.Dominio.PilotoDeDominio>() == null) d.gameObject.AddComponent<SP.Dominio.PilotoDeDominio>();
            Time.captureDeltaTime = Dt;
            bool vista = false;
            float fin = Time.realtimeSinceStartup + 1800f;
            while (d != null && d.Tablero.Fase != SP.Dominio.FaseDePartida.Terminada && Time.realtimeSinceStartup < fin)
            {
                // Sin dispositivo grafico, dibujar estelas cierra el Editor.
                foreach (var cam in Camera.allCameras) cam.cullingMask = 0;
                vista |= RadioVisible(); yield return null;
            }
            Time.captureDeltaTime = 0f;
            // La radio no se exige aca: el piloto de Dominio apaga el mando del jugador, y sin mando DirectorDeHistoria no habla.
            if (vista) Anotar(n + ": se vio la radio");
        }

        IEnumerator Start()
        {
            Directory.CreateDirectory(carpeta);
            informe.Clear();
            Application.logMessageReceived += (m, s, tipo) => { if (tipo == LogType.Exception) Anotar("EXCEPCION " + m + " | " + s.Split('\n')[0]); };
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
#if UNITY_EDITOR
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
#endif
            teclado = InputSystem.AddDevice<Keyboard>();
            ProgresoDeHistoria.OlvidarVistas();
            DirectorDeHistoria.Encender();
            yield return Segundos(3f);

            foreach (var c in GuionDeCampana.Capitulos)
            {
                if (Soloestos != null && Array.IndexOf(Soloestos, c.Id) < 0) continue;
                string n = c.Numero.ToString("00") + "_" + c.Id, destino = c.Escenas[0];
                SP.Core.SceneLoader.Cargar(destino);
                yield return Escena(n + "_1_entrada", c.Id, Momento.Antes);
                yield return Hasta(() => SceneManager.GetActiveScene().name == destino, 90f);
                Exigir(SceneManager.GetActiveScene().name == destino, c.Id + ": no cargo " + destino);
                yield return Segundos(2f);
                var secuencia = EnLaEscena<Secuencia>();
                var nivel = EnLaEscena<NivelAmbiente>();
                string como;
                if (secuencia != null)
                {
                    secuencia.Automatico = true;
                    if (secuencia.Fase == FaseDeSecuencia.Intro) secuencia.TerminarCinematica();
                    yield return Volar(secuencia, n);
                    Exigir(secuencia.Fase == FaseDeSecuencia.Final || secuencia.Fase == FaseDeSecuencia.Completada, c.Id + ": el piloto no gano");
                    como = $"piloto de vehiculo: {secuencia.Fase}, caidas={secuencia.Caidas}, t={secuencia.Tiempo:0}s";
                }
                else if (nivel != null)
                {
                    nivel.Automatico = true;
                    yield return Caminar(nivel, n);
                    como = $"bot de clima: {nivel.Estado}, t={nivel.Tiempo:0}s";
                }
                else
                {
                    bool gano = false;
                    if (c.Id == "tutorial") { yield return Tutorial(n); gano = tutorialEntero && SP.Tutorial.TutorialManager.Instance != null && SP.Tutorial.TutorialManager.Instance.Terminado; como = "piloto del tutorial"; }
                    else if (c.Id == "dominio") 
                    {
                        // Como una persona: si pierde, vuelve a intentar. Sin nadie jugando, el piloto gana una de cada tres en NORMAL (dominio_partidas.tsv).
                        int intento = 1;
                        yield return Dominio(n); gano = GanoDominio();
                        while (!gano && intento < IntentosDeDominio)
                        {
                            Anotar($"{n}: intento {intento} perdido, se reintenta");
                            // La pantalla de derrota deja el juego en pausa; REINTENTAR la suelta, y esto hace lo mismo.
                            if (EscenaDeHistoria.Activa != null) EscenaDeHistoria.Activa.Cerrar(false);
                            SP.Core.RelojDeJuego.PedirEscala(1f);
                            SP.Core.SceneLoader.Cargar(destino);
                            // Sin dibujar desde el primer cuadro: con -nographics, las estelas de la partida nueva cierran el Editor.
                            float listoEn = Time.realtimeSinceStartup + 6f, hasta = listoEn + 90f;
                            while (Time.realtimeSinceStartup < listoEn || (Time.realtimeSinceStartup < hasta && (SceneManager.GetActiveScene().name != destino || SP.Dominio.DominioDirector.Activo == null)))
                            {
                                foreach (var cam in Camera.allCameras) cam.cullingMask = 0;
                                if (EscenaDeHistoria.Activa != null) EscenaDeHistoria.Activa.Cerrar(false);
                                yield return null;
                            }
                            intento++;
                            yield return Dominio(n); gano = GanoDominio();
                        }
                        como = $"piloto de Dominio (NORMAL, intento {intento} de {IntentosDeDominio})";
                    }
                    else if (c.Id == "n2" && PilotoDeOperacion != null) { yield return Operacion(n); gano = Victoria(); como = "piloto del grabador (modo dios)" + (trabado != null ? ", trabado en " + trabado : ""); }
                    else if (PilotoDeSuelo != null && c.Id != "n2") { yield return Suelo(n); gano = Victoria(); como = "piloto de niveles (escuadra invulnerable)"; }
                    else como = "sin piloto que lo juegue";
                    como += gano ? ": VICTORIA" : ": NO GANADO";
                    Exigir(gano, c.Id + ": " + como);
                    if (!gano)
                    {
                        Resultado(c.Id, "NO_GANADO " + como); Anotar($"{n}: {como}");
                        // Que una escena de cierre que haya llegado a abrirse no tape la entrada del capitulo siguiente.
                        yield return Segundos(DirectorDeHistoria.SegundosDeResultado + 1f);
                        if (EscenaDeHistoria.Activa != null) EscenaDeHistoria.Activa.Cerrar(false);
                        continue;
                    }
                }
                Resultado(c.Id, "VICTORIA " + como);
                yield return Escena(n + "_3_cierre", c.Id, Momento.Despues);
                Anotar($"{n}: {como}; bajas={RegistroDeCampana.Bajas} derrotas={RegistroDeCampana.Derrotas}");
                SP.Core.ModoDios.Poner(false);
            }
            var final = GuionDeCampana.EscenaFinal(RegistroDeCampana.Final);
            if (RegistroDeCampana.HayFinal) yield return Escena("99_" + final.Id, final.Id, Momento.Despues);
            SP.Core.SceneLoader.Cargar("SC_MainMenu");
            yield return Hasta(() => SceneManager.GetActiveScene().name == "SC_MainMenu", 60f);
            yield return Segundos(2f);
            var diario = DiarioDeHistoria.Abrir(); diario.Ver(GuionDeCampana.Capitulos.Length - 1); yield return Segundos(0.5f); Foto("99_diario");
            diario.Cerrar();
            ProgresoDeHistoria.OlvidarVistas();
            Anotar($"FIN capitulos={GuionDeCampana.Capitulos.Length} final={final.Id} fallas={fallas}");
            File.WriteAllText(Path.Combine(carpeta, "historia.txt"), informe.ToString());
#if UNITY_EDITOR
            UnityEditor.EditorApplication.Exit(fallas == 0 ? 0 : 1);
#else
            Application.Quit(fallas == 0 ? 0 : 1);
#endif
        }

        float deuda;
        int PasosReales()
        {
            deuda += Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            int n = (int)(deuda / Dt); deuda -= n * Dt;
            return n;
        }

        // A tiempo real hasta que se vea la radio; despues, varios pasos por cuadro hasta el final.
        IEnumerator Volar(Secuencia s, string n)
        {
            bool vista = false;
            float tope = Time.realtimeSinceStartup + 900f;
            while (s != null && s.Fase != FaseDeSecuencia.Final && s.Fase != FaseDeSecuencia.Completada && Time.realtimeSinceStartup < tope)
            {
                for (int i = 0, pasos = vista ? 12 : PasosReales(); i < pasos; i++)
                {
                    var control = new Control();
                    s.Pilotar(ref control);
                    s.Paso(control, Dt);
                    if (s.Fase == FaseDeSecuencia.Final) break;
                }
                if (!vista && (RadioVisible() || s.Tiempo > 120f))
                {
                    vista = true;
                    Exigir(RadioVisible(), n + ": no se vio la radio");
                    Anotar($"{n}: la radio tapa: {LoQueTapa()}");
                    Foto(n + "_2_radio");
                }
                yield return null;
            }
            Exigir(vista, n + ": la mision termino sin que sonara la radio");
            Exigir(s != null && (s.Fase == FaseDeSecuencia.Final || s.Fase == FaseDeSecuencia.Completada), n + ": el piloto no termino");
            if (s != null && s.Fase == FaseDeSecuencia.Final) s.TerminarCinematica();
        }

        IEnumerator Caminar(NivelAmbiente nivel, string n)
        {
            var bot = new BotAmbiente(nivel);
            bool vista = false;
            float tope = Time.realtimeSinceStartup + 600f;
            while (nivel != null && nivel.Estado == EstadoAmbiente.Jugando && Time.realtimeSinceStartup < tope)
            {
                for (int i = 0, pasos = vista ? 6 : PasosReales(); i < pasos && nivel.Estado == EstadoAmbiente.Jugando; i++) nivel.Paso(bot.Mandar(Dt), Dt);
                if (!vista && (RadioVisible() || nivel.Tiempo > 120f))
                {
                    vista = true;
                    Exigir(RadioVisible(), n + ": no se vio la radio");
                    Anotar($"{n}: la radio tapa: {LoQueTapa()}");
                    Foto(n + "_2_radio");
                }
                yield return null;
            }
            Exigir(vista, n + ": la mision termino sin que sonara la radio");
            Exigir(nivel != null && nivel.Estado == EstadoAmbiente.Ganado, n + ": el bot no gano");
        }
    }
}
