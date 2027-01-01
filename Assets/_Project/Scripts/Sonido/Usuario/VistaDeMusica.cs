using System.Collections.Generic;
using UnityEngine;
using SP.Presentation;

namespace SP.Sonido
{
    public readonly struct TemaDeMusica
    {
        public readonly AudioClip Intro, Loop, Final;   // Intro y Final pueden faltar
        public TemaDeMusica(AudioClip intro, AudioClip loop, AudioClip final) { Intro = intro; Loop = loop; Final = final; }
    }

    // Toca un tema: intro una vez, loop en lazo y final al salir. El lazo alterna dos fuentes programadas con PlayScheduled:
    // cada vuelta empieza en la muestra exacta en que termina la anterior, sin depender del relleno que agregue la compresion web.
    public sealed class VistaDeMusica : MonoBehaviour
    {
        const float SegundosDeFinalTapado = 4f;
        const double Anticipo = 4.0, Margen = 0.1;

        sealed class Voz
        {
            public TemaDeMusica Tema;
            public Pista Ranura;
            public AudioSource Intro, LoopA, LoopB, Final;
            public float Cuerpo, Cola = 1f, NoAntesDe;
            public double Proxima;
            public int Vueltas;
            public bool Saliendo, ConFinal, TaparFinal;
        }

        readonly List<Voz> sonando = new List<Voz>();
        readonly Stack<AudioSource> libres = new Stack<AudioSource>();
        Voz actual, espera;
        System.IDisposable suscripcion;

        // Volumen mas alto que sale ahora por los temas de la mision (para la suite y MusicDirector.VolumenDeLoops).
        public static float VolumenDeMision { get; private set; }

        void OnEnable() => suscripcion = SP.Core.EventBus.Instance.Subscribe<MusicaPedidaEvent>(Pedir);
        void OnDisable() { suscripcion?.Dispose(); VolumenDeMision = 0f; }

        void Pedir(MusicaPedidaEvent e)
        {
            if (espera != null) { var vieja = espera; espera = null; Soltar(vieja); }
            if (e.Ranura == null)
            {
                Salir(actual, true, false);
                actual = null;
                return;
            }
            espera = new Voz { Ranura = e.Ranura.Value, Tema = MusicaDeUsuario.Tema(e.Ranura.Value, e.Tema) };
            Cargar(espera.Tema.Intro); Cargar(espera.Tema.Loop); Cargar(espera.Tema.Final);
            if (actual == null) return;
            if (e.Salida == Salida.EsperarFinal && actual.Tema.Final != null)
            {
                espera.NoAntesDe = Time.unscaledTime + Mathf.Max(0f, SfxDuracion.De(actual.Tema.Final, 0f) - MusicaDeUsuario.SegundosDeFundido);
                Salir(actual, true, false);
                actual = null;
            }
            else espera.ConFinal = e.Salida != Salida.Cruce;   // como se va la anterior, cuando la nueva este cargada
        }

        static void Cargar(AudioClip c) { if (c != null && c.loadState == AudioDataLoadState.Unloaded) c.LoadAudioData(); }
        static bool Lista(AudioClip c) => c == null || SfxDuracion.Cargado(c) || c.loadState == AudioDataLoadState.Failed;
        static double Segundos(AudioClip c) => c == null || c.frequency <= 0 ? 0.0 : (double)c.samples / c.frequency;

        AudioSource Fuente(AudioClip clip)
        {
            if (clip == null) return null;
            AudioSource a;
            if (libres.Count > 0) a = libres.Pop();
            else
            {
                var g = new GameObject("Tema");
                g.transform.SetParent(transform, false);
                a = g.AddComponent<AudioSource>();
                a.playOnAwake = false; a.loop = false; a.spatialBlend = 0f; a.ignoreListenerPause = true;
            }
            a.clip = clip; a.volume = 0f;
            return a;
        }

