using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;

namespace SP.Moba
{
    // Solo con "-mobaauto <carpeta>": seis bots juegan una partida entera en Play, saca las capturas, escribe auto.txt y cierra.
    public sealed class AutoPartidaMoba : MonoBehaviour
    {
        public const string Argumento = "-mobaauto";
        const float TopeDeSegundos = 2700f;
        JuegoMoba juego;
        string carpeta;
        RenderTexture destino;
        bool dibuja;
        int errores;
        readonly StringBuilder informe = new StringBuilder();
        readonly HashSet<string> sacadas = new HashSet<string>();

        public void Iniciar(JuegoMoba j, string[] args)
        {
            juego = j;
            int i = Array.IndexOf(args, Argumento);
            carpeta = i + 1 < args.Length ? args[i + 1] : "Temp/mobaauto";
            Directory.CreateDirectory(carpeta);
            dibuja = SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null;
            if (dibuja) destino = new RenderTexture(1280, 720, 24);
            Application.logMessageReceived += Registro;
            juego.Camara.targetTexture = destino;
            juego.Camara.enabled = false;   // solo dibuja al sacar una foto
            StartCoroutine(Vigilar(Correr()));
        }

        void Registro(string texto, string pila, LogType tipo)
        {
            if (tipo == LogType.Log || tipo == LogType.Warning) return;
            // El indexador de busqueda del Editor tira una excepcion propia al arrancar en batchmode: no es del juego.
            if (pila.Contains("UnityEditor.Search") && !pila.Contains("SP.")) return;
            errores++;
            informe.AppendLine("ERROR: " + texto + "\n" + pila);
        }

        // Una excepcion corta la corrutina sin cerrar el Editor: se anota y se sale con error.
        IEnumerator Vigilar(IEnumerator pasos)
        {
            while (true)
            {
                try { if (!pasos.MoveNext()) yield break; }
                catch (Exception ex)
                {
                    Debug.LogException(ex);
                    File.WriteAllText(Path.Combine(carpeta, "auto.txt"), "FALLO excepcion\n" + ex);
#if UNITY_EDITOR
                    UnityEditor.EditorApplication.Exit(1);
#endif
                    yield break;
                }
                yield return pasos.Current;
            }
        }

