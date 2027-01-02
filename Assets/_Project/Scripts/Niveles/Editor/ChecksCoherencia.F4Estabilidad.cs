using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;
using SP.Historia;
using SP.Presentation;

namespace SP.EditorTools
{
    // Fase 4, area A (estabilidad y carga).
    public static partial class ChecksCoherencia
    {
        // A2: cada linea de cada escena de historia se ve entera, avanza, y la ultima cierra y avisa.
        [Coherencia("F4-A-TARJETAS")]
        static List<string> F4Tarjetas()
        {
            var f = new List<string>();
            var escenas = GuionDeCampana.Capitulos.SelectMany(c => new[] { (c, Momento.Antes), (c, Momento.Despues) }).ToList();
            foreach (FinalDeCampana x in System.Enum.GetValues(typeof(FinalDeCampana))) escenas.Add((GuionDeCampana.EscenaFinal(x), Momento.Despues));
            foreach (var (c, m) in escenas)
            {
                bool fin = false;
                var e = EscenaDeHistoria.Abrir(c, m, () => fin = true);
                int total = e.Total;
                e.Tick(1f, false, false);
                for (int i = 0; i < total && !e.Cerrada; i++)
                {
                    if (e.Indice != i) f.Add($"{c.Id}/{m}: esperaba la linea {i + 1} y muestra la {e.Indice + 1}");
                    e.IrA(i); Canvas.ForceUpdateCanvases();
                    foreach (var t in e.GetComponentsInChildren<Text>())
                        if (t.text.Length > 0 && t.cachedTextGenerator.characterCountVisible < t.text.Length) f.Add($"{c.Id}/{m} linea {i + 1}: «{t.name}» cortado");
                    e.Tick(0.02f, true, false);
                }
                if (!e.Cerrada || !fin || EscenaDeHistoria.Activa != null) { f.Add($"{c.Id}/{m}: no cierra al terminar"); if (!e.Cerrada) e.Cerrar(false); }
            }
            return f;
        }

        // A1/A2: si la escena de dialogos entra en medio de un cambio de escena, el velo negro tiene que correrse (tapaba los dialogos 20 s).
        [Coherencia("F4-A-VELO")]
        static List<string> F4Velo()
        {
            var f = new List<string>();
            var ruta = Path.Combine(Application.dataPath, "_Project/Scripts/");
            if (!File.ReadAllText(ruta + "Historia/EscenaDeHistoria.cs").Contains("Transiciones.Destapar();")) f.Add("la escena de dialogos no corre el velo");
            if (!File.ReadAllText(ruta + "UI/Transiciones.cs").Contains("!llego && !destapar")) f.Add("el velo no atiende el pedido de correrse");
            return f;
        }

        // A1: las miras no se pintan en el cuadro en que el jugador toma el control, y ninguna es mas grande de lo que se ve.
        [Coherencia("F4-A-MIRAS")]
        static List<string> F4Miras()
        {
            var f = new List<string>();
            foreach (var _ in SP.UI.MirillaView.PrecargarPorPasos()) { }
            var reloj = System.Diagnostics.Stopwatch.StartNew();
            foreach (SP.Combat.ReticleStyle e in System.Enum.GetValues(typeof(SP.Combat.ReticleStyle)))
            {
                var s = SP.UI.MirillaView.SpriteDe(e);
                if (s.texture.width != SP.UI.MirillaView.LadoDe(e) || s.texture.width > 1536) f.Add($"{e}: {s.texture.width} px");
                int tinta = s.texture.GetPixels32().Count(p => p.a > 128);
                if (tinta < 200) f.Add($"{e}: casi vacia ({tinta} px)");
            }
            if (!File.ReadAllText(Path.Combine(Application.dataPath, "_Project/Scripts/Presentation/PrecalentadoDeCombate.cs")).Contains("MirillaView.PrecargarPorPasos()")) f.Add("no se preparan durante la carga");
            return f;
        }

