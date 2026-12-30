using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Enemigos;

namespace SP.Niveles
{
    // Tramo de combate en un punto del mapa (A01, punto 9): oleadas que salen de a una, cada una cuando casi no queda nadie de la
    // anterior. Sin relojes: avanza al ritmo del que pelea. Termina al limpiar el punto.
    public sealed class Asalto
    {
        public const float Lejos = 45f, RadioDeSalida = 18f, DistanciaMinimaAlJugador = 14f;

        public readonly Vector3 Centro;
        readonly Especial[][] oleadas;
        readonly Func<string, Vector3, Soldier> crear;
        readonly Func<Vector3?> jugador;
        readonly string nombre;
        readonly List<Soldier> vivos = new List<Soldier>();

        public int Lanzadas { get; private set; }
        public int Creados { get; private set; }

        public Asalto(string nombre, Vector3 centro, Especial[][] oleadas, Func<string, Vector3, Soldier> crear, Func<Vector3?> jugador)
        {
            this.nombre = nombre; Centro = centro; this.oleadas = oleadas; this.crear = crear; this.jugador = jugador;
        }

        // El primero que sigue en pie cerca del punto. Uno que se perdio lejos no cuenta: el tramo no puede quedar trabado.
        public Soldier EnPie
        {
            get
            {
                for (int i = 0; i < vivos.Count; i++)
                {
                    var s = vivos[i];
                    if (s != null && s.Health != null && s.Health.IsAlive && Plano(s.transform.position, Centro) <= Lejos) return s;
                }
                return null;
            }
        }

        int Quedan
        {
            get
            {
                int n = 0;
                for (int i = 0; i < vivos.Count; i++)
                    if (vivos[i] != null && vivos[i].Health != null && vivos[i].Health.IsAlive && Plano(vivos[i].transform.position, Centro) <= Lejos) n++;
                return n;
            }
        }

        public Vector3 Punto => EnPie != null ? EnPie.transform.position : Centro;
        public bool Completo => Lanzadas >= oleadas.Length && EnPie == null;

        public void Tick()
        {
            if (Lanzadas >= oleadas.Length || Quedan > 1) return;
            var o = oleadas[Lanzadas];
            int cuantos = SP.Adaptativa.Adaptacion.Escalar(o.Length);   // palanca de cantidad de la adaptativa (apagada vale x1)
            for (int i = 0; i < cuantos; i++)
            {
                var s = crear(nombre + "_" + (Creados + 1), Salida(Creados));
                Creados++;
                if (s == null) continue;
                ComposicionDeEnemigos.Aplicar(o[i % o.Length], s);
                vivos.Add(s);
            }
            Lanzadas++;
            GameLog.Line($"[Asalto] {nombre}: oleada {Lanzadas}/{oleadas.Length} ({cuantos})");
        }

        // Alrededor del punto, del lado contrario al jugador.
        Vector3 Salida(int n)
        {
            var j = jugador != null ? jugador() : null;
            float basico = 0f;
            if (j.HasValue) { var d = Centro - j.Value; basico = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; }
            var p = Centro + Quaternion.Euler(0f, basico + ((n % 5) - 2) * 30f, 0f) * Vector3.forward * (RadioDeSalida * 0.7f + (n % 3) * 2f);
            if (j.HasValue && Plano(p, j.Value) < DistanciaMinimaAlJugador) p = Centro + (Centro - j.Value).normalized * RadioDeSalida;
            return ConCamino(p);
        }

        // Sin camino a pie hasta el punto (del otro lado de un muro, sobre un techo) no sale ahi: nadie podria ir a buscarlo.
        Vector3 ConCamino(Vector3 p)
        {
            if (!NavMesh.SamplePosition(Centro, out var c, 6f, NavMesh.AllAreas)) return p;
            var camino = new NavMeshPath();
            for (int i = 0; i < 4; i++)
            {
                var q = Vector3.Lerp(p, Centro, i * 0.3f);
                if (NavMesh.SamplePosition(q, out var h, 3f, NavMesh.AllAreas) && NavMesh.CalculatePath(c.position, h.position, NavMesh.AllAreas, camino)
                    && camino.status == NavMeshPathStatus.PathComplete && Largo(camino) < Lejos) return h.position;
            }
            return c.position;
        }

        static float Largo(NavMeshPath camino)
        {
            var e = camino.corners;
            float l = 0f;
            for (int i = 1; i < e.Length; i++) l += Vector3.Distance(e[i - 1], e[i]);
            return l;
        }

        static float Plano(Vector3 a, Vector3 b) { a.y = 0f; b.y = 0f; return Vector3.Distance(a, b); }
    }
}
