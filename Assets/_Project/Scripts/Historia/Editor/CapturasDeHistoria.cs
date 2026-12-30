using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using SP.Historia;

namespace SP.EditorTools
{
    // Fotos de las pantallas de historia sin build: dibuja cada lienzo con una camara sobre una textura de 1280x720.
    //   XVFB=1 Tools/Linux/unity_cola.sh cap_historia -executeMethod SP.EditorTools.CapturasDeHistoria.Correr -salida DIR [-hud png] -quit
    public static class CapturasDeHistoria
    {
        const int W = 1280, H = 720;
        static string carpeta;

        static string Arg(string nombre)
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, nombre);
            return i >= 0 && i + 1 < a.Length ? a[i + 1] : null;
        }

        public static void Correr()
        {
            carpeta = Arg("-salida") ?? "Temp/historia";
            Directory.CreateDirectory(carpeta);
            var clave = ProgresoDeHistoria.Clave(GuionDeCampana.Capitulos[1], Momento.Despues);
            int previa = PlayerPrefs.GetInt(clave, 0);
            PlayerPrefs.SetInt(clave, 1);
            try
            {
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                foreach (var c in GuionDeCampana.Capitulos)
                {
                    var e = EscenaDeHistoria.Abrir(c, c.Numero % 2 == 0 ? Momento.Antes : Momento.Despues);
                    e.IrA(c.Numero == 2 ? 5 : c.Numero == 5 ? 1 : 2);
                    Foto("escena_" + c.Id, e.gameObject);
                    e.Cerrar(false);
                }
                var d = DiarioDeHistoria.Abrir();
                d.Ver(1); Foto("diario_capitulo", d.gameObject);
                d.Ver(-1); Foto("diario_personajes", d.gameObject);
                d.Cerrar();

                var hud = Arg("-hud");
                var radio = RadioDeCampo.Crear();
                radio.Fijar(GuionDeCampana.Capitulos[1].Radio[1].Linea);
                if (hud != null)
                {
                    var tex = new Texture2D(2, 2);
                    tex.LoadImage(File.ReadAllBytes(hud));
                    var img = UiDeHistoria.Figura(radio.transform, "Hud", tex);
                    UiDeHistoria.Anclar(img.rectTransform, 0f, 0f, 1f, 1f);
                    img.transform.SetAsFirstSibling();
                }
                Foto("radio_en_mision", radio.gameObject);
                UnityEngine.Object.DestroyImmediate(radio.gameObject);

                EditorSceneManager.OpenScene("Assets/_Project/Scenes/SC_MainMenu.unity", OpenSceneMode.Single);
                var menu = UnityEngine.Object.FindAnyObjectByType<SP.Presentation.MainMenuController>();
                var lienzo = menu.transform.parent;
                ArmarMenu(menu, lienzo);
                DiarioDeHistoria.PonerBoton(lienzo);
                Foto("menu_con_diario", lienzo.gameObject);
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                Debug.Log("[Historia] capturas en " + carpeta);
            }
            finally
            {
                if (previa != 0) PlayerPrefs.SetInt(clave, previa); else PlayerPrefs.DeleteKey(clave);
                PlayerPrefs.Save();
            }
        }

        // Awake no sirve fuera de Play (usa DontDestroyOnLoad): se arman los mismos botones que arma el menu, uno por uno.
        static void ArmarMenu(SP.Presentation.MainMenuController menu, Transform lienzo)
        {
            var tipo = typeof(SP.Presentation.MainMenuController);
            Button De(string n) => lienzo.Find(n)?.GetComponent<Button>();
            void Llamar(string metodo, params object[] args)
            {
                try { tipo.GetMethod(metodo, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(menu, args); }
                catch (Exception ex) { Debug.Log($"[Historia] menu: {metodo}: {ex.InnerException?.Message}"); }
            }
            var jugar = De("PlayButton"); var tutorial = De("TutorialButton"); var salir = De("ExitButton");
            Llamar("PrepararConfiguraciones", lienzo, salir);
            Llamar("OrdenarColumna", lienzo, new[] { null, jugar, tutorial, menu.BotonConfiguraciones, salir });
            Llamar("PrepararTutorialCompleto", lienzo, tutorial);
            Llamar("PrepararModoZombi", lienzo, jugar);
            SP.Moba.MenuMoba.Agregar(lienzo, jugar);
            SP.Ambiente.MenuDeTemporal.Colocar(lienzo, jugar);
            SP.Rts.MenuRts.Agregar(lienzo, jugar);
            if (menu.BotonZombi != null) SP.Secuencias.MenuDeSecuencias.Agregar(lienzo, menu.BotonZombi, jugar);
        }

        static void Foto(string nombre, GameObject raiz)
        {
            var camara = new GameObject("CamaraDeFoto").AddComponent<Camera>();
            camara.clearFlags = CameraClearFlags.SolidColor; camara.backgroundColor = Color.black; camara.orthographic = true;
            camara.transform.position = new Vector3(0f, 5000f, 0f);
            var rt = new RenderTexture(W, H, 24);
            camara.targetTexture = rt;
            var lienzo = raiz.GetComponent<Canvas>();
            var escala = raiz.GetComponent<CanvasScaler>();
            var referencia = escala != null ? escala.referenceResolution : new Vector2(960f, 540f);
            if (escala != null) escala.enabled = false;
            lienzo.renderMode = RenderMode.ScreenSpaceCamera; lienzo.worldCamera = camara; lienzo.planeDistance = 10f;
            lienzo.scaleFactor = Mathf.Min(W / referencia.x, H / referencia.y);
            for (int i = 0; i < 3; i++) { Canvas.ForceUpdateCanvases(); camara.Render(); }
            var antes = RenderTexture.active;
            RenderTexture.active = rt;
            var foto = new Texture2D(W, H, TextureFormat.RGB24, false);
            foto.ReadPixels(new Rect(0, 0, W, H), 0, 0); foto.Apply();
            RenderTexture.active = antes;
            File.WriteAllBytes(Path.Combine(carpeta, nombre + ".png"), foto.EncodeToPNG());
            lienzo.worldCamera = null;
            camara.targetTexture = null;
            UnityEngine.Object.DestroyImmediate(foto);
            UnityEngine.Object.DestroyImmediate(rt);
            UnityEngine.Object.DestroyImmediate(camara.gameObject);
        }
    }
}
