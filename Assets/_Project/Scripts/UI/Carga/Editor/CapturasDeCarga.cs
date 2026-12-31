using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using SP.Presentation;
using SP.UI.Carga;
using SP.UI.Inicio;

namespace SP.EditorTools
{
    // Fase 3 (sub41): fotos de la pantalla de carga con el boxeador en los cinco tamaños pedidos.
    //   Tools/Linux/unity_cola.sh capc -executeMethod SP.EditorTools.CapturasDeCarga.Correr -salida Docs/FASE_TOTAL/sub/sub41_capturas -quit
    public static class CapturasDeCarga
    {
        static readonly (int w, int h, bool tactil)[] Pantallas = { (1280, 720, false), (960, 540, false), (1920, 1080, false), (844, 390, true), (390, 844, true) };

        public static void Correr()
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, "-salida");
            string salida = i >= 0 && i + 1 < a.Length ? a[i + 1] : "Logs/carga";
            Directory.CreateDirectory(salida);
            try
            {
                foreach (var (w, h, tactil) in Pantallas)
                    foreach (var (nombre, escena, golpe) in new[] {
                        ("campana", "SC_Gameplay", Golpe.Punio), ("moba", SP.Moba.JuegoMoba.Escena, Golpe.Patada), ("zombis", SP.Zombis.ModoZombi.Escena(1), Golpe.Ninguno),
                        ("rts", SP.Rts.RtsDirector.Escena, Golpe.Punio), ("menu", "SC_MainMenu", Golpe.Patada) })
                    {
                        EditorSceneManager.OpenScene("Assets/_Project/Scenes/SC_Loading.unity", OpenSceneMode.Single);
                        var c = UnityEngine.Object.FindFirstObjectByType<LoadingScreenController>();
                        FichasDeCarga.ForzarTactil = tactil;
                        var lienzo = c.info.parent;
                        if (c.barra != null) { if (c.barra.sprite == null) c.barra.sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f)); c.barra.fillAmount = 0.6f; }
                        if (c.textoPorcentaje != null) c.textoPorcentaje.text = "60%";
                        typeof(LoadingScreenController).GetMethod("Vestir", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(c, new object[] { escena });
                        Foto(lienzo, w, h, () =>
                        {
                            c.PrepararParaPrueba(escena, ((RectTransform)lienzo).rect.size);
                            if (c.Boxeo.Modelo.Golpes == 0 && golpe != Golpe.Ninguno)
                            {
                                // Unos golpes previos (la bolsa ya hamacandose) y uno recien llegado, para que se vea el destello.
                                for (int k = 0; k < 6; k++) { c.Boxeo.Pegar(k % 2 == 0 ? Golpe.Punio : Golpe.Patada); c.Boxeo.Modelo.Avanzar(0.33f); }
                                c.Boxeo.Pegar(golpe);
                                c.Boxeo.Modelo.Avanzar(ModeloDeBoxeo.Duracion(golpe) * 0.32f);
                            }
                            c.Boxeo.Vista.SetVerticesDirty();
                        }, $"{salida}/carga_{nombre}_{w}x{h}.png");
                    }
                Debug.Log("[CapturasDeCarga] listo en " + salida);
            }
            catch (Exception e) { Debug.LogError("[CapturasDeCarga] " + e); EditorApplication.Exit(1); }
            finally { FichasDeCarga.ForzarTactil = null; EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); }
        }

        // Dibuja el lienzo con su camara en una textura de w x h y la guarda (igual que CapturasDeInicio).
        static void Foto(Transform lienzo, int w, int h, Action disponer, string ruta)
        {
            var canvas = lienzo.GetComponent<Canvas>();
            var cam = canvas.worldCamera != null ? canvas.worldCamera : UnityEngine.Object.FindFirstObjectByType<Camera>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = cam; canvas.planeDistance = 1f;
            SP.UI.UiKit.EscaladoSeguro(lienzo.GetComponent<CanvasScaler>());
            var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
            cam.targetTexture = rt;
            for (int i = 0; i < 3; i++) { Canvas.ForceUpdateCanvases(); disponer?.Invoke(); Canvas.ForceUpdateCanvases(); cam.Render(); }
            var previo = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0); tex.Apply();
            RenderTexture.active = previo;
            File.WriteAllBytes(ruta, tex.EncodeToPNG());
            cam.targetTexture = null;
            UnityEngine.Object.DestroyImmediate(tex); rt.Release(); UnityEngine.Object.DestroyImmediate(rt);
        }
    }
}