        void Empezar(Voz v)
        {
            double t = AudioSettings.dspTime + Margen;
            v.Intro = Fuente(v.Tema.Intro);
            v.LoopA = Fuente(v.Tema.Loop);
            v.LoopB = Fuente(v.Tema.Loop);
            if (v.Intro != null) v.Intro.PlayScheduled(t);
            v.Proxima = t + Segundos(v.Tema.Intro);
            sonando.Add(v);
        }

        void Salir(Voz v, bool conFinal, bool tapar)
        {
            if (v == null || v.Saliendo) return;
            v.Saliendo = true;
            v.TaparFinal = tapar;
            if (!conFinal) return;
            v.Final = Fuente(v.Tema.Final);
            if (v.Final != null) v.Final.Play();
        }

        void Devolver(AudioSource a)
        {
            if (a == null) return;
            a.Stop(); a.clip = null;
            libres.Push(a);
        }

        // Quita la voz y libera la memoria de sus clips si no los usa otra.
        void Soltar(Voz v)
        {
            sonando.Remove(v);
            Devolver(v.Intro); Devolver(v.LoopA); Devolver(v.LoopB); Devolver(v.Final);
            foreach (var c in new[] { v.Tema.Intro, v.Tema.Loop, v.Tema.Final })
                if (c != null && !EnUso(c)) c.UnloadAudioData();
        }

        bool EnUso(AudioClip c)
        {
            foreach (var v in sonando) if (v.Tema.Loop == c || v.Tema.Intro == c || v.Tema.Final == c) return true;
            return espera != null && (espera.Tema.Loop == c || espera.Tema.Intro == c || espera.Tema.Final == c);
        }

        void Update()
        {
            if (espera != null && Time.unscaledTime >= espera.NoAntesDe && Lista(espera.Tema.Intro) && Lista(espera.Tema.Loop) && Lista(espera.Tema.Final))
            {
                Salir(actual, espera.ConFinal, true);
                foreach (var v in sonando) if (v.Saliendo) v.TaparFinal = true;   // un final que seguia sonando se desvanece
                actual = espera; espera = null;
                Empezar(actual);
            }

            float dt = Time.unscaledDeltaTime;
            float maestro = MusicaDeUsuario.Volumen * AudioDirector.GainFor(SfxChannel.Music) * MusicDirector.FactorOtros;
            float mision = 0f;
            for (int i = sonando.Count - 1; i >= 0; i--)
            {
                var v = sonando[i];
                if (!v.Saliendo && AudioSettings.dspTime > v.Proxima - Anticipo)
                {
                    var a = v.Vueltas++ % 2 == 0 ? v.LoopA : v.LoopB;
                    v.Proxima = System.Math.Max(v.Proxima, AudioSettings.dspTime + Margen);   // pestaña dormida: se retoma ya
                    a.PlayScheduled(v.Proxima);
                    v.Proxima += Segundos(v.Tema.Loop);
                }
                v.Cuerpo = MusicaDeUsuario.Fundido(v.Cuerpo, v.Saliendo ? 0f : 1f, dt);
                if (v.Saliendo && v.TaparFinal) v.Cola = Mathf.MoveTowards(v.Cola, 0f, dt / SegundosDeFinalTapado);

                bool deMision = v.Ranura == Pista.Calma || v.Ranura == Pista.Accion;
                float m = maestro * (deMision ? MusicDirector.Atenuacion : 1f);
                float cuerpo = v.Cuerpo * m, cola = v.Cola * m;
                if (v.Intro != null) v.Intro.volume = cuerpo;
                if (v.LoopA != null) { v.LoopA.volume = cuerpo; v.LoopB.volume = cuerpo; }
                if (v.Final != null) v.Final.volume = cola;
                if (deMision) mision = Mathf.Max(mision, cuerpo, v.Final != null && v.Final.isPlaying ? cola : 0f);

                if (v.Saliendo && v.Cuerpo <= 0f && (v.Final == null || v.Cola <= 0f || !v.Final.isPlaying)) Soltar(v);
            }
            VolumenDeMision = mision;
        }
    }
}
