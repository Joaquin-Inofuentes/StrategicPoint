using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using SP.Core;
using SP.Metricas;
using SP.Presentation;
using SP.UI;

namespace SP.EditorTools
{
    // Fase 3 (sub42): la pausa unica de todo el juego. Estas comprobaciones corren sin entrar a Play, sobre el arbol real de la
    // pausa (el prefab Pausa/PausaComun, que es el que instancian los modos). Lo que necesita el juego en marcha (Esc de verdad
    // en cada escena) lo recorre ProbarPausaEnEscenas.
    public static partial class ChecksCoherencia
    {
        // Los cinco tamanos del pedido ("todo entra").
        static readonly (string nombre, int ancho, int alto)[] TamanosDePausa =
        {
            ("1280x720", 1280, 720), ("960x540", 960, 540), ("1920x1080", 1920, 1080), ("celular apaisado 844x390", 844, 390), ("celular vertical 390x844", 390, 844),
        };

        sealed class AnfitrionFalso : IAnfitrionDePausa
        {
            public bool Puede = true, Quiere, Red, Atras;
            public int Abiertas, Cerradas, Salidas, Reinicios, Interruptor;
            public string Salida = "VOLVER AL MENÚ";
            public bool PuedePausar => Puede;
            public bool QuiereElPuntero => Quiere;
            public bool EnRed => Red;
            public bool AtrasAntesDePausar() => Atras;
            public void AlCambiarLaPausa(bool abierta) { if (abierta) Abiertas++; else Cerradas++; }
            public void AccionesDePausa(List<AccionDePausa> lista)
            {
                lista.Add(new AccionDePausa("INTERRUPTOR: " + Interruptor, () => Interruptor++, false));
                lista.Add(new AccionDePausa("REINICIAR", () => Reinicios++));
                lista.Add(new AccionDePausa("OTRA COSA DEL MODO", () => { }));
            }
            public string RotuloDeSalida => Salida;
            public void Salir() => Salidas++;
        }

        // El arbol de la pausa comun en un lienzo de prueba (en el espacio del mundo, para poder darle el tamano que se quiera).
        sealed class PausaDePrueba : IDisposable
        {
            public readonly PauseController Pc;
            public readonly RectTransform Lienzo;
            public readonly AnfitrionFalso Anfitrion;
            public readonly List<(string evento, string motivo, bool abierta)> Eventos = new List<(string, string, bool)>();
            readonly bool inmediatas, audio;
            readonly CursorLockMode cursor; readonly bool cursorVisible;
            readonly IAnfitrionDePausa anfitrionPrevio;
            readonly MetricasBus.Oyente oyente;

            public PausaDePrueba(bool conAnfitrion)
            {
                inmediatas = Transiciones.Inmediatas; audio = AudioListener.pause; cursor = Cursor.lockState; cursorVisible = Cursor.visible;
                anfitrionPrevio = Pausa.Anfitrion;
                Transiciones.Inmediatas = true;
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(HeadlessTestRunner.RutaDelPrefabDePausa);
                if (prefab == null) throw new Exception("falta el prefab " + HeadlessTestRunner.RutaDelPrefabDePausa);
                var go = UnityEngine.Object.Instantiate(prefab);
                Pc = go.GetComponent<PauseController>();
                if (conAnfitrion) { Anfitrion = new AnfitrionFalso(); Pausa.Registrar(Anfitrion); }
                Pc.Preparar();
                var c = Pc.GetComponentInParent<Canvas>().rootCanvas;
                c.renderMode = RenderMode.WorldSpace;
                Lienzo = (RectTransform)c.transform;
                Lienzo.localScale = Vector3.one;
                Medir(960, 540);
                oyente = (evento, datos) =>
                {
                    string motivo = ""; bool abierta = false;
                    foreach (var d in datos) { if (d.clave == "motivo") motivo = Convert.ToString(d.valor); if (d.clave == "abierta") abierta = (bool)d.valor; }
                    Eventos.Add((evento, motivo, abierta));
                };
                MetricasBus.Publicado += oyente;
            }

            // Le da al lienzo el area que tendria en una pantalla de esos pixeles y acomoda la pausa para esa area.
            public Vector2 Medir(int anchoPx, int altoPx)
            {
                var area = PauseController.AreaPara(anchoPx, altoPx);
                Lienzo.sizeDelta = area;
                Canvas.ForceUpdateCanvases();
                Pc.AcomodarParaElArea(area);
                Canvas.ForceUpdateCanvases();
                return area;
            }

