// VFXFinal · WP-29 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using DaVinci.VFXFinal.Settings;
using NUnit.Framework;
using UnityEngine;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Performance
{
    /// <summary>
    /// Archivos de datos para las pruebas de WP-29. Raíz = carpeta <c>Final</c>: en Unity,
    /// <c>Application.dataPath/E_VFX/Final</c>; fuera de Unity, <c>VFXFINAL_ARCH_ROOT</c> (como <c>ArchitectureTests</c>).
    /// Sin raíz o sin archivo, la prueba queda inconclusa (no falla).
    /// </summary>
    internal static class PerfTestFiles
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
                dataPath = null;
            }

            if (string.IsNullOrEmpty(dataPath))
            {
                Assert.Inconclusive("Fuera de Unity hace falta " + RootVariable + " (carpeta Final).");
            }

            return Path.Combine(dataPath, "E_VFX/Final");
        }

        public static Dictionary<string, object> ReadObject(string relative)
        {
            string path = Path.Combine(Root(), relative);
            if (!File.Exists(path))
            {
                Assert.Inconclusive("No existe " + relative);
            }

            return Parse(File.ReadAllText(path), path);
        }

        public static Dictionary<string, object> Parse(string json, string what)
        {
            Assert.That(MiniJson.TryParse(json, out object document, out string error), Is.True, what + ": " + error);
            Assert.That(document, Is.InstanceOf<Dictionary<string, object>>(), what);
            return (Dictionary<string, object>)document;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static string UnityDataPath()
        {
            return Application.dataPath;
        }
    }
}
