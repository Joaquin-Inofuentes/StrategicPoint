using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using SP.Player;
using SP.Secuencias;
using SP.Vehicles;

namespace SP.EditorTools
{
    // Fase 4 (area C): con el juego en marcha, entra a cada modo donde se dispara, aprieta el clic derecho de un raton del sistema de
    // entrada y mide que la camara se acerca y vuelve; baja la vida de los vehiculos y mira que aparece el desgaste; deja capturas.
    //   XVFB=1 Tools/Linux/unity_cola.sh f4disparo -executeMethod SP.EditorTools.F4RecorridoDisparo.Correr -f4disparo [-f4solo Secuencia_Moto,SC_Dominio]
    // Informe: Logs/f4_disparo.tsv. Capturas: Logs/f4_disparo/<escena>_*.jpg
    public static class F4RecorridoDisparo
    {
        const string Argumento = "-f4disparo", Informe = "Logs/f4_disparo.tsv", Carpeta = "Logs/f4_disparo";
        static readonly string[] Escenas = { "Secuencia_Moto", "Secuencia_Lancha", "Secuencia_Artillero", "SC_Gameplay", "SC_Operacion", "SC_Dominio",
            "SC_Bandera_Rio", "SC_Zombi_N1", "SC_ZombiOlas_Estacion" };

        static Stack<IEnumerator> pila;
        static int ultimoCuadro = -1, fallas;
        static readonly StringBuilder informe = new StringBuilder("escena\tmodo\tfov_normal\tfov_zoom\tfov_al_soltar\tvehiculos\tcon_desgaste\tresultado\n");
        static Mouse raton;

        public static void Correr()
        {
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/SC_MainMenu.unity");
            EditorApplication.isPlaying = true;
        }

