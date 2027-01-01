using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;
using SP.Actors;
using SP.Core;
using SP.Combat;
using SP.Player;
using SP.CameraSystem;
using SP.Tutorial;

using static SP.EditorTools.DedosDePrueba;

namespace SP.EditorTools
{
    // Fase 6: juega el tutorial basico entero SOLO con toques de una pantalla tactil virtual, sin teclado ni mouse conectados.
    // Informe en Logs/tutorial_tactil/informe.txt y capturas 1600x720 de cada paso.
    //   XVFB=1 Tools/Linux/unity_cola.sh tutactil -executeMethod SP.EditorTools.JugarTutorialTactil.Correr   (SIN -quit)
    public static class JugarTutorialTactil
    {
        const string Clave = "sp_tutorial_tactil", Salida = "Logs/tutorial_tactil";
        static IEnumerator rutina;
        static readonly List<string> informe = new List<string>();
        static int fallas;
        static float limite;
        static readonly List<string> prohibidos = new List<string>();

        public static void Correr()
        {
            SessionState.SetBool(Clave, true);
            GrabadorDeJuego.PrepararPantalla();
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/SC_Tutorial.unity");
            EditorApplication.isPlaying = true;
        }

        // Antes de que la escena arme su interfaz ya es un celular (los dibujos y textos de una sola vez salen tactiles).
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void ComoCelular()
        {
            if (!SessionState.GetBool(Clave, false)) return;
            MandoTactilVista.Forzar = true; SP.Core.EscalaDeUi.TactilDePrueba = true;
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
            if (!EditorApplication.isPlaying) return;
            if (rutina == null)
            {
                Directory.CreateDirectory(Salida);
                Application.runInBackground = true;
                InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                limite = Time.realtimeSinceStartup + (GrabadorDeJuego.Pedido ? 4000f : 1500f);
                MandoTactilVista.Forzar = true;
                SP.Core.EscalaDeUi.TactilDePrueba = true;
                rutina = Aplanar(Jugar());
            }
            GrabadorDeJuego.Cuadro();
            EditorApplication.QueuePlayerLoopUpdate();
            bool sigue;
            try { sigue = rutina.MoveNext() && Time.realtimeSinceStartup < limite; }
            catch (Exception e) { Anotar(false, "excepcion: " + e); sigue = false; }
            if (sigue) return;
            if (Time.realtimeSinceStartup >= limite) Anotar(false, "se acabo el tiempo");
            informe.Insert(0, (fallas == 0 ? "OK" : "FALLO") + $" {fallas} fallas");
            File.WriteAllLines(Salida + "/informe.txt", informe);
            GrabadorDeJuego.Terminar();
            SessionState.SetBool(Clave, false);
            EditorApplication.update -= Paso;
            EditorApplication.Exit(fallas == 0 ? 0 : 1);
        }

