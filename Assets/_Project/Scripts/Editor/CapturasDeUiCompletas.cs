using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using SP.Core;
using SP.Presentation;

namespace SP.EditorTools
{
    // Fotos reproducibles de TODAS las pantallas de UI en varias resoluciones (Play Mode real, por lote).
    //   XVFB=1 Tools/Linux/unity_cola.sh ui -executeMethod SP.EditorTools.CapturasDeUiCompletas.Correr -salida <carpeta> [-pantallas menu,dom] [-res 1280x720,960x540]
    // (SIN -quit: sale solo al terminar). La escena 3D se dibuja en una textura del tamano pedido y todos los canvas pasan
    // a una camara de UI con esa misma medida, asi el CanvasScaler reparte igual que en una pantalla real. Nada se guarda.
    public static class CapturasDeUiCompletas
    {
        const string Clave = "sp_capturas_ui";
        const BindingFlags Priv = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

        static readonly (int w, int h)[] Resoluciones =
            { (1920, 1080), (1280, 720), (1600, 720), (2400, 1080), (1024, 768), (844, 390), (720, 1600) };

        static IEnumerator rutina;
        static string salida;
        static string[] filtro;
        static (int w, int h)[] res;
        static Camera camaraUi;
        static RenderTexture rtMundo, rtUi;
        static RawImage fondoMundo;
        static int hechas;

        public static void Correr()
        {
            SessionState.SetBool(Clave, true);
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/SC_MainMenu.unity");
            EditorApplication.isPlaying = true;
        }

        [InitializeOnLoadMethod]
        static void Enganchar()
        {
            if (!SessionState.GetBool(Clave, false)) return;
            EditorApplication.update -= Paso;
            EditorApplication.update += Paso;
        }

