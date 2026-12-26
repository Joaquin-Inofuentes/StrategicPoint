// VFXFinal · WP-P3 · contrato v2-SP
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.ShaderGraph.Internal;
using UnityEditor.VFX;
using UnityEngine;
#if UNITY_6000_0_OR_NEWER
using UnityEngine.VFX;
#endif

namespace DaVinci.VFXFinal.GraphAuthoring
{
    /// <summary>
    /// Lo que cambia entre VFX Graph 14.0.8 (Unity 2022.3.5f1) y 17.6 (Unity 6000.6.2f1), encerrado en un solo lugar
    /// (anexo C, 9). Cada miembro tiene sus dos cuerpos separados por <c>UNITY_6000_0_OR_NEWER</c>; el resto del DSL no
    /// lleva <c>#if</c>. Sin estado: todo se calcula en cada llamada. Las rutas de los fuentes citados son de
    /// <c>com.unity.visualeffectgraph</c> 17.6 en <c>Library/PackageCache</c> de la copia.
    /// </summary>
    internal static class VfxCompat
    {
#if UNITY_6000_0_OR_NEWER
        internal const string PackageLine = "VFX Graph 17.6";
#else
        internal const string PackageLine = "VFX Graph 14.0.8";
#endif

        // ================================================================== grafo

        /// <summary>
        /// Grafo vacío para escribir <paramref name="resource"/> desde cero.
        /// 14.0.8: el grafo del recurso (<c>GetOrCreateGraph</c>) sin hijos, como en Fase 1.
        /// 17.6: <c>GetOrCreateGraph</c> ya no existe (<c>Editor/Models/VFXGraph.cs</c>, <c>VisualEffectResourceExtensions</c>
        /// tiene <c>GetGraph</c> y <c>CreateGraph</c>). Además, un .vfx de Fase 1 trae <c>m_GraphVersion: 12</c> y
        /// <c>SanitizeGraph</c> correría las migraciones viejas (versiones 13 a 19) sobre los modelos nuevos del DSL. Por eso
        /// se vacía el grafo viejo y se crea uno nuevo con la versión actual; <c>CreateGraph</c> reemplaza el contenido del
        /// asset (<c>UpdateSubAssets</c> llama a <c>SetContents</c>) y el .meta (GUID) no cambia.
        /// </summary>
        internal static VFXGraph NewGraph(VisualEffectResource resource)
        {
#if UNITY_6000_0_OR_NEWER
            VFXGraph previous = resource.GetGraph();
            if (previous != null)
            {
                previous.RemoveAllChildren();
            }

            VFXGraph created = resource.CreateGraph();
            // G1 (C-07): un VFXGraph recién creado tiene m_CustomAttributes en null (lo llenan la deserialización o el getter
            // perezoso customAttributes) y SanitizeGraph -> SyncCustomAttributes lo usa sin el getter: NullReferenceException
            // en Editor/Models/VFXGraph.cs:571. Leer el getter deja la lista vacía, como en un .vfx cargado de disco.
            _ = created.customAttributes;
            return created;
#else
            VFXGraph graph = resource.GetOrCreateGraph();
            graph.RemoveAllChildren();
            return graph;
#endif
        }

        /// <summary>Grafo de un .vfx ya importado, para leerlo. En 17.6 no crea nada: null si el recurso no tiene grafo.</summary>
        internal static VFXGraph ExistingGraph(VisualEffectResource resource)
        {
#if UNITY_6000_0_OR_NEWER
            return resource.GetGraph();
#else
            return resource.GetOrCreateGraph();
#endif
        }

        /// <summary>Espacio de simulación. 17.6 quitó <c>VFXCoordinateSpace</c>; el tipo es <c>UnityEngine.VFX.VFXSpace</c>.</summary>
        internal static void SetSpace(VFXDataParticle data, bool world)
        {
#if UNITY_6000_0_OR_NEWER
            data.space = world ? VFXSpace.World : VFXSpace.Local;
#else
            data.space = world ? VFXCoordinateSpace.World : VFXCoordinateSpace.Local;
#endif
        }

