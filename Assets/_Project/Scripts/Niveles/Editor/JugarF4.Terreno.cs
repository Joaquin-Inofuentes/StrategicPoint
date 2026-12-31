using System.Collections;
using System.Linq;
using Unity.Profiling;
using UnityEditor;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.SceneManagement;

namespace SP.EditorTools
{
    // El terreno lejano (6.000 arboles) no cargaba y ahora si: que cambia en pantalla y cuanto cuesta. Misma camara, con y sin.
    public static partial class JugarF4
    {
        static IEnumerator Terreno()
        {
            fase = "menu"; yield return Segundos(1.5f);
            foreach (var escena in (Arg("-escenas") ?? "SC_Gameplay,SC_Operacion,SC_Tutorial,SC_Nivel3").Split(','))
            {
                fase = escena;
                SP.Core.PartidaGuardada.ModoPrueba = true; SP.Operacion.CinematicaDeRapel.YaVista = true;
                SP.Core.SceneLoader.Cargar(escena);
                yield return Hasta(() => SceneManager.GetActiveScene().name == escena, 60f);
                yield return Segundos(3f);
                var intro = Object.FindAnyObjectByType<SP.Mision.CinematicaDeIntro>(); if (intro != null) intro.Saltar();
                yield return Segundos(2f);
                var fondo = Object.FindObjectsByType<Terrain>(FindObjectsInactive.Include).FirstOrDefault(t => t.name == "Terrain_Fondo");
                if (fondo == null || fondo.terrainData == null) { informe.Add($"TERRENO {escena}: no lo usa"); continue; }
                var cam = SP.Core.CamaraPrincipal.Actual; var centro = SP.Player.PlayerInputDriver.Activo.Brain.Current.transform.position;
                SP.Core.RelojDeJuego.PedirEscala(0f); yield return Cuadros(3);
                informe.Add($"TERRENO {escena}: memoria {Profiler.GetRuntimeMemorySizeLong(fondo.terrainData) / 1048576f:0.0} MB, arboles {fondo.terrainData.treeInstanceCount}, plano lejano {cam.farClipPlane:0} m");
                var rig = SP.Player.PlayerInputDriver.Activo.Rig; if (rig != null) rig.enabled = false;
                var tomas = new[] { ("jugador", cam.transform.position, cam.transform.rotation),
                    ("costado", centro + Vector3.up * 3f, Quaternion.Euler(0f, 90f, 0f)), ("atras", centro + Vector3.up * 3f, Quaternion.Euler(0f, 180f, 0f)),
                    ("altura", centro + Vector3.up * 35f, Quaternion.Euler(18f, 45f, 0f)) };
                var rt = new RenderTexture(960, 540, 24);
                foreach (var (nombre, p, r) in tomas)
                {
                    cam.transform.SetPositionAndRotation(p, r);
                    var ms = new float[2]; var dibujos = new long[2]; var triangulos = new long[2]; var vistos = new float[2];
                    for (int ronda = 0; ronda < 4; ronda++)
                        for (int k = 0; k < 2; k++)
                        {
                            fondo.drawHeightmap = fondo.drawTreesAndFoliage = k == 1;
                            yield return null;
                            cam.transform.SetPositionAndRotation(p, r);
                            var antes = cam.targetTexture; cam.targetTexture = rt; cam.Render();
                            using (var d = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count"))
                            using (var t = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count"))
                            {
                                var reloj = System.Diagnostics.Stopwatch.StartNew();
                                for (int i = 0; i < 3; i++) cam.Render();
                                // Leer un pixel espera a que el dibujo termine de verdad.
                                RenderTexture.active = rt; var px = new Texture2D(1, 1); px.ReadPixels(new Rect(0, 0, 1, 1), 0, 0); RenderTexture.active = null; Object.Destroy(px);
                                if (ronda > 0) ms[k] += (float)reloj.Elapsed.TotalMilliseconds / 9f;
                                cam.targetTexture = antes;
                                dibujos[k] = UnityStats.drawCalls; triangulos[k] = UnityStats.triangles;
                            }
                            if (ronda == 3) vistos[k] = Foto($"terreno_{escena}_{nombre}_{(k == 1 ? "con" : "sin")}");
                        }
                    informe.Add($"TERRENO {escena} {nombre}: dibujo {ms[0]:0.0} -> {ms[1]:0.0} ms ({(ms[1] / Mathf.Max(0.01f, ms[0]) - 1f) * 100f:+0;-0} %), llamadas {dibujos[0]} -> {dibujos[1]}, triangulos {triangulos[0]} -> {triangulos[1]}");
                }
                SP.Core.RelojDeJuego.PedirEscala(1f);
            }
        }
    }
}
