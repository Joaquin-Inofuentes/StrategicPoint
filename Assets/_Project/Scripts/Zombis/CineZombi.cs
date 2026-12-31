using System;
using UnityEngine;
using SP.Combat;
using SP.Core;
using SP.Presentation;

namespace SP.Zombis
{
    // Pasa las tomas de una cinematica de Sal Negra: camara, subtitulos, voz y fundidos. La usan el juego viejo (en red) y el de la escuadra.
    public sealed class CineZombi
    {
        readonly NivelZombi nivel;
        readonly Camera camara;
        readonly HudZombi hud;
        readonly AudioSource voz;
        Toma[] tomas;
        int toma;
        float enToma, saltando;

        public bool Activa => tomas != null;
        public bool EsFinal { get; private set; }
        public Action<int, float> Gesto;       // quien habla (0-3) y cuanto mueve el brazo
        public event Action Termino;

        public CineZombi(NivelZombi nivel, Camera camara, HudZombi hud, AudioSource voz)
        {
            this.nivel = nivel; this.camara = camara; this.hud = hud; this.voz = voz;
        }

        public void Empezar(Toma[] guion, bool final)
        {
            tomas = guion; toma = -1; EsFinal = final; saltando = 0f;
            hud.Cine(true);
            Siguiente();
        }

        public void Siguiente()
        {
            toma++; enToma = 0f;
            if (toma >= tomas.Length) { Cerrar(); return; }
            voz.Stop();
            var clip = RecursosCache.Cargar<AudioClip>("Audio/Zombis/" + tomas[toma].Voz);
            if (clip != null) { voz.PlayOneShot(clip, AudioDirector.GainFor(SfxChannel.Voice)); SP.Sonido.VocesGrabadas.DialogoAfuera(clip.length); }
            Dibujar(0f);
        }

        // Deja la cinematica en la toma 'indice', a la fraccion 'k' (para las capturas).
        public void IrA(int indice, float k)
        {
            toma = indice - 1; Siguiente();
            enToma = tomas[toma].Segundos * k;
            Dibujar(k);
        }

        public void Paso(float dt, bool salta)
        {
            if (!Activa) return;
            enToma += dt;
            Dibujar(Mathf.Clamp01(enToma / tomas[toma].Segundos));
            saltando = salta ? saltando + dt : 0f;
            if (saltando >= 1f) Cerrar();
            else if (enToma >= tomas[toma].Segundos) Siguiente();
        }

        void Dibujar(float k)
        {
            var t = tomas[toma];
            float s = Mathf.SmoothStep(0f, 1f, k);
            nivel.AnimarCinematica(EsFinal, toma, k);
            for (int i = 0; i < 4; i++) Gesto?.Invoke(i, t.Quien.StartsWith(NombreConTilde(i), StringComparison.Ordinal) ? 1f : 0f);
            Vector3 pos = Vector3.Lerp(t.Desde, t.Hasta, s);
            camara.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(Vector3.Lerp(t.MiraA, t.MiraB, s) - pos));
            bool primera = !EsFinal && toma == 0;
            hud.Subtitulo(t.Quien, t.Texto, primera ? HistoriaSalNegra.Titulo + "\n" + nivel.TituloDelCapitulo : "", "Mantené [ESPACIO] para saltar");
            hud.Negro(Mathf.Clamp01(1f - Mathf.Min(enToma, t.Segundos - enToma) / 0.4f));
            if (enToma <= 0f) hud.Negro(0f);
        }

        public static string NombreConTilde(int i) => i == 0 ? "Inés" : i == 3 ? "Elías" : NivelZombi.Nombres[i];

        public void Cerrar()
        {
            tomas = null;
            nivel.FinDeCinematica(EsFinal);
            for (int i = 0; i < 4; i++) Gesto?.Invoke(i, 0f);
            voz.Stop();
            SP.Sonido.VocesGrabadas.Callar();
            hud.Cine(false);
            hud.Subtitulo("", "", "", "");
            Termino?.Invoke();
        }
    }
}
