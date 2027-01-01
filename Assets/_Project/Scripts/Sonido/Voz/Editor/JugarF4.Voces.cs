using System.Collections;
using System.Diagnostics;
using System.Linq;
using SP.Sonido.Voz;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SP.EditorTools
{
    // Fase 4 (H): las voces con el juego andando.  XVFB=1 Tools/Linux/unity_cola.sh f4v -executeMethod SP.EditorTools.JugarF4.Correr -f4 voces -salida Logs/f4v
    public static partial class JugarF4
    {
        static IEnumerator Voces()
        {
            fase = "voces";
            yield return Segundos(3f);
            SceneManager.LoadScene("SC_Tutorial");
            yield return Segundos(6f);
            var vista = Object.FindAnyObjectByType<VistaDeVoz>();
            Anotar(vista != null, "la vista de voz existe");
            if (vista == null) yield break;
            var fuente = vista.GetComponent<AudioSource>();
            Anotar(VistaDeVoz.Reproducidos > 0, $"el tutorial arranca hablando ({VistaDeVoz.Reproducidos} clips)");

            Dialogo.Callar();
            var linea = SP.Historia.GuionDeCampana.Capitulos[1].Antes[0];
            Dialogo.Decir(linea.Texto, PrioridadDeVoz.Historia, "Aldana", "Historia/n1_a1");
            yield return Hasta(() => fuente.isPlaying, 5f);
            Anotar(fuente.isPlaying, "un dialogo suena");
            var clip = fuente.clip;
            double dsp = AudioSettings.dspTime;
            yield return Segundos(1f);
            Anotar(true, $"estado: dsp {dsp:0.00}->{AudioSettings.dspTime:0.00}, muestra {fuente.timeSamples}, carga {clip.loadState}, suena {fuente.isPlaying}, foco {Application.isFocused}, pausaAudio {AudioListener.pause}, pausaMenu {SP.Presentation.Pausa.Abierta}, hz {AudioSettings.outputSampleRate}");
            Dialogo.Decir("ESCUADRA REVIVIDA");
            yield return Segundos(0.3f);
            Anotar(fuente.clip == clip, "un aviso no tapa al dialogo");

            AudioListener.pause = true;
            yield return Segundos(0.3f);
            int muestra = fuente.timeSamples;
            yield return Segundos(1f);
            Anotar(!fuente.isPlaying && fuente.timeSamples == muestra, "en pausa la voz se frena donde va");
            AudioListener.pause = false;
            yield return Segundos(0.4f);
            Anotar(fuente.clip == clip && fuente.timeSamples > muestra, $"al volver sigue ({muestra} -> {fuente.timeSamples})");
            Dialogo.Callar();
            yield return Segundos(0.2f);
            Anotar(!fuente.isPlaying, "saltar la escena la corta");

            int antes = VistaDeVoz.Reproducidos;
            Dialogo.Decir("¡El Anzuelo agarro a Tano!");
            yield return Segundos(5f);
            Anotar(true, $"armado: clip {(fuente.clip == null ? "-" : fuente.clip.name + " " + fuente.clip.loadState)}, suena {fuente.isPlaying}, pausaMenu {SP.Presentation.Pausa.Abierta}, resuelve {new ArmadoDeFrases(new TablaDeDuraciones(Resources.Load<TextAsset>(ArmadoDeFrases.Voces + "duraciones").text).Existe, Resources.Load<TextAsset>(ArmadoDeFrases.Voces + "plantillas").text).Resolver("¡El Anzuelo agarro a Tano!")?.Count}");
            Anotar(VistaDeVoz.Reproducidos - antes >= 2, $"un texto armado suena por partes ({VistaDeVoz.Reproducidos - antes} clips)");

            // cuanto cuesta pedir cada dialogo del juego: resolver y empezar a cargar, sin frenar el cuadro
            var todos = EscanerDeDialogos.Escanear().Dialogos.Where(d => d.Fijo).Select(d => (d.Id, d.Plantilla)).Distinct().ToList();
            long peor = 0; int n = 0;
            foreach (var (id, t) in todos)
            {
                Dialogo.Callar();
                var reloj = Stopwatch.StartNew();
                Dialogo.Decir(t, PrioridadDeVoz.Historia, "Aviso", id, true);
                peor = System.Math.Max(peor, reloj.ElapsedMilliseconds);
                if (++n % 20 == 0) yield return null;
            }
            Anotar(peor < 200, $"{n} dialogos pedidos, el mas caro {peor} ms (tope 200)");

            var (cargados, bytes) = vista.Memoria();
            Anotar(cargados <= ClipsRecientes.Tope, $"despues de {n} dialogos quedan {cargados} clips de voz cargados, {bytes / 1024} KB (tope {ClipsRecientes.Tope})");
            Dialogo.Decir(linea.Texto, PrioridadDeVoz.Historia, "Aldana", "Historia/n1_a1", true);
            yield return Segundos(0.5f);
            SceneManager.LoadScene("SC_MainMenu");
            yield return Segundos(1f);
            Anotar(!fuente.isPlaying || fuente.clip != clip, "al cambiar de escena se corta");
            var despues = vista.Memoria();
            Anotar(despues.clips <= 5, $"al cambiar de escena se sueltan: quedan {despues.clips} clips, {despues.bytes / 1024} KB");
            Anotar(true, $"memoria de audio del editor: {UnityEngine.Profiling.Profiler.GetAllocatedMemoryForGraphicsDriver() / 1048576} MB graficos; clips reproducidos {VistaDeVoz.Reproducidos}");
        }
    }
}
