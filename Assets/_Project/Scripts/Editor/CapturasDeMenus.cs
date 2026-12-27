using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SP.EditorTools
{
    // Fotos de los menus y HUD en modo Play (con el Awake real del menu) pulsando sus botones:
    //   XVFB=1 Tools/Linux/unity_cola.sh cap_menus -executeMethod SP.EditorTools.CapturasDeMenus.Correr -salida DIR     (sin -quit)
    public static class CapturasDeMenus
    {
        const string Clave = "sp_capturas_menus";
        const int W = 1280, H = 720;
        static int paso, cuadros;
        static double desde;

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

        static string Carpeta
        {
            get
            {
                var a = Environment.GetCommandLineArgs();
                int i = Array.IndexOf(a, "-salida");
                return i >= 0 && i + 1 < a.Length ? a[i + 1] : "Logs/capturas_menus";
            }
        }

        static bool Espera(double segundos) => EditorApplication.timeSinceStartup - desde >= segundos && cuadros > 5;
        static void Siguiente() { paso++; cuadros = 0; desde = EditorApplication.timeSinceStartup; }

        static Button Boton(string nombre) => UnityEngine.Object.FindObjectsByType<Button>().FirstOrDefault(b => b.name == nombre);
        static int Cuantos(string nombre) => UnityEngine.Object.FindObjectsByType<Transform>().Count(t => t.name == nombre);

        static void Pulsar(string boton, string panel)
        {
            var b = Boton(boton);
            if (b == null) { Debug.Log("[Capturas] FALTA el boton " + boton); return; }
            b.onClick.Invoke(); b.onClick.Invoke();   // dos veces: la ventana no debe duplicarse
            Debug.Log($"[Capturas] {boton}: ventanas {panel} = {Cuantos(panel)}");
        }

        static void Cerrar(string panel)
        {
            foreach (var t in UnityEngine.Object.FindObjectsByType<Transform>())
                if (t != null && t.name == panel) UnityEngine.Object.DestroyImmediate(t.gameObject);
        }

        static void Paso()
        {
            if (!EditorApplication.isPlaying) return;
            if (desde == 0) desde = EditorApplication.timeSinceStartup;
            Application.runInBackground = true;
            Time.captureDeltaTime = 0.05f;
            EditorApplication.QueuePlayerLoopUpdate();
            cuadros++;
            try { Avanzar(); }
            catch (Exception ex) { Debug.LogException(ex); Salir(2); }
        }

        static void Avanzar()
        {
            switch (paso)
            {
                case 0:
                    if (!Espera(6)) return;
                    var menu = UnityEngine.Object.FindAnyObjectByType<SP.Presentation.MainMenuController>();
                    var diario = SP.Historia.DiarioDeHistoria.PonerBoton(menu.transform.parent);   // en batch no hay director de historia
                    Debug.Log($"[Capturas] diario repetido devuelve el mismo boton: {SP.Historia.DiarioDeHistoria.PonerBoton(menu.transform.parent) == diario}, botones {Cuantos(SP.Historia.DiarioDeHistoria.NombreDelBoton)}");
                    Debug.Log($"[Capturas] RtsButton={Cuantos("RtsButton")} SecuenciasButton={Cuantos("SecuenciasButton")}");
                    Siguiente(); return;
                case 1: if (Foto("1_menu_principal")) Siguiente(); return;
                case 2: Pulsar("RtsButton", SP.Rts.MenuRts.Panel); Siguiente(); return;
                case 3: if (Espera(1) && Foto("2_rts")) { Cerrar(SP.Rts.MenuRts.Panel); Siguiente(); } return;
                case 4: Pulsar("RtsButton", SP.Rts.MenuRts.Panel); Cerrar(SP.Rts.MenuRts.Panel); Pulsar("SecuenciasButton", SP.Secuencias.MenuDeSecuencias.NombreDelPanel); Siguiente(); return;
                case 5: if (Espera(1) && Foto("3_misiones_en_vehiculo")) Siguiente(); return;
                case 6: SceneManager.LoadScene("SC_Dominio"); Siguiente(); return;
                case 7: if (Espera(15) && Foto("4_dominio_hud")) Siguiente(); return;
                case 8: SceneManager.LoadScene("SC_Bandera_Rio"); Siguiente(); return;
                case 9:
                    if (!Espera(15) || !Foto("5_bandera")) return;
                    var bandera = SP.Estandarte.BanderaDirector.Activo;
                    var dom = UnityEngine.Object.FindAnyObjectByType<SP.Dominio.DominioHud>();
                    Debug.Log($"[Capturas] bandera: director={bandera != null}, barra de Dominio visible={(dom != null && dom.BarraDelMarcador != null ? dom.BarraDelMarcador.gameObject.activeInHierarchy.ToString() : "sin barra")}");
                    Salir(0); return;
            }
        }

        // Dibuja camara + lienzos en una textura. Tarda unos cuadros: el CanvasScaler tiene que ver el tamano nuevo. true al terminar.
        static int fase;
        static RenderTexture rt;
        static Camera camara;
        static bool camaraPropia;
        static readonly List<Canvas> lienzos = new List<Canvas>();

        static bool Foto(string nombre)
        {
            if (fase == 0)
            {
                camara = Camera.main;
                camaraPropia = camara == null;
                if (camaraPropia) { camara = new GameObject("CamaraDeFoto").AddComponent<Camera>(); camara.clearFlags = CameraClearFlags.SolidColor; camara.backgroundColor = Color.black; }
                rt = new RenderTexture(W, H, 24);
                camara.targetTexture = rt;
                lienzos.Clear();
                foreach (var c in UnityEngine.Object.FindObjectsByType<Canvas>())
                    if (c.isRootCanvas && c.renderMode == RenderMode.ScreenSpaceOverlay)
                    { lienzos.Add(c); c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = camara; c.planeDistance = camara.nearClipPlane + 0.2f; }
            }
            if (++fase < 8) return false;
            Canvas.ForceUpdateCanvases();
            camara.Render();
            var antes = RenderTexture.active;
            RenderTexture.active = rt;
            var foto = new Texture2D(W, H, TextureFormat.RGB24, false);
            foto.ReadPixels(new Rect(0, 0, W, H), 0, 0); foto.Apply();
            RenderTexture.active = antes;
            Directory.CreateDirectory(Carpeta);
            File.WriteAllBytes(Path.Combine(Carpeta, nombre + ".png"), foto.EncodeToPNG());
            foreach (var c in lienzos) if (c != null) { c.renderMode = RenderMode.ScreenSpaceOverlay; c.worldCamera = null; }
            camara.targetTexture = null;
            if (camaraPropia) UnityEngine.Object.DestroyImmediate(camara.gameObject);
            UnityEngine.Object.DestroyImmediate(foto);
            fase = 0;
            Debug.Log("[Capturas] " + nombre);
            return true;
        }

        static void Salir(int codigo)
        {
            SessionState.SetBool(Clave, false);
            EditorApplication.update -= Paso;
            EditorApplication.Exit(codigo);
        }
    }
}
