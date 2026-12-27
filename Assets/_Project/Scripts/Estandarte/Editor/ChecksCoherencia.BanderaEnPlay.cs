using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using SP.Combat;
using SP.Estandarte;

namespace SP.EditorTools
{
    // COH-CTF-04: las partidas de bandera se juegan de verdad. Partidas ENTERAS del juego real en Play, sin graficos, con la IA
    // en los dos bandos, en los dos mapas. Es la unica comprobacion que no puede correr dentro del bucle de CorrerTodos:
    // los soldados caminan con NavMeshAgent, que fuera de Play no avanza. CorrerTodos la deja para el final y la cierra ella.
    public static partial class ChecksCoherencia
    {
        public const string IdDeBanderaEnPlay = "COH-CTF-04";
        const string CtfClave = "sp_coh_ctf04";
        const int CtfRondas = 1, CtfCapturas = 3, CtfMinutos = 6;
        const float CtfPaso = 0.05f, CtfSequiaMaxima = 90f, CtfSegundosDeJuegoMaximos = 900f;
        // Las que pedia la comprobacion anterior (20 partidas): cada bando gana entre 4 y 16 (20 %-80 %) y hay 1 captura de media.
        const float CtfParteMinima = 0.2f;

        // 5 por mapa; "-ctfpormapa 10" para medir con mas partidas.
        static int CtfPartidasPorMapa
        {
            get
            {
                var a = Environment.GetCommandLineArgs();
                int i = Array.IndexOf(a, "-ctfpormapa");
                return i >= 0 && i + 1 < a.Length && int.TryParse(a[i + 1], out var n) && n > 0 ? n : 5;
            }
        }

        [Coherencia(IdDeBanderaEnPlay)]
        static string CtfPartidasReales() => "necesita Play: se corre con -executeMethod SP.EditorTools.ChecksCoherencia.CorrerTodos en batch";

        // Entre escenas y recargas de dominio el avance vive en SessionState (texto).
        static string CtfGet(string k) => SessionState.GetString(CtfClave + k, "");
        static void CtfSet(string k, string v) => SessionState.SetString(CtfClave + k, v);

        static void CtfEmpezarEnPlay(int total, int mal, string informe)
        {
            CtfSet("total", total.ToString()); CtfSet("mal", mal.ToString()); CtfSet("informe", informe);
            CtfSet("partidas", ""); CtfSet("n", "0");
            CtfSet("prefs", AjustesDeBandera.CapturasPorRonda + " " + AjustesDeBandera.RondasParaGanar + " " + AjustesDeBandera.MinutosPorRonda);
            AjustesDeBandera.CapturasPorRonda = CtfCapturas;
            AjustesDeBandera.RondasParaGanar = CtfRondas;
            AjustesDeBandera.MinutosPorRonda = CtfMinutos;
            CtfSet("registros", string.Join("|", CtfRegistros()));
            SessionState.SetBool(CtfClave, true);
            EditorSceneManager.OpenScene(Plano_Estandarte.Ruta(AjustesDeBandera.Escenas[0]));
            CtfEnganchar();
            EditorApplication.isPlaying = true;
        }

        static float ctfNovedad, ctfSequia, ctfFin, ctfArranque;
        static int ctfVistas, ctfSemillaPuesta = -1;
        static bool ctfCargando;

        [InitializeOnLoadMethod]
        static void CtfEnganchar()
        {
            if (!SessionState.GetBool(CtfClave, false)) return;
            EditorApplication.update -= CtfPasoEnPlay;
            EditorApplication.update += CtfPasoEnPlay;
        }

