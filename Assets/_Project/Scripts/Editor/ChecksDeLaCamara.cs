using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using UnityEngine;
using SP.CameraSystem;

namespace SP.EditorTools
{
    // El rig corre en cada cuadro (seguimiento, efectos y vista tactica): no tiene que pedir memoria.
    public static class ChecksDeLaCamara
    {
        const int Cuadros = 2000, Rondas = 25;

        [Coherencia("CAM-SINMEMORIA los cuadros de la camara (a pie, vehiculo y tactica) no reservan memoria")]
        static List<string> CamSinMemoria()
        {
            var f = new List<string>();
            var previo = CameraRig.Instance;
            var go = new GameObject("RigDePrueba");
            var blanco = new GameObject("BlancoDePrueba").transform;
            try
            {
                var rig = go.AddComponent<CameraRig>();
                rig.SetCamera(go.AddComponent<Camera>());
                var cuadro = (Action)Delegate.CreateDelegate(typeof(Action), rig, typeof(CameraRig).GetMethod("LateUpdate", BindingFlags.Instance | BindingFlags.NonPublic));
                Medir(f, "a pie y en vehiculo", () =>
                {
                    blanco.position += Vector3.forward * 0.01f;
                    rig.SetZoomed((Time.frameCount & 64) != 0);
                    rig.KickRecoil(0.5f);
                    rig.KickDirectional(Vector3.up, 0.05f);
                    rig.AddFrameOffset(Vector3.right * 0.01f);
                    rig.FollowOverShoulder(blanco, ojo: blanco.position);
                    rig.FollowThirdPerson(blanco);
                    rig.FollowThirdPersonAimed(blanco.position, Vector3.forward, miraPos: blanco.position, miraRot: Quaternion.identity);
                    rig.FollowAnchor(blanco);
                    cuadro();
                });
                rig.SetMode(ControlMode.Rts, Vector3.zero);
                Medir(f, "tactica", () =>
                {
                    rig.Pan(Vector3.right * 0.05f);
                    rig.OrbitarRts(0.1f, 0f);
                    rig.MoverAlturaRts(0.5f, 0.016f);
                    rig.ZoomHaciaCursor(0.1f, new Vector2(100f, 100f));
                    cuadro();
                });
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(go);
                UnityEngine.Object.DestroyImmediate(blanco.gameObject);
                if (previo != null) CameraRig.EnsureInstanceForTests(previo);
            }
            return f;
        }

        static void Medir(List<string> f, string que, Action cuadro)
        {
            for (int i = 0; i < Cuadros; i++) cuadro();   // calentamiento
            double mejor = double.MaxValue;
            long menos = long.MaxValue;
            var reloj = new Stopwatch();
            for (int r = 0; r < Rondas; r++)
            {
                long antes = GC.GetAllocatedBytesForCurrentThread();
                reloj.Restart();
                for (int i = 0; i < Cuadros; i++) cuadro();
                reloj.Stop();
                menos = Math.Min(menos, GC.GetAllocatedBytesForCurrentThread() - antes);
                mejor = Math.Min(mejor, reloj.Elapsed.TotalMilliseconds);
            }
            UnityEngine.Debug.Log($"[Camara] {Cuadros} cuadros {que}: {menos} B, {mejor:0.00} ms (mejor de {Rondas})");
            if (menos > 0) f.Add($"{Cuadros} cuadros {que} reservaron {menos} bytes");
        }
    }
}
