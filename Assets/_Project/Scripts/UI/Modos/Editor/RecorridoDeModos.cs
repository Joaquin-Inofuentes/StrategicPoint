using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using SP.Presentation;
using SP.UI.Modos;

namespace SP.EditorTools
{
    // Recorre de verdad (Play Mode) cada tarjeta de MODOS: la elige con "Enter", entra al modo, abre la pausa con ESC y vuelve al
    // menu con el boton del propio modo. De paso saca las fotos. Resultado en Temp/modos_recorrido.txt.
    //   XVFB=1 Tools/Linux/unity_cola.sh modos -executeMethod SP.EditorTools.RecorridoDeModos.Correr -salida <carpeta> [-antes] [-solo moba,rts]
    // (SIN -quit: sale solo).
    public static class RecorridoDeModos
    {
        const string Clave = "sp_recorrido_modos";
        const string Resultado = "Temp/modos_recorrido.txt";
        static readonly (int w, int h)[] Res = { (960, 540), (1920, 1080) };

        static IEnumerator rutina;
        static string salida;
        static bool antes, finales;
        static string[] solo;
        static float limite;
        static int fallas;
        static readonly List<string> marcasPrevias = new List<string>();
        static readonly List<string> informe = new List<string>();
        static Camera camaraUi;
        static RenderTexture rtMundo, rtUi;
        static RawImage fondoMundo;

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

        static void Paso()
        {
            if (!EditorApplication.isPlaying) return;
            if (rutina == null)
            {
                salida = Arg("-salida") ?? "Logs/modos";
                antes = Environment.GetCommandLineArgs().Contains("-antes");
                solo = Arg("-solo")?.Split(',');
                finales = Environment.GetCommandLineArgs().Contains("-finales");
                Directory.CreateDirectory(salida);
                Application.runInBackground = true;
                InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                EstiloDeModo.Apagado = antes;
                limite = Time.realtimeSinceStartup + 1500f;
                rutina = Aplanar(Todo());
            }
            EditorApplication.QueuePlayerLoopUpdate();
            bool sigue;
            try { sigue = rutina.MoveNext() && Time.realtimeSinceStartup < limite; }
            catch (Exception e) { Anotar(false, "excepcion: " + e); sigue = false; }
            if (sigue) return;
            if (Time.realtimeSinceStartup >= limite) Anotar(false, "se acabo el tiempo");
            informe.Insert(0, (fallas == 0 ? "OK" : "FALLO") + $" {fallas} fallas");
            Directory.CreateDirectory("Temp");
            File.WriteAllLines(Resultado, informe);
            SessionState.SetBool(Clave, false);
            foreach (var modo in CatalogoDeModos.Todos) { PlayerPrefs.DeleteKey(CatalogoDeModos.PrefAbierto + modo.Id); PlayerPrefs.DeleteKey(CatalogoDeModos.PrefGanado + modo.Id); }
            foreach (var clave in marcasPrevias) PlayerPrefs.SetInt(clave, 1);
            PlayerPrefs.Save();
            EstiloDeModo.Apagado = false;
            EditorApplication.update -= Paso;
            EditorApplication.Exit(fallas == 0 ? 0 : 1);
        }

        static void Anotar(bool bien, string texto)
        {
            if (!bien) fallas++;
            var linea = (bien ? "OK    " : "FALLA ") + texto;
            informe.Add(linea);
            Debug.Log("[Recorrido] " + linea);
        }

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

        static IEnumerator Cuadros(int n) { int meta = Time.frameCount + n; while (Time.frameCount < meta) yield return null; }
        static IEnumerator Segundos(float s) { float t = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < t) yield return null; }

        static IEnumerator Esperar(Func<bool> listo, float tope)
        {
            float t = Time.realtimeSinceStartup + tope;
            while (!listo() && Time.realtimeSinceStartup < t) yield return null;
        }

        static string Escena => SceneManager.GetActiveScene().name;

