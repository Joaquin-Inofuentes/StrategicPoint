using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using SP.Combat;

namespace SP.Rts
{
    // "-rtsentrada": teclado y raton virtuales del Input System. No llama a la API de RtsControles para actuar: manda eventos y
    // el juego los lee como los de una persona (incluido el HUD por EventSystem). La API solo se usa para apuntar y comprobar.
    public sealed partial class RtsAuto
    {
        Keyboard teclado;
        Mouse raton;
        Vector2 cursor;

        IEnumerator Cuadros(int n) { for (int i = 0; i < n; i++) yield return null; }

        IEnumerator Raton(Vector2 p, int boton = -1, Vector2 delta = default, float rueda = 0f)
        {
            cursor = p;
            var s = new MouseState { position = p, delta = delta, scroll = new Vector2(0f, rueda) };
            if (boton >= 0) s = s.WithButton((MouseButton)boton);
            raton.MakeCurrent(); teclado.MakeCurrent();
            InputSystem.QueueStateEvent(raton, s);
            yield return null;
        }

        // El punto se calcula despues de la espera: las unidades caminan mientras tanto.
        IEnumerator Clic(System.Func<Vector2> donde, MouseButton boton = MouseButton.Left, bool doble = false)
        {
            if (!doble) yield return new WaitForSecondsRealtime(0.45f);   // que dos clics seguidos no cuenten como doble
            var p = donde();
            yield return Raton(p);
            yield return Raton(p, (int)boton);
            yield return Raton(p);
            yield return null;
        }

        IEnumerator Arrastrar(Vector2 a, Vector2 b)
        {
            yield return Raton(a);
            yield return Raton(a, (int)MouseButton.Left);
            yield return Raton((a + b) * 0.5f, (int)MouseButton.Left);
            yield return Raton(b, (int)MouseButton.Left);
            yield return Raton(b);
            yield return null;
        }

        IEnumerator Teclas(int cuadros, params Key[] teclas)
        {
            teclado.MakeCurrent(); raton.MakeCurrent();
            for (int i = 0; i < cuadros; i++) { InputSystem.QueueStateEvent(teclado, new KeyboardState(teclas)); yield return null; }
            InputSystem.QueueStateEvent(teclado, new KeyboardState());
            yield return null;
            yield return null;
        }

        IEnumerator Tecla(params Key[] teclas) => Teclas(1, teclas);

        IEnumerator Mirar(Vector3 p, float distancia = 40f) { c.Foco = p; c.Distancia = distancia; yield return Cuadros(2); }

        // Un punto del suelo sin nada debajo ni HUD encima; el mas lejano a la seleccion (si la orden fuera a donde ya
        // estan, llegarian enseguida y volverian a "quieto" antes de poder comprobarla).
        Vector2 Vacio()
        {
            var centro = Vector3.zero;
            foreach (var u in c.Seleccion) centro += u.Posicion / c.Seleccion.Count;
            var mejor = new Vector2(Screen.width * 0.5f, Screen.height * 0.6f);
            float lejos = -1f;
            for (float fy = 0.7f; fy > 0.3f; fy -= 0.08f)
                for (float fx = 0.8f; fx > 0.2f; fx -= 0.1f)
                {
                    var p = new Vector2(Screen.width * fx, Screen.height * fy);
                    if (!c.Suelo(p, out var g) || c.EntidadEn(p) != null || c.VetaEn(g) != null || Vector3.Distance(g, d.Mapa.Bases[0]) < 7f || d.Mapa.Bloqueado(g.x, g.z, 1f)) continue;
                    float x = Vector3.Distance(g, centro);
                    if (x > lejos) { lejos = x; mejor = p; }
                }
            return mejor;
        }

