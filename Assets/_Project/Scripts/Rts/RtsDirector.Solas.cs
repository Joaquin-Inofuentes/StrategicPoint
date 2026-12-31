using SP.Combat;
using UnityEngine;

namespace SP.Rts
{
    // Fase 4 (F): en una partida con personas, cada centro de mando saca gente barata solo y la tropa sin orden acude sola
    // donde hay pelea. Las partidas IA contra IA y las pruebas de equilibrio no lo prenden. En red corre el anfitrion.
    public partial class RtsDirector
    {
        public const TipoDeUnidad TropaSola = TipoDeUnidad.Miliciano;
        public const float SegundosPorTropaSola = 30f, SegundosDeAlarma = 5f, AlcanceDeAcudir = 1.6f;
        public const int LugaresLibresParaEntrenar = 3;

        public bool TropaAutomatica { get; set; }
        float relojDeTropaSola;

        void TickTropaSola(float dt)
        {
            if (!TropaAutomatica || EsCopia) return;
            relojDeTropaSola += dt;
            if (relojDeTropaSola < SegundosPorTropaSola) return;
            relojDeTropaSola -= SegundosPorTropaSola;
            for (int i = 0; i < 2; i++)
            {
                var b = (TeamId)i;
                var centro = Buscar(b, TipoDeEdificio.Centro);
                if (centro == null || CupoUsado(b) + RtsCatalogo.De(TropaSola).Cupo + LugaresLibresParaEntrenar > CupoTotal(b)) continue;
                var d = centro.Reunion - centro.Posicion; d.y = 0f;
                CrearUnidad(b, TropaSola, centro.Posicion + d.normalized * (centro.Radio + 2f));
            }
        }

        // La unidad militar de una persona que no tiene orden: va al enemigo que ve cerca o a la propia construccion atacada.
        // Los comandantes (IA) mandan a la suya; "mantener" sigue siendo mantener.
        bool Acudir(RtsUnidad u)
        {
            if (!TropaAutomatica || u.Orden != Orden.Quieto || u.Tipo == TipoDeUnidad.Obrero) return false;
            for (int i = 0; i < Comandantes.Count; i++) if (Comandantes[i].Bando == u.Bando) return false;
            var enemigo = UnidadEnemiga(u.Bando, u.Posicion, u.Ficha.Vision * AlcanceDeAcudir);
            if (enemigo != null)
            {
                if (Plano(u.Posicion, enemigo.Posicion) <= u.Ficha.Alcance) return false;   // ya lo tiene a tiro: pelea como siempre
                Ordenar(u, Orden.AtacarMover, enemigo.Posicion);
                return true;
            }
            foreach (var e in Edificios)
                if (e.Bando == u.Bando && e.Viva && Tiempo - e.UltimoGolpe < SegundosDeAlarma && Plano(u.Posicion, e.Posicion) > e.Radio + 8f)
                {
                    Ordenar(u, Orden.AtacarMover, e.Posicion + (u.Posicion - e.Posicion).normalized * (e.Radio + 4f));
                    return true;
                }
            return false;
        }
    }
}