        // A1: cuando cae un obstaculo se mira solo su zona, no el mapa entero (el contador de aristas lo recorria todo en cada derrumbe).
        [Coherencia("F4-A-CAMINOS")]
        static List<string> F4Caminos()
        {
            var f = new List<string>();
            var g = new SP.Core.WaypointGraph();
            bool caido = false;
            bool Tapado(Vector3 p) => !caido && Mathf.Abs(p.x) < 3f && Mathf.Abs(p.z) < 3f;
            g.Build(new Vector3(-300f, 0f, -300f), new Vector3(300f, 0f, 300f), 1f, Tapado);
            int antes = g.EdgeCount;
            caido = true;
            g.Reevaluar(new Vector3(-4f, 0f, -4f), new Vector3(4f, 0f, 4f), Tapado);
            var reloj = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < 100; i++) g.Reevaluar(new Vector3(-4f, 0f, -4f), new Vector3(4f, 0f, 4f), Tapado);
            double porVez = reloj.Elapsed.TotalMilliseconds / 100.0;
            if (porVez > 2.0) f.Add($"reevaluar una zona de 8 m en un mapa de 600 m tarda {porVez:0.0} ms");
            int libre = new System.Func<int>(() => { var h = new SP.Core.WaypointGraph(); h.Build(new Vector3(-300f, 0f, -300f), new Vector3(300f, 0f, 300f), 1f, null); return h.EdgeCount; })();
            if (antes >= g.EdgeCount || g.EdgeCount != libre) f.Add($"aristas mal contadas: antes {antes}, despues {g.EdgeCount}, mapa libre {libre}");
            return f;
        }

        // A4: la carga se queda 2 s como minimo despues de activar la escena; con cuadros largos espera mas, pero nunca para siempre.
        [Coherencia("F4-A-CARGA-ENCIMA")]
        static List<string> F4CargaEncima()
        {
            var f = new List<string>();
            if (LoadingScreenController.SegundosEncima < 2f) f.Add("el minimo bajo de 2 s");
            if (LoadingScreenController.PuedeIrse(1.99f, 100)) f.Add("se va antes de los 2 s");
            if (!LoadingScreenController.PuedeIrse(2f, 5)) f.Add("con cuadros parejos no se va a los 2 s");
            if (LoadingScreenController.PuedeIrse(3f, 1)) f.Add("se va en medio de cuadros largos");
            if (!LoadingScreenController.PuedeIrse(LoadingScreenController.TopeEncima, 0) || LoadingScreenController.TopeDeTrabajo > 15f) f.Add("no tiene tope");
            // La cinematica espera a que el nivel termine de armarse, pero solo si la carga lo esta tapando.
            SP.Core.TrabajoDeArranque.Empezar();
            if (SP.Core.TrabajoDeArranque.Esperar) f.Add("sin la carga encima la cinematica no arrancaria");
            SP.Core.TrabajoDeArranque.Tapado = true;
            if (!SP.Core.TrabajoDeArranque.Esperar) f.Add("la cinematica arranca con el nivel a medio armar");
            SP.Core.TrabajoDeArranque.Terminar();
            if (SP.Core.TrabajoDeArranque.Esperar) f.Add("la cinematica se queda esperando");
            SP.Core.TrabajoDeArranque.Tapado = false;
            var go = new GameObject(LoadingScreenController.NombreEncima, typeof(Canvas));
            if (!SP.UI.HudGuardado.EsIntocable(go.GetComponent<Canvas>())) f.Add("una cinematica la apagaria");
            Object.DestroyImmediate(go);
            return f;
        }