        [InitializeOnLoadMethod]
        static void Enganchar()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), Argumento) >= 0) EditorApplication.update += Avanzar;
        }

        static void Avanzar()
        {
            if (!EditorApplication.isPlaying || Time.frameCount < 3) return;
            EditorApplication.QueuePlayerLoopUpdate();
            if (Time.frameCount == ultimoCuadro) return;
            ultimoCuadro = Time.frameCount;
            if (pila == null) { pila = new Stack<IEnumerator>(); pila.Push(Recorrido()); }
            try
            {
                var actual = pila.Peek();
                if (!actual.MoveNext()) { pila.Pop(); return; }
                if (actual.Current is IEnumerator otro) pila.Push(otro);
            }
            catch (Exception e)
            {
                Debug.LogError("[F4Disparo] " + e);
                fallas++; pila.Pop();
                if (pila.Count == 0) Terminar();
            }
        }

        static IEnumerator Cuadros(int n) { for (int i = 0; i < n; i++) yield return null; }

        static IEnumerator Boton(bool derecho, int cuadros, bool izquierdo = false)
        {
            var e = new MouseState { position = new Vector2(Screen.width / 2f, Screen.height / 2f) };
            if (derecho) e = e.WithButton(MouseButton.Right);
            if (izquierdo) e = e.WithButton(MouseButton.Left);
            InputSystem.QueueStateEvent(raton, e);
            yield return Cuadros(cuadros);
        }

        static IEnumerator Recorrido()
        {
            Time.captureDeltaTime = 0.05f;
            Application.runInBackground = true;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            raton = InputSystem.AddDevice<Mouse>("RatonDePrueba");
            Directory.CreateDirectory(Carpeta);
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, "-f4solo");
            var elegidas = i >= 0 && i + 1 < a.Length ? a[i + 1].Split(',') : Escenas;
            foreach (var escena in elegidas)
            {
                var una = Una(escena);
                while (true)
                {
                    bool sigue;
                    try { sigue = una.MoveNext(); }
                    catch (Exception e) { Debug.LogError("[F4Disparo] " + escena + ": " + e); Fila(escena, "excepcion", 0, 0, 0, 0, 0, "FALLA " + e.GetType().Name); fallas++; break; }
                    if (!sigue) break;
                    yield return una.Current;
                }
                Time.timeScale = 1f; AudioListener.pause = false;
            }
            Terminar();
        }

        static IEnumerator Una(string escena)
        {
            InputSystem.QueueStateEvent(raton, new MouseState());
            SceneManager.LoadScene(escena);
            yield return Cuadros(60);
            var s = UnityEngine.Object.FindAnyObjectByType<Secuencia>();
            Camera camara;
            if (s != null)
            {
                for (int k = 0; k < 3 && s.Fase == FaseDeSecuencia.Intro; k++) s.TerminarCinematica();
                yield return Cuadros(20);
                camara = s.Camara;
            }
            else
            {
                var sal = SP.Zombis.SalNegraDirector.Activo;
                if (sal != null && sal.Cine != null && sal.Cine.Activa) sal.Cine.Cerrar();
                var intro = UnityEngine.Object.FindAnyObjectByType<SP.Mision.CinematicaDeIntro>();
                if (intro != null && intro.EnCurso) intro.Saltar();
                for (int k = 0; k < 600 && (PlayerInputDriver.Activo == null || PlayerInputDriver.Activo.Brain?.Current == null || Camera.main == null); k++) yield return null;
                yield return Cuadros(120);
                camara = PlayerInputDriver.Activo != null ? PlayerInputDriver.Activo.Rig.Cam : Camera.main;
            }

            string modo = s != null ? "secuencia" : "clasico";
            yield return Boton(false, 10);
            float normal = camara.fieldOfView;
            Foto(camara, escena + "_normal");
            if (s == null) Diagnosticar(escena + " sin zoom", camara);
            yield return Boton(true, 20);
            float conZoom = camara.fieldOfView;
            // Las campañas abren con un cartel o una entrada que todavia no lee el raton: se insiste hasta 30 s de juego.
            for (int k = 0; k < 600 && conZoom > normal * 0.8f; k += 20) { yield return Boton(false, 4); yield return Boton(true, 16); conZoom = camara.fieldOfView; }
            if (conZoom > normal * 0.8f)
            {
                var dr = PlayerInputDriver.Activo;
                Debug.Log($"[F4Disparo] diagnostico: raton={Mouse.current == raton} derecho={Mouse.current.rightButton.isPressed} driver={(dr != null ? dr.name : "-")} "
                    + $"modo={(dr != null ? dr.Rig.Mode.ToString() : "-")} zoom={(dr != null && dr.Rig.EstaConZoom)} vehiculo={(dr != null && dr.Vehicle != null)} escala={Time.timeScale} camaras={Camera.allCamerasCount}");
            }
            yield return Boton(true, 4, true);
            if (s != null) s.Hud.Cursor.Impacto(false);
            yield return Cuadros(1);
            Foto(camara, escena + "_zoom");
            if (s == null) Diagnosticar(escena + " con zoom", camara);
            yield return Boton(false, 25);
            float suelto = camara.fieldOfView;

            // Desgaste: cada vehiculo en un tramo distinto.
            int vehiculos = 0, gastados = 0;
            float[] tramos = { 0.65f, 0.45f, 0.28f, 0.12f };
            var lista = Vehicle.Todos.Where(v => v != null && v.gameObject.activeInHierarchy && !v.IsDestroyed).ToList();
            foreach (var v in lista) v.PonerVida01(tramos[vehiculos++ % tramos.Length]);
            yield return Cuadros(20);
            foreach (var v in lista) { var d = v.GetComponent<DesgasteVisual>(); if (d != null && d.Tramo > 0) gastados++; }
            if (s != null)
            {
                s.Herir(75f);
                yield return Cuadros(20);
                var d = s.VehiculoPropio.GetComponent<DesgasteVisual>();
                vehiculos = 1; gastados = d != null && d.Tramo > 0 ? 1 : 0;
                s.Hud.Cursor.Impacto(true);
                yield return Cuadros(2);
                Foto(camara, escena + "_desgaste");
            }
            else if (lista.Count > 0) yield return Retratar(lista, escena);

            bool zoomOk = conZoom < normal * 0.8f && Mathf.Abs(suelto - normal) < normal * 0.08f;
            bool desgasteOk = gastados == vehiculos;
            if (!zoomOk || !desgasteOk) fallas++;
            Fila(escena, modo, normal, conZoom, suelto, vehiculos, gastados, zoomOk && desgasteOk ? "OK" : "FALLA " + (zoomOk ? "desgaste" : "zoom"));
            if (s == null) { yield return EnTorreta(escena, camara); yield return EnTanque(escena, camara); }
        }

        // Que hay en la mira y que dibujos forman una franja alta y angosta, y a que distancia esta la camara del soldado poseido.
        static void Diagnosticar(string donde, Camera cam)
        {
            var dr = PlayerInputDriver.Activo;
            var yo = dr != null && dr.Brain != null ? dr.Brain.Current : null;
            var b = new StringBuilder("[F4Diag] " + donde);
            if (yo != null) b.Append($" yo={yo.name} camara_a_yo={(cam.transform.position - yo.transform.position).ToString("0.00")} ads={dr.Rig.AdsBlend:0.00}");
            if (Physics.Raycast(cam.ViewportPointToRay(new Vector3(0.5f, 0.5f)), out var h, 200f))
                b.Append($" | mira: {Ruta(h.collider.transform)} a {h.distance:0.0} m");
            foreach (var r in UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude))
            {
                if (!r.enabled) continue;
                var bb = r.bounds;
                float x0 = 9f, x1 = -9f, y0 = 9f, y1 = -9f; bool delante = false;
                for (int i = 0; i < 8; i++)
                {
                    var p = cam.WorldToViewportPoint(bb.center + Vector3.Scale(bb.extents, new Vector3((i & 1) * 2 - 1, (i & 2) - 1, (i & 4) / 2 - 1)));
                    if (p.z <= cam.nearClipPlane) continue;
                    delante = true; x0 = Mathf.Min(x0, p.x); x1 = Mathf.Max(x1, p.x); y0 = Mathf.Min(y0, p.y); y1 = Mathf.Max(y1, p.y);
                }
                if (delante && x0 > 0.55f && x1 < 1.05f && y1 - y0 > 0.35f && x1 - x0 < 0.2f)
                    b.Append($" | franja: {Ruta(r.transform)} [{r.GetType().Name}] x={x0:0.00}-{x1:0.00} y={y0:0.00}-{y1:0.00}");
            }
            var cerca = new List<Renderer>();
            foreach (var r in UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude))
                if (r.enabled && r.isVisible && r.bounds.SqrDistance(cam.transform.position) < 1.5f * 1.5f && !(r is ParticleSystemRenderer)) cerca.Add(r);
            foreach (var r in cerca.Take(30))
                b.Append($" | cerca: {Ruta(r.transform)} capa={LayerMask.LayerToName(r.gameObject.layer)} mat={(r.sharedMaterial != null ? r.sharedMaterial.shader.name : "-")} tam={r.bounds.size.ToString("0.00")} en={cam.transform.InverseTransformPoint(r.bounds.center).ToString("0.00")}");
            Debug.Log(b.ToString());
        }

        static string Ruta(Transform t)
        {
            var n = t.name;
            while ((t = t.parent) != null) n = t.name + "/" + n;
            return n;
        }

        static IEnumerator EnTorreta(string escena, Camera camara)
        {
            var dr = PlayerInputDriver.Activo;
            var t = TorretaFija.Todas.FirstOrDefault(x => x != null && x.isActiveAndEnabled && x.Libre);
            Debug.Log($"[F4Disparo] {escena} torretas={TorretaFija.Todas.Count} driver={dr != null} libre={t != null}");
            if (dr == null || t == null || dr.CurrentSeat != null) yield break;
            var yo = dr.Brain.Current;
            yo.transform.position = t.transform.position - t.transform.forward * 1.2f + Vector3.up * 0.2f;
            yield return Cuadros(4);
            bool usa = dr.UsarTorreta(t);
            Debug.Log($"[F4Disparo] {escena} usa torreta={usa}");
            if (!usa) yield break;
            yield return Boton(false, 20);
            float normal = camara.fieldOfView;
            yield return Boton(true, 20);
            float conZoom = camara.fieldOfView;
            yield return Boton(true, 6, true);
            Foto(camara, escena + "_torreta");
            yield return Boton(false, 20);
            bool ok = conZoom < normal * 0.8f;
            if (!ok) fallas++;
            Fila(escena, "torreta", normal, conZoom, camara.fieldOfView, 0, 0, ok ? "OK" : "FALLA zoom");
            t.Liberar();
            yield return Cuadros(10);
        }

        static IEnumerator EnTanque(string escena, Camera camara)
        {
            var dr = PlayerInputDriver.Activo;
            if (dr == null || dr.CurrentSeat != null) yield break;
            var v = Vehicle.Todos.FirstOrDefault(x => x != null && x.gameObject.activeInHierarchy && !x.IsDestroyed && x.Bando == SP.Combat.TeamId.Player && x.TorretaCanon != null);
            Debug.Log($"[F4Disparo] {escena} vehiculos={string.Join(",", Vehicle.Todos.Select(x => x.name + ":" + x.Bando + ":" + (x.TorretaCanon != null)))}");
            if (v == null) yield break;
            v.PonerVida01(0.3f);
            var yo = dr.Brain.Current;
            yo.transform.position = v.transform.position + v.transform.right * 3f;
            yield return Cuadros(4);
            dr.EnterVehicle(v);
            yield return Cuadros(40);
            Debug.Log($"[F4Disparo] {escena} subio={dr.CurrentSeat} vivo={yo.Health.IsAlive} puede={v.PuedeAbordar(yo, out var motivo)} {motivo}");
            if (dr.CurrentSeat == null) yield break;
            dr.SwitchSeat(VehicleSeatRole.Gunner);
            yield return Cuadros(60);
            // La mira del canon puede ser fija (el clic derecho la alterna) o sostenida: se mide con un clic y con el boton apretado.
            yield return Boton(false, 25);
            float a = camara.fieldOfView;
            yield return Boton(true, 4);
            yield return Boton(false, 25);
            float b = camara.fieldOfView;
            Foto(camara, escena + (b < a ? "_canon_zoom" : "_canon_normal"));
            yield return Boton(true, 4);
            yield return Boton(false, 25);
            float c = camara.fieldOfView;
            Foto(camara, escena + (c < b ? "_canon_zoom" : "_canon_normal"));
            bool ok = Mathf.Min(a, b) < Mathf.Max(a, b) * 0.85f;
            if (!ok) { yield return Boton(true, 25); b = camara.fieldOfView; ok = b < a * 0.85f; yield return Boton(false, 5); }
            if (!ok) fallas++;
            Fila(escena, "canon", Mathf.Max(a, b), Mathf.Min(a, b), c, 1, v.GetComponent<DesgasteVisual>()?.Tramo > 0 ? 1 : 0, ok ? "OK" : "FALLA zoom");
        }

        // Retrato de hasta cuatro vehiculos dañados, desde tres cuartos.
        static IEnumerator Retratar(List<Vehicle> lista, string escena)
        {
            var go = new GameObject("CamaraDeRetrato", typeof(Camera));
            var cam = go.GetComponent<Camera>();
            cam.enabled = false; cam.fieldOfView = 45f;
            DesgasteVisual.DistanciaDeAnimacion = 2000f;   // la lamina mira de cerca vehiculos que estan lejos del jugador
            var rt = new RenderTexture(960, 540, 24);
            var hoja = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
            for (int i = 0; i < 4; i++)
            {
                var v = lista[i % lista.Count];
                v.PonerVida01(new[] { 0.65f, 0.45f, 0.28f, 0.12f }[i]);
                yield return Cuadros(16);
                var p = v.transform.position + Vector3.up * 1.4f;
                go.transform.position = p + v.transform.rotation * new Vector3(6f, 3.6f, 7f);
                go.transform.LookAt(p);
                cam.targetTexture = rt; cam.Render();
                RenderTexture.active = rt;
                hoja.ReadPixels(new Rect(0, 0, 960, 540), (i % 2) * 960, (1 - i / 2) * 540);
                RenderTexture.active = null;
            }
            hoja.Apply();
            File.WriteAllBytes(Carpeta + "/" + escena + "_vehiculos.jpg", hoja.EncodeToJPG(75));
            cam.targetTexture = null;
            DesgasteVisual.DistanciaDeAnimacion = 220f;
            UnityEngine.Object.Destroy(go); rt.Release();
        }

        // La pantalla como la ve el jugador: los lienzos superpuestos pasan un instante a la camara.
        static void Foto(Camera cam, string nombre)
        {
            var lienzos = UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Exclude)
                .Where(c => c.isRootCanvas && c.renderMode == RenderMode.ScreenSpaceOverlay).ToList();
            foreach (var c in lienzos) { c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = cam; c.planeDistance = cam.nearClipPlane + 0.02f; }
            var rt = new RenderTexture(1280, 720, 24);
            var antes = cam.targetTexture;
            cam.targetTexture = rt;
            Canvas.ForceUpdateCanvases();
            cam.Render();
            RenderTexture.active = rt;
            var t = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            t.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); t.Apply();
            RenderTexture.active = null;
            cam.targetTexture = antes;
            foreach (var c in lienzos) c.renderMode = RenderMode.ScreenSpaceOverlay;
            File.WriteAllBytes(Carpeta + "/" + nombre + ".jpg", t.EncodeToJPG(75));
            UnityEngine.Object.Destroy(t); rt.Release();
        }

        static void Fila(string escena, string modo, float normal, float zoom, float suelto, int vehiculos, int gastados, string resultado)
        {
            informe.Append(escena).Append('\t').Append(modo).Append('\t').Append(normal.ToString("0.0")).Append('\t').Append(zoom.ToString("0.0")).Append('\t')
                .Append(suelto.ToString("0.0")).Append('\t').Append(vehiculos).Append('\t').Append(gastados).Append('\t').Append(resultado).Append('\n');
            Debug.Log("[F4Disparo] " + escena + ": " + resultado);
            Directory.CreateDirectory("Logs");
            File.WriteAllText(Informe, informe.ToString());
        }

        static void Terminar()
        {
            informe.Append(fallas == 0 ? "OK" : "FALLO " + fallas).Append('\n');
            File.WriteAllText(Informe, informe.ToString());
            Time.captureDeltaTime = 0f;
            if (raton != null) InputSystem.RemoveDevice(raton);
            if (Application.isBatchMode) EditorApplication.Exit(fallas == 0 ? 0 : 1);
            else EditorApplication.isPlaying = false;
        }
    }
}
