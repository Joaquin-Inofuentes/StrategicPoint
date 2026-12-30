using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;

namespace SP.Zombis
{
    // Solo con "-zombiauto <carpeta>": juega el capitulo entero en Play (cuatro bots), saca las capturas, escribe auto.txt y cierra.
    public sealed class AutoPartidaZombi : MonoBehaviour
    {
        public const string Argumento = "-zombiauto";
        const float Dt = 1f / 30f, TopeDeSegundos = 900f;

        JuegoZombi juego;
        string carpeta;
        RenderTexture destino;
        bool dibuja;
        int errores;
        readonly StringBuilder informe = new StringBuilder();
        readonly HashSet<string> sacadas = new HashSet<string>();

        public void Iniciar(JuegoZombi j, string[] args)
        {
            juego = j;
            int i = Array.IndexOf(args, Argumento);
            carpeta = i + 1 < args.Length ? args[i + 1] : "Temp/zombiauto";
            Directory.CreateDirectory(carpeta);
            dibuja = SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null;
            if (dibuja) destino = new RenderTexture(1280, 720, 24);
            Application.logMessageReceived += Registro;
            Time.captureDeltaTime = Dt;
            juego.Camara.targetTexture = destino;
            juego.Camara.enabled = false;   // solo dibuja al sacar una foto: sin GPU cada cuadro cuesta caro
            StartCoroutine(Correr());
        }

        void Registro(string texto, string pila, LogType tipo)
        {
            if (tipo == LogType.Log || tipo == LogType.Warning) return;
            // El indexador de busqueda del Editor tira una excepcion propia al arrancar en batchmode: no es del juego.
            if (pila.Contains("UnityEditor.Search") && !pila.Contains("SP.")) return;
            errores++;
            informe.AppendLine("ERROR: " + texto);
        }

        IEnumerator Correr()
        {
            var nivel = juego.Nivel;
            juego.MostrarCinematica(nivel.Intro, false);
            juego.IrAToma(0, 0.6f);
            yield return Foto("1_intro");
            if (nivel is NivelDePuzles)
                for (int t = 1; t < nivel.Intro.Length; t++) { juego.IrAToma(t, 0.6f); yield return Foto("1_intro_" + t); }
            juego.TerminarCinematica();
            nivel.Automatico = true;
            float enFase = 0f;
            var fase = nivel.Fase;
            while (nivel.Fase != FaseDelNivel.Completado && nivel.Tiempo < TopeDeSegundos)
            {
                juego.Avanzar(default, Dt);
                if (nivel.Fase != fase) { informe.AppendLine($"{nivel.Tiempo:0}s {nivel.Fase} (bajas {nivel.Bajas}, caidas {nivel.Caidas}, reanimados {nivel.Reanimados}, derrotas {nivel.Derrotas})"); Debug.Log($"[AutoPartidaZombi] {nivel.Tiempo:0}s {nivel.Fase}"); fase = nivel.Fase; enFase = 0f; }
                enFase += Dt;
                string toma = null;
                if (nivel is NivelDePuzles deP) toma = deP.FotoSugerida(juego, enFase);
                else if (fase == FaseDelNivel.Refugio && enFase > 0.4f) toma = "2_refugio";
                else if (fase == FaseDelNivel.Fusibles && nivel.FlujoDelEquipo() > 22f && Cerca(14f) >= 2) toma = "3_calle";
                else if (fase == FaseDelNivel.Fusibles && nivel.Especiales.Exists(e => e is InfectadoCampanero && e.Salud.IsAlive && Vector3.Distance(e.transform.position, juego.Yo.transform.position) < 20f)) toma = "4_estacion";
                else if (fase == FaseDelNivel.Tablero && nivel.TableroCorrecto()) toma = "5_tablero";
                else if (fase == FaseDelNivel.Alarma && enFase > 8f && (Delante(18f) >= 4 || enFase > 36f && Delante(22f) >= 2)) toma = "6_alarma";
                else if (fase == FaseDelNivel.Refugiarse && nivel.EnElRefugio(juego.Yo.transform.position) && enFase > 1f) toma = "7_comisaria";
                if (toma == "5_tablero" && !sacadas.Contains(toma))
                {
                    // Encuadre fijo: que se vean a la vez los zocalos puestos, la palanca y el esquema.
                    juego.Linterna(false);   // los companeros quedan pegados al lente
                    var desde = new Vector3(18.4f, 2.85f, 71.6f);   // por encima de las cabezas
                    juego.Camara.transform.SetPositionAndRotation(desde, Quaternion.LookRotation(new Vector3(20.8f, 1.2f, 75.3f) - desde));
                }
                if (toma != null && !sacadas.Contains(toma)) yield return Foto(toma);
                if ((int)(nivel.Tiempo / Dt) % 4 == 0) yield return null;   // cuatro pasos por cuadro
            }
            bool gano = nivel.Fase == FaseDelNivel.Completado;
            if (gano)
            {
                if (!juego.EnCinematica) juego.Avanzar(default, Dt);
                juego.IrAToma(1, 0.5f);
                yield return Foto("8_final");
                if (nivel is NivelDePuzles)
                    for (int t = 0; t < nivel.Final.Length; t++) if (t != 1) { juego.IrAToma(t, 0.7f); yield return Foto("8_final_" + t); }
            }
            informe.Insert(0, $"{(gano && errores == 0 ? "OK" : "FALLO")} completado={gano} tiempo={nivel.Tiempo:0}s bajas={nivel.Bajas} caidas={nivel.Caidas} reanimados={nivel.Reanimados} derrotas={nivel.Derrotas} errores={errores} capturas={sacadas.Count} fase={nivel.Fase}\n");
            File.WriteAllText(Path.Combine(carpeta, "auto.txt"), informe.ToString());
            Debug.Log("[AutoPartidaZombi]\n" + informe);
            Application.logMessageReceived -= Registro;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.Exit(gano && errores == 0 ? 0 : 1);
#else
            Application.Quit(gano ? 0 : 1);
#endif
        }

        int Cerca(float radio)
        {
            int n = 0;
            foreach (var i in Infectado.Vivos) if (i.Salud.IsAlive && Vector3.Distance(i.transform.position, juego.Yo.transform.position) < radio) n++;
            return n;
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
            if (!dibuja) yield break;
            juego.Camara.enabled = true;
            for (int i = 0; i < 4; i++) yield return null;   // animaciones, luces y lienzo al dia
            var pedido = new RenderPipeline.StandardRequest { destination = destino };
            RenderPipeline.SubmitRenderRequest(juego.Camara, pedido);
            var img = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            var antes = RenderTexture.active;
            RenderTexture.active = destino;
            img.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
            RenderTexture.active = antes;
            File.WriteAllBytes(Path.Combine(carpeta, nombre + ".png"), img.EncodeToPNG());
            Destroy(img);
            juego.Camara.enabled = false;
            Debug.Log("[AutoPartidaZombi] foto " + nombre);
        }
    }
}
