using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace SP.Sonido
{
    // Escucha a los modos sin meter lineas en sus archivos: mira su estado publico una vez por cuadro. No cambia nada de la partida.
    public sealed class PuenteDeSonido : MonoBehaviour
    {
        Scene escena;
        Moba.JuegoMoba moba;
        Moba.SimMoba sim;
        Moba.UnidadHeroe heroe;
        readonly float[] esperas = new float[4];
        bool mobaTerminado;
        Rts.RtsDirector rts;
        Rts.RtsControles controles;
        readonly List<Rts.RtsUnidad> seleccion = new List<Rts.RtsUnidad>();
        readonly List<GameObject> raices = new List<GameObject>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Arrancar()
        {
            var g = new GameObject("PuenteDeSonido");
            DontDestroyOnLoad(g);
            g.AddComponent<PuenteDeSonido>();
        }

        void Update()
        {
            var actual = SceneManager.GetActiveScene();
            if (actual != escena) Mirar(actual);
            Moba_();
            Rts_();
        }

        // Una vez por escena: el MOBA no expone una instancia, se lo busca entre las raices.
        void Mirar(Scene s)
        {
            escena = s;
            moba = null; sim = null; heroe = null;
            if (!s.isLoaded) return;
            s.GetRootGameObjects(raices);
            foreach (var g in raices)
                if (moba == null) moba = g.GetComponentInChildren<Moba.JuegoMoba>(true);
            raices.Clear();
        }

        void Moba_()
        {
            if (moba == null || moba.Sim == null) return;
            if (moba.Sim != sim) { sim = moba.Sim; heroe = null; mobaTerminado = false; SonidosDeMoba.Empezar(); }
            var yo = moba.Yo;
            if (yo != heroe) heroe = yo;   // relevo: se toma la foto de sus esperas sin sonar
            else
                for (int i = 0; i < esperas.Length; i++)
                    if (yo.Esperas[i] > esperas[i] + 0.2f) SonidosDeMoba.Habilidad(yo.Datos.Habilidades[i], i);
            for (int i = 0; i < esperas.Length; i++) esperas[i] = yo.Esperas[i];
            if (!mobaTerminado && sim.Ganador.HasValue) { mobaTerminado = true; SonidosDeMoba.Fin(sim.Ganador.Value == yo.Bando); }
        }

        void Rts_()
        {
            var d = Rts.RtsDirector.Activo;
            if (d != rts)
            {
                rts = d; controles = null; seleccion.Clear();
                if (rts != null) SonidosDeRts.Enganchar(rts);
            }
            if (rts == null) return;
            if (controles == null && !rts.TryGetComponent(out controles)) return;
            var ahora = controles.Seleccion;
            bool cambio = ahora.Count != seleccion.Count;
            for (int i = 0; !cambio && i < ahora.Count; i++) cambio = ahora[i] != seleccion[i];
            if (cambio) { seleccion.Clear(); seleccion.AddRange(ahora); SonidosDeRts.Seleccion(ahora.Count); }
            var raton = Mouse.current;
            if (controles.LeerEntrada && ahora.Count > 0 && raton != null && raton.rightButton.wasPressedThisFrame) SonidosDeRts.Orden();
        }
    }
}
