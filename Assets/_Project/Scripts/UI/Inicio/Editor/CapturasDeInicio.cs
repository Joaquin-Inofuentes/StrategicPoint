using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using SP.Presentation;
using SP.UI.Inicio;
using SP.UI.Modos;

namespace SP.EditorTools
{
    // Fotos de la pantalla inicial, la pregunta del tutorial, los modos y las pantallas de carga, cada una en varias pantallas.
    //   XVFB=1 Tools/Linux/unity_cola.sh cap -executeMethod SP.EditorTools.CapturasDeInicio.Correr -salida <carpeta> -quit
    // Sin Play: arma cada pantalla como la arma el juego y la dibuja con la camara de la escena en una textura del tamaño pedido
    // (el lienzo se escala igual que en el juego: referencia 960x540, modo Expand).
    public static class CapturasDeInicio
    {
        // [fase 3, sub40] Los cinco tamaños del pedido primero; los de la fase 2 se conservan.
        static readonly (int w, int h)[] Pantallas = { (1280, 720), (960, 540), (1920, 1080), (844, 390), (390, 844), (360, 640), (640, 360), (768, 1024), (2560, 1440) };

        static string Arg(string nombre)
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, nombre);
            return i >= 0 && i + 1 < a.Length ? a[i + 1] : null;
        }

        public static void Correr()
        {
            string salida = Arg("-salida") ?? "Logs/inicio";
            Directory.CreateDirectory(salida);
            try
            {
                foreach (var (w, h) in Pantallas)
                {
                    string r = $"{w}x{h}";
                    // [fase 3, sub40] Pantalla inicial de tres botones, creditos, pregunta (SÍ / NO / ATRÁS), modos, animacion de logro y los
                    // mapas de varios modos (con ajustes, con paginas, con record y bloqueados). "-sincarga" saltea las pantallas de carga.
                    PreguntaDeTutorial.Olvidar();
                    Menu(out var menu, out var lienzo, out var modos, out var inicio);
                    Foto(lienzo, w, h, () => inicio.Disponer(Tam(lienzo)), $"{salida}/inicio_{r}.png");
                    inicio.Creditos.onClick.Invoke();
                    var creditos = SP.UI.PanelDeCreditos.Abierto;
                    Foto(lienzo, w, h, () => creditos.Disponer(Tam(lienzo)), $"{salida}/creditos_{r}.png");
                    creditos.Cerrar();
                    menu.OnPlayClicked();
                    var p = menu.Pregunta;
                    Foto(lienzo, w, h, () => p.Disponer(Tam(lienzo)), $"{salida}/pregunta_{r}.png");
                    p.No.onClick.Invoke();
                    var panel = PantallaDeModos.Abrir(menu, lienzo, modos);
                    Foto(lienzo, w, h, () => panel.Disponer(Tam(lienzo)), $"{salida}/modos_{r}.png");
                    var logro = AnimacionDeLogro.Crear(lienzo, CatalogoDeModos.PorId("zombis"));
                    Foto(lienzo, w, h, () => { logro.Disponer(Tam(lienzo)); logro.Pintar(0.6f); }, $"{salida}/logro_{r}.png");
                    UnityEngine.Object.DestroyImmediate(logro.gameObject);
                    var marca = SP.Core.Records.Mejor("campana", "nivel1");
                    SP.Core.Records.Borrar("campana", "nivel1"); SP.Core.Records.Anotar("campana", "nivel1", 1250, 222f);   // para que se vea un record en la foto
                    foreach (var id in new[] { "campana", "zombis", "puestos", "libreta", "olas" })
                    {
                        var mapas = PantallaDeMapas.Abrir(lienzo, CatalogoDeModos.PorId(id));
                        Foto(lienzo, w, h, () => mapas.Disponer(Tam(lienzo)), $"{salida}/mapas_{id}_{r}.png");
                        if (mapas.Paginas > 1) Foto(lienzo, w, h, () => { mapas.Disponer(Tam(lienzo)); mapas.IrAPagina(mapas.Paginas - 1, false); }, $"{salida}/mapas_{id}_ultima_{r}.png");
                        UnityEngine.Object.DestroyImmediate(mapas.gameObject);
                    }
                    SP.Core.Records.Borrar("campana", "nivel1");
                    if (marca.Hay) SP.Core.Records.Anotar("campana", "nivel1", marca.Puntaje, marca.Segundos);
                    PreguntaDeTutorial.Olvidar();
                    if (Environment.GetCommandLineArgs().Contains("-sincarga")) continue;

                    foreach (var (nombre, escena, tactil) in new[] {
                        ("campana", "SC_Gameplay", false), ("zombis", SP.Zombis.ModoZombi.Escena(1), false), ("bandera", SP.Estandarte.AjustesDeBandera.EscenaDeRio, false),
                        ("puestos", "SC_Dominio", false), ("moba", SP.Moba.JuegoMoba.Escena, false), ("rts", SP.Rts.RtsDirector.Escena, false),
                        ("vehiculos", SP.Secuencias.Catalogo.Escenas[0], false), ("catastrofes", SP.Ambiente.NivelAmbiente.EscenaDeTemporal, false),
                        ("bestiario", SP.Bestiario.DesfileDeBestiario.Escena, false), ("galerias", SP.Galerias.VisorDeGaleria.Escena, false),
                        ("zombis_tactil", SP.Zombis.ModoZombi.Escena(1), true), ("moba_tactil", SP.Moba.JuegoMoba.Escena, true) })
                    {
                        // Todas las fichas en 1920x1080 y en el celular parado; en el resto, tres de muestra.
                        bool completa = (w == 1920 && h == 1080) || (w == 360 && h == 640);
                        if (!completa && nombre != "campana" && nombre != "zombis" && nombre != "moba") continue;
                        EditorSceneManager.OpenScene("Assets/_Project/Scenes/SC_Loading.unity", OpenSceneMode.Single);
                        var c = UnityEngine.Object.FindFirstObjectByType<LoadingScreenController>();
                        FichasDeCarga.ForzarTactil = tactil;
                        var lienzoCarga = c.info.parent;
                        // Como en Start: barra a medio llenar para que la foto se parezca a la carga real.
                        if (c.barra != null) { if (c.barra.sprite == null) c.barra.sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f)); c.barra.fillAmount = 0.6f; }
                        if (c.textoPorcentaje != null) c.textoPorcentaje.text = "60%";
                        typeof(LoadingScreenController).GetMethod("Vestir", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(c, new object[] { escena });
                        Foto(lienzoCarga, w, h, () => c.PrepararParaPrueba(escena, Tam(lienzoCarga)), $"{salida}/carga_{nombre}_{r}.png");
                        FichasDeCarga.ForzarTactil = null;
                    }
                }
                if (!Environment.GetCommandLineArgs().Contains("-sincarga")) Lamina(salida);
                Debug.Log("[CapturasDeInicio] listo en " + salida);
            }
            catch (Exception e) { Debug.LogError("[CapturasDeInicio] " + e); EditorApplication.Exit(1); }
            finally { FichasDeCarga.ForzarTactil = null; EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); }
        }

        static Vector2 Tam(Transform lienzo) => ((RectTransform)lienzo).rect.size;

        static void Menu(out MainMenuController menu, out Transform lienzo, out Button modos, out PantallaInicial inicio)
        {
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/SC_MainMenu.unity", OpenSceneMode.Single);
            menu = UnityEngine.Object.FindFirstObjectByType<MainMenuController>();
            // Awake entero (botones de cada modulo, CONFIGURACIONES, columna, pantalla inicial): fuera de Play no corre solo.
            typeof(MainMenuController).GetMethod("Awake", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(menu, null);
            lienzo = menu.transform.parent;
            SP.Secuencias.MenuDeSecuencias.Agregar(lienzo, menu.BotonZombi, menu.BotonJugar);
            SP.Historia.DiarioDeHistoria.PonerBoton(lienzo);
            lienzo.GetComponent<RecogedorDeBotones>().Recoger();
            modos = menu.BotonModos; inicio = menu.Inicio;
        }

        // Dibuja el lienzo con su camara en una textura de w x h y la guarda.
        static void Foto(Transform lienzo, int w, int h, Action disponer, string ruta)
        {
            var canvas = lienzo.GetComponent<Canvas>();
            var cam = canvas.worldCamera != null ? canvas.worldCamera : UnityEngine.Object.FindFirstObjectByType<Camera>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = cam; canvas.planeDistance = 1f;
            SP.UI.UiKit.EscaladoSeguro(lienzo.GetComponent<CanvasScaler>());
            var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
            cam.targetTexture = rt;
            for (int i = 0; i < 3; i++) { Canvas.ForceUpdateCanvases(); disponer?.Invoke(); Canvas.ForceUpdateCanvases(); cam.Render(); }
            var previo = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0); tex.Apply();
            RenderTexture.active = previo;
            File.WriteAllBytes(ruta, tex.EncodeToPNG());
            var tam = Tam(lienzo);
            Debug.Log($"[CapturasDeInicio] {ruta}  lienzo {tam.x:0}x{tam.y:0}");
            cam.targetTexture = null;
            UnityEngine.Object.DestroyImmediate(tex); rt.Release(); UnityEngine.Object.DestroyImmediate(rt);
        }

        // Una hoja con todas las laminas (miniaturas y viñetas, teclado y tactil) para revisarlas de un vistazo.
        static void Lamina(string salida)
        {
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/SC_Loading.unity", OpenSceneMode.Single);
            var c = UnityEngine.Object.FindFirstObjectByType<LoadingScreenController>();
            var lienzo = c.info.parent;
            foreach (Transform h in lienzo) if (h.name != "Fondo") h.gameObject.SetActive(false);
            var claves = Laminas.Claves.ToList();
            var todas = claves.Select(k => (k, false)).Concat(claves.Where(k => !k.StartsWith("mini_")).Select(k => (k, true))).ToList();
            const int Columnas = 10;
            int filas = (todas.Count + Columnas - 1) / Columnas;
            for (int i = 0; i < todas.Count; i++)
            {
                var d = Dibujo.Crear(lienzo, "L_" + todas[i].Item1, todas[i].Item1, todas[i].Item2);
                var rt = d.rectTransform;
                rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
                rt.sizeDelta = new Vector2(90f, 54f);
                rt.anchoredPosition = new Vector2((i % Columnas - (Columnas - 1) * 0.5f) * 94f, ((filas - 1) * 0.5f - i / Columnas) * 58f);
                d.Recolocar();
            }
            Foto(lienzo, 2560, 1440, null, salida + "/laminas.png");
        }
    }

    // Lanza por linea de comandos checks de ChecksBugs065 (cada uno en un Play fresco) y sale con 0 si todos dan OK.
    //   XVFB=1 Tools/Linux/unity_cola.sh b130 -executeMethod SP.EditorTools.ChecksDeBugsPorCli.Correr -bugs Bug130      (SIN -quit: sale solo)
    public static class ChecksDeBugsPorCli
    {
        const string Clave = "sp_bugs_cli";

        public static void Correr()
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, "-bugs");
            SessionState.SetBool(Clave, true);
            SessionState.SetString(Clave + "_hasta", DateTime.UtcNow.AddMinutes(12).Ticks.ToString());
            ChecksBugs065.CorrerLista(i >= 0 && i + 1 < a.Length ? a[i + 1] : "Bug130");
            Enganchar();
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
            bool vencido = DateTime.UtcNow.Ticks > long.Parse(SessionState.GetString(Clave + "_hasta", "0"));
            if (ChecksBugs065.Estado != "listo" && !vencido) return;
            SessionState.SetBool(Clave, false);
            EditorApplication.update -= Paso;
            string informe = ChecksBugs065.Informe;
            Debug.Log("[ChecksDeBugsPorCli] " + (vencido ? "SE ACABO EL TIEMPO\n" : "") + informe);
            File.WriteAllText("Temp/bugs_cli.txt", (vencido ? "SE ACABO EL TIEMPO\n" : "") + informe);
            EditorApplication.Exit(!vencido && informe.Contains("OK") && !informe.Contains("FALLO") ? 0 : 1);
        }
    }
}
