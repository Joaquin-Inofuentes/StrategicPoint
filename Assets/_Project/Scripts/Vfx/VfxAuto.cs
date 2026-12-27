using System;
using System.Collections.Generic;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Efectos;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SP.Vfx
{
    // Engancha lo que el juego ya avisa (balas, granadas, vehiculos) para que se note contra que se pega. Sin tocar esos
    // sistemas. Se apaga con -vfxoff, igual que SP.Efectos.
    public static class VfxAuto
    {
        const float ImpactosPorSegundo = 20f;
        static readonly List<IDisposable> subs = new List<IDisposable>();
        static float cupo = 6f, ultimo;
        static bool enganchado, escenaDeJuego;
        static Scene escenaVista;

        public static bool Enganchado => enganchado;
        public static bool EnPrueba;   // las pruebas fuerzan el enganche fuera de Play
        public static int Impactos { get; private set; }
        public static int Caidas { get; private set; }
        public static int Curaciones { get; private set; }

        public static void Enganchar()
        {
            if (enganchado) return;
            enganchado = true;
            Projectile.ImpactoEnEscenario += AlImpactar;
            subs.Add(EventBus.Instance.Subscribe<GrenadeExplodedEvent>(e => { if (EnJuego()) Vfx.Explosion(e.Position, 0.8f); }));
            subs.Add(EventBus.Instance.Subscribe<VehicleDestroyedEvent>(e => { if (EnJuego() && e.Vehicle != null) Vfx.Explosion(ExplosionVfx.Vehiculo, e.Vehicle.transform.position, 1.3f); }));
            subs.Add(EventBus.Instance.Subscribe<HeadshotEvent>(e => { if (EnJuego()) Vfx.Impacto(SuperficieVfx.Carne, e.Point, Vector3.up, 1.4f); }));
            subs.Add(EventBus.Instance.Subscribe<EntityDiedEvent>(AlMorir));
            subs.Add(EventBus.Instance.Subscribe<HealedEvent>(AlCurar));
        }

        static void AlMorir(EntityDiedEvent e)
        {
            var s = EnJuego() ? ActorRegistry.FindById(e.ActorId) : null;
            if (s == null) return;
            Caidas++;
            // El pivote del soldado esta al medio del cuerpo: el polvo va en el piso.
            var p = s.transform.position;
            if (Physics.Raycast(p + Vector3.up * 0.2f, Vector3.down, out var piso, 3f, ~0, QueryTriggerInteraction.Ignore) && piso.collider.GetComponentInParent<Soldier>() == null) p.y = piso.point.y;
            else p.y -= 0.8f;
            Vfx.Caida(p, 1.3f);
        }

        // Las curaciones chicas y seguidas no suman: Estado() solo renueva el que ya esta puesto.
        static void AlCurar(HealedEvent e)
        {
            var s = EnJuego() && e.Amount >= 3 ? ActorRegistry.FindById(e.TargetId) : null;
            if (s == null) return;
            Curaciones++;
            Vfx.Estado(s.transform, EstadoVfx.Curando, 0.9f);
        }

        public static void Soltar()
        {
            if (!enganchado) return;
            enganchado = false;
            Projectile.ImpactoEnEscenario -= AlImpactar;
            foreach (var s in subs) s.Dispose();
            subs.Clear();
        }

        static bool EnJuego()
        {
            if (EnPrueba) return true;
            if (!Application.isPlaying) return false;
            var activa = SceneManager.GetActiveScene();
            if (activa != escenaVista)   // .name crea un string: se pide solo al cambiar de escena
            {
                escenaVista = activa;
                var n = activa.name;
                escenaDeJuego = n.StartsWith("SC_", StringComparison.Ordinal) && n != "SC_MainMenu" && n != "SC_Loading";
            }
            return escenaDeJuego;
        }

        static void AlImpactar(Vector3 punto, Vector3 normal, Vector3 direccion, Collider col, TeamId bando)
        {
            if (!EnJuego()) return;
            float ahora = Time.time;
            cupo = Mathf.Min(6f, cupo + Mathf.Max(0f, ahora - ultimo) * ImpactosPorSegundo);
            ultimo = ahora;
            if (cupo < 1f) return;
            cupo -= 1f;
            Impactos++;
            Vfx.ImpactoEn(col, punto, normal, 0.8f);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { Soltar(); cupo = 6f; ultimo = 0f; escenaVista = default; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Arrancar()
        {
            if (Vfx.ApagadoPor(Environment.GetCommandLineArgs())) return;
            Enganchar();
            VfxVigia.Crear();
        }
    }
}
