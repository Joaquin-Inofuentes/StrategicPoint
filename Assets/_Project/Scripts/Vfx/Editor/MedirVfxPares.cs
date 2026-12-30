using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using SP.Vfx;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.LowLevel;
using Debug = UnityEngine.Debug;

namespace SP.EditorTools
{
    // Cuanto suma SP.Vfx a un cuadro, con ruido menor que 0,5 ms: UNA sola partida (escenarios y bots de MedirEscenas) en la
    // que los efectos se prenden y apagan en bloques de 1 s en orden ABBA, y se comparan bloques vecinos. CPU sin dibujo.
    //   unity_cola.sh x -nographics -executeMethod SP.EditorTools.MedirVfxPares.Correr -escena operacion [-mil] [-pares 150]   (sin -quit)
    // Dominio necesita XVFB=1 y sin -nographics. Agrega una linea a Logs/vfx_pares.tsv.
    [InitializeOnLoad]
    public static class MedirVfxPares
    {
        const string Clave = "SP.MedirVfxPares.";
        const int Bloque = 60, Descarte = 10, Calentamiento = 300;
        public const string Salida = "Logs/vfx_pares.tsv";

        static Escenario escena;
        static Action bot;
        static int cuadro, ultimoCuadro = -1, pares, enBloque, bloque;
        static bool enganchado, midiendo, encendido = true, mil, listo;
        static readonly Stopwatch reloj = new Stopwatch();
        static readonly List<double> delBloque = new List<double>(Bloque), todosSi = new List<double>(), todosNo = new List<double>();
        static readonly List<double> medias = new List<double>();    // un valor por bloque
        static readonly List<bool> estados = new List<bool>();
        static int conParticulas, picoParticulas, cuadrosSi, picoMil;

        static MedirVfxPares()
        {
            if (SessionState.GetBool(Clave + "activo", false)) EditorApplication.update += Paso;
        }