            public void Dispose()
            {
                MetricasBus.Publicado -= oyente;
                if (Pc != null && Pc.IsPaused) Pc.CerrarSinAvisar();
                if (Anfitrion != null) Pausa.Quitar(Anfitrion);
                if (anfitrionPrevio != null) Pausa.Registrar(anfitrionPrevio);
                if (Lienzo != null) UnityEngine.Object.DestroyImmediate(Lienzo.gameObject);
                Transiciones.Inmediatas = inmediatas; AudioListener.pause = audio; Cursor.lockState = cursor; Cursor.visible = cursorVisible;
                VigiaDePausa.JugadorRealDePrueba = null; VigiaDePausa.CapturadoDePrueba = null; VigiaDePausa.AlPedirCaptura = null; BotonDePausaTactil.Forzar = false;
                Time.timeScale = 1f;
            }
        }

        static bool Activo(GameObject go) => go != null && go.activeSelf;

        [Coherencia("TOT-PAUSA-ABRE la pausa comun frena el tiempo y el sonido, vuelve un paso atras y al cerrar deja todo como estaba")]
        static List<string> PausaAbreYFrena()
        {
            var f = new List<string>();
            using (var p = new PausaDePrueba(true))
            {
                var pc = p.Pc;
                if (!pc.TienePanelDePausa) { f.Add("el prefab no trae PausePanel"); return f; }
                Time.timeScale = 1f;
                pc.Abrir(Pausa.PorTecla);
                if (!pc.IsPaused || !Pausa.Abierta) f.Add("Abrir no deja la pausa abierta");
                if (Time.timeScale != 0f) f.Add("con la pausa abierta el tiempo sigue (timeScale " + Time.timeScale + ")");
                if (!AudioListener.pause) f.Add("con la pausa abierta el sonido sigue");
                if (!Activo(pc.PanelDePausa)) f.Add("no se ve el panel de pausa");
                if (p.Anfitrion.Abiertas != 1) f.Add("el modo no se entera de que se abrio la pausa");
                if (p.Eventos.Count != 1 || p.Eventos[0] != (EventosDeMetricas.Pausa, Pausa.PorTecla, true)) f.Add("no publica el evento pausa (tecla, abierta)");
                // Fase 4: CONTROLES paso a CONFIGURACIONES y REINICIAR es fijo en todas las pantallas.
                foreach (var n in new[] { "ContinueButton", "REINICIAR", "SettingsButton", "MenuButton" })
                    if (pc.PanelDePausa.transform.Find(n) == null || !pc.PanelDePausa.transform.Find(n).gameObject.activeSelf) f.Add("la pausa no muestra " + n);

                // Un paso atras por vez: configuraciones -> pausa -> partida.
                pc.OnSettingsClicked();
                if (!Activo(pc.PanelDeAjustes) || Activo(pc.PanelDePausa)) f.Add("CONFIGURACIONES no reemplaza al panel de pausa");
                if (!pc.IsPaused || Time.timeScale != 0f) f.Add("entrar a CONFIGURACIONES suelta la pausa");
                pc.OnSettingsBackClicked();
                if (Activo(pc.PanelDeAjustes) || !Activo(pc.PanelDePausa) || !pc.IsPaused) f.Add("volver de CONFIGURACIONES no deja la pausa a la vista");
                pc.OnControlsClicked();
                if (!Activo(pc.PanelDeControles) || Activo(pc.PanelDePausa)) f.Add("CONTROLES no reemplaza al panel de pausa");
                pc.OnControlsBackClicked();
                if (Activo(pc.PanelDeControles) || !pc.IsPaused || !Activo(pc.PanelDePausa)) f.Add("volver de CONTROLES no deja la pausa a la vista");
                pc.OnMenuClicked();
                if (!Activo(pc.PanelDeConfirmacion)) f.Add("VOLVER AL MENU no pide confirmacion");
                pc.OnConfirmExitNo();
                if (Activo(pc.PanelDeConfirmacion) || !Activo(pc.PanelDePausa) || p.Anfitrion.Salidas != 0) f.Add("cancelar la salida no vuelve a la pausa");

                pc.OnContinueClicked();
                if (pc.IsPaused || Pausa.Abierta) f.Add("CONTINUAR no cierra la pausa");
                if (Time.timeScale != 1f) f.Add("al cerrar el tiempo no vuelve a como estaba (timeScale " + Time.timeScale + ")");
                if (AudioListener.pause) f.Add("al cerrar el sonido queda en pausa");
                if (Activo(pc.PanelDePausa) || Activo(pc.PanelDeAjustes) || Activo(pc.PanelDeControles) || Activo(pc.PanelDeConfirmacion)) f.Add("al cerrar queda un panel a la vista");
                if (p.Anfitrion.Cerradas != 1) f.Add("el modo no se entera de que se cerro la pausa");
                if (p.Eventos.Count != 2 || p.Eventos[1] != (EventosDeMetricas.Pausa, Pausa.PorTecla, false)) f.Add("no publica el evento pausa (tecla, cerrada)");

                // La escala que habia se respeta (modo dios: mas rapido que 1).
                Time.timeScale = 2f;
                pc.Abrir(Pausa.PorBoton);
                pc.OnContinueClicked();
                if (Time.timeScale != 2f) f.Add("cerrar la pausa no devuelve la escala de tiempo previa (2 -> " + Time.timeScale + ")");
                Time.timeScale = 1f;
            }
            return f;
        }

