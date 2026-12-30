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
        public const string IdDeBanderaEnPlay = "COH-CTF-04", IdDeBanderaLarga = "COH-CTF-04B";
        const int CtfPorMapaLarga = 10;   // 04B: 20 partidas (coherencia_lentas.txt: no corre en el porton rapido)
        const string CtfClave = "sp_coh_ctf04";
        const int CtfCapturas = 2;   // una ronda (6 minutos como mucho) a dos capturas
        const float CtfPaso = 0.1f, CtfSequiaMaxima = 90f, CtfSegundosDeJuegoMaximos = 900f;
        // Las que pedia la comprobacion anterior (20 partidas): cada bando gana entre 4 y 16 (20 %-80 %) y hay 1 captura de media.
        const float CtfParteMinima = 0.2f;

        // 3 por mapa (unos 3 minutos); "-ctfpormapa 10" para medir con mas partidas.
        static int CtfPorMapaCorta
        {
            get
            {
                var a = Environment.GetCommandLineArgs();
                int i = Array.IndexOf(a, "-ctfpormapa");
                return i >= 0 && i + 1 < a.Length && int.TryParse(a[i + 1], out var n) && n > 0 ? n : 3;
            }
        }

        [Coherencia(IdDeBanderaEnPlay)]
        static string CtfPartidasReales() => "necesita Play: se corre con -executeMethod SP.EditorTools.ChecksCoherencia.CorrerTodos en batch";

        [Coherencia(IdDeBanderaLarga)]
        static string CtfVictoriasRepartidas() => CtfPartidasReales();

        // CorrerTodos aparta aca las que necesitan Play. Devuelve false para todas las demas.
        static readonly List<string> ctfPendientes = new List<string>();
        static bool CtfDiferir(string id)
        {
            if (id != IdDeBanderaEnPlay && id != IdDeBanderaLarga) return false;
            ctfPendientes.Add(id);
            return true;
        }

        // Con las dos se juegan las 20 una sola vez y la corta juzga las primeras de cada mapa.
        static bool CtfPide(string id) => CtfGet("ids").Split('|').Contains(id);
        static int CtfPartidasPorMapa => Mathf.Max(CtfPide(IdDeBanderaEnPlay) ? CtfPorMapaCorta : 0, CtfPide(IdDeBanderaLarga) ? CtfPorMapaLarga : 0);

        // Entre escenas y recargas de dominio el avance vive en SessionState (texto).
        static string CtfGet(string k) => SessionState.GetString(CtfClave + k, "");
        static void CtfSet(string k, string v) => SessionState.SetString(CtfClave + k, v);

        static void CtfEmpezarEnPlay(int total, int mal, string informe)
        {
            CtfSet("ids", string.Join("|", ctfPendientes)); ctfPendientes.Clear();
            CtfSet("total", total.ToString()); CtfSet("mal", mal.ToString()); CtfSet("informe", informe);
            CtfSet("partidas", ""); CtfSet("n", "0"); CtfSet("abierta", "0"); CtfSet("hecha", "");
            CtfCopiarMateriales();
            CtfPreferenciasDeFabrica();
            CtfSet("registros", string.Join("|", CtfRegistros()));
            SessionState.SetBool(CtfClave, true);
            CtfAbrir(0);
        }

        // Cada partida es una sesion de Play nueva: estaticos, ids y reloj arrancan de cero y la semilla la repite igual.
        static void CtfAbrir(int n)
        {
            CtfNoGuardarMateriales();
            EditorSceneManager.OpenScene(Plano_Estandarte.Ruta(AjustesDeBandera.Escenas[n / CtfPartidasPorMapa]));
            ctfArranque = (float)EditorApplication.timeSinceStartup;
            CtfEnganchar();
            EditorApplication.isPlaying = true;
        }

        // Antes de que despierte nada de la escena: paso fijo, semilla, numeracion y piloto.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void CtfSembrar()
        {
            if (!SessionState.GetBool(CtfClave, false)) return;
            Time.captureDeltaTime = CtfPaso;
            UnityEngine.Random.InitState(int.Parse(CtfGet("n")) + 1);
            SP.Actors.Soldier.ResetIdCounterForTests();
            BanderaDirector.PilotoForzado = true;
            BanderaDirector.CapturasForzadas = CtfCapturas;
        }

        static float ctfArranque, ctfVolcado = 60f;   // a los 60 s sin novedades deja escrito donde esta cada uno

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
            if (reloj - ctfArranque > 300f) { CtfCerrar("una partida no avanzo en 5 minutos de reloj"); return; }
            int n = int.Parse(CtfGet("n"));
            int total = CtfPartidasPorMapa * AjustesDeBandera.Escenas.Length;
            if (!EditorApplication.isPlaying)
            {
                // Termino la sesion anterior: se abre la siguiente (o se cierra la comprobacion).
                if (EditorApplication.isPlayingOrWillChangePlaymode || CtfGet("abierta") == n.ToString()) return;
                if (n >= total) { CtfCerrar(null); return; }
                CtfSet("abierta", n.ToString());
                CtfAbrir(n);
                return;
            }
            Application.runInBackground = true;
            PartidaDeBanderaAutomatica.SinDibujar();
            EditorApplication.QueuePlayerLoopUpdate();
            var d = BanderaDirector.Activo;
            if (d == null || d.Partida == null || CtfGet("hecha") == n.ToString()) return;
            var p = d.Partida;
            if (d.SequiaActual < 1f) ctfVolcado = 60f;
            else if (d.SequiaActual > ctfVolcado) { ctfVolcado += 30f; PartidaDeBanderaAutomatica.Volcar(d, d.SegundosJugados); }
            if (p.Fase != FaseDeBandera.Terminada && d.SegundosJugados < CtfSegundosDeJuegoMaximos) return;
            var linea = string.Join(" ", new[]
            {
                p.Fase == FaseDeBandera.Terminada ? 1 : 0, p.Ganador == TeamId.Player ? 1 : 0, Mathf.RoundToInt(d.SegundosJugados * 10f),
                d.Robos[(int)TeamId.Player], d.Robos[(int)TeamId.Enemy],
                p.CapturasTotales(TeamId.Player), p.CapturasTotales(TeamId.Enemy),
                p.Devoluciones(TeamId.Player) + p.Devoluciones(TeamId.Enemy),
                d.Caidos[(int)TeamId.Player] + d.Caidos[(int)TeamId.Enemy], Mathf.RoundToInt(d.MayorSequia),
            }.Select(x => x.ToString(CultureInfo.InvariantCulture)));
            var v = linea.Split(' ');
            Debug.Log($"[{IdDeBanderaEnPlay}] partida {n + 1} semilla {n + 1} {SceneManager.GetActiveScene().name}: termino={v[0]} gana={(v[1] == "1" ? "Player" : "Enemy")} decimas={v[2]} robos={v[3]}-{v[4]} capturas={v[5]}-{v[6]} devoluciones={v[7]} bajas={v[8]} mayorSequia={v[9]}s");
            Debug.Log($"[{IdDeBanderaEnPlay}] reloj de la partida {reloj - ctfArranque:0}s");
            CtfSet("partidas", CtfGet("partidas") + linea + "\n");
            CtfSet("hecha", n.ToString());
            CtfSet("n", (n + 1).ToString());
            ctfArranque = reloj;
            EditorApplication.isPlaying = false;
        }

        // Se mide el juego de fabrica: lo que haya quedado guardado en este editor (dificultad, GOAP, clima, dano) se aparta
        // mientras se juega y se repone al cerrar.
        static IEnumerable<(string clave, bool real)> CtfPreferencias() => new[]
            {
                "sp_dificultad_v2", "sp_dificultad_adaptativa", "sp_goap", "sp_bandera_capturas", "sp_bandera_rondas",
                "sp_bandera_minutos", "sp_bandera_mapa", "sp_amb_tormenta_cuenca",
            }.Concat(AjustesDeBandera.Escenas.Select(e => "sp_amb_" + e)).Select(c => (c, false))
            .Concat(new[] { ("ajuste_dano_propio", true), ("ajuste_dano_enemigo", true) });

        static void CtfPreferenciasDeFabrica()
        {
            foreach (var (clave, real) in CtfPreferencias())
            {
                CtfSet("pref_" + clave, !PlayerPrefs.HasKey(clave) ? ""
                    : real ? PlayerPrefs.GetFloat(clave).ToString("R", CultureInfo.InvariantCulture) : PlayerPrefs.GetInt(clave).ToString(CultureInfo.InvariantCulture));
                PlayerPrefs.DeleteKey(clave);
            }
            PlayerPrefs.Save();
        }

        static void CtfReponerPreferencias()
        {
            foreach (var (clave, real) in CtfPreferencias())
            {
                var v = CtfGet("pref_" + clave);
                if (v == "") PlayerPrefs.DeleteKey(clave);
                else if (real) PlayerPrefs.SetFloat(clave, float.Parse(v, CultureInfo.InvariantCulture));
                else PlayerPrefs.SetInt(clave, int.Parse(v, CultureInfo.InvariantCulture));
            }
            PlayerPrefs.Save();
        }

        static string[] CtfRegistros() => Directory.Exists(SP.Core.SesionLog.Carpeta) ? Directory.GetFiles(SP.Core.SesionLog.Carpeta) : new string[0];

        // Cada partida en Play deja su bitacora en Registros/: una comprobacion no puede ensuciar el repositorio.
        static void CtfBorrarRegistros()
        {
            foreach (var s in UnityEngine.Object.FindObjectsByType<SP.Core.SesionLog>()) UnityEngine.Object.DestroyImmediate(s.gameObject);
            var antes = new HashSet<string>(CtfGet("registros").Split('|'));
            foreach (var ruta in CtfRegistros()) if (!antes.Contains(ruta)) File.Delete(ruta);
        }

        // Jugando se retocan materiales compartidos; al salir de Play quedan marcados y Unity los guardaria en el repositorio.
        static void CtfNoGuardarMateriales()
        {
            foreach (var m in Resources.FindObjectsOfTypeAll<Material>())
                if (EditorUtility.IsPersistent(m) && EditorUtility.IsDirty(m)) EditorUtility.ClearDirty(m);
        }

        const string CtfMateriales = "Assets/_Project/Materials", CtfCopia = "Logs/coh_ctf04_materiales";

        // Quitar la marca no siempre alcanza (algo los escribe igual): se guardan como estaban y se reponen al cerrar.
        static void CtfCopiarMateriales()
        {
            if (Directory.Exists(CtfCopia)) Directory.Delete(CtfCopia, true);
            foreach (var ruta in Directory.GetFiles(CtfMateriales, "*.mat", SearchOption.AllDirectories))
            {
                var destino = Path.Combine(CtfCopia, ruta.Substring(CtfMateriales.Length + 1));
                Directory.CreateDirectory(Path.GetDirectoryName(destino));
                File.Copy(ruta, destino);
            }
        }

        static void CtfReponerMateriales()
        {
            if (!Directory.Exists(CtfCopia)) return;
            foreach (var copia in Directory.GetFiles(CtfCopia, "*.mat", SearchOption.AllDirectories))
            {
                var ruta = Path.Combine(CtfMateriales, copia.Substring(CtfCopia.Length + 1));
                var antes = File.ReadAllBytes(copia);
                if (!File.Exists(ruta) || !File.ReadAllBytes(ruta).SequenceEqual(antes)) File.WriteAllBytes(ruta, antes);
            }
            Directory.Delete(CtfCopia, true);
        }

        static List<string> CtfJuzgar(List<int[]> partidas, int total)
        {
            var f = new List<string>();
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
            int anotaRival = partidas.Count(v => v[6] > 0), anotaPropio = partidas.Count(v => v[5] > 0);
            if (anotaPropio < minimo || anotaRival < minimo) f.Add($"un bando casi nunca anota: {anotaPropio} y {anotaRival} partidas de {total}");
            int capturas = partidas.Sum(v => v[5] + v[6]), devoluciones = partidas.Sum(v => v[7]);
            if (capturas < total || devoluciones == 0) f.Add($"casi no se juega: {capturas} capturas, {devoluciones} devoluciones");
            // El reparto 20-80 % se mide en capturas y no en partidas ganadas: las partidas no se repiten igual, y con pocas
            // partidas contar victorias falla solo (con 6 y bandos parejos, una de cada cinco veces).
            if (capturas > 0 && (partidas.Sum(v => v[5]) < capturas * CtfParteMinima || partidas.Sum(v => v[6]) < capturas * CtfParteMinima))
                f.Add($"un bando anota casi siempre: {partidas.Sum(v => v[5])} a {partidas.Sum(v => v[6])}");
            Debug.Log($"[{IdDeBanderaEnPlay}] {partidas.Count} partidas: ganan {propias} a {rivales}, anota el propio en {anotaPropio} y el rival en {anotaRival}, {capturas} capturas ({partidas.Sum(v => v[5])} propias, {partidas.Sum(v => v[6])} rivales), {devoluciones} devoluciones");
            return f;
        }

        // 04B: ningun bando gana mas del 80 % y en cada mapa hay capturas de los dos.
        static List<string> CtfJuzgarLarga(List<int[]> partidas, int porMapa)
        {
            var f = new List<string>();
            int total = porMapa * AjustesDeBandera.Escenas.Length;
            if (partidas.Count < total) f.Add($"solo {partidas.Count} de {total} partidas");
            for (int i = 0; i < partidas.Count; i++)
                if (partidas[i][0] == 0 || partidas[i][3] + partidas[i][4] == 0 || partidas[i][8] == 0 || partidas[i][9] > CtfSequiaMaxima)
                    f.Add($"partida {i + 1}: no termina, vacia o mas de {CtfSequiaMaxima} s sin novedades");
            int propias = partidas.Count(v => v[1] == 1), rivales = partidas.Count - propias;
            int tope = Mathf.FloorToInt(total * (1f - CtfParteMinima));
            if (propias > tope || rivales > tope) f.Add($"un bando gana mas del 80 %: {propias} a {rivales}");
            for (int m = 0; m < AjustesDeBandera.Escenas.Length; m++)
            {
                var delMapa = partidas.Skip(m * porMapa).Take(porMapa).ToList();
                if (delMapa.Sum(v => v[5]) == 0 || delMapa.Sum(v => v[6]) == 0) f.Add($"{AjustesDeBandera.Escenas[m]}: un bando no captura nunca ({delMapa.Sum(v => v[5])}-{delMapa.Sum(v => v[6])})");
            }
            Debug.Log($"[{IdDeBanderaLarga}] {partidas.Count} partidas: ganan {propias} a {rivales}, capturas {partidas.Sum(v => v[5])} a {partidas.Sum(v => v[6])}");
            return f;
        }

        static void CtfCerrar(string problema)
        {
            SessionState.SetBool(CtfClave, false);
            EditorApplication.update -= CtfPasoEnPlay;
            var partidas = CtfGet("partidas").Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(l => l.Split(' ').Select(x => int.Parse(x, CultureInfo.InvariantCulture)).ToArray()).ToList();
            CtfBorrarRegistros();
            CtfNoGuardarMateriales();
            CtfReponerMateriales();
            CtfReponerPreferencias();
            int porMapa = CtfPartidasPorMapa, total = int.Parse(CtfGet("total")), mal = int.Parse(CtfGet("mal"));
            var lineas = "";
            foreach (var id in CtfGet("ids").Split('|'))
            {
                var fallas = id == IdDeBanderaLarga ? CtfJuzgarLarga(partidas, porMapa)
                    : CtfJuzgar(partidas.Where((v, i) => i % porMapa < CtfPorMapaCorta).ToList(), CtfPorMapaCorta * AjustesDeBandera.Escenas.Length);
                if (problema != null) fallas.Insert(0, problema);
                total++;
                if (fallas.Count > 0) mal++;
                string linea = fallas.Count == 0 ? "OK    " + id : "FALLA " + id + ": " + string.Join("; ", fallas);
                Debug.Log("[Coherencia] " + linea);
                lineas += linea + "\n";
            }
            if (CaidaFaltan) { CaidaEmpezarEnPlay(total, mal, CtfGet("informe") + lineas); return; }
            Directory.CreateDirectory(Path.GetDirectoryName(ArchivoDeResultado));
            File.WriteAllText(ArchivoDeResultado, (mal == 0 ? "OK" : "FALLO") + $" {total} comprobaciones, {mal} fallas\n" + CtfGet("informe") + lineas);
            EditorApplication.Exit(mal == 0 ? 0 : 1);
        }
    }
}
