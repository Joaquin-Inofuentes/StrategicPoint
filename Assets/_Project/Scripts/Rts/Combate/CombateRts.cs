using System.Collections.Generic;
using UnityEngine;
using SP.Combat;

namespace SP.Rts
{
    // Fase 8: el combate de la infanteria comun del RTS (cobertura, fuego en marcha, granadas y francotirador). Los tipos
    // especializados siguen con su conducta. La simulacion lo apaga con Apagado para medir el comportamiento de antes.
    public sealed class CombateRts
    {
        public static bool Apagado;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => Apagado = false;

        const int BusquedasPorPaso = 14;

        public readonly RtsDirector Director;
        public readonly ModeloDeCobertura Cobertura = new ModeloDeCobertura();
        readonly Dictionary<RtsUnidad, SoldadoEnCombate> soldados = new Dictionary<RtsUnidad, SoldadoEnCombate>(128);
        internal readonly float[] GranadaDelBando = new float[2];
        public int Retiradas { get; internal set; }
        public readonly int[] Motivos = new int[8];
        public int Esquivadas { get; internal set; }   // carreras para salir del radio de una granada
        public float UltimoTiroDeFrancotirador(RtsUnidad u) => soldados.TryGetValue(u, out var s) ? s.UltimoTiroDeFrancotirador : -100f;
        float cajasDe = -99f, busquedasDe = -99f;
        int busquedas;

        public CombateRts(RtsDirector director) => Director = director;

        // Un paso del director para esta unidad. True: la lleva el combate y las ordenes comunes no la tocan.
        public bool Lleva(RtsUnidad u, float dt)
        {
            if (Apagado || u.Tipo == TipoDeUnidad.Obrero || ReferenceEquals(u.Soldado, null)) return false;
            soldados.TryGetValue(u, out var s);
            if (!u.Viva)
            {
                if (s != null) { s.Retirar(); soldados.Remove(u); }
                return false;
            }
            var cerebro = u.Soldado.Brain;
            if (cerebro == null || cerebro.IsPossessedByPlayer || SP.Tropa.Tipos.SoldadoDeTipo.De(u.Soldado) != null)
            {
                s?.Soltar();
                return false;
            }
            if (s == null) soldados[u] = s = new SoldadoEnCombate(this, u);
            Rehacer();
            return s.Decidir(dt);
        }

        public string Describir(RtsUnidad u) => soldados.TryGetValue(u, out var s) ? s.Describir() : u.Orden + " sin combate";

        public float FactorDe(RtsUnidad u) => !Apagado && soldados.TryGetValue(u, out var s) ? s.FactorDeDano : 1f;

        // Escalonado: pocas busquedas de puesto por paso.
        internal bool PuedeBuscar()
        {
            if (Director.Tiempo != busquedasDe) { busquedasDe = Director.Tiempo; busquedas = 0; }
            return busquedas++ < BusquedasPorPaso;
        }

        void Rehacer()
        {
            if (Director.Tiempo - cajasDe < 1f) return;
            cajasDe = Director.Tiempo;
            Llenar(Director, Cobertura);
        }

        // Rocas, edificios, vehiculos y yacimientos: lo que hoy tapa en el mapa.
        public static void Llenar(RtsDirector d, ModeloDeCobertura m)
        {
            m.Cajas.Clear();
            foreach (var r in d.Mapa.Rocas) m.Cajas.Add(new CajaDeCobertura(r.Centro.x, r.Centro.z, r.Tam.x * 0.5f, r.Tam.z * 0.5f, r.Tam.y));
            foreach (var e in d.Edificios)
                if (e.Viva) m.Cajas.Add(new CajaDeCobertura(e.Posicion.x, e.Posicion.z, e.Radio, e.Radio, e.Ficha.Alto));
            foreach (var u in d.Unidades)
                if (u.Vehiculo != null && u.Viva) m.Cajas.Add(new CajaDeCobertura(u.Posicion.x, u.Posicion.z, 1.6f, 1.6f, 2f));
            foreach (var y in d.Yacimientos)
                if (!y.Agotado) m.Cajas.Add(new CajaDeCobertura(y.Posicion.x, y.Posicion.z, 1.3f, 1.3f, 2f));
        }

        // Enemigos vivos del otro bando a menos de 'radio' del punto (y cuantos propios, sin contar al que pregunta).
        internal void Contar(RtsUnidad quien, Vector3 punto, float radio, out int enemigos, out int propios)
        {
            enemigos = propios = 0;
            var l = Director.Unidades;
            for (int i = 0; i < l.Count; i++)
            {
                var u = l[i];
                if (u == quien || !u.Viva || (u.Posicion - punto).sqrMagnitude > radio * radio) continue;
                if (u.Bando == quien.Bando) propios++; else enemigos++;
            }
        }
    }
}
