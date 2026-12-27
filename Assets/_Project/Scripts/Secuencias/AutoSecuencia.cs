using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace SP.Secuencias
{
    // Solo con "-secuenciaauto <carpeta>": el piloto automatico juega la mision en Play, saca las capturas, anota el resultado y pasa a la
    // siguiente; al terminar la ultima cierra.
    public sealed class AutoSecuencia : MonoBehaviour
    {
        public const string Argumento = "-secuenciaauto";
        const float Dt = 1f / 30f, TopeDeSegundos = 400f;

        public static bool Activa => Array.IndexOf(Environment.GetCommandLineArgs(), Argumento) >= 0;

        static int fallas;
        Secuencia s;
        string carpeta;
        RenderTexture destino;
        bool dibuja;
        int errores;
        readonly StringBuilder informe = new StringBuilder();
        readonly HashSet<string> sacadas = new HashSet<string>();

        public void Iniciar(Secuencia secuencia)
        {
            s = secuencia;
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, Argumento);
            carpeta = i + 1 < args.Length ? args[i + 1] : "Temp/secuenciaauto";
            Directory.CreateDirectory(carpeta);
            dibuja = SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null;
            if (dibuja) destino = new RenderTexture(1280, 720, 24);
            Application.logMessageReceived += Registro;
            Time.captureDeltaTime = Dt;
            s.Camara.targetTexture = destino;
            s.Camara.enabled = false;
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
            s.EmpezarConIntro();
            for (int i = 0; i < s.Intro.Length; i++) { s.IrAPlano(i, 0.6f); yield return Foto("1_intro_" + i); }
            s.TerminarCinematica();
            int paso = 0, fotos = 0;
            float[] marcas = { 0.08f, 0.22f, 0.4f, 0.58f, 0.82f, 0.93f };
            bool conAviso = false;
            while (s.Fase != FaseDeSecuencia.Final && s.Fase != FaseDeSecuencia.Completada && s.Tiempo < TopeDeSegundos && s.Caidas < 5)
            {
                var c = new Control();
                s.Pilotar(ref c);
                s.Paso(c, Dt);
                if (fotos < marcas.Length && s.Avance >= s.Meta * marcas[fotos] && s.EnLaMira(out _) != null) yield return Foto("2_juego_" + fotos++);
                else if (fotos < marcas.Length && s.Avance >= s.Meta * (marcas[fotos] + 0.05f)) yield return Foto("2_juego_" + fotos++);
                if (!conAviso && s.Blancos.Exists(b => b.Proyectil && b.Edad > 1.5f || b.Aviso > 0f && b.Aviso < 0.4f)) { conAviso = true; yield return Foto("3_aviso"); }
                if (++paso % 6 == 0) yield return null;
            }
            bool gano = s.Fase == FaseDeSecuencia.Final;
            if (gano)
            {
                for (int i = 0; i < s.Final.Length; i++) { s.IrAPlano(i, 0.65f); yield return Foto("8_final_" + i); }
                s.TerminarCinematica();
                yield return Foto("9_resultado");
            }
            bool bien = gano && errores == 0;
            if (!bien) fallas++;
            string linea = $"{(bien ? "OK" : "FALLO")} {s.Id} completada={gano} tiempo={s.Tiempo:0}s bajas={s.Bajas} caidas={s.Caidas} dano={s.DanoRecibido:0} vida={s.Vida:0} escolta={s.Escoltado:0} errores={errores} capturas={sacadas.Count} avance={s.Avance:0}/{s.Meta:0}\n";
            informe.Insert(0, linea);
            File.AppendAllText(Path.Combine(carpeta, "auto.txt"), informe.ToString());
            Debug.Log("[AutoSecuencia] " + informe);
            Application.logMessageReceived -= Registro;
            int siguiente = Array.IndexOf(Catalogo.Escenas, gameObject.scene.name) + 1;
            if (siguiente > 0 && siguiente < Catalogo.Escenas.Length) { SceneManager.LoadScene(Catalogo.Escenas[siguiente]); yield break; }
#if UNITY_EDITOR
            UnityEditor.EditorApplication.Exit(fallas == 0 ? 0 : 1);
#else
            Application.Quit(fallas == 0 ? 0 : 1);
#endif
        }

        IEnumerator Foto(string nombre)
        {
            sacadas.Add(nombre);
            if (!dibuja) yield break;
            s.Camara.enabled = true;
            for (int i = 0; i < 3; i++) yield return null;
            var pedido = new RenderPipeline.StandardRequest { destination = destino };
            RenderPipeline.SubmitRenderRequest(s.Camara, pedido);
            var img = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            var antes = RenderTexture.active;
            RenderTexture.active = destino;
            img.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
            RenderTexture.active = antes;
            File.WriteAllBytes(Path.Combine(carpeta, s.Id + "_" + nombre + ".png"), img.EncodeToPNG());
            Destroy(img);
            s.Camara.enabled = false;
        }
    }
}
