using System;
using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace SP.Moba
{
    // Solo con "-mobamanual <carpeta>": juega con raton y teclado virtuales, por el mismo Update y la misma interfaz que una
    // persona, comprueba el efecto de cada orden, saca fotos, escribe manual.txt y cierra. No reemplaza probarlo con la mano.
    public sealed class EntradaSimuladaMoba : MonoBehaviour
    {
        public const string Argumento = "-mobamanual";
        JuegoMoba juego;
        string carpeta;
        RenderTexture destino;
        Mouse raton;
        Keyboard teclado;
        Vector2 puntero;
        int fallas, fotos;
        readonly StringBuilder informe = new StringBuilder();
        InputSettings.BackgroundBehavior fondoAntes;
#if UNITY_EDITOR
        InputSettings.EditorInputBehaviorInPlayMode editorAntes;
#endif

        public void Iniciar(JuegoMoba j, string[] args)
        {
            juego = j;
            int i = Array.IndexOf(args, Argumento);
            carpeta = i + 1 < args.Length ? args[i + 1] : "Temp/mobamanual";
            Directory.CreateDirectory(carpeta);
            destino = new RenderTexture(1280, 720, 24);
            juego.Camara.targetTexture = destino;
            Application.runInBackground = true;
            fondoAntes = InputSystem.settings.backgroundBehavior;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
#if UNITY_EDITOR
            editorAntes = InputSystem.settings.editorInputBehaviorInPlayMode;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
#endif
            raton = InputSystem.AddDevice<Mouse>("RatonDePrueba");
            teclado = InputSystem.AddDevice<Keyboard>("TecladoDePrueba");
            raton.MakeCurrent(); teclado.MakeCurrent();
            Time.captureDeltaTime = 0.05f;
            StartCoroutine(Vigilar(Correr()));
        }

        // En batch nadie dibuja la camara: sin esto el lienzo del HUD queda donde se dibujo por ultima vez y los clics caen
        // en otro lado. Se dibuja cada cuadro, como en el juego.
        void LateUpdate() => Dibujar();

        void Dibujar()
        {
            var pedido = new RenderPipeline.StandardRequest { destination = destino };
            RenderPipeline.SubmitRenderRequest(juego.Camara, pedido);
        }

        IEnumerator Vigilar(IEnumerator pasos)
        {
            var pila = new System.Collections.Generic.Stack<IEnumerator>();
            pila.Push(pasos);
            while (pila.Count > 0)
            {
                object actual;
                try
                {
                    if (!pila.Peek().MoveNext()) { pila.Pop(); continue; }
                    actual = pila.Peek().Current;
                }
                catch (Exception ex) { Debug.LogException(ex); fallas++; informe.AppendLine("EXCEPCION " + ex); break; }
                if (actual is IEnumerator hijo) pila.Push(hijo);
                else yield return actual;
            }
            Cerrar();
        }

        // ------------------------------------------------------------ entrada
        IEnumerator Cuadros(int n) { for (int i = 0; i < n; i++) yield return null; }

        void Raton(Vector2 p, MouseButton? boton = null, float rueda = 0f)
        {
            puntero = p;
            var e = new MouseState { position = p, scroll = new Vector2(0f, rueda) };
            if (boton.HasValue) e = e.WithButton(boton.Value);
            InputSystem.QueueStateEvent(raton, e);
        }

        IEnumerator Clic(Vector2 p, MouseButton boton)
        {
            Raton(p); yield return Cuadros(2);
            Raton(p, boton); yield return Cuadros(2);
            Raton(p); yield return Cuadros(2);
        }

        IEnumerator Tecla(params Key[] teclas)
        {
            // Los modificadores bajan primero, como en un teclado.
            if (teclas.Length > 1) { InputSystem.QueueStateEvent(teclado, new KeyboardState(teclas[0])); yield return Cuadros(1); }
            InputSystem.QueueStateEvent(teclado, new KeyboardState(teclas)); yield return Cuadros(2);
            InputSystem.QueueStateEvent(teclado, new KeyboardState()); yield return Cuadros(2);
        }

        // ------------------------------------------------------------ pantalla
        Vector2 DelMundo(Vector2 p) => juego.Camara.WorldToScreenPoint(VistaMoba.V(p));

        Button BotonCon(string texto)
        {
            foreach (var b in juego.Hud.GetComponentsInChildren<Button>(false))
                foreach (var t in b.GetComponentsInChildren<Text>(false))
                    if (t.text.StartsWith(texto, StringComparison.OrdinalIgnoreCase)) return b;
            return null;
        }

        IEnumerator ClicEnBoton(string texto)
        {
            var b = BotonCon(texto);
            if (b == null) { Comprobar("existe el boton " + texto, false); yield break; }
            // Donde la persona lo ve: la posicion dentro del lienzo, que cubre la pantalla entera (no depende de la camara).
            var rt = (RectTransform)b.transform;
            var raiz = (RectTransform)juego.Hud.transform;
            Vector2 enLienzo = raiz.InverseTransformPoint(rt.TransformPoint(rt.rect.center));
            Vector2 punto = (enLienzo - raiz.rect.min) * new Vector2(1280f / raiz.rect.width, 720f / raiz.rect.height);
            yield return Clic(punto, MouseButton.Left);
        }

        void Comprobar(string que, bool bien)
        {
            if (!bien) fallas++;
            informe.AppendLine((bien ? "OK    " : "FALLA ") + que);
        }

        IEnumerator Foto(string nombre)
        {
            yield return Cuadros(2);
            Dibujar();
            var img = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            var antes = RenderTexture.active;
            RenderTexture.active = destino;
            img.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
            RenderTexture.active = antes;
            File.WriteAllBytes(Path.Combine(carpeta, nombre + ".png"), img.EncodeToPNG());
            Destroy(img);
            fotos++;
        }

        // ------------------------------------------------------------ guion
        IEnumerator Correr()
        {
            yield return Cuadros(10);
            yield return ClicEnBoton("AGUJA");
            Comprobar("clic en un heroe de la seleccion lo elige", juego.Elegido == 5);
            yield return Foto("m01_seleccion");
            yield return ClicEnBoton("JUGAR");
            yield return Cuadros(10);
            Comprobar("clic en JUGAR empieza la partida con ese heroe", juego.Sim != null && juego.Yo.Nombre == "Aguja");
            if (juego.Sim == null) yield break;
            var s = juego.Sim;

            yield return Tecla(Key.P);
            Comprobar("P abre la tienda", juego.Hud.TiendaAbierta);
            float oro = juego.Yo.Oro;
            yield return ClicEnBoton("Botas de marcha");
            Comprobar("clic en un objeto lo compra", juego.Yo.Objetos.Count == 1 && juego.Yo.Oro < oro);
            yield return Foto("m02_tienda");
            yield return ClicEnBoton("CERRAR");
            Comprobar("CERRAR cierra la tienda", !juego.Hud.TiendaAbierta);

            var destinoDeOrden = juego.Yo.Pos + new Vector2(8f, 10f);
            var antes = juego.Yo.Pos;
            yield return Clic(DelMundo(destinoDeOrden), MouseButton.Right);
            Comprobar("clic derecho en el suelo ordena moverse ahi", juego.Yo.Orden == Orden.Mover && (juego.Yo.Destino - destinoDeOrden).magnitude < 2.5f);
            yield return Cuadros(30);
            Comprobar("el heroe camina", (juego.Yo.Pos - antes).magnitude > 3f);
            yield return Tecla(Key.S);
            var quieto = juego.Yo.Pos;
            yield return Cuadros(20);
            Comprobar("S detiene", (juego.Yo.Pos - quieto).magnitude < 1.5f);

            yield return Tecla(Key.A);
            yield return Clic(DelMundo(juego.Yo.Pos + new Vector2(6f, 9f)), MouseButton.Left);
            Comprobar("A y clic ordena avanzar atacando", juego.Yo.Orden == Orden.Avanzar);

            Raton(DelMundo(juego.Yo.Pos + new Vector2(6f, 6f))); yield return Cuadros(2);
            yield return Tecla(Key.Digit1);
            Comprobar("1 usa la primera habilidad hacia el puntero", juego.Yo.Esperas[0] > 0f);
            yield return Foto("m03_habilidad");

            s.Experiencia(juego.Yo, juego.Yo.ParaSubir);   // experiencia puesta por la prueba
            yield return Cuadros(3);
            int w = juego.Yo.Rangos[1];
            yield return Foto("m04_elegir");
            yield return Tecla(Key.LeftShift, Key.Digit2);
            Comprobar("Shift+2 sube la segunda habilidad en nivel 2", juego.Yo.Rangos[1] == w + 1 || juego.Yo.Rangos[1] == 1 && SimMoba.PuntosLibres(juego.Yo) == 0);
            s.Experiencia(juego.Yo, juego.Yo.ParaSubir);
            yield return Cuadros(3);
            int libres = SimMoba.PuntosLibres(juego.Yo);
            yield return ClicEnBoton("+ ");
            Comprobar($"clic en + sube una habilidad (libres antes {libres}, despues {SimMoba.PuntosLibres(juego.Yo)}, nivel {juego.Yo.NivelDeHeroe})", libres == 1 && SimMoba.PuntosLibres(juego.Yo) == 0);

            var primero = juego.Yo;
            yield return Tecla(Key.F1);
            Comprobar("F1 releva a un companero", juego.Yo != primero && primero.Bot.Activo && !juego.Yo.Bot.Activo);
            var segundo = juego.Yo;
            Comprobar("el aro blanco pasa al heroe que se maneja", juego.Vista.Marca != null && juego.Vista.Marca.parent == juego.Vista.Cuerpos[segundo.Id].Raiz);
            yield return Foto("m05_relevo");
            while (s.Tiempo < s.ProximoRelevo + 0.2f) yield return null;
            yield return ClicEnBoton("[F1]");
            Comprobar("clic en el retrato de un companero releva", juego.Yo != segundo);
            var tercero = juego.Yo;
            while (s.Tiempo < s.ProximoRelevo + 0.2f) yield return null;
            yield return Tecla(Key.Tab);
            Comprobar("TAB releva al siguiente", juego.Yo != tercero);

            yield return Cuadros(20);
            var yo = juego.Yo;
            var rival = s.Heroes.Find(h => h.Bando != yo.Bando && h.Viva);
            rival.Bot.Activo = false; rival.Orden = Orden.Nada;
            rival.Pos = MapaMoba.Sacar(yo.Pos + new Vector2(4f, 3f), rival.Radio);   // rival puesto al lado por la prueba
            yield return Cuadros(1);
            yield return Clic(DelMundo(rival.Pos), MouseButton.Right);
            Comprobar("clic derecho sobre un rival ordena atacarlo", juego.Yo.Orden == Orden.Atacar && juego.Yo.Objetivo == rival);
            yield return Foto("m06_atacar");
            rival.Bot.Activo = true;

            var mini = juego.Hud.Minimapa;
            var enElMapa = new Vector2(40f, 40f);
            var local = mini.rect.min + mini.rect.size * (enElMapa / MapaMoba.Lado);
            yield return Clic(RectTransformUtility.WorldToScreenPoint(juego.Camara, mini.TransformPoint(local)), MouseButton.Right);
            Comprobar("clic derecho en el minimapa ordena ir a ese punto", juego.Yo.Orden == Orden.Mover && (juego.Yo.Destino - enElMapa).magnitude < 4f);

            // La camara sigue al heroe: los botones tienen que responder igual mientras camina.
            int acertados = 0;
            for (int k = 0; k < 6; k++)
            {
                juego.Sim.OrdenMover(juego.Yo, juego.Yo.Pos + (k % 2 == 0 ? new Vector2(20f, 20f) : new Vector2(-20f, -20f)));
                yield return Cuadros(6);
                bool abierta = juego.Hud.TiendaAbierta;
                yield return ClicEnBoton("TIENDA [P]");
                if (juego.Hud.TiendaAbierta != abierta) acertados++;
                if (juego.Hud.TiendaAbierta) juego.Hud.AbrirTienda(false);
            }
            Comprobar($"el boton TIENDA responde mientras el heroe camina ({acertados}/6)", acertados == 6);

            yield return Tecla(Key.B);
            Comprobar("B empieza a volver a la base", juego.Yo.Regresando > 0f || !juego.Yo.Viva);

            float distancia = juego.Camara.transform.position.y;
            Raton(new Vector2(640f, 450f), null, -120f); yield return Cuadros(4);
            Comprobar("la rueda aleja la camara", juego.Camara.transform.position.y > distancia + 0.5f);

            yield return Tecla(Key.Escape);
            Comprobar("Esc pausa", juego.Pausado);
            float t = s.Tiempo;
            yield return Cuadros(10);
            Comprobar("en pausa no corre el tiempo", Mathf.Approximately(s.Tiempo, t));
            yield return Foto("m07_pausa");
            // Fase 3: la ventana de pausa es la comun de todo el juego (PauseController). Antes se hacia clic en "SEGUIR", el
            // boton de la ventana propia del MOBA; ahora en CONTINUAR de la pausa comun, tambien con un clic real en el punto
            // de la pantalla donde esta. Se mide lo mismo: Esc pausa, el tiempo no corre y el boton reanuda.
            var continuar = SP.Presentation.PauseController.Activo != null && SP.Presentation.PauseController.Activo.PanelDePausa != null
                ? SP.Core.BuscarHijo.Ruta(SP.Presentation.PauseController.Activo.PanelDePausa.transform, "ContinueButton") as RectTransform : null;
            Comprobar("la pausa comun muestra CONTINUAR", continuar != null && continuar.gameObject.activeInHierarchy);
            if (continuar != null)
            {
                Vector2 px = RectTransformUtility.WorldToScreenPoint(null, continuar.TransformPoint(continuar.rect.center));
                // El lienzo de la pausa es de pantalla (no de la camara de 1280x720 del HUD del MOBA): el punto va en pixeles de pantalla.
                yield return Clic(px, MouseButton.Left);
            }
            yield return Cuadros(5);
            Comprobar("CONTINUAR reanuda", !juego.Pausado && s.Tiempo > t);
        }

        void Cerrar()
        {
            InputSystem.RemoveDevice(raton); InputSystem.RemoveDevice(teclado);
            InputSystem.settings.backgroundBehavior = fondoAntes;
#if UNITY_EDITOR
            InputSystem.settings.editorInputBehaviorInPlayMode = editorAntes;
#endif
            Time.captureDeltaTime = 0f;
            informe.Insert(0, $"{(fallas == 0 ? "OK" : "FALLO")} fallas={fallas} fotos={fotos}\n");
            File.WriteAllText(Path.Combine(carpeta, "manual.txt"), informe.ToString());
            Debug.Log("[EntradaSimuladaMoba]\n" + informe);
#if UNITY_EDITOR
            UnityEditor.EditorApplication.Exit(fallas == 0 ? 0 : 1);
#else
            Application.Quit(fallas == 0 ? 0 : 1);
#endif
        }
    }
}