        [Coherencia("TOT-PAUSA-ANFITRION cada modo suma sus botones, dice cuando se puede pausar y como se sale")]
        static List<string> PausaConAnfitrion()
        {
            var f = new List<string>();
            using (var p = new PausaDePrueba(true))
            {
                var pc = p.Pc; var a = p.Anfitrion;
                a.Puede = false;
                pc.Abrir(Pausa.PorTecla);
                if (pc.IsPaused) f.Add("se abre aunque el modo diga que no se puede pausar (final, cinematica)");
                a.Puede = true; a.Salida = "ABANDONAR MISIÓN";
                pc.Abrir(Pausa.PorTecla);
                if (!pc.IsPaused) { f.Add("no se abre"); return f; }
                var nombres = pc.BotonesDelAnfitrion.Select(b => b.name).ToArray();
                // Fase 4: la accion REINICIAR del modo va en el boton fijo; lo demas, en la fila de abajo.
                if (!nombres.SequenceEqual(new[] { "INTERRUPTOR: 0", "OTRA COSA DEL MODO" })) f.Add("los botones del modo no son los que el modo pidio: " + string.Join(", ", nombres));
                var salida = pc.PanelDePausa.transform.Find("MenuButton").GetComponentInChildren<Text>(true);
                // Fase 4: la columna dice lo mismo en todos los modos; el rotulo propio del modo queda en la confirmacion.
                if (salida.text != "VOLVER AL MENÚ") f.Add("el boton de salida no dice VOLVER AL MENU: " + salida.text);
                pc.OnMenuClicked();
                if (!pc.PanelDeConfirmacion.GetComponentsInChildren<Text>(true).Any(t => t.text == "ABANDONAR MISIÓN")) f.Add("la confirmacion no lleva el rotulo del modo");
                pc.OnConfirmExitNo();

                // Un interruptor del modo no cierra la pausa y rearma su rotulo.
                pc.BotonesDelAnfitrion[0].onClick.Invoke();
                if (!pc.IsPaused || a.Interruptor != 1) f.Add("el interruptor del modo cierra la pausa o no se ejecuta");
                if (pc.BotonesDelAnfitrion.Count != 2 || pc.BotonesDelAnfitrion[0].name != "INTERRUPTOR: 1") f.Add("el interruptor del modo no actualiza su rotulo");
                // REINICIAR cierra la pausa y ejecuta.
                pc.BotonReiniciar.onClick.Invoke();
                if (pc.IsPaused || a.Reinicios != 1 || Time.timeScale != 1f) f.Add("REINICIAR no cierra la pausa antes de ejecutar");

                // La salida es la del modo, tras confirmar.
                pc.Abrir(Pausa.PorTecla);
                pc.OnMenuClicked();
                pc.OnConfirmExitYes();
                if (a.Salidas != 1) f.Add("confirmar la salida no llama a la salida del modo");
                if (pc.IsPaused || Time.timeScale != 1f || AudioListener.pause) f.Add("salir deja el juego frenado o mudo");

                // En red la pausa de uno no calla la partida de todos.
                a.Red = true;
                pc.Abrir(Pausa.PorTecla);
                if (!pc.IsPaused || AudioListener.pause) f.Add("en red la pausa calla el sonido de la partida");
                pc.OnContinueClicked();
                a.Red = false;

                // El modo que se va con la pausa abierta no deja el reloj clavado.
                pc.Abrir(Pausa.PorTecla);
                Pausa.Quitar(a);
                if (pc.IsPaused || Time.timeScale != 1f || AudioListener.pause || Pausa.Anfitrion != null) f.Add("quitar el modo con la pausa abierta deja el juego frenado");
            }
            return f;
        }