        static string Arg(string n, string def)
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, n);
            return i >= 0 && i + 1 < a.Length ? a[i + 1] : def;
        }

        public static void Correr()
        {
            var e = Escenario.Todos.First(x => x.Nombre == Arg("-escena", "operacion"));
            EditorSceneManager.OpenScene(e.Ruta, OpenSceneMode.Single);
            e.AntesDePlay?.Invoke();
            SessionState.SetBool(Clave + "activo", true);
            EditorApplication.update += Paso;
            EditorApplication.isPlaying = true;
        }

        static void Paso()
        {
            if (!EditorApplication.isPlaying || !Application.isPlaying || listo) return;
            try
            {
                if (escena == null) Entrar();
                if (Time.frameCount == ultimoCuadro) return;
                ultimoCuadro = Time.frameCount;
                cuadro++;
                if (cuadro == 30) bot = escena.Preparar?.Invoke();
                if (cuadro >= 30 + escena.CuadrosDeAdelanto) Time.captureDeltaTime = 1f / 60f;
                if (!midiendo && cuadro >= 30 + escena.CuadrosDeAdelanto + Calentamiento) { midiendo = true; bloque = 0; enBloque = 0; Poner(true); }
                // Campaña: la pelea se agota sola; se vuelve a plantar la escuadra junto al enemigo mas cercano cada 4 s (cae
                // igual en bloques con y sin efectos).
                if (midiendo && cuadro % 240 == 0 && escena.Nombre == "operacion")
                {
                    // Y los enemigos no mueren: sin esto el tiroteo se acaba y casi no quedan efectos que medir.
                    foreach (var soldado in SP.Core.ActorRegistry.All)
                        if (soldado != null && soldado.Team == SP.Combat.TeamId.Enemy) soldado.Health.Invulnerable = true;
                    escena.Preparar?.Invoke();
                }
                if (bloque >= pares * 2) Terminar();
            }
            catch (Exception ex) { Debug.LogException(ex); SessionState.SetBool(Clave + "activo", false); EditorApplication.Exit(1); }
        }

        static void Entrar()
        {
            escena = Escenario.Todos.First(x => x.Nombre == Arg("-escena", "operacion"));
            pares = int.Parse(Arg("-pares", "150"));
            mil = Environment.GetCommandLineArgs().Contains("-mil");
            Application.runInBackground = true;
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
            UnityEngine.Rendering.OnDemandRendering.renderFrameInterval = 1000000;
            SP.Core.PartidaGuardada.ModoPrueba = true;
            SP.Core.ModoDios.VelocidadActiva = false;
            Time.captureDeltaTime = escena.PasoDeAdelanto > 0f ? escena.PasoDeAdelanto : 1f / 60f;
            foreach (LogType t in Enum.GetValues(typeof(LogType))) Application.SetStackTraceLogType(t, StackTraceLogType.None);
            if (mil) SP.Mil.Fx.Controlador.EnganchesMil.Activar(true);
            Enganchar();
        }

        struct Fin { } struct Juego { }

        static void Enganchar()
        {
            if (enganchado) return;
            enganchado = true;
            var bucle = PlayerLoop.GetCurrentPlayerLoop();
            var fases = bucle.subSystemList.ToList();
            fases.Insert(0, new PlayerLoopSystem { type = typeof(MedirVfxPares), updateDelegate = () => reloj.Restart() });
            fases.Add(new PlayerLoopSystem { type = typeof(Fin), updateDelegate = AlTerminarCuadro });
            bucle.subSystemList = fases.ToArray();
            for (int f = 0; f < bucle.subSystemList.Length; f++)
                if (bucle.subSystemList[f].type == typeof(UnityEngine.PlayerLoop.Update))
                {
                    var hijos = bucle.subSystemList[f].subSystemList.ToList();
                    hijos.Add(new PlayerLoopSystem { type = typeof(Juego), updateDelegate = () => { if (!Application.isPlaying) return; bot?.Invoke(); if (midiendo) Carga(); } });
                    bucle.subSystemList[f].subSystemList = hijos.ToArray();
                }
            PlayerLoop.SetPlayerLoop(bucle);
        }

        // Carga fija encima de la partida, igual en todos los bloques (apagados, la fachada no hace nada): la pelea sola a
        // veces casi no produce efectos y no habia que medir. Es mas exigente que la partida pelada.
        static int cargados;
        static void Carga()
        {
            var cam = SP.Core.CamaraPrincipal.Actual;
            if (cam == null) return;
            int k = cargados++;
            var t = cam.transform;
            var centro = Physics.Raycast(t.position, t.forward, out var h, 90f, ~0, QueryTriggerInteraction.Ignore) ? h.point : t.position + t.forward * 14f;
            var p = centro + new Vector3((k * 37 % 17) - 8f, 0.3f, (k * 53 % 13) - 6f) * 0.6f;
            if (k % 3 == 0) SP.Vfx.Vfx.Impacto((SuperficieVfx)(k / 3 % 8), p, Vector3.up);
            if (k % 4 == 0) SP.Vfx.Vfx.Trazador(p + Vector3.up, p + new Vector3(6f, 1f, 2f));
            if (k % 30 == 0) SP.Vfx.Vfx.Explosion(ExplosionVfx.Media, p);
            if (k % 90 == 45) SP.Vfx.Vfx.Habilidad(HabilidadVfx.GolpeSuelo, p, 3f);
        }

        // Apagado de verdad: la fachada no pide nada, no hay enganches y el nucleo no avanza ni simula particulas. Se pausa
        // en vez de borrar para que al volver la carga siga siendo la de una partida con efectos.
        static void Poner(bool si)
        {
            encendido = si;
            SP.Vfx.Vfx.Apagado = !si;
            if (si) VfxAuto.Enganchar(); else VfxAuto.Soltar();
            if (VfxNucleo.Existe)
            {
                var n = VfxNucleo.Actual;
                n.enabled = si;
                foreach (var ps in n.Capas) if (si) ps.Play(); else ps.Pause();
            }
            var relojMil = UnityEngine.Object.FindAnyObjectByType<SP.Mil.Fx.Controlador.FxMilReloj>();
            if (relojMil != null) relojMil.enabled = si;
        }

        static void AlTerminarCuadro()
        {
            double ms = reloj.Elapsed.TotalMilliseconds;
            if (!midiendo || bloque >= pares * 2) return;
            enBloque++;
            if (enBloque > Descarte)
            {
                delBloque.Add(ms);
                (encendido ? todosSi : todosNo).Add(ms);
                if (encendido && VfxNucleo.Existe)
                {
                    int p = VfxNucleo.Actual.ParticulasVivas;
                    cuadrosSi++; if (p > 0) conParticulas++;
                    picoParticulas = Math.Max(picoParticulas, p);
                    picoMil = Math.Max(picoMil, SP.Mil.Fx.Controlador.FxMil.Activos);
                }
            }
            if (enBloque < Bloque) return;
            delBloque.Sort();
            // Media recortada del bloque: los picos sueltos (recolector, ruta nueva) no son de los efectos.
            int q = delBloque.Count / 10;
            medias.Add(delBloque.Skip(q).Take(delBloque.Count - 2 * q).Average());
            estados.Add(encendido);
            delBloque.Clear(); enBloque = 0; bloque++;
            int k = bloque % 4;
            Poner(k == 0 || k == 3);   // si, no, no, si
        }

        public const string Carpeta = "Assets/_Project/Scripts/Vfx";

        public static int Git(string args, out string salida)
        {
            using (var p = Process.Start(new ProcessStartInfo("git", args) { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false }))
            {
                salida = p.StandardOutput.ReadToEnd().Trim();
                p.StandardError.ReadToEnd();
                p.WaitForExit();
                return p.ExitCode;
            }
        }

        // Los archivos del modulo en disco son exactamente los del commit (sin cambios ni archivos nuevos sin versionar).
        public static bool VfxIgualA(string commit) =>
            Git($"diff --quiet {commit} -- {Carpeta}", out _) == 0 && Git($"ls-files --others --exclude-standard -- {Carpeta}", out var nuevos) == 0 && nuevos.Length == 0;

        // Con cambios sin confirmar el resultado queda marcado y la prueba lo rechaza.
        static string CommitMedido() => Git("rev-parse --short HEAD", out var h) != 0 ? "?" : VfxIgualA(h) ? h : h + "+sucio";

        static double Mediana(List<double> v) { var o = v.OrderBy(x => x).ToList(); return o.Count == 0 ? 0 : o[o.Count / 2]; }
        static double Percentil(List<double> v, double p) { var o = v.OrderBy(x => x).ToList(); return o.Count == 0 ? 0 : o[(int)((o.Count - 1) * p)]; }

        static void Terminar()
        {
            listo = true;
            var dif = new List<double>();
            for (int i = 0; i + 1 < medias.Count; i += 2) dif.Add(estados[i] ? medias[i] - medias[i + 1] : medias[i + 1] - medias[i]);
            // Intervalo de 95 % de la mediana de las diferencias, por remuestreo con semilla.
            var azar = new System.Random(1);
            var muestras = new List<double>(4000);
            var r = new List<double>(dif.Count);
            for (int m = 0; m < 4000; m++)
            {
                r.Clear();
                for (int i = 0; i < dif.Count; i++) r.Add(dif[azar.Next(dif.Count)]);
                muestras.Add(Mediana(r));
            }
            var c = CultureInfo.InvariantCulture;
            string linea = string.Join("\t", escena.Nombre, mil ? "con_mil" : "base", dif.Count.ToString(c),
                Mediana(dif).ToString("F3", c), Percentil(muestras, 0.025).ToString("F3", c), Percentil(muestras, 0.975).ToString("F3", c),
                Percentil(todosNo, 0.5).ToString("F3", c), Percentil(todosSi, 0.5).ToString("F3", c), Percentil(todosNo, 0.95).ToString("F3", c), Percentil(todosSi, 0.95).ToString("F3", c),
                (cuadrosSi == 0 ? 0 : 100 * conParticulas / cuadrosSi).ToString(c), picoParticulas.ToString(c), picoMil.ToString(c), CommitMedido());
            Directory.CreateDirectory("Logs");
            File.AppendAllText(Salida, linea + "\n");
            Debug.Log("[MedirVfxPares] " + linea);
            SessionState.SetBool(Clave + "activo", false);
            EditorApplication.Exit(0);
        }
    }
}
