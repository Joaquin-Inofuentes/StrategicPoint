using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;

namespace SP.Ambiente
{
    // Solo con "-ambauto <carpeta>": el bot juega el nivel en Play, saca capturas, escribe auto.txt y cierra.
    // Cierra siempre: si en 300 s reales (o "-ambtope <segundos>") no termino, escribe FALLO y sale con codigo 1.
    public sealed class AutoPartidaAmbiente : MonoBehaviour
    {
        public const string Argumento = "-ambauto";
        const float Dt = 1f / 30f, Tope = 420f;

        NivelAmbiente nivel;
        float limite = 300f, inicio;
        bool cerrado;
        string carpeta;
        RenderTexture destino;
        bool dibuja;
        int errores;
        readonly StringBuilder informe = new StringBuilder();
        readonly HashSet<string> sacadas = new HashSet<string>();

        public void Iniciar(NivelAmbiente n, string[] args)
        {
            nivel = n;
            int i = Array.IndexOf(args, Argumento);
            carpeta = i + 1 < args.Length ? args[i + 1] : "Temp/ambauto";
            carpeta = Path.Combine(carpeta, n.gameObject.scene.name);
            Directory.CreateDirectory(carpeta);
            dibuja = SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null;
            if (dibuja) destino = new RenderTexture(1280, 720, 24);
            Application.logMessageReceived += Registro;
            int t = Array.IndexOf(args, "-ambtope");
            if (t >= 0 && t + 1 < args.Length && float.TryParse(args[t + 1], out float s)) limite = s;
            inicio = Time.realtimeSinceStartup;
            Time.captureDeltaTime = Dt;
            nivel.Automatico = true;
            nivel.Camara.targetTexture = destino;
            nivel.Camara.enabled = false;
            StartCoroutine(Correr());
        }

        // Vigia aparte de la corrutina: si esta muere por una excepcion o la partida se eterniza, igual se cierra.
        void Update()
        {
            if (cerrado || nivel == null || Time.realtimeSinceStartup - inicio < limite) return;
            informe.Insert(0, $"FALLO nivel={nivel.gameObject.scene.name} no termino en {limite:0}s reales: estado={nivel.Estado} tiempo={nivel.Tiempo:0}s capturas={sacadas.Count} objetivo={nivel.TextoDelObjetivo()}\n");
            Cerrar(false);
        }

        void Cerrar(bool bien)
        {
            cerrado = true;
            StopAllCoroutines();
            File.WriteAllText(Path.Combine(carpeta, "auto.txt"), informe.ToString());
            Debug.Log("[AutoPartidaAmbiente]\n" + informe);
            Application.logMessageReceived -= Registro;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.Exit(bien ? 0 : 1);
#else
            Application.Quit(bien ? 0 : 1);
#endif
        }

        void Registro(string texto, string pila, LogType tipo)
        {
            if (tipo == LogType.Log || tipo == LogType.Warning) return;
            if (pila.Contains("UnityEditor.Search") && !pila.Contains("SP.")) return;
            errores++;
            informe.AppendLine("ERROR: " + texto + "\n" + pila);
        }

