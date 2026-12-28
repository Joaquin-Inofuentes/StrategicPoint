using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Player;
using SP.Presentation;
using SP.Zombis;

namespace SP.EditorTools
{
    // Juega capitulos de Sal Negra en Play con la escuadra de campana: el bot maneja el cuerpo de la persona y los otros tres van con la IA y las
    // ordenes de siempre. Anota fases, caidas y errores.
    //   unity_cola.sh sal -nographics -executeMethod SP.EditorTools.PartidaDeSalNegra.Correr -salnegra 1,2,3 -salida x.txt [-tope 900] [-fotos dir] [-concine]
    [InitializeOnLoad]
    public static class PartidaDeSalNegra
    {
        const string Clave = "SP.PartidaDeSalNegra.activa";
        const float Paso = 1f / 30f;

        static PartidaDeSalNegra() { if (SessionState.GetBool(Clave, false)) EditorApplication.update += Cuadro; }

        static string Arg(string nombre, string def)
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, nombre);
            return i >= 0 && i + 1 < a.Length ? a[i + 1] : def;
        }

        static List<int> capitulos;
        static int jugados, errores, cuadroDeCarga, ultimoCuadro = -1, inmoviles;
        static double empezoReal, latido;
        static float inicio, faseDesde, proximaFoto;
        static string fase = "";
        static readonly StringBuilder informe = new StringBuilder();
        static readonly HashSet<string> fotos = new HashSet<string>(), distintos = new HashSet<string>();
        static readonly Dictionary<Camera, int> mascaras = new Dictionary<Camera, int>();

        public static void Correr()
        {
            var c = Arg(SalNegraDirector.Argumento, "1").Split(',').Select(int.Parse).ToList();
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/Zombis/" + ModoZombi.Escena(c[0]) + ".unity");
            SessionState.SetBool(Clave, true);
            EditorApplication.update += Cuadro;
            EditorApplication.isPlaying = true;
        }

        static void Registro(string texto, string pila, LogType tipo)
        {
            if (tipo == LogType.Log || tipo == LogType.Warning || pila.Contains("UnityEditor.Search") && !pila.Contains("SP.")) return;
            errores++;
            if (distintos.Add(texto) && distintos.Count <= 12) informe.AppendLine("  ERROR: " + texto + " | " + string.Join(" < ", pila.Split('\n').Where(l => l.Contains("SP.")).Take(4)));
        }

        static void Cargar(int capitulo)
        {
            fase = ""; inicio = -1f; cuadroDeCarga = Time.frameCount; empezoReal = EditorApplication.timeSinceStartup;
            Time.timeScale = 1f; mascaras.Clear();
            GuardadoZombi.Continuando = false;
            SceneLoader.CargarDirecto(ModoZombi.Escena(capitulo));
        }

        static void Cuadro()
        {
            if (!Application.isPlaying) return;
            if (capitulos == null)
            {
                capitulos = Arg(SalNegraDirector.Argumento, "1").Split(',').Select(int.Parse).ToList();
                Application.logMessageReceived += Registro;
                Time.captureDeltaTime = Paso; Application.runInBackground = true;
                PartidaGuardada.ModoPrueba = true;
                GuardadoZombi.RutaDePrueba = "Temp/partida_salnegra.json";
                Cargar(capitulos[0]);
                return;
            }
            foreach (var c in Camera.allCameras)   // solo dibuja al sacar una foto
            {
                if (Arg("-fotos", null) != null && c.targetTexture != null) continue;   // el minimapa
                if (c.cullingMask != 0) mascaras[c] = c.cullingMask;
                c.cullingMask = 0;
            }
            if (Time.frameCount < cuadroDeCarga + 5 || Time.frameCount == ultimoCuadro) return;
            ultimoCuadro = Time.frameCount;
            var d = SalNegraDirector.Activo;
            float tope = float.Parse(Arg("-tope", "900"));
            if (d == null || d.Nivel == null) { if (EditorApplication.timeSinceStartup - empezoReal > 90) Cerrar(null, "SIN DIRECTOR"); return; }
            if (inicio < 0f) { inicio = faseDesde = Time.time; }
            var n = d.Nivel;
            if (EditorApplication.timeSinceStartup > latido)
            {
                latido = EditorApplication.timeSinceStartup + 20;
                Debug.Log($"[SalNegra] cap {n.Capitulo} {d.TextoObjetivo} t={Time.time - inicio:0} vivos={n.Horda.CuantosVivos()} bajas={n.Bajas} | " + Estado(n));
            }
            string ahora = d.Cine.Activa ? "cine" : n.Fase + "/" + d.TextoObjetivo.Split('(', ' ')[0] + (n is NivelDePuzles p ? p.EtapaActual.ToString() : "");
            if (ahora != fase)
            {
                if (fase.Length > 0) informe.AppendLine($"  {fase}: {Time.time - faseDesde:0} s");
                fase = ahora; faseDesde = Time.time; proximaFoto = Time.time + 2.5f;
            }
            if (Time.time > proximaFoto) { Fotografiar(n.Capitulo + "_" + fase.Replace('/', '_')); proximaFoto = float.MaxValue; }
            if (n.Horda.CuantosVivos() + n.EspecialesVivos() >= 3 && ActorRegistry.FindNearestEnemyInRange(d.Yo.transform.position, TeamId.Player, 9f) != null) Fotografiar(n.Capitulo + "_pelea");
            foreach (var s in n.Supervivientes) if (s.Estado == EstadoDeSuperviviente.Caido) { Fotografiar(n.Capitulo + "_caido"); break; }
            if (d.Terminado && d.Victoria) { if (Time.time - faseDesde < 2f && Time.timeScale > 0f) return; Fotografiar(n.Capitulo + "_final"); Cerrar(d, "COMPLETO"); }
            else if (d.Terminado) Cerrar(d, "DERROTA");
            else if (Time.time - inicio > tope || EditorApplication.timeSinceStartup - empezoReal > 1500) Cerrar(d, "TOPE DE TIEMPO en " + fase);
        }

        static string Estado(NivelZombi n) => string.Join(" ", n.Supervivientes.Select(s =>
            $"{s.Nombre}:{(s.EnPie ? s.Salud.Current.ToString() : s.Estado.ToString())}@({s.transform.position.x:0},{s.transform.position.y:0.0},{s.transform.position.z:0}){s.Cuerpo.Brain.State}"));

        static void Fotografiar(string nombre)
        {
            string carpeta = Arg("-fotos", null);
            var cam = CamaraPrincipal.Actual;
            if (carpeta == null || cam == null || !fotos.Add(nombre)) return;
            Directory.CreateDirectory(carpeta);
            Foto.Sacar(Path.Combine(carpeta, nombre + ".jpg"), cam, mascaras.TryGetValue(cam, out int m) ? m : ~0);
        }

        static void Cerrar(SalNegraDirector d, string como)
        {
            var n = d != null ? d.Nivel : null;
            string linea = $"CAPITULO {capitulos[jugados]}: {como}";
            if (n != null) linea += $" en {Time.time - inicio:0} s · bajas {n.Bajas} · caidas {n.Caidas} · reanimados {n.Reanimados} · derrotas {n.Derrotas} · errores {errores} · {Estado(n)}";
            informe.AppendLine(linea);
            Debug.Log("[SalNegra] " + linea);
            errores = 0;
            File.WriteAllText(Arg("-salida", "Temp/salnegra.txt"), informe.ToString());
            if (++jugados < capitulos.Count) { Cargar(capitulos[jugados]); return; }
            SessionState.SetBool(Clave, false);
            EditorApplication.update -= Cuadro;
            EditorApplication.Exit(0);
        }
    }
}