        [Coherencia("TOT-PAUSA-PUNTERO perder la captura del mouse o el foco abre la pausa; soltarlo a proposito y los recorridos automaticos no")]
        static List<string> PausaPorPuntero()
        {
            var f = new List<string>();
            // La regla sola.
            if (!VigiaDePausa.PerdioElPuntero(true, false, true, false, true)) f.Add("regla: capturado -> suelto con el juego queriendolo no pausa");
            if (VigiaDePausa.PerdioElPuntero(true, false, false, false, true)) f.Add("regla: pausa cuando el juego solto el puntero a proposito");
            if (VigiaDePausa.PerdioElPuntero(false, false, true, false, true)) f.Add("regla: pausa sin haber tenido nunca el puntero");
            if (VigiaDePausa.PerdioElPuntero(true, false, true, false, false)) f.Add("regla: pausa sin una persona jugando (recorrido automatico)");
            if (VigiaDePausa.PerdioElPuntero(true, false, true, true, true)) f.Add("regla: pausa dos veces");
            if (!VigiaDePausa.PerdioElFoco(true, false, false, true)) f.Add("regla: perder el foco no pausa");
            if (VigiaDePausa.PerdioElFoco(false, false, false, true)) f.Add("regla: pausa una ventana que nunca tuvo foco");
            if (VigiaDePausa.PerdioElFoco(true, false, false, false)) f.Add("regla: perder el foco pausa un recorrido automatico");
            // En el Editor por lotes (donde corren tutoriales, tipos y campana) nunca hay una persona.
            if (VigiaDePausa.JugadorReal) f.Add("el vigia cree que hay una persona jugando en una corrida automatica");

            using (var p = new PausaDePrueba(true))
            {
                var pc = p.Pc; var a = p.Anfitrion;
                bool capturado = false;
                VigiaDePausa.CapturadoDePrueba = () => capturado;
                var pedidos = new List<bool>();
                VigiaDePausa.AlPedirCaptura = pedidos.Add;

                // Corrida automatica: aunque el puntero "se pierda", nada.
                a.Quiere = true; capturado = true; pc.VigilarAhora(); capturado = false; pc.VigilarAhora();
                if (pc.IsPaused) f.Add("un recorrido automatico (sin persona) se pausa al perder el puntero");

                VigiaDePausa.JugadorRealDePrueba = true;
                // El navegador suelta el puntero (Esc) mientras el juego lo queria.
                capturado = true; pc.VigilarAhora();
                if (pc.IsPaused) f.Add("se pausa con el puntero capturado");
                capturado = false; pc.VigilarAhora();
                if (!pc.IsPaused) f.Add("perder la captura del mouse no abre la pausa");
                else if (Pausa.UltimoMotivo != Pausa.PorPuntero || p.Eventos.Count == 0 || p.Eventos[p.Eventos.Count - 1] != (EventosDeMetricas.Pausa, Pausa.PorPuntero, true)) f.Add("la pausa por puntero no lleva el motivo 'puntero'");
                if (Time.timeScale != 0f) f.Add("la pausa por puntero no frena el tiempo");
                // Con la pausa abierta el puntero queda libre y nadie lo vuelve a capturar: si algo lo captura (en Chromium, un
                // clic sobre el lienzo lo recapturaba con el menu abierto), la pausa lo suelta en ese mismo cuadro.
                if (pedidos.Count != 1 || pedidos[0]) f.Add("al abrirse por puntero la pausa no deja el puntero libre (" + string.Join(",", pedidos) + ")");
                for (int cuadro = 0; cuadro < 5; cuadro++) pc.SostenerPunteroLibre();
                capturado = true;   // el navegador lo recaptura con un clic fuera de los botones
                pc.VigilarAhora(); pc.SostenerPunteroLibre();
                if (!pc.IsPaused) f.Add("recapturar el puntero con la pausa abierta la cierra");
                if (pedidos.Count < 2 || pedidos.Contains(true)) f.Add("con la pausa abierta y el puntero recapturado, la pausa no lo vuelve a soltar (" + string.Join(",", pedidos) + ")");
                capturado = false;
                pedidos.Clear(); pedidos.Add(false);
                pc.OnContinueClicked();
                // Al continuar se vuelve a pedir la captura; mientras el navegador no la conceda no hay nada que perder.
                // (En el Editor por lotes no hay ventana y Cursor.lockState no se sostiene: se mira el pedido que hace la pausa.)
                if (!pedidos.SequenceEqual(new[] { false, true })) f.Add("la pausa no suelta el puntero al abrirse y lo vuelve a pedir al CONTINUAR en un modo que juega con el capturado (" + string.Join(",", pedidos) + ")");
                pc.VigilarAhora();
                if (pc.IsPaused) f.Add("se vuelve a pausar sola apenas se continua");

                // El juego lo suelta a proposito (menu propio, muerte, fin de partida): su estado ya no lo quiere.
                capturado = true; pc.VigilarAhora();
                a.Quiere = false; capturado = false; pc.VigilarAhora();
                if (pc.IsPaused) f.Add("soltar el puntero a proposito abre la pausa");
                // Y cuando no se puede pausar (pantalla de fin), tampoco.
                a.Quiere = true; capturado = true; pc.VigilarAhora();
                a.Puede = false; capturado = false; pc.VigilarAhora();
                if (pc.IsPaused) f.Add("perder el puntero pausa encima de una pantalla donde no se puede pausar");
            }
            return f;
        }

