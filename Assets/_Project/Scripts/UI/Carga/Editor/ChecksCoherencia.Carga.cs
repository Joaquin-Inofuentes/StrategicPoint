using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using SP.Presentation;
using SP.UI;
using SP.UI.Carga;
using SP.UI.Inicio;
using GolpeDeBoxeo = SP.UI.Carga.Golpe;

namespace SP.EditorTools
{
    // Fase 3 (sub41): pantalla de carga con boxeador y transiciones.
    public static partial class ChecksCoherencia
    {
        // Los cinco tamaños pedidos: 1280x720, 960x540, 1920x1080, celular apaisado y celular vertical.
        static readonly (int w, int h, bool tactil)[] PantallasDeCarga = { (1280, 720, false), (960, 540, false), (1920, 1080, false), (844, 390, true), (390, 844, true) };

        [Coherencia("TOT-CARGA-MODELO")]
        static List<string> CargaModelo()
        {
            var f = new List<string>();
            // Clic -> puño: cuenta al instante, el impacto llega enseguida, la bolsa se mueve y vuelve sola.
            var m = new ModeloDeBoxeo();
            var impactos = new List<GolpeDeBoxeo>();
            m.Impacto += impactos.Add;
            if (!m.EnReposo) f.Add("el modelo nuevo no esta en reposo");
            m.Pegar(GolpeDeBoxeo.Punio);
            if (m.Punios != 1 || m.Patadas != 0 || m.Golpes != 1 || m.Pose != GolpeDeBoxeo.Punio) f.Add($"puño: cuenta {m.Punios}/{m.Patadas}, pose {m.Pose}");
            if (impactos.Count != 0) f.Add("el puño impacta antes de llegar a la bolsa");
            float maxPunio = 0f, extension = 0f;
            for (int i = 0; i < 60; i++) { m.Avanzar(1f / 60f); maxPunio = Mathf.Max(maxPunio, m.Angulo); extension = Mathf.Max(extension, m.Extension); }
            if (impactos.Count != 1 || impactos[0] != GolpeDeBoxeo.Punio) f.Add($"puño: {impactos.Count} impactos");
            if (maxPunio < 0.08f) f.Add($"la bolsa casi no se mueve con el puño (angulo maximo {maxPunio:0.000})");
            if (extension < 0.9f) f.Add($"el brazo no llega a estirarse ({extension:0.00})");
            if (m.Pose != GolpeDeBoxeo.Ninguno) f.Add("despues de 1 s sigue en pose de puño");
            for (int i = 0; i < 600; i++) m.Avanzar(1f / 60f);
            if (!m.EnReposo || Mathf.Abs(m.Angulo) > 0.01f) f.Add($"la bolsa no vuelve al reposo (angulo {m.Angulo:0.000}, velocidad {m.Velocidad:0.000})");
            if (m.Destello > 0f || m.Sacudida > 0f) f.Add("el destello o la sacudida no se apagan");

            // Tecla -> patada: pega mas fuerte que el puño.
            var p = new ModeloDeBoxeo();
            p.Pegar(GolpeDeBoxeo.Patada);
            float maxPatada = 0f; bool destello = false;
            for (int i = 0; i < 60; i++) { p.Avanzar(1f / 60f); maxPatada = Mathf.Max(maxPatada, p.Angulo); destello |= p.Destello > 0.5f; }
            if (p.Patadas != 1 || p.Punios != 0) f.Add($"patada: cuenta {p.Punios}/{p.Patadas}");
            if (maxPatada <= maxPunio * 1.2f) f.Add($"la patada ({maxPatada:0.000}) no mueve la bolsa mas que el puño ({maxPunio:0.000})");
            if (!destello) f.Add("la patada no destella");
            if (p.UltimoImpacto != GolpeDeBoxeo.Patada) f.Add("el ultimo impacto no quedo como patada");

            // Machacar: todos cuentan, todos impactan, la bolsa nunca pasa del tope, las manos se alternan.
            var r = new ModeloDeBoxeo(); int n = 0; r.Impacto += _ => n++;
            bool mano = r.ManoIzquierda, alterna = true; float tope = 0f;
            for (int i = 0; i < 40; i++)
            {
                r.Pegar(i % 3 == 2 ? GolpeDeBoxeo.Patada : GolpeDeBoxeo.Punio);
                if (i % 3 != 2) { alterna &= r.ManoIzquierda != mano; mano = r.ManoIzquierda; }
                r.Avanzar(0.02f); tope = Mathf.Max(tope, Mathf.Abs(r.Angulo));
            }
            for (int i = 0; i < 30; i++) r.Avanzar(1f / 60f);
            if (r.Golpes != 40 || n != 40) f.Add($"machacando 40 golpes: cuenta {r.Golpes}, impactos {n}");
            if (tope > ModeloDeBoxeo.AnguloMaximo + 0.001f) f.Add($"la bolsa pasa del tope ({tope:0.00})");
            if (!alterna) f.Add("los puños no alternan de mano");
            // Un cuadro trabado (la escena que termina de cargar) no rompe la cuenta.
            r.Avanzar(5f); r.Avanzar(float.NaN); r.Avanzar(-1f);
            if (float.IsNaN(r.Angulo) || float.IsInfinity(r.Angulo) || Mathf.Abs(r.Angulo) > ModeloDeBoxeo.AnguloMaximo) f.Add("un cuadro largo deja la bolsa en un valor invalido");
            return f;
        }

