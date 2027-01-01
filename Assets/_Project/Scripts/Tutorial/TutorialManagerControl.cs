using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using SP.Actors;
using SP.Ai;
using SP.CameraSystem;
using SP.Combat;
using SP.Core;
using SP.Operacion;
using SP.Player;
using SP.Presentation;
using SP.Vehicles;
using static SP.Tutorial.TutorialManager;

namespace SP.Tutorial
{
    // Control del paso actual: arranque, evaluacion cuadro a cuadro, ayudas y cierre.
    sealed class TutorialManagerControl : TutorialManagerContexto
    {
        readonly TutorialManagerConsultas consultas;
        readonly TutorialManagerOlas olas;
        readonly TutorialManagerPresentacion presentacion;
        internal TutorialManagerControl(TutorialManager m, TutorialManagerConsultas consultas, TutorialManagerOlas olas, TutorialManagerPresentacion presentacion) : base(m) { this.consultas = consultas; this.olas = olas; this.presentacion = presentacion; }

        // Reenvios a otras partes (los genera mover.py).
        float Yaw() => consultas.Yaw();
        void AcosarAlTanque() => olas.AcosarAlTanque();
        void Protecciones() => olas.Protecciones();
        void AplicarPistaDeRadial(Paso p) => presentacion.AplicarPistaDeRadial(p);
        bool[] HechasDe(Paso p) => presentacion.HechasDe(p);
        string[] TextosDe(Paso p) => presentacion.TextosDe(p);
        float ProgresoTotal() => presentacion.ProgresoTotal();
        Transform ObjetivoDeAyuda(Paso p) => presentacion.ObjetivoDeAyuda(p);

        internal void Empezar(int i)
        {
            var p = pasos[i];
            tPaso = Time.time;
            sinProgreso = 0f;
            pistaMostrada = "";
            pausaActiva = false;
            if (i > PasoGuardado && i < pasos.Count - 1) { PlayerPrefs.SetInt(ClaveProgreso, i); PlayerPrefs.Save(); }
            foreach (var s in p.Subs) s.Hecha = false;
            p.AlEntrar?.Invoke();

            var textos = new string[p.OcultarSubs ? 0 : p.Subs.Length];
            for (int k = 0; k < textos.Length; k++) textos[k] = p.Subs[k].TextoActual;
            ui.MostrarPaso(i, pasos.Count, p.Titulo, textos, p.Teclas, p.Acento);

            TutorialLog.Paso(i, pasos.Count, p.Titulo, $"INICIO · {p.Subs.Length} sub-pasos · teclas: {(string.IsNullOrEmpty(p.Teclas) ? "-" : p.Teclas)}");
            for (int k = 0; k < p.Subs.Length; k++)
                TutorialLog.Escribir($"[PASO {i + 1:00}/{pasos.Count:00} {p.Titulo}]", $"   sub-paso {k + 1}/{p.Subs.Length} PENDIENTE: {p.Subs[k].TextoActual}");

            Feedback.Accion(SfxKind.TutStep, null, null, null, aviso: false, pulso: false, volumen: 0.35f);
        }

        internal void Actualizar()
        {
            if (driver == null || ui == null || Indice < 0 || Terminado) return;
            var p = pasos[Indice];
            TickAyudas();

            if (Time.time >= proximaCura) { proximaCura = Time.time + 1f; if (p.Id != "curar" && p.Id != "curarme") Protecciones(); }
            if (Time.time >= proximoAcoso) { proximoAcoso = Time.time + 2.2f; AcosarAlTanque(); }

            if (pausaActiva)
            {
                if (Time.time >= pausaHasta) AvanzarDePaso();
                ui.Refrescar(p.MensajeVivo != null && p.Id != "wasd" ? p.MensajeVivo() : "Muy bien. Sigamos...", HechasDe(p), TextosDe(p), "", ProgresoTotal());
                return;
            }

            p.Evaluar?.Invoke();
            AplicarPistaDeRadial(p);

            // Sub-pasos: se notifica cada uno cuando pasa de false a true.
            int hechas = 0;
            for (int k = 0; k < p.Subs.Length; k++)
            {
                var s = p.Subs[k];
                bool v = s.Leer();
                if (v && !s.Hecha)
                {
                    s.Hecha = true;
                    sinProgreso = 0f;
                    pistaMostrada = "";
                    TutorialLog.Sub(Indice, pasos.Count, p.Titulo, k + 1, p.Subs.Length, s.TextoActual);
                    var pos = driver.Brain.Current != null ? driver.Brain.Current.transform.position : Vector3.zero;
                    Feedback.Accion(SfxKind.TutSub, "OK", pos, Feedback.Ok, aviso: false, pulso: false, volumen: 0.45f);
                }
                if (s.Hecha) hechas++;
            }

            sinProgreso += Time.deltaTime;
            string pista = "";
            Sub pendiente = null;
            foreach (var s in p.Subs) if (!s.Hecha) { pendiente = s; break; }
            if (pendiente != null && sinProgreso > SegundosDeAyudaActual && !string.IsNullOrEmpty(pendiente.Pista))
            {
                pista = pendiente.Pista;
                if (pistaMostrada != pista)
                {
                    pistaMostrada = pista;
                    TutorialLog.Escribir($"[PASO {Indice + 1:00}/{pasos.Count:00} {p.Titulo}]", "   " + pista);
                    Feedback.Accion(SfxKind.Select, null, null, null, aviso: false, pulso: false, volumen: 0.3f);
                }
            }

            if (pendiente != null && sinProgreso > SegundosDeAyudaActual)
            {
                var ob = ObjetivoDeAyuda(p);
                string flecha = ob != null && ob.gameObject.activeInHierarchy && driver.Rig.Cam != null
                    ? DireccionHacia(driver.Rig.Cam.transform.position, Yaw(), ob.position) : "";
                pista = (pista.Length > 0 && flecha.Length > 0) ? pista + "  ·  " + flecha : (pista.Length > 0 ? pista : flecha);
            }

            string mensaje = p.MensajeVivo != null ? p.MensajeVivo()
                : pendiente != null ? pendiente.Mensaje : "Paso completo";
            ui.Refrescar(mensaje, HechasDe(p), TextosDe(p), pista, ProgresoTotal());

            if (p.Subs.Length > 0 && hechas == p.Subs.Length) CompletarPaso();
        }

        void CompletarPaso()
        {
            var p = pasos[Indice];
            float dur = Time.time - tPaso;
            duraciones.Add(dur);
            TutorialLog.Paso(Indice, pasos.Count, p.Titulo, $"COMPLETADO en {dur:0.0} s");
            p.AlSalir?.Invoke();
            ui.DestelloDePaso($"PASO {Indice + 1} COMPLETADO", new Color(0.40f, 0.95f, 0.55f));
            Feedback.Accion(SfxKind.TutStep, null, null, null, aviso: false, pulso: false, volumen: 0.7f);
            pausaActiva = true;
            pausaHasta = Time.time + (saltandoHasta > Indice ? 0.05f : pausaEntrePasos);
        }

        void AvanzarDePaso()
        {
            if (Indice + 1 < pasos.Count) EmpezarPaso(Indice + 1);
        }

        void TickAyudas() => m.TickAyudas();
        void SaltarPaso() => m.SaltarPaso();
        void EmpezarPaso(int i) => m.EmpezarPaso(i);
    }
}
