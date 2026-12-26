// VFXFinal · WP-P3 · contrato v2-SP
using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.GraphAuthoring.Samples
{
    /// <summary>Capturas de prueba en edit mode (Camera.Render a RenderTexture, URP). Sólo para muestras y evidencia del DSL.</summary>
    public static class DslCapture
    {
        [Serializable]
        public sealed class Result
        {
            public string Png;
            public float MagentaFraction;
            public float MeanLuminance;
            public float LuminanceStdDev;
            public bool LooksBroken;
            public string Note;
        }

        public const int Size = 512;

        /// <summary>Escena vacía nueva con luz direccional y cámara mirando al origen desde -Z.</summary>
        public static Camera NewStage(Color background)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var lightGo = new GameObject("Luz");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            lightGo.transform.rotation = Quaternion.Euler(45f, -30f, 0f);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.35f, 0.35f, 0.38f);

            var camGo = new GameObject("Camara");
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = background;
            cam.fieldOfView = 40f;
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 50f;
            camGo.transform.position = new Vector3(0f, 0.4f, -3.2f);
            camGo.transform.LookAt(new Vector3(0f, 0f, 0f));
            var data = camGo.AddComponent<UniversalAdditionalCameraData>();
            data.renderPostProcessing = false;
            // PED-P4-02: el renderer por defecto del asset activo (índice 0). En Fase 1 el 1 era un renderer sin features;
            // en la copia de StrategicPoint el 1 es VFXFinal_Renderer, con todas las features, y el 0 es PC_Renderer
            // (sólo SSAO). Nada de índices fijos distintos de 0 (UrpLegacyTouchTests.Sources_HaveNoFixedRendererIndex).
            data.SetRenderer(0);
            return cam;
        }

        public static GameObject Primitive(PrimitiveType type, Material mat, Vector3 pos, Vector3 scale)
        {
            var go = GameObject.CreatePrimitive(type);
            var col = go.GetComponent<Collider>();
            if (col != null) Object.DestroyImmediate(col);
            go.transform.position = pos;
            go.transform.localScale = scale;
            go.GetComponent<MeshRenderer>().sharedMaterial = mat;
            return go;
        }

        public static Result Capture(Camera cam, string pngPath)
        {
            ShaderUtil.allowAsyncCompilation = false;
            var rt = new RenderTexture(Size, Size, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 1 };
            rt.Create();
            cam.targetTexture = rt;
            cam.Render();
            cam.Render();    // la segunda vez ya con todos los pases compilados
            var tex = ReadBack(rt);
            cam.targetTexture = null;
            rt.Release();
            Object.DestroyImmediate(rt);
            return Save(tex, pngPath);
        }

        /// <summary>Dibuja un material Fullscreen (pase 0, DrawProcedural de 3 vértices) sobre <paramref name="background"/>
        /// con <paramref name="source"/> como _BlitTexture (lo que el FullScreenPass le pasa al URP Sample Buffer).</summary>
        public static Result CaptureFullscreen(Material mat, Texture source, Color background, string pngPath)
        {
            ShaderUtil.allowAsyncCompilation = false;
            var rt = new RenderTexture(Size, Size, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            rt.Create();
            mat.SetTexture("_BlitTexture", source);
            mat.SetVector("_BlitScaleBias", new Vector4(1f, 1f, 0f, 0f));
            var screen = new Vector4(Size, Size, 1f + 1f / Size, 1f + 1f / Size);
            mat.SetVector("_ScaledScreenParams", screen);
            mat.SetVector("_ScreenParams", screen);
            for (int i = 0; i < 2; i++)
            {
                var cmd = new CommandBuffer { name = "DSL Fullscreen" };
                cmd.SetRenderTarget(rt);
                cmd.ClearRenderTarget(true, true, background);
                cmd.DrawProcedural(Matrix4x4.identity, mat, 0, MeshTopology.Triangles, 3, 1);
                Graphics.ExecuteCommandBuffer(cmd);
                cmd.Release();
            }
            var tex = ReadBack(rt);
            rt.Release();
            Object.DestroyImmediate(rt);
            return Save(tex, pngPath);
        }

        public static Texture2D Checker(int size, Color a, Color b)
        {
            var t = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                    t.SetPixel(x, y, ((x / 32 + y / 32) % 2 == 0) ? a : Color.Lerp(b, a, x / (float)size));
            t.Apply();
            return t;
        }

        static Texture2D ReadBack(RenderTexture rt)
        {
            var prev = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGBA32, false);
            tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            tex.Apply();
            RenderTexture.active = prev;
            return tex;
        }

        static Result Save(Texture2D tex, string pngPath)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(pngPath));
            File.WriteAllBytes(pngPath, tex.EncodeToPNG());
            var px = tex.GetPixels();
            int magenta = 0;
            double sum = 0, sum2 = 0;
            foreach (var c in px)
            {
                if (c.r > 0.85f && c.g < 0.15f && c.b > 0.85f) magenta++;
                double l = 0.2126 * c.r + 0.7152 * c.g + 0.0722 * c.b;
                sum += l; sum2 += l * l;
            }
            double mean = sum / px.Length;
            double sd = Math.Sqrt(Math.Max(0, sum2 / px.Length - mean * mean));
            Object.DestroyImmediate(tex);
            var r = new Result
            {
                Png = pngPath,
                MagentaFraction = magenta / (float)px.Length,
                MeanLuminance = (float)mean,
                LuminanceStdDev = (float)sd,
            };
            r.LooksBroken = r.MagentaFraction > 0.01f || r.MeanLuminance < 0.01f || r.LuminanceStdDev < 0.004f;
            return r;
        }
    }
}