        static void Informe(string t) { informe.Add("      " + t); Debug.Log("[TutTactil] " + t); }
        static void Anotar(bool bien, string t)
        {
            if (!bien) fallas++;
            informe.Add((bien ? "OK    " : "FALLA ") + t);
            Debug.Log("[TutTactil] " + informe[informe.Count - 1]);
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

        static bool Siguio(string id) => Tut.Terminado || Tut.PasoActual == null || Tut.PasoActual.Id != id || Tut.PasoActual.Subs.All(s => s.Hecha);   // hecho: no se sigue apretando en la pausa entre pasos

        static IEnumerator Jugar()
        {
            Time.captureDeltaTime = 1f / 30f;
            var t0 = Time.realtimeSinceStartup + 120f;
            while ((Tut == null || Tut.PasoActual == null || Mando == null || Mando.Brain.Current == null) && Time.realtimeSinceStartup < t0) yield return null;
            if (Tut == null || Tut.PasoActual == null) { Anotar(false, "el tutorial no arranco"); yield break; }
            foreach (var d in InputSystem.devices.ToArray()) if (d is Keyboard || d is Mouse) InputSystem.RemoveDevice(d);
            DedosDePrueba.Conectar();
            MandoTactilVista.Asegurar();
            MandoTactilVista.Forzar = true;
            yield return Cuadros(5);
            GrabadorDeJuego.EmpezarSiSePidio("tutorial");
            Anotar(InputSystem.devices.All(d => !(d is Keyboard || d is Mouse) || d.name.EndsWith("PantallaTactil")), "sin teclado ni mouse reales conectados");

            while (!Tut.Terminado)
            {
                var paso = Tut.PasoActual;
                if (paso == null) { yield return Cuadros(5); continue; }
                string id = paso.Id;
                int indice = Tut.Indice;
                yield return Cuadros(20);
                Revisar(id);
                yield return DedosDePrueba.Foto(Salida, $"paso{indice + 1:00}_{id}");
                float fin = Time.time + 120f;
                while (!Siguio(id) && Time.time < fin) yield return Hacer(id);
                bool bien = Siguio(id);
                Anotar(bien, $"paso {indice + 1}/{Tut.Total} '{id}'" + (bien ? "" : " NO se completo: " + string.Join(", ", paso.Subs.Where(s => !s.Hecha).Select(s => s.Texto))));
                if (!bien) yield break;
                if (id == "victoria") break;
                float espera = Time.time + 8f;
                while (Tut.Indice == indice && !Tut.Terminado && Time.time < espera) yield return null;
            }
            yield return Cuadros(30);
            Anotar(Tut.Terminado || Tut.PasoActual?.Id == "victoria", "tutorial completado con el dedo");
            yield return DedosDePrueba.Foto(Salida, "final");
        }

        // Ningun texto visible del tutorial nombra teclado ni mouse.
        static void Revisar(string paso)
        {
            var mal = new System.Text.RegularExpressions.Regex(@"W A S D|WASD|MOUSE|[Cc]lic|CLIC|\[[A-Z0-9]\]|\bTAB\b|\[TAB\]|SHIFT|[Tt]ecla|\[F\d\]");
            foreach (var tx in UnityEngine.Object.FindObjectsByType<Text>(FindObjectsInactive.Exclude))
                if (tx.canvas != null && tx.canvas.enabled && tx.color.a > 0.05f && mal.IsMatch(tx.text ?? "") && !tx.text.Contains("reportar BUG"))   // herramienta de desarrollo, no sale en la publicacion
                    if (!prohibidos.Contains(tx.text)) { prohibidos.Add(tx.text); Anotar(false, $"en '{paso}' se lee teclado/mouse ({tx.name}): {tx.text.Replace('\n', ' ')}"); }
        }

        static IEnumerator Hacer(string id)
        {
            var d = D;
            switch (id)
            {
                case "camara":
                {
                    var a = PuntoDeMirar;
                    foreach (var delta in new[] { new Vector2(20f, 0f), new Vector2(-20f, 0f), new Vector2(0f, 10f), new Vector2(0f, -10f) })
                    {
                        int f = Apoyar(a); yield return Cuadros(2);
                        Mover(f, a + delta * d.PixelesPorMm); yield return Cuadros(2);
                        Levantar(f, a + delta * d.PixelesPorMm); yield return Cuadros(3);
                    }
                    break;
                }
                case "wasd":
                    foreach (var dir in new[] { Vector2.up, Vector2.left, Vector2.down, Vector2.right })
                    {
                        int f = Apoyar(d.StickCentro); yield return Cuadros(2);
                        Mover(f, d.StickCentro + dir * d.StickRadio * 0.9f); yield return Cuadros(20);
                        Levantar(f, d.StickCentro); yield return Cuadros(3);
                    }
                    break;
                case "disparar":
                {
                    var blanco = Tut.Dummy;
                    if (blanco != null) yield return Mirar(blanco.transform.position + Vector3.up * 0.4f);
                    var p = Boton(BotonTactil.Disparar);
                    int f = Apoyar(p); yield return Cuadros(30); Levantar(f, p); yield return Cuadros(5);
                    if (Yo.Weapon.CurrentAmmo <= 0) yield return Tocar(Boton(BotonTactil.Recargar));
                    break;
                }
                case "cambiar":
                    yield return Tocar(Boton(BotonTactil.CambiarSoldado));
                    yield return Cuadros(30);
                    break;
                case "cuchillo":
                {
                    var e = Tut.EnemigoCuchillo;
                    if (e == null) { yield return Cuadros(10); break; }
                    yield return Caminar(() => e.transform.position, 1.6f);
                    yield return Mirar(e.transform.position + Vector3.up * 0.4f, 6);
                    yield return Tocar(Boton(BotonTactil.Cuchillo));
                    yield return Cuadros(15);
                    break;
                }
                case "reanimar":
                {
                    var caido = UnityEngine.Object.FindObjectsByType<Soldier>(FindObjectsInactive.Exclude)
                        .FirstOrDefault(s => s != Yo && s.Team == TeamId.Player && s.Health != null && !s.Health.IsAlive);
                    if (caido == null) { yield return Cuadros(10); break; }
                    yield return Caminar(() => caido.transform.position, 1.4f);
                    yield return Mirar(caido.transform.position, 6);
                    var p = Boton(BotonTactil.Interactuar);
                    int f = Apoyar(p);
                    float fin = Time.realtimeSinceStartup + 8f;   // el mantener se mide en tiempo real
                    while (!Siguio(id) && !Tut.Flags.aliadoReanimado && Time.realtimeSinceStartup < fin) yield return null;
                    Informe($"reanimar: caido {caido.DisplayName} a {Distancia(caido.transform.position):0.0} m, usar={KeyBindings.IsPressed(KeyBindings.Interactuar)} vivo={caido.Health.IsAlive}");
                    Levantar(f, p); yield return Cuadros(5);
                    break;
                }
                case "rts":
                {
                    var vista = PerfilesEnPantalla.CentroDe("VISTA");
                    if (vista == null) { yield return Cuadros(10); break; }
                    if (Mando.Rig.Mode == ControlMode.Fps || Tut.Flags.ordenDeMoverARts)
                    {
                        yield return Tocar(vista.Value);
                        yield return Cuadros(60);
                    }
                    else
                    {
                        yield return DedosDePrueba.Foto(Salida, "rts_vista_tactica");
                        var cam = CamaraPrincipal.Actual;
                        Vector2 p = cam.WorldToScreenPoint(Tut.ZonaA.transform.position);
                        Anotar(p.x > 0 && p.x < Screen.width && p.y > 0 && p.y < Screen.height, $"el circulo verde esta en pantalla ({p.x:0},{p.y:0})");
                        yield return Tocar(p);
                        yield return Cuadros(90);
                    }
                    break;
                }
                case "entrar_tanque":
                {
                    var v = Mando.Vehicle;
                    yield return Caminar(() => v.transform.position, Mando.RadioDeInteraccion * 0.8f);
                    yield return Tocar(Boton(BotonTactil.Interactuar));
                    yield return Cuadros(30);
                    break;
                }
                case "canon_simple":
                {
                    if (!Tut.Flags.enLaTorreta)
                    {
                        var c = PerfilesEnPantalla.CentroDe("CAÑÓN");
                        if (c != null) yield return Tocar(c.Value);
                        yield return Cuadros(30);
                        yield return DedosDePrueba.Foto(Salida, "canon_en_vehiculo");
                        break;
                    }
                    var e = UnityEngine.Object.FindObjectsByType<Soldier>(FindObjectsInactive.Exclude)
                        .Where(s => s.Team == TeamId.Enemy && s.Health != null && s.Health.IsAlive)
                        .OrderBy(s => (s.transform.position - Mando.Vehicle.transform.position).sqrMagnitude).FirstOrDefault();
                    var fuego = PerfilesEnPantalla.CentroDe("FUEGO");
                    if (e == null || fuego == null) { yield return Cuadros(10); break; }
                    yield return Mirar(e.transform.position, 10);
                    yield return Cuadros(20);
                    yield return Tocar(fuego.Value);
                    yield return Cuadros(40);
                    break;
                }
                default:
                    yield return Cuadros(30);
                    break;
            }
        }
    }
}
