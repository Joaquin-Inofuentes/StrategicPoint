// VFXFinal · Integrador G4 · PED-G3-14: fuentes de combustión VISUAL de la Operación
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Bridge.Levels;
using global::SP.Presentation;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Bootstrap
{
    /// <summary>
    /// En <c>SC_Operacion</c> la vegetación son prefabs (<c>P_Env_Arbol*</c>, <c>P_Env_Arbusto*</c>) sin
    /// <c>ArbolDeTerreno</c>/<c>MatorralDeTerreno</c>, y los barriles (<c>P_Env_Barril</c>) no son explosivos. Para el
    /// puente son igual fuentes de combustión, sólo para lo que se ve: no cambia vida, daño, colisiones ni escenas.
    /// </summary>
    public static class SpVisualFuel
    {
        /// <summary>Árbol o arbusto, del terreno o por nombre de prefab.</summary>
        public static bool IsVegetation(ObstacleMarker marker)
        {
            if (marker == null)
            {
                return false;
            }

            if (IsTerrainPlant(marker))
            {
                return true;
            }

            string name = PrefabNames.Base(marker.gameObject.name);
            return name.StartsWith("P_Env_Arbol", StringComparison.Ordinal) || name.StartsWith("P_Env_Arbusto", StringComparison.Ordinal);
        }

        /// <summary>Planta del Terrain: la contagia el propio juego.</summary>
        public static bool IsTerrainPlant(ObstacleMarker marker)
        {
            return marker.GetComponent<ArbolDeTerreno>() != null || marker.GetComponent<MatorralDeTerreno>() != null;
        }

        /// <summary>
        /// Plantas en pie cerca del foco (arcos de EX-02), hasta <paramref name="max"/> en <paramref name="plants"/>, y
        /// barriles sin explosivo que prenden con él.
        /// </summary>
        public static void CollectNeighbours(SpFireWatch watch, Vector3 position, float radius, Collider[] buffer,
            List<ObstacleMarker> plants, int max, float now)
        {
            int count = Physics.OverlapSphereNonAlloc(position, radius, buffer, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                ObstacleMarker other = buffer[i] != null ? buffer[i].GetComponentInParent<ObstacleMarker>() : null;
                if (other == null)
                {
                    continue;
                }

                watch.WatchVisualBarrel(other, now);
                if (plants.Count < max && IsVegetation(other) && !watch.MarkBurned(other))
                {
                    plants.Add(other);
                }
            }
        }

        /// <summary>Barril que el juego no hace estallar.</summary>
        public static bool IsInertBarrel(ObstacleMarker marker)
        {
            return marker != null && !marker.EsExplosivo
                && PrefabNames.Base(marker.gameObject.name).StartsWith("P_Env_Barril", StringComparison.Ordinal);
        }
    }
}
