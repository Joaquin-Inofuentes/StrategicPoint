using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using Debug = UnityEngine.Debug;

namespace SP.Vida.Gente
{
    // Integracion en un nivel real: carga la escena, espera a GenteDeNivel, filma al grupo mas denso, dispara y cuenta reacciones.
    [DefaultExecutionOrder(1000)]
    public sealed class RecorridoCiviles : MonoBehaviour
    {
        public string escena = "SC_Operacion", video = "", informe = "Docs/FASE_VIDA/civiles/integracion.tsv";
        const int Ancho = 1280, Alto = 720;
        int errores; string primerError = "";
        Camera cam; RenderTexture rt; Texture2D lectura; Process ff;

        void Awake() => DontDestroyOnLoad(gameObject);

        IEnumerator Start()
        {
            Application.logMessageReceived += AlLog;
            Time.captureFramerate = 30;
            SceneManager.LoadScene(escena);
            float limite = Time.realtimeSinceStartup + 240f;
            while ((SceneManager.GetActiveScene().name != escena || CivilVida.Vivos.Count == 0) && Time.realtimeSinceStartup < limite) yield return null;
            for (int i = 0; i < 90; i++) yield return null;
            var gente = CivilVida.Vivos.ToList();
            int poblados = gente.Count, antesErrores = errores;
            string resultado;
            if (gente.Count == 0) resultado = "sin civiles";
            else
            {
                var centro = gente.OrderByDescending(a => gente.Count(b => (a.transform.position - b.transform.position).sqrMagnitude < 144f)).First().transform.position;
                cam = new GameObject("CamaraCiviles").AddComponent<Camera>();
                cam.fieldOfView = 45f; cam.depth = 100f;
                cam.transform.position = centro + new Vector3(0f, 9f, -13f); cam.transform.LookAt(centro + Vector3.up);
                rt = new RenderTexture(Ancho, Alto, 24); cam.targetTexture = rt;
                lectura = new Texture2D(Ancho, Alto, TextureFormat.RGB24, false);
                if (!string.IsNullOrEmpty(video))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(video)));
                    ff = Process.Start(new ProcessStartInfo("/usr/local/bin/ffmpeg", $"-loglevel error -y -f rawvideo -pix_fmt rgb24 -s {Ancho}x{Alto} -r 30 -i - -vf vflip -r 15 -c:v libx264 -preset veryfast -crf 30 -pix_fmt yuv420p -movflags +faststart \"{Path.GetFullPath(video)}\"") { UseShellExecute = false, RedirectStandardInput = true });
                }
                yield return Filmar(6f);
                SentidosCiviles.Ruido(centro + new Vector3(0f, 0f, -6f), Estimulo.Disparo, CivilVida.Oido);
                yield return Filmar(3f);
                var estados = CivilVida.Vivos.GroupBy(c => c.Estado).Select(g => g.Key + "=" + g.Count());
                resultado = "tras el disparo: " + string.Join(" ", estados);
                yield return Filmar(4f);
                if (ff != null) { ff.StandardInput.Close(); ff.WaitForExit(60000); }
            }
            string fila = $"{escena}\t{poblados}\t{errores - antesErrores}\t{resultado}\t{primerError}";
            var filas = File.Exists(informe) ? File.ReadAllLines(informe).Skip(1).Where(l => !l.StartsWith(escena + "\t")).ToList() : new List<string>();
            filas.Add(fila);
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(informe)));
            File.WriteAllLines(informe, new[] { "escena\tciviles\terrores_con_civiles\treaccion\tprimer_error" }.Concat(filas));
            Debug.Log("[RECORRIDO] " + fila);
            Application.logMessageReceived -= AlLog;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.Exit(0);
#else
            Application.Quit();
#endif
        }

        void AlLog(string msg, string pila, LogType tipo)
        {
            if (tipo == LogType.Exception || tipo == LogType.Error) { errores++; if (primerError.Length == 0) primerError = msg.Replace('\n', ' ').Replace('\t', ' '); }
        }

        IEnumerator Filmar(float segundos)
        {
            for (float t = 0f; t < segundos; t += 1f / 30f)
            {
                yield return null;
                if (ff == null) continue;
                cam.Render();
                var antes = RenderTexture.active; RenderTexture.active = rt;
                lectura.ReadPixels(new Rect(0, 0, Ancho, Alto), 0, 0, false);
                RenderTexture.active = antes;
                var d = lectura.GetRawTextureData();
                ff.StandardInput.BaseStream.Write(d, 0, d.Length);
            }
        }
    }
}