        [Coherencia("TOT-CARGA-ENTRADAS")]
        static List<string> CargaEntradas()
        {
            var f = new List<string>();
            void Caso(string nombre, bool clic, bool tecla, bool toque, float x, bool punio, bool patada)
            {
                EntradaDeBoxeo.Resolver(clic, tecla, toque, x, 800f, out bool a, out bool b);
                if (a != punio || b != patada) f.Add($"{nombre}: puño={a} patada={b} (se esperaba {punio}/{patada})");
            }
            Caso("clic", true, false, false, 0f, true, false);
            Caso("tecla", false, true, false, 0f, false, true);
            Caso("clic y tecla", true, true, false, 0f, true, true);
            Caso("nada", false, false, false, 0f, false, false);
            Caso("dedo a la izquierda", false, false, true, 100f, true, false);
            Caso("dedo a la derecha", false, false, true, 700f, false, true);
            Caso("dedo a la derecha con el clic que repite el navegador", true, false, true, 700f, false, true);
            Caso("dedo a la izquierda con clic", true, false, true, 100f, true, false);
            if (EntradaDeBoxeo.DeToque(399f, 800f) != GolpeDeBoxeo.Punio || EntradaDeBoxeo.DeToque(401f, 800f) != GolpeDeBoxeo.Patada) f.Add("la mitad de la pantalla no separa puño de patada");
            // La pantalla de carga ya no lee entradas para seguir: las teclas y los clics son solo del boxeador.
            string fuente = File.ReadAllText("Assets/_Project/Scripts/Presentation/LoadingScreenController.cs");
            foreach (var prohibido in new[] { "wasPressedThisFrame", "PidioSeguir", "APRETÁ UNA TECLA", "TOCÁ PARA SEGUIR" })
                if (fuente.Contains(prohibido)) f.Add("LoadingScreenController todavia tiene '" + prohibido + "': la carga no debe esperar una entrada");
            if (!MinijuegoDeBoxeo.AyudaDeTeclado.Contains("CLIC") || !MinijuegoDeBoxeo.AyudaDeTeclado.Contains("TECLA")) f.Add("la ayuda de teclado no nombra el clic y la tecla");
            if (!MinijuegoDeBoxeo.AyudaTactil.Contains("IZQUIERDA") || !MinijuegoDeBoxeo.AyudaTactil.Contains("DERECHA")) f.Add("la ayuda tactil no nombra izquierda y derecha");
            return f;
        }

        // Simula una carga cuadro por cuadro. avance(t) = avance real (0..1) a los t segundos. Devuelve cuando entro (-1 si no entro).
        static float SimularCarga(bool sinMinimo, Func<float, float> avance, float dt, float hasta, List<string> f, string nombre)
        {
            var regla = new ReglaDeCarga(sinMinimo);
            float t = 0f, previo = 0f;
            while (t < hasta)
            {
                t += dt;
                float real = Mathf.Clamp01(avance(t));
                bool lista = regla.Avanzar(dt, real);
                if (regla.Progreso < previo - 1e-5f) { f.Add($"{nombre}: la barra retrocede ({previo:0.000} -> {regla.Progreso:0.000})"); return t; }
                if (regla.Progreso > real + 1e-4f) { f.Add($"{nombre}: la barra ({regla.Progreso:0.000}) se adelanta al avance real ({real:0.000}) a los {t:0.00} s"); return t; }
                if (!lista && regla.Progreso >= 1f) { f.Add($"{nombre}: la barra llega al final antes de entrar"); return t; }
                if (lista)
                {
                    if (regla.Progreso < 1f) f.Add($"{nombre}: entra con la barra en {regla.Progreso:0.00}");
                    return t;
                }
                previo = regla.Progreso;
            }
            return -1f;
        }

