// VFXFinal · WP-19 · contrato v1
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;

namespace DaVinci.VFXFinal.Editor.Pipeline
{
    /// <summary>
    /// Encuentra las contribuciones de las rebanadas con <c>TypeCache</c> (anexo B 11.1), las crea con su constructor
    /// vacío y las ordena de forma determinista. Los tipos de assemblies de tests quedan afuera (sus builders de prueba
    /// no deben escribir assets en <c>GenerateAll</c>); los tests pasan su propia lista de tipos.
    /// </summary>
    public static class BuilderDiscovery
    {
        /// <summary>Un builder descubierto, con el tipo para el reporte.</summary>
        public readonly struct Found<T>
        {
            public Found(T instance, Type type)
            {
                Instance = instance;
                Type = type;
            }

            public T Instance { get; }

            public Type Type { get; }

            public string Name => Type.FullName;
        }

        public static List<Found<IEffectGraphBuilder>> GraphBuilders()
        {
            return GraphBuilders(TypeCache.GetTypesDerivedFrom<IEffectGraphBuilder>(), false);
        }

        public static List<Found<IEffectAssetBuilder>> AssetBuilders()
        {
            return AssetBuilders(TypeCache.GetTypesDerivedFrom<IEffectAssetBuilder>(), false);
        }

        /// <summary>
        /// Builders de grafos de <paramref name="candidates"/>, ordenados por código (ordinal) y después por nombre del tipo.
        /// </summary>
        /// <param name="includeTestAssemblies">true sólo en tests: acepta tipos de assemblies de tests</param>
        public static List<Found<IEffectGraphBuilder>> GraphBuilders(IEnumerable<Type> candidates, bool includeTestAssemblies)
        {
            List<Found<IEffectGraphBuilder>> result = Instantiate<IEffectGraphBuilder>(candidates, includeTestAssemblies);
            result.Sort((a, b) =>
            {
                int byCode = string.CompareOrdinal(a.Instance.EffectCode ?? string.Empty, b.Instance.EffectCode ?? string.Empty);
                return byCode != 0 ? byCode : string.CompareOrdinal(a.Name, b.Name);
            });
            return result;
        }

        /// <summary>
        /// Builders de assets de <paramref name="candidates"/>, ordenados por <c>Order</c>, después por código y por
        /// nombre del tipo.
        /// </summary>
        public static List<Found<IEffectAssetBuilder>> AssetBuilders(IEnumerable<Type> candidates, bool includeTestAssemblies)
        {
            List<Found<IEffectAssetBuilder>> result = Instantiate<IEffectAssetBuilder>(candidates, includeTestAssemblies);
            result.Sort((a, b) =>
            {
                int byOrder = a.Instance.Order.CompareTo(b.Instance.Order);
                if (byOrder != 0)
                {
                    return byOrder;
                }

                int byCode = string.CompareOrdinal(a.Instance.EffectCode ?? string.Empty, b.Instance.EffectCode ?? string.Empty);
                return byCode != 0 ? byCode : string.CompareOrdinal(a.Name, b.Name);
            });
            return result;
        }

        /// <summary>Filtra por código (para <c>-vfxOnly</c>; acepta una lista separada por comas); un código vacío deja todos.</summary>
        public static List<Found<T>> OnlyCode<T>(List<Found<T>> builders, string effectCode, Func<T, string> codeOf)
        {
            if (string.IsNullOrEmpty(effectCode))
            {
                return builders;
            }

            var result = new List<Found<T>>();
            for (int i = 0; i < builders.Count; i++)
            {
                if (EffectCodeList.Matches(effectCode, codeOf(builders[i].Instance)))
                {
                    result.Add(builders[i]);
                }
            }

            return result;
        }

        /// <summary>
        /// true si el assembly es de tests: su nombre empieza con <c>DaVinci.VFXFinal.Tests</c> o referencia NUnit.
        /// </summary>
        public static bool IsTestAssembly(Assembly assembly)
        {
            if (assembly == null)
            {
                return false;
            }

            string name = assembly.GetName().Name ?? string.Empty;
            if (name.StartsWith("DaVinci.VFXFinal.Tests", StringComparison.Ordinal))
            {
                return true;
            }

            AssemblyName[] references = assembly.GetReferencedAssemblies();
            for (int i = 0; i < references.Length; i++)
            {
                if (string.Equals(references[i].Name, "nunit.framework", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>true si el tipo es una clase concreta y no genérica abierta.</summary>
        public static bool IsInstantiable(Type type)
        {
            return type != null && type.IsClass && !type.IsAbstract && !type.ContainsGenericParameters;
        }

        private static List<Found<T>> Instantiate<T>(IEnumerable<Type> candidates, bool includeTestAssemblies) where T : class
        {
            var result = new List<Found<T>>();
            if (candidates == null)
            {
                return result;
            }

            var seen = new HashSet<Type>();
            foreach (Type type in candidates)
            {
                if (!IsInstantiable(type) || !typeof(T).IsAssignableFrom(type) || !seen.Add(type))
                {
                    continue;
                }

                if (!includeTestAssemblies && IsTestAssembly(type.Assembly))
                {
                    continue;
                }

                ConstructorInfo constructor = type.GetConstructor(BindingFlags.Instance | BindingFlags.Public, null, Type.EmptyTypes, null);
                if (constructor == null)
                {
                    throw new InvalidOperationException(type.FullName + " implementa " + typeof(T).Name
                        + " pero no tiene constructor público vacío: el pipeline no lo puede crear.");
                }

                T instance;
                try
                {
                    instance = (T)constructor.Invoke(null);
                }
                catch (TargetInvocationException exception)
                {
                    Exception inner = exception.InnerException ?? exception;
                    throw new InvalidOperationException("El constructor de " + type.FullName + " lanzó "
                        + inner.GetType().Name + ": " + inner.Message, inner);
                }

                result.Add(new Found<T>(instance, type));
            }

            return result;
        }
    }
}