        [Coherencia("TOT-PAUSA-TACTIL el boton PAUSA tactil se ve en partida, abre la pausa y entra en los cinco tamanos")]
        static List<string> PausaTactil()
        {
            var f = new List<string>();
            if (!BotonDePausaTactil.DebeVerse(true, false, true)) f.Add("regla: con pantalla tactil y partida en curso no se ve");
            if (BotonDePausaTactil.DebeVerse(false, false, true)) f.Add("regla: se ve sin pantalla tactil");
            if (BotonDePausaTactil.DebeVerse(true, true, true)) f.Add("regla: se duplica con el boton de la capa tactil del soldado");
            if (BotonDePausaTactil.DebeVerse(true, false, false)) f.Add("regla: se ve cuando no se puede pausar");
            using (var p = new PausaDePrueba(true))
            {
                var pc = p.Pc;
                var boton = BotonDePausaTactil.Crear(pc);
                boton.Refrescar();
                if (boton.Visible) f.Add("el boton tactil se ve sin pantalla tactil");
                BotonDePausaTactil.Forzar = true;
                foreach (var t in TamanosDePausa)
                {
                    var area = p.Medir(t.ancho, t.alto);
                    boton.Refrescar();
                    Canvas.ForceUpdateCanvases();
                    if (!boton.Visible) { f.Add(t.nombre + ": el boton tactil no se ve en partida"); continue; }
                    var caja = CajaEnElLienzo(p.Lienzo, boton.Rect);
                    if (!Dentro(caja, area, 0.5f)) f.Add($"{t.nombre}: el boton tactil se sale de la pantalla ({caja})");
                    float px = BotonDePausaTactil.Lado * Mathf.Min(t.ancho / PauseController.ReferenciaPara(t.ancho, t.alto).x, t.alto / PauseController.ReferenciaPara(t.ancho, t.alto).y);
                    if (px < 40f) f.Add($"{t.nombre}: el boton tactil mide {px:0} px (minimo 40 para un dedo)");
                }
                p.Medir(960, 540);
                p.Anfitrion.Puede = false; boton.Refrescar();
                if (boton.Visible) f.Add("el boton tactil se ve donde no se puede pausar");
                p.Anfitrion.Puede = true; boton.Refrescar();
                boton.Boton.onClick.Invoke();
                if (!pc.IsPaused || Time.timeScale != 0f) f.Add("tocar el boton tactil no abre la pausa");
                else if (Pausa.UltimoMotivo != Pausa.PorBoton) f.Add("la pausa del boton tactil no lleva el motivo 'boton'");
                boton.Refrescar();
                if (boton.Visible) f.Add("el boton tactil sigue a la vista con la pausa abierta");
                pc.OnContinueClicked();
            }
            return f;
        }

        [Coherencia("TOT-PAUSA-ESTADISTICAS configuraciones trae el interruptor de estadisticas anonimas con su aviso y escribe el consentimiento")]
        static List<string> PausaEstadisticas()
        {
            var f = new List<string>();
            bool habia = PlayerPrefs.HasKey(ConsentimientoDeMetricas.Clave); int previo = PlayerPrefs.GetInt(ConsentimientoDeMetricas.Clave, 1);
            using (var p = new PausaDePrueba(false))
            {
                try
                {
                    var pc = p.Pc;
                    ConsentimientoDeMetricas.Activo = true;
                    pc.OnSettingsClicked();
                    var panel = pc.PanelDeAjustes;
                    if (!Activo(panel)) { f.Add("CONFIGURACIONES no abre (es la entrada del menu inicial: PauseController.OnSettingsClicked)"); return f; }
                    var t = PanelAjustesExtra.InterruptorDeEstadisticas(panel.transform);
                    if (t == null) { f.Add("configuraciones no trae el interruptor de estadisticas"); return f; }
                    var rotulo = t.GetComponentsInChildren<Text>(true).FirstOrDefault(x => x.text == ConsentimientoDeMetricas.Rotulo);
                    if (rotulo == null) f.Add("el interruptor no lleva el rotulo " + ConsentimientoDeMetricas.Rotulo);
                    var aviso = BuscarHijo.Ruta(panel.transform, PanelAjustesExtra.AvisoDeEstadisticas);
                    var textoDelAviso = aviso != null ? aviso.GetComponent<Text>() : null;
                    if (textoDelAviso == null || textoDelAviso.text != ConsentimientoDeMetricas.Aviso || !aviso.gameObject.activeInHierarchy) f.Add("el aviso de estadisticas no esta al lado del interruptor");
                    if (!t.isOn) f.Add("el interruptor no muestra el consentimiento guardado (encendido)");
                    int cambios = 0; bool ultimo = true;
                    Action<bool> oyente = v => { cambios++; ultimo = v; };
                    ConsentimientoDeMetricas.Cambio += oyente;
                    t.isOn = false;
                    if (ConsentimientoDeMetricas.Activo || PlayerPrefs.GetInt(ConsentimientoDeMetricas.Clave, 1) != 0) f.Add("apagar el interruptor no apaga el consentimiento guardado");
                    t.isOn = true;
                    if (!ConsentimientoDeMetricas.Activo) f.Add("encender el interruptor no enciende el consentimiento");
                    ConsentimientoDeMetricas.Cambio -= oyente;
                    if (cambios != 2 || !ultimo) f.Add("el interruptor no avisa el cambio (lo necesita el proxy de metricas)");
                    // Cambiado desde otra pantalla: al refrescar, el interruptor lo muestra.
                    ConsentimientoDeMetricas.Activo = false;
                    PanelAjustesExtra.Refrescar(panel.transform);
                    if (t.isOn) f.Add("el interruptor no refleja un cambio hecho desde otra pantalla");
                    pc.OnSettingsBackClicked();
                    if (Activo(panel)) f.Add("VOLVER no cierra configuraciones");
                }
                finally
                {
                    if (habia) PlayerPrefs.SetInt(ConsentimientoDeMetricas.Clave, previo); else PlayerPrefs.DeleteKey(ConsentimientoDeMetricas.Clave);
                    PlayerPrefs.Save();
                }
            }
            return f;
        }

