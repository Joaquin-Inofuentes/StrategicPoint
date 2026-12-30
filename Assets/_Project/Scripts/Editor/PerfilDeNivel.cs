using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using SP.Actors;
using SP.Combat;
using SP.Core;
using UnityEditor;
using UnityEditor.Profiling;
using UnityEditor.SceneManagement;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.Profiling;

namespace SP.EditorTools
{
    // Perfil de un nivel en modo Play, sin interfaz: entra, pone a la escuadra a combatir y suma el costo de cada marcador del
    // profiler (ms propios y bytes pedidos al recolector por cuadro). Uso (sin -quit):
    //   unity_cola.sh perfil -nographics -executeMethod SP.EditorTools.PerfilDeNivel.Correr -escena SC_Gameplay -salida /ruta/perfil.txt
    [InitializeOnLoad]
    public static class PerfilDeNivel
    {
        const string Clave = "SP.PerfilDeNivel.";
        const float PasoDeJuego = 1f / 30f;

        static int cuadrosEnPlay, ultimoCuadro = -1, medidos, saltados;
        static bool preparado;
        static readonly Dictionary<string, double> ms = new Dictionary<string, double>();
        static readonly Dictionary<string, double> gc = new Dictionary<string, double>();
        static readonly Dictionary<string, long> llamadas = new Dictionary<string, long>();
        static readonly List<float> msPorCuadro = new List<float>();
        static double gcTotal;

        static PerfilDeNivel()
        {
            if (SessionState.GetBool(Clave + "activo", false)) EditorApplication.update += Paso;
        }