        IEnumerator Correr()
        {
            yield return Foto("01_seleccion");
            juego.Empezar(11);
            var sim = juego.Sim;
            var yo = juego.Yo;
            yo.Bot.Activo = true;
            juego.Presentar(0.05f);
            yield return Foto("02_inicio");
            // Subida de nivel manejada por una persona: aparecen los botones "+" y el punto queda libre hasta elegir.
            yo.Bot.Activo = false;
            sim.Experiencia(yo, yo.ParaSubir);
            juego.Presentar(0.05f);
            yield return Foto("02b_elegir_habilidad");
            sim.RepartirPuntos(yo);
            yo.Bot.Activo = true;
            var minutos = 0f;
            float proximoInforme = 120f;
            Unidad torreVista = null;
            while (!sim.Ganador.HasValue && sim.Tiempo < TopeDeSegundos)
            {
                for (int i = 0; i < 10 && !sim.Ganador.HasValue; i++) sim.Paso(0.05f);
                juego.Enfocar(yo.Pos);
                juego.Presentar(0.5f);
                minutos = sim.Tiempo / 60f;
                if (sim.Tiempo >= proximoInforme)
                {
                    proximoInforme += 120f;
                    informe.AppendLine($"min {minutos:0}: bajas {sim.Bajas[0]}-{sim.Bajas[1]} torres {sim.TorresDerribadas[0]}-{sim.TorresDerribadas[1]} unidades {sim.Unidades.Count} nivel propio {yo.NivelDeHeroe}");
                }
                if (!sacadas.Contains("03_carril") && sim.Tiempo > 45f) yield return Foto("03_carril");
                if (!sacadas.Contains("04_pelea") && Pelea(sim, out var centro, 3)) { juego.Enfocar(centro, 0.85f); yield return Fotograma("04_pelea"); }
                if (!sacadas.Contains("05_habilidades") && sim.Tiempo > 240f && sim.Zonas.Count > 0 && Pelea(sim, out var c2, 3) && Vector2.Distance(c2, sim.Zonas[0].Pos) < 12f) { juego.Enfocar(sim.Zonas[0].Pos, 0.75f); yield return Fotograma("05_habilidades"); }
                if (!sacadas.Contains("06_tienda") && sim.Tiempo > 200f && sim.PuedeComprar(yo) && !yo.Viva) { juego.Hud.AbrirTienda(true); juego.Presentar(0.01f); yield return Foto("06_tienda"); juego.Hud.AbrirTienda(false); }
                if (!sacadas.Contains("07_torre") && sim.Tiempo > 120f)
                {
                    torreVista = sim.Unidades.Find(u => u.Tipo == TipoDeUnidad.Torre && u.Viva && u.Fraccion < 0.6f && Heroes(sim, u.Pos, 13f) >= 1);
                    if (torreVista != null) { juego.Enfocar(torreVista.Pos); yield return Fotograma("07_torre"); }
                }
                if (!sacadas.Contains("08_tren") && sim.Tren == FaseDeTren.Paso && sim.TrenCabeza > MapaMoba.LargoDeVia * 0.5f + 10f && sim.Tiempo > 60f) { juego.Enfocar(new Vector2(75f, 75f), 1.35f); juego.Presentar(0.01f); yield return Foto("08_tren"); }
                if (!sacadas.Contains("08b_aviso") && sim.Tren == FaseDeTren.Aviso) { juego.Enfocar(MapaMoba.Cruce(0), 1f); yield return Fotograma("08b_aviso"); }
                if (!sacadas.Contains("08c_convoy") && sim.ConvoyActivo && sim.ConvoyAvance != 0f) { juego.Enfocar(sim.ConvoyPos, 0.95f); yield return Fotograma("08c_convoy"); }
                if (!sacadas.Contains("08d_chatarrero") && sim.HayMonstruo(0) && sim.Tiempo > 40f) { juego.Vista.Observador = null; juego.Enfocar(sim.Monstruo(0).Pos, 0.65f); yield return Fotograma("08d_chatarrero"); juego.Vista.Observador = yo.Bando; }
                if (!sacadas.Contains("08e_relevo") && sim.Tiempo > 90f)
                {
                    var otro = sim.Heroes.Find(h => h.Bando == yo.Bando && h != yo && h.Viva);
                    yo.Bot.Activo = false;
                    if (otro != null && juego.Relevar(otro)) { yo = juego.Yo; juego.Presentar(0.05f); juego.Enfocar(yo.Pos); yield return Foto("08e_relevo"); }
                    yo.Bot.Activo = true;
                }
                if (!sacadas.Contains("09_base") && sim.Tiempo > 30f && (sim.Tiempo > 700f)) { juego.Enfocar(sim.Nucleos[0].Pos, 1.3f); yield return Fotograma("09_base"); }
                yield return null;
            }
            bool gano = sim.Ganador.HasValue;
            if (!sacadas.Contains("06_tienda")) { juego.Hud.AbrirTienda(true); juego.Presentar(0.1f); yield return Foto("06_tienda"); juego.Hud.AbrirTienda(false); }
            if (gano)
            {
                juego.Enfocar(sim.Nucleos[1 - (int)sim.Ganador.Value].Pos);
                juego.Presentar(0.2f);
                juego.Terminar();
                yield return Foto("10_final");
            }
            var resumen = new StringBuilder();
            foreach (var h in sim.Heroes) resumen.AppendLine($"{DatosMoba.NombresDeBando[(int)h.Bando]} {h.Nombre} nv{h.NivelDeHeroe} {h.Bajas}/{h.Muertes}/{h.Asistencias} ultimos {h.Ultimos} oro {h.OroTotal:0} objetos {h.Objetos.Count}");
            informe.Insert(0, $"{(gano && errores == 0 ? "OK" : "FALLO")} ganador={(gano ? DatosMoba.NombresDeBando[(int)sim.Ganador.Value] : "ninguno")} minutos={sim.Tiempo / 60f:0.0} bajas={sim.Bajas[0]}-{sim.Bajas[1]} torres={sim.TorresDerribadas[0]}-{sim.TorresDerribadas[1]} habilidades={sim.LanzadasTotales} errores={errores} capturas={sacadas.Count}\n");
            informe.Append(resumen);
            File.WriteAllText(Path.Combine(carpeta, "auto.txt"), informe.ToString());
            Debug.Log("[AutoPartidaMoba]\n" + informe);
            Application.logMessageReceived -= Registro;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.Exit(gano && errores == 0 ? 0 : 1);
#else
            Application.Quit(gano ? 0 : 1);
#endif
        }

        static int Heroes(SimMoba s, Vector2 p, float r)
        {
            int n = 0;
            foreach (var h in s.Heroes) if (h.Viva && (h.Pos - p).sqrMagnitude < r * r) n++;
            return n;
        }

        static bool Pelea(SimMoba s, out Vector2 centro, int minimo)
        {
            foreach (var h in s.Heroes)
            {
                centro = h.Pos;
                if (!h.Viva || Heroes(s, h.Pos, 10f) < minimo) continue;
                bool a = false, c = false;
                foreach (var o in s.Heroes) if (o.Viva && (o.Pos - h.Pos).sqrMagnitude < 100f) { if (o.Bando == Bando.Aurora) a = true; else c = true; }
                if (a && c) return true;
            }
            centro = default;
            return false;
        }

        // Deja correr unos cuadros para que los efectos se vean y saca la foto sin mover el foco.
        IEnumerator Fotograma(string nombre)
        {
            for (int i = 0; i < 3; i++) { juego.Sim.Paso(0.05f); juego.Presentar(0.05f); yield return null; }
            yield return Foto(nombre);
        }

        IEnumerator Foto(string nombre)
        {
            sacadas.Add(nombre);
            if (!dibuja) yield break;
            juego.Camara.enabled = true;
            for (int i = 0; i < 3; i++) yield return null;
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
            Debug.Log("[AutoPartidaMoba] foto " + nombre);
        }
    }
}
