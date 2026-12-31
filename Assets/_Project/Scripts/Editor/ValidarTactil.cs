using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;
using SP.Combat;
using SP.Core;
using SP.Player;
using SP.Zombis;

namespace SP.EditorTools
{
    // Juega de verdad (Play Mode) el capitulo 1 de Sal Negra con una pantalla tactil virtual: cada accion entra como evento de toque del
    // Input System y se mide lo que le pasa al soldado. Despues fotografia la partida con la capa tactil en varios tamanos y mide, sobre
    // la interfaz real de la partida, si algun control queda encima de un elemento del HUD. Resultado en Temp/tactil_validacion.txt.
    //   XVFB=1 Tools/Linux/unity_cola.sh tactil -executeMethod SP.EditorTools.ValidarTactil.Correr -salida <carpeta> [-capitulo 1]
    // (SIN -quit: sale solo). No reemplaza la prueba con un dedo en un telefono real, que no se hizo.
    public static class ValidarTactil
    {
        const string Clave = "sp_validar_tactil";
        const string Resultado = "Temp/tactil_validacion.txt";
        static readonly (int w, int h)[] Res = { (360, 640), (640, 360), (768, 1024), (1024, 768), (1920, 1080), (1080, 1920), (2560, 1440) };

        static IEnumerator rutina;
        static string salida;
        static float limite;
        static int fallas;
        static readonly List<string> informe = new List<string>();
        static Camera camaraUi;
        static RenderTexture rtMundo, rtUi;
        static RawImage fondoMundo;
        static Touchscreen pantalla;
        static readonly List<TouchState> pendientes = new List<TouchState>();
        static bool enganchado;

