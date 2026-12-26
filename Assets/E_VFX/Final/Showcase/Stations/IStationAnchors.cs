// VFXFinal · WP-18 · contrato v1
using UnityEngine;

namespace DaVinci.VFXFinal.Showcase
{
    /// <summary>
    /// Anclas con nombre de una estación ("Centro", "Objetivo", "Lanzador", "Muro", "Suelo", "Camara"...).
    /// Todas las posiciones son de MUNDO: son las que el escenario pone en los comandos de dominio.
    /// </summary>
    public interface IStationAnchors
    {
        /// <summary>Ancla "Centro" o, si no existe, el origen de la estación.</summary>
        Vector3 Center { get; }

        /// <summary>Hacia el fondo de la estación (+Z local), en mundo.</summary>
        Vector3 Forward { get; }

        /// <summary>Posición de mundo del ancla; <see cref="Center"/> si no existe (usar <see cref="Has"/> para distinguir).</summary>
        Vector3 Position(string anchorName);

        bool Has(string anchorName);
    }
}
