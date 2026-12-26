// VFXFinal · WP-19 · contrato v1 · versión 2 del catálogo con semillas de esquema 2: WP-10 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Catalog;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Pipeline;
using UnityEditor;

namespace DaVinci.VFXFinal.Editor.Catalog
{
    /// <summary>
    /// Arma <c>Data/Catalog/EffectCatalog.asset</c> y un <c>Data/Catalog/&lt;Código&gt;_&lt;Slug&gt;.asset</c> por seed
    /// (plan 7.1). Cargar o crear: los GUID no cambian entre corridas. <c>Integrated</c> es true si existe
    /// <c>Prefabs/Stations/&lt;C&gt;_&lt;S&gt;_Station.prefab</c>. Lo medido (<c>Measured</c>) lo escribe después
    /// <see cref="CatalogValidator"/>.
    /// </summary>
    public static class CatalogBuilder
    {
        /// <summary>Resultado: el catálogo y sus definiciones en el orden de los seeds.</summary>
        public sealed class Result
        {
            public EffectCatalog Catalog;
            public readonly List<EffectDefinition> Definitions = new List<EffectDefinition>();
            public int Created;
            public int Updated;
            public readonly List<string> Assets = new List<string>();
        }

        /// <summary>Versión del catálogo con sólo semillas de esquema 1 (los 29 de Fase 1: lo exige PipelineTests).</summary>
        public const int ContractVersion = 1;

        /// <summary>Versión del catálogo cuando alguna semilla es de esquema 2 (catálogo v2, contrato v2-SP).</summary>
        public const int ContractVersionV2 = 2;

        /// <summary>La versión que corresponde a un conjunto de semillas.</summary>
        public static int ContractVersionFor(SeedSet seeds)
        {
            if (seeds != null)
            {
                for (int i = 0; i < seeds.Seeds.Count; i++)
                {
                    if (seeds.Seeds[i].schema >= 2)
                    {
                        return ContractVersionV2;
                    }
                }
            }

            return ContractVersion;
        }

        /// <summary>Carga o crea la definición del seed en su ruta final y le copia lo declarado.</summary>
        public static EffectDefinition LoadOrCreateDefinition(PipelinePaths paths, SeedDto seed, out bool created)
        {
            string assetPath = paths.DefinitionAsset(seed.code, seed.slug);
            EffectDefinition definition = AssetBuildContext.LoadOrCreate<EffectDefinition>(assetPath, typeof(EffectDefinition), out created);
            SeedImporter.Apply(seed, definition);
            EditorUtility.SetDirty(definition);
            return definition;
        }

        /// <summary>Arma el catálogo completo desde <paramref name="seeds"/> (que ya deben estar sin errores).</summary>
        public static Result Build(PipelinePaths paths, SeedSet seeds, ILog log)
        {
            if (seeds == null)
            {
                throw new ArgumentNullException(nameof(seeds));
            }

            if (!seeds.Ok)
            {
                throw new InvalidOperationException("Hay seeds con errores; el catálogo no se arma:\n" + seeds.Describe());
            }

            var result = new Result();
            AssetFolders.Ensure(paths.Root + "/Data/Catalog");

            AssetDatabase.StartAssetEditing();
            try
            {
                for (int i = 0; i < seeds.Seeds.Count; i++)
                {
                    SeedDto seed = seeds.Seeds[i];
                    EffectDefinition definition = LoadOrCreateDefinition(paths, seed, out bool created);
                    Count(result, paths.DefinitionAsset(seed.code, seed.slug), created);
                    result.Definitions.Add(definition);
                }

                result.Catalog = AssetBuildContext.LoadOrCreate<EffectCatalog>(paths.CatalogAsset, typeof(EffectCatalog), out bool catalogCreated);
                Count(result, paths.CatalogAsset, catalogCreated);
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
            }

            // Integrated se calcula con la base de assets ya actualizada (fuera de StartAssetEditing).
            int integrated = 0;
            for (int i = 0; i < result.Definitions.Count; i++)
            {
                EffectDefinition definition = result.Definitions[i];
                definition.Integrated = AssetDatabase.LoadMainAssetAtPath(paths.StationPrefab(definition.Code, definition.Slug)) != null;
                if (definition.Integrated)
                {
                    integrated++;
                }

                EditorUtility.SetDirty(definition);
            }

            result.Catalog.ContractVersion = ContractVersionFor(seeds);
            result.Catalog.SetEffects(result.Definitions);
            EditorUtility.SetDirty(result.Catalog);
            AssetDatabase.SaveAssets();

            log.Info("Catálogo: " + result.Definitions.Count + " efectos (" + integrated + " integrados, "
                + (result.Definitions.Count - integrated) + " pendientes); " + result.Created + " assets creados, "
                + result.Updated + " actualizados.");
            return result;
        }

        private static void Count(Result result, string assetPath, bool created)
        {
            if (created)
            {
                result.Created++;
            }
            else
            {
                result.Updated++;
            }

            result.Assets.Add((created ? "+ " : "~ ") + assetPath);
        }

        /// <summary>Carga el catálogo existente; null si todavía no se generó.</summary>
        public static EffectCatalog Load(PipelinePaths paths)
        {
            return AssetDatabase.LoadAssetAtPath<EffectCatalog>(paths.CatalogAsset);
        }

        /// <summary>Las definiciones del catálogo como lista (sin nulos).</summary>
        public static List<EffectDefinition> DefinitionsOf(EffectCatalog catalog)
        {
            var list = new List<EffectDefinition>();
            if (catalog == null || catalog.Effects == null)
            {
                return list;
            }

            for (int i = 0; i < catalog.Effects.Count; i++)
            {
                if (catalog.Effects[i] != null)
                {
                    list.Add(catalog.Effects[i]);
                }
            }

            return list;
        }

        /// <summary>Nombre de archivo base de un efecto: <c>&lt;Código&gt;_&lt;Slug&gt;</c>.</summary>
        public static string BaseName(EffectDefinition definition)
        {
            return definition.Code + "_" + (string.IsNullOrEmpty(definition.Slug) ? "SinSlug" : definition.Slug);
        }
    }
}
