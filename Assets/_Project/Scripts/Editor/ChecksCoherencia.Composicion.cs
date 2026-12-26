using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Enemigos;
using SP.Niveles;

namespace SP.EditorTools
{
    // Comprobaciones de P3.10 (composicion de enemigos de N1 y N2).
    public static partial class ChecksCoherencia
    {
        [Coherencia("COH-LIM-06")]
        public static List<string> Lim06_Composicion()
        {
            var fallas = new List<string>();
            var creados = new List<GameObject>();
            const int ComunesMinimos = 12;   // refuerzos comunes que una zona entrega sin esfuerzo
            try
            {
                // 1) En dificultad media cada especial aparece en N1 o N2.
                var salen = new HashSet<Especial>();
                foreach (var f in ComposicionDeEnemigos.Fijos) salen.Add(f.Quien);
                foreach (ZonaDeComposicion z in Enum.GetValues(typeof(ZonaDeComposicion)))
                    for (int n = 1; n <= ComunesMinimos; n++) salen.Add(ComposicionDeEnemigos.Elegir(z, n, NivelDificultad.Medio));
                foreach (Especial q in Enum.GetValues(typeof(Especial)))
                    if (q != Especial.Ninguno && !salen.Contains(q)) fallas.Add(q + " no aparece en ningun nivel");

                // 2) Los fijos de una zona no piden mas que el tope.
                foreach (var f in ComposicionDeEnemigos.Fijos)
                    if (f.Cantidad > ComposicionDeEnemigos.Tope(f.Quien)) fallas.Add(f.Zona + ": " + f.Quien + " supera el tope");

                // 3) La tabla convierte de verdad y respeta el tope simultaneo.
                foreach (Especial q in Enum.GetValues(typeof(Especial)))
                {
                    if (q == Especial.Ninguno) continue;
                    int convertidos = 0, tope = ComposicionDeEnemigos.Tope(q);
                    int antes = EnemigosDelTipo(q);
                    for (int i = 0; i < tope + 1; i++)
                        if (ComposicionDeEnemigos.Aplicar(q, ZoSoldado("Comp_" + q + i, TeamId.Enemy, new Vector3(i * 4f, 0f, (int)q * 8f), 100, creados))) convertidos++;
                    if (convertidos != tope - antes) fallas.Add($"{q}: convirtio {convertidos}, tope {tope}, ya habia {antes}");
                }
                ZoLimpiar(creados); creados.Clear();

                // 4) El contador por zona convierte en el numero de la tabla.
                ComposicionDeEnemigos.Reiniciar();
                ComposicionDeEnemigos.Forzada = true;
                var salidos = new List<int>();
                for (int n = 1; n <= 8; n++)
                    if (ComposicionDeEnemigos.Convertir(ZonaDeComposicion.N1Plaza, ZoSoldado("Comp_Plaza" + n, TeamId.Enemy, new Vector3(n * 4f, 0f, 90f), 100, creados)) != Especial.Ninguno) salidos.Add(n);
                if (ComposicionDeEnemigos.DificultadActual == NivelDificultad.Medio && string.Join(",", salidos) != "3,8")
                    fallas.Add("N1Plaza convirtio en " + string.Join(",", salidos) + " (esperado 3,8)");
            }
            finally
            {
                ComposicionDeEnemigos.Forzada = null;
                ComposicionDeEnemigos.Reiniciar();
                ZoLimpiar(creados);
            }
            return fallas;
        }

        static int EnemigosDelTipo(Especial q)
        {
            int n = 0;
            foreach (var e in EnemigoDeCampo.Vivos) if (e != null && !e.Muerto && e.GetType().Name == "Enemigo" + q) n++;
            return n;
        }
    }
}