        IEnumerator EntradaReal()
        {
            var ajustes = InputSystem.settings;
            var fondo = ajustes.backgroundBehavior;
            var enEditor = ajustes.editorInputBehaviorInPlayMode;
            ajustes.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            ajustes.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            var apagados = new List<InputDevice>();
            foreach (var x in InputSystem.devices) if ((x is Keyboard || x is Mouse) && x.enabled) apagados.Add(x);
            foreach (var x in apagados) InputSystem.DisableDevice(x);
            teclado = InputSystem.AddDevice<Keyboard>("RtsAutoKb");
            raton = InputSystem.AddDevice<Mouse>("RtsAutoRaton");
            // Como en el juego: la camara dibuja en la pantalla y el HUD es overlay.
            c.Camara.targetTexture = null;
            c.Camara.enabled = true;
            c.Hud.Lienzo.renderMode = RenderMode.ScreenSpaceOverlay;
            c.LeerEntrada = true;
            Time.captureDeltaTime = 0.02f;   // pasos cortos: entre apuntar y hacer clic casi nada se mueve
            yield return Cuadros(5);
            Anotar($"entrada: pantalla {Screen.width}x{Screen.height}, escala de HUD {c.Hud.Lienzo.scaleFactor:0.00}");

            var yo = d.Bando(TeamId.Player);
            var obreros = d.Unidades.FindAll(u => u.Bando == TeamId.Player && u.Tipo == TipoDeUnidad.Obrero);
            var casa = d.Mapa.Bases[0];
            yield return Mirar(casa * 0.9f, 48f);

            Vector2 min = new Vector2(float.MaxValue, float.MaxValue), max = -min;
            foreach (var o in obreros) { var s = c.EnPantalla(o.Posicion); min = Vector2.Min(min, s); max = Vector2.Max(max, s); }
            yield return Arrastrar(min - Vector2.one * 15f, max + Vector2.one * 15f);
            Comprobar(c.Seleccion.Count == 4, "arrastrar un recuadro selecciona los 4 obreros (" + c.Seleccion.Count + ")");

            yield return Tecla(Key.LeftCtrl, Key.Digit3);
            yield return Clic(Vacio);
            Comprobar(c.Seleccion.Count == 0 && c.Edificio == null, "clic en el suelo vacio deselecciona");
            yield return Tecla(Key.Digit3);
            Comprobar(c.Seleccion.Count == 4, "Ctrl+3 guarda y 3 recupera el grupo (" + c.Seleccion.Count + ")");

            yield return Clic(Vacio);
            yield return Clic(() => c.EnPantalla(obreros[0].Posicion));
            Comprobar(c.Seleccion.Count == 1 && c.Seleccion[0].Tipo == TipoDeUnidad.Obrero, "clic selecciona un obrero (" + c.Seleccion.Count + ")");
            yield return Clic(() => c.EnPantalla(obreros[0].Posicion), MouseButton.Left, true);
            Comprobar(c.Seleccion.Count == 4, "doble clic selecciona los obreros a la vista (" + c.Seleccion.Count + ")");

            yield return Tecla(Key.S);
            Comprobar(c.Seleccion.TrueForAll(u => u.Orden == Orden.Quieto), "S detiene");
            yield return Tecla(Key.F1);
            Comprobar(c.Seleccion.Count == 1 && c.Seleccion[0].Orden == Orden.Quieto, "F1 toma un obrero libre");
            yield return Tecla(Key.Digit3);

            var veta = d.VetaCercana(casa, TipoDeRecurso.Chatarra);
            yield return Mirar(veta.Posicion, 40f);
            yield return Clic(() => c.EnPantalla(veta.Posicion), MouseButton.Right);
            Comprobar(c.Seleccion.TrueForAll(u => u.Orden == Orden.Recolectar && u.Veta == veta), "clic derecho en la chatarra manda a recolectar");

            yield return Mirar(casa * 0.85f, 44f);
            yield return Clic(Vacio, MouseButton.Right);
            Comprobar(c.Seleccion.TrueForAll(u => u.Orden == Orden.Mover), "clic derecho en el suelo manda a mover");
            yield return Tecla(Key.A);
            Comprobar(c.Modo == ModoDeClic.AtacarMover, "A arma mover atacando");
            yield return Clic(Vacio);
            Comprobar(c.Modo == ModoDeClic.Normal && c.Seleccion.TrueForAll(u => u.Orden == Orden.AtacarMover), "A + clic ordena mover atacando (" + string.Join(" ", c.Seleccion.ConvertAll(u => u.Orden.ToString())) + ")");
            yield return Tecla(Key.P);
            yield return Clic(Vacio);
            Comprobar(c.Seleccion.TrueForAll(u => u.Orden == Orden.Patrullar), "P + clic ordena patrullar");
            yield return Tecla(Key.H);
            Comprobar(c.Seleccion.TrueForAll(u => u.Orden == Orden.Mantener), "H manda mantener");

            // Boton del panel: el clic sobre el HUD arma la orden y no toca la seleccion. Comando1 = segundo boton (Patrullar).
            var boton = c.Hud.Lienzo.transform.Find("Comando1") as RectTransform;
            yield return Clic(() => boton.position);
            Comprobar(c.Modo == ModoDeClic.Patrullar && c.Seleccion.Count == 4, "clic en el boton [P] del HUD (" + c.Modo + ", " + c.Seleccion.Count + ")");
            yield return Clic(Vacio, MouseButton.Right);
            Comprobar(c.Modo == ModoDeClic.Normal, "clic derecho cancela el modo");

            yo.Chatarra += 400;
            var sitio = new RtsIA(d, TeamId.Player, 1).Sitio(TipoDeEdificio.Vivienda, 12f);
            yo.FactorDeIngreso = 1f;
            yield return Mirar(sitio.Value, 40f);
            yield return Tecla(Key.E);
            Comprobar(c.Modo == ModoDeClic.Construir && c.Obra == TipoDeEdificio.Vivienda, "E elige construir vivienda");
            int antes = d.Edificios.Count;
            yield return Clic(() => c.EnPantalla(sitio.Value));
            Comprobar(d.Edificios.Count == antes + 1 && c.Modo == ModoDeClic.Normal, "clic coloca la obra");

            var centro = d.Buscar(TeamId.Player, TipoDeEdificio.Centro);
            yield return Mirar(centro.Posicion, 40f);
            yield return Clic(() => c.EnPantalla(centro.Posicion));
            Comprobar(c.Edificio == centro, "clic selecciona el centro de mando");
            int cola = centro.Cola.Count;
            yield return Tecla(Key.Q);
            Comprobar(centro.Cola.Count == cola + 1, "Q entrena un obrero");
            yield return Tecla(Key.X);
            Comprobar(centro.Cola.Count == cola, "X cancela lo ultimo");
            var reunion = centro.Reunion;
            yield return Clic(Vacio, MouseButton.Right);
            Comprobar(Vector3.Distance(centro.Reunion, reunion) > 1f, "clic derecho con edificio fija la reunion");

            // Camara.
            yield return Mirar(casa * 0.6f, 40f);
            var f0 = c.Foco;
            yield return Teclas(10, Key.RightArrow);
            Comprobar(c.Foco.x > f0.x + 0.5f, $"flecha derecha mueve la camara ({c.Foco.x - f0.x:0.0})");
            f0 = c.Foco;
            yield return Teclas(10, Key.UpArrow);
            Comprobar(c.Foco.z > f0.z + 0.5f, $"flecha arriba mueve la camara ({c.Foco.z - f0.z:0.0})");
            float dist = c.Distancia;
            yield return Raton(Vacio(), -1, default, 120f);
            yield return Raton(cursor);
            Comprobar(c.Distancia < dist, $"la rueda acerca ({dist:0} -> {c.Distancia:0})");
            f0 = c.Foco;
            var medio = new Vector2(Screen.width * 0.5f, Screen.height * 0.55f);
            yield return Raton(medio, (int)MouseButton.Middle);
            yield return Raton(medio + new Vector2(60f, 40f), (int)MouseButton.Middle, new Vector2(60f, 40f));
            yield return Raton(medio);
            Comprobar(Vector3.Distance(c.Foco, f0) > 0.5f, "arrastrar con la rueda apretada mueve la camara");
            yield return Tecla(Key.Space);
            Comprobar(Vector3.Distance(c.Foco, casa) < 1f, "Espacio vuelve a la base");

            var minimapa = c.Hud.Lienzo.transform.Find("Minimapa") as RectTransform;
            yield return Clic(() => minimapa.position);
            Comprobar(c.Foco.magnitude < 4f, "clic en el centro del minimapa mira el centro del mapa (" + c.Foco.magnitude.ToString("0.0") + ")");
            yield return Tecla(Key.Digit3);
            yield return Clic(() => minimapa.position, MouseButton.Right);
            Comprobar(c.Seleccion.TrueForAll(u => u.Orden == Orden.Mover && u.Destino.magnitude < 8f), "clic derecho en el minimapa manda a mover");

            d.CrearUnidad(TeamId.Player, TipoDeUnidad.Fusilero, casa * 0.8f);
            yield return Cuadros(5);
            yield return Tecla(Key.F2);
            Comprobar(c.Seleccion.Count == 1 && c.Seleccion[0].Tipo == TipoDeUnidad.Fusilero, "F2 selecciona el ejercito (" + c.Seleccion.Count + ")");

            yield return Tecla(Key.T);
            Comprobar(c.Arbol, "T abre el arbol");
            yield return Tecla(Key.Escape);
            Comprobar(!c.Arbol && !c.Pausado, "Esc cierra el arbol sin pausar");
            yield return Tecla(Key.Escape);
            Comprobar(c.Pausado && Time.timeScale == 0f, "Esc pausa");
            yield return Tecla(Key.Escape);
            Comprobar(!c.Pausado && Time.timeScale == 1f, "Esc reanuda");

            c.LeerEntrada = false;
            InputSystem.RemoveDevice(teclado); InputSystem.RemoveDevice(raton);
            foreach (var x in apagados) if (x.added) InputSystem.EnableDevice(x);
            ajustes.backgroundBehavior = fondo;
            ajustes.editorInputBehaviorInPlayMode = enEditor;
        }
    }
}
