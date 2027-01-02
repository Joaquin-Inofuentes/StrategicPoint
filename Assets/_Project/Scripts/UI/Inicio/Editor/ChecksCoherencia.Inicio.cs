using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using SP.Core;
using SP.Presentation;
using SP.UI.Inicio;
using SP.UI.Modos;

namespace SP.EditorTools
{
    // sub39: miniaturas de modos y fichas de la pantalla de carga. sub40 (fase 3): la pantalla inicial se rehizo por pedido del usuario
    // ("Está mal. Debe ser así"): tres botones, pregunta del tutorial recordada, modos con animacion de logro, mapas con record y
    // entrada directa, ESC un paso atras, todo en cinco tamaños. Las TOT-INICIO-* que median la pantalla vieja se reescribieron:
    // en cada una dice que media antes, que mide ahora y por que no es mas debil.
    public static partial class ChecksCoherencia
    {
        const string EscenaDeCargaInicio = "Assets/_Project/Scenes/SC_Loading.unity";

        // Las cuatro pantallas de la fase 2 (siguen midiendo la pantalla de carga) y el lienzo que les toca (referencia 960x540, Expand).
        static readonly (int w, int h)[] PantallasDeInicio = { (360, 640), (640, 360), (768, 1024), (1920, 1080) };
        // Fase 3: los cinco tamaños del pedido. Los menus se miden en estos Y en los cuatro de antes (no se saco ninguno).
        static readonly (int w, int h)[] PantallasDeFase3 = { (1280, 720), (960, 540), (1920, 1080), (844, 390), (390, 844) };
        static IEnumerable<(int w, int h)> PantallasDeMenu => PantallasDeFase3.Concat(PantallasDeInicio).Distinct();
        const float PixelesMinimosDeBoton = 40f;
        static Vector2 LienzoDe(int w, int h) { float s = Mathf.Min(w / 960f, h / 540f); return new Vector2(w / s, h / s); }

        static int TriangulosDe(string clave, bool tactil, out int hash)
        {
            var vh = new VertexHelper();
            Laminas.Pintar(clave, new Lapiz(vh, new Rect(0f, 0f, 200f, 120f), tactil));
            var malla = new Mesh();
            vh.FillMesh(malla);
            hash = 17;
            foreach (var v in malla.vertices) hash = unchecked(hash * 31 + Mathf.RoundToInt(v.x * 10f) * 7 + Mathf.RoundToInt(v.y * 10f));
            int n = malla.triangles.Length / 3;
            Object.DestroyImmediate(malla); vh.Dispose();
            return n;
        }