        [Coherencia("TOT-CARGA-REGLA")]
        static List<string> CargaRegla()
        {
            var f = new List<string>();
            const float dt = 1f / 60f;
            // Escena chica (carga al instante): no entra antes del minimo, y entra SOLA apenas se cumple (nadie aprieta nada:
            // la regla no recibe entradas).
            float t = SimularCarga(false, x => x > 0.15f ? 1f : 0f, dt, 30f, f, "carga rapida");
            if (t < 0f) f.Add("carga rapida: no entra nunca (se queda esperando)");
            else if (t < ReglaDeCarga.MinimoConJugador - 0.02f) f.Add($"carga rapida: entra a los {t:0.00} s, antes del minimo de {ReglaDeCarga.MinimoConJugador:0.0} s");
            else if (t > ReglaDeCarga.MinimoConJugador + 0.15f) f.Add($"carga rapida: entra a los {t:0.00} s, mucho despues del minimo");
            // Escena pesada (6 s): entra cuando termina de cargar, no antes, y sin demora extra.
            t = SimularCarga(false, x => x / 6f, dt, 30f, f, "carga lenta");
            if (t < 6f - 0.05f || t > 6.2f) f.Add($"carga lenta: entra a los {t:0.00} s y la escena termina de cargar a los 6");
            // Si la escena no termina de cargar, no entra (y la barra no miente).
            t = SimularCarga(false, x => Mathf.Min(0.5f, x), dt, 60f, f, "carga trabada");
            if (t >= 0f) f.Add($"carga trabada: entra a los {t:0.00} s con la escena a medio cargar");
            // Con cuadros de 20 por segundo o trabados de a 1 s tambien respeta el minimo.
            t = SimularCarga(false, x => 1f, 0.05f, 30f, f, "carga a 20 cuadros");
            if (t < ReglaDeCarga.MinimoConJugador - 0.06f || t > ReglaDeCarga.MinimoConJugador + 0.3f) f.Add($"carga a 20 cuadros: entra a los {t:0.00} s");
            t = SimularCarga(false, x => 1f, 1f, 60f, f, "carga a los tirones");
            if (t < 0f) f.Add("carga a los tirones: no entra nunca");
            // Recorridos automaticos: sin minimo de 2,5 s (no mas lenta que antes de la fase 3: 0,1 + 0,9 s).
            t = SimularCarga(true, x => x > 0.15f ? 1f : 0f, dt, 30f, f, "carga automatica");
            if (t < ReglaDeCarga.MinimoAutomatico - 0.02f || t > 1.05f) f.Add($"carga automatica: entra a los {t:0.00} s (va de {ReglaDeCarga.MinimoAutomatico:0.00} a 1,05)");
            if (Mathf.Abs(LoadingScreenController.MinimoDeCarga - 2.5f) > 0.26f) f.Add($"el minimo de la carga es {LoadingScreenController.MinimoDeCarga:0.0} s (se pidio ~2,5)");
            // En modo batch (donde corre esta prueba) la carga se declara sin minimo: los recorridos no se alargan.
            if (Application.isBatchMode && !LoadingScreenController.SinMinimo) f.Add("en modo batch la carga aplica el minimo de 2,5 s");
            bool previo = Transiciones.ForzarCompletas;
            try { Transiciones.ForzarCompletas = true; if (LoadingScreenController.SinMinimo) f.Add("ForzarCompletas no devuelve el minimo"); }
            finally { Transiciones.ForzarCompletas = previo; }
            return f;
        }

