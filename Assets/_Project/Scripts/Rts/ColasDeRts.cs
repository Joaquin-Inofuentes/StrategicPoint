using System.Collections.Generic;
using UnityEngine;
using SP.Player;

namespace SP.Rts
{
    // Lleva las secuencias: cuando una unidad termina su orden le da la siguiente. Usa las ordenes publicas del director.
    public sealed class ColasDeRts
    {
        const float SegundosTrabada = 6f;
        struct Estado { public Vector3 Donde; public float Quieta; }

        readonly RtsDirector d;
        readonly Dictionary<RtsUnidad, ColaDeOrdenes> colas = new Dictionary<RtsUnidad, ColaDeOrdenes>();
        readonly Dictionary<RtsUnidad, Estado> marchas = new Dictionary<RtsUnidad, Estado>();
        readonly List<RtsUnidad> turno = new List<RtsUnidad>();

        public ColasDeRts(RtsDirector director) { d = director; }

        public ColaDeOrdenes De(RtsUnidad u) => colas.TryGetValue(u, out var c) ? c : null;
        public void Olvidar(RtsUnidad u) { colas.Remove(u); marchas.Remove(u); }
        public void Olvidar(IReadOnlyList<RtsUnidad> grupo) { for (int i = 0; i < grupo.Count; i++) Olvidar(grupo[i]); }

        // Mover o mover atacando, en formacion como OrdenarGrupo.
        public void Encolar(IReadOnlyList<RtsUnidad> grupo, Orden orden, Vector3 p)
        {
            var puntos = Formacion(grupo, p);
            for (int i = 0; i < grupo.Count; i++) Sumar(grupo[i], PasoDeOrden.Ir(orden, puntos[i]));
        }

        public void EncolarAtaque(IReadOnlyList<RtsUnidad> grupo, RtsEntidad objetivo)
        {
            for (int i = 0; i < grupo.Count; i++) Sumar(grupo[i], PasoDeOrden.Atacar(objetivo));
        }

        // Patrulla de varios puntos: sale de donde esta (o sigue su patrulla de dos puntos) y vuelve a empezar.
        public void Ruta(IReadOnlyList<RtsUnidad> grupo, Vector3 p)
        {
            var puntos = Formacion(grupo, p);
            for (int i = 0; i < grupo.Count; i++)
            {
                var u = grupo[i];
                var c = De(u);
                if (c != null && c.Ciclica) { c.Sumar(PasoDeOrden.Ir(Orden.AtacarMover, puntos[i])); continue; }
                bool patrulla = u.Orden == Orden.Patrullar;
                c = new ColaDeOrdenes(true);
                c.Sumar(PasoDeOrden.Ir(Orden.AtacarMover, patrulla ? u.Origen : Plano(u.Posicion)));
                if (patrulla) c.Sumar(PasoDeOrden.Ir(Orden.AtacarMover, u.Destino));
                c.Sumar(PasoDeOrden.Ir(Orden.AtacarMover, puntos[i]));
                c.EmpezarEn(1);
                colas[u] = c;
                Dar(u, c.Actual);
            }
        }

        static Vector3 Plano(Vector3 p) { p.y = 0f; return p; }

        static List<Vector3> Formacion(IReadOnlyList<RtsUnidad> grupo, Vector3 p)
        {
            bool vehiculos = false;
            for (int i = 0; i < grupo.Count; i++) vehiculos |= grupo[i].Vehiculo != null;
            var puntos = OrderService.FormationPoints(p, Vector3.forward, grupo.Count, FormationKind.Cuadricula, vehiculos ? 4f : 1.8f);
            var l = new List<Vector3>(grupo.Count);
            float m = RtsMapa.Medio - 1f;
            for (int i = 0; i < grupo.Count; i++) l.Add(new Vector3(Mathf.Clamp(puntos[i].x, -m, m), 0f, Mathf.Clamp(puntos[i].z, -m, m)));
            return l;
        }

        void Sumar(RtsUnidad u, PasoDeOrden p)
        {
            var c = De(u);
            if (c == null || c.Ciclica)
            {
                bool ocupada = u.Orden == Orden.Mover || u.Orden == Orden.AtacarMover || u.Orden == Orden.Atacar;
                colas[u] = c = new ColaDeOrdenes();
                // Lo que ya esta haciendo se respeta: lo nuevo va despues.
                if (ocupada) c.Sumar(u.Orden == Orden.Atacar && u.Objetivo != null ? PasoDeOrden.Atacar(u.Objetivo) : PasoDeOrden.Ir(u.Orden, u.Destino));
                c.Sumar(p);
                if (!ocupada) Dar(u, p);
                return;
            }
            c.Sumar(p);
        }

        void Dar(RtsUnidad u, PasoDeOrden p)
        {
            marchas.Remove(u);
            if (p.Orden == Orden.Atacar) { if (p.Objetivo != null && p.Objetivo.Viva) d.Atacar(u, p.Objetivo); }
            else d.Ordenar(u, p.Orden, p.Punto);
        }

        static bool LaCumple(RtsUnidad u, PasoDeOrden p)
        {
            if (u.Orden != p.Orden) return false;
            if (p.Orden == Orden.Atacar) return u.Objetivo == p.Objetivo;
            var a = u.Destino - p.Punto; a.y = 0f;
            return a.sqrMagnitude < 0.25f;
        }

        bool Trabada(RtsUnidad u, float dt)
        {
            if (u.Orden != Orden.Mover) return false;
            if (!marchas.TryGetValue(u, out var e) || (u.Posicion - e.Donde).sqrMagnitude > 0.25f) e = new Estado { Donde = u.Posicion };
            else e.Quieta += dt;
            marchas[u] = e;
            return e.Quieta > SegundosTrabada;
        }

        public void Tick(float dt)
        {
            if (colas.Count == 0) return;
            turno.Clear(); turno.AddRange(colas.Keys);
            foreach (var u in turno)
            {
                var c = colas[u];
                if (!u.Viva || c.Vacia) { Olvidar(u); continue; }
                bool suya = LaCumple(u, c.Actual);
                // Otro le dio una orden distinta (detener desde afuera deja Quieto y sigue la secuencia).
                if (!suya && u.Orden != Orden.Quieto) { Olvidar(u); continue; }
                if (suya && !Trabada(u, dt)) continue;
                if (!Seguir(u, c)) Olvidar(u);
            }
        }

        // Salta los ataques a los que ya no estan.
        bool Seguir(RtsUnidad u, ColaDeOrdenes c)
        {
            for (int n = c.Pasos.Count; n > 0; n--)
            {
                if (!c.Avanzar()) return false;
                var p = c.Actual;
                if (p.Orden == Orden.Atacar && (p.Objetivo == null || !p.Objetivo.Viva)) continue;
                Dar(u, p);
                return true;
            }
            return false;
        }
    }
}