        // ---------------------------------------------------------------- ayudantes de la fase 3
        // El menu armado por su PROPIO Awake (lo que pasa en Play), no por una copia de la prueba.
        static (MainMenuController menu, Transform lienzo) MenuReal()
        {
            EditorSceneManager.OpenScene(MenuDeModos, OpenSceneMode.Single);
            var menu = Object.FindFirstObjectByType<MainMenuController>();
            typeof(MainMenuController).GetMethod("Awake", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(menu, null);
            return (menu, menu.transform.parent);
        }

        static List<Button> BotonesALaVista(Transform zona, Transform lienzo)
            => zona.GetComponentsInChildren<Button>(false).Where(b => b.gameObject.activeInHierarchy && b.IsInteractable() && !Oculto(b.transform, lienzo)).ToList();

        static string TextoDe(Button b) => b == null ? "" : string.Join(" ", b.GetComponentsInChildren<Text>(true).Select(t => t.text));

        // ESC / B del mando en esa pantalla: se pide "atras" y corre su Update, como en un cuadro del juego.
        static void Esc(MonoBehaviour pantalla)
        {
            Atras.Reiniciar();
            Atras.Simulado = true;
            pantalla.GetType().GetMethod("Update", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(pantalla, null);
            Atras.Reiniciar();
        }

        static void Cuadro(MonoBehaviour pantalla)
        {
            Atras.Reiniciar();
            pantalla.GetType().GetMethod("Update", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(pantalla, null);
        }

        static PantallaDeModos ModosAbiertos(Transform lienzo)
        {
            var t = lienzo.Find(PantallaDeModos.NombreDelPanel);
            return t != null && t.gameObject.activeSelf ? t.GetComponent<PantallaDeModos>() : null;
        }

        static PantallaDeMapas MapasAbiertos(Transform lienzo)
        {
            var t = lienzo.Find(PantallaDeMapas.NombreDelPanel);
            return t != null && t.gameObject.activeSelf ? t.GetComponent<PantallaDeMapas>() : null;
        }

        // Guarda y repone lo que la prueba toca del jugador: la respuesta recordada, las marcas de "modo abierto" y lo que escuche el bus.
        sealed class EstadoDeMenu : System.IDisposable
        {
            readonly string respuesta = PlayerPrefs.GetString(PreguntaDeTutorial.Clave, null);
            readonly bool tenia = PlayerPrefs.HasKey(PreguntaDeTutorial.Clave);
            readonly Dictionary<string, int> abiertos = CatalogoDeModos.Todos.ToDictionary(m => m.Id, m => PlayerPrefs.GetInt(CatalogoDeModos.PrefAbierto + m.Id, 0));
            readonly System.Func<string, bool> interceptor = SceneLoader.Interceptor;
            readonly bool simple = SP.Tutorial.TutorialManager.ModoSimple;
            readonly string modo = PartidaActual.Modo, mapa = PartidaActual.Mapa;
            // Las partidas guardadas REALES no entran en la prueba: da lo mismo en un contenedor limpio que en uno con partidas jugadas.
            readonly string rutaZombi = SP.Zombis.GuardadoZombi.RutaDePrueba;
            readonly bool modoPrueba = PartidaGuardada.ModoPrueba;
            public readonly List<string> Eventos = new List<string>();
            public string Pedido;
            readonly SP.Metricas.MetricasBus.Oyente oyente;

            public EstadoDeMenu()
            {
                SceneLoader.Interceptor = e => { Pedido = e; return true; };   // se anota la escena pedida y no se carga
                oyente = (evento, datos) => Eventos.Add(evento + "(" + string.Join(",", datos.Select(d => d.clave + "=" + d.valor)) + ")");
                SP.Metricas.MetricasBus.Publicado += oyente;
                PreguntaDeTutorial.Olvidar();
                SP.Zombis.GuardadoZombi.RutaDePrueba = "Temp/partida_zombi_menu_sub40.json";
                if (System.IO.File.Exists(SP.Zombis.GuardadoZombi.Ruta)) System.IO.File.Delete(SP.Zombis.GuardadoZombi.Ruta);
                PartidaGuardada.ModoPrueba = true;
            }

            public void Dispose()
            {
                SP.Metricas.MetricasBus.Publicado -= oyente;
                if (System.IO.File.Exists(SP.Zombis.GuardadoZombi.Ruta)) System.IO.File.Delete(SP.Zombis.GuardadoZombi.Ruta);
                SP.Zombis.GuardadoZombi.RutaDePrueba = rutaZombi;
                PartidaGuardada.ModoPrueba = modoPrueba;
                SceneLoader.Interceptor = interceptor;
                SP.Tutorial.TutorialManager.ModoSimple = simple;
                if (tenia) PlayerPrefs.SetString(PreguntaDeTutorial.Clave, respuesta); else PlayerPrefs.DeleteKey(PreguntaDeTutorial.Clave);
                foreach (var a in abiertos) if (a.Value == 0) PlayerPrefs.DeleteKey(CatalogoDeModos.PrefAbierto + a.Key); else PlayerPrefs.SetInt(CatalogoDeModos.PrefAbierto + a.Key, a.Value);
                PlayerPrefs.Save();
                SP.Horda.HordaActiva.Elegir(null); SP.Campana.MisionActiva.Soltar();
                if (string.IsNullOrEmpty(modo)) PartidaActual.Olvidar(); else PartidaActual.Elegir(modo, mapa);
                Atras.Reiniciar();
            }
        }

        // ---------------------------------------------------------------- pruebas
        // NUEVA (fase 3). La pantalla inicial tiene EXACTAMENTE tres botones a la vista: JUGAR, CONFIGURACIONES y CRÉDITOS; ni SALIR,
        // ni CONTINUAR, ni TUTORIAL suelto, ni tarjetas de modos; y abajo, chico, el aviso de estadisticas anonimas.
        [Coherencia("TOT-INICIO-TRES-BOTONES")]
        static List<string> InicioTresBotones()
        {
            var f = new List<string>();
            var (menu, lienzo) = MenuReal();
            var vistos = BotonesALaVista(lienzo, lienzo);
            var esperados = new[] { ("PlayButton", "JUGAR"), ("SettingsButton", "CONFIGURACIONES"), ("CreditosButton", "CRÉDITOS") };
            if (vistos.Count != 3) f.Add($"hay {vistos.Count} botones a la vista y van 3: " + string.Join(", ", vistos.Select(b => b.name)));
            foreach (var (nombre, rotulo) in esperados)
            {
                var b = vistos.FirstOrDefault(x => x.name == nombre);
                if (b == null) { f.Add("falta a la vista " + nombre); continue; }
                if (TextoDe(b).Trim() != rotulo) f.Add($"{nombre} dice '{TextoDe(b)}' y va '{rotulo}'");
                if (!PiezasDeMenu.Reacciona(b)) f.Add(nombre + " no reacciona al cursor (brillo, marco, escala y sonido)");
                if (b.navigation.mode != Navigation.Mode.Explicit) f.Add(nombre + ": las flechas pueden caer en botones de atras");
            }
            var inicio = menu.Inicio;
            if (inicio == null) { f.Add("el menu no instalo la pantalla inicial"); return f; }
            if (inicio.Jugar.navigation.selectOnDown != inicio.Ajustes || inicio.Ajustes.navigation.selectOnDown != inicio.Creditos
                || inicio.Creditos.navigation.selectOnUp != inicio.Ajustes || inicio.Ajustes.navigation.selectOnUp != inicio.Jugar) f.Add("con flechas o mando no se recorren los tres botones");
            // Nada de lo viejo a la vista (los textos se miran en TODO lo que se dibuja, no solo en botones).
            var textos = lienzo.GetComponentsInChildren<Text>(false).Where(t => t.enabled && !Oculto(t.transform, lienzo)).Select(t => t.text.ToUpperInvariant()).ToList();
            foreach (var prohibido in new[] { "SALIR", "CONTINUAR", "TUTORIAL", "MODOS" })
                if (textos.Any(t => t.Contains(prohibido))) f.Add("la pantalla inicial todavia muestra '" + prohibido + "': " + textos.First(t => t.Contains(prohibido)));
            if (lienzo.GetComponentsInChildren<TarjetaDeModo>(false).Any(t => !Oculto(t.transform, lienzo))) f.Add("la pantalla inicial todavia muestra tarjetas de modos");
            if (lienzo.Find("ContinueButton") != null || lienzo.Find("TutorialCompletoButton") != null) f.Add("se siguen creando CONTINUAR o TUTORIAL COMPLETO en la pantalla inicial");
            // El aviso.
            if (inicio.Aviso == null || !inicio.Aviso.gameObject.activeInHierarchy || inicio.Aviso.text != ConsentimientoDeMetricas.Aviso) f.Add("falta el aviso de estadisticas anonimas (ConsentimientoDeMetricas.Aviso)");
            else if (inicio.Aviso.fontSize > 16) f.Add("el aviso no es chico: cuerpo " + inicio.Aviso.fontSize);
            // CONFIGURACIONES abre el panel de siempre (el de la pausa). Fuera de Play el controlador de la pausa todavia no ubico sus
            // paneles (lo hace su OnEnable): se lo despierta como en el juego.
            var pausa = lienzo.GetComponentInChildren<PauseController>(true);
            if (pausa == null) { f.Add("el menu no tiene el controlador de la pausa: CONFIGURACIONES no abre nada"); return f; }
            try { typeof(PauseController).GetMethod("OnEnable", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(pausa, null); }
            catch (System.Exception ex) { f.Add("la pausa del menu no despierta: " + (ex.InnerException ?? ex).Message); }
            var ajustes = pausa.transform.Find("SettingsPanel");
            if (ajustes == null) { f.Add("la pausa del menu no tiene el panel de ajustes"); return f; }
            if (ajustes.gameObject.activeSelf) f.Add("el panel de ajustes esta abierto antes de tocar CONFIGURACIONES");
            inicio.Ajustes.onClick.Invoke();
            if (!ajustes.gameObject.activeInHierarchy) f.Add("CONFIGURACIONES no abre el panel de ajustes");
            return f;
        }

        // QUE MEDIA (sub39): JUGAR abria la pregunta SIEMPRE, con SÍ y NO; cerrarla no recordaba nada y se volvia a preguntar.
        // QUE MIDE AHORA (pedido de la fase 3): SÍ / NO / ATRÁS, se pregunta UNA sola vez y las tres respuestas quedan recordadas; despues
        // JUGAR va directo a los modos. No es mas debil: conserva texto, botones, navegacion y destino de SÍ y de NO, y agrega ATRÁS, la
        // memoria de cada respuesta, que el tutorial entra como partida elegida (PartidaActual) y los eventos del bus.
        [Coherencia("TOT-INICIO-PREGUNTA")]
        static List<string> InicioPregunta()
        {
            var f = new List<string>();
            using (var e = new EstadoDeMenu())
            {
                // SÍ: carga el tutorial (el simple) y queda recordado.
                var (menu, lienzo) = MenuReal();
                menu.OnPlayClicked();
                var p = menu.Pregunta;
                if (p == null) { f.Add("JUGAR no abre la pregunta del tutorial"); return f; }
                var textos = p.GetComponentsInChildren<Text>(true).Select(t => t.text).ToList();
                if (!textos.Contains("¿QUERÉS JUGAR EL TUTORIAL?")) f.Add("la pregunta no dice '¿QUERÉS JUGAR EL TUTORIAL?': " + string.Join(" | ", textos));
                if (p.Si == null || p.No == null || p.Atras == null) { f.Add("faltan los botones SÍ / NO / ATRÁS"); return f; }
                if (p.Si.GetComponentsInChildren<Text>(true).All(t => t.text != "SÍ")) f.Add("el boton SÍ no dice SÍ");
                if (p.No.GetComponentsInChildren<Text>(true).All(t => t.text != "NO")) f.Add("el boton NO no dice NO");
                if (p.Atras.GetComponentsInChildren<Text>(true).All(t => t.text != "ATRÁS")) f.Add("el boton ATRÁS no dice ATRÁS");
                if (BotonesALaVista(p.transform, lienzo).Count != 3) f.Add("la pregunta no tiene exactamente tres botones");
                if (p.Si.navigation.selectOnRight != p.No || p.No.navigation.selectOnLeft != p.Si) f.Add("con flechas o mando no se pasa de SÍ a NO y de vuelta");
                if (p.Si.navigation.selectOnDown != p.Atras || p.Atras.navigation.selectOnUp != p.Si) f.Add("con flechas o mando no se llega a ATRÁS");
                foreach (var b in new[] { p.Si, p.No, p.Atras }) if (!PiezasDeMenu.Reacciona(b)) f.Add(b.name + " de la pregunta no reacciona al cursor");
                if (ModosAbiertos(lienzo) != null) f.Add("los modos se abrieron antes de contestar");
                if (e.Pedido != null) f.Add("se pidio cargar " + e.Pedido + " antes de contestar");
                if (PreguntaDeTutorial.Respondida) f.Add("figura respondida antes de contestar");
                SP.Tutorial.TutorialManager.ModoSimple = false;
                p.Si.onClick.Invoke();
                if (e.Pedido != "SC_Tutorial") f.Add("SÍ no carga el tutorial (pidio: " + (e.Pedido ?? "nada") + ")");
                if (!SP.Tutorial.TutorialManager.ModoSimple) f.Add("SÍ no elige el tutorial simple");
                if (lienzo.Find(PreguntaDeTutorial.Nombre) != null) f.Add("la pregunta sigue en pantalla despues de SÍ");
                if (PreguntaDeTutorial.Respuesta != PreguntaDeTutorial.RespuestaSi) f.Add("SÍ no queda recordado: '" + PreguntaDeTutorial.Respuesta + "'");
                if (PartidaActual.Modo != CatalogoDeModos.IdTutorial || PartidaActual.Mapa != CatalogoDeModos.MapaTutorialSimple) f.Add($"SÍ no deja elegida la partida tutorial/simple: {PartidaActual.Modo}/{PartidaActual.Mapa}");
                if (!e.Eventos.Contains("tutorial_respuesta(respuesta=si)")) f.Add("SÍ no publica tutorial_respuesta=si: " + string.Join(" ", e.Eventos));
                // Recordado: la proxima vez JUGAR va directo a los modos, sin preguntar.
                e.Pedido = null;
                (menu, lienzo) = MenuReal();
                menu.OnPlayClicked();
                if (menu.Pregunta != null || lienzo.Find(PreguntaDeTutorial.Nombre) != null) f.Add("despues de SÍ, JUGAR vuelve a preguntar");
                if (ModosAbiertos(lienzo) == null) f.Add("despues de SÍ, JUGAR no va directo a los modos");
                if (e.Pedido != null) f.Add("despues de SÍ, JUGAR cargo " + e.Pedido);

                // NO: abre los modos, cada uno con su miniatura, no carga nada y queda recordado.
                PreguntaDeTutorial.Olvidar(); e.Pedido = null; e.Eventos.Clear();
                (menu, lienzo) = MenuReal();
                menu.OnPlayClicked();
                p = menu.Pregunta;
                if (p == null) { f.Add("JUGAR no abre la pregunta (caso NO)"); return f; }
                p.No.onClick.Invoke();
                if (e.Pedido != null) f.Add("NO cargo una escena: " + e.Pedido);
                var panel = ModosAbiertos(lienzo);
                if (panel == null) f.Add("NO no abre la pantalla de modos");
                else
                {
                    if (panel.Fichas.Count != CatalogoDeModos.Todos.Length) f.Add($"NO: {panel.Fichas.Count} modos de {CatalogoDeModos.Todos.Length}");
                    if (panel.Fichas.Any(t => t.Miniatura == null || !Laminas.Existe(t.Miniatura.Clave))) f.Add("NO: hay modos sin miniatura");
                    if (panel.Fichas.All(t => t.Modo.Id != CatalogoDeModos.IdTutorial)) f.Add("el tutorial no figura como un modo mas");
                }
                if (lienzo.Find(PreguntaDeTutorial.Nombre) != null) f.Add("la pregunta sigue en pantalla despues de NO");
                if (PreguntaDeTutorial.Respuesta != PreguntaDeTutorial.RespuestaNo) f.Add("NO no queda recordado: '" + PreguntaDeTutorial.Respuesta + "'");
                if (!e.Eventos.Contains("tutorial_respuesta(respuesta=no)")) f.Add("NO no publica tutorial_respuesta=no");
                (menu, lienzo) = MenuReal();
                menu.OnPlayClicked();
                if (menu.Pregunta != null) f.Add("despues de NO, JUGAR vuelve a preguntar");
                if (ModosAbiertos(lienzo) == null) f.Add("despues de NO, JUGAR no va directo a los modos");

                // ATRÁS (boton, ESC o B del mando): ni tutorial ni modos; vuelve a la pantalla inicial y TAMBIEN queda recordado.
                foreach (bool conEsc in new[] { false, true })
                {
                    string como = conEsc ? "ESC" : "ATRÁS";
                    PreguntaDeTutorial.Olvidar(); e.Pedido = null; e.Eventos.Clear();
                    (menu, lienzo) = MenuReal();
                    menu.OnPlayClicked();
                    p = menu.Pregunta;
                    if (p == null) { f.Add("JUGAR no abre la pregunta (caso " + como + ")"); return f; }
                    if (conEsc) Esc(p); else p.Atras.onClick.Invoke();
                    if (e.Pedido != null) f.Add(como + " cargo " + e.Pedido);
                    if (ModosAbiertos(lienzo) != null) f.Add(como + " abrio los modos");
                    if (lienzo.Find(PreguntaDeTutorial.Nombre) != null) f.Add("la pregunta sigue en pantalla despues de " + como);
                    if (BotonesALaVista(lienzo, lienzo).Count != 3) f.Add(como + " no vuelve a la pantalla inicial de tres botones");
                    if (PreguntaDeTutorial.Respuesta != PreguntaDeTutorial.RespuestaAtras) f.Add(como + " no queda recordado: '" + PreguntaDeTutorial.Respuesta + "'");
                    if (!e.Eventos.Contains("tutorial_respuesta(respuesta=atras)")) f.Add(como + " no publica tutorial_respuesta=atras");
                    menu.OnPlayClicked();
                    if (menu.Pregunta != null) f.Add("despues de " + como + ", JUGAR vuelve a preguntar");
                    if (ModosAbiertos(lienzo) == null) f.Add("despues de " + como + ", JUGAR no va directo a los modos");
                }
            }
            return f;
        }

        // NUEVA (fase 3). ESC / B / boton atras vuelve UN paso en cada pantalla: mapas -> modos -> inicial; y las ventanas de consulta.
        [Coherencia("TOT-INICIO-ATRAS")]
        static List<string> InicioAtras()
        {
            var f = new List<string>();
            using (var e = new EstadoDeMenu())
            {
                PlayerPrefs.SetString(PreguntaDeTutorial.Clave, PreguntaDeTutorial.RespuestaNo);
                foreach (bool conEsc in new[] { true, false })
                {
                    string como = conEsc ? "ESC" : "VOLVER";
                    var (menu, lienzo) = MenuReal();
                    menu.OnPlayClicked();
                    var modos = ModosAbiertos(lienzo);
                    if (modos == null) { f.Add("JUGAR no abre los modos"); return f; }
                    modos.ElegirPorId("campana");
                    var mapas = MapasAbiertos(lienzo);
                    if (mapas == null || modos.Mapas != mapas) { f.Add("elegir CAMPAÑA no abre sus mapas"); return f; }
                    // Paso 1: mapas -> modos (y SOLO eso: los modos siguen abiertos).
                    if (conEsc) Esc(mapas); else mapas.Volver.onClick.Invoke();
                    Cuadro(modos);
                    if (MapasAbiertos(lienzo) != null) f.Add(como + " en mapas no cierra los mapas");
                    if (ModosAbiertos(lienzo) == null) f.Add(como + " en mapas volvio mas de un paso (cerro tambien los modos)");
                    else if (BotonesALaVista(modos.transform, lienzo).Count != CatalogoDeModos.Todos.Length + 1) f.Add(como + " en mapas: los modos no quedan a la vista y tocables");
                    if (e.Pedido != null) f.Add(como + " en mapas cargo " + e.Pedido);
                    // Paso 2: modos -> inicial.
                    if (conEsc) Esc(modos); else modos.Volver.onClick.Invoke();
                    if (ModosAbiertos(lienzo) != null) f.Add(como + " en modos no vuelve a la pantalla inicial");
                    var vistos = BotonesALaVista(lienzo, lienzo);
                    if (vistos.Count != 3) f.Add($"{como} en modos: la pantalla inicial queda con {vistos.Count} botones: " + string.Join(", ", vistos.Select(b => b.name)));
                    // En la pantalla inicial ESC no hace nada (no hay paso anterior, no hay SALIR).
                    if (menu.Pregunta != null || lienzo.Find(SP.UI.CreditosDeMenu.NombreDelPanel) != null) f.Add("quedo algo abierto sobre la pantalla inicial");
                }
                // Con ESC sobre los mapas, el mismo toque no lo atienden dos pantallas a la vez.
                {
                    var (menu, lienzo) = MenuReal();
                    menu.OnPlayClicked();
                    var modos = ModosAbiertos(lienzo);
                    modos.ElegirPorId("zombis");
                    var mapas = MapasAbiertos(lienzo);
                    Atras.Reiniciar(); Atras.Simulado = true;
                    var up = BindingFlags.Instance | BindingFlags.NonPublic;
                    typeof(PantallaDeMapas).GetMethod("Update", up).Invoke(mapas, null);
                    typeof(PantallaDeModos).GetMethod("Update", up).Invoke(modos, null);   // mismo cuadro: ve que los mapas se fueron
                    Atras.Simulado = true;                                                 // la tecla sigue "apretada este cuadro"
                    typeof(PantallaDeModos).GetMethod("Update", up).Invoke(modos, null);
                    if (ModosAbiertos(lienzo) == null) f.Add("un solo ESC cerro los mapas Y los modos");
                    Atras.Reiniciar();
                }
                // Ventanas de consulta: se abren y un paso atras vuelve a los modos.
                foreach (var modo in CatalogoDeModos.Todos.Where(m => m.EsDeConsulta))
                {
                    if (modo.Id == "galerias" && !SP.Galerias.ListaDeGalerias.Activas) continue;
                    var (menu, lienzo) = MenuReal();
                    menu.OnPlayClicked();
                    var modos = ModosAbiertos(lienzo);
                    modos.ElegirPorId(modo.Id);
                    if (modos.Encima == null) { f.Add(modo.Id + ": no abre su ventana"); continue; }
                    if (MapasAbiertos(lienzo) != null) f.Add(modo.Id + ": abrio mapas y es de consulta");
                    // Nada de texto de desarrollo a la vista del jugador (rutas de archivos, nombres de servicios, "simulada").
                    foreach (var t in modos.Encima.GetComponentsInChildren<Text>(true))
                        if (t.text.Contains("Docs/") || t.text.Contains(".md") || t.text.Contains("Photon") || t.text.ToLowerInvariant().Contains("simulad")) f.Add($"{modo.Id}: muestra texto de desarrollo: '{t.text}'");
                    if (modo.Id == "cooperativo")
                    {
                        if (!modos.Encima.GetComponentsInChildren<Text>(true).Any(t => t.text == PantallaDeModos.NotaDeCooperativo)) f.Add("cooperativo: falta la nota para el jugador");
                        foreach (var b in modos.Encima.GetComponentsInChildren<Button>(true)) if (!PiezasDeMenu.Reacciona(b)) f.Add("cooperativo: el boton " + b.name + " no reacciona como los de las pantallas nuevas");
                    }
                    if (modo.Id == "cooperativo" || modo.Id == "bestiario")
                    {
                        // Estas dos ventanas no atienden ESC por su cuenta: la pantalla de modos aprieta su VOLVER. Fuera de Play ese VOLVER
                        // no puede borrar la ventana (usa Destroy), asi que aca se comprueba que ESC lo aprieta; que la ventana se va y quedan
                        // los modos se mide jugando (RecorridoDeModos, caso cooperativo).
                        var volver = modos.VolverDeVentana();
                        if (volver == null) { f.Add(modo.Id + ": la ventana no tiene VOLVER para ESC"); continue; }
                        bool apretado = false;
                        volver.onClick.RemoveAllListeners();
                        volver.onClick.AddListener(() => apretado = true);
                        Esc(modos);
                        if (!apretado) f.Add(modo.Id + ": ESC no aprieta el VOLVER de la ventana");
                        if (ModosAbiertos(lienzo) == null) f.Add(modo.Id + ": ESC en la ventana cerro tambien los modos (dos pasos)");
                    }
                }
            }
            return f;
        }

        // NUEVA (fase 3). Todo modo de juego tiene niveles o mapas, y tocar cualquiera ENTRA DIRECTO: carga su escena en ese mismo
        // toque, deja dicha la partida (PartidaActual) y no abre ninguna pantalla en el medio.
        [Coherencia("TOT-INICIO-MAPAS")]
        static List<string> InicioMapas()
        {
            var f = new List<string>();
            var build = new HashSet<string>(UnityEditor.EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => System.IO.Path.GetFileNameWithoutExtension(s.path)));
            var consulta = new[] { "cooperativo", "historia", "bestiario", "galerias" };
            var idsDeModo = new HashSet<string>();
            foreach (var modo in CatalogoDeModos.Todos)
            {
                if (!idsDeModo.Add(modo.Id)) f.Add("id de modo repetido: " + modo.Id);
                if (modo.Id != CatalogoDeModos.Id(modo.Id)) f.Add("id de modo con mayusculas o espacios: '" + modo.Id + "'");
                if (modo.EsDeConsulta != consulta.Contains(modo.Id)) f.Add(modo.Id + (modo.EsDeConsulta ? ": es un modo de juego y no tiene mapas" : ": es de consulta y tiene mapas"));
                var ids = new HashSet<string>();
                foreach (var mapa in modo.Mapas)
                {
                    if (!ids.Add(mapa.Id)) f.Add($"{modo.Id}: id de mapa repetido: {mapa.Id}");
                    if (mapa.Id != CatalogoDeModos.Id(mapa.Id) || mapa.Record != CatalogoDeModos.Id(mapa.Record)) f.Add($"{modo.Id}: id de mapa con mayusculas o espacios: '{mapa.Id}'");
                    if (string.IsNullOrEmpty(mapa.Nombre)) f.Add($"{modo.Id}/{mapa.Id}: sin nombre");
                    if (!build.Contains(mapa.Escena)) f.Add($"{modo.Id}/{mapa.Id}: la escena {mapa.Escena} no esta en el build");
                    if (mapa.IdDeRecord != null && modo.MapaPorId(mapa.IdDeRecord) == null) f.Add($"{modo.Id}/{mapa.Id}: anota el record en {mapa.IdDeRecord}, que no existe");
                }
                foreach (var escena in modo.Escenas)
                    if (!modo.EsDeConsulta && modo.Mapas.All(m => m.Escena != escena)) f.Add($"{modo.Id}: la escena {escena} no se alcanza desde ningun mapa");
            }

            using (var e = new EstadoDeMenu())
            {
                PlayerPrefs.SetString(PreguntaDeTutorial.Clave, PreguntaDeTutorial.RespuestaNo);
                foreach (var modo in CatalogoDeModos.Todos.Where(m => !m.EsDeConsulta))
                {
                    var bloqueos = modo.Mapas.ToDictionary(m => m, m => m.Bloqueo);
                    try
                    {
                        // Un mapa bloqueado NO carga y dice por que.
                        var cerrado = modo.Mapas.FirstOrDefault(m => m.SeVe && !m.Abierto);
                        if (cerrado != null)
                        {
                            var (menu0, lienzo0) = MenuReal();
                            menu0.OnPlayClicked();
                            ModosAbiertos(lienzo0).ElegirPorId(modo.Id);
                            var mapas0 = MapasAbiertos(lienzo0);
                            e.Pedido = null;
                            mapas0.FichaDe(cerrado.Id).Boton.onClick.Invoke();
                            if (e.Pedido != null) f.Add($"{modo.Id}/{cerrado.Id}: esta bloqueado y cargo {e.Pedido}");
                            if (!mapas0.FichaDe(cerrado.Id).Record.text.StartsWith(PantallaDeMapas.TextoBloqueado)) f.Add($"{modo.Id}/{cerrado.Id}: bloqueado y no lo dice");
                        }
                        foreach (var mapa in modo.Mapas) mapa.Bloqueo = null;   // para probar la carga de todos, tambien los que el progreso todavia no abrio
                        foreach (var mapa in modo.Mapas.Where(m => m.SeVe))
                        {
                            var (menu, lienzo) = MenuReal();
                            menu.OnPlayClicked();
                            var modos = ModosAbiertos(lienzo);
                            modos.ElegirPorId(modo.Id);
                            var mapas = MapasAbiertos(lienzo);
                            if (mapas == null) { f.Add(modo.Id + ": elegirlo no abre sus mapas"); break; }
                            var ficha = mapas.FichaDe(mapa.Id);
                            if (ficha == null) { f.Add($"{modo.Id}/{mapa.Id}: no tiene ficha en la pantalla de mapas"); continue; }
                            int hijos = lienzo.childCount;
                            e.Pedido = null; e.Eventos.Clear(); PartidaActual.Olvidar();
                            // CONTINUAR de zombis (solo se ve si hay partida guardada) retoma el capitulo guardado: esa es su escena y su mapa.
                            string escenaEsperada = mapa.Escena, mapaEsperado = mapa.Record;
                            if (modo.Id == "zombis" && mapa.Id == "continuar")
                            {
                                int capitulo = SP.Zombis.GuardadoZombi.Leer().capitulo;
                                escenaEsperada = SP.Zombis.ModoZombi.Escena(capitulo); mapaEsperado = "sal_negra_" + capitulo;
                            }
                            ficha.Boton.onClick.Invoke();
                            if (e.Pedido != escenaEsperada) f.Add($"{modo.Id}/{mapa.Id}: tocarlo pidio '{e.Pedido ?? "nada"}' y va directo a {escenaEsperada}");
                            if (PartidaActual.Modo != modo.Id || PartidaActual.Mapa != mapaEsperado) f.Add($"{modo.Id}/{mapa.Id}: la partida quedo como {PartidaActual.Modo}/{PartidaActual.Mapa}");
                            if (lienzo.childCount != hijos) f.Add($"{modo.Id}/{mapa.Id}: se abrio otra pantalla antes de cargar");
                            if (!e.Eventos.Contains($"mapa_elegido(modo={modo.Id},mapa={mapaEsperado})")) f.Add($"{modo.Id}/{mapa.Id}: no publica mapa_elegido: " + string.Join(" ", e.Eventos));
                            // Un segundo toque no carga dos veces.
                            e.Pedido = null;
                            ficha.Boton.onClick.Invoke();
                            if (e.Pedido != null) f.Add($"{modo.Id}/{mapa.Id}: un doble toque carga dos veces");
                        }
                    }
                    finally { foreach (var b in bloqueos) b.Key.Bloqueo = b.Value; }
                }
                // Lo que cada mapa deja preparado antes de cargar (lo que antes ponia su ventana).
                var bandera = CatalogoDeModos.PorId("bandera");
                int mapaDeBandera = SP.Estandarte.AjustesDeBandera.Mapa;
                for (int i = 0; i < bandera.Mapas.Length; i++)
                {
                    CatalogoDeModos.Entrar(bandera, bandera.Mapas[i]);
                    if (SP.Estandarte.AjustesDeBandera.Mapa != i || e.Pedido != SP.Estandarte.AjustesDeBandera.Escenas[i]) f.Add("bandera: el mapa " + i + " no queda elegido al entrar");
                }
                SP.Estandarte.AjustesDeBandera.Mapa = mapaDeBandera;
                var rts = CatalogoDeModos.PorId("rts");
                int mapaDeRts = SP.Rts.RtsAjustes.Mapa;
                for (int i = 1; i < rts.Mapas.Length; i++) { CatalogoDeModos.Entrar(rts, rts.Mapas[i]); if (SP.Rts.RtsAjustes.Mapa != i - 1) f.Add("rts: el mapa " + i + " no queda elegido al entrar"); }
                SP.Rts.RtsAjustes.Mapa = mapaDeRts;
                // El MOBA entra directo a la partida (sin su pantalla "elegi tu heroe") solo cuando viene del menu.
                var moba = CatalogoDeModos.PorId("moba");
                SP.Moba.JuegoMoba.EntrarDirecto = false;
                CatalogoDeModos.Entrar(moba, moba.Mapas[0]);
                if (!SP.Moba.JuegoMoba.EntrarDirecto) f.Add("moba: el mapa no pide entrar directo a la partida");
                SP.Moba.JuegoMoba.EntrarDirecto = false;
                // pantalla_vista viaja solo con "pantalla" (el catalogo de metricas descarta cualquier otro parametro).
                foreach (var ev in e.Eventos.Where(x => x.StartsWith("pantalla_vista(")))
                    if (!ev.StartsWith("pantalla_vista(pantalla=") || ev.Contains(",")) f.Add("pantalla_vista con parametros de mas: " + ev);
                var tutorial = CatalogoDeModos.PorId(CatalogoDeModos.IdTutorial);
                CatalogoDeModos.Entrar(tutorial, tutorial.MapaPorId(CatalogoDeModos.MapaTutorialCompleto));
                if (SP.Tutorial.TutorialManager.ModoSimple) f.Add("tutorial completo: entra como simple");
                CatalogoDeModos.Entrar(tutorial, tutorial.MapaPorId(CatalogoDeModos.MapaTutorialSimple));
                if (!SP.Tutorial.TutorialManager.ModoSimple) f.Add("tutorial simple: entra como completo");
                var olas = CatalogoDeModos.PorId("olas");
                foreach (var m in olas.Mapas)
                {
                    CatalogoDeModos.Entrar(olas, m);
                    bool conEscuadra = m.Id.StartsWith("escuadra_");
                    if (conEscuadra != (SP.Horda.HordaActiva.Mapa == m.Escena)) f.Add($"olas/{m.Id}: la supervivencia con escuadra queda {(conEscuadra ? "sin elegir" : "elegida de mas")}");
                }
                var libreta = CatalogoDeModos.PorId("libreta");
                var primera = libreta.Mapas[0];
                CatalogoDeModos.Entrar(libreta, primera);
                if (SP.Campana.MisionActiva.Actual != SP.Campana.Libreta.Por(0) || SP.Horda.HordaActiva.Mapa != null) f.Add("libreta: la primera mision no queda en curso al entrar");
                var puestos = CatalogoDeModos.PorId("puestos");
                CatalogoDeModos.Entrar(puestos, puestos.Mapas[0]);
                if (SP.Campana.MisionActiva.Actual != null || SP.Horda.HordaActiva.Mapa != null) f.Add("puestos: entra arrastrando la mision de la libreta o las olas del modo anterior");
            }
            return f;
        }

        // NUEVA (fase 3). El record guardado (puntaje maximo y en cuanto tiempo) se ve en la ficha de su mapa; sin record, lo dice.
        [Coherencia("TOT-INICIO-RECORD")]
        static List<string> InicioRecord()
        {
            var f = new List<string>();
            const string Modo = "campana", MapaCon = "nivel1", MapaSin = "nivel2";
            var previas = new[] { Records.Mejor(Modo, MapaCon), Records.Mejor(Modo, MapaSin) };
            using (var e = new EstadoDeMenu())
            {
                try
                {
                    Records.Borrar(Modo, MapaCon); Records.Borrar(Modo, MapaSin);
                    Records.Anotar(Modo, MapaCon, 1250, 222f);
                    PlayerPrefs.SetString(PreguntaDeTutorial.Clave, PreguntaDeTutorial.RespuestaNo);
                    var (menu, lienzo) = MenuReal();
                    menu.OnPlayClicked();
                    ModosAbiertos(lienzo).ElegirPorId(Modo);
                    var mapas = MapasAbiertos(lienzo);
                    if (mapas == null) { f.Add("no se abrieron los mapas de la campaña"); return f; }
                    string con = mapas.FichaDe(MapaCon).Record.text, sin = mapas.FichaDe(MapaSin).Record.text;
                    if (con != Records.Texto(Records.Mejor(Modo, MapaCon))) f.Add("la ficha no muestra Records.Texto del record guardado: '" + con + "'");
                    if (!con.Contains("1250") || !con.Contains("3:42")) f.Add("el record guardado (1250 puntos en 3:42) no se ve: '" + con + "'");
                    if (sin != Records.Texto(default)) f.Add("un mapa sin record no lo dice: '" + sin + "'");
                    if (!mapas.FichaDe(MapaCon).Record.gameObject.activeInHierarchy || !mapas.FichaDe(MapaCon).Record.enabled) f.Add("el record esta apagado en la ficha");
                    // Al superarlo y volver a abrir, se ve el nuevo.
                    Records.Anotar(Modo, MapaCon, 2000, 65f);
                    mapas.Refrescar();
                    if (!mapas.FichaDe(MapaCon).Record.text.Contains("2000") || !mapas.FichaDe(MapaCon).Record.text.Contains("1:05")) f.Add("el record mejorado no se ve: '" + mapas.FichaDe(MapaCon).Record.text + "'");
                    // Todos los mapas visibles de todos los modos llevan su renglon de record.
                    foreach (var modo in CatalogoDeModos.Todos.Where(m => !m.EsDeConsulta))
                    {
                        (menu, lienzo) = MenuReal();
                        menu.OnPlayClicked();
                        ModosAbiertos(lienzo).ElegirPorId(modo.Id);
                        mapas = MapasAbiertos(lienzo);
                        foreach (var ficha in mapas.Fichas)
                        {
                            string esperado = ficha.Mapa.Abierto ? Records.Texto(Records.Mejor(modo.Id, ficha.Mapa.Record)) : PantallaDeMapas.TextoBloqueado + ficha.Mapa.MotivoDeBloqueo;
                            if (ficha.Record.text != esperado) f.Add($"{modo.Id}/{ficha.Mapa.Id}: dice '{ficha.Record.text}' y va '{esperado}'");
                        }
                    }
                }
                finally
                {
                    Records.Borrar(Modo, MapaCon); Records.Borrar(Modo, MapaSin);
                    if (previas[0].Hay) Records.Anotar(Modo, MapaCon, previas[0].Puntaje, previas[0].Segundos);
                    if (previas[1].Hay) Records.Anotar(Modo, MapaSin, previas[1].Puntaje, previas[1].Segundos);
                }
            }
            return f;
        }

        // NUEVA (fase 3). Elegir un modo muestra la animacion de logro (corta, con emblema, destello y rayos) y recien despues lo suyo;
        // y cada boton de modo reacciona al cursor, al dedo y al foco.
        [Coherencia("TOT-INICIO-LOGRO")]
        static List<string> InicioLogro()
        {
            var f = new List<string>();
            if (AnimacionDeLogro.Duracion < 0.5f || AnimacionDeLogro.Duracion > 1.2f) f.Add("la animacion de logro dura " + AnimacionDeLogro.Duracion + " s (va cerca de 0,8)");
            using (var e = new EstadoDeMenu())
            {
                PlayerPrefs.SetString(PreguntaDeTutorial.Clave, PreguntaDeTutorial.RespuestaNo);
                foreach (var modo in CatalogoDeModos.Todos)
                {
                    if (modo.Id == "galerias" && !SP.Galerias.ListaDeGalerias.Activas) continue;
                    var (menu, lienzo) = MenuReal();
                    menu.OnPlayClicked();
                    var modos = ModosAbiertos(lienzo);
                    var tarjeta = modos.Fichas.First(t => t.Modo == modo);
                    if (!PiezasDeMenu.Reacciona(tarjeta.Boton)) f.Add(modo.Id + ": su boton no reacciona al cursor (brillo, marco, escala y sonido)");
                    int antes = AnimacionDeLogro.Mostradas;
                    e.Eventos.Clear();
                    tarjeta.Boton.onClick.Invoke();
                    if (AnimacionDeLogro.Mostradas != antes + 1 || AnimacionDeLogro.UltimoModo != modo.Id) f.Add(modo.Id + ": elegirlo no muestra la animacion de logro");
                    if (!e.Eventos.Contains("modo_elegido(modo=" + modo.Id + ")")) f.Add(modo.Id + ": no publica modo_elegido");
                    if (modos.Encima == null) f.Add(modo.Id + ": despues de la animacion no aparece nada");
                    // La animacion armada: medalla con el emblema del modo, rayos, destello y su nombre.
                    var a = AnimacionDeLogro.Crear(lienzo, modo);
                    var emblema = a.GetComponentInChildren<Dibujo>(true);
                    if (emblema == null || emblema.Clave != Laminas.Miniatura(modo.Id)) f.Add(modo.Id + ": la animacion no lleva el emblema del modo");
                    if (a.GetComponentInChildren<Rayos>(true) == null) f.Add(modo.Id + ": la animacion no tiene rayos");
                    if (a.transform.Find("Destello") == null) f.Add(modo.Id + ": la animacion no tiene destello");
                    if (a.NombreDelModo == null || a.NombreDelModo.text != modo.Nombre) f.Add(modo.Id + ": la animacion no dice el nombre del modo");
                    // Se mueve: al empezar hay destello y la medalla es chica; al final el destello se fue y la medalla esta en su tamaño.
                    a.Pintar(0f);
                    float destello0 = a.transform.Find("Destello").GetComponent<Image>().color.a, escala0 = a.Medalla.localScale.x;
                    a.Pintar(0.7f);
                    float destello1 = a.transform.Find("Destello").GetComponent<Image>().color.a, escala1 = a.Medalla.localScale.x;
                    if (destello0 < 0.5f || destello1 > 0.01f) f.Add($"{modo.Id}: el destello no aparece y se va ({destello0:0.00} -> {destello1:0.00})");
                    if (escala0 > 0.5f || Mathf.Abs(escala1 - 1f) > 0.08f) f.Add($"{modo.Id}: la medalla no salta ({escala0:0.00} -> {escala1:0.00})");
                    Object.DestroyImmediate(a.gameObject);
                }
            }
            return f;
        }

        // NUEVA (fase 3). La marca NUEVO esta solo en los modos que el jugador todavia no abrio, y se va al abrirlo.
        [Coherencia("TOT-INICIO-NUEVO")]
        static List<string> InicioNuevo()
        {
            var f = new List<string>();
            using (var e = new EstadoDeMenu())
            {
                PlayerPrefs.SetString(PreguntaDeTutorial.Clave, PreguntaDeTutorial.RespuestaNo);
                var modos = CatalogoDeModos.Todos;
                // Se parte de: los pares ya abiertos, los impares sin abrir.
                for (int i = 0; i < modos.Length; i++)
                    if (i % 2 == 0) PlayerPrefs.SetInt(CatalogoDeModos.PrefAbierto + modos[i].Id, 1); else PlayerPrefs.DeleteKey(CatalogoDeModos.PrefAbierto + modos[i].Id);
                var (menu, lienzo) = MenuReal();
                menu.OnPlayClicked();
                var panel = ModosAbiertos(lienzo);
                int conMarca = 0;
                for (int i = 0; i < modos.Length; i++)
                {
                    bool hecho = CatalogoDeModos.Completado(modos[i].Id);
                    bool esperaNuevo = i % 2 == 1 && !hecho;
                    bool dice = panel.MarcaDe(i) == PantallaDeModos.TextoNuevo;
                    if (dice) conMarca++;
                    if (dice != esperaNuevo) f.Add($"{modos[i].Id}: {(dice ? "dice NUEVO y ya se abrio" : "no dice NUEVO y nunca se abrio")}");
                    if (dice && !panel.Fichas[i].Marca.gameObject.activeInHierarchy) f.Add(modos[i].Id + ": la marca NUEVO no se ve");
                    if (!dice && !hecho && modos[i].Id != "galerias" && panel.Fichas[i].Marca.gameObject.activeInHierarchy) f.Add(modos[i].Id + ": queda una marca a la vista sin motivo: '" + panel.MarcaDe(i) + "'");
                }
                if (conMarca == modos.Length) f.Add("todos los modos dicen NUEVO: la marca no informa nada");
                // Al abrir uno sin abrir, su marca se va (y queda guardado: al volver a entrar al menu sigue sin marca).
                int k = System.Array.FindIndex(modos, m => PlayerPrefs.GetInt(CatalogoDeModos.PrefAbierto + m.Id, 0) == 0 && !CatalogoDeModos.Completado(m.Id) && !m.EsDeConsulta);
                if (k < 0) f.Add("no quedo ningun modo sin abrir para probar");
                else
                {
                    panel.ElegirPorId(modos[k].Id);
                    if (panel.MarcaDe(k) == PantallaDeModos.TextoNuevo) f.Add(modos[k].Id + ": se abrio y sigue diciendo NUEVO");
                    (menu, lienzo) = MenuReal();
                    menu.OnPlayClicked();
                    panel = ModosAbiertos(lienzo);
                    if (panel.MarcaDe(k) == PantallaDeModos.TextoNuevo) f.Add(modos[k].Id + ": al volver al menu vuelve a decir NUEVO");
                }
            }
            return f;
        }

        // NUEVA (fase 3). Desde JUGAR se sigue llegando a todo lo que alcanzaba el menu de la fase 2.
        [Coherencia("TOT-INICIO-DESTINOS")]
        static List<string> InicioDestinos()
        {
            var f = new List<string>();
            // Escenas que abrian las 13 tarjetas de la fase 2 (lista escrita a mano: no se calcula del catalogo nuevo).
            var deAntes = new[]
            {
                "SC_Tutorial", "SC_Gameplay", "SC_Operacion", "SC_Nivel3", "SC_Nivel4", "SC_Nivel5",
                "SC_Zombi_N1", "SC_Zombi_N2", "SC_Zombi_N3", "SC_Zombi_N4", "SC_Zombi_N5", "SC_Zombi_N6", "SC_Zombi_N7",
                "SC_Dominio", "SC_DominioBruma", SP.Estandarte.AjustesDeBandera.EscenaDeRio, SP.Estandarte.AjustesDeBandera.EscenaDeCantera,
                SP.Moba.JuegoMoba.Escena, SP.Rts.RtsDirector.Escena, "Secuencia_Moto", "Secuencia_Lancha", "Secuencia_Artillero",
                SP.Ambiente.NivelAmbiente.EscenaDeVias, SP.Ambiente.NivelAmbiente.EscenaDeTemporal,
            }.Concat(SP.Zombis.Olas.MenuDeOlas.Arenas.Select(SP.Zombis.Olas.MenuDeOlas.Escena)).Concat(SP.Campana.Libreta.Mapas).Concat(SP.Horda.HordaActiva.Mapas);
            var alcanzadas = new HashSet<string>(CatalogoDeModos.Todos.SelectMany(m => m.Mapas).Select(m => m.Escena));
            foreach (var escena in deAntes.Distinct()) if (!alcanzadas.Contains(escena)) f.Add("ya no se llega a " + escena);
            foreach (var id in new[] { "cooperativo", "historia", "bestiario", "galerias" })
                if (CatalogoDeModos.PorId(id) == null || !CatalogoDeModos.PorId(id).EsDeConsulta) f.Add("ya no se llega a la ventana de " + id);
            if (SP.Campana.Libreta.Misiones.Count != CatalogoDeModos.PorId("libreta").Mapas.Length) f.Add("la libreta no lista todas sus misiones");
            var leer = CatalogoDeModos.PorId("libreta").Opciones.FirstOrDefault(o => o.Id == "leer");
            if (leer == null || leer.Abierta == null) f.Add("ya no se llega a la libreta en papel (actos y relato de cada mision)");
            var tutorial = CatalogoDeModos.PorId(CatalogoDeModos.IdTutorial);
            if (tutorial == null || tutorial.MapaPorId(CatalogoDeModos.MapaTutorialSimple) == null || tutorial.MapaPorId(CatalogoDeModos.MapaTutorialCompleto) == null) f.Add("faltan el tutorial o el tutorial completo");

            // CONTINUAR de la campaña zombi: aparece con partida guardada y retoma ese capitulo.
            string previa = SP.Zombis.GuardadoZombi.RutaDePrueba;
            SP.Zombis.GuardadoZombi.RutaDePrueba = "Temp/partida_zombi_sub40.json";
            using (var e = new EstadoDeMenu())
            {
                try
                {
                    var zombis = CatalogoDeModos.PorId("zombis");
                    var continuar = zombis.MapaPorId("continuar");
                    if (System.IO.File.Exists(SP.Zombis.GuardadoZombi.Ruta)) System.IO.File.Delete(SP.Zombis.GuardadoZombi.Ruta);
                    if (continuar == null) f.Add("zombis: falta CONTINUAR");
                    else
                    {
                        if (continuar.SeVe) f.Add("zombis: CONTINUAR aparece sin partida guardada");
                        System.IO.File.WriteAllText(SP.Zombis.GuardadoZombi.Ruta, JsonUtility.ToJson(new SP.Zombis.GuardadoZombi.Partida { capitulo = 3 }));
                        if (!continuar.SeVe) f.Add("zombis: CONTINUAR no aparece con partida guardada");
                        if (!continuar.NombreCompleto.Contains("3")) f.Add("zombis: CONTINUAR no dice el capitulo: " + continuar.NombreCompleto);
                        SP.Zombis.GuardadoZombi.Continuando = false;
                        CatalogoDeModos.Entrar(zombis, continuar);
                        if (e.Pedido != SP.Zombis.ModoZombi.Escena(3) || !SP.Zombis.GuardadoZombi.Continuando) f.Add("zombis: CONTINUAR no retoma el capitulo guardado (pidio " + e.Pedido + ")");
                        if (PartidaActual.Mapa != "sal_negra_3") f.Add("zombis: CONTINUAR no anota en el capitulo que retoma: " + PartidaActual.Mapa);
                        CatalogoDeModos.Entrar(zombis, zombis.MapaPorId("sal_negra_1"));
                        if (SP.Zombis.GuardadoZombi.Continuando) f.Add("zombis: elegir un capitulo entra como si fuera CONTINUAR");
                    }
                }
                finally
                {
                    if (System.IO.File.Exists(SP.Zombis.GuardadoZombi.Ruta)) System.IO.File.Delete(SP.Zombis.GuardadoZombi.Ruta);
                    SP.Zombis.GuardadoZombi.RutaDePrueba = previa; SP.Zombis.GuardadoZombi.Continuando = false;
                }
                if (CatalogoDeModos.PorId("campana").MapaPorId("continuar") == null) f.Add("campaña: falta CONTINUAR");

                // Los ajustes que tenian pantalla propia siguen estando: cada uno cambia su valor y su texto, y vuelve al dar la vuelta.
                var esperadas = new Dictionary<string, int> { { "campana", 1 }, { "puestos", 4 }, { "bandera", 4 }, { "rts", 1 }, { "moba", 2 } };
                e.Pedido = null;
                PlayerPrefs.SetString(PreguntaDeTutorial.Clave, PreguntaDeTutorial.RespuestaNo);
                foreach (var par in esperadas)
                {
                    var modo = CatalogoDeModos.PorId(par.Key);
                    if (modo.Opciones.Length != par.Value) { f.Add($"{par.Key}: {modo.Opciones.Length} ajustes y eran {par.Value}"); continue; }
                    var (menu, lienzo) = MenuReal();
                    menu.OnPlayClicked();
                    ModosAbiertos(lienzo).ElegirPorId(modo.Id);
                    var mapas = MapasAbiertos(lienzo);
                    if (mapas.Opciones.Count != modo.Opciones.Length) { f.Add(par.Key + ": los ajustes no estan en la pantalla de mapas"); continue; }
                    for (int i = 0; i < modo.Opciones.Length; i++)
                    {
                        string inicial = modo.Opciones[i].Texto();
                        var vistos = new HashSet<string> { inicial };
                        int vueltas = 0;
                        do
                        {
                            mapas.Opciones[i].onClick.Invoke();
                            string ahora = modo.Opciones[i].Texto();
                            if (TextoDe(mapas.Opciones[i]).IndexOf(ahora, System.StringComparison.Ordinal) < 0) f.Add($"{par.Key}/{modo.Opciones[i].Id}: el boton no muestra el valor nuevo");
                            vistos.Add(ahora);
                        } while (modo.Opciones[i].Texto() != inicial && ++vueltas < 8);
                        if (vistos.Count < 2) f.Add($"{par.Key}/{modo.Opciones[i].Id}: tocarlo no cambia nada");
                        if (modo.Opciones[i].Texto() != inicial) f.Add($"{par.Key}/{modo.Opciones[i].Id}: no vuelve al valor inicial al dar la vuelta");
                    }
                    if (e.Pedido != null) f.Add(par.Key + ": cambiar un ajuste cargo una escena");
                }
            }
            return f;
        }

        // QUE MEDIA (sub39): una miniatura distinta y no vacia por modo, una tarjeta por modo en la pantalla de modos y un acceso por
        // modo en la pantalla inicial. QUE MIDE AHORA: lo mismo de las miniaturas y de la pantalla de modos (con los dos modos nuevos,
        // tutorial y olas); lo de los accesos se invierte porque el usuario pidio sacarlos: la pantalla inicial NO lleva tarjetas.
        [Coherencia("TOT-INICIO-MINIATURAS")]
        static List<string> InicioMiniaturas()
        {
            var f = new List<string>();
            var vistos = new Dictionary<int, string>();
            foreach (var modo in CatalogoDeModos.Todos)
            {
                string clave = Laminas.Miniatura(modo.Id);
                if (!Laminas.Existe(clave)) { f.Add(modo.Id + ": sin miniatura"); continue; }
                int tri = TriangulosDe(clave, false, out int hash);
                if (tri < 20) f.Add($"{modo.Id}: la miniatura tiene {tri} triangulos (casi vacia)");
                if (vistos.TryGetValue(hash, out var otro)) f.Add($"{modo.Id}: la miniatura es igual a la de {otro}");
                vistos[hash] = modo.Id;
            }
            var (menu, lienzo) = MenuReal();
            if (lienzo.GetComponentsInChildren<TarjetaDeModo>(true).Length != 0) f.Add("la pantalla inicial lleva tarjetas de modos antes de tocar JUGAR");
            var panel = PantallaDeModos.Abrir(menu, lienzo, menu.BotonJugar);
            if (panel.Fichas.Count != CatalogoDeModos.Todos.Length) f.Add($"pantalla de modos: {panel.Fichas.Count} tarjetas de {CatalogoDeModos.Todos.Length}");
            foreach (var t in panel.Fichas)
            {
                if (t.Miniatura == null || t.Miniatura.Clave != Laminas.Miniatura(t.Modo.Id)) f.Add(t.Modo.Id + ": la tarjeta no lleva su miniatura");
                if (t.Nombre == null || t.Nombre.text != t.Modo.Nombre) f.Add(t.Modo.Id + ": la tarjeta no lleva su nombre");
                var m = t.Miniatura.rectTransform.sizeDelta; var c = ((RectTransform)t.transform).sizeDelta;
                if (m.x * m.y < c.x * c.y * 0.5f) f.Add($"{t.Modo.Id}: la miniatura ocupa menos de la mitad de la tarjeta ({m.x:0}x{m.y:0} de {c.x:0}x{c.y:0})");
            }
            return f;
        }

        // QUE MEDIA (sub39): CRÉDITOS a la vista en cuatro pantallas y su panel con autor, WhatsApp y CERRAR. QUE MIDE AHORA: lo mismo en
        // los cinco tamaños de la fase 3 y los cuatro de antes, y ademas que el panel cierra con ESC (antes no cerraba), que no se abre
        // dos veces y que al cerrarlo la pantalla inicial queda igual que estaba (el usuario vio cambiar la grilla al cerrarlo).
        [Coherencia("TOT-INICIO-CREDITOS")]
        static List<string> InicioCreditos()
        {
            var f = new List<string>();
            var (menu, lienzo) = MenuReal();
            var b = menu.Inicio.Creditos;
            if (b == null) { f.Add("la pantalla inicial no tiene el boton CRÉDITOS"); return f; }
            if (!b.gameObject.activeInHierarchy || !b.IsInteractable() || Oculto(b.transform, lienzo)) f.Add("el boton CRÉDITOS no esta a la vista");
            if (b.GetComponentsInChildren<Text>(true).All(t => t.text != "CRÉDITOS")) f.Add("el boton no dice CRÉDITOS");
            if (SP.UI.CreditosDeMenu.Autor != "Joaquin Inofuentes" || SP.UI.CreditosDeMenu.Telefono != "11 2350 4349") f.Add("cambiaron el nombre o el telefono de los creditos");
            foreach (var (w, h) in PantallasDeMenu)
            {
                (menu, lienzo) = MenuReal();
                var tam = LienzoDe(w, h);
                var raiz = LienzoComo(lienzo, tam);
                menu.Inicio.Disponer(tam);
                Canvas.ForceUpdateCanvases();
                var caja = RectTransformUtility.CalculateRelativeRectTransformBounds(raiz, (RectTransform)menu.Inicio.Creditos.transform);
                var borde = raiz.rect;
                if (caja.min.x < borde.xMin - 1f || caja.max.x > borde.xMax + 1f || caja.min.y < borde.yMin - 1f || caja.max.y > borde.yMax + 1f) f.Add($"{w}x{h}: CRÉDITOS queda fuera de pantalla");
                if (caja.size.x < tam.x * 0.1f) f.Add($"{w}x{h}: CRÉDITOS mide {caja.size.x:0} de ancho en un lienzo de {tam.x:0}");
                // Abrir, mirar y cerrar con ESC: la pantalla inicial queda exactamente como estaba.
                var antes = BotonesALaVista(lienzo, lienzo).Select(x => (x.name, ((RectTransform)x.transform).anchoredPosition, ((RectTransform)x.transform).sizeDelta)).ToList();
                menu.Inicio.Creditos.onClick.Invoke();
                var panel = SP.UI.PanelDeCreditos.Abierto;
                if (panel == null || lienzo.Find(SP.UI.CreditosDeMenu.NombreDelPanel) == null) { f.Add($"{w}x{h}: CRÉDITOS no abre su panel"); continue; }
                menu.Inicio.Creditos.onClick.Invoke();
                if (lienzo.Cast<Transform>().Count(x => x.name == SP.UI.CreditosDeMenu.NombreDelPanel) != 1) f.Add($"{w}x{h}: tocar CRÉDITOS dos veces abre dos paneles");
                panel.Disponer(tam);
                RevisarRectangulos(f, $"{w}x{h} creditos", raiz, panel.transform, new[] { panel.BotonCerrar, panel.BotonWhatsApp });
                RevisarTamanoDeBotones(f, $"{w}x{h} creditos", raiz, w, h, new[] { panel.BotonCerrar, panel.BotonWhatsApp });
                if (w == 390) RevisarLecturaEnVertical(f, $"{w}x{h} creditos", raiz, panel.transform, w, h, new[] { panel.BotonCerrar, panel.BotonWhatsApp });
                var textos = panel.GetComponentsInChildren<Text>(true).Select(t => t.text).ToList();
                if (!textos.Contains(SP.UI.CreditosDeMenu.Autor)) f.Add("el panel no muestra el autor");
                if (!textos.Any(t => t.Contains(SP.UI.CreditosDeMenu.Telefono))) f.Add("el panel no muestra el WhatsApp");
                if (panel.BotonWhatsApp == null || panel.BotonWhatsApp.name != "WhatsAppButton") f.Add("el panel no tiene el boton para escribirle");
                if (panel.BotonCerrar == null || panel.BotonCerrar.name != SP.UI.CreditosDeMenu.NombreDeCerrar) f.Add("el panel no tiene CERRAR");
                if (BotonesALaVista(panel.transform, lienzo).Count != 2) f.Add($"{w}x{h}: el panel de creditos no tiene sus dos botones a la vista");
                Esc(panel);
                if (lienzo.Find(SP.UI.CreditosDeMenu.NombreDelPanel) != null || SP.UI.PanelDeCreditos.Abierto != null) f.Add($"{w}x{h}: ESC no cierra los creditos");
                Canvas.ForceUpdateCanvases();
                var despues = BotonesALaVista(lienzo, lienzo).Select(x => (x.name, ((RectTransform)x.transform).anchoredPosition, ((RectTransform)x.transform).sizeDelta)).ToList();
                if (!antes.SequenceEqual(despues)) f.Add($"{w}x{h}: al cerrar los creditos la pantalla inicial cambio");
                // Tambien con su boton CERRAR.
                menu.Inicio.Creditos.onClick.Invoke();
                SP.UI.PanelDeCreditos.Abierto.BotonCerrar.onClick.Invoke();
                if (lienzo.Find(SP.UI.CreditosDeMenu.NombreDelPanel) != null) f.Add($"{w}x{h}: CERRAR no cierra los creditos");
            }
            return f;
        }

        [Coherencia("TOT-INICIO-FICHAS")]
        static List<string> InicioFichas()
        {
            var f = new List<string>();
            foreach (var modo in CatalogoDeModos.Todos)
            {
                var ficha = FichasDeCarga.De(modo.Id);
                if (ficha == null) { f.Add(modo.Id + ": sin ficha de carga"); continue; }
                if (ficha.Vinetas.Length < 2 || ficha.Vinetas.Length > 4) f.Add($"{modo.Id}: {ficha.Vinetas.Length} dibujos (van de 2 a 4)");
                if (ficha.Vinetas.Select(v => v.Dibujo).Distinct().Count() != ficha.Vinetas.Length) f.Add(modo.Id + ": repite un dibujo");
                foreach (var v in ficha.Vinetas)
                    foreach (bool tactil in new[] { false, true })
                    {
                        if (!Laminas.Existe(v.Dibujo)) { f.Add($"{modo.Id}: no existe el dibujo {v.Dibujo}"); break; }
                        if (TriangulosDe(v.Dibujo, tactil, out _) < 12) f.Add($"{modo.Id}: el dibujo {v.Dibujo} esta casi vacio (tactil={tactil})");
                        string r = v.Rotulo(tactil);
                        int palabras = string.IsNullOrWhiteSpace(r) ? 0 : r.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries).Length;
                        if (palabras == 0 || palabras > FichasDeCarga.MaximoDePalabras) f.Add($"{modo.Id}: el rotulo '{r}' tiene {palabras} palabras (de 1 a {FichasDeCarga.MaximoDePalabras})");
                    }
                foreach (var escena in modo.Escenas)
                    if (FichasDeCarga.ParaEscena(escena) == null) f.Add($"{modo.Id}: cargar {escena} no muestra ficha");
                // La ficha es la del modo dueño del mapa: la libreta y el cooperativo usan mapas de otros y solo ganan con su partida en curso.
                if (modo.Id != "libreta" && modo.Id != "cooperativo")
                    foreach (var escena in modo.Escenas)
                    {
                        string dueno = CatalogoDeModos.Todos.First(m => m.Id != "libreta" && m.Escenas.Contains(escena)).Id;
                        if (FichasDeCarga.ModoDe(escena) != dueno) f.Add($"{modo.Id}: cargar {escena} muestra la ficha de {FichasDeCarga.ModoDe(escena)} y es de {dueno}");
                    }
            }
            // La pantalla de carga arma de verdad las viñetas de la ficha (una escena por modo que tenga escenas).
            EditorSceneManager.OpenScene(EscenaDeCargaInicio, OpenSceneMode.Single);
            var c = Object.FindFirstObjectByType<LoadingScreenController>();
            if (c == null) { f.Add("SC_Loading no tiene LoadingScreenController"); return f; }
            foreach (var modo in CatalogoDeModos.Todos.Where(m => m.Escenas.Length > 0))
            {
                string escena = modo.Escenas[0];
                var esperada = FichasDeCarga.ParaEscena(escena);
                c.PrepararParaPrueba(escena, new Vector2(960f, 540f));
                if (c.FichaActual != esperada || esperada == null) { f.Add($"{escena}: la pantalla de carga no toma la ficha del modo"); continue; }
                if (c.Vinetas.Count != esperada.Vinetas.Length || c.Vinetas.Count < 2) f.Add($"{escena}: {c.Vinetas.Count} viñetas en pantalla, la ficha tiene {esperada.Vinetas.Length}");
                foreach (var v in c.Vinetas)
                    if (v.GetComponentInChildren<Dibujo>() == null || v.GetComponentsInChildren<Text>().All(t => string.IsNullOrEmpty(t.text))) f.Add($"{escena}: viñeta {v.name} sin dibujo o sin rotulo");
            }
            c.PrepararParaPrueba("SC_MainMenu", new Vector2(960f, 540f));
            if (c.FichaActual != null || c.Vinetas.Count != 0) f.Add("volver al menu muestra una ficha de modo");
            return f;
        }

        // ---------------------------------------------------------------- rectangulos
        // El lienzo pasa a medir lo que mediria en esa pantalla (fuera de Play no hay ventana de juego: se lo pone en modo mundo con ese
        // tamaño, asi las anclas de borde se resuelven igual que en el juego).
        static RectTransform LienzoComo(Transform lienzo, Vector2 tam)
        {
            var canvas = lienzo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            var rt = (RectTransform)lienzo;
            rt.sizeDelta = tam;
            Canvas.ForceUpdateCanvases();
            return rt;
        }

        static bool Oculto(Transform t, Transform raiz)
        {
            for (var x = t; x != null && x != raiz; x = x.parent)
            {
                var g = x.GetComponent<CanvasGroup>();
                if (g != null && g.alpha <= 0.01f) return true;
            }
            return false;
        }

        static string RutaCorta(Transform t, Transform raiz)
        {
            string s = t.name;
            for (var x = t.parent; x != null && x != raiz; x = x.parent) s = x.name + "/" + s;
            return s;
        }

        // Todo lo que se dibuja (activo y visible) cae dentro del lienzo; los textos con ajuste automatico entran en su caja aun con el
        // cuerpo minimo; y los botones visibles de "parejos" no se pisan entre si.
        static void RevisarRectangulos(List<string> f, string donde, RectTransform raiz, Transform zona, IEnumerable<Button> parejos = null)
        {
            Canvas.ForceUpdateCanvases();
            var borde = raiz.rect;
            const float Tol = 1.5f;
            foreach (var g in zona.GetComponentsInChildren<Graphic>(false))
            {
                if (!g.enabled || Oculto(g.transform, raiz)) continue;
                var b = RectTransformUtility.CalculateRelativeRectTransformBounds(raiz, g.rectTransform);
                if (b.min.x < borde.xMin - Tol || b.max.x > borde.xMax + Tol || b.min.y < borde.yMin - Tol || b.max.y > borde.yMax + Tol)
                    f.Add($"{donde}: {RutaCorta(g.transform, raiz)} se sale de pantalla ({b.min.x:0},{b.min.y:0})..({b.max.x:0},{b.max.y:0}) fuera de {borde.xMin:0}..{borde.xMax:0} x {borde.yMin:0}..{borde.yMax:0}");
                if (g is Text t && t.resizeTextForBestFit && !string.IsNullOrEmpty(t.text))
                {
                    var caja = t.rectTransform.rect.size;
                    var a = t.GetGenerationSettings(new Vector2(caja.x, 0f));
                    a.resizeTextForBestFit = false; a.fontSize = t.resizeTextMinSize; a.scaleFactor = 1f;
                    float alto = t.cachedTextGeneratorForLayout.GetPreferredHeight(t.text, a);
                    if (alto > caja.y + 3f) f.Add($"{donde}: el texto '{t.text}' ({RutaCorta(t.transform, raiz)}) se corta: necesita {alto:0} de alto y tiene {caja.y:0}");
                }
            }
            if (parejos == null) return;
            var cajas = parejos.Where(x => x != null && x.gameObject.activeInHierarchy && !Oculto(x.transform, raiz))
                .Select(x => (x.name, r: RectTransformUtility.CalculateRelativeRectTransformBounds(raiz, (RectTransform)x.transform))).ToList();
            for (int i = 0; i < cajas.Count; i++)
                for (int j = i + 1; j < cajas.Count; j++)
                {
                    var a = cajas[i].r; var b = cajas[j].r;
                    if (a.min.x < b.max.x - Tol && b.min.x < a.max.x - Tol && a.min.y < b.max.y - Tol && b.min.y < a.max.y - Tol)
                        f.Add($"{donde}: {cajas[i].name} se pisa con {cajas[j].name}");
                }
        }

        // Ningun boton a la vista baja de 40 px reales de alto en esa pantalla (dedo en el celular).
        static void RevisarTamanoDeBotones(List<string> f, string donde, RectTransform raiz, int w, int h, IEnumerable<Button> botones)
        {
            float escala = Mathf.Min(w / 960f, h / 540f);
            foreach (var b in botones.Where(x => x != null && x.gameObject.activeInHierarchy && !Oculto(x.transform, raiz)))
            {
                var caja = RectTransformUtility.CalculateRelativeRectTransformBounds(raiz, (RectTransform)b.transform);
                float alto = caja.size.y * escala, ancho = caja.size.x * escala;
                if (alto < PixelesMinimosDeBoton - 0.5f || ancho < PixelesMinimosDeBoton - 0.5f) f.Add($"{donde}: {b.name} mide {ancho:0}x{alto:0} px (minimo {PixelesMinimosDeBoton:0})");
            }
        }

        // Celular parado: lo que hay que leer no baja de ~14 px de alto de letra en pantalla y los botones no bajan de 48 px.
        const float PixelesDeLetraEnVertical = 13.5f, PixelesDeBotonEnVertical = 47.5f;
        static void RevisarLecturaEnVertical(List<string> f, string donde, RectTransform raiz, Transform zona, int w, int h, IEnumerable<Button> botones)
        {
            if (w >= h) return;
            Canvas.ForceUpdateCanvases();
            float escala = Mathf.Min(w / 960f, h / 540f);
            foreach (var t in zona.GetComponentsInChildren<Text>(false))
            {
                if (!t.enabled || string.IsNullOrEmpty(t.text) || Oculto(t.transform, raiz)) continue;
                if (t.GetComponentInParent<Dibujo>() != null) continue;   // letras DENTRO de un dibujo (A, B, C de una miniatura): son parte del pictograma, no texto para leer
                float cuerpo = t.fontSize;
                if (t.resizeTextForBestFit)
                {
                    var caja = t.rectTransform.rect.size;
                    var a = t.GetGenerationSettings(caja);
                    t.cachedTextGenerator.Populate(t.text, a);
                    int usado = t.cachedTextGenerator.fontSizeUsedForBestFit;
                    cuerpo = usado > 0 ? usado / Mathf.Max(0.01f, a.scaleFactor) : t.resizeTextMinSize;
                }
                float px = cuerpo * t.transform.lossyScale.y / Mathf.Max(0.0001f, raiz.lossyScale.y) * escala;
                if (px < PixelesDeLetraEnVertical) f.Add($"{donde}: '{(t.text.Length > 28 ? t.text.Substring(0, 28) + "…" : t.text)}' ({RutaCorta(t.transform, raiz)}) se lee a {px:0.0} px (minimo 14)");
            }
            foreach (var b in botones.Where(x => x != null && x.gameObject.activeInHierarchy && !Oculto(x.transform, raiz)))
            {
                float alto = RectTransformUtility.CalculateRelativeRectTransformBounds(raiz, (RectTransform)b.transform).size.y * escala;
                if (alto < PixelesDeBotonEnVertical) f.Add($"{donde}: {b.name} mide {alto:0} px de alto (minimo 48)");
            }
        }

        // QUE MEDIA (sub39): en cuatro pantallas, que nada se saliera ni se pisara en la pantalla inicial vieja (seis acciones + 13 accesos),
        // la pregunta, los modos y la pantalla de carga. QUE MIDE AHORA: lo mismo en los cinco tamaños de la fase 3 MAS los cuatro de
        // antes, para la pantalla inicial nueva, la pregunta (con ATRÁS), los modos, los mapas de CADA modo en TODAS sus paginas y la
        // animacion de logro; ademas el tamaño minimo de cada boton en pixeles. La parte de la pantalla de carga queda igual que estaba.
        [Coherencia("TOT-INICIO-RECTANGULOS")]
        static List<string> InicioRectangulos()
        {
            var f = new List<string>();
            using (var e = new EstadoDeMenu())
            {
                foreach (var (w, h) in PantallasDeMenu)
                {
                    var tam = LienzoDe(w, h);
                    string res = $"{w}x{h}";

                    // Pantalla inicial: tres botones, cabecera, aviso y version, sin pisarse.
                    PreguntaDeTutorial.Olvidar();
                    var (menu, lienzo) = MenuReal();
                    var inicio = menu.Inicio;
                    var raiz = LienzoComo(lienzo, tam);
                    inicio.Disponer(tam);
                    var botones = BotonesALaVista(lienzo, lienzo);
                    RevisarRectangulos(f, res + " inicio", raiz, lienzo, botones);
                    RevisarTamanoDeBotones(f, res + " inicio", raiz, w, h, botones);
                    if (w == 390) RevisarLecturaEnVertical(f, res + " inicio", raiz, lienzo, w, h, botones);
                    var sub = lienzo.Find("Subtitulo");
                    if (sub != null && sub.GetComponent<Text>().text != PantallaInicial.Subtitulo) f.Add("el subtitulo sigue sin tilde: " + sub.GetComponent<Text>().text);
                    if (botones.Count != 3) f.Add($"{res} inicio: {botones.Count} botones a la vista y van 3");
                    var piezas = new List<(string nombre, RectTransform rt)> { ("aviso", inicio.Aviso.rectTransform) };
                    piezas.AddRange(botones.Select(x => (x.name, (RectTransform)x.transform)));
                    foreach (var n in new[] { "Title", "Subtitulo", "Version" }) { var t = lienzo.Find(n) as RectTransform; if (t != null && t.gameObject.activeInHierarchy) piezas.Add((n, t)); }
                    RevisarQueNoSePisen(f, res + " inicio", raiz, piezas);

                    // Pregunta del tutorial.
                    menu.OnPlayClicked();
                    var p = menu.Pregunta;
                    if (p == null) { f.Add(res + ": JUGAR no abrio la pregunta"); continue; }
                    p.Disponer(tam);
                    RevisarRectangulos(f, res + " pregunta", raiz, p.transform, new[] { p.Si, p.No, p.Atras });
                    RevisarTamanoDeBotones(f, res + " pregunta", raiz, w, h, new[] { p.Si, p.No, p.Atras });
                    if (w == 390) RevisarLecturaEnVertical(f, res + " pregunta", raiz, p.transform, w, h, new[] { p.Si, p.No, p.Atras });
                    p.No.onClick.Invoke();

                    // Pantalla de modos.
                    var panel = ModosAbiertos(lienzo);
                    if (panel == null) { f.Add(res + ": NO no abrio los modos"); continue; }
                    panel.Disponer(tam);
                    RevisarRectangulos(f, res + " modos", raiz, panel.transform, panel.Tarjetas.Concat(new[] { panel.Volver }));
                    RevisarTamanoDeBotones(f, res + " modos", raiz, w, h, panel.Tarjetas.Concat(new[] { panel.Volver }));
                    if (w == 390) RevisarLecturaEnVertical(f, res + " modos", raiz, panel.transform, w, h, panel.Tarjetas.Concat(new[] { panel.Volver }));
                    float minimo = (w > h ? 0.10f : 0.20f) * tam.x;
                    var tarjeta = ((RectTransform)panel.Tarjetas[0].transform).sizeDelta;
                    if (tarjeta.x < minimo) f.Add($"{res} modos: tarjetas de {tarjeta.x:0} de ancho en un lienzo de {tam.x:0} (minimo {minimo:0})");

                    // Animacion de logro.
                    var logro = AnimacionDeLogro.Crear(lienzo, CatalogoDeModos.PorId("olas"));
                    logro.Disponer(tam);
                    logro.Pintar(0.6f);
                    RevisarRectangulos(f, res + " logro", raiz, logro.Medalla);
                    RevisarRectangulos(f, res + " logro", raiz, logro.NombreDelModo.transform);
                    Object.DestroyImmediate(logro.gameObject);

                    // Mapas de cada modo, pagina por pagina.
                    foreach (var modo in CatalogoDeModos.Todos.Where(m => !m.EsDeConsulta))
                    {
                        var mapas = PantallaDeMapas.Abrir(lienzo, modo);
                        mapas.Disponer(tam);
                        int vistas = 0;
                        for (int pagina = 0; pagina < mapas.Paginas; pagina++)
                        {
                            mapas.IrAPagina(pagina, false);
                            string donde = $"{res} mapas de {modo.Id} pag {pagina + 1}/{mapas.Paginas}";
                            var enPantalla = mapas.Fichas.Select(x => x.Boton).Concat(mapas.Opciones).Concat(new[] { mapas.Volver, mapas.Anterior, mapas.Siguiente }).ToList();
                            RevisarRectangulos(f, donde, raiz, mapas.transform, enPantalla);
                            RevisarTamanoDeBotones(f, donde, raiz, w, h, enPantalla);
                            if (w == 390) RevisarLecturaEnVertical(f, donde, raiz, mapas.transform, w, h, enPantalla);
                            int deEstaPagina = mapas.Fichas.Count(x => x.Boton.gameObject.activeSelf);
                            if (deEstaPagina == 0) f.Add(donde + ": pagina vacia");
                            vistas += deEstaPagina;
                            if (mapas.Anterior.gameObject.activeSelf != (pagina > 0) || mapas.Siguiente.gameObject.activeSelf != (pagina < mapas.Paginas - 1)) f.Add(donde + ": los botones de pagina no corresponden");
                            // Cada ficha: nombre arriba y record abajo, sin pisarse.
                            foreach (var ficha in mapas.Fichas.Where(x => x.Boton.gameObject.activeSelf))
                                RevisarQueNoSePisen(f, donde + " ficha " + ficha.Mapa.Id, raiz, new List<(string, RectTransform)> { ("nombre", ficha.Nombre.rectTransform), ("record", ficha.Record.rectTransform) });
                        }
                        if (vistas != mapas.Fichas.Count) f.Add($"{res} mapas de {modo.Id}: entre todas las paginas se ven {vistas} de {mapas.Fichas.Count}");
                        if (mapas.Fichas.Count != modo.Mapas.Count(m => m.SeVe)) f.Add($"{res} mapas de {modo.Id}: {mapas.Fichas.Count} fichas de {modo.Mapas.Count(m => m.SeVe)}");
                        Object.DestroyImmediate(mapas.gameObject);
                    }
                }
            }
            foreach (var (w, h) in PantallasDeInicio)
            {
                var tam = LienzoDe(w, h);
                string res = $"{w}x{h}";

                // Pantalla de carga: un destino con mapa, uno sin mapa y uno con cuatro viñetas.
                EditorSceneManager.OpenScene(EscenaDeCargaInicio, OpenSceneMode.Single);
                var c = Object.FindFirstObjectByType<LoadingScreenController>();
                var lienzoCarga = c.info.parent;
                var raizCarga = LienzoComo(lienzoCarga, tam);
                foreach (var destino in new[] { "SC_Gameplay", SP.Rts.RtsDirector.Escena, SP.Moba.JuegoMoba.Escena, SP.Estandarte.AjustesDeBandera.EscenaDeRio })
                {
                    c.PrepararParaPrueba(destino, tam);
                    Canvas.ForceUpdateCanvases();
                    RevisarRectangulos(f, $"{res} carga de {destino}", raizCarga, lienzoCarga);
                    // Las viñetas no se pisan entre si ni con el mapa ni con la barra.
                    var cajas = c.Vinetas.Select(v => (v.name, r: RectTransformUtility.CalculateRelativeRectTransformBounds(raizCarga, v))).ToList();
                    if (c.MapaVisible) cajas.Add(("mapa", RectTransformUtility.CalculateRelativeRectTransformBounds(raizCarga, c.mapaContenedor)));
                    cajas.Add(("barra", RectTransformUtility.CalculateRelativeRectTransformBounds(raizCarga, (RectTransform)c.barra.transform.parent)));
                    cajas.Add(("encabezado", RectTransformUtility.CalculateRelativeRectTransformBounds(raizCarga, c.Encabezado.rectTransform)));
                    for (int i = 0; i < cajas.Count; i++)
                        for (int j = i + 1; j < cajas.Count; j++)
                        {
                            var a = cajas[i].r; var b = cajas[j].r;
                            if (a.min.x < b.max.x - 1f && b.min.x < a.max.x - 1f && a.min.y < b.max.y - 1f && b.min.y < a.max.y - 1f)
                                f.Add($"{res} carga de {destino}: {cajas[i].name} se pisa con {cajas[j].name}");
                        }
                    if (c.Vinetas.Count > 0 && c.Vinetas[0].sizeDelta.x < tam.x * 0.15f) f.Add($"{res} carga de {destino}: viñetas de {c.Vinetas[0].sizeDelta.x:0} de ancho en un lienzo de {tam.x:0}");
                }
            }
            return f;
        }

        static void RevisarQueNoSePisen(List<string> f, string donde, RectTransform raiz, List<(string nombre, RectTransform rt)> piezas)
        {
            Canvas.ForceUpdateCanvases();
            var cajas = piezas.Select(x => (x.nombre, r: RectTransformUtility.CalculateRelativeRectTransformBounds(raiz, x.rt))).ToList();
            for (int i = 0; i < cajas.Count; i++)
                for (int j = i + 1; j < cajas.Count; j++)
                {
                    var a = cajas[i].r; var b = cajas[j].r;
                    if (a.min.x < b.max.x - 1f && b.min.x < a.max.x - 1f && a.min.y < b.max.y - 1f && b.min.y < a.max.y - 1f) f.Add($"{donde}: {cajas[i].nombre} se pisa con {cajas[j].nombre}");
                }
        }
    }
}