        public const string InformeDeTamanos = "Logs/pausa_tamanos.tsv";

        [Coherencia("TOT-PAUSA-TODO-ENTRA la pausa, configuraciones, controles y la confirmacion entran sin recortes ni encimados en los cinco tamanos")]
        static List<string> PausaTodoEntra()
        {
            var f = new List<string>();
            var informe = new System.Text.StringBuilder("tamano\tarea_del_lienzo\tpx_por_unidad\tpanel\tescala\tletra_mas_chica_px\tresultado\n");
            using (var p = new PausaDePrueba(true))
            {
                var pc = p.Pc;
                foreach (var t in TamanosDePausa)
                {
                    var r = PauseController.ReferenciaPara(t.ancho, t.alto);
                    float pxPorUnidad = Mathf.Min(t.ancho / r.x, t.alto / r.y);

                    // 1) el menu de pausa con los botones de un modo (la columna mas larga: siete botones)
                    Time.timeScale = 1f;
                    pc.Abrir(Pausa.PorTecla);
                    var area = p.Medir(t.ancho, t.alto);
                    var fallasDeColumna = RevisarColumna(p.Lienzo, pc.PanelDePausa, area);
                    foreach (var x in fallasDeColumna) f.Add($"{t.nombre}: pausa: {x}");
                    Anotar(informe, t.nombre, area, pxPorUnidad, "pausa", 1f, LetraMasChica(pc.PanelDePausa) * pxPorUnidad, fallasDeColumna.Count);

                    // 2) configuraciones (el mismo panel desde la pantalla inicial y desde la pausa)
                    pc.OnSettingsClicked();
                    area = p.Medir(t.ancho, t.alto);
                    var layout = LayoutDeAjustes.Asegurar(pc.PanelDeAjustes);
                    layout.Aplicar(area);
                    Canvas.ForceUpdateCanvases();
                    var problemas = LayoutDeAjustes.Diagnosticar(pc.PanelDeAjustes, area);
                    foreach (var x in problemas) f.Add($"{t.nombre}: configuraciones: {x}");
                    Anotar(informe, t.nombre, area, pxPorUnidad, "configuraciones", layout.Ultimo.Escala, LetraMasChica(pc.PanelDeAjustes) * layout.Ultimo.Escala * pxPorUnidad, problemas.Count);
                    if (PanelAjustesExtra.InterruptorDeEstadisticas(pc.PanelDeAjustes.transform) == null) f.Add($"{t.nombre}: configuraciones sin interruptor de estadisticas");
                    pc.OnSettingsBackClicked();

                    // 3) controles
                    pc.OnControlsClicked();
                    area = p.Medir(t.ancho, t.alto);
                    int antes = f.Count;
                    RevisarPanelEntero(f, t.nombre + ": controles", p.Lienzo, pc.PanelDeControles, area);
                    Anotar(informe, t.nombre, area, pxPorUnidad, "controles", pc.PanelDeControles.transform.localScale.x, 0f, f.Count - antes);
                    pc.OnControlsBackClicked();

                    // 4) confirmacion de salida
                    pc.OnMenuClicked();
                    area = p.Medir(t.ancho, t.alto);
                    antes = f.Count;
                    RevisarPanelEntero(f, t.nombre + ": confirmar salida", p.Lienzo, pc.PanelDeConfirmacion, area);
                    var no = pc.PanelDeConfirmacion.transform.Find("NoButton") as RectTransform; var si = pc.PanelDeConfirmacion.transform.Find("YesButton") as RectTransform;
                    if (no != null && si != null && CajaEnElLienzo(p.Lienzo, no).Overlaps(CajaEnElLienzo(p.Lienzo, si))) f.Add($"{t.nombre}: confirmar salida: los dos botones se pisan");
                    Anotar(informe, t.nombre, area, pxPorUnidad, "confirmar salida", pc.PanelDeConfirmacion.transform.localScale.x, LetraMasChica(pc.PanelDeConfirmacion) * pc.PanelDeConfirmacion.transform.localScale.x * pxPorUnidad, f.Count - antes);
                    pc.OnConfirmExitNo();
                    pc.OnContinueClicked();
                }
            }
            // Sin modo anfitrion (campana): en vertical la columna se reparte y al volver a apaisado queda EXACTAMENTE como estaba
            // (lo encontre en una captura: quedaba con el reparto del vertical).
            using (var p = new PausaDePrueba(false))
            {
                var pc = p.Pc;
                pc.Abrir(Pausa.PorTecla);
                p.Medir(960, 540);
                // Correcciones pedidas tras mirar las capturas: tilde en la salida, nada del juego legible detras del menu y
                // ningun boton de desarrollo en la pausa del jugador.
                var salidaDeCampana = pc.PanelDePausa.transform.Find("MenuButton").GetComponentInChildren<Text>(true).text;
                if (salidaDeCampana != "VOLVER AL MENÚ") f.Add("el boton de salida de la pausa dice '" + salidaDeCampana + "' (va con tilde)");
                if (PauseController.OpacidadDelVelo < 0.9f) f.Add("el velo de la pausa deja leer el juego detras del menu (" + PauseController.OpacidadDelVelo + ")");
                foreach (var b in pc.PanelDePausa.GetComponentsInChildren<Button>(true))
                    if (b.GetComponentsInChildren<Text>(true).Any(t => t.text.Contains("VFX"))) f.Add("la pausa del jugador muestra el boton de desarrollo '" + b.name + "'");
                var antes = pc.PanelDePausa.transform.Cast<Transform>().OfType<RectTransform>().ToDictionary(r => r, r => (r.anchoredPosition, r.sizeDelta));
                var vertical = p.Medir(390, 844);
                foreach (var x in RevisarColumna(p.Lienzo, pc.PanelDePausa, vertical)) f.Add("campana en vertical: pausa: " + x);
                p.Medir(960, 540);
                foreach (var par in antes)
                    if ((par.Key.anchoredPosition - par.Value.anchoredPosition).sqrMagnitude > 0.01f || (par.Key.sizeDelta - par.Value.sizeDelta).sqrMagnitude > 0.01f)
                        f.Add($"al volver de vertical a apaisado '{par.Key.name}' no queda donde estaba");
                pc.OnContinueClicked();
            }
            Directory.CreateDirectory("Logs");
            File.WriteAllText(InformeDeTamanos, informe.ToString());
            return f;
        }

