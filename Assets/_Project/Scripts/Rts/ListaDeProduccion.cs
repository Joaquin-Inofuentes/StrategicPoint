using System.Collections.Generic;
using UnityEngine;
using SP.Combat;

namespace SP.Rts
{
    public struct ItemDeProduccion
    {
        public string Icono;
        public float Avance;   // 0..1
        public int Segundos;   // lo que le falta a este
    }

    public sealed class GrupoDeProduccion
    {
        public RtsEdificio Edificio;
        public bool Agrandado;   // el del edificio elegido
        public readonly List<ItemDeProduccion> Items = new List<ItemDeProduccion>(RtsCatalogo.ColaMaxima);
    }

    // Lo que se esta creando, agrupado por edificio. Sin vista: reusa sus grupos para no pedir memoria cada cuadro.
    public sealed class ListaDeProduccion
    {
        readonly List<GrupoDeProduccion> grupos = new List<GrupoDeProduccion>();
        readonly List<GrupoDeProduccion> libres = new List<GrupoDeProduccion>();

        public IReadOnlyList<GrupoDeProduccion> Armar(List<RtsEdificio> edificios, TeamId bando, RtsEdificio elegido)
        {
            libres.AddRange(grupos);
            grupos.Clear();
            for (int i = 0; i < edificios.Count; i++)
            {
                var e = edificios[i];
                if (e.Bando != bando || e.Cola.Count == 0) continue;
                var g = Grupo();
                g.Edificio = e; g.Agrandado = e == elegido;
                g.Items.Clear();
                foreach (var q in e.Cola)
                    g.Items.Add(new ItemDeProduccion
                    {
                        Icono = q.EsMejora ? DibujoDeIconosRts.De(q.Mejora) : DibujoDeIconosRts.De(q.Unidad),
                        Avance = q.Total > 0f ? Mathf.Clamp01(1f - q.Resta / q.Total) : 0f,
                        Segundos = Mathf.CeilToInt(Mathf.Max(0f, q.Resta)),
                    });
                grupos.Add(g);
            }
            return grupos;
        }

        GrupoDeProduccion Grupo()
        {
            if (libres.Count == 0) return new GrupoDeProduccion();
            var g = libres[libres.Count - 1];
            libres.RemoveAt(libres.Count - 1);
            return g;
        }
    }
}
