using System.Collections.Generic;
using UnityEngine;
using SP.Combat;

namespace SP.Dominio
{
    // Decisiones simples y compartidas por el piloto automatico y la simulacion IA contra IA: que comprar y a donde ir.
    public static class EstrategiaDeDominio
    {
        public static readonly TipoDeCompra[] Lista =
        {
            TipoDeCompra.Fusilero, TipoDeCompra.Asalto, TipoDeCompra.VehiculoLigero, TipoDeCompra.Fusilero, TipoDeCompra.Medico,
            TipoDeCompra.Torreta, TipoDeCompra.Francotirador, TipoDeCompra.Blindado, TipoDeCompra.ApoyoMortero, TipoDeCompra.Asalto
        };

        // La del piloto que juega la campana de verdad: abre con vehiculo, como el comandante rival (el que llega antes en vehiculo toma el centro).
        public static readonly TipoDeCompra[] ListaDelPiloto =
        {
            TipoDeCompra.VehiculoLigero, TipoDeCompra.Asalto, TipoDeCompra.Fusilero, TipoDeCompra.Asalto, TipoDeCompra.Medico,
            TipoDeCompra.Blindado, TipoDeCompra.Francotirador, TipoDeCompra.Asalto, TipoDeCompra.Torreta, TipoDeCompra.VehiculoLigero, TipoDeCompra.ApoyoMortero
        };

        // Ante un tope o sin bandera propia se pasa al siguiente; sin creditos se ahorra. true si hay que comprar "tipo".
        public static bool SiguienteCompra(ref int indice, System.Func<TipoDeCompra, ResultadoDeCompra> validar, out TipoDeCompra tipo, TipoDeCompra[] lista = null)
        {
            lista ??= Lista;
            for (int i = 0; i < lista.Length; i++)
            {
                tipo = lista[indice % lista.Length];
                var r = validar(tipo);
                if (r == ResultadoDeCompra.Ok) return true;
                if (r == ResultadoDeCompra.SinCreditos) return false;
                indice++;
            }
            tipo = TipoDeCompra.Fusilero;
            return false;
        }

        // Banderas a atacar (ajenas o disputadas), de la mas conveniente a la menos: cercania y la central vale doble.
        public static void Objetivos(TeamId bando, IReadOnlyList<EstadoDeBandera> banderas, Vector3 desde, List<int> salida)
        {
            salida.Clear();
            foreach (var b in banderas)
                if (b.Dueno != bando || b.Disputada) salida.Add(b.Id);
            if (salida.Count == 0) salida.Add(ReglasDeDominio.BanderaC);
            salida.Sort((a, b) => Peso(a, desde).CompareTo(Peso(b, desde)));
        }

        static float Peso(int id, Vector3 desde) => Vector3.Distance(desde, MapaDeDominio.Bandera(id)) * (id == ReglasDeDominio.BanderaC ? 0.7f : 1f);

        // Reparto de la unidad n-esima: la mayoria a los dos primeros objetivos y una de cada cinco a cuidar lo propio.
        public static int Destino(TeamId bando, int n, List<int> objetivos, IReadOnlyList<EstadoDeBandera> banderas)
        {
            if (n % 5 == 4)
            {
                int propias = 0;
                foreach (var b in banderas) if (b.Dueno == bando) propias++;
                if (propias > 0)
                {
                    int cual = (n / 5) % propias;
                    foreach (var b in banderas) if (b.Dueno == bando && cual-- == 0) return b.Id;
                }
            }
            return objetivos[n % Mathf.Min(2, objetivos.Count)];
        }
    }
}