        static void Anotar(System.Text.StringBuilder s, string tamano, Vector2 area, float pxPorUnidad, string panel, float escala, float letraPx, int fallas)
            => s.Append(tamano).Append('\t').Append($"{area.x:0}x{area.y:0}").Append('\t').Append(pxPorUnidad.ToString("0.00")).Append('\t').Append(panel).Append('\t')
                .Append(escala.ToString("0.00")).Append('\t').Append(letraPx.ToString("0.0")).Append('\t').Append(fallas == 0 ? "entra" : fallas + " fallas").Append('\n');

        static float LetraMasChica(GameObject panel)
        {
            float menor = float.MaxValue;
            foreach (var t in panel.GetComponentsInChildren<Text>(false))
                if (!string.IsNullOrWhiteSpace(t.text)) menor = Mathf.Min(menor, t.resizeTextForBestFit ? Mathf.Min(t.fontSize, Mathf.Max(t.resizeTextMinSize, 1)) : t.fontSize);
            return menor == float.MaxValue ? 0f : menor;
        }

        static Rect CajaEnElLienzo(RectTransform lienzo, RectTransform rt)
        {
            var c = new Vector3[4];
            rt.GetWorldCorners(c);
            var a = (Vector2)lienzo.InverseTransformPoint(c[0]); var b = (Vector2)lienzo.InverseTransformPoint(c[2]);
            return Rect.MinMaxRect(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y));
        }

        // El lienzo de prueba tiene el pivote en el centro: el area util va de -area/2 a +area/2.
        static bool Dentro(Rect caja, Vector2 area, float tolerancia)
            => caja.xMin >= -area.x * 0.5f - tolerancia && caja.xMax <= area.x * 0.5f + tolerancia && caja.yMin >= -area.y * 0.5f - tolerancia && caja.yMax <= area.y * 0.5f + tolerancia;