        /// <summary>
        /// Reimporta (y así compila) el .vfx recién escrito.
        /// 14.0.8: con <c>VFXGraph.explicitCompile</c>, para que compile aunque una dependencia no esté cargada.
        /// 17.6: la propiedad no existe; <c>OnCompileResource</c> recibe el contexto de importación y compila sin la salida
        /// temprana por dependencias (<c>Editor/Models/VFXGraph.cs</c>).
        /// </summary>
        internal static void ImportCompiled(string assetPath)
        {
            const ImportAssetOptions Options = ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate;
#if UNITY_6000_0_OR_NEWER
            AssetDatabase.ImportAsset(assetPath, Options);
#else
            VFXGraph.explicitCompile = true;
            try
            {
                AssetDatabase.ImportAsset(assetPath, Options);
            }
            finally
            {
                VFXGraph.explicitCompile = false;
            }
#endif
        }

        /// <summary>
        /// G1 (C-10): sin instancing. 14.0.8: no se toca (Fase 1 tampoco lo hacía). 17.6: <c>VFXInstancingMode.Disabled</c>, lo
        /// mismo que hace la migración del paquete con los grafos viejos (<c>SanitizeGraph</c>, versión menor que 11). Con el modo
        /// Auto, 17.6 junta en un lote las instancias del mismo .vfx (las cinco familias de PS-02, los emisores de un pool) y en
        /// Ps02_EscombrosPlayTests.Cue_RoutesByMaterial la instancia de tierra daba <c>aliveParticleCount</c> 0; sin instancing
        /// pasa, como en Fase 1.
        /// </summary>
        internal static void DisableInstancing(VisualEffectResource resource)
        {
#if UNITY_6000_0_OR_NEWER
            resource.instancingMode = VFXInstancingMode.Disabled;
#endif
        }

        // ================================================================== bloques

        /// <summary>
        /// Alias de un nombre de bloque de 14.0.8 que en 17.6 es una forma de un bloque compuesto. En 14.0.8 nunca hay alias
        /// (el nombre es la clase). En 17.6, como la migración del paquete (<c>Editor/Models/Deprecated/*DeprecatedV2.cs</c>):
        /// <list type="bullet">
        /// <item><c>PositionSphere</c>, <c>PositionCircle</c>, <c>PositionCone</c>, <c>PositionTorus</c>, <c>PositionLine</c>,
        /// <c>PositionSDF</c>, <c>PositionAABox</c>: <c>PositionShape</c> con su <c>shape</c> y <c>compositionPosition = Add</c>
        /// (en 14.0.8 el campo valía Add; en 17.6 vale Overwrite; los 20 bloques de forma de los .vfx de Fase 1 guardan Add);</item>
        /// <item><c>CollisionPlane</c>, <c>CollisionSphere</c>, <c>CollisionAABox</c>, <c>CollisionCone</c>, <c>CollisionSDF</c>:
        /// <c>CollisionShape</c> con su <c>shape</c>, <c>overrideBounceThreshold = true</c> y el slot
        /// <c>BounceSpeedThreshold = 0</c> (la migración lo hace "para no cambiar el comportamiento": en 17.6 el umbral vale 1);</item>
        /// <item><c>KillSphere</c>, <c>KillAABox</c>: <c>CollisionShape</c> con <c>behavior = Kill</c> y su <c>shape</c>.</item>
        /// </list>
        /// Los slots se llaman igual en las dos versiones (<c>arcSphere</c>, <c>arcCircle</c>, <c>Plane</c>, <c>sphere</c>, <c>box</c>...).
        /// </summary>
        internal static bool TryLegacyAlias(string blockName, out VfxBlockAlias alias)
        {
#if UNITY_6000_0_OR_NEWER
            switch ((blockName ?? string.Empty).ToLowerInvariant())
            {
                case "positionsphere": alias = Position(blockName, "Sphere"); return true;
                case "positioncircle": alias = Position(blockName, "Circle"); return true;
                case "positioncone": alias = Position(blockName, "Cone"); return true;
                case "positiontorus": alias = Position(blockName, "Torus"); return true;
                case "positionline": alias = Position(blockName, "Line"); return true;
                case "positionsdf": alias = Position(blockName, "SignedDistanceField"); return true;
                case "positionaabox": alias = Position(blockName, "OrientedBox"); return true;
                case "collisionplane": alias = Collision(blockName, "Plane"); return true;
                case "collisionsphere": alias = Collision(blockName, "Sphere"); return true;
                case "collisionaabox": alias = Collision(blockName, "OrientedBox"); return true;
                case "collisioncone": alias = Collision(blockName, "Cone"); return true;
                case "collisionsdf": alias = Collision(blockName, "SignedDistanceField"); return true;
                case "killsphere": alias = Kill(blockName, "Sphere"); return true;
                case "killaabox": alias = Kill(blockName, "OrientedBox"); return true;
            }
#endif
            alias = default;
            return false;
        }

