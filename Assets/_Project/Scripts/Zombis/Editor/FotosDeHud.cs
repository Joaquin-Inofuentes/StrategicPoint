using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using SP.Core;
using SP.Red;
using SP.Zombis;

namespace SP.EditorTools
{
    // Capitulo 1 en el editor, con la situacion armada: marcadores (caido y Odre por detras) y salmuera en los ojos. -salida <carpeta>.
    public static class FotosDeHud
    {
        public static void Sacar()
        {
            var args = Environment.GetCommandLineArgs();
            string salida = args[Array.IndexOf(args, "-salida") + 1];
            Directory.CreateDirectory(salida);
            var escena = EditorSceneManager.OpenScene(BuilderZombiNivel1.Ruta);
            JuegoZombi juego = null;
            foreach (var r in escena.GetRootGameObjects())
            {
                foreach (var v in r.GetComponentsInChildren<VestuarioDeEscena>(true)) VestuarioZombi.Vestir(v);
                if (juego == null) juego = r.GetComponentInChildren<JuegoZombi>(true);
            }
            var destino = new RenderTexture(1280, 720, 24);
            juego.Camara.targetTexture = destino;
            juego.Armar(7);
            var n = juego.Nivel;
            var yo = juego.Yo;
            n.Abrir(n.PuertaInicio, true);
            var base_ = new Vector3(0f, 1.05f, 30f);
            yo.Teletransportar(base_);
            n.Supervivientes[1].Teletransportar(base_ + new Vector3(-7f, 0f, 1f));
            n.Supervivientes[2].Teletransportar(base_ + new Vector3(1.6f, 0f, 6f));
            n.Supervivientes[3].Teletransportar(base_ + new Vector3(-1.4f, 0f, 5f));
            Physics.SyncTransforms();
            n.Supervivientes[1].Salud.TakeDamage(1000, -1);
            n.Supervivientes[1].Paso(0.1f);
            n.CrearOdre(new Vector3(3f, 0f, 20f));
            juego.Rumbo = 0f;
            juego.Presentar(0.02f);
            Foto(juego.Camara, destino, Path.Combine(salida, "marcadores.png"));

            var odre = n.CrearOdre(yo.transform.position + new Vector3(1.4f, -1.05f, 0.4f));
            for (int i = 0; i < 80 && !odre.Reventado; i++) odre.Paso(0.05f, new[] { yo });
            juego.Presentar(0.02f);
            Debug.Log($"[FotosDeHud] ceguera {n.Cegado(0):0.0} s, reventado {odre.Reventado}");
            Foto(juego.Camara, destino, Path.Combine(salida, "salmuera.png"));
            n.Desarmar();
            EditorApplication.Exit(n.Cegado(0) > 0f ? 0 : 1);
        }

        static void Foto(Camera camara, RenderTexture destino, string ruta)
        {
            Canvas.ForceUpdateCanvases();
            RenderPipeline.SubmitRenderRequest(camara, new RenderPipeline.StandardRequest { destination = destino });
            var img = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            RenderTexture.active = destino;
            img.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
            RenderTexture.active = null;
            File.WriteAllBytes(ruta, img.EncodeToPNG());
        }
    }
}