        static IEnumerator AlMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("SC_MainMenu");
            yield return Cuadros(3);
            yield return Segundos(1.5f);
        }

        static Transform Lienzo() => UnityEngine.Object.FindFirstObjectByType<MainMenuController>().transform.parent;

        static IEnumerator Todo()
        {
            yield return Cuadros(10);
            // Las marcas NUEVO y COMPLETADO se guardan en PlayerPrefs: se empieza sin ellas para verlas y al final se reponen.
            foreach (var modo in CatalogoDeModos.Todos)
            {
                foreach (var clave in new[] { CatalogoDeModos.PrefAbierto + modo.Id, CatalogoDeModos.PrefGanado + modo.Id })
                {
                    if (PlayerPrefs.HasKey(clave)) marcasPrevias.Add(clave);
                    PlayerPrefs.DeleteKey(clave);
                }
            }
            yield return AlMenu();
            var lienzo = Lienzo();
            if (antes)
            {
                // Menu de antes: sin MODOS y con los botones sueltos a la vista.
                lienzo.Find(PantallaDeModos.NombreDelBoton).gameObject.SetActive(false);
                lienzo.GetComponent<RecogedorDeBotones>().enabled = false;
                foreach (var g in lienzo.GetComponentsInChildren<CanvasGroup>())
                    if (g.GetComponent<BotonRecogido>() != null) g.alpha = 1f;
                yield return Foto("menu_principal");
            }
            else
            {
                yield return Foto("menu_principal");
                RevisarTextos(lienzo, "menu");
                // [fase 3, sub40] Antes se aceptaba cualquier subconjunto de siete botones (CONTINUAR, JUGAR, TUTORIAL, TUTORIAL COMPLETO,
                // CONFIGURACIONES, SALIR, MODOS). El usuario pidio solo tres: ahora se exige que sean EXACTAMENTE esos tres (mas estricto).
                var sueltos = lienzo.GetComponentsInChildren<Button>().Where(b => b.IsInteractable() && b.GetComponent<BotonRecogido>() == null).Select(b => b.name).OrderBy(n => n).ToList();
                Anotar(sueltos.SequenceEqual(new[] { "CreditosButton", "PlayButton", "SettingsButton" }), "menu: botones a la vista " + string.Join(", ", sueltos));
                yield return Pregunta();
                var menu = UnityEngine.Object.FindFirstObjectByType<MainMenuController>();
                menu.OnConfiguracionesClicked();
                yield return Segundos(1f);
                yield return Foto("ajustes");
                var abrir = BotonLlamado(SP.UI.PanelAjustesExtra.BotonContenido);
                if (abrir == null) Anotar(false, "configuraciones: falta el boton CONTENIDO");
                else
                {
                    abrir.onClick.Invoke();
                    yield return Segundos(1f);
                    yield return Foto("contenido");
                    var volver = BotonLlamado(SP.UI.VistaDeContenido.Volver);
                    RevisarTextos(volver.transform.parent, "configuraciones > contenido");
                    volver.onClick.Invoke();
                    yield return Segundos(0.5f);
                    Anotar(BotonLlamado(SP.UI.PanelAjustesExtra.BotonContenido) != null, "contenido: VOLVER regresa a los ajustes generales");
                }
                yield return AlMenu();
                lienzo = Lienzo();
                yield return AbrirPantalla();
                yield return Foto("modos");
                yield return Teclado();
            }

            foreach (var modo in CatalogoDeModos.Todos)
            {
                if (solo != null && !solo.Contains(modo.Id)) continue;
                yield return AlMenu();
                yield return Probar(modo);
            }
        }

        // [fase 3, sub40] Los modos se abren como los abre el jugador: ENTER en JUGAR (la pregunta del tutorial ya esta contestada).
        // Antes se apretaba el boton MODOS, que ya no esta a la vista.
        static IEnumerator AbrirPantalla()
        {
            if (!SP.UI.Inicio.PreguntaDeTutorial.Respondida) { PlayerPrefs.SetString(SP.UI.Inicio.PreguntaDeTutorial.Clave, SP.UI.Inicio.PreguntaDeTutorial.RespuestaNo); }
            var boton = Lienzo().Find("PlayButton").gameObject;
            EventSystem.current.SetSelectedGameObject(boton);
            ExecuteEvents.Execute(boton, new BaseEventData(EventSystem.current), ExecuteEvents.submitHandler);
            yield return Cuadros(3);
            yield return Segundos(0.4f);   // fundido de entrada
        }

        // La pregunta "¿Querés jugar el tutorial?" jugada de verdad: aparece una sola vez, ESC = ATRÁS, y queda recordada.
        static IEnumerator Pregunta()
        {
            string previa = PlayerPrefs.GetString(SP.UI.Inicio.PreguntaDeTutorial.Clave, "");
            SP.UI.Inicio.PreguntaDeTutorial.Olvidar();
            var jugar = Lienzo().Find("PlayButton").gameObject;
            EventSystem.current.SetSelectedGameObject(jugar);
            ExecuteEvents.Execute(jugar, new BaseEventData(EventSystem.current), ExecuteEvents.submitHandler);
            yield return Segundos(0.5f);
            var p = UnityEngine.Object.FindFirstObjectByType<SP.UI.Inicio.PreguntaDeTutorial>();
            Anotar(p != null, "pregunta: JUGAR pregunta por el tutorial la primera vez");
            if (p != null)
            {
                yield return Foto("pregunta");
                RevisarTextos(p.transform, "pregunta");
                Anotar(Elegido == p.Si.gameObject, "pregunta: SÍ queda elegido para teclado y mando");
                Mover(MoveDirection.Right); yield return null;
                Anotar(Elegido == p.No.gameObject, "pregunta: la flecha pasa de SÍ a NO");
                Mover(MoveDirection.Down); yield return null;
                Anotar(Elegido == p.Atras.gameObject, "pregunta: la flecha baja a ATRÁS");
                yield return Tecla(Key.Escape);
                yield return Segundos(0.5f);
                Anotar(UnityEngine.Object.FindFirstObjectByType<SP.UI.Inicio.PreguntaDeTutorial>() == null, "pregunta: ESC la cierra");
                Anotar(SP.UI.Inicio.PreguntaDeTutorial.Respuesta == SP.UI.Inicio.PreguntaDeTutorial.RespuestaAtras, "pregunta: ESC queda recordado como ATRÁS");
                var panel = Lienzo().Find(PantallaDeModos.NombreDelPanel);
                Anotar(panel == null || !panel.gameObject.activeSelf, "pregunta: ESC vuelve a la pantalla inicial, sin abrir los modos");
            }
            if (previa.Length > 0) PlayerPrefs.SetString(SP.UI.Inicio.PreguntaDeTutorial.Clave, previa);
            // CRÉDITOS: abre y cierra con ESC.
            var creditos = Lienzo().Find("CreditosButton").gameObject;
            EventSystem.current.SetSelectedGameObject(creditos);
            ExecuteEvents.Execute(creditos, new BaseEventData(EventSystem.current), ExecuteEvents.submitHandler);
            yield return Segundos(0.5f);
            Anotar(SP.UI.PanelDeCreditos.Abierto != null, "creditos: el boton abre el panel");
            yield return Foto("creditos");
            yield return Tecla(Key.Escape);
            yield return Segundos(0.5f);
            Anotar(SP.UI.PanelDeCreditos.Abierto == null && Lienzo().Find(SP.UI.CreditosDeMenu.NombreDelPanel) == null, "creditos: ESC cierra el panel");
        }

        static GameObject Elegido => EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;

        static void Mover(MoveDirection d)
        {
            var e = new AxisEventData(EventSystem.current) { moveDir = d };
            ExecuteEvents.Execute(Elegido, e, ExecuteEvents.moveHandler);
        }

        static IEnumerator Teclado()
        {
            var panel = Lienzo().Find(PantallaDeModos.NombreDelPanel).GetComponent<PantallaDeModos>();
            var vistos = new HashSet<GameObject>();
            // Fila por fila con las flechas: tienen que pasar por todas las tarjetas sin salir de la pantalla.
            // [sub39] La grilla ya no es fija de 4 columnas por 3 filas (cambia con la forma de la pantalla): antes este recorrido en
            // serpentina tenia el 4 y el 3 escritos; ahora los toma de la pantalla. Mide lo mismo (que las flechas pasen por TODAS las tarjetas).
            int columnas = PantallaDeModos.Columnas, filas = (panel.Tarjetas.Count + columnas - 1) / columnas;
            for (int f = 0; f < filas; f++)
            {
                for (int c = 0; c < columnas; c++) { vistos.Add(Elegido); Mover(c < columnas - 1 && f % 2 == 0 ? MoveDirection.Right : c < columnas - 1 ? MoveDirection.Left : MoveDirection.Down); yield return null; }
            }
            Anotar(panel.Tarjetas.All(t => vistos.Contains(t.gameObject)), $"teclado: las flechas llegan a {panel.Tarjetas.Count(t => vistos.Contains(t.gameObject))} de {panel.Tarjetas.Count} tarjetas");
            yield return Tecla(Key.Escape);
            yield return Segundos(0.4f);   // fundido de salida
            Anotar(!panel.gameObject.activeSelf, "teclado: ESC cierra la pantalla de modos");
            yield return AbrirPantalla();
            var volver = panel.transform.Find("Contenido/" + PantallaDeModos.NombreDeVolver).gameObject;
            EventSystem.current.SetSelectedGameObject(volver);
            ExecuteEvents.Execute(volver, new BaseEventData(EventSystem.current), ExecuteEvents.submitHandler);
            yield return Cuadros(2);
            yield return Segundos(0.4f);
            Anotar(!panel.gameObject.activeSelf, "teclado: ENTER en VOLVER cierra la pantalla de modos");
        }

        // Los eventos encolados fuera de la actualizacion del juego los consume la del editor y el juego no los ve: por eso se
        // encolan desde onBeforeUpdate de la actualizacion dinamica (un cuadro apretada y al siguiente suelta).
        static int pasoDeTecla;
        static Key teclaPedida;
        static Keyboard teclado;

        static void EncolarTecla()
        {
            if (InputState.currentUpdateType != InputUpdateType.Dynamic || pasoDeTecla == 0) return;
            if (pasoDeTecla == 2) InputSystem.QueueStateEvent(teclado, new KeyboardState(teclaPedida));
            else InputSystem.QueueStateEvent(teclado, new KeyboardState());
            pasoDeTecla--;
        }

        static IEnumerator Tecla(Key tecla)
        {
            // El teclado que ya existia quedo deshabilitado por falta de foco de ventana: se usa uno propio, agregado con IgnoreFocus puesto.
            if (teclado == null || !teclado.added) teclado = InputSystem.AddDevice<Keyboard>("TecladoDePrueba");
            teclado.MakeCurrent();
            teclaPedida = tecla; pasoDeTecla = 2;
            InputSystem.onBeforeUpdate -= EncolarTecla;
            InputSystem.onBeforeUpdate += EncolarTecla;
            yield return Cuadros(6);
            InputSystem.onBeforeUpdate -= EncolarTecla;
        }

        static Button BotonCon(string texto) => UnityEngine.Object.FindObjectsByType<Button>(FindObjectsInactive.Exclude)
            .FirstOrDefault(b => b.IsInteractable() && b.GetComponentInChildren<Text>() != null && b.GetComponentInChildren<Text>().text.ToUpperInvariant().Contains(texto));

        static Button BotonLlamado(string nombre) => UnityEngine.Object.FindObjectsByType<Button>(FindObjectsInactive.Exclude).FirstOrDefault(b => b.name == nombre && b.IsInteractable());

        static IEnumerator Probar(Modo modo)
        {
            yield return AbrirPantalla();
            var panel = Lienzo().Find(PantallaDeModos.NombreDelPanel).GetComponent<PantallaDeModos>();
            int i = Array.IndexOf(CatalogoDeModos.Todos, modo);
            var tarjeta = panel.Tarjetas[i].gameObject;
            EventSystem.current.SetSelectedGameObject(tarjeta);
            ExecuteEvents.Execute(tarjeta, new BaseEventData(EventSystem.current), ExecuteEvents.submitHandler);
            yield return Cuadros(5);
            // [fase 3, sub40] Al elegir el modo corre la animacion de logro (se le saca una foto a mitad) y despues aparecen sus mapas.
            yield return Segundos(0.35f);
            Anotar(SP.UI.Inicio.AnimacionDeLogro.Activa != null && SP.UI.Inicio.AnimacionDeLogro.UltimoModo == modo.Id, modo.Id + ": elegirlo muestra la animacion de logro");
            yield return Foto("logro_" + modo.Id);
            yield return Segundos(SP.UI.Inicio.AnimacionDeLogro.Duracion + 0.4f);
            Anotar(SP.UI.Inicio.AnimacionDeLogro.Activa == null, modo.Id + ": la animacion de logro termina sola");

            // El paso siguiente: un mapa (entra directo) o, en los modos de consulta, un boton de su ventana.
            Button paso = null;
            string esperada = null;
            if (!modo.EsDeConsulta)
            {
                var mapas = panel.Mapas;
                if (mapas == null) { Anotar(false, modo.Id + ": despues de la animacion no aparecieron sus mapas"); yield break; }
                yield return Foto("modo_" + modo.Id);
                RevisarTextos(mapas.transform, "mapas de " + modo.Id);
                Anotar(Elegido != null && Elegido.transform.IsChildOf(mapas.transform), modo.Id + ": queda un mapa elegido para teclado y mando");
                // ESC vuelve UN paso (a los modos) y no mas.
                yield return Tecla(Key.Escape);
                yield return Segundos(0.6f);
                Anotar(panel.Mapas == null && panel.gameObject.activeSelf && panel.GetComponent<CanvasGroup>().interactable, modo.Id + ": ESC en los mapas vuelve a los modos (un paso)");
                EventSystem.current.SetSelectedGameObject(tarjeta);
                ExecuteEvents.Execute(tarjeta, new BaseEventData(EventSystem.current), ExecuteEvents.submitHandler);
                yield return Segundos(SP.UI.Inicio.AnimacionDeLogro.Duracion + 0.8f);
                mapas = panel.Mapas;
                if (mapas == null) { Anotar(false, modo.Id + ": al volver a elegirlo no aparecieron sus mapas"); yield break; }
                var ficha = mapas.Fichas.FirstOrDefault(x => x.Mapa.Abierto && x.Mapa.Id != "continuar");
                if (ficha == null) { Anotar(false, modo.Id + ": no tiene ningun mapa abierto"); yield break; }
                esperada = ficha.Mapa.Escena;
                EventSystem.current.SetSelectedGameObject(ficha.Boton.gameObject);
                ExecuteEvents.Execute(ficha.Boton.gameObject, new BaseEventData(EventSystem.current), ExecuteEvents.submitHandler);
                yield return Cuadros(2);
                Anotar(SP.Core.PartidaActual.Modo == modo.Id && SP.Core.PartidaActual.Mapa == ficha.Mapa.Record, $"{modo.Id}: elegir {ficha.Mapa.Id} deja dicha la partida ({SP.Core.PartidaActual.Modo}/{SP.Core.PartidaActual.Mapa})");
            }
            else
            {
                yield return Foto("modo_" + modo.Id);
                RevisarTextos(Lienzo(), "ventana de " + modo.Id);
                switch (modo.Id)
                {
                    case "cooperativo":
                        // [fase 3, sub40] Esta ventana no atendia ESC: ahora ESC (via la pantalla de modos) hace lo mismo que su VOLVER.
                        yield return Tecla(Key.Escape);
                        yield return Segundos(1f);
                        var pm = Lienzo().Find(PantallaDeModos.NombreDelPanel);
                        Anotar(BotonLlamado("Salir") == null && pm != null && pm.gameObject.activeSelf && pm.GetComponent<CanvasGroup>().interactable, "cooperativo: ESC cierra su ventana y quedan los modos (un paso)");
                        yield break;
                    case "historia": paso = BotonLlamado("Volver"); break;
                    // [sub39] GALERIAS se sumo al catalogo despues de este recorrido y no tenia su caso. [sub40] La libreta ahora lista sus misiones
                    // como mapas y se prueba arriba, entrando a la primera.
                    case "galerias":
                        if (!SP.Galerias.ListaDeGalerias.Activas) { Anotar(true, "galerias: apagadas en CONTENIDO, la tarjeta no abre nada"); yield break; }
                        paso = UnityEngine.Object.FindObjectsByType<Button>(FindObjectsInactive.Exclude).FirstOrDefault(b => b.name.StartsWith("Galeria_") && b.IsInteractable());
                        esperada = SP.Galerias.VisorDeGaleria.Escena; break;
                    case "bestiario": paso = BotonLlamado("VerDesfile"); esperada = SP.Bestiario.DesfileDeBestiario.Escena; break;
                }
                if (paso == null) { Anotar(false, modo.Id + ": no aparecio el boton esperado en su ventana"); yield break; }
                paso.onClick.Invoke();
                if (esperada == null)
                {
                    yield return Segundos(1f);
                    var p = Lienzo().Find(PantallaDeModos.NombreDelPanel);
                    Anotar(p != null && p.gameObject.activeSelf && p.GetComponent<CanvasGroup>().interactable, modo.Id + ": abre su ventana y al volver queda la pantalla de modos");
                    yield break;
                }
            }

            yield return Esperar(() => Escena == esperada, 60f);
            yield return Segundos(3f);
            if (Escena != esperada) { Anotar(false, $"{modo.Id}: esperaba {esperada} y esta {Escena}"); yield break; }
            Anotar(true, $"{modo.Id}: abre {esperada}");
            if (finales && modo.Id == "catastrofes")
            {
                var nivel = UnityEngine.Object.FindFirstObjectByType<SP.Ambiente.NivelAmbiente>();
                typeof(SP.Ambiente.NivelAmbiente).GetMethod("Ganar", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(nivel, null);
                yield return Segundos(1.5f);
                yield return Foto("final_" + modo.Id);
                yield return Tecla(Key.Enter);
                yield return Volvio(modo, "ENTER en su cartel final");
                yield break;
            }
            if (modo.Id == "bestiario" || modo.Id == "catastrofes" || modo.Id == "galerias")   // el visor de galerias tambien sale con ESC, sin pausa
            {
                yield return Foto("dentro_" + modo.Id);
                yield return Tecla(Key.Escape);
                yield return Volvio(modo, "ESC");
                yield break;
            }
            if (modo.Id == "moba")
            {
                yield return Foto("moba_elegir");
                var jugar = BotonCon("JUGAR");
                if (jugar != null) { jugar.onClick.Invoke(); yield return Segundos(3f); }
            }

            if (finales) { yield return Final(modo); yield break; }

            // Pausa (se insiste: puede haber una intro que todavia no deja pausar).
            Button menu = null;
            for (int intento = 0; intento < 40 && menu == null; intento++)   // zombis no deja pausar durante su intro
            {
                yield return Tecla(Key.Escape);
                yield return Segundos(0.5f);
                menu = BotonCon("MENU") ?? BotonCon("MENÚ");
                if (menu == null) yield return Segundos(2f);
            }
            if (menu == null)
            {
                yield return Foto("sinpausa_" + modo.Id);
                Anotar(false, modo.Id + ": la pausa no tiene ningun boton para volver al menu");
                yield break;
            }
            yield return Foto("pausa_" + modo.Id);
            RevisarTextos(menu.transform.parent, "pausa de " + modo.Id);
            menu.onClick.Invoke();
            yield return Segundos(0.5f);
            var si = BotonLlamado("YesButton");
            if (si != null) si.onClick.Invoke();
            yield return Volvio(modo, "su pausa");
        }

        static void Poner(object o, string propiedad, object valor)
        {
            var campo = o.GetType().GetField(propiedad);
            if (campo != null) { campo.SetValue(o, valor); return; }
            o.GetType().GetProperty(propiedad).GetSetMethod(true).Invoke(o, new[] { valor });
        }

        // Fuerza la victoria (moba, rts, zombis, vehiculos, bandera, puestos), la fotografia y vuelve al menu con su boton.
        static IEnumerator Final(Modo modo)
        {
            yield return Segundos(2f);
            switch (modo.Id)
            {
                case "moba":
                    var sim = UnityEngine.Object.FindFirstObjectByType<SP.Moba.JuegoMoba>().Sim;
                    Poner(sim, "Ganador", Enum.ToObject(typeof(SP.Moba.Bando), 0));
                    break;
                case "rts":
                    var rts = UnityEngine.Object.FindFirstObjectByType<SP.Rts.RtsControles>().Director;
                    Poner(rts, "Ganador", rts.Vista); Poner(rts, "Terminada", true);
                    break;
                case "zombis":
                    if (SP.Zombis.SalNegraDirector.Activo.Cine.Activa) SP.Zombis.SalNegraDirector.Activo.Cine.Cerrar();
                    SP.Zombis.SalNegraDirector.Activo.Ganar();   // la pantalla de resultado comun
                    break;
                case "vehiculos":
                    UnityEngine.Object.FindFirstObjectByType<SP.Secuencias.Secuencia>().Hud.Final();
                    break;
                // Bandera y puestos: se termina el modelo y el juego sigue solo hasta su pantalla comun.
                case "bandera":
                    var partida = UnityEngine.Object.FindFirstObjectByType<SP.Estandarte.BanderaDirector>().Partida;
                    Poner(partida, "Ganador", SP.Combat.TeamId.Player); Poner(partida, "Fase", SP.Estandarte.FaseDeBandera.Terminada);
                    break;
                case "puestos":
                    var tablero = UnityEngine.Object.FindFirstObjectByType<SP.Dominio.DominioDirector>().Tablero;
                    Poner(tablero, "Ganador", SP.Combat.TeamId.Player); Poner(tablero, "Fase", SP.Dominio.FaseDePartida.Terminada);
                    break;
            }
            if (modo.Id == "bandera" || modo.Id == "puestos" || modo.Id == "zombis" || modo.Id == "campana")
            {
                if (modo.Id == "campana") GameOutcomeController.Activo.ShowVictory();
                yield return Esperar(() => BotonLlamado("ExitButton") != null, 40f);
                yield return Segundos(1f);
                yield return Esperar(() => !PantallaDeResultado.Animando, 30f);   // sin esto la foto sale a mitad del fundido
                yield return Segundos(1f);
                Anotar(PantallaDeResultado.AlfaDeFondoUltimo > 0f, $"{modo.Id}: fondo del resultado con alfa {PantallaDeResultado.AlfaDeFondoUltimo:0.00}");
                yield return Foto("final_" + modo.Id);
                var salir = BotonLlamado("ExitButton");
                if (salir == null || BotonLlamado("RetryButton") == null) { Anotar(false, modo.Id + ": la partida termina sin la pantalla comun con botones"); yield break; }
                Anotar(Cursor.lockState == CursorLockMode.None, modo.Id + ": con la pantalla final el cursor queda libre");
                salir.onClick.Invoke();
                yield return Volvio(modo, "su pantalla final");
                yield break;
            }
            yield return Segundos(1.5f);
            yield return Foto("final_" + modo.Id);
            var menu = BotonCon("MENU") ?? BotonCon("MENÚ");
            if (menu == null) { Anotar(false, modo.Id + ": la pantalla final no tiene boton al menu"); yield break; }
            if (!antes) RevisarTextos(menu.transform.parent, "final de " + modo.Id);
            menu.onClick.Invoke();
            yield return Volvio(modo, "su pantalla final");
        }

        static IEnumerator Volvio(Modo modo, string como)
        {
            yield return Esperar(() => Escena == "SC_MainMenu", 40f);
            Anotar(Escena == "SC_MainMenu", $"{modo.Id}: vuelve al menu por {como}");
        }

        // Ningun texto visible fuera de su caja (alto) ni fuera de la pantalla.
        static void RevisarTextos(Transform raiz, string donde)
        {
            if (antes || raiz == null) return;
            Canvas.ForceUpdateCanvases();
            var malos = new List<string>();
            foreach (var t in raiz.GetComponentsInChildren<Text>())
            {
                if (!t.enabled || string.IsNullOrEmpty(t.text) || t.GetComponentsInParent<BotonRecogido>().Length > 0) continue;
                float alto = Alto(t);
                if (alto > t.rectTransform.rect.height + 3f) malos.Add($"'{t.text.Replace('\n', ' ')}' {alto:0}>{t.rectTransform.rect.height:0}");
            }
            Anotar(malos.Count == 0, $"textos dentro de su caja en {donde}" + (malos.Count == 0 ? "" : ": " + string.Join(" | ", malos.Take(6))));
        }

        // Alto que necesita el texto en su ancho; con auto-ajuste, al cuerpo minimo (hasta ahi puede achicarse).
        static float Alto(Text t)
        {
            if (!t.resizeTextForBestFit) return t.preferredHeight;
            var a = t.GetGenerationSettings(new Vector2(t.rectTransform.rect.width, 0f));
            a.resizeTextForBestFit = false;
            a.fontSize = t.resizeTextMinSize;
            return t.cachedTextGeneratorForLayout.GetPreferredHeight(t.text, a) / t.pixelsPerUnit;
        }

        // ------------------------------------------------------------ fotos (mismo metodo que CapturasDeUiCompletas)
        static void Preparar()
        {
            if (camaraUi != null) return;
            var go = new GameObject("__camaraDeUi", typeof(Camera));
            UnityEngine.Object.DontDestroyOnLoad(go);
            go.transform.position = new Vector3(0f, 5000f, 0f);
            camaraUi = go.GetComponent<Camera>();
            camaraUi.enabled = false; camaraUi.orthographic = true;
            camaraUi.clearFlags = CameraClearFlags.SolidColor; camaraUi.backgroundColor = Color.black;
            camaraUi.nearClipPlane = 0.1f; camaraUi.farClipPlane = 10f;
            var f = new GameObject("__fondoMundo", typeof(Canvas), typeof(RawImage));
            UnityEngine.Object.DontDestroyOnLoad(f);
            var cv = f.GetComponent<Canvas>();
            cv.renderMode = RenderMode.ScreenSpaceCamera; cv.sortingOrder = -32000;
            fondoMundo = f.GetComponent<RawImage>();
            fondoMundo.raycastTarget = false;
        }

        static IEnumerator Foto(string nombre)
        {
            Preparar();
            foreach (var (w, h) in Res)
            {
                if (rtUi == null || rtUi.width != w)
                {
                    var (m, u) = (rtMundo, rtUi);
                    rtMundo = new RenderTexture(w, h, 24); rtUi = new RenderTexture(w, h, 24);
                    camaraUi.targetTexture = rtUi; camaraUi.orthographicSize = h / 2f;
                    var principalAntes = Camera.main;
                    if (principalAntes != null) principalAntes.targetTexture = rtMundo;
                    if (m != null) { m.Release(); u.Release(); UnityEngine.Object.DestroyImmediate(m); UnityEngine.Object.DestroyImmediate(u); }
                }
                var principal = Camera.main;
                if (principal != null) principal.targetTexture = rtMundo;
                Convertir();
                yield return Cuadros(3);
                Convertir();
                Canvas.ForceUpdateCanvases();
                principal = Camera.main;
                fondoMundo.texture = rtMundo;
                fondoMundo.enabled = principal != null;
                if (principal != null) { principal.targetTexture = rtMundo; principal.Render(); }
                camaraUi.Render();
                var previo = RenderTexture.active;
                RenderTexture.active = rtUi;
                var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, w, h), 0, 0); tex.Apply();
                RenderTexture.active = previo;
                File.WriteAllBytes($"{salida}/{(antes ? "antes" : "despues")}_{nombre}_{w}x{h}.jpg", tex.EncodeToJPG(80));
                UnityEngine.Object.DestroyImmediate(tex);
            }
        }

        static void Convertir()
        {
            foreach (var c in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include))
            {
                if (!c.isRootCanvas || c.renderMode == RenderMode.WorldSpace || c.worldCamera == camaraUi) continue;
                c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = camaraUi; c.planeDistance = 1f;
            }
        }
    }
}