        /// <summary>Una línea por alias vigente en esta versión (vacío en 14.0.8). Para el catálogo de bloques del DSL.</summary>
        internal static IEnumerable<string> LegacyAliasLines()
        {
            var names = new[]
            {
                "PositionSphere", "PositionCircle", "PositionCone", "PositionTorus", "PositionLine", "PositionSDF", "PositionAABox",
                "CollisionPlane", "CollisionSphere", "CollisionAABox", "CollisionCone", "CollisionSDF", "KillSphere", "KillAABox",
            };
            foreach (var name in names)
            {
                if (TryLegacyAlias(name, out var alias))
                {
                    yield return alias.ToString();
                }
            }
        }

#if UNITY_6000_0_OR_NEWER
        static VfxBlockAlias Position(string legacyName, string shape)
        {
            return new VfxBlockAlias(legacyName, "PositionShape",
                new (string, object)[] { ("shape", shape), ("compositionPosition", "Add") }, null);
        }

        static VfxBlockAlias Collision(string legacyName, string shape)
        {
            return new VfxBlockAlias(legacyName, "CollisionShape",
                new (string, object)[] { ("shape", shape), ("overrideBounceThreshold", true) },
                new (string, object)[] { ("BounceSpeedThreshold", 0f) });
        }

        static VfxBlockAlias Kill(string legacyName, string shape)
        {
            return new VfxBlockAlias(legacyName, "CollisionShape",
                new (string, object)[] { ("behavior", "Kill"), ("shape", shape) }, null);
        }
#endif

        // ================================================================== salidas

        /// <summary>
        /// Contexto de salida nuevo, todavía fuera del grafo. Sin Shader Graph: la salida clásica de quads o de mallas.
        /// Con Shader Graph: en 14.0.8 la misma salida clásica con el setting <c>shaderGraph</c>, como en Fase 1. En 17.6 esa
        /// combinación registra el error "Please convert this context to dedicated ShaderGraph Output" y no compila
        /// (<c>VFXShaderGraphParticleOutput.CanBeCompiled</c> da false con un grafo de "Support VFX Graph",
        /// <c>Editor/ShaderGraph/VFXShaderGraphParticleOutput.cs</c>): se usa la salida compuesta
        /// <c>VFXComposedParticleOutput</c> con la topología Quad o Mesh, igual que la migración de los .vfx de Fase 1
        /// (<c>SanitizeHelper.MigrateSGOutputToComposed</c>). La topología se fija antes de agregarla al grafo, como hace la
        /// variante "Output Particle ShaderGraph Quad" del propio paquete.
        /// </summary>
        internal static VFXAbstractRenderedOutput NewOutput(bool mesh, bool withShaderGraph)
        {
#if UNITY_6000_0_OR_NEWER
            if (withShaderGraph)
            {
                var composed = ScriptableObject.CreateInstance<VFXComposedParticleOutput>();
                ParticleTopology topology = mesh
                    ? (ParticleTopology)new ParticleTopologyMesh()
                    : new ParticleTopologyPlanarPrimitive(VFXPrimitiveType.Quad);
                composed.SetSettingValue("m_Topology", topology);
                return composed;
            }
#endif
            if (mesh)
            {
                return ScriptableObject.CreateInstance<VFXMeshOutput>();
            }

            return ScriptableObject.CreateInstance<VFXPlanarPrimitiveOutput>();
        }