        static string Arg(string nombre, string def)
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, nombre);
            return i >= 0 && i + 1 < a.Length ? a[i + 1] : def;
        }

        public static void Correr()
        {
            string escena = Arg("-escena", "SC_Gameplay");
            var guid = AssetDatabase.FindAssets(escena + " t:Scene").Select(AssetDatabase.GUIDToAssetPath)
                .First(p => Path.GetFileNameWithoutExtension(p) == escena);
            EditorSceneManager.OpenScene(guid);
            SessionState.SetBool(Clave + "activo", true);
            EditorApplication.update += Paso;
            EditorApplication.isPlaying = true;
        }

        static void Paso()
        {
            try
            {
                if (!Application.isPlaying) return;
                if (cuadrosEnPlay == 0)
                {
                    Time.captureDeltaTime = PasoDeJuego;
                    Application.runInBackground = true;
                    PartidaGuardada.ModoPrueba = true;
                    ModoDios.VelocidadActiva = false;
                }
                cuadrosEnPlay++;
                if (!preparado && cuadrosEnPlay > 90) { Preparar(); preparado = true; }
                int calentamiento = 90 + int.Parse(Arg("-calentar", "150"), CultureInfo.InvariantCulture);
                if (cuadrosEnPlay == calentamiento)
                {
                    ProfilerDriver.ClearAllFrames();
                    ProfilerDriver.profileEditor = false;
                    ProfilerDriver.enabled = true;
                    Profiler.enabled = true;
                    ultimoCuadro = -1;
                }
                if (cuadrosEnPlay <= calentamiento) return;
                Juntar();
                if (medidos >= int.Parse(Arg("-cuadros", "600"), CultureInfo.InvariantCulture)) Terminar(0);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                Terminar(1);
            }
        }

        // La escuadra del jugador se planta a 18 m del enemigo mas cercano y no muere: asi se mide con disparos y efectos de verdad.
        static void Preparar()
        {
            SP.Operacion.CinematicaDeOperacion.Saltar();
            ModoDios.Poner(true);
            var todos = ActorRegistry.All.Where(s => s != null && s.Health.IsAlive).ToList();
            var propios = todos.Where(s => s.Team == SP.Combat.TeamId.Player && s.Role != RoleType.Civilian).ToList();
            var enemigos = todos.Where(s => s.Team == SP.Combat.TeamId.Enemy).ToList();
            if (propios.Count == 0 || enemigos.Count == 0) return;
            var centro = propios[0].transform.position;
            var cercano = enemigos.OrderBy(e => (e.transform.position - centro).sqrMagnitude).First();
            var haciaPropios = centro - cercano.transform.position; haciaPropios.y = 0f;
            var destino = cercano.transform.position + haciaPropios.normalized * 18f;
            for (int i = 0; i < propios.Count; i++)
            {
                var p = destino + new Vector3(i * 1.6f - 2.4f, 0f, 0f);
                if (UnityEngine.AI.NavMesh.SamplePosition(p, out var hit, 8f, UnityEngine.AI.NavMesh.AllAreas))
                    propios[i].transform.position = hit.position + Vector3.up * 0.8f;
            }
        }

        static void Juntar()
        {
            int ultimo = ProfilerDriver.lastFrameIndex;
            if (ultimo < 0) return;
            int desde = ultimoCuadro < 0 ? ultimo : Mathf.Max(ultimoCuadro + 1, ProfilerDriver.firstFrameIndex);
            for (int f = desde; f <= ultimo; f++)
            {
                using (var v = ProfilerDriver.GetHierarchyFrameDataView(f, 0, HierarchyFrameDataView.ViewModes.MergeSamplesWithTheSameName,
                    HierarchyFrameDataView.columnSelfTime, false))
                {
                    if (v == null || !v.valid) { saltados++; continue; }
                    var hijos = new List<int>();
                    v.GetItemChildren(v.GetRootItemID(), hijos);
                    float delJuego = 0f;
                    foreach (var h in hijos)
                        if (v.GetItemName(h) == "PlayerLoop")
                        {
                            delJuego += v.GetItemColumnDataAsFloat(h, HierarchyFrameDataView.columnTotalTime);
                            gcTotal += v.GetItemColumnDataAsFloat(h, HierarchyFrameDataView.columnGcMemory);
                            Sumar(v, h, "");
                        }
                    msPorCuadro.Add(delJuego);
                    medidos++;
                }
            }
            ultimoCuadro = ultimo;
        }

        static void Sumar(HierarchyFrameDataView v, int id, string padre)
        {
            var hijos = new List<int>();
            v.GetItemChildren(id, hijos);
            string nombre = v.GetItemName(id);
            double propio = v.GetItemColumnDataAsFloat(id, HierarchyFrameDataView.columnSelfTime);
            double gcPropio = v.GetItemColumnDataAsFloat(id, HierarchyFrameDataView.columnGcMemory);
            foreach (var h in hijos) gcPropio -= v.GetItemColumnDataAsFloat(h, HierarchyFrameDataView.columnGcMemory);
            // Las hojas genericas (GC.Alloc, Physics.Raycast...) se anotan con el script que las llama.
            string clave = nombre.Contains(".") && nombre.Contains("()") ? nombre : padre.Length > 0 ? padre + " > " + nombre : nombre;
            ms.TryGetValue(clave, out var a); ms[clave] = a + propio;
            gc.TryGetValue(clave, out var b); gc[clave] = b + Math.Max(0, gcPropio);
            llamadas.TryGetValue(clave, out var c); llamadas[clave] = c + (long)v.GetItemColumnDataAsFloat(id, HierarchyFrameDataView.columnCalls);
            string nuevoPadre = nombre.Contains("()") ? nombre : padre;
            foreach (var h in hijos) Sumar(v, h, nuevoPadre);
        }

        static void Terminar(int codigo)
        {
            SessionState.SetBool(Clave + "activo", false);
            EditorApplication.update -= Paso;
            ProfilerDriver.enabled = false;
            try { Escribir(Arg("-salida", "perfil.txt")); }
            catch (Exception e) { Debug.LogException(e); codigo = 1; }
            EditorApplication.Exit(codigo);
        }

        // Foto de la textura del minimapa, para comprobar a ojo que abaratar su camara no la rompio.
        static void GuardarMinimapa(string ruta)
        {
            var mapa = SP.UI.MinimapFollow.Activo;
            var rt = mapa != null && mapa.MinimapCamera != null ? mapa.MinimapCamera.targetTexture : null;
            if (rt == null) return;
            var previa = RenderTexture.active;
            RenderTexture.active = rt;
            var foto = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
            foto.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            foto.Apply();
            RenderTexture.active = previa;
            File.WriteAllBytes(ruta, foto.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(foto);
        }

        static void Escribir(string ruta)
        {
            var sb = new StringBuilder();
            int n = Math.Max(1, medidos);
            var orden = msPorCuadro.OrderBy(x => x).ToList();
            sb.AppendLine($"cuadros={medidos} saltados={saltados}");
            if (orden.Count > 0)
                sb.AppendLine($"PlayerLoop ms: media={orden.Average():0.00} p50={orden[orden.Count / 2]:0.00} p95={orden[(int)(orden.Count * 0.95f)]:0.00} max={orden[orden.Count - 1]:0.00}");
            sb.AppendLine($"GC por cuadro (bytes)={gcTotal / n:0}");
            var renderers = UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude);
            var luces = UnityEngine.Object.FindObjectsByType<Light>(FindObjectsInactive.Exclude).Where(l => l.enabled).ToArray();
            var particulas = UnityEngine.Object.FindObjectsByType<ParticleSystem>(FindObjectsInactive.Exclude);
            sb.AppendLine($"renderers={renderers.Length} conSombra={renderers.Count(r => r.enabled && r.shadowCastingMode != UnityEngine.Rendering.ShadowCastingMode.Off)} " +
                          $"skinned={renderers.OfType<SkinnedMeshRenderer>().Count()} luces={luces.Length} lucesConSombra={luces.Count(l => l.shadows != LightShadows.None)} " +
                          $"sistemasDeParticulas={particulas.Length} emitiendo={particulas.Count(p => p.isPlaying)} soldados={ActorRegistry.All.Count}");
            sb.AppendLine("\n== ms propios por cuadro");
            foreach (var kv in ms.OrderByDescending(k => k.Value).Take(70))
                sb.AppendLine($"{kv.Value / n,8:0.000} ms  {(double)llamadas[kv.Key] / n,8:0.0} llamadas  {kv.Key}");
            sb.AppendLine("\n== bytes de GC por cuadro");
            foreach (var kv in gc.Where(k => k.Value > 0).OrderByDescending(k => k.Value).Take(40))
                sb.AppendLine($"{kv.Value / n,10:0} B  {kv.Key}");
            File.WriteAllText(ruta, sb.ToString());
            GuardarMinimapa(Path.ChangeExtension(ruta, ".minimapa.png"));
        }
    }
}
