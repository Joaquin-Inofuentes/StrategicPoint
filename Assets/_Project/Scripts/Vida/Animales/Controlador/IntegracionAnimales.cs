using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using SP.Actors;
using SP.Combat;
using SP.Core;
using UnityEngine;
using UnityEngine.SceneManagement;
using Debug = UnityEngine.Debug;

namespace SP.Vida.Fauna
{
    // Prueba en Play de la integracion (-vidaint carpeta): 1) rendimiento con 100 animales a la vez; 2) los niveles poblados por
    // FaunaDeNivel: cuantos aparecen, huyen de un disparo real del EventBus y una bala los alcanza y los mata. Deja integracion.tsv y capturas.
    public sealed class IntegracionAnimales : MonoBehaviour
    {
        public static readonly string[] Niveles = { "SC_Nivel3", "SC_Dominio", "SC_Zombi_N4" };
        public Action Terminado;
        readonly StringBuilder informe = new StringBuilder("prueba\tresultado\tdetalle\n");
        string dir;
        int errores;

        public void Correr(string carpeta) { dir = carpeta; DontDestroyOnLoad(gameObject); StartCoroutine(Todo()); }

        void AlLog(string msg, string pila, LogType tipo)
        {
            if ((tipo == LogType.Exception || tipo == LogType.Error) && (msg + pila).Contains("Vida")) errores++;
        }

        void Fila(string prueba, bool ok, string detalle)
        {
            informe.Append(prueba).Append('\t').Append(ok ? "OK" : "FALLA").Append('\t').Append(detalle).Append('\n');
            Debug.Log($"[INTEGRACION] {prueba} {(ok ? "OK" : "FALLA")} {detalle}");
            File.WriteAllText(Path.Combine(dir, "integracion.tsv"), informe.ToString());
        }

        IEnumerator Todo()
        {
            Directory.CreateDirectory(dir);
            Application.logMessageReceived += AlLog;
            Time.captureFramerate = 30;
            yield return Rendimiento();
            foreach (var n in Niveles) yield return Nivel(n);
            Fila("errores_de_Vida", errores == 0, errores.ToString());
            Application.logMessageReceived -= AlLog;
            Terminado?.Invoke();
        }

        IEnumerator Rendimiento()
        {
            var fab = new FabricaAnimales(); var cat = FabricaAnimales.Cargar();
            var raiz = new GameObject("rend");
            var lista = new List<AnimalVida>();
            var azar = new System.Random(5);
            for (int i = 0; i < 100 && cat.Todos.Count > 0; i++)
            {
                var f = cat.Todos[(i * 37) % cat.Todos.Count];
                var go = fab.Crear(f.Id, new Vector3(i % 10 * 6f, 0f, i / 10 * 6f), Quaternion.Euler(0f, azar.Next(360), 0f), raiz.transform);
                if (go == null) continue;
                var a = go.GetComponent<AnimalVida>(); a.Manual = true; a.Autonomo = false; lista.Add(a);
                a.IrA(a.transform.position + a.transform.forward * 200f, i % 2 == 0);
            }
            var reloj = new Stopwatch(); double ms = 0; long basura = 0; const int cuadros = 300;
            for (int k = -30; k < cuadros; k++)
            {
                long antes = GC.GetAllocatedBytesForCurrentThread();
                reloj.Restart();
                for (int i = 0; i < lista.Count; i++) lista[i].Paso(1f / 30f);
                reloj.Stop();
                if (k >= 0) { ms += reloj.Elapsed.TotalMilliseconds; basura += GC.GetAllocatedBytesForCurrentThread() - antes; }
                yield return null;
            }
            double medio = ms / cuadros;
            Fila("rendimiento_100_cpu", medio <= 4.0, $"{lista.Count} animales, {medio:0.00} ms de CPU por cuadro (tope 4, en el Editor)");
            Fila("rendimiento_100_basura", basura / cuadros == 0, $"{basura / cuadros} B por cuadro");
            Destroy(raiz);
            yield return null;
        }