        [Coherencia("TOT-CARGA-DIBUJO")]
        static List<string> CargaDibujo()
        {
            var f = new List<string>();
            int Pintado(ModeloDeBoxeo m, out int hash, out Rect caja)
            {
                var vh = new VertexHelper();
                var borde = new Rect(0f, 0f, 300f, 180f);
                VistaDeBoxeo.Pintar(new Lapiz(vh, borde, false), m);
                var malla = new Mesh(); vh.FillMesh(malla);
                hash = 17; float x0 = 1e9f, x1 = -1e9f, y0 = 1e9f, y1 = -1e9f;
                foreach (var v in malla.vertices)
                {
                    hash = unchecked(hash * 31 + Mathf.RoundToInt(v.x * 10f) * 7 + Mathf.RoundToInt(v.y * 10f));
                    x0 = Mathf.Min(x0, v.x); x1 = Mathf.Max(x1, v.x); y0 = Mathf.Min(y0, v.y); y1 = Mathf.Max(y1, v.y);
                }
                caja = Rect.MinMaxRect(x0, y0, x1, y1);
                int n = malla.triangles.Length / 3;
                UnityEngine.Object.DestroyImmediate(malla); vh.Dispose();
                return n;
            }
            var reposo = new ModeloDeBoxeo();
            var punio = new ModeloDeBoxeo(); punio.Pegar(GolpeDeBoxeo.Punio); punio.Avanzar(ModeloDeBoxeo.ImpactoDePunio + 0.005f);
            var patada = new ModeloDeBoxeo(); patada.Pegar(GolpeDeBoxeo.Patada); patada.Avanzar(ModeloDeBoxeo.ImpactoDePatada + 0.005f);
            int n0 = Pintado(reposo, out int h0, out Rect c0), n1 = Pintado(punio, out int h1, out Rect c1), n2 = Pintado(patada, out int h2, out Rect c2);
            if (n0 < 200) f.Add($"el dibujo en guardia tiene {n0} triangulos (esta casi vacio)");
            if (h0 == h1 || h0 == h2 || h1 == h2) f.Add("guardia, puño y patada se dibujan igual");
            if (n1 <= n0 || n2 <= n0) f.Add("el impacto no agrega el destello al dibujo");
            foreach (var (nombre, c) in new[] { ("guardia", c0), ("puño", c1), ("patada", c2) })
                if (c.xMin < -1f || c.yMin < -1f || c.xMax > 301f || c.yMax > 181f) f.Add($"{nombre}: el dibujo se sale de su caja ({c.xMin:0},{c.yMin:0})..({c.xMax:0},{c.yMax:0})");
            // El guante y el pie llegan a la bolsa: los brazos y las piernas alcanzan el punto de impacto.
            var blancoPunio = VistaDeBoxeo.PuntoDeBolsa(0f, VistaDeBoxeo.Cadena + VistaDeBoxeo.LargoDeBolsa * 0.36f, -VistaDeBoxeo.AnchoDeBolsa * 0.5f - 2.2f);
            float alcance = Vector2.Distance(new Vector2(VistaDeBoxeo.HombroX + 2.2f, VistaDeBoxeo.HombroY), blancoPunio);
            if (alcance > VistaDeBoxeo.Brazo * 2f + 0.6f) f.Add($"el puño no llega a la bolsa: faltan {alcance - VistaDeBoxeo.Brazo * 2f:0.0}");
            var blancoPatada = VistaDeBoxeo.PuntoDeBolsa(0f, VistaDeBoxeo.Cadena + VistaDeBoxeo.LargoDeBolsa * 0.78f, -VistaDeBoxeo.AnchoDeBolsa * 0.5f - 1.6f);
            alcance = Vector2.Distance(new Vector2(VistaDeBoxeo.CaderaX + 3.4f, VistaDeBoxeo.CaderaY), blancoPatada);
            if (alcance > VistaDeBoxeo.Pierna * 2f + 0.6f) f.Add($"la patada no llega a la bolsa: faltan {alcance - VistaDeBoxeo.Pierna * 2f:0.0}");
            return f;
        }

        static Bounds CajaDe(RectTransform raiz, Transform t) => RectTransformUtility.CalculateRelativeRectTransformBounds(raiz, t);

        static bool SePisan(Bounds a, Bounds b) => a.min.x < b.max.x - 1f && b.min.x < a.max.x - 1f && a.min.y < b.max.y - 1f && b.min.y < a.max.y - 1f;

