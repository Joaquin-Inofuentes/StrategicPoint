// VFXFinal · WP-P3 · contrato v2-SP
using System;

namespace DaVinci.VFXFinal.GraphAuthoring
{
    /// <summary>Punto de entrada del DSL de VFX Graph (WP-16b). Rutas completas ("Assets/E_VFX/Final/VFXGraphs/...vfx").
    /// Funciona con VFX Graph 14.0.8 (Unity 2022.3) y 17.6 (Unity 6000.6); las diferencias están en <see cref="VfxCompat"/>.</summary>
    public static class Vfx
    {
        /// <summary>Grafo nuevo (o reemplazo del contenido de uno existente, conservando el .meta).</summary>
        public static VfxGraph NewGraph(string assetPath)
        {
            Check(assetPath);
            return new VfxGraph(assetPath);
        }

        /// <summary>Reporte de un .vfx ya importado.</summary>
        public static VfxReport Inspect(string assetPath)
        {
            Check(assetPath);
            return VfxInspector.Build(assetPath);
        }

        /// <summary>
        /// Texto canónico del .vfx (parámetros, contextos, flujo, bloques, settings y slots, sin posiciones) para comparar dos
        /// versiones del mismo efecto, por ejemplo el regenerado con el DSL contra el de Fase 1 actualizado por importación.
        /// Sanea el grafo en memoria antes de leerlo; no escribe nada en disco.
        /// </summary>
        public static string Describe(string assetPath)
        {
            Check(assetPath);
            return VfxDescriber.Describe(assetPath);
        }

        /// <summary>
        /// Clase del paquete que el DSL instancia para <paramref name="blockType"/> en esta versión de VFX Graph: en Unity 6
        /// "PositionSphere" da "PositionShape" y "CollisionPlane" da "CollisionShape"; en 2022 devuelve el mismo nombre. Sirve
        /// para comparar <see cref="VfxReport.BlockTypes"/> sin depender de la versión.
        /// </summary>
        public static string BlockClassName(string blockType)
        {
            return VfxCompat.TryLegacyAlias(blockType, out var alias) ? alias.TypeName : blockType;
        }

        static void Check(string assetPath)
        {
            if (string.IsNullOrEmpty(assetPath) || !assetPath.StartsWith("Assets/", StringComparison.Ordinal) || !assetPath.EndsWith(".vfx", StringComparison.Ordinal))
                throw new ArgumentException("La ruta debe empezar con \"Assets/\" y terminar en \".vfx\": " + assetPath);
        }
    }
}
