using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace SP.Core
{
    // #53/#54 (2026-12-15): en la Operacion Cuartel la pantalla se veia "tapada" por una camara que no era la del jugador: una camara temporal de capturas
    // ("__shotcam", profundidad 0 igual que la MainCamera, sin RenderTexture) quedo GUARDADA dentro de SC_Operacion.unity y dibujaba una vista fija de la plaza
    // encima de la cinematica y del juego (el HUD, que es un Canvas de superposicion, seguia saliendo encima: por eso "ya empezo el juego pero la imagen no se mueve").
    // Regla: a pantalla solo dibuja UNA camara base (la MainCamera) mas, como mucho, camaras de superposicion; todo lo demas va a una RenderTexture.
    public static class AuditoriaDeCamaras
    {
        // Camaras que hoy salen directo a la pantalla (habilitadas, activas, sin RenderTexture, en el display principal).
        public static List<Camera> EnPantalla()
        {
            var r = new List<Camera>();
            foreach (var c in Camera.allCameras)
                if (c != null && c.enabled && c.gameObject.activeInHierarchy && c.targetTexture == null && c.targetDisplay == 0 && c.cameraType == CameraType.Game) r.Add(c);
            return r;
        }

        // Solo la MainCamera es "base" para el jugador; una camara de superposicion de URP (renderType Overlay) no tapa, se apila sobre la base.
        public static bool EsSuperposicion(Camera c)
        {
            var d = c != null ? c.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>() : null;
            return d != null && d.renderType == UnityEngine.Rendering.Universal.CameraRenderType.Overlay;
        }

        // Camaras de pantalla que NO son la principal y no son de superposicion: las que pueden tapar la vista.
        public static List<Camera> Sobrantes()
        {
            var principal = CamaraPrincipal.Actual;
            var r = new List<Camera>();
            foreach (var c in EnPantalla()) if (c != principal && !EsSuperposicion(c)) r.Add(c);
            return r;
        }

        // True si a pantalla dibuja exactamente UNA camara base y es la MainCamera.
        public static bool UnicaYCorrecta()
        {
            var p = CamaraPrincipal.Actual;
            return p != null && p.isActiveAndEnabled && p.targetTexture == null && Sobrantes().Count == 0;
        }

        public static string Informe()
        {
            var sb = new StringBuilder();
            var todas = Camera.allCameras; var p = CamaraPrincipal.Actual;
            sb.Append("camaras vivas: ").Append(todas.Length).Append(" | principal: ").Append(p != null ? p.name : "NINGUNA").Append('\n');
            var sorted = new List<Camera>(todas); sorted.Sort((a, b) => a.depth.CompareTo(b.depth));
            foreach (var c in sorted)
            {
                var d = c.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
                sb.Append("  ").Append(c.name).Append(" escena=").Append(c.gameObject.scene.name).Append(" depth=").Append(c.depth).Append(" en=").Append(c.enabled)
                  .Append(" rt=").Append(c.targetTexture != null ? c.targetTexture.name : "-").Append(" clear=").Append(c.clearFlags).Append(" mask=").Append(c.cullingMask)
                  .Append(" tipo=").Append(d != null ? d.renderType.ToString() : "-").Append(" pos=").Append(c.transform.position).Append('\n');
            }
            return sb.ToString();
        }

        // Defensa en tiempo de juego: si pese a todo queda una camara base a pantalla que no es la del jugador, se apaga y se deja constancia en el registro.
        public static int ApagarSobrantes(string motivo)
        {
            int n = 0;
            foreach (var c in Sobrantes())
            {
                Debug.LogWarning($"[CAMARAS] '{c.name}' (escena {c.gameObject.scene.name}, depth {c.depth}) dibujaba a pantalla junto a la camara del jugador ({motivo}): se apaga. #53/#54");
                c.enabled = false; n++;
            }
            return n;
        }
    }
}