        // Titulo y botones de la pausa: todos dentro del area y ninguno encima de otro.
        static List<string> RevisarColumna(RectTransform lienzo, GameObject panel, Vector2 area)
        {
            var f = new List<string>();
            var cajas = new List<(string nombre, Rect caja)>();
            foreach (Transform h in panel.transform)
            {
                if (!h.gameObject.activeSelf) continue;
                var texto = h.GetComponent<Text>();
                if (h.GetComponent<Button>() == null && (texto == null || string.IsNullOrWhiteSpace(texto.text))) continue;
                cajas.Add((h.name, CajaEnElLienzo(lienzo, (RectTransform)h)));
            }
            if (cajas.Count(c => c.nombre != "Title") < 4) f.Add("faltan botones (" + cajas.Count + ")");
            for (int i = 0; i < cajas.Count; i++)
            {
                if (!Dentro(cajas[i].caja, area, 0.5f)) f.Add($"'{cajas[i].nombre}' se sale de la pantalla ({cajas[i].caja})");
                for (int j = i + 1; j < cajas.Count; j++)
                    if (cajas[i].caja.Overlaps(cajas[j].caja)) f.Add($"'{cajas[i].nombre}' se pisa con '{cajas[j].nombre}'");
            }
            foreach (var b in panel.GetComponentsInChildren<Button>(false))
            {
                var c = CajaEnElLienzo(lienzo, (RectTransform)b.transform);
                if (c.height < 30f) f.Add($"el boton '{b.name}' queda de {c.height:0} de alto");
            }
            return f;
        }

        // Un dialogo de tamano fijo: su tarjeta entera tiene que caber en el area.
        static void RevisarPanelEntero(List<string> f, string donde, RectTransform lienzo, GameObject panel, Vector2 area)
        {
            if (!Activo(panel)) { f.Add(donde + ": no se abre"); return; }
            var caja = CajaEnElLienzo(lienzo, (RectTransform)panel.transform);
            if (!Dentro(caja, area, 0.5f)) f.Add($"{donde}: la tarjeta ({caja.width:0}x{caja.height:0}) se sale del area ({area.x:0}x{area.y:0})");
        }

        [Coherencia("TOT-PAUSA-UNICA ningun modo lee Esc para pausar por su cuenta: todos se registran en la pausa comun")]
        static List<string> PausaUnica()
        {
            const string S = "Assets/_Project/Scripts/";
            var f = new List<string>();
            // Los modos que antes tenian su propia pausa (o ninguna): ahora son anfitriones de la comun.
            var modos = new[] { "Zombis/JuegoZombi.cs", "Zombis/Olas/JuegoDeOlas.cs", "Moba/JuegoMoba.cs", "Rts/RtsControles.cs", "Secuencias/Secuencia.cs", "Ambiente/Demo/NivelAmbiente.cs" };
            foreach (var m in modos)
            {
                string texto = File.ReadAllText(S + m);
                if (!texto.Contains("IAnfitrionDePausa")) f.Add(m + ": no es anfitrion de la pausa comun");
                if (!texto.Contains("Pausa.Registrar(this)")) f.Add(m + ": no se registra en la pausa comun");
                if (!texto.Contains("Pausa.Quitar(this)")) f.Add(m + ": no se quita de la pausa comun al destruirse");
                if (texto.Contains("escapeKey")) f.Add(m + ": sigue leyendo Esc por su cuenta");
                if (texto.Contains("AudioListener.pause = si") || texto.Contains("PedirEscala(si ?")) f.Add(m + ": sigue frenando el tiempo o el sonido por su cuenta");
            }
            // El prefab comun es el mismo arbol que arman las escenas (mismos paneles y botones).
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(HeadlessTestRunner.RutaDelPrefabDePausa);
            if (prefab == null) { f.Add("falta el prefab " + HeadlessTestRunner.RutaDelPrefabDePausa); return f; }
            if (prefab.GetComponent<PauseController>() == null) f.Add("el prefab comun no tiene PauseController");
            var suelta = HeadlessTestRunner.ArmarPausaSuelta();
            try
            {
                var esperado = Rutas(suelta.transform.Find("PauseController"));
                var real = Rutas(prefab.transform);
                foreach (var r in esperado.Except(real).Take(5)) f.Add("al prefab comun le falta '" + r + "' (regenerarlo: HeadlessTestRunner.GenerarPrefabDePausa)");
                foreach (var r in real.Except(esperado).Take(5)) f.Add("al prefab comun le sobra '" + r + "' (regenerarlo: HeadlessTestRunner.GenerarPrefabDePausa)");
            }
            finally { UnityEngine.Object.DestroyImmediate(suelta); }
            // La entrada que usa el menu inicial para CONFIGURACIONES sigue en pie.
            if (typeof(PauseController).GetMethod("OnSettingsClicked", Type.EmptyTypes) == null) f.Add("falta PauseController.OnSettingsClicked (entrada de CONFIGURACIONES del menu inicial)");
            if (typeof(MainMenuController).GetMethod("OnConfiguracionesClicked", Type.EmptyTypes) == null) f.Add("falta MainMenuController.OnConfiguracionesClicked");
            return f;
        }

        static HashSet<string> Rutas(Transform raiz)
        {
            var s = new HashSet<string>();
            void Bajar(Transform t, string ruta)
            {
                foreach (Transform h in t) { string r = ruta + "/" + h.name; s.Add(r); Bajar(h, r); }
            }
            Bajar(raiz, "");
            return s;
        }
    }
}