        public static void Correr()
        {
            SessionState.SetBool(Clave, true);
            EditorSceneManager.OpenScene(Operacion ? "Assets/_Project/Scenes/SC_Operacion.unity" : "Assets/_Project/Scenes/Zombis/" + ModoZombi.Escena(Capitulo()) + ".unity");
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
        // -operacion: en vez de Sal Negra, la campana (SC_Operacion, objetivo 1): solo fotos y medida de encimes contra su HUD.
        static bool Operacion => Array.IndexOf(Environment.GetCommandLineArgs(), "-operacion") >= 0;
        static string prefijo = "";
        static int Capitulo() => int.TryParse(Arg("-capitulo"), out int c) ? c : 1;

        static void Paso()
        {
            if (!EditorApplication.isPlaying) return;
            if (rutina == null)
            {
                salida = Arg("-salida") ?? "Logs/tactil";
                Directory.CreateDirectory(salida);
                Application.runInBackground = true;
                InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                limite = Time.realtimeSinceStartup + 1200f;
                rutina = Aplanar(Operacion ? EnLaOperacion() : Todo());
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
            File.WriteAllLines(Path.Combine(salida, Operacion ? "validacion_operacion.txt" : "validacion.txt"), informe);
            SessionState.SetBool(Clave, false);
            EditorApplication.update -= Paso;
            EditorApplication.Exit(fallas == 0 ? 0 : 1);
        }

        static void Anotar(bool bien, string texto)
        {
            if (!bien) fallas++;
            var linea = (bien ? "OK    " : "FALLA ") + texto;
            informe.Add(linea);
            Debug.Log("[Tactil] " + linea);
        }
        static void Dato(string texto) { informe.Add("      " + texto); Debug.Log("[Tactil] " + texto); }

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
        static IEnumerator Segundos(float s) { float t = Time.time + s; float real = Time.realtimeSinceStartup + s * 6f + 5f; while (Time.time < t && Time.realtimeSinceStartup < real) yield return null; }
        static IEnumerator Esperar(Func<bool> listo, float tope)
        {
            float t = Time.realtimeSinceStartup + tope;
            while (!listo() && Time.realtimeSinceStartup < t) yield return null;
        }

        // ------------------------------------------------------------ dedos
        // Encolado desde el Editor el evento se lo come su propia actualizacion: se encola justo antes de la del juego.
        static void PrepararPantalla()
        {
            if (pantalla == null || !pantalla.added) pantalla = InputSystem.AddDevice<Touchscreen>("PantallaTactilDeValidacion");
            if (enganchado) return;
            enganchado = true;
            InputSystem.onBeforeUpdate += () =>
            {
                if (InputState.currentUpdateType != InputUpdateType.Dynamic || pantalla == null || pendientes.Count == 0) return;
                foreach (var t in pendientes) InputSystem.QueueStateEvent(pantalla, t);
                pendientes.Clear();
            };
        }

        static void Dedo(int id, Vector2 pos, UnityEngine.InputSystem.TouchPhase fase) => pendientes.Add(new TouchState { touchId = id, phase = fase, position = pos });
        static int siguienteDedo = 100;

        static IEnumerator Tocar(Vector2 pos, int cuadros = 4)
        {
            int id = siguienteDedo++;
            Dedo(id, pos, UnityEngine.InputSystem.TouchPhase.Began);
            yield return Cuadros(cuadros);
            Dedo(id, pos, UnityEngine.InputSystem.TouchPhase.Ended);
            yield return Cuadros(3);
        }

        static Vector2 PuntoLibre(DisposicionTactil d)
        {
            for (float y = 0.9f; y > 0.2f; y -= 0.05f)
                for (float x = 0.9f; x > 0.1f; x -= 0.05f)
                {
                    var p = new Vector2(d.Segura.xMin + d.Segura.width * x, d.Alto * y);
                    if (d.ZonaStick.Contains(p)) continue;
                    bool libre = true;
                    for (int i = 0; i < DisposicionTactil.Botones && libre; i++) if ((p - d.Centro[i]).magnitude < d.Radio[i] * 1.6f) libre = false;
                    if (libre) return p;
                }
            return new Vector2(d.Ancho * 0.5f, d.Alto * 0.5f);
        }

        // ------------------------------------------------------------ la campana (HUD de la Operacion)
        static IEnumerator EnLaOperacion()
        {
            prefijo = "operacion_";
            Time.captureDeltaTime = 1f / 30f;
            yield return Esperar(() => SP.Operacion.OperacionDirector.Instancia != null, 120f);
            yield return Cuadros(10);
            Dato(OperacionPrueba.Arrancar(1));
            yield return Esperar(() => PlayerInputDriver.Activo != null && PlayerInputDriver.Activo.enabled && PlayerInputDriver.Activo.Brain != null && PlayerInputDriver.Activo.Brain.Current != null
                && PlayerInputDriver.Activo.Rig != null && PlayerInputDriver.Activo.Rig.Mode == SP.CameraSystem.ControlMode.Fps, 120f);
            var drv = PlayerInputDriver.Activo;
            if (drv == null || drv.Brain == null || drv.Brain.Current == null) { Anotar(false, "la Operacion no arranco con un soldado a pie"); yield break; }
            yield return Segundos(3f);
            ModoDios.Poner(true);
            yield return Foto("antes");
            PrepararPantalla();
            yield return Cuadros(3);
            MandoTactilVista.Forzar = true;
            yield return Cuadros(4);
            var vista = MandoTactilVista.Instancia;
            Anotar(vista != null && MandoTactil.Activo && vista.Visible, "en la Operacion la capa aparece con un soldado a pie");
            if (vista == null) yield break;
            var d = vista.Disposicion; var s = drv.Brain.Current;
            Vector3 p0 = s.transform.position;
            Dedo(1, d.StickCentro, UnityEngine.InputSystem.TouchPhase.Began); yield return Cuadros(2);
            Dedo(1, d.StickCentro + Vector2.up * d.StickRadio * 0.7f, UnityEngine.InputSystem.TouchPhase.Moved);
            yield return Segundos(1f);
            Dedo(1, d.StickCentro, UnityEngine.InputSystem.TouchPhase.Ended); yield return Cuadros(3);
            Anotar((s.transform.position - p0).magnitude > 1f, $"en la Operacion el stick mueve al soldado {(s.transform.position - p0).magnitude:0.00} m");
            yield return Foto("despues");
            MandoTactilVista.ToquesDePrueba.Clear();
            ModoDios.Poner(false);
        }

        // ------------------------------------------------------------ el guion
        static IEnumerator Todo()
        {
            Time.captureDeltaTime = 1f / 30f;
            PartidaGuardada.ModoPrueba = true;
            GuardadoZombi.RutaDePrueba = "Temp/partida_tactil.json";
            GuardadoZombi.Continuando = false;
            SalNegraDirector.Automatica = false; SalNegraDirector.SinCine = true;
            SceneLoader.CargarDirecto(ModoZombi.Escena(Capitulo()));
            yield return Cuadros(5);
            yield return Esperar(() => SalNegraDirector.Activo != null && SalNegraDirector.Activo.Nivel != null && PlayerInputDriver.Activo != null && PlayerInputDriver.Activo.enabled
                && PlayerInputDriver.Activo.Brain != null && PlayerInputDriver.Activo.Brain.Current != null && !SalNegraDirector.Activo.Cine.Activa, 120f);
            var drv = PlayerInputDriver.Activo;
            var dir = SalNegraDirector.Activo;
            if (drv == null || dir == null || drv.Brain.Current == null) { Anotar(false, "la partida no arranco (sin mando o sin director)"); yield break; }
            yield return Segundos(1.5f);
            bool dios = ModoDios.Activo; ModoDios.Poner(false);   // con modo dios las balas y las granadas no se gastan y no habria que medir
            var escalador = drv.PauseRef != null ? drv.PauseRef.HudScaler : null;
            if (escalador != null) Dato($"HUD: referencia {escalador.referenceResolution}, modo {escalador.screenMatchMode}, match {escalador.matchWidthOrHeight}, escala {escalador.GetComponent<Canvas>().scaleFactor:0.000}");
            Dato($"pantalla del editor: {Screen.width}x{Screen.height}, dpi {Screen.dpi:0}; soldado: {drv.Brain.Current.DisplayName}");

            // Sin pantalla tactil la capa no existe.
            Anotar(MandoTactilVista.Instancia == null && !MandoTactil.Activo, "sin pantalla tactil la capa no existe (teclado y mouse como siempre)");
            yield return Foto("antes");

            // Aparece una pantalla tactil: en una computadora la capa espera al primer toque.
            PrepararPantalla();
            yield return Cuadros(3);
            Anotar(MandoTactilVista.Instancia != null && !MandoTactil.Activo, "con pantalla tactil en una computadora la capa espera al primer toque");
            if (MandoTactilVista.Instancia == null) yield break;
            var vista = MandoTactilVista.Instancia;
            yield return Tocar(new Vector2(Screen.width * 0.5f, Screen.height * 0.6f));
            yield return Cuadros(2);
            Anotar(MandoTactil.Activo && vista.Visible, "al primer toque la capa aparece");
            if (!MandoTactil.Activo) { MandoTactilVista.Forzar = true; yield return Cuadros(2); }
            var d = vista.Disposicion;
            if (d == null) { Anotar(false, "la capa no calculo su disposicion"); yield break; }
            Dato($"disposicion en {d.Ancho:0}x{d.Alto:0}: boton {d.Diametro:0} px ({d.Diametro / d.PixelesPorMm:0.0} mm), grilla {(d.Angosta ? "angosta" : "ancha")}");
            var s = drv.Brain.Current;

            // 1. Stick adelante 1 s: el soldado camina hacia su frente.
            Vector3 p0 = s.transform.position, frente = s.transform.forward;
            Dedo(1, d.StickCentro, UnityEngine.InputSystem.TouchPhase.Began); yield return Cuadros(2);
            Dedo(1, d.StickCentro + Vector2.up * d.StickRadio * 0.7f, UnityEngine.InputSystem.TouchPhase.Moved);
            yield return Segundos(1f);
            float avance = Vector3.Dot(s.transform.position - p0, frente);
            Anotar(avance > 1f, $"stick adelante 1 s: el soldado avanza {avance:0.00} m");
            // 2. Sin soltar el stick, otro dedo arrastra 10 mm a la derecha: gira.
            float yaw0 = s.transform.eulerAngles.y;
            var libre = PuntoLibre(d);
            Dedo(2, libre, UnityEngine.InputSystem.TouchPhase.Began); yield return Cuadros(2);
            for (int i = 1; i <= 5; i++) { Dedo(2, libre + new Vector2(2f * i, 0f) * d.PixelesPorMm, UnityEngine.InputSystem.TouchPhase.Moved); yield return Cuadros(1); }
            yield return Cuadros(2);
            float giro = Mathf.DeltaAngle(yaw0, s.transform.eulerAngles.y);
            float esperado = 10f * MandoTactil.GradosPorMm * (drv.LookSensitivity / 0.15f);
            Anotar(Mathf.Abs(giro - esperado) < esperado * 0.15f, $"arrastrar 10 mm con el stick apretado: gira {giro:0.0} grados (se esperan {esperado:0.0})");
            // 3. Tercer dedo en FUEGO: dispara mientras camina y gira (multitoque real).
            int balas0 = s.Weapon.CurrentAmmo; Vector3 p1 = s.transform.position;
            Dedo(3, d.Centro[(int)BotonTactil.Disparar], UnityEngine.InputSystem.TouchPhase.Began);
            yield return Segundos(0.8f);
            int balas1 = s.Weapon.CurrentAmmo;
            Anotar(balas1 < balas0 && (s.transform.position - p1).magnitude > 0.5f, $"tres dedos a la vez: dispara ({balas0} -> {balas1} balas) mientras sigue caminando ({(s.transform.position - p1).magnitude:0.00} m)");
            Dedo(3, d.Centro[(int)BotonTactil.Disparar], UnityEngine.InputSystem.TouchPhase.Ended);
            Dedo(2, libre, UnityEngine.InputSystem.TouchPhase.Ended);
            Dedo(1, d.StickCentro, UnityEngine.InputSystem.TouchPhase.Ended);
            yield return Cuadros(4);
            Vector3 p2 = s.transform.position; int balas2 = s.Weapon.CurrentAmmo;
            yield return Segundos(0.5f);
            Anotar((s.transform.position - p2).magnitude < 0.05f && s.Weapon.CurrentAmmo == balas2, "al levantar los dedos deja de caminar y de disparar");
            // 4. RECARGA.
            yield return Tocar(d.Centro[(int)BotonTactil.Recargar]);
            bool recargo = s.Weapon.IsReloading;
            yield return Esperar(() => !s.Weapon.IsReloading, 8f);
            Anotar(recargo && s.Weapon.CurrentAmmo > balas2, $"RECARGA: recarga ({balas2} -> {s.Weapon.CurrentAmmo} balas)");
            // 5. ARMA.
            var arma0 = s.Weapon.CurrentWeaponKind;
            yield return Tocar(d.Centro[(int)BotonTactil.CambiarArma]);
            Anotar(s.Weapon.CurrentWeaponKind != arma0, $"ARMA: cambia de {arma0} a {s.Weapon.CurrentWeaponKind}");
            // 6. MIRA (alterna).
            yield return Tocar(d.Centro[(int)BotonTactil.Apuntar]); yield return Cuadros(3);
            bool zoom1 = drv.Rig.EstaConZoom;
            yield return Tocar(d.Centro[(int)BotonTactil.Apuntar]); yield return Cuadros(3);
            Anotar(zoom1 && !drv.Rig.EstaConZoom, "MIRA: un toque hace zoom y otro lo saca");
            // 7. AGACHAR (alterna).
            yield return Tocar(d.Centro[(int)BotonTactil.Agachar]); yield return Cuadros(3);
            bool agachado = s.Motor.IsCrouching;
            yield return Tocar(d.Centro[(int)BotonTactil.Agachar]); yield return Cuadros(3);
            Anotar(agachado && !s.Motor.IsCrouching, "AGACHAR: un toque agacha y otro levanta");
            // 8. SALTO.
            bool salto = false;
            int idSalto = siguienteDedo++;
            Dedo(idSalto, d.Centro[(int)BotonTactil.Saltar], UnityEngine.InputSystem.TouchPhase.Began);
            for (int i = 0; i < 12 && !salto; i++) { yield return Cuadros(1); salto |= s.Motor.IsJumping; }
            Dedo(idSalto, d.Centro[(int)BotonTactil.Saltar], UnityEngine.InputSystem.TouchPhase.Ended);
            yield return Esperar(() => !s.Motor.IsJumping, 4f);
            Anotar(salto, "SALTO: salta");
            // 9. CUCHILLO (el enfriamiento del cuchillo arranca).
            var campoCuchillo = typeof(WeaponHolder).GetField("knifeCooldownTimer", BindingFlags.Instance | BindingFlags.NonPublic);
            yield return Segundos(1.2f);
            float enfriamiento0 = campoCuchillo != null ? (float)campoCuchillo.GetValue(s.Weapon) : -1f;
            yield return Tocar(d.Centro[(int)BotonTactil.Cuchillo], 2);
            float enfriamiento1 = campoCuchillo != null ? (float)campoCuchillo.GetValue(s.Weapon) : -1f;
            Anotar(campoCuchillo != null && enfriamiento0 <= 0f && enfriamiento1 > 0f, $"CUCHILLO: da la cuchillada (enfriamiento {enfriamiento0:0.00} -> {enfriamiento1:0.00} s)");
            // 10. GRANADA: mantener muestra la curva; se apunta arrastrando desde el mismo boton; soltar la lanza.
            int granadas0 = s.Weapon.Granadas, lanzadas0 = drv.GranadasLanzadasPorElJugador;
            int idGranada = siguienteDedo++;
            Vector2 pg = d.Centro[(int)BotonTactil.Granada];
            Dedo(idGranada, pg, UnityEngine.InputSystem.TouchPhase.Began); yield return Cuadros(6);
            bool apuntando = drv.GranadaApuntando;
            float yawG = s.transform.eulerAngles.y;
            Dedo(idGranada, pg + new Vector2(3f, 0f) * d.PixelesPorMm, UnityEngine.InputSystem.TouchPhase.Moved); yield return Cuadros(4);
            float giroG = Mathf.DeltaAngle(yawG, s.transform.eulerAngles.y);
            Dedo(idGranada, pg + new Vector2(3f, 0f) * d.PixelesPorMm, UnityEngine.InputSystem.TouchPhase.Ended); yield return Cuadros(6);
            Anotar(apuntando && giroG > 3f && drv.GranadasLanzadasPorElJugador == lanzadas0 + 1 && s.Weapon.Granadas == granadas0 - 1,
                $"GRANADA: mantener apunta ({apuntando}), arrastrar gira {giroG:0.0} grados y soltar la lanza (quedan {s.Weapon.Granadas} de {granadas0})");
            yield return Segundos(4f);
            // 11. USAR: abre la puerta del refugio (la misma comprobacion que hace la partida con la tecla [E]).
            var n = dir.Nivel;
            if (n.PuertaInicio != null && n.Fase != FaseDelNivel.Fusibles)
            {
                dir.Yo.Teletransportar(n.PuertaInicio.transform.position - Vector3.forward * 1.2f + Vector3.up * 0.3f);
                yield return Segundos(0.6f);
                float t0 = Time.realtimeSinceStartup;
                while (n.Fase != FaseDelNivel.Fusibles && Time.realtimeSinceStartup - t0 < 25f) yield return Tocar(d.Centro[(int)BotonTactil.Interactuar], 3);
                Anotar(n.Fase == FaseDelNivel.Fusibles, "USAR: abre la puerta del refugio");
            }
            else Dato("USAR: la puerta ya estaba abierta, no se probo");
            // 12. SOLDADO: un toque pasa al companero mas cercano.
            var antes = drv.Brain.Current;
            yield return Tocar(d.Centro[(int)BotonTactil.CambiarSoldado], 3);
            yield return Segundos(0.6f);
            Anotar(drv.Brain.Current != antes && drv.Brain.Current != null, $"SOLDADO: un toque pasa de {antes.DisplayName} a {(drv.Brain.Current != null ? drv.Brain.Current.DisplayName : "nadie")}");
            yield return Esperar(() => !drv.IsHandlingDeath && MandoTactil.Activo, 6f);
            // 13. PAUSA: abre la pausa, la capa se va; CONTINUAR se toca con el dedo y la partida sigue.
            yield return Tocar(d.Centro[(int)BotonTactil.Pausa], 3);
            yield return Cuadros(4);
            bool pausado = drv.PauseRef != null && drv.PauseRef.IsPaused;
            Anotar(pausado && !MandoTactil.Activo && !vista.Visible, "PAUSA: abre la pausa y la capa tactil desaparece");
            if (pausado)
            {
                yield return Foto("pausa", false);
                var continuar = UnityEngine.Object.FindObjectsByType<Button>(FindObjectsInactive.Exclude).FirstOrDefault(b =>
                    b.GetComponentInChildren<Text>() != null && b.GetComponentInChildren<Text>().text.ToUpperInvariant().Contains("CONTINUAR"));
                if (continuar == null) Anotar(false, "no se encontro el boton CONTINUAR de la pausa");
                else
                {
                    var esquinas = new Vector3[4]; ((RectTransform)continuar.transform).GetWorldCorners(esquinas);
                    Vector2 centro = (esquinas[0] + esquinas[2]) * 0.5f;
                    float yawP = drv.Brain.Current.transform.eulerAngles.y;
                    yield return Tocar(centro, 4);
                    yield return Cuadros(6);
                    Anotar(!drv.PauseRef.IsPaused, "CONTINUAR se toca con el dedo y la pausa se cierra");
                    Anotar(Mathf.Abs(Mathf.DeltaAngle(yawP, drv.Brain.Current.transform.eulerAngles.y)) < 0.5f, "tocar un boton de la interfaz no gira la camara");
                    if (drv.PauseRef.IsPaused) { drv.PauseRef.OnContinueClicked(); yield return Cuadros(4); }
                }
            }
            yield return Esperar(() => MandoTactil.Activo, 5f);

            // Fotos con la capa en cada tamano, con dedos apoyados (stick a la derecha y FUEGO), y medida de encimes con el HUD real.
            MandoTactilVista.Forzar = true;
            yield return Cuadros(3);
            Dato($"antes de las fotos: activa={MandoTactil.Activo} visible={vista.Visible} modo={drv.Rig.Mode} asiento={drv.CurrentSeat} muerte={drv.IsHandlingDeath} pausa={drv.PauseRef.IsPaused} ayuda={drv.PauseRef.IsControlsOverlayOpen} final={(drv.Outcome != null && drv.Outcome.IsShowing)} soldado={(drv.Brain.Current != null ? drv.Brain.Current.DisplayName : "nadie")} mando={drv.enabled}");
            ScreenCapture.CaptureScreenshot(Path.Combine(salida, "pantalla_del_editor.png"));
            yield return Cuadros(3);
            yield return Foto("despues");
            MandoTactilVista.ToquesDePrueba.Clear();
            ModoDios.Poner(dios);
        }

        // ------------------------------------------------------------ fotos (mismo metodo que RecorridoDeModos)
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

        static readonly Dictionary<Canvas, (RenderMode, Camera)> lienzosPrevios = new Dictionary<Canvas, (RenderMode, Camera)>();

        static IEnumerator Foto(string nombre, bool medir = true)
        {
            Preparar();
            var principal0 = CamaraPrincipal.Actual;
            foreach (var (w, h) in Res)
            {
                var (m, u) = (rtMundo, rtUi);
                rtMundo = new RenderTexture(w, h, 24); rtUi = new RenderTexture(w, h, 24);
                camaraUi.targetTexture = rtUi; camaraUi.orthographicSize = h / 2f;
                if (m != null) { m.Release(); u.Release(); UnityEngine.Object.DestroyImmediate(m); UnityEngine.Object.DestroyImmediate(u); }
                var principal = CamaraPrincipal.Actual;
                if (principal != null) principal.targetTexture = rtMundo;
                Convertir();
                yield return Cuadros(3);
                Convertir();
                // Dedos de muestra en este tamano: el stick empujado y FUEGO apretado (se ve el estado apretado en la foto).
                var vista = MandoTactilVista.Instancia;
                MandoTactilVista.ToquesDePrueba.Clear();
                if (vista != null && MandoTactil.Activo && nombre == "despues")
                {
                    var d = vista.Redisponer();
                    MandoTactilVista.ToquesDePrueba.Add(new ToqueTactil(901, d.StickCentro));
                    yield return Cuadros(1);
                    MandoTactilVista.ToquesDePrueba[0] = new ToqueTactil(901, d.StickCentro + new Vector2(0.75f, 0.2f) * d.StickRadio);
                    yield return Cuadros(2);
                }
                Canvas.ForceUpdateCanvases();
                principal = CamaraPrincipal.Actual;
                fondoMundo.texture = rtMundo;
                fondoMundo.enabled = principal != null;
                if (principal != null) { principal.targetTexture = rtMundo; principal.Render(); }
                camaraUi.Render();
                var previo = RenderTexture.active;
                RenderTexture.active = rtUi;
                var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, w, h), 0, 0); tex.Apply();
                RenderTexture.active = previo;
                File.WriteAllBytes($"{salida}/{prefijo}{nombre}_{w}x{h}.jpg", tex.EncodeToJPG(85));
                UnityEngine.Object.DestroyImmediate(tex);
                if (medir && nombre == "despues" && vista != null) Medir(vista, w, h);
                MandoTactilVista.ToquesDePrueba.Clear();
                yield return Cuadros(1);
            }
            // Todo vuelve a la pantalla (los toques simulados van en pixeles de pantalla).
            foreach (var kv in lienzosPrevios) if (kv.Key != null) { kv.Key.renderMode = kv.Value.Item1; kv.Key.worldCamera = kv.Value.Item2; }
            lienzosPrevios.Clear();
            var cam = CamaraPrincipal.Actual ?? principal0;
            if (cam != null) cam.targetTexture = null;
            fondoMundo.enabled = false;
            yield return Cuadros(3);
        }