        [Coherencia("TOT-CARGA-RECTANGULOS")]
        static List<string> CargaRectangulos()
        {
            var f = new List<string>();
            try
            {
                foreach (var (w, h, tactil) in PantallasDeCarga)
                {
                    var tam = LienzoDe(w, h);
                    string res = $"{w}x{h}";
                    FichasDeCarga.ForzarTactil = tactil;
                    EditorSceneManager.OpenScene(EscenaDeCargaInicio, OpenSceneMode.Single);
                    var c = UnityEngine.Object.FindFirstObjectByType<LoadingScreenController>();
                    if (c == null) { f.Add("SC_Loading no tiene LoadingScreenController"); return f; }
                    var lienzo = c.info.parent;
                    var raiz = LienzoComo(lienzo, tam);
                    // Con mapa, sin mapa, con cuatro viñetas, con ficha de bandera y sin ficha (volver al menu).
                    foreach (var destino in new[] { "SC_Gameplay", "SC_Operacion", SP.Rts.RtsDirector.Escena, SP.Moba.JuegoMoba.Escena, SP.Estandarte.AjustesDeBandera.EscenaDeRio, SP.Zombis.ModoZombi.Escena(1), "SC_MainMenu" })
                    {
                        string donde = $"{res} carga de {destino}";
                        c.PrepararParaPrueba(destino, tam);
                        Canvas.ForceUpdateCanvases();
                        if (c.Boxeo == null) { f.Add(donde + ": no hay boxeador"); continue; }
                        RevisarRectangulos(f, donde, raiz, lienzo);
                        var boxeo = CajaDe(raiz, c.Boxeo.Rect);
                        // El boxeador se ve: ni una estampilla ni deformado.
                        float minimoAncho = tam.x * (h > w ? 0.5f : 0.22f);
                        if (boxeo.size.x < minimoAncho || boxeo.size.y < 150f) f.Add($"{donde}: el boxeador mide {boxeo.size.x:0}x{boxeo.size.y:0} en un lienzo de {tam.x:0}x{tam.y:0} (minimo {minimoAncho:0}x150)");
                        float proporcion = boxeo.size.x / Mathf.Max(1f, boxeo.size.y);
                        if (proporcion < 1.1f || proporcion > 2.1f) f.Add($"{donde}: el boxeador queda deformado (proporcion {proporcion:0.00})");
                        if (c.Boxeo.Ayuda.text != (tactil ? MinijuegoDeBoxeo.AyudaTactil : MinijuegoDeBoxeo.AyudaDeTeclado)) f.Add($"{donde}: la ayuda dice '{c.Boxeo.Ayuda.text}'");
                        if (!c.Boxeo.Contador.text.StartsWith("GOLPES")) f.Add($"{donde}: el contador dice '{c.Boxeo.Contador.text}'");
                        // Nada se pisa: boxeador, viñetas, mapa, encabezado y todo lo que hay dentro de la barra (titulo, barra, %, leyenda).
                        var cajas = new List<(string nombre, Bounds r)> { ("boxeador", boxeo) };
                        cajas.AddRange(c.Vinetas.Select(v => (v.name, CajaDe(raiz, v))));
                        if (c.MapaVisible) cajas.Add(("mapa", CajaDe(raiz, c.mapaContenedor)));
                        if (c.Encabezado != null && c.Encabezado.gameObject.activeInHierarchy) cajas.Add(("encabezado", CajaDe(raiz, c.Encabezado.rectTransform)));
                        int fijas = cajas.Count;
                        foreach (var g in c.info.GetComponentsInChildren<Graphic>(false))
                            if (g.enabled && !(g is Text t && string.IsNullOrEmpty(t.text))) cajas.Add(("info/" + g.name, CajaDe(raiz, g.rectTransform)));
                        for (int i = 0; i < cajas.Count; i++)
                            for (int j = i + 1; j < cajas.Count; j++)
                                if ((i < fijas || j < fijas) && !(i >= fijas && j >= fijas) && SePisan(cajas[i].r, cajas[j].r))
                                    f.Add($"{donde}: {cajas[i].nombre} se pisa con {cajas[j].nombre}");
                        // La ficha de "como se juega" sigue a la vista cuando el destino es un modo.
                        var ficha = FichasDeCarga.ParaEscena(destino);
                        if (ficha != null && c.Vinetas.Count != ficha.Vinetas.Length) f.Add($"{donde}: {c.Vinetas.Count} viñetas y la ficha tiene {ficha.Vinetas.Length}");
                        if (c.Vinetas.Count > 0 && c.Vinetas[0].sizeDelta.x < tam.x * 0.15f) f.Add($"{donde}: viñetas de {c.Vinetas[0].sizeDelta.x:0} de ancho en un lienzo de {tam.x:0}");
                        // La barra existe y arranca vacia.
                        if (c.barra == null || !c.barra.gameObject.activeInHierarchy) f.Add(donde + ": no hay barra de carga");
                    }
                }
            }
            finally { FichasDeCarga.ForzarTactil = null; }
            return f;
        }