        // A3: un binario de Unity al que git le cambio saltos de linea pierde bytes y tira "Unknown error occurred while loading". El encabezado
        // dice cuanto mide el archivo: tiene que coincidir.
        [Coherencia("F4-A-BINARIOS")]
        static List<string> F4Binarios()
        {
            var f = new List<string>();
            int vistos = 0;
            foreach (var ruta in Directory.GetFiles(Application.dataPath, "*.*", SearchOption.AllDirectories))
            {
                if (!(ruta.EndsWith(".asset") || ruta.EndsWith(".unity") || ruta.EndsWith(".prefab") || ruta.EndsWith(".mat"))) continue;
                var b = new byte[48];
                using (var a = File.OpenRead(ruta)) if (a.Read(b, 0, 48) < 48) continue;
                if (b[0] == '%' || b[8] != 0 || b[9] != 0 || b[10] != 0 || b[11] < 22 || b[11] > 40) continue;   // texto, o puntero de LFS
                long dice = 0; for (int i = 24; i < 32; i++) dice = dice << 8 | b[i];
                long mide = new FileInfo(ruta).Length; vistos++;
                if (dice != mide) f.Add($"{ruta.Substring(Application.dataPath.Length)}: dice {dice} bytes y mide {mide}");
            }
            if (vistos == 0) f.Add("no encontro ningun binario: la prueba no mide nada");
            return f;
        }

        // A3: el terreno lejano del Nivel 1 carga (estaba dañado) y se apaga en el navegador y en pantallas tactiles.
        [Coherencia("F4-A-FONDO")]
        static List<string> F4Fondo()
        {
            var f = new List<string>();
            if (FondoLejano.SeVe(true, false) || FondoLejano.SeVe(false, true) || !FondoLejano.SeVe(false, false)) f.Add("se apaga donde no corresponde");
            var escena = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/_Project/Scenes/SC_Gameplay.unity");
            if (FondoLejano.Aplicar(escena, false) != 1) f.Add("no encuentra el terreno lejano en el Nivel 1");
            var t = Object.FindObjectsByType<Terrain>(FindObjectsInactive.Include).FirstOrDefault(x => x.name == FondoLejano.Nombre);
            if (t == null || t.terrainData == null) f.Add("el terreno lejano no tiene datos");
            else { if (t.enabled) f.Add("no se apago"); if (t.terrainData.treeInstanceCount != 6000) f.Add($"tiene {t.terrainData.treeInstanceCount} arboles"); }
            UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
            return f;
        }

        // A3: los sonidos cortos de zombi se nivelan leyendo sus muestras: comprimidos en memoria tiraban un error de consola en cada gemido.
        [Coherencia("F4-A-SONIDOS")]
        static List<string> F4Sonidos()
        {
            var f = new List<string>();
            int n = 0;
            foreach (var carpeta in new[] { "gemido", "grito", "impacto", "muerte", "salto" })
                foreach (var c in Resources.LoadAll<AudioClip>("Audio/Zombis/" + carpeta)) { n++; if (!AudioDirector.SePuedeLeer(c)) f.Add($"{carpeta}/{c.name}: queda comprimido y no se puede leer"); }
            if (n == 0) f.Add("no encontro sonidos de zombi");
            var hecho = AudioClip.Create("f4", 64, 1, 22050, false);   // los sintetizados se siguen leyendo
            if (!AudioDirector.SePuedeLeer(hecho)) f.Add("un sonido hecho por codigo no se podria leer");
            Object.DestroyImmediate(hecho);
            return f;
        }

