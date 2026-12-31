using System.Collections;
using UnityEngine;

namespace SP.Presentation
{
    // Bug #052/#053/#062 ("se me trabo todo", "se laguea muchisimo"): el profiler mostro que los tirones de 80-150 ms salian
    // de cosas que se creaban o cargaban la PRIMERA vez que hacian falta, en pleno combate: la malla de los sprites de
    // explosion (SpriteMeshGenerator), los pools de efectos y de trozos de derrumbe (AddComponent en el frame del estallido)
    // y los sonidos (Resources.LoadAll + datos de audio). Todo eso se hace aca una sola vez, durante la carga del nivel.
    public static class PrecalentadoDeCombate
    {
        public static bool Hecho { get; private set; }
        public static string Resumen { get; private set; } = "";
        // Trabajo por cuadro: antes eran 2,3 s en un solo cuadro.
        const long MsPorCuadro = 25;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { Hecho = false; Resumen = ""; }

        class Anfitrion : MonoBehaviour { }

        // Arranca el precalentado (repartido en cuadros). 'Hecho' queda en true al pedirlo; 'Resumen' se completa al terminar.
        public static void Ejecutar()
        {
            if (Hecho || !Application.isPlaying) return;
            Hecho = true;
            SP.Core.TrabajoDeArranque.Empezar();
            var go = new GameObject("PrecalentadoDeCombate") { hideFlags = HideFlags.HideAndDontSave };
            Object.DontDestroyOnLoad(go);
            go.AddComponent<Anfitrion>().StartCoroutine(PorPasos(go));
        }

        static IEnumerator PorPasos(GameObject anfitrion)
        {
            var total = System.Diagnostics.Stopwatch.StartNew();
            var cuadro = System.Diagnostics.Stopwatch.StartNew();
            int sprites = 0, sonidos = 0, cuadros = 1;
            foreach (var ok in SP.UI.MirillaView.PrecargarPorPasos())   // primero: es lo que se usa apenas se toma el control
                if (cuadro.ElapsedMilliseconds >= SP.Core.TrabajoDeArranque.Presupuesto(MsPorCuadro)) { yield return null; cuadros++; cuadro.Restart(); }
            // Sonidos que se sintetizan aparte de GenericSfx: el del francotirador trababa su primer disparo.
            foreach (var clip in new System.Func<AudioClip>[] { SfxSintetico.EstampidoDeFrancotirador, SfxSintetico.RafagaDeHeli })
            {
                clip(); sonidos++;
                if (cuadro.ElapsedMilliseconds >= SP.Core.TrabajoDeArranque.Presupuesto(MsPorCuadro)) { yield return null; cuadros++; cuadro.Restart(); }
            }
            foreach (var ok in SpritesReales.PrecargarPorPasos())
            {
                if (ok) sprites++;
                if (cuadro.ElapsedMilliseconds >= SP.Core.TrabajoDeArranque.Presupuesto(MsPorCuadro)) { yield return null; cuadros++; cuadro.Restart(); }
            }
            System.Action[] pools = { SpriteFx.Precalentar, Fragmentador.Precalentar, DebrisPool.Prewarm, DecalPool.Prewarm, ImpactFx.Prewarm,
                IndiceDeAdornos.Construir };   // pedido "picos de ms con cohetes": el indice de adornos se arma ahora, no en el primer derrumbe
            foreach (var paso in pools)
            {
                paso();
                yield return null; cuadros++; cuadro.Restart();
            }
            foreach (var cargo in GenericSfx.PrecargarPorPasos())
            {
                if (cargo) sonidos++;
                if (cuadro.ElapsedMilliseconds >= SP.Core.TrabajoDeArranque.Presupuesto(MsPorCuadro)) { yield return null; cuadros++; cuadro.Restart(); }
            }
            Resumen = $"sprites={sprites} sonidos={sonidos} adornos={IndiceDeAdornos.Cantidad} ({IndiceDeAdornos.MsDeConstruccion:0} ms) ms={total.ElapsedMilliseconds} cuadros={cuadros}";
            SP.Core.GameLog.Line("Precalentado de combate: " + Resumen);
            SP.Core.TrabajoDeArranque.Terminar();
            Object.Destroy(anfitrion);
        }
    }
}