        IEnumerator Nivel(string escena)
        {
            FaunaDeNivel.Activo = true;
            var op = SceneManager.LoadSceneAsync(escena);
            if (op == null) { Fila(escena, false, "no esta en los ajustes de compilacion"); yield break; }
            while (!op.isDone) yield return null;
            for (int i = 0; i < 90; i++) yield return null;
            var fauna = FaunaDeNivel.Actual;
            int n = fauna != null ? fauna.Animales.Count : 0;
            Fila(escena + "_puebla", n > 0 && n <= FaunaDeNivel.Densidad[escena], n + " animales");
            if (n == 0) yield break;

            // un disparo real: lo publica un soldado de la escena junto a un animal que huye
            Soldier tirador = null;
            foreach (var s in ActorRegistry.All) if (s != null && s.gameObject.activeInHierarchy) { tirador = s; break; }
            AnimalVida huidizo = null;
            foreach (var a in fauna.Animales) if (a.Ficha.Reaccion == "huye" && a.Vida.IsAlive) { huidizo = a; break; }
            if (huidizo == null) huidizo = fauna.Animales[0];
            if (tirador != null)
            {
                huidizo.Calmar();
                var p = tirador.transform.position;
                huidizo.transform.position = new Vector3(p.x + 6f, huidizo.transform.position.y, p.z);
                var antes = huidizo.transform.position;
                EventBus.Instance.Publish(new ShotFiredEvent(tirador.Id));
                for (int i = 0; i < 45; i++) yield return null;
                var quiero = AnimalVida.EstadoDeReaccion(huidizo.Ficha.Reaccion);
                Fila(escena + "_oye_disparo", huidizo.Estado == quiero, $"{huidizo.Ficha.Nombre}: {huidizo.Estado} (esperado {quiero}), se movio {Vector3.Distance(antes, huidizo.transform.position):0.0} m");
            }
            else
            {
                // nivel de zombis: dispara un superviviente
                SP.Zombis.SupervivienteZombi sv = null;
                for (int i = 0; i < 300 && sv == null; i++)
                {
                    foreach (var raiz in SceneManager.GetActiveScene().GetRootGameObjects()) { sv = raiz.GetComponentInChildren<SP.Zombis.SupervivienteZombi>(); if (sv != null) break; }
                    yield return null;
                }
                if (sv == null || sv.AlDisparar == null) Fila(escena + "_oye_disparo", false, "no hay quien dispare");
                else
                {
                    for (int i = 0; i < 75; i++) yield return null;
                    huidizo.Calmar();
                    var p = sv.transform.position;
                    huidizo.transform.position = new Vector3(p.x + 6f, huidizo.transform.position.y, p.z);
                    var antes = huidizo.transform.position;
                    sv.AlDisparar.Invoke(sv, p, p + Vector3.forward * 40f);
                    for (int i = 0; i < 45; i++) yield return null;
                    var quiero = AnimalVida.EstadoDeReaccion(huidizo.Ficha.Reaccion);
                    Fila(escena + "_oye_disparo", huidizo.Estado == quiero, $"{huidizo.Ficha.Nombre}: {huidizo.Estado} (esperado {quiero}), se movio {Vector3.Distance(antes, huidizo.transform.position):0.0} m");
                }
            }

            // la bala: un rayo contra la capsula, como hace Projectile
            var victima = fauna.Animales[fauna.Animales.Count - 1];
            var col = victima.GetComponent<CapsuleCollider>();
            Physics.SyncTransforms();
            var centro = victima.transform.TransformPoint(col.center);
            bool pego = FaunaDeNivel.Cruza(victima, centro + Vector3.up * 6f, centro + Vector3.down * 2f);   // sin colision: solo la hiere un tiro que la cruce
            if (pego) victima.Vida.TakeDamage(100000, tirador != null ? tirador.Id : -1);
            for (int i = 0; i < 60; i++) yield return null;
            Fila(escena + "_bala_mata", pego && !victima.Vida.IsAlive && victima.Estado == "muerto", $"{victima.Ficha.Nombre}: rayo {(pego ? "pega" : "no pega")}, estado {victima.Estado}");

            // captura con una camara propia mirando al primer animal
            var cam = new GameObject("camCaptura").AddComponent<Camera>(); cam.enabled = false; cam.fieldOfView = 50f;
            foreach (var a in fauna.Animales) if (a.Vida.IsAlive && a.Cuerpo.Alto * a.Cuerpo.Largo > huidizo.Cuerpo.Alto * huidizo.Cuerpo.Largo) huidizo = a;
            var foco = huidizo.transform.position + Vector3.up * huidizo.Cuerpo.Alto * 0.5f;
            float d = Mathf.Max(3f, huidizo.Cuerpo.Largo * 3f);
            cam.transform.position = foco + new Vector3(d, d * 0.7f, d); cam.transform.LookAt(foco);
            var rt = new RenderTexture(1280, 720, 24); cam.targetTexture = rt; cam.Render();
            RenderTexture.active = rt;
            var t = new Texture2D(1280, 720, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); t.Apply();
            File.WriteAllBytes(Path.Combine(dir, escena + ".png"), t.EncodeToPNG());
            RenderTexture.active = null; cam.targetTexture = null; Destroy(cam.gameObject);
        }
    }
}