        // Unicos lugares del juego que cargan una escena sin pasar por SceneLoader (y por eso sin pantalla de carga), con su motivo.
        static readonly Dictionary<string, string> CargaDirectaPermitida = new Dictionary<string, string>
        {
            { "Assets/_Project/Scripts/Core/SceneLoader.cs", "es el cargador: abre SC_Loading" },
            { "Assets/_Project/Scripts/Presentation/LoadingScreenController.cs", "es la pantalla de carga: carga el destino" },
            { "Assets/_Project/Scripts/Core/CargadorDeEntorno.cs", "carga ADITIVA de los sectores de un nivel, no cambia de escena" },
            { "Assets/_Project/Scripts/Core/PartidaGuardada.cs", "ContinuarSinPantallaDeCarga: solo la usan comprobaciones del Editor" },
            { "Assets/_Project/Scripts/Core/SesionLog.cs", "restaurar un reporte de bug (depuracion)" },
            { "Assets/_Project/Scripts/Core/MetricasDeBuild.cs", "herramienta -spmetrics / -spshot" },
            { "Assets/_Project/Scripts/Secuencias/AutoSecuencia.cs", "piloto -secuenciaauto" },
            { "Assets/_Project/Scripts/Zombis/Olas/AutoPartidaOlas.cs", "piloto -olasauto" },
            { "Assets/_Project/Scripts/Rts/RtsAuto.cs", "piloto -rtsauto" },
            { "Assets/_Project/Scripts/Zombis/Red/PruebaEnDosProcesos.cs", "prueba -redlocal" },
            { "Assets/_Project/Scripts/Vida/Animales/Controlador/IntegracionAnimales.cs", "prueba -vidaint" },
            { "Assets/_Project/Scripts/Vida/Civiles/Controlador/RecorridoCiviles.cs", "recorrido automatico de civiles" },
            { "Assets/ZzGrabador/GrabadorModos.cs", "grabador -audiomodo" },
            { "Assets/ZzGrabador/GrabadorGalerias.cs", "grabador: vuelve al menu" },
            { "Assets/ZzGrabador/GrabadorMenu.cs", "grabador: vuelve al menu" },
        };

        [Coherencia("TOT-CARGA-POR-LA-CARGA")]
        static List<string> CargaPorLaCarga()
        {
            var f = new List<string>();
            var directa = new Regex(@"SceneManager\s*\.\s*LoadScene(Async)?\s*\(");
            var vistos = new HashSet<string>();
            foreach (var carpeta in new[] { "Assets/_Project/Scripts", "Assets/ZzGrabador" })
                foreach (var ruta in Directory.GetFiles(carpeta, "*.cs", SearchOption.AllDirectories).Select(x => x.Replace('\\', '/')))
                {
                    if (ruta.Contains("/Editor/") || ruta.Contains("/Tests/")) continue;
                    int n = File.ReadAllLines(ruta).Count(l => { string s = l.TrimStart(); return !s.StartsWith("//") && directa.IsMatch(s.Contains("//") ? s.Substring(0, s.IndexOf("//", StringComparison.Ordinal)) : s); });
                    if (n == 0) continue;
                    vistos.Add(ruta);
                    if (!CargaDirectaPermitida.ContainsKey(ruta)) f.Add($"{ruta}: carga una escena con SceneManager directo ({n}): tiene que pasar por SP.Core.SceneLoader para que se vea la pantalla de carga");
                    else if (n > 1) f.Add($"{ruta}: {n} cargas directas (se permite una: {CargaDirectaPermitida[ruta]})");
                }
            foreach (var ruta in CargaDirectaPermitida.Keys) if (!vistos.Contains(ruta)) f.Add(ruta + ": figura en la lista de permitidos y ya no carga escenas (sacarlo de la lista)");
            // El cargador y la pantalla de carga cambian de escena con fundido.
            if (!File.ReadAllText("Assets/_Project/Scripts/Core/SceneLoader.cs").Contains("Transiciones.CambiarDeEscena(")) f.Add("SceneLoader no cambia de escena por Transiciones");
            string carga = File.ReadAllText("Assets/_Project/Scripts/Presentation/LoadingScreenController.cs"), medida = File.ReadAllText("Assets/_Project/Scripts/Metricas/SuscriptorDeAnalytics.cs");
            if (!carga.Contains("Transiciones.CambiarDeEscena(")) f.Add("la pantalla de carga no entra por Transiciones");
            if (!carga.Contains("Estadisticas.CargaTiempo(") || !medida.Contains("EventosDeMetricas.CargaTiempo") || !medida.Contains("\"escena\"") || !medida.Contains("\"segundos\"") || !medida.Contains("\"golpes\"")) f.Add("la pantalla de carga no publica carga_tiempo con escena, segundos y golpes");
            // Toda escena de los modos esta en el build (si no, la carga no la podria abrir) y la de carga tambien.
            var enBuild = new HashSet<string>(UnityEditor.EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => Path.GetFileNameWithoutExtension(s.path)));
            if (!enBuild.Contains(SP.Core.SceneLoader.EscenaDeCarga)) f.Add("SC_Loading no esta en el build");
            foreach (var modo in SP.UI.Modos.CatalogoDeModos.Todos)
                foreach (var escena in modo.Escenas)
                    if (!enBuild.Contains(escena)) f.Add($"{modo.Id}: la escena {escena} no esta en el build");
            return f;
        }

