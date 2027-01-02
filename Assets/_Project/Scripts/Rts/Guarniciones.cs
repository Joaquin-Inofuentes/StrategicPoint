using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace SP.Rts
{
    // Gente metida en un vehiculo o un edificio propio: camina hasta ahi, sale de la partida (apagada) y vuelve a aparecer al lado
    // al salir o al caer lo que la lleva. En red no hay (el invitado no podria seguirla).
    public sealed class Guarniciones
    {
        const float Alcance = 2.2f;
        sealed class Lugar { public readonly List<RtsUnidad> Dentro = new List<RtsUnidad>(); public Vector3 Donde; public float Radio; }

        readonly RtsDirector d;
        readonly Dictionary<RtsEntidad, Lugar> lugares = new Dictionary<RtsEntidad, Lugar>();
        readonly Dictionary<RtsUnidad, RtsEntidad> yendo = new Dictionary<RtsUnidad, RtsEntidad>();
        readonly Dictionary<RtsUnidad, Vector3> meta = new Dictionary<RtsUnidad, Vector3>();
        readonly List<RtsUnidad> turno = new List<RtsUnidad>();
        readonly List<RtsEntidad> caidos = new List<RtsEntidad>();
        readonly System.Func<bool> enRed;
        float reloj;

        public Guarniciones(RtsDirector director, System.Func<bool> hayRed) { d = director; enRed = hayRed; }

        public int Cantidad(RtsEntidad e) => e != null && lugares.TryGetValue(e, out var l) ? l.Dentro.Count : 0;
        public IReadOnlyList<RtsUnidad> Dentro(RtsEntidad e) => e != null && lugares.TryGetValue(e, out var l) ? l.Dentro : null;
        public void Olvidar(RtsUnidad u) { yendo.Remove(u); meta.Remove(u); }

        public bool Admite(RtsEntidad e, IReadOnlyList<RtsUnidad> grupo)
        {
            if (e == null || !e.Viva || e.Bando != d.Vista || enRed() || Cantidad(e) >= CatalogoDeGuarnicion.CupoDe(e)) return false;
            for (int i = 0; i < grupo.Count; i++) if (grupo[i] != e && CatalogoDeGuarnicion.Entra(grupo[i].Tipo)) return true;
            return false;
        }

        // Manda a entrar a los que pueden; devuelve los que no (obreros, vehiculos).
        public List<RtsUnidad> Mandar(IReadOnlyList<RtsUnidad> grupo, RtsEntidad e)
        {
            var resto = new List<RtsUnidad>();
            for (int i = 0; i < grupo.Count; i++)
            {
                var u = grupo[i];
                if (u == e || !CatalogoDeGuarnicion.Entra(u.Tipo)) { resto.Add(u); continue; }
                yendo[u] = e;
                Acercar(u, e);
            }
            return resto;
        }

        void Acercar(RtsUnidad u, RtsEntidad e)
        {
            var lado = u.Posicion - e.Posicion; lado.y = 0f;
            var p = e.Posicion + lado.normalized * (e.Radio + 0.8f); p.y = 0f;
            d.Ordenar(u, Orden.Mover, p);
            meta[u] = u.Destino;
        }

        public void Tick(float dt)
        {
            Caidos();
            if (yendo.Count == 0) return;
            reloj += dt;
            bool reintentar = reloj >= 1f;
            if (reintentar) reloj = 0f;
            turno.Clear(); turno.AddRange(yendo.Keys);
            foreach (var u in turno)
            {
                var e = yendo[u];
                bool otraOrden = u.Orden != Orden.Quieto && (u.Orden != Orden.Mover || (u.Destino - meta[u]).sqrMagnitude > 0.5f);
                if (!u.Viva || !e.Viva || otraOrden || Cantidad(e) >= CatalogoDeGuarnicion.CupoDe(e)) { Olvidar(u); continue; }
                var a = u.Posicion - e.Posicion; a.y = 0f;
                if (a.magnitude <= e.Radio + Alcance) Meter(u, e);
                else if (reintentar) Acercar(u, e);   // el vehiculo se mueve
            }
        }

        void Caidos()
        {
            caidos.Clear();
            foreach (var par in lugares)
                if (!par.Key.Viva) caidos.Add(par.Key);
                else { par.Value.Donde = par.Key.Posicion; par.Value.Radio = par.Key.Radio; }
            foreach (var e in caidos) Sacar(e);
        }

        // Entra ya (tambien lo usan las comprobaciones).
        public bool Meter(RtsUnidad u, RtsEntidad e)
        {
            Olvidar(u);
            if (!u.Viva || e == null || !e.Viva || Cantidad(e) >= CatalogoDeGuarnicion.CupoDe(e)) return false;
            if (!lugares.TryGetValue(e, out var l)) lugares[e] = l = new Lugar();
            l.Donde = e.Posicion; l.Radio = e.Radio;
            d.Detener(u);
            l.Dentro.Add(u);
            u.Adentro = true;
            d.Unidades.Remove(u);
            if (u.Anillo != null) u.Anillo.SetActive(false);
            u.Raiz.gameObject.SetActive(false);
            return true;
        }

        public void Sacar(RtsEntidad e)
        {
            if (e == null || !lugares.TryGetValue(e, out var l)) return;
            lugares.Remove(e);
            var hacia = -l.Donde; hacia.y = 0f;
            for (int i = 0; i < l.Dentro.Count; i++)
            {
                var u = l.Dentro[i];
                if (u.Raiz == null) continue;
                var p = l.Donde + Quaternion.Euler(0f, -50f + 25f * i, 0f) * hacia.normalized * (l.Radio + 1.5f);
                if (NavMesh.SamplePosition(new Vector3(p.x, 0f, p.z), out var hit, 5f, NavMesh.AllAreas)) p = hit.position;
                float alto = u.Raiz.position.y;   // el pivote del soldado va a la altura de la cadera
                u.Raiz.position = new Vector3(p.x, alto, p.z);
                u.Raiz.gameObject.SetActive(true);
                u.Adentro = false;
                d.Unidades.Add(u);
                d.Detener(u);
            }
        }
    }
}