        static void CtfPasoEnPlay()
        {
            float reloj = (float)EditorApplication.timeSinceStartup;
            if (ctfArranque == 0f) ctfArranque = reloj;
            if (reloj - ctfArranque > 600f) { CtfCerrar("una partida no avanzo en 10 minutos de reloj"); return; }
            if (!EditorApplication.isPlaying) return;
            Application.runInBackground = true;
            Time.captureDeltaTime = CtfPaso;
            PartidaDeBanderaAutomatica.SinDibujar();
            EditorApplication.QueuePlayerLoopUpdate();
            int n = int.Parse(CtfGet("n"));
            var mapa = AjustesDeBandera.Escenas[n / CtfPartidasPorMapa];
            var d = BanderaDirector.Activo;
            if (ctfCargando) { if (d != null && d.Partida != null && d.Partida.Fase != FaseDeBandera.Terminada) ctfCargando = false; else return; }
            if (d == null || d.Partida == null || SceneManager.GetActiveScene().name != mapa) return;
            var p = d.Partida;
            if (ctfSemillaPuesta != n)
            {
                ctfSemillaPuesta = n;
                UnityEngine.Random.InitState(n + 1);
                d.ActivarPiloto();
                ctfNovedad = ctfSequia = ctfFin = 0f; ctfVistas = 0;
            }
            float t = Time.timeSinceLevelLoad;
            int vistas = d.Robos[0] + d.Robos[1] + p.Devoluciones(TeamId.Player) + p.Devoluciones(TeamId.Enemy)
                       + p.CapturasTotales(TeamId.Player) + p.CapturasTotales(TeamId.Enemy);
            if (p.Fase == FaseDeBandera.EnJuego || p.Fase == FaseDeBandera.MuerteSubita)
            {
                if (vistas != ctfVistas) { ctfVistas = vistas; ctfNovedad = t; }
                ctfSequia = Mathf.Max(ctfSequia, t - ctfNovedad);
                if (t < CtfSegundosDeJuegoMaximos) return;
            }
            // Termino (o se paso de largo): la pantalla de resultado frena el tiempo del juego, la espera va por reloj real.
            if (ctfFin == 0f) { ctfFin = reloj; return; }
            if (reloj < ctfFin + 1f) return;
            var linea = string.Join(" ", new[]
            {
                p.Fase == FaseDeBandera.Terminada ? 1 : 0, p.Ganador == TeamId.Player ? 1 : 0, (int)t,
                d.Robos[(int)TeamId.Player], d.Robos[(int)TeamId.Enemy],
                p.CapturasTotales(TeamId.Player), p.CapturasTotales(TeamId.Enemy),
                p.Devoluciones(TeamId.Player) + p.Devoluciones(TeamId.Enemy),
                d.Caidos[(int)TeamId.Player] + d.Caidos[(int)TeamId.Enemy], (int)ctfSequia,
            }.Select(x => x.ToString(CultureInfo.InvariantCulture)));
            var v = linea.Split(' ');
            Debug.Log($"[{IdDeBanderaEnPlay}] partida {n + 1} {mapa} semilla {n + 1}: termino={v[0]} gana={(v[1] == "1" ? "Player" : "Enemy")} t={v[2]}s robos={v[3]}-{v[4]} capturas={v[5]}-{v[6]} devoluciones={v[7]} bajas={v[8]} mayorSequia={v[9]}s reloj={reloj - ctfArranque:0}s");
            CtfSet("partidas", CtfGet("partidas") + linea + "\n");
            n++;
            CtfSet("n", n.ToString());
            ctfArranque = reloj;
            if (n >= CtfPartidasPorMapa * AjustesDeBandera.Escenas.Length) { CtfCerrar(null); return; }
            SP.Core.RelojDeJuego.PedirEscala(1f);
            ctfCargando = true;
            EditorSceneManager.LoadSceneInPlayMode(Plano_Estandarte.Ruta(AjustesDeBandera.Escenas[n / CtfPartidasPorMapa]), new LoadSceneParameters(LoadSceneMode.Single));
        }

        static string[] CtfRegistros() => Directory.Exists(SP.Core.SesionLog.Carpeta) ? Directory.GetFiles(SP.Core.SesionLog.Carpeta) : new string[0];

