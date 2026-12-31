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
    // sub39: pantalla inicial, pregunta del tutorial, miniaturas de modos y fichas de la pantalla de carga.
    public static partial class ChecksCoherencia
    {
        const string EscenaDeCargaInicio = "Assets/_Project/Scenes/SC_Loading.unity";

        // Las cuatro pantallas pedidas y el lienzo que les toca (referencia 960x540, CanvasScaler en modo Expand).
        static readonly (int w, int h)[] PantallasDeInicio = { (360, 640), (640, 360), (768, 1024), (1920, 1080) };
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
            // En la pantalla de modos y en los accesos de la pantalla inicial: una tarjeta por modo, con su miniatura y su nombre.
            var (menu, lienzo, abrir) = MenuArmado();
            var panel = PantallaDeModos.Abrir(menu, lienzo, abrir);
            if (panel.Fichas.Count != CatalogoDeModos.Todos.Length) f.Add($"pantalla de modos: {panel.Fichas.Count} tarjetas de {CatalogoDeModos.Todos.Length}");
            foreach (var t in panel.Fichas)
            {
                if (t.Miniatura == null || t.Miniatura.Clave != Laminas.Miniatura(t.Modo.Id)) f.Add(t.Modo.Id + ": la tarjeta no lleva su miniatura");
                if (t.Nombre == null || t.Nombre.text != t.Modo.Nombre) f.Add(t.Modo.Id + ": la tarjeta no lleva su nombre");
                var m = t.Miniatura.rectTransform.sizeDelta; var c = ((RectTransform)t.transform).sizeDelta;
                if (m.x * m.y < c.x * c.y * 0.5f) f.Add($"{t.Modo.Id}: la miniatura ocupa menos de la mitad de la tarjeta ({m.x:0}x{m.y:0} de {c.x:0}x{c.y:0})");
            }
            panel.gameObject.SetActive(false);
            var inicio = InicioArmado(menu, lienzo, abrir);
            if (inicio.Fichas.Count != CatalogoDeModos.Todos.Length) f.Add($"pantalla inicial: {inicio.Fichas.Count} accesos de {CatalogoDeModos.Todos.Length}");
            return f;
        }

        // Lo que Awake hace en Play: CONFIGURACIONES, TUTORIAL COMPLETO y el reparto de la pantalla inicial.
        static PantallaInicial InicioArmado(MainMenuController menu, Transform lienzo, Button modos)
        {
            Button De(string n) => lienzo.Find(n)?.GetComponent<Button>();
            var t = typeof(MainMenuController);
            const BindingFlags B = BindingFlags.Instance | BindingFlags.NonPublic;
            if (De("SettingsButton") == null) t.GetMethod("PrepararConfiguraciones", B).Invoke(menu, new object[] { lienzo, De("ExitButton") });
            if (De("TutorialCompletoButton") == null) t.GetMethod("PrepararTutorialCompleto", B).Invoke(menu, new object[] { lienzo, De("TutorialButton") });
            if (De("CreditosButton") == null) SP.UI.CreditosDeMenu.Agregar(lienzo, De("PlayButton"));
            return PantallaInicial.Instalar(menu, lienzo, null, De("PlayButton"), De("TutorialButton"), De("TutorialCompletoButton"), De("SettingsButton"), De("ExitButton"), modos);
        }

        // El boton CRÉDITOS (pedido del usuario, componente CreditosDeMenu) esta a la vista en la pantalla inicial y abre su panel.
        [Coherencia("TOT-INICIO-CREDITOS")]
        static List<string> InicioCreditos()
        {
            var f = new List<string>();
            var (menu, lienzo, abrir) = MenuArmado();
            var inicio = InicioArmado(menu, lienzo, abrir);
            var b = inicio.Creditos;
            if (b == null) { f.Add("la pantalla inicial no tiene el boton CRÉDITOS"); return f; }
            if (!b.gameObject.activeInHierarchy || !b.IsInteractable() || Oculto(b.transform, lienzo)) f.Add("el boton CRÉDITOS no esta a la vista");
            if (b.GetComponentsInChildren<Text>(true).All(t => t.text != "CRÉDITOS")) f.Add("el boton no dice CRÉDITOS");
            foreach (var (w, h) in PantallasDeInicio)
            {
                (menu, lienzo, abrir) = MenuArmado();
                inicio = InicioArmado(menu, lienzo, abrir);
                var tam = LienzoDe(w, h);
                var raiz = LienzoComo(lienzo, tam);
                inicio.Disponer(tam);
                Canvas.ForceUpdateCanvases();
                var caja = RectTransformUtility.CalculateRelativeRectTransformBounds(raiz, (RectTransform)inicio.Creditos.transform);
                var borde = raiz.rect;
                if (caja.min.x < borde.xMin - 1f || caja.max.x > borde.xMax + 1f || caja.min.y < borde.yMin - 1f || caja.max.y > borde.yMax + 1f) f.Add($"{w}x{h}: CRÉDITOS queda fuera de pantalla");
                if (caja.size.x < tam.x * 0.1f) f.Add($"{w}x{h}: CRÉDITOS mide {caja.size.x:0} de ancho en un lienzo de {tam.x:0}");
            }
            b = inicio.Creditos;
            int antes = lienzo.childCount;
            b.onClick.Invoke();
            Transform panel = null;
            foreach (Transform hijo in lienzo) if (hijo.name == "PanelCreditos") panel = hijo;
            if (panel == null) { f.Add("CRÉDITOS no abre su panel"); return f; }
            var textos = panel.GetComponentsInChildren<Text>(true).Select(t => t.text).ToList();
            if (!textos.Contains(SP.UI.CreditosDeMenu.Autor)) f.Add("el panel no muestra el autor");
            if (!textos.Any(t => t.Contains(SP.UI.CreditosDeMenu.Telefono))) f.Add("el panel no muestra el WhatsApp");
            var nombres = panel.GetComponentsInChildren<Button>(true).Select(x => x.name).ToList();
            if (!nombres.Contains("WhatsAppButton")) f.Add("el panel no tiene el boton para escribirle");
            if (!nombres.Contains("CerrarButton")) f.Add("el panel no tiene CERRAR");
            Object.DestroyImmediate(panel.gameObject);
            return f;
        }

        [Coherencia("TOT-INICIO-PREGUNTA")]
        static List<string> InicioPregunta()
        {
            var f = new List<string>();
            var previo = SceneLoader.Interceptor;
            bool simple = SP.Tutorial.TutorialManager.ModoSimple;
            string pedido = null;
            try
            {
                SceneLoader.Interceptor = e => { pedido = e; return true; };   // se anota la escena pedida y no se carga

                // SÍ: carga el tutorial (el simple).
                var (menu, lienzo, _) = MenuArmado();
                menu.OnPlayClicked();
                var p = menu.Pregunta;
                if (p == null) { f.Add("JUGAR no abre la pregunta del tutorial"); return f; }
                var textos = p.GetComponentsInChildren<Text>(true).Select(t => t.text).ToList();
                if (!textos.Contains("¿QUERÉS JUGAR EL TUTORIAL?")) f.Add("la pregunta no dice '¿QUERÉS JUGAR EL TUTORIAL?': " + string.Join(" | ", textos));
                if (p.Si == null || p.No == null) { f.Add("faltan los botones SÍ / NO"); return f; }
                if (p.Si.GetComponentsInChildren<Text>(true).All(t => t.text != "SÍ")) f.Add("el boton SÍ no dice SÍ");
                if (p.No.GetComponentsInChildren<Text>(true).All(t => t.text != "NO")) f.Add("el boton NO no dice NO");
                if (p.Si.navigation.selectOnRight != p.No || p.No.navigation.selectOnLeft != p.Si) f.Add("con flechas o mando no se pasa de SÍ a NO y de vuelta");
                if (lienzo.Find(PantallaDeModos.NombreDelPanel) != null && lienzo.Find(PantallaDeModos.NombreDelPanel).gameObject.activeSelf) f.Add("los modos se abrieron antes de contestar");
                if (pedido != null) f.Add("se pidio cargar " + pedido + " antes de contestar");
                SP.Tutorial.TutorialManager.ModoSimple = false;
                p.Si.onClick.Invoke();
                if (pedido != "SC_Tutorial") f.Add("SÍ no carga el tutorial (pidio: " + (pedido ?? "nada") + ")");
                if (!SP.Tutorial.TutorialManager.ModoSimple) f.Add("SÍ no elige el tutorial simple");
                if (lienzo.Find(PreguntaDeTutorial.Nombre) != null) f.Add("la pregunta sigue en pantalla despues de SÍ");

                // NO: abre los modos, cada uno con su miniatura, y no carga nada.
                pedido = null;
                (menu, lienzo, _) = MenuArmado();
                menu.OnPlayClicked();
                p = menu.Pregunta;
                if (p == null) { f.Add("JUGAR no abre la pregunta (segunda vez)"); return f; }
                p.No.onClick.Invoke();
                if (pedido != null) f.Add("NO cargo una escena: " + pedido);
                var panelT = lienzo.Find(PantallaDeModos.NombreDelPanel);
                var panel = panelT != null ? panelT.GetComponent<PantallaDeModos>() : null;
                if (panel == null || !panel.gameObject.activeSelf) f.Add("NO no abre la pantalla de modos");
                else
                {
                    if (panel.Fichas.Count != CatalogoDeModos.Todos.Length) f.Add($"NO: {panel.Fichas.Count} modos de {CatalogoDeModos.Todos.Length}");
                    if (panel.Fichas.Any(t => t.Miniatura == null || !Laminas.Existe(t.Miniatura.Clave))) f.Add("NO: hay modos sin miniatura");
                }
                if (lienzo.Find(PreguntaDeTutorial.Nombre) != null) f.Add("la pregunta sigue en pantalla despues de NO");

                // Cerrar (ESC o B del mando): ni tutorial ni modos.
                pedido = null;
                (menu, lienzo, _) = MenuArmado();
                menu.OnPlayClicked();
                menu.Pregunta.Cancelar();
                if (pedido != null) f.Add("cerrar la pregunta cargo " + pedido);
                if (lienzo.Find(PantallaDeModos.NombreDelPanel) != null && lienzo.Find(PantallaDeModos.NombreDelPanel).gameObject.activeSelf) f.Add("cerrar la pregunta abrio los modos");
                menu.OnPlayClicked();
                if (menu.Pregunta == null) f.Add("despues de cerrarla, JUGAR no vuelve a preguntar");
            }
            finally { SceneLoader.Interceptor = previo; SP.Tutorial.TutorialManager.ModoSimple = simple; }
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

        [Coherencia("TOT-INICIO-RECTANGULOS")]
        static List<string> InicioRectangulos()
        {
            var f = new List<string>();
            foreach (var (w, h) in PantallasDeInicio)
            {
                var tam = LienzoDe(w, h);
                string res = $"{w}x{h}";

                // Pantalla inicial (botones + accesos a los modos).
                var (menu, lienzo, abrir) = MenuArmado();
                var inicio = InicioArmado(menu, lienzo, abrir);
                var raiz = LienzoComo(lienzo, tam);
                inicio.Disponer(tam);
                var botones = lienzo.Cast<Transform>().Select(x => x.GetComponent<Button>()).Where(x => x != null).Concat(inicio.Fichas.Select(x => x.Boton)).ToList();
                RevisarRectangulos(f, res + " inicio", raiz, lienzo, botones);
                if (botones.Count(x => x.gameObject.activeInHierarchy && !Oculto(x.transform, raiz)) < 6 + CatalogoDeModos.Todos.Length) f.Add(res + " inicio: faltan botones visibles");

                // Pregunta del tutorial.
                menu.OnPlayClicked();
                var p = menu.Pregunta;
                p.Disponer(tam);
                RevisarRectangulos(f, res + " pregunta", raiz, p.transform, new[] { p.Si, p.No });
                p.Cancelar();

                // Pantalla de modos.
                var panel = PantallaDeModos.Abrir(menu, lienzo, abrir);
                panel.Disponer(tam);
                RevisarRectangulos(f, res + " modos", raiz, panel.transform, panel.Tarjetas.Concat(new[] { panel.Volver }));
                float minimo = (w > h ? 0.10f : 0.20f) * tam.x;
                var tarjeta = ((RectTransform)panel.Tarjetas[0].transform).sizeDelta;
                if (tarjeta.x < minimo) f.Add($"{res} modos: tarjetas de {tarjeta.x:0} de ancho en un lienzo de {tam.x:0} (minimo {minimo:0})");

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
    }
}
