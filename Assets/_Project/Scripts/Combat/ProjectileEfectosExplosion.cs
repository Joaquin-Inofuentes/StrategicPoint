using System.Collections.Generic;
using UnityEngine;
using SP.Core;
using SP.Presentation;
using SP.Mensajeria;
using static SP.Combat.Projectile;

namespace SP.Combat
{
    // Lo visual y sonoro de las explosiones, con presupuesto por cuadro y cola.
    internal static class ProjectileEfectosExplosion
    {
        static readonly int S_FxAudio = SP.Core.PerfSec.Id("Expl.Fx.Audio"), S_FxSprites = SP.Core.PerfSec.Id("Expl.Fx.Sprites"), S_FxBando = SP.Core.PerfSec.Id("Expl.Fx.Bando"), S_FxCamara = SP.Core.PerfSec.Id("Expl.Fx.Camara");

        internal struct EfectoPendiente { public Vector3 Punto; public float Radio; public int Dueno; public TeamId? Bando; public TipoDeExplosion Tipo; }
        internal static readonly Queue<EfectoPendiente> colaDeEfectos = new Queue<EfectoPendiente>();
        internal static int frameDeEfectos = -1, efectosEnElFrame;

        // Una vez por frame (WorldSimulationDriver.Step): muestra las explosiones que no entraron en el presupuesto del frame anterior.
        internal static void BombearEfectosDeExplosion()
        {
            if (colaDeEfectos.Count == 0) return;
            if (Time.frameCount != frameDeEfectos) { frameDeEfectos = Time.frameCount; efectosEnElFrame = 0; }
            while (colaDeEfectos.Count > 0 && efectosEnElFrame < MaxExplosionesVisualesPorFrame)
            {
                var e = colaDeEfectos.Dequeue(); efectosEnElFrame++;
                EfectosDeExplosion(e.Punto, e.Radio, e.Dueno, e.Bando, e.Tipo);
            }
        }

        internal static void EfectosDeExplosion(Vector3 point, float radius, int ownerId, TeamId? spareTeam, TipoDeExplosion tipo)
        {
            long tfx = SP.Core.PerfSec.T();
            EventBus.Instance.Publish(new EnvironmentHitEvent(ownerId, EnvironmentHitKind.Ground, point));
            // Mas fuerte y mas prioritario que el impacto puntual: es una
            // granada, no una bala. Sigue siendo la cola de tierra y no un
            // sonido de explosion propio -- el evento que publica la
            // explosion ES Ground, y inventarle un SfxKind aparte seria
            // diseño nuevo, no el item 192.
            // Ronda 7: la explosion tiene estruendo propio (trueno grave + crack + escombros que caen).
            SP.Mensajeria.Suena.En(SfxKind.Explosion, point, 1f, 1f);
            // Obus de tanque (radio grande): golpe seco y trueno extra, para que se sienta el peso del cañon.
            if (radius >= 4.5f) SP.Mensajeria.Suena.En(SfxKind.ImpactoPesado, point, 1f, 1f);
            SP.Core.PerfSec.F(S_FxAudio, tfx); tfx = SP.Core.PerfSec.T();
            Dibuja.Choque.SpawnExplosion(point, radius, true, EstiloDeFuego.Explosion(tipo, EstiloDeFuego.SuperficieEn(point, null), spareTeam));
            SP.Core.PerfSec.F(S_FxSprites, tfx); tfx = SP.Core.PerfSec.T();
            ImpactFx.MarcarBando(point, radius, spareTeam);   // bug #162: celeste = mia, roja = del enemigo
            SP.Core.PerfSec.F(S_FxBando, tfx); tfx = SP.Core.PerfSec.T();

            // Una explosion cerca se veia pero no se SENTIA: la camara
            // quedaba perfectamente quieta al lado de una granada. La
            // sacudida cae con la distancia y el tope global del rig
            // garantiza que nunca se pase, aunque exploten varias juntas.
            // Instance y no FindAnyObjectByType: Explode corre muy seguido.
            var rig = SP.CameraSystem.CameraRig.Instance;
            if (rig != null)
            {
                float dist = Vector3.Distance(rig.transform.position, point);
                float falloff = 1f - Mathf.Clamp01(dist / Mathf.Max(0.01f, radius * 4f));
                if (falloff > 0f)
                {
                    Vector3 away = rig.transform.position - point;
                    if (away.sqrMagnitude < 0.0001f) away = Vector3.up;
                    rig.KickDirectional(away.normalized, falloff * 0.35f);

                    // 181: fogonazo + sordera momentanea si la explosion
                    // fue MUY cerca. La sacudida sola no transmite que casi
                    // te alcanza; el destello si.
                    float veryClose = 1f - Mathf.Clamp01(dist / Mathf.Max(0.01f, radius * 1.5f));
                    if (veryClose > 0f)
                    {
                        SP.UI.ScreenFlashView.Explosion(veryClose);
                        AudioDucking.Duck(veryClose);
                    }
                }
            }
            SP.Core.PerfSec.F(S_FxCamara, tfx);
        }
    }
}
