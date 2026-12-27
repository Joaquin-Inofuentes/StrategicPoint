using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using SP.Ambiente;

namespace SP.EditorTools
{
    // "-ambfotos <carpeta>" en cualquier partida automatica en Play: saca una foto desde la camara del jugador y otra de cerca
    // cuando el peligro del nivel esta en su momento. No toca la partida (usa su propia camara).
    public static class FotosDeClima
    {
        static readonly HashSet<string> sacadas = new HashSet<string>();
        static float proxima;

        [InitializeOnLoadMethod]
        static void Enganchar()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-ambfotos") >= 0) EditorApplication.update += Paso;
        }

        static void Paso()
        {
            if (!EditorApplication.isPlaying || Time.time < proxima) return;
            var clima = UnityEngine.Object.FindFirstObjectByType<ClimaEnModos>();
            if (clima == null || clima.Peligro == null || !clima.Peligro.gameObject.activeInHierarchy) return;
            var ojo = clima.Ojo;
            if (ojo == null) return;
            Vector3 foco, desde; string momento = null;
            switch (clima.Peligro)
            {
                case TrenPeligroso t:
                    float x = t.Origen.x + t.Avance;
                    if (t.Fase == FaseDelTren.Aviso) momento = "aviso"; else if (t.Fase == FaseDelTren.Paso && x > 0f && x < 45f) momento = "pasando";
                    foco = new Vector3(0f, 2f, 0f); desde = new Vector3(16f, 9f, -22f); break;
                case Tornado o:
                    if (o.Golpes > 0) momento = "golpeando"; else if (o.ArrastreAcumulado > 0f) momento = "arrastrando"; else momento = "cruzando";
                    foco = o.transform.position + Vector3.up * 8f; desde = o.transform.position + new Vector3(12f, 9f, -30f); break;
                case HelicopteroDeAtaque h:
                    if (h.Fase == FaseDelHeli.Patrulla) momento = "llegada"; else if (h.Fase == FaseDelHeli.Fijando) momento = "marca"; else if (h.Fase == FaseDelHeli.Rafaga) momento = "rafaga";
                    foco = h.transform.position + Vector3.down * 5f; desde = h.Marca + new Vector3(16f, 8f, -20f); break;
                case Huracan u:
                    if (u.Fase == FaseDelHuracan.Aviso) momento = "aviso"; else if (u.Fase == FaseDelHuracan.Rafaga && u.Intensidad > 0.9f) momento = "rafaga";
                    foco = new Vector3(0f, 1f, 0f); desde = new Vector3(-14f, 11f, -20f); break;
                default: return;
            }
            if (momento == null || !sacadas.Add(momento)) return;
            proxima = Time.time + 0.5f;
            var args = Environment.GetCommandLineArgs();
            string carpeta = args[Array.IndexOf(args, "-ambfotos") + 1];
            Directory.CreateDirectory(carpeta);
            string base_ = Path.Combine(carpeta, clima.Datos.Peligro + "_" + momento);
            Foto(ojo, ojo.transform.position, ojo.transform.rotation, base_ + "_jugador.png");
            Foto(ojo, desde, Quaternion.LookRotation(foco - desde), base_ + "_cerca.png");
        }

        static void Foto(Camera modelo, Vector3 pos, Quaternion giro, string archivo)
        {
            var go = new GameObject("CamaraDeFoto") { hideFlags = HideFlags.HideAndDontSave };
            var c = go.AddComponent<Camera>();
            c.CopyFrom(modelo); c.enabled = false;
            c.transform.SetPositionAndRotation(pos, giro);
            var rt = new RenderTexture(1280, 720, 24);
            c.targetTexture = rt;
            // El cartel de ambiente y el HUD van atados a la camara del jugador: para su foto se dibuja con ella.
            var usar = (pos - modelo.transform.position).sqrMagnitude < 0.01f ? modelo : c;
            var antesDestino = modelo.targetTexture;
            usar.targetTexture = rt;
            Canvas.ForceUpdateCanvases();
            RenderPipeline.SubmitRenderRequest(usar, new RenderPipeline.StandardRequest { destination = rt });
            var img = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            var antes = RenderTexture.active; RenderTexture.active = rt;
            img.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); RenderTexture.active = antes;
            File.WriteAllBytes(archivo, img.EncodeToPNG());
            modelo.targetTexture = antesDestino;
            UnityEngine.Object.DestroyImmediate(img);
            UnityEngine.Object.DestroyImmediate(go);
            rt.Release();
        }
    }
}