        [Coherencia("TOT-CARGA-TRANSICIONES")]
        static List<string> CargaTransiciones()
        {
            var f = new List<string>();
            // Contrato: las firmas que usan los menus y la pausa no cambiaron.
            var tipo = typeof(Transiciones);
            if (tipo.GetMethod("Aparecer", new[] { typeof(GameObject), typeof(Action) }) == null) f.Add("falta Aparecer(GameObject, Action)");
            if (tipo.GetMethod("Desaparecer", new[] { typeof(GameObject), typeof(Action) }) == null) f.Add("falta Desaparecer(GameObject, Action)");
            if (tipo.GetMethod("CambiarDeEscena", new[] { typeof(Action) }) == null) f.Add("falta CambiarDeEscena(Action)");
            if (tipo.GetEvent("Empezo") == null || tipo.GetField("Inmediatas") == null) f.Add("falta Empezo o Inmediatas");
            if ((int)Transiciones.Tipo.PanelEntra != 0 || (int)Transiciones.Tipo.PanelSale != 1 || (int)Transiciones.Tipo.EscenaSale != 2 || (int)Transiciones.Tipo.EscenaEntra != 3) f.Add("cambiaron los valores de Transiciones.Tipo");

            float escala = Time.timeScale; bool inmediatas = Transiciones.Inmediatas; var paso = Transiciones.PasoFijo;
            var vistos = new List<Transiciones.Tipo>();
            Action<Transiciones.Tipo> oyente = vistos.Add;
            var panel = new GameObject("PanelDePrueba", typeof(RectTransform));
            Transiciones.Empezo += oyente;
            try
            {
                Time.timeScale = 0f;   // el juego en pausa
                int sonidos = Transiciones.SonidosPedidos;
                panel.SetActive(false);
                bool termino = false;
                Transiciones.Aparecer(panel, () => termino = true);
                if (!panel.activeSelf || !termino || panel.GetComponent<CanvasGroup>().alpha < 1f) f.Add("Aparecer con timeScale 0: el panel no queda visible o no avisa que termino");
                termino = false;
                Transiciones.Desaparecer(panel, () => termino = true);
                if (panel.activeSelf || !termino) f.Add("Desaparecer con timeScale 0: el panel no se apaga o no avisa que termino");
                bool cargo = false;
                Transiciones.CambiarDeEscena(() => cargo = true);
                if (!cargo) f.Add("CambiarDeEscena no llama a cargar");
                panel.SetActive(false);
                Transiciones.Resultado(panel, true); Transiciones.Resultado(null, false);
                if (!panel.activeSelf) f.Add("Resultado no muestra el panel");
                var esperados = new[] { Transiciones.Tipo.PanelEntra, Transiciones.Tipo.PanelSale, Transiciones.Tipo.EscenaSale, Transiciones.Tipo.Victoria, Transiciones.Tipo.Derrota };
                if (!vistos.SequenceEqual(esperados)) f.Add("Empezo aviso [" + string.Join(", ", vistos) + "] y se esperaba [" + string.Join(", ", esperados) + "]");
                if (Transiciones.SonidosPedidos - sonidos != esperados.Length) f.Add($"se pidieron {Transiciones.SonidosPedidos - sonidos} sonidos para {esperados.Length} transiciones");

                // El fundido real, paso a paso, con el juego en pausa: avanza con tiempo real y termina (no depende de timeScale).
                Transiciones.PasoFijo = 0.02f;
                foreach (bool entra in new[] { true, false })
                {
                    panel.SetActive(true);
                    termino = false; int pasos = 0; float previo = entra ? 0f : 1f; bool monotono = true;
                    var rutina = Transiciones.FundidoParaPrueba(panel, entra, () => termino = true);
                    var grupo = panel.GetComponent<CanvasGroup>();
                    while (rutina.MoveNext() && pasos < 200)
                    {
                        pasos++;
                        monotono &= entra ? grupo.alpha >= previo - 1e-4f : grupo.alpha <= previo + 1e-4f;
                        previo = grupo.alpha;
                    }
                    string que = entra ? "fundido de entrada" : "fundido de salida";
                    if (!termino) f.Add($"{que} con timeScale 0: no termina en 200 pasos");
                    if (pasos < 5 || pasos > 20) f.Add($"{que}: {pasos} pasos de 0,02 s para {Transiciones.Duracion:0.00} s");
                    if (!monotono) f.Add(que + ": el alfa va y viene");
                    if (entra && (grupo.alpha < 1f || !panel.activeSelf)) f.Add("fundido de entrada: no queda visible");
                    if (!entra && panel.activeSelf) f.Add("fundido de salida: el panel sigue encendido");
                }
            }
            finally
            {
                Transiciones.Empezo -= oyente; Time.timeScale = escala; Transiciones.Inmediatas = inmediatas; Transiciones.PasoFijo = paso;
                UnityEngine.Object.DestroyImmediate(panel);
            }
            // El codigo de las transiciones no usa tiempo escalado y su sonido no se calla con la pausa.
            string fuente = string.Join("\n", File.ReadAllLines("Assets/_Project/Scripts/UI/Transiciones.cs").Where(l => !l.TrimStart().StartsWith("//")));
            foreach (var prohibido in new[] { "Time.deltaTime", "new WaitForSeconds(", "Time.time " })
                if (fuente.Contains(prohibido)) f.Add("Transiciones usa tiempo escalado: " + prohibido);
            if (!fuente.Contains("ignoreListenerPause = true")) f.Add("el sonido de las transiciones no ignora la pausa del oyente");
            if (!File.ReadAllText("Assets/_Project/Scripts/UI/Carga/MinijuegoDeBoxeo.cs").Contains("ignoreListenerPause = true")) f.Add("el sonido del boxeador no ignora la pausa del oyente");
            // Victoria y derrota del panel comun (campaña, bandera, dominio, horda, libreta) avisan con su tipo.
            string fin = File.ReadAllText("Assets/_Project/Scripts/Presentation/GameOutcomeController.cs");
            if (!fin.Contains("Transiciones.Tipo.Victoria") || !fin.Contains("Transiciones.Tipo.Derrota")) f.Add("GameOutcomeController no avisa victoria y derrota a Transiciones");
            foreach (var (ruta, llamada) in new[] {
                ("Zombis/HudZombi.cs", "Transiciones.Resultado("), ("Zombis/Olas/HudDeOlas.cs", "Transiciones.Resultado("), ("Moba/HudMoba.cs", "Transiciones.Entrar("),
                ("Rts/RtsHud.cs", "Transiciones.Entrar("), ("Estandarte/HudDeBandera.cs", "Transiciones.Entrar("), ("Dominio/DominioHud.cs", "Transiciones.Entrar("),
                ("Secuencias/SecuenciaHud.cs", "Transiciones.Entrar(") })
                if (!File.ReadAllText("Assets/_Project/Scripts/" + ruta).Contains(llamada)) f.Add($"{ruta}: la pantalla de fin no entra por {llamada})");
            return f;
        }

