using System.Collections;
using UnityEngine;
using SP.Core;

namespace SP.Presentation
{
    // Bug #274: "al dar una cuchillada el tiempo se relentiza y se escucha un desgarro, un buen efecto sonoro; mata de una cuchillada de [F];
    // por 1 segundo se relentiza la escena y luego vuelve a la realidad con un fiush y el logro de ganar".
    // Solo cuando la cuchillada del jugador MATA. La escena corre a ~25 % durante 0,55 s reales, suena el desgarro al empezar, y al volver a la
    // velocidad normal un barrido (fiush) y el sonido de logro con su cartel.
    public sealed class CuchilladaLenta : MonoBehaviour
    {
        public const float Escala = 0.25f;   // MDA: antes 0,15
        public const float SegundosReales = 0.55f;   // MDA: antes 1 s

        public static bool Activa { get; private set; }
        // Ronda 13 (D3): la camara lenta de cada baja con cuchillo tiene enfriamiento de 20 s (tiempo real).
        public const float EnfriamientoSegundos = 20f;
        static float proximaPermitida = -999f;
        public static int Disparadas { get; private set; }
        public static string UltimoLogro { get; private set; } = "";
        static CuchilladaLenta instancia;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { Activa = false; Disparadas = 0; UltimoLogro = ""; instancia = null; proximaPermitida = -999f; }

        public static void ResetearContadores() { Disparadas = 0; UltimoLogro = ""; proximaPermitida = -999f; }

        // Llamado por CuchilloFx cuando el jugador mata de una cuchillada.
        public static void Disparar(Vector3 donde)
        {
            if (!Application.isPlaying || Activa) return;
            if (Time.timeScale < 0.5f) return;   // pausa, camara lenta final o pantalla de resultado: no se pisa
            if (Time.unscaledTime < proximaPermitida) return;
            proximaPermitida = Time.unscaledTime + EnfriamientoSegundos;
            if (instancia == null)
            {
                var go = new GameObject("CuchilladaLenta") { hideFlags = HideFlags.HideAndDontSave };
                instancia = go.AddComponent<CuchilladaLenta>();
            }
            Disparadas++;
            instancia.StartCoroutine(instancia.Rutina(donde));
        }

        IEnumerator Rutina(Vector3 donde)
        {
            Activa = true;
            float previa = Time.timeScale;
            SP.Core.RelojDeJuego.PedirEscala(Escala);
            AudioDirector.PlayAt(SfxKind.KnifeHit, donde, 1f, 0.55f);   // el desgarro: el golpe de cuchillo grave y lento
            GenericSfx.PlayOneShot2D(GenericSfx.Get(SfxKind.Explosion), 0.18f * AudioDirector.GainFor(SfxChannel.Sfx), 0.5f, "Desgarro");
            yield return new WaitForSecondsRealtime(SegundosReales);
            Terminar();
            // Vuelve a la realidad: barrido y logro.
            GenericSfx.PlayOneShot2D(GenericSfx.Get(SfxKind.CameraSwoosh), 0.8f * AudioDirector.GainFor(SfxChannel.Sfx), 1.25f, "Fiush");
            GenericSfx.PlayOneShot2D(GenericSfx.Get(SfxKind.Logro), 0.7f * AudioDirector.GainFor(SfxChannel.Sfx), 1.12f, "Logro");
            UltimoLogro = "LOGRO · CUCHILLADA LETAL";
            SP.UI.AvisoUnico.Mostrar(UltimoLogro, 2.2f, new Color(1f, 0.85f, 0.25f), SP.UI.AvisoUnico.PrioridadAlta);
            if (previa <= 0.001f) yield break;
        }

        void Terminar()
        {
            if (!Activa) return;
            Activa = false;
            if (Mathf.Approximately(Time.timeScale, Escala)) SP.Core.RelojDeJuego.PedirEscala(1f);   // el vigilante del modo dios lo vuelve a x2 si corresponde
        }

        void OnDisable() { Terminar(); }
    }
}
