// VFXFinal · WP-19 · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Core;
using UnityEditor;

namespace DaVinci.VFXFinal.Editor.Pipeline
{
    /// <summary>
    /// Paso 5 del pipeline (contrato v1.1 D): un asset por cada tipo concreto de <see cref="ModelInstallerAsset"/> en
    /// <c>Data/Installers/Models/&lt;Tipo&gt;.asset</c> y uno por cada instalador compartido en
    /// <c>Data/Installers/Shared/&lt;Tipo&gt;.asset</c>. Cargar o crear: un asset existente no se toca (sus ajustes los
    /// pudo fijar el builder de modelos, <c>Editor/AssetBuilders/Models/&lt;M&gt;ModelAssets.cs</c>).
    /// </summary>
    public static class ModelInstallerAssets
    {
        private const string SharedNamespace = "DaVinci.VFXFinal.Composition.Installers.Shared";
        private const string InstallersNamespace = "DaVinci.VFXFinal.Composition.Installers";

        public static string ModelPath(PipelinePaths paths, Type type)
        {
            return paths.Root + "/Data/Installers/Models/" + type.Name + ".asset";
        }

        public static string SharedPath(PipelinePaths paths, Type type)
        {
            return paths.Root + "/Data/Installers/Shared/" + type.Name + ".asset";
        }

        /// <summary>Tipos concretos de instalador de modelo (sin los de assemblies de tests), por nombre.</summary>
        public static List<Type> ModelInstallerTypes()
        {
            var result = new List<Type>();
            foreach (Type type in TypeCache.GetTypesDerivedFrom<ModelInstallerAsset>())
            {
                if (IsConcrete(type))
                {
                    result.Add(type);
                }
            }

            result.Sort(CompareByName);
            return result;
        }

        /// <summary>
        /// Instaladores compartidos: concretos, que no son de modelo ni de efecto, en el namespace
        /// <c>Composition.Installers.Shared</c> o directamente en <c>Composition.Installers</c> (donde el encargo ubica a
        /// WindCueInstaller y SoundCueInstaller).
        /// </summary>
        public static List<Type> SharedInstallerTypes()
        {
            var result = new List<Type>();
            foreach (Type type in TypeCache.GetTypesDerivedFrom<InstallerAsset>())
            {
                if (IsSharedInstaller(type))
                {
                    result.Add(type);
                }
            }

            result.Sort(CompareByName);
            return result;
        }

        public static bool IsSharedInstaller(Type type)
        {
            if (!IsConcrete(type) || typeof(ModelInstallerAsset).IsAssignableFrom(type)
                || typeof(EffectInstallerAsset).IsAssignableFrom(type))
            {
                return false;
            }

            return string.Equals(type.Namespace, SharedNamespace, StringComparison.Ordinal)
                || string.Equals(type.Namespace, InstallersNamespace, StringComparison.Ordinal);
        }

        /// <summary>Carga o crea todos los assets de instaladores; anota en <paramref name="step"/> creados y existentes.</summary>
        public static void BuildAll(PipelinePaths paths, ILog log, StepEntry step)
        {
            List<Type> models = ModelInstallerTypes();
            List<Type> shared = SharedInstallerTypes();
            CheckUniqueNames(models, "Models");
            CheckUniqueNames(shared, "Shared");

            // Las carpetas se crean antes de StartAssetEditing (dentro, IsValidFolder no ve las nuevas).
            AssetFolders.Ensure(paths.Root + "/Data/Installers/Models");
            AssetFolders.Ensure(paths.Root + "/Data/Installers/Shared");

            AssetDatabase.StartAssetEditing();
            try
            {
                Create(models, type => ModelPath(paths, type), step);
                Create(shared, type => SharedPath(paths, type), step);
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
            }

            AssetDatabase.SaveAssets();
            log.Info("Instaladores: " + models.Count + " de modelos y " + shared.Count + " compartidos ("
                + step.created + " creados, " + step.updated + " ya existían).");
        }

        private static void Create(List<Type> types, Func<Type, string> pathOf, StepEntry step)
        {
            for (int i = 0; i < types.Count; i++)
            {
                string assetPath = pathOf(types[i]);
                AssetBuildContext.LoadOrCreate<InstallerAsset>(assetPath, types[i], out bool created);
                step.items++;
                if (created)
                {
                    step.created++;
                    step.messages.Add("+ " + assetPath);
                }
                else
                {
                    step.updated++;
                }
            }
        }

        private static bool IsConcrete(Type type)
        {
            return type != null && type.IsClass && !type.IsAbstract && !type.IsGenericTypeDefinition
                && !BuilderDiscovery.IsTestAssembly(type.Assembly);
        }

        private static void CheckUniqueNames(List<Type> types, string folder)
        {
            var seen = new Dictionary<string, Type>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < types.Count; i++)
            {
                if (seen.TryGetValue(types[i].Name, out Type other))
                {
                    throw new InvalidOperationException("Dos instaladores se llaman igual y chocarían en Data/Installers/" + folder
                        + "/" + types[i].Name + ".asset: " + other.FullName + " y " + types[i].FullName + ".");
                }

                seen.Add(types[i].Name, types[i]);
            }
        }

        private static int CompareByName(Type a, Type b)
        {
            int byName = string.CompareOrdinal(a.Name, b.Name);
            return byName != 0 ? byName : string.CompareOrdinal(a.FullName, b.FullName);
        }
    }
}