        static void Convertir()
        {
            foreach (var c in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include))
            {
                if (!c.isRootCanvas || c.renderMode == RenderMode.WorldSpace || c.worldCamera == camaraUi) continue;
                if (!lienzosPrevios.ContainsKey(c)) lienzosPrevios[c] = (c.renderMode, c.worldCamera);
                c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = camaraUi; c.planeDistance = 1f;
            }
        }

        // Rectangulo en pixeles de la foto de lo que dibuja un grafico (para un texto, sus letras; no su caja).
        static bool RectDe(Graphic g, out Rect r)
        {
            r = default;
            var rt = g.rectTransform;
            Vector3 a, b;
            if (g is Text t)
            {
                if (string.IsNullOrWhiteSpace(t.text)) return false;
                var verts = t.cachedTextGenerator.verts;
                if (verts.Count == 0) return false;
                float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
                float k = 1f / t.pixelsPerUnit;
                for (int i = 0; i < verts.Count; i++) { var p = verts[i].position * k; x0 = Mathf.Min(x0, p.x); y0 = Mathf.Min(y0, p.y); x1 = Mathf.Max(x1, p.x); y1 = Mathf.Max(y1, p.y); }
                // Un texto que ajusta a su caja no dibuja fuera de ella a lo ancho (y el generador puede venir de otro tamano de pantalla).
                if (t.horizontalOverflow == HorizontalWrapMode.Wrap) { x0 = Mathf.Max(x0, rt.rect.xMin); x1 = Mathf.Min(x1, rt.rect.xMax); }
                if (t.verticalOverflow == VerticalWrapMode.Truncate) { y0 = Mathf.Max(y0, rt.rect.yMin); y1 = Mathf.Min(y1, rt.rect.yMax); }
                a = rt.TransformPoint(new Vector3(x0, y0)); b = rt.TransformPoint(new Vector3(x1, y1));
            }
            else
            {
                var e = new Vector3[4]; rt.GetWorldCorners(e); a = e[0]; b = e[2];
            }
            Vector2 pa = camaraUi.WorldToScreenPoint(a), pb = camaraUi.WorldToScreenPoint(b);
            r = Rect.MinMaxRect(Mathf.Min(pa.x, pb.x), Mathf.Min(pa.y, pb.y), Mathf.Max(pa.x, pb.x), Mathf.Max(pa.y, pb.y));
            return r.width > 1f && r.height > 1f;
        }