        /// <summary>
        /// true si la mezcla de <paramref name="output"/> la decide su Shader Graph y <c>blendMode</c> no corresponde. En 17.6 la
        /// salida compuesta oculta <c>blendMode</c> y la migración no lo copia; en 14.0.8 se escribe siempre, como en Fase 1.
        /// </summary>
        internal static bool BlendComesFromShaderGraph(VFXContext output)
        {
#if UNITY_6000_0_OR_NEWER
            return output is VFXAbstractComposedParticleOutput;
#else
            return false;
#endif
        }

        /// <summary>Shader Graph de una salida (null si no usa). En 17.6 lo exponen la salida clásica y la compuesta por
        /// <c>IVFXShaderGraphOutput</c>, que no existe en 14.0.8.</summary>
        internal static ShaderGraphVfxAsset ShaderGraphOf(VFXContext context)
        {
#if UNITY_6000_0_OR_NEWER
            return (context as IVFXShaderGraphOutput)?.GetShaderGraph();
#else
            return (context as VFXShaderGraphParticleOutput)?.GetOrRefreshShaderGraphObject();
#endif
        }

        // ================================================================== errores del modelo

        /// <summary>
        /// Errores y avisos que VFX Graph registra en los modelos (los que el editor muestra como insignias sobre los nodos), que
        /// no salen al log ni a los mensajes de los shaders: por ejemplo "Please convert this context to dedicated ShaderGraph
        /// Output" o "The current Shader Graph doesn't support the current SRP". En 17.6 se generan con un
        /// <c>VFXErrorReporter</c> propio (<c>Editor/Models/VFXErrorManager.cs</c>), sin tocar el del grafo. En 14.0.8 el método
        /// es <c>protected</c> y el assembly amigo no lo ve: no agrega nada (Fase 1 no lo hacía).
        /// </summary>
        internal static void CollectModelMessages(VFXGraph graph, List<string> errors, List<string> warnings)
        {
#if UNITY_6000_0_OR_NEWER
            var models = new List<VFXModel>();
            foreach (var child in graph.children)
            {
                models.Add(child);
                if (child is VFXContext context)
                {
                    models.AddRange(context.children);
                }
            }

            var reporter = new VFXErrorReporter(VFXErrorOrigin.Invalidate);
            foreach (var model in models)
            {
                try
                {
                    model.GenerateErrors(reporter);
                }
                catch (Exception e)
                {
                    warnings.Add(Label(model) + ": no se pudieron leer sus errores (" + e.GetType().Name + ": " + e.Message + ")");
                }
            }

            foreach (var model in models)
            {
                foreach (var report in reporter.GetDirtyModelErrors(model))
                {
                    string text = Label(model) + ": " + report.description + " [" + report.error + "]";
                    if (report.type == VFXErrorType.Error)
                    {
                        errors.Add(text);
                    }
                    else if (report.type == VFXErrorType.Warning)
                    {
                        warnings.Add(text);
                    }
                }
            }
#endif
        }

#if UNITY_6000_0_OR_NEWER
        static string Label(VFXModel model)
        {
            if (model is VFXBlock block)
            {
                return (block.GetParent() is VFXModel parent ? Label(parent) : "?") + "/" + block.GetType().Name;
            }

            if (model is VFXContext context)
            {
                string title = context.GetData()?.title;
                return context.GetType().Name + (string.IsNullOrEmpty(title) ? string.Empty : " [" + title + "]");
            }

            if (model is VFXParameter parameter)
            {
                return "VFXParameter [" + parameter.exposedName + "]";
            }

            return model.GetType().Name;
        }
#endif
    }
}
