using System.Collections.Generic;
using System.Reflection;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Operacion;
using UnityEngine;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        // COH-CAR-01: el Asalto enviado con [Q] que queda frenado justo afuera del radio (el jugador parado junto a la carga) la coloca igual;
        // lejos no. Antes el porton quedaba sin volar para siempre.
        [Coherencia("COH-CAR-01")]
        public static List<string> Car01_AliadoFrenado()
        {
            var f = new List<string>();
            var creados = new List<GameObject>();
            try
            {
                foreach (var (distancia, coloca) in new[] { (2.7f, true), (5f, false) })
                {
                    var go = new GameObject("Carga"); creados.Add(go);
                    var carga = go.AddComponent<CargaExplosiva>();
                    var s = SoldadoDePrueba(creados, TeamId.Player, new Vector3(distancia, 0f, 0f));
                    typeof(CargaExplosiva).GetProperty("Asignado").SetValue(carga, s);
                    typeof(CargaExplosiva).GetMethod("UpdateAsignado", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(carga, new object[] { 1f });
                    if (carga.Progreso01 > 0f != coloca) f.Add($"a {distancia} m el progreso es {carga.Progreso01:0.00}");
                }
            }
            finally { foreach (var g in creados) if (g != null) Object.DestroyImmediate(g); }
            return f;
        }
    }
}