        static float Opacidad(Graphic g)
        {
            float a = g.color.a;
            foreach (var cg in g.GetComponentsInParent<CanvasGroup>()) a *= cg.alpha;
            return a;
        }

        // Los controles tactiles contra todo lo visible del HUD de la partida en ese tamano.
        static void Medir(MandoTactilVista vista, int w, int h)
        {
            // Los textos se regeneran a este tamano antes de medirlos (si no, sus letras vienen del tamano anterior).
            foreach (var t in UnityEngine.Object.FindObjectsByType<Text>(FindObjectsInactive.Exclude)) t.SetAllDirty();
            Canvas.ForceUpdateCanvases();
            var d = vista.Disposicion;
            var controles = new List<(string, Rect)> { ("stick", d.RectDelStick) };
            for (int i = 0; i < DisposicionTactil.Botones; i++) controles.Add((((BotonTactil)i).ToString(), d.RectDe((BotonTactil)i)));
            var pantalla = new Rect(0, 0, w, h);
            var choques = new List<string>();
            int mirados = 0, cortados = 0;
            var cortadosLista = new List<string>();
            foreach (var g in UnityEngine.Object.FindObjectsByType<Graphic>(FindObjectsInactive.Exclude))
            {
                if (!g.enabled || g.canvas == null || g.canvas.rootCanvas == vista.GetComponent<Canvas>() || g == fondoMundo) continue;
                if (!g.canvas.rootCanvas.enabled || g.canvas.rootCanvas.renderMode == RenderMode.WorldSpace) continue;
                // Fuera de la medida: lo que es de depuracion (modo dios, reporte de bug), las manchas del lente y las flechas que siguen a los aliados.
                string ruta = Ruta(g.transform);
                if (ruta.Contains("ModoDiosView") || ruta.Contains("SesionLog") || ruta.Contains("LenteSucia") || ruta.Contains("OffscreenAllies")) continue;
                if (Opacidad(g) < 0.08f || !RectDe(g, out var r)) continue;
                if (g is Image im && im.sprite == null && im.color.a < 0.2f) continue;
                if (r.width * r.height > 0.35f * w * h) continue;   // velos y vinetas de pantalla entera
                if (!r.Overlaps(pantalla)) continue;
                mirados++;
                if (g is Text && (r.xMin < -1f || r.xMax > w + 1f || r.yMin < -1f || r.yMax > h + 1f)) { cortados++; if (cortadosLista.Count < 6) cortadosLista.Add($"'{((Text)g).text.Replace('\n', ' ')}'"); }
                foreach (var (nombre, rc) in controles)
                    if (rc.Overlaps(r)) choques.Add($"{nombre} sobre {Ruta(g.transform)}");
            }
            choques = choques.Distinct().ToList();
            var cv = vista.GetComponent<Canvas>(); var crt = (RectTransform)cv.transform; var im0 = vista.transform.GetChild(0).GetComponent<Image>();
            Dato($"{w}x{h}: lienzo tactil modo={cv.renderMode} camara={(cv.worldCamera != null ? cv.worldCamera.name : "-")} activo={cv.enabled} tamano={cv.renderingDisplaySize} pixelRect={cv.pixelRect} rect={crt.rect} escala={crt.localScale} orden={cv.sortingOrder} hijo0={im0.rectTransform.anchoredPosition}/{im0.rectTransform.sizeDelta} color={im0.color} capa={vista.gameObject.layer} stick={d.RectDelStick} fuego={d.RectDe(BotonTactil.Disparar)}");
            foreach (var nombreHud in new[] { "Roster", "WeaponStatus", "MinimapBorder" })
            {
                var go = GameObject.Find(nombreHud);
                var gr = go != null ? go.GetComponent<RectTransform>() : null;
                if (gr == null) continue;
                var e = new Vector3[4]; gr.GetWorldCorners(e);
                Vector2 a = camaraUi.WorldToScreenPoint(e[0]), b = camaraUi.WorldToScreenPoint(e[2]);
                Dato($"{w}x{h}: {nombreHud} ocupa x {a.x:0}..{b.x:0}, y {a.y:0}..{b.y:0} (escala del HUD {d.EscalaDeHud:0.000})");
            }
            Anotar(choques.Count == 0, $"{w}x{h}: boton de {d.Diametro:0} px ({d.Diametro / d.PixelesPorMm:0.0} mm supuestos), {mirados} elementos del HUD mirados, {choques.Count} encimes" + (choques.Count == 0 ? "" : ": " + string.Join(" | ", choques.Take(8))));
            Anotar(cortados == 0, $"{w}x{h}: {cortados} textos del HUD cortados por el borde" + (cortados == 0 ? "" : ": " + string.Join(" | ", cortadosLista)));
        }

        static string Ruta(Transform t)
        {
            string s = t.name;
            for (int i = 0; i < 2 && t.parent != null; i++) { t = t.parent; s = t.name + "/" + s; }
            return s;
        }
    }
}
