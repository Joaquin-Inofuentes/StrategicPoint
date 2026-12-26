// VFXFinal · WP-16 · contrato v1
using System.Collections;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.VFX;

namespace DaVinci.VFXFinal.Tests.PlayMode.GraphAuthoring
{
    /// <summary>
    /// Spike S2: el VFX generado por el DSL (VFXGraphs/_Muestras/DSL_Chispas.vfx) emite partículas al recibir "Disparar".
    /// Deja fotos en D:\Temp\vfx\evidencia\dsl\ (carpeta hermana del proyecto).
    /// </summary>
    public sealed class VfxDslPlayModeTests
    {
        const string VfxPath = "Assets/E_VFX/Final/VFXGraphs/_Muestras/DSL_Chispas.vfx";
        readonly List<Object> created = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (var o in created)
                if (o != null) Object.Destroy(o);
            created.Clear();
        }

        [UnityTest]
        public IEnumerator Disparar_EmiteParticulasVivas()
        {
            var result = new int[1];
            yield return Shoot(300f, new Vector3(0f, 1.8f, -5.5f), new Vector3(0f, 1.2f, 0f), "DSL_Chispas_playmode.png", result);
            Assert.Greater(result[0], 0, "El VFX no tiene partículas vivas después de Disparar.");
        }

        [UnityTest]
        public IEnumerator Disparar_SinChispas_QuedanLasEsquirlas()
        {
            var result = new int[1];
            yield return Shoot(0f, new Vector3(0f, 1.2f, -2.6f), new Vector3(0f, 0.4f, 0f), "DSL_Esquirlas_playmode.png", result);
            Assert.AreEqual(24, result[0], "Con CantidadRafaga = 0 sólo deberían vivir las 24 esquirlas.");
        }

        IEnumerator Shoot(float sparks, Vector3 eye, Vector3 target, string png, int[] maxAlive)
        {
            VisualEffectAsset asset = null;
#if UNITY_EDITOR
            asset = UnityEditor.AssetDatabase.LoadAssetAtPath<VisualEffectAsset>(VfxPath);
#endif
            Assert.IsNotNull(asset, "No se cargó " + VfxPath + " (correr antes DslVfxSample.Run).");

            var camGo = new GameObject("Camara de prueba");
            created.Add(camGo);
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.03f, 0.03f, 0.05f, 1f);
            cam.fieldOfView = 50f;
            camGo.transform.position = eye;
            camGo.transform.LookAt(target);
            var rt = new RenderTexture(512, 512, 24, RenderTextureFormat.ARGB32);
            created.Add(rt);
            cam.targetTexture = rt;

            var lightGo = new GameObject("Luz de prueba");
            created.Add(lightGo);
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            created.Add(floor);
            floor.transform.localScale = new Vector3(0.6f, 1f, 0.6f);

            var go = new GameObject("VFX Chispas");
            created.Add(go);
            var vfx = go.AddComponent<VisualEffect>();
            vfx.visualEffectAsset = asset;
            vfx.SetFloat("CantidadRafaga", sparks);
            yield return null;

            var attribute = vfx.CreateVFXEventAttribute();
            attribute.SetVector3("color", new Vector3(0.4f, 1f, 3f));
            vfx.SendEvent("Disparar", attribute);

            float start = Time.realtimeSinceStartup;
            int frames = 0;
            while (Time.realtimeSinceStartup - start < 0.8f || frames < 36)
            {
                cam.Render();
                yield return null;
                frames++;
                maxAlive[0] = Mathf.Max(maxAlive[0], vfx.aliveParticleCount);
            }

            cam.Render();
            var previous = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(512, 512, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 512, 512), 0, 0);
            tex.Apply();
            RenderTexture.active = previous;
            var dir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "evidencia", "dsl"));
            Directory.CreateDirectory(dir);
            File.WriteAllBytes(Path.Combine(dir, png), tex.EncodeToPNG());
            Object.Destroy(tex);
            Debug.Log("[DSL-VFX] PlayMode " + png + ": aliveParticleCount máx " + maxAlive[0] + " en " + frames + " cuadros");
        }
    }
}