        // Cada partida en Play deja su bitacora en Registros/: una comprobacion no puede ensuciar el repositorio.
        static void CtfBorrarRegistros()
        {
            foreach (var s in UnityEngine.Object.FindObjectsByType<SP.Core.SesionLog>()) UnityEngine.Object.DestroyImmediate(s.gameObject);
            var antes = new HashSet<string>(CtfGet("registros").Split('|'));
            foreach (var ruta in CtfRegistros()) if (!antes.Contains(ruta)) File.Delete(ruta);
        }

        static List<string> CtfJuzgar(List<int[]> partidas)
        {
            var f = new List<string>();
            int total = CtfPartidasPorMapa * AjustesDeBandera.Escenas.Length;
            if (partidas.Count < total) f.Add($"solo {partidas.Count} de {total} partidas");
            for (int i = 0; i < partidas.Count; i++)
            {
                var v = partidas[i];
                if (v[0] == 0) f.Add($"partida {i + 1}: no termina");
                if (v[3] + v[4] == 0 || v[8] == 0) f.Add($"partida {i + 1}: vacia");
                if (v[9] > CtfSequiaMaxima) f.Add($"partida {i + 1}: {v[9]} s sin novedades");
            }
            int minimo = Mathf.CeilToInt(total * CtfParteMinima);
            int propias = partidas.Count(v => v[1] == 1), rivales = partidas.Count - propias;
            if (propias < minimo || rivales < minimo) f.Add($"un bando gana casi siempre: {propias} a {rivales}");
            int anotaRival = partidas.Count(v => v[6] > 0), anotaPropio = partidas.Count(v => v[5] > 0);
            if (anotaPropio < minimo || anotaRival < minimo) f.Add($"un bando casi nunca anota: {anotaPropio} y {anotaRival} partidas de {total}");
            int capturas = partidas.Sum(v => v[5] + v[6]), devoluciones = partidas.Sum(v => v[7]);
            if (capturas < total || devoluciones == 0) f.Add($"casi no se juega: {capturas} capturas, {devoluciones} devoluciones");
            Debug.Log($"[{IdDeBanderaEnPlay}] {partidas.Count} partidas: ganan {propias} a {rivales}, anota el propio en {anotaPropio} y el rival en {anotaRival}, {capturas} capturas ({partidas.Sum(v => v[5])} propias, {partidas.Sum(v => v[6])} rivales), {devoluciones} devoluciones");
            return f;
        }

        static void CtfCerrar(string problema)
        {
            SessionState.SetBool(CtfClave, false);
            EditorApplication.update -= CtfPasoEnPlay;
            var prefs = CtfGet("prefs").Split(' ').Select(int.Parse).ToArray();
            AjustesDeBandera.CapturasPorRonda = prefs[0]; AjustesDeBandera.RondasParaGanar = prefs[1]; AjustesDeBandera.MinutosPorRonda = prefs[2];
            var partidas = CtfGet("partidas").Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(l => l.Split(' ').Select(x => int.Parse(x, CultureInfo.InvariantCulture)).ToArray()).ToList();
            CtfBorrarRegistros();
            var fallas = CtfJuzgar(partidas);
            if (problema != null) fallas.Insert(0, problema);
            int total = int.Parse(CtfGet("total")) + 1, mal = int.Parse(CtfGet("mal")) + (fallas.Count > 0 ? 1 : 0);
            string linea = fallas.Count == 0 ? "OK    " + IdDeBanderaEnPlay : "FALLA " + IdDeBanderaEnPlay + ": " + string.Join("; ", fallas);
            Debug.Log("[Coherencia] " + linea);
            Directory.CreateDirectory(Path.GetDirectoryName(ArchivoDeResultado));
            File.WriteAllText(ArchivoDeResultado, (mal == 0 ? "OK" : "FALLO") + $" {total} comprobaciones, {mal} fallas\n" + CtfGet("informe") + linea + "\n");
            EditorApplication.Exit(mal == 0 ? 0 : 1);
        }
    }
}