        IEnumerator Correr()
        {
            var bot = new BotAmbiente(nivel);
            var vias = nivel as NivelVias;
            var temporal = nivel as NivelTemporal;
            int pasos = 0, vidaMinima = JugadorAmbiente.VidaMaxima;
            while (nivel.Estado == EstadoAmbiente.Jugando && nivel.Tiempo < Tope)
            {
                nivel.Paso(bot.Mandar(Dt), Dt);
                vidaMinima = Mathf.Min(vidaMinima, nivel.Jugador.Salud.Current);
                string toma = null; Vector3? desde = null, hacia = null;
                if (nivel.Tiempo > 0.5f && !sacadas.Contains("1_inicio")) toma = "1_inicio";
                else if (vias != null)
                {
                    var t = vias.Trenes[0];
                    if (t.Fase == FaseDelTren.Aviso && !sacadas.Contains("2_aviso_de_tren")) { toma = "2_aviso_de_tren"; desde = new Vector3(9f, 4f, 12f); hacia = new Vector3(0f, 1.5f, 27f); }
                    else if (t.Fase == FaseDelTren.Paso && t.Avance > 112f && !sacadas.Contains("3_tren_pasando")) { toma = "3_tren_pasando"; desde = new Vector3(10f, 4f, 13f); hacia = new Vector3(-6f, 2f, 27f); }
                    else if (vias.Heli.Fase == FaseDelHeli.Rafaga && !sacadas.Contains("4_heli_disparando")) toma = "4_heli_disparando";
                    else if (nivel.Tiempo > 12f && !sacadas.Contains("5_heli_reflector")) { toma = "5_heli_reflector"; desde = vias.Heli.transform.position + new Vector3(14f, -3f, -22f); hacia = vias.Heli.transform.position + new Vector3(0f, -4f, 0f); }
                    else if (vias.Balizas >= 2 && bot.Objetivo == vias.Heli.Salud && !sacadas.Contains("6_tirando_al_heli")) toma = "6_tirando_al_heli";
                    else if (vias.Heli.Fase == FaseDelHeli.Cayendo && vias.Heli.transform.position.y < 8f) { toma = "7_derribado"; var hp = vias.Heli.transform.position; desde = hp + new Vector3(10f, 4f, -13f); hacia = hp; }
                }
                else if (temporal != null)
                {
                    var tp = temporal.Tornado.transform.position;
                    if (nivel.Tiempo > 3f && !sacadas.Contains("2_tornado")) { toma = "2_tornado"; desde = tp + new Vector3(18f, 7f, -30f); hacia = tp + Vector3.up * 11f; }
                    else if (temporal.Huracan.Fase == FaseDelHuracan.Rafaga && temporal.Huracan.Intensidad > 0.9f && !sacadas.Contains("3_rafaga")) toma = "3_rafaga";
                    else if (temporal.Tornado.DistanciaA(nivel.Jugador.transform.position) < 20f && !sacadas.Contains("4_tornado_cerca")) { toma = "4_tornado_cerca"; desde = nivel.Jugador.Ojos; hacia = tp + Vector3.up * 7f; }
                    else if (temporal.Encendido && temporal.Aguante > 9f && !sacadas.Contains("5_heli_aliado")) { toma = "5_heli_aliado"; desde = new Vector3(14f, 5f, 68f); hacia = temporal.Aliado.transform.position + Vector3.down * 4f; }
                    else if (temporal.Aliado != null && temporal.Aliado.Aterrizando && temporal.Aliado.transform.position.y < 3f) { toma = "6_heli_aterrizado"; desde = new Vector3(9f, 4f, 78f); hacia = new Vector3(0f, 2f, 90f); }
                }
                if (toma != null && !sacadas.Contains(toma)) yield return Foto(toma, desde, hacia);
                if (++pasos % 3 == 0) yield return null;
            }
            bool gano = nivel.Estado == EstadoAmbiente.Ganado;
            yield return Foto("8_final", null, null);
            informe.Insert(0, $"{(gano && errores == 0 ? "OK" : "FALLO")} nivel={nivel.gameObject.scene.name} estado={nivel.Estado} tiempo={nivel.Tiempo:0}s bajas={nivel.Bajas} vida_minima={vidaMinima} balas_desviadas={nivel.BalasDesviadas} errores={errores} capturas={sacadas.Count} objetivo={nivel.TextoDelObjetivo()}\n");
            Cerrar(gano && errores == 0);
        }

        IEnumerator Foto(string nombre, Vector3? desde, Vector3? hacia)
        {
            sacadas.Add(nombre);
            if (!dibuja) yield break;
            var c = nivel.Camara;
            var lugar = c.transform.position; var giro = c.transform.rotation;
            if (desde.HasValue) c.transform.SetPositionAndRotation(desde.Value, Quaternion.LookRotation(hacia.Value - desde.Value));
            c.enabled = true;
            for (int i = 0; i < 4; i++) yield return null;
            var pedido = new RenderPipeline.StandardRequest { destination = destino };
            RenderPipeline.SubmitRenderRequest(c, pedido);
            var img = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            var antes = RenderTexture.active;
            RenderTexture.active = destino;
            img.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
            RenderTexture.active = antes;
            File.WriteAllBytes(Path.Combine(carpeta, nombre + ".png"), img.EncodeToPNG());
            Destroy(img);
            c.enabled = false;
            c.transform.SetPositionAndRotation(lugar, giro);
            Debug.Log("[AutoPartidaAmbiente] foto " + nombre);
        }
    }
}
