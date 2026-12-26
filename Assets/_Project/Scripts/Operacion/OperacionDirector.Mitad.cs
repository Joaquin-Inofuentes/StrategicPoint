using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Core;

namespace SP.Operacion
{
    // Pedido (2026-12-18): "baja a la mitad de enemigos al comienzo, antes de subirte al tanque: esta demasiado dificil".
    // Todo lo que aparece ANTES del tanque (cuartel, muralla y puestos, centro de datos) viene con la mitad de soldados. Despues del tanque
    // (resistir, extraer) no cambia nada.
    public partial class OperacionDirector
    {
        // Una vez por partida nueva (si se continua una partida guardada, el estado ya trae a los que quedaban).
        void MitadDeEnemigosAntesDelTanque()
        {
            if (!Application.isPlaying || PartidaGuardada.HayPendiente) return;
            enemigosCuartel = Mitad(enemigosCuartel);
            soldadosDeTrinchera = Mitad(soldadosDeTrinchera);
            soldadosDelCorredor = Mitad(soldadosDelCorredor);
            if (puestos != null)
                foreach (var p in puestos)
                {
                    if (p == null) continue;
                    p.guardias = Mitad(p.guardias);
                    if (p.contraataque != null) p.contraataque.soldados = Mitad(p.contraataque.soldados);
                }
            if (oleadaDeHuida != null) oleadaDeHuida.soldados = Mitad(oleadaDeHuida.soldados);
            camionetasPorTanda = Mathf.Max(1, camionetasPorTanda / 2);
        }

        // Se queda uno de cada dos (los de indice par) y el resto se destruye.
        static Soldier[] Mitad(Soldier[] lista)
        {
            if (lista == null || lista.Length < 2) return lista;
            var quedan = new List<Soldier>(lista.Length / 2 + 1);
            for (int i = 0; i < lista.Length; i++)
            {
                if (i % 2 == 0) { quedan.Add(lista[i]); continue; }
                if (lista[i] != null) Destroy(lista[i].gameObject);
            }
            return quedan.ToArray();
        }

        // Para los conteos que se calculan sobre la marcha (guarnicion, refuerzos, contraataque).
        public static int MitadDeLaCantidad(int n) => Mathf.Max(2, (n + 1) / 2);
    }
}
