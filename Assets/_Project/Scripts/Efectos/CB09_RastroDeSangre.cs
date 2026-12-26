using System;
using System.Collections.Generic;
using SP.Actors;
using SP.Core;
using UnityEngine;

namespace SP.Efectos
{
    // CB-09: gotas de una unidad con menos del 30 % de vida que se mueve; cuanto peor, mas grandes y seguidas.
    // Influencia: permite seguir a quien huye (RastroDe / RastroCerca).
    public sealed class CB09_RastroDeSangre : EfectoDeCampo
    {
        public const float UmbralDeVida = 0.3f;
        const float Vida = 45f, Desvanecido = 15f;

        static readonly Color Fresca = new Color(0.32f, 0.02f, 0.02f);
        static readonly Color Oscura = new Color(0.17f, 0.015f, 0.01f);

        sealed class Herido
        {
            public Vector3 Posicion;
            public float Acumulado;
        }

        struct Gota
        {
            public Vector3 Punto;
            public int Actor;
            public float Edad;
        }

        readonly Dictionary<int, Herido> heridos = new Dictionary<int, Herido>(32);
        readonly System.Random azar = new System.Random(909);
        readonly SelloDeSuelo[] sellos = new SelloDeSuelo[4];
        readonly Gota[] gotas = new Gota[300];
        int cantidad, proxima;

        public override string Codigo => "CB-09";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(0, 300, 45f);
        public override int Instancias
        {
            get
            {
                int n = 0;
                for (int i = 0; i < sellos.Length; i++) n += sellos[i] != null ? sellos[i].Activos : 0;
                return n;
            }
        }

        public bool HaySangre(Vector3 punto, float radio = 0.45f)
        {
            for (int i = 0; i < cantidad; i++)
            {
                var d = gotas[i].Punto - punto;
                d.y = 0f;
                if (gotas[i].Edad < Vida && d.sqrMagnitude <= radio * radio) return true;
            }
            return false;
        }

        // La gota mas nueva de ese actor: hacia donde se fue.
        public bool RastroDe(int actor, out Vector3 punto)
        {
            punto = Vector3.zero;
            float mejor = Vida;
            for (int i = 0; i < cantidad; i++)
                if (gotas[i].Actor == actor && gotas[i].Edad < mejor) { mejor = gotas[i].Edad; punto = gotas[i].Punto; }
            return mejor < Vida;
        }

        protected override void AlIniciar()
        {
            for (int i = 0; i < sellos.Length; i++)
                sellos[i] = Propio(new SelloDeSuelo(Raiz, Mathf.Max(1, Tope.Instancias / sellos.Length), TexturasDeRastro.Sangre(i), "Gota"));
        }

        protected override void AlApagar()
        {
            heridos.Clear();
            Array.Clear(sellos, 0, sellos.Length);
            cantidad = proxima = 0;
        }

        protected override void AlTick(float dt)
        {
            for (int i = 0; i < sellos.Length; i++) sellos[i].Tick(dt);
            for (int i = 0; i < cantidad; i++) gotas[i].Edad += dt;

            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (s == null || !s.gameObject.activeInHierarchy || s.Health == null || !s.Health.IsAlive) continue;
                float vida = (float)s.Health.Current / Mathf.Max(1, s.Health.MaxHealth);
                if (vida >= UmbralDeVida) { heridos.Remove(s.Id); continue; }
                var p = s.transform.position;
                if (!heridos.TryGetValue(s.Id, out var h))
                {
                    heridos[s.Id] = new Herido { Posicion = p };
                    continue;
                }
                var delta = p - h.Posicion;
                delta.y = 0f;
                h.Posicion = p;
                float paso = delta.magnitude;
                if (paso < 0.001f || paso > 5f || (s.Brain != null && s.Brain.MontadoEnVehiculo)) continue;
                h.Acumulado += paso;
                float gravedad = 1f - vida / UmbralDeVida;
                float cada = Mathf.Lerp(0.8f, 0.4f, gravedad);
                if (h.Acumulado < cada) continue;
                h.Acumulado %= cada;
                if (EnRango(p)) Gotear(s, p, delta / paso, gravedad);
            }
        }

        void Gotear(Soldier s, Vector3 posicion, Vector3 rumbo, float gravedad)
        {
            // 0 gota, 1 racimo, 2 salpicadura, 3 arrastre (solo muy graves).
            int forma = azar.Next(gravedad > 0.6f ? 4 : 3);
            float talla = Mathf.Lerp(0.16f, 0.42f, gravedad) * azar.Entre(0.75f, 1.25f);
            var punto = posicion + azar.Disco(0.18f);
            var color = azar.Matiz(azar.NextDouble() < 0.5 ? Fresca : Oscura, 0.15f, 0.9f);
            float largo = forma >= 2 ? talla * 1.6f : talla;
            float giro = forma >= 2 ? Mathf.Atan2(rumbo.x, rumbo.z) * Mathf.Rad2Deg : azar.Entre(0f, 360f);
            if (!sellos[forma].PonerEnElPiso(punto, talla, largo, giro, color, Vida, Desvanecido))
                sellos[forma].Poner(punto + Vector3.down * 0.8f, Vector3.up, talla, largo, giro, color, Vida, Desvanecido);
            gotas[proxima] = new Gota { Punto = punto, Actor = s.Id };
            proxima = (proxima + 1) % gotas.Length;
            if (cantidad < gotas.Length) cantidad++;
            ContarDisparo();
        }
    }
}