        static string Arg(string nombre)
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, nombre);
            return i >= 0 && i + 1 < a.Length ? a[i + 1] : null;
        }

        static float limite;

        static void Paso()
        {
            if (!EditorApplication.isPlaying) return;
            if (rutina == null)
            {
                salida = Arg("-salida") ?? "Logs/ui";
                Directory.CreateDirectory(salida);
                filtro = Arg("-pantallas")?.Split(',');
                var r = Arg("-res");
                res = r == null ? Resoluciones : r.Split(',').Select(s => { var p = s.Split('x'); return (int.Parse(p[0]), int.Parse(p[1])); }).ToArray();
                Application.runInBackground = true;
                limite = Time.realtimeSinceStartup + 2400f;
                rutina = Aplanar(Todo());
            }
            EditorApplication.QueuePlayerLoopUpdate();
            bool sigue;
            try { sigue = rutina.MoveNext() && Time.realtimeSinceStartup < limite; }
            catch (Exception e) { Debug.LogError("[CapturasUi] " + e); sigue = false; }
            if (sigue) return;
            Debug.Log("[CapturasUi] LISTO " + hechas + " imagenes en " + salida);
            SessionState.SetBool(Clave, false);
            EditorApplication.update -= Paso;
            EditorApplication.Exit(hechas > 0 && ValidadorDePantallas.Informar(salida) == 0 ? 0 : 1);
        }

        // Ejecuta corrutinas anidadas paso a paso.
        static IEnumerator Aplanar(IEnumerator raiz)
        {
            var pila = new Stack<IEnumerator>();
            pila.Push(raiz);
            while (pila.Count > 0)
            {
                if (!pila.Peek().MoveNext()) { pila.Pop(); continue; }
                if (pila.Peek().Current is IEnumerator hijo) { pila.Push(hijo); continue; }
                yield return null;
            }
        }

        internal static IEnumerator Cuadros(int n)
        {
            int meta = Time.frameCount + n;
            while (Time.frameCount < meta) yield return null;
        }

        internal static IEnumerator Segundos(float s)
        {
            float t = Time.realtimeSinceStartup + s;
            while (Time.realtimeSinceStartup < t) yield return null;
        }

        static bool Quiero(string grupo) => filtro == null || filtro.Contains(grupo);

        static T Uno<T>() where T : UnityEngine.Object => UnityEngine.Object.FindFirstObjectByType<T>(FindObjectsInactive.Include);

        internal static IEnumerator Cargar(string escena, float espera)
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
            SceneManager.LoadScene(escena);
            yield return Cuadros(3);
            yield return Segundos(espera);
        }

        // ------------------------------------------------------------ dibujo
        static void Preparar()
        {
            if (camaraUi == null)
            {
                var go = new GameObject("__camaraDeUi", typeof(Camera));
                UnityEngine.Object.DontDestroyOnLoad(go);
                go.transform.position = new Vector3(0f, 5000f, 0f);
                camaraUi = go.GetComponent<Camera>();
                camaraUi.enabled = false;
                camaraUi.orthographic = true;
                camaraUi.clearFlags = CameraClearFlags.SolidColor;
                camaraUi.backgroundColor = Color.black;
                camaraUi.nearClipPlane = 0.1f;
                camaraUi.farClipPlane = 10f;
                var f = new GameObject("__fondoMundo", typeof(Canvas), typeof(RawImage));
                UnityEngine.Object.DontDestroyOnLoad(f);
                var cv = f.GetComponent<Canvas>();
                cv.renderMode = RenderMode.ScreenSpaceCamera;
                cv.sortingOrder = -32000;
                fondoMundo = f.GetComponent<RawImage>();
                fondoMundo.raycastTarget = false;
            }
        }

        static void Medir(int w, int h)
        {
            if (rtUi != null && rtUi.width == w && rtUi.height == h) return;
            var mundoViejo = rtMundo; var uiVieja = rtUi;
            rtMundo = new RenderTexture(w, h, 24);
            rtUi = new RenderTexture(w, h, 24);
            camaraUi.targetTexture = rtUi;
            camaraUi.orthographicSize = h / 2f;
            var principal = Camera.main;
            if (principal != null) principal.targetTexture = rtMundo;
            if (mundoViejo != null) { mundoViejo.Release(); UnityEngine.Object.DestroyImmediate(mundoViejo); }
            if (uiVieja != null) { uiVieja.Release(); UnityEngine.Object.DestroyImmediate(uiVieja); }
        }

        static void Convertir()
        {
            foreach (var c in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include))
            {
                if (!c.isRootCanvas || c.renderMode == RenderMode.WorldSpace) continue;
                if (c.renderMode != RenderMode.ScreenSpaceCamera || c.worldCamera != camaraUi)
                {
                    c.renderMode = RenderMode.ScreenSpaceCamera;
                    c.worldCamera = camaraUi;
                    c.planeDistance = 1f;
                }
            }
        }

        internal static IEnumerator Foto(string nombre)
        {
            Preparar();
            foreach (var (w, h) in res)
            {
                Medir(w, h);
                ValidadorDePantallas.Modo(w, h);
                var principal = Camera.main;
                if (principal != null) principal.targetTexture = rtMundo;
                Convertir();
                yield return Cuadros(3);
                Convertir();
                Canvas.ForceUpdateCanvases();
                ValidadorDePantallas.Preparar(w, h);   // con el lienzo ya a la escala de esta medida
                yield return Cuadros(1);
                Canvas.ForceUpdateCanvases();
                principal = Camera.main;
                fondoMundo.texture = rtMundo;
                fondoMundo.enabled = principal != null;
                if (principal != null) { principal.targetTexture = rtMundo; principal.Render(); }
                camaraUi.Render();
                ValidadorDePantallas.Anotar(nombre, camaraUi, w, h);
                var previo = RenderTexture.active;
                RenderTexture.active = rtUi;
                var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
                tex.Apply();
                RenderTexture.active = previo;
                File.WriteAllBytes($"{salida}/{nombre}_{w}x{h}.png", tex.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(tex);
                hechas++;
            }
            Debug.Log("[CapturasUi] " + nombre);
        }

        static void Llamar(object o, string metodo, params object[] args)
        {
            if (o == null) { Debug.LogWarning("[CapturasUi] sin objeto para " + metodo); return; }
            var m = o.GetType().GetMethods(Priv).FirstOrDefault(x => x.Name == metodo && x.GetParameters().Length == args.Length);
            if (m == null) { Debug.LogWarning("[CapturasUi] sin metodo " + metodo); return; }
            m.Invoke(o, args);
        }

        static void Activar(object o, string campo, bool activo)
        {
            var go = o?.GetType().GetField(campo, Priv)?.GetValue(o) as GameObject;
            if (go != null) go.SetActive(activo);
        }

        // ------------------------------------------------------------ recorrido
        static IEnumerator Todo()
        {
            yield return Cuadros(10);
            ModoDios.Poner(true);
            if (Quiero("menu")) yield return Menu();
            if (Quiero("carga")) yield return Carga();
            if (Quiero("n1")) yield return Nivel1();
            if (Quiero("niveles")) yield return OtrosNiveles();
            if (Quiero("tutorial")) yield return Tutorial();
            if (Quiero("dom")) yield return Dominio();
            if (Quiero("extra")) yield return PantallasExtra.Todo();
        }

        static IEnumerator Menu()
        {
            yield return Cargar("SC_MainMenu", 1.5f);
            var m = Uno<MainMenuController>();
            yield return Foto("menu_principal");
            m.OnExitClicked();
            yield return Foto("menu_salir");
            m.OnConfirmExitNo();
            m.OnConfiguracionesClicked();
            yield return Cuadros(3);
            yield return Foto("ajustes");
            var pausa = Uno<PauseController>();
            if (pausa != null)
            {
                pausa.OnSettingsBackClicked();
                pausa.OnControlsClicked();
                yield return Foto("controles");
                pausa.OnRebindClicked();
                yield return Foto("controles_reasignar");
                pausa.OnRebindBackClicked();
                pausa.OnControlsBackClicked();
            }
            yield return Segundos(0.5f);   // que termine de cerrarse antes de la foto siguiente
            m.MostrarNiveles();
            yield return Foto("niveles_1");
            m.MostrarPaginaDeNiveles(1);
            yield return Foto("niveles_2");
            m.MostrarEnDesarrollo(4);
            yield return Foto("niveles_bloqueado");
            m.PopupEnDesarrollo.SetActive(false);
            m.PanelNiveles.SetActive(false);
            m.MostrarDificultad();
            yield return Foto("dificultad");
            yield return Cargar("SC_MainMenu", 1f);
            m = Uno<MainMenuController>();
            m.MostrarAjustesDeDominio();
            yield return Foto("dominio_ajustes");
        }

        static IEnumerator Carga()
        {
            foreach (var destino in new[] { "SC_Gameplay" })
            {
                SceneLoader.Cargar(destino);
                yield return Cuadros(2);
                yield return Segundos(0.2f);   // la carga real dura ~0,35 s: mas tarde ya se ve la escena destino
                var c = Uno<LoadingScreenController>();
                if (c != null) c.StopAllCoroutines();
                yield return Foto("carga");
            }
        }

        internal static IEnumerator SaltarIntro()
        {
            var intro = Uno<SP.Mision.CinematicaDeIntro>();
            if (intro != null) intro.Saltar();
            SP.Operacion.CinematicaDeOperacion.Saltar();
            yield return Segundos(2.5f);
        }

        static IEnumerator Nivel1()
        {
            yield return Cargar("SC_Gameplay", 1f);
            yield return SaltarIntro();
            yield return Foto("n1_hud_inicio");
            yield return Segundos(9f);
            yield return Foto("n1_hud");
            var radial = SP.UI.MenuDeOrdenes.Activo;
            if (radial != null) { radial.Abrir(); yield return Segundos(0.6f); yield return Foto("n1_ordenes"); radial.Cerrar(); }
            var drv = SP.Player.PlayerInputDriver.Activo;
            if (drv != null) { drv.AlternarVista(); yield return Segundos(2f); yield return Foto("n1_tactica"); drv.AlternarVista(); yield return Segundos(1f); }
            var pausa = Uno<PauseController>();
            if (pausa != null)
            {
                pausa.ShowPause();
                yield return Foto("pausa");
                pausa.OnSettingsClicked();
                yield return Cuadros(3);
                yield return Foto("pausa_ajustes");
                pausa.OnSettingsBackClicked();
                pausa.OnControlsClicked();
                yield return Foto("pausa_controles");
                pausa.OnControlsBackClicked();
                pausa.OnMenuClicked();
                yield return Foto("pausa_salir");
                pausa.OnConfirmExitNo();
                pausa.OnContinueClicked();
            }
            var fin = GameOutcomeController.Activo;
            if (fin != null)
            {
                fin.ShowVictory();
                yield return Segundos(4.5f);
                yield return Foto("victoria");
            }
            yield return Cargar("SC_Gameplay", 1f);
            yield return SaltarIntro();
            fin = GameOutcomeController.Activo;
            if (fin != null)
            {
                fin.ShowDefeat("MURIO EL CIVIL");
                yield return Segundos(4.5f);
                yield return Foto("derrota");
            }
        }

        static IEnumerator OtrosNiveles()
        {
            var vistos = new[] { "SC_Gameplay", "SC_MainMenu", "SC_Loading", "SC_Tutorial", "SC_Dominio", "SC_TestLevel", "SC_Simulacion" };
            var escenas = EditorBuildSettings.scenes.Select(s => Path.GetFileNameWithoutExtension(s.path))
                .Where(n => !vistos.Contains(n) && !n.StartsWith("SC_Blockout") && !n.StartsWith("SC_Operacion_")).ToArray();
            foreach (var e in escenas)
            {
                yield return Cargar(e, 2f);
                yield return SaltarIntro();
                yield return Foto(e.Substring(3).ToLowerInvariant() + "_hud");
            }
        }

        static IEnumerator Tutorial()
        {
            SP.Tutorial.TutorialManager.ModoSimple = true;
            yield return Cargar("SC_Tutorial", 2f);
            yield return SaltarIntro();
            yield return Foto("tutorial_hud");
        }

        static IEnumerator Dominio()
        {
            yield return Cargar("SC_Dominio", 1f);
            yield return SaltarIntro();
            var hud = SP.Dominio.DominioHud.Activo;
            yield return Foto("dominio_briefing");
            yield return Segundos(9f);
            yield return Foto("dominio_hud");
            if (hud == null) yield break;
            hud.AbrirTienda(true);
            yield return Foto("dominio_tienda");
            var economia = SP.Dominio.DominioDirector.Activo.Economia;
            var dar = economia.GetType().GetMethods(Priv).FirstOrDefault(x => x.Name == "Reembolsar");
            for (int i = 0; i < 4 && dar != null; i++) dar.Invoke(economia, new object[] { SP.Combat.TeamId.Player, SP.Dominio.TipoDeCompra.Blindado });
            hud.Comprar(SP.Dominio.TipoDeCompra.Torreta);
            hud.Refrescar();
            yield return Foto("dominio_tienda_con_creditos");
            hud.AbrirTienda(false);
            Llamar(hud, "AlTerminar", SP.Combat.TeamId.Player, SP.Dominio.MotivoDeFin.Meta);
            yield return Segundos(1f);
            yield return Foto("dominio_resultado");
        }
    }
}
