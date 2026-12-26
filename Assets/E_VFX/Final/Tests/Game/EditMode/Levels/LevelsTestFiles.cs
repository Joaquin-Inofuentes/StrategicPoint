// VFXFinal · WP-25 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using DaVinci.VFXFinal.Settings;
using NUnit.Framework;
using UnityEngine;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Levels
{
    /// <summary>
    /// Archivos de datos para las pruebas de WP-25. La raíz es la carpeta <c>Final</c>: en Unity,
    /// <c>Application.dataPath/E_VFX/Final</c>; fuera de Unity, <c>VFXFINAL_ARCH_ROOT</c> (igual que <c>ArchitectureTests</c>).
    /// Sin raíz, la prueba queda inconclusa (no falla).
    /// </summary>
    internal static class LevelsTestFiles
    {
        public const string RootVariable = "VFXFINAL_ARCH_ROOT";

        public static string Root()
        {
            string fromVariable = Environment.GetEnvironmentVariable(RootVariable);
            if (!string.IsNullOrEmpty(fromVariable))
            {
                return fromVariable;
            }

            string dataPath;
            try
            {
                dataPath = UnityDataPath();
            }
            catch (Exception)
            {
                dataPath = null;   // fuera de Unity Application.dataPath es una llamada al motor y no está
            }

            if (string.IsNullOrEmpty(dataPath))
            {
                Assert.Inconclusive("Fuera de Unity hace falta " + RootVariable + " (carpeta Final).");
            }

            return Path.Combine(dataPath, "E_VFX/Final");
        }

        /// <summary>El JSON de un archivo relativo a la raíz; inconcluso si no existe.</summary>
        public static Dictionary<string, object> ReadObject(string relative)
        {
            string path = Path.Combine(Root(), relative);
            if (!File.Exists(path))
            {
                Assert.Inconclusive("No existe " + relative);
            }

            return Parse(path);
        }

        /// <summary>El JSON de una ruta absoluta.</summary>
        public static Dictionary<string, object> Parse(string path)
        {
            Assert.That(MiniJson.TryParse(File.ReadAllText(path), out object document, out string error), Is.True, path + ": " + error);
            Assert.That(document, Is.InstanceOf<Dictionary<string, object>>(), path);
            return (Dictionary<string, object>)document;
        }

        /// <summary>Lista de textos de un valor JSON (vacía si no es una lista).</summary>
        public static List<string> Strings(object value)
        {
            var names = new List<string>();
            if (value is List<object> list)
            {
                foreach (object item in list)
                {
                    names.Add(item as string);
                }
            }

            return names;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static string UnityDataPath()
        {
            return Application.dataPath;
        }
    }
}
