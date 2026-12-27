using System;
using System.Collections.Generic;
using SP.Actors;

namespace SP.Niveles
{
    public sealed class Oleada
    {
        public float Retraso;      // segundos desde que termino de salir la anterior (o desde el inicio)
        public int Cantidad;
        public float Intervalo;    // segundos entre un soldado y el siguiente
        public string Zona;        // libre: la interpreta quien crea (p. ej. M_Aparicion_<zona>_<n>)

        public Oleada(float retraso, int cantidad, float intervalo = 1.5f, string zona = null)
        {
            Retraso = retraso; Cantidad = cantidad; Intervalo = intervalo; Zona = zona;
        }
    }

    // Lanzador de oleadas, sin reloj propio (Tick(dt)). crear(oleada, numero) devuelve el soldado creado; numero es correlativo desde 0.
    public sealed class Oleadas
    {
        readonly IReadOnlyList<Oleada> lista;
        readonly Func<Oleada, int, Soldier> crear;
        readonly int topeVivos;
        readonly List<Soldier> creados = new List<Soldier>();
        float espera;
        int enLaOleada;

        public int OleadaActual { get; private set; }
        public int Creados { get; private set; }
        public bool TodasLanzadas => OleadaActual >= lista.Count;
        public float ProximaEn => TodasLanzadas ? -1f : Math.Max(0f, espera);
        public bool Limpias => TodasLanzadas && Vivos == 0;

        public int Vivos
        {
            get
            {
                int n = 0;
                for (int i = 0; i < creados.Count; i++)
                    if (creados[i] != null && creados[i].Health != null && creados[i].Health.IsAlive) n++;
                return n;
            }
        }

        public Oleadas(IReadOnlyList<Oleada> oleadas, Func<Oleada, int, Soldier> crear, int topeVivos = int.MaxValue)
        {
            lista = oleadas ?? Array.Empty<Oleada>();
            this.crear = crear;
            this.topeVivos = topeVivos;
            if (lista.Count > 0) espera = lista[0].Retraso;
        }

        // Si mayor que 0: cuando no queda nadie vivo entre oleadas, la siguiente no tarda mas que esto (A01 punto 8: la escuadra
        // limpiaba el frente y esperaba de brazos cruzados hasta que se cumplia el retraso).
        public float EsperaSinEnemigos;

        public void Tick(float dt)
        {
            if (TodasLanzadas) return;
            if (EsperaSinEnemigos > 0f && enLaOleada == 0 && Creados > 0 && espera > EsperaSinEnemigos && Vivos == 0) espera = EsperaSinEnemigos;
            espera -= dt;
            if (espera > 0f) return;
            var o = lista[OleadaActual];
            if (enLaOleada < o.Cantidad)
            {
                if (Vivos >= topeVivos) return;
                var s = crear?.Invoke(o, Creados);
                if (s != null) creados.Add(s);
                Creados++;
                enLaOleada++;
                espera = o.Intervalo;
            }
            if (enLaOleada < o.Cantidad) return;
            enLaOleada = 0;
            OleadaActual++;
            if (!TodasLanzadas) espera = lista[OleadaActual].Retraso;
        }

        public void Cancelar() => OleadaActual = lista.Count;
    }
}