        [Coherencia("TOT-CARGA-SONIDOS")]
        static List<string> CargaSonidos()
        {
            var f = new List<string>();
            var clips = new List<(string nombre, AudioClip clip)>
            {
                ("puño", SfxSintetico.BolsaPunio()), ("patada", SfxSintetico.BolsaPatada()),
                ("panel entra", SfxSintetico.TransicionDePanel(true)), ("panel sale", SfxSintetico.TransicionDePanel(false)),
                ("escena sale", SfxSintetico.TransicionDeEscena(false)), ("escena entra", SfxSintetico.TransicionDeEscena(true)),
                ("victoria", SfxSintetico.TransicionDeResultado(true)), ("derrota", SfxSintetico.TransicionDeResultado(false)),
            };
            var huellas = new HashSet<long>();
            foreach (var (nombre, clip) in clips)
            {
                if (clip == null) { f.Add(nombre + ": sin sonido"); continue; }
                var datos = new float[clip.samples * clip.channels];
                clip.GetData(datos, 0);
                float pico = 0f; double energia = 0.0; long huella = clip.samples;
                for (int i = 0; i < datos.Length; i++) { float a = Mathf.Abs(datos[i]); pico = Mathf.Max(pico, a); energia += a * a; if (i % 97 == 0) huella = unchecked(huella * 31 + Mathf.RoundToInt(datos[i] * 1000f)); }
                float rms = Mathf.Sqrt((float)(energia / Mathf.Max(1, datos.Length)));
                if (clip.length < 0.1f || clip.length > 1.5f) f.Add($"{nombre}: dura {clip.length:0.00} s (va de 0,1 a 1,5)");
                if (pico < 0.3f || pico > 1.0001f) f.Add($"{nombre}: pico {pico:0.00}");
                if (rms < 0.02f) f.Add($"{nombre}: casi mudo (rms {rms:0.000})");
                if (float.IsNaN(rms)) f.Add(nombre + ": muestras invalidas");
                if (!huellas.Add(huella)) f.Add(nombre + ": suena igual que otro");
                UnityEngine.Object.DestroyImmediate(clip);
            }
            // Cada tipo de transicion tiene su sonido.
            foreach (Transiciones.Tipo t in Enum.GetValues(typeof(Transiciones.Tipo)))
            {
                var clip = Transiciones.Clip(t);
                if (clip == null || clip.samples < 1000) f.Add($"transicion {t}: sin sonido");
            }
            return f;
        }
    }
}
