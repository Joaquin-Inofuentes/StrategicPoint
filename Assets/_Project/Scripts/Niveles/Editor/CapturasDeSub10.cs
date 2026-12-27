using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Linq;
using SP.Presentation;

namespace SP.EditorTools
{
    // Foto de la pantalla (mundo + interfaz) para revisar a ojo, con dispositivo grafico (XVFB=1). Los lienzos de pantalla se
    // pasan un momento a la camara, que dibuja en una textura: sin vista de juego no hay ScreenCapture.
    public static class Foto
    {
        public static void Sacar(string ruta, Camera cam, int mascara)
        {
            var rt = new RenderTexture(1280, 720, 24);
            var lienzos = UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Exclude)
                .Where(c => c.isRootCanvas && c.renderMode == RenderMode.ScreenSpaceOverlay).ToList();
            var orden = lienzos.ToDictionary(c => c, c => c.sortingOrder);
            var antes = cam.targetTexture; int mascaraAntes = cam.cullingMask; float cerca = cam.nearClipPlane;
            cam.cullingMask = mascara | (1 << LayerMask.NameToLayer("UI")) | 1;
            cam.targetTexture = rt;
            foreach (var c in lienzos)
            {
                c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = cam; c.planeDistance = cam.nearClipPlane + 0.02f;
                c.sortingOrder = orden[c];
                foreach (var t in c.GetComponentsInChildren<Transform>(true)) if (t.gameObject.layer == 0) t.gameObject.layer = 5;
            }
            Canvas.ForceUpdateCanvases();
            cam.Render();
            var previa = RenderTexture.active; RenderTexture.active = rt;
            var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); tex.Apply();
            RenderTexture.active = previa;
            File.WriteAllBytes(ruta, tex.EncodeToJPG(85));
            foreach (var c in lienzos) c.renderMode = RenderMode.ScreenSpaceOverlay;
            cam.targetTexture = antes; cam.cullingMask = mascaraAntes; cam.nearClipPlane = cerca;
            UnityEngine.Object.Destroy(tex); rt.Release(); UnityEngine.Object.Destroy(rt);
        }
    }
}
