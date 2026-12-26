// VFXFinal · WP-10 · contrato v2-SP
using System;

namespace DaVinci.VFXFinal.Catalog
{
    /// <summary>Uso de un efecto en StrategicPoint (campo <c>game</c> del seed de esquema 2; anexo E SP, sección 1).</summary>
    [Serializable]
    public struct GameUsage
    {
        /// <summary>Señal del juego de la que nace ("HeadshotEvent", "OperacionDirector.Fase"...). Vacío si no hay.</summary>
        public string Origin;

        /// <summary>Escenas del juego donde corre ("SC_Operacion", "SC_Gameplay", "SC_Tutorial").</summary>
        public string[] Levels;
    }
}