        // Operacion, Huir/2: si el punto de trabajo del blindado esta tapado, Kes va a otro lado libre, y pegada al casco siempre alcanza.
        [Coherencia("F4-A-REPARAR")]
        static List<string> F4Reparar()
        {
            var f = new List<string>();
            using var banco = new BancoDeEfectos();
            var t = banco.Tanque(Vector3.zero);
            var kes = banco.Soldado(SP.Combat.TeamId.Player, new Vector3(0f, 0f, 11f));
            var nada = new List<Vector3>();
            float Plana(Vector3 a, Vector3 b) { a.y = b.y = 0f; return Vector3.Distance(a, b); }
            for (int i = 0; i < 8; i++)
            {
                kes.transform.position = Quaternion.Euler(0f, i * 45f, 0f) * new Vector3(0f, 0.8f, 11f);
                if (!SP.Operacion.ReparacionDeTanque.ElegirPunto(t, kes, nada, out var libre) || Plana(libre, t.ClosestBoardingPoint(kes.transform.position)) > 0.01f) f.Add($"lado {i}: con el lugar libre no va al mas cercano");
                // El soldado que manejas, parado justo ahi.
                var yo = banco.Soldado(SP.Combat.TeamId.Player, new Vector3(libre.x, 0f, libre.z));
                if (!SP.Operacion.ReparacionDeTanque.ElegirPunto(t, kes, nada, out var otro)) f.Add($"lado {i}: con el lugar tapado no encuentra otro");
                else if (Plana(otro, yo.transform.position) < 0.9f) f.Add($"lado {i}: sigue yendo al lugar tapado");
                else if (!SP.Operacion.ReparacionDeTanque.Alcanza(t, otro)) f.Add($"lado {i}: desde el otro lugar no alcanza el tanque");
                // Y si tampoco avanza hacia ese, prueba uno distinto.
                if (!SP.Operacion.ReparacionDeTanque.ElegirPunto(t, kes, new List<Vector3> { otro }, out var tercero) || Plana(tercero, otro) < 0.8f) f.Add($"lado {i}: repite el lugar que ya fallo");
                yo.transform.position += Vector3.right * 500f;
            }
            if (SP.Operacion.ReparacionDeTanque.Alcanza(t, new Vector3(0f, 0.8f, 8f))) f.Add("alcanza desde 8 m");
            return f;
        }

        // A5: ningun atajo del juego lee Ctrl (el navegador se queda con Ctrl+W, Ctrl+A...). Quedan: borrar palabra al escribir un reporte de
        // bug (edicion de texto, no es un atajo del juego), el cartel de la herramienta de Unity y el dibujo generico de teclas.
        // Rts/ lo cambia el area F: al integrar su rama hay que sacar esa excepcion de aca.
        [Coherencia("F4-A-SIN-CTRL")]
        static List<string> F4SinCtrl()
        {
            var f = new List<string>();
            string[] salvo = { "ReporteDeBug.cs", "KeyCapView.cs", "KeyBindings.cs", "AyudaDebugger.cs", "TablaDeControles.cs", "TutorialUI.cs", "EntradaRts.cs" };
            // En el RTS el dueno del juego pidio Ctrl + clics como en Red Alert. Solo con el raton: con Ctrl no se lee ninguna letra.
            string rts = File.ReadAllText(Path.Combine(Application.dataPath, "_Project/Scripts/Rts/EntradaRts.cs"));
            if (!rts.Contains("if (ctrl) return;") || Regex.Matches(rts, @"(?<!!ctrl && )kb\.[wasd]Key").Count > 0) f.Add("EntradaRts.cs lee letras con Ctrl apretado: Ctrl+W cierra la pestana");
            var lee = new Regex(@"\b(left|right)?[cC]trlKey\b|Key\.(Left|Right)Ctrl|""[^""]*\bCtrl ?\+[^""]*""", RegexOptions.IgnoreCase);
            foreach (var ruta in Directory.GetFiles(Path.Combine(Application.dataPath, "_Project/Scripts"), "*.cs", SearchOption.AllDirectories))
            {
                string r = ruta.Replace('\\', '/');
                if (r.Contains("/Editor/") || salvo.Contains(Path.GetFileName(r))) continue;
                int n = 0;
                foreach (var linea in File.ReadLines(ruta)) { n++; if (!linea.TrimStart().StartsWith("//") && lee.IsMatch(linea.Split(new[] { " // " }, System.StringSplitOptions.None)[0])) f.Add($"{Path.GetFileName(r)}:{n} usa Ctrl"); }
            }
            var pagina = File.ReadAllText(Path.Combine(Application.dataPath, "../Tools/Web/ajustar_web.py"));
            foreach (var hace in new[] { "beforeunload", "navigator.keyboard.lock", "fullscreenchange", "protegerSalida();" }) if (!pagina.Contains(hace)) f.Add("la pagina web no tiene " + hace);
            return f;
        }
    }
}
