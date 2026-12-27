using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SP.Zombis.Olas
{
    // Solo con "-olasauto <carpeta>": cuatro bots juegan 10 olas en la arena en Play, sacan capturas, escriben auto_<arena>.txt y cierran.
    // Con "-olasmenu" ademas saca la eleccion de arena del menu principal.
    public sealed class AutoPartidaOlas : MonoBehaviour
    {
        public const string Argumento = "-olasauto", ClaveDeRecord = "sp_zombi_olas_prueba";
        public const int Olas = 10;
        const float Dt = 1f / 30f, TopeDeSegundos = 1800f;

        JuegoDeOlas juego;
        string carpeta, arena;
        RenderTexture destino;
        bool dibuja, conMenu;
        int errores;
        readonly StringBuilder informe = new StringBuilder();
        readonly HashSet<string> sacadas = new HashSet<string>();

        public void Iniciar(JuegoDeOlas j, string[] args)
        {
            juego = j; arena = j.Arena.Id;
            int i = Array.IndexOf(args, Argumento);
            carpeta = i + 1 < args.Length ? args[i + 1] : "Temp/olasauto";
            conMenu = Array.IndexOf(args, "-olasmenu") >= 0;
            Directory.CreateDirectory(carpeta);
            dibuja = SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null;
            if (dibuja) destino = new RenderTexture(1280, 720, 24);
            RecordDeOlas.Borrar(arena, ClaveDeRecord);
            Application.logMessageReceived += Registro;
            Time.captureDeltaTime = Dt;
            juego.Camara.targetTexture = destino;
            juego.Camara.enabled = false;
            StartCoroutine(Correr());
        }

        void Registro(string texto, string pila, LogType tipo)
        {
            if (tipo == LogType.Log || tipo == LogType.Warning) return;
            if (pila.Contains("UnityEditor.Search") && !pila.Contains("SP.")) return;
            errores++;
            informe.AppendLine("ERROR: " + texto);
        }

        IEnumerator Correr()
        {
            var a = juego.Arena;
            a.Automatico = true;
            float enEstado = 0f;
            var estado = a.Estado;
            int cuadro = 0;
            while (a.Superadas < Olas && a.Estado != EstadoDeOlas.Terminada && a.Tiempo < TopeDeSegundos)
            {
                juego.Avanzar(default, Dt);
                if (a.Estado != estado)
                {
                    string linea = $"{a.Tiempo:0}s {a.Estado} ola {a.Ola} (chapas {a.Chapas}, bajas {a.Bajas}, reanimados {a.Reanimados}, compras {a.Compras}, barricadas {EnPie()}, torreta {a.Torreta.Municion})";
                    informe.AppendLine(linea); Debug.Log("[AutoPartidaOlas] " + linea);
                    estado = a.Estado; enEstado = 0f;
                }
                enEstado += Dt;
                string toma = null;
                Vector3 desde = default, mira = default;
                if (estado == EstadoDeOlas.Preparacion && a.Ola == 1 && enEstado > 4f) { toma = "1_preparacion"; desde = new Vector3(-15f, 13f, -22f); mira = new Vector3(2f, 0f, 3f); }
                else if (estado == EstadoDeOlas.Ola && a.Ola >= 2 && Delante(18f) >= 3) toma = "2_ola";
                else if (estado == EstadoDeOlas.Ola && a.Jefe != null && a.Jefe.Salud.IsAlive && a.TiempoDeLaOla > 8f && a.Jefe.transform.position.magnitude < 24f)
                {
                    toma = "3_jefe";
                    var p = a.Jefe.transform.position;
                    var hacia = -new Vector3(p.x, 0f, p.z).normalized;
                    desde = p + hacia * 8f + Vector3.up * 3.6f; mira = p + Vector3.up * 1.6f;
                }
                else if (estado == EstadoDeOlas.Ola && a.Ola >= 3 && Contra(out var b, out var fuera))
                {
                    toma = "4_barricada";
                    desde = b - fuera * 7f + Vector3.up * 3.4f + Vector3.Cross(Vector3.up, fuera) * 2.5f; mira = b + Vector3.up * 0.6f;
                }
                else if (estado == EstadoDeOlas.Ola && a.Ola >= 8 && a.TiempoDeLaOla > 14f) { toma = "5_ola8"; desde = new Vector3(16f, 15f, -20f); mira = new Vector3(0f, 0f, 2f); }
                if (toma != null && !sacadas.Contains(toma))
                {
                    // Los encuadres desde afuera van sin el arma en mano.
                    var arma = juego.Camara.transform.Find("ArmaEnMano").gameObject;
                    if (desde != default) { arma.SetActive(false); juego.Camara.transform.SetPositionAndRotation(desde, Quaternion.LookRotation(mira - desde)); }
                    yield return Foto(toma);
                    arma.SetActive(true);
                }
                if (++cuadro % 4 == 0) yield return null;
            }
            bool llego = a.Superadas >= Olas;
            int superadas = a.Superadas;
            float tiempo = a.Tiempo;
            // La pantalla final, por la via real: cae todo el equipo.
            for (int i = 0; i < 600 && a.Estado != EstadoDeOlas.Terminada; i++)
            {
                foreach (var s in a.Supervivientes) if (s.EnPie) s.Salud.TakeDamage(1000, -1);
                juego.Avanzar(default, Dt);
            }
            yield return Foto("6_final");
            bool record = RecordDeOlas.Ola(arena, ClaveDeRecord) == superadas;
            bool ok = llego && record && errores == 0;
            informe.Insert(0, $"{(ok ? "OK" : "FALLO")} arena={arena} olas={superadas} tiempo={tiempo:0}s bajas={a.Bajas} reanimados={a.Reanimados} compras={a.Compras} record={record} errores={errores} capturas={sacadas.Count}\n");
            File.WriteAllText(Path.Combine(carpeta, "auto_" + arena + ".txt"), informe.ToString());
            Debug.Log("[AutoPartidaOlas]\n" + informe);
            if (conMenu && dibuja) { yield return Menu(); ok &= errores == 0; }
            RecordDeOlas.Borrar(arena, ClaveDeRecord);
            Application.logMessageReceived -= Registro;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.Exit(ok && errores == 0 ? 0 : 1);
#else
            Application.Quit(ok ? 0 : 1);
#endif
        }

        IEnumerator Menu()
        {
            DontDestroyOnLoad(gameObject);
            foreach (Transform hijo in transform) hijo.gameObject.SetActive(false);   // los supervivientes no salen en la foto del menu
            SceneManager.LoadScene("SC_MainMenu");
            for (int i = 0; i < 20; i++) yield return null;
            // La camara del menu (o una propia); se recorren solo las raices de la escena, sin busquedas globales.
            var raices = SceneManager.GetActiveScene().GetRootGameObjects();
            Camera camara = null;
            foreach (var r in raices) if (camara == null) camara = r.GetComponentInChildren<Camera>();
            if (camara == null) camara = new GameObject("CamaraDeFoto").AddComponent<Camera>();
            foreach (var r in raices)
                foreach (var c in r.GetComponentsInChildren<Canvas>())
                    if (c.isRootCanvas && c.renderMode == RenderMode.ScreenSpaceOverlay) { c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = camara; c.planeDistance = 1f; }
            camara.targetTexture = destino;
            juego = null;
            yield return FotoDe(camara, "7_menu");
            foreach (var (nombre, foto) in new[] { ("ZombiButton", "8_menu_zombi"), ("Supervivencia_Olas", "9_menu_arenas") })
            {
                Button boton = null;
                foreach (var r in raices)
                    foreach (var x in r.GetComponentsInChildren<Button>())
                        if (x.name == nombre) boton = x;
                if (boton == null) { Debug.Log("[AutoPartidaOlas] falta el boton " + nombre); errores++; yield break; }
                boton.onClick.Invoke();
                yield return FotoDe(camara, foto);
            }
        }

        int EnPie()
        {
            int n = 0;
            foreach (var b in juego.Arena.Barricadas) if (b.EnPie) n++;
            return n;
        }

        // Alguna barricada con dos o mas infectados pegandole.
        bool Contra(out Vector3 donde, out Vector3 fuera)
        {
            foreach (var b in juego.Arena.Barricadas)
            {
                if (!b.EnPie) continue;
                int n = 0;
                foreach (var i in Infectado.Vivos) if (i.Salud.IsAlive && Vector3.Distance(i.transform.position, b.Lugar.position) < 3f) n++;
                if (n >= 2) { donde = b.Lugar.position; fuera = b.Lugar.forward; return true; }
            }
            donde = fuera = default;
            return false;
        }

        int Delante(float radio)
        {
            int n = 0;
            var c = juego.Camara.transform;
            foreach (var i in Infectado.Vivos)
            {
                if (!i.Salud.IsAlive) continue;
                Vector3 v = i.transform.position + Vector3.up - c.position;
                if (v.magnitude < radio && Vector3.Angle(c.forward, v) < 40f && Vision.Libre(c.position, c.position + v)) n++;
            }
            return n;
        }

        IEnumerator Foto(string nombre)
        {
            sacadas.Add(nombre);
            if (dibuja) yield return FotoDe(juego.Camara, nombre);
        }

        IEnumerator FotoDe(Camera camara, string nombre)
        {
            camara.enabled = true;
            for (int i = 0; i < 4; i++) yield return null;
            var pedido = new RenderPipeline.StandardRequest { destination = destino };
            RenderPipeline.SubmitRenderRequest(camara, pedido);
            var img = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            var antes = RenderTexture.active;
            RenderTexture.active = destino;
            img.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
            RenderTexture.active = antes;
            File.WriteAllBytes(Path.Combine(carpeta, (juego != null ? arena + "_" : "") + nombre + ".png"), img.EncodeToPNG());
            Destroy(img);
            camara.enabled = false;
            Debug.Log("[AutoPartidaOlas] foto " + nombre);
        }
    }
}
