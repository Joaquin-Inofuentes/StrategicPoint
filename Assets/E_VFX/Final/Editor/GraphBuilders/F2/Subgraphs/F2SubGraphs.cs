// VFXFinal · WP-17 · contrato v2-SP
// Los siete subgrafos compartidos de los efectos de logro (plan2 anexo D, sección 2), en Shaders/SubGraphs/ junto a los SGS_*
// de Fase 1. Sólo usan la superficie pública del DSL (Sg / SgGraph). Los nombres llevan el prefijo SGS_ que exige
// GraphValidator (el plan los llama SG_*): SGS_Polar = "SG_Polar" del plan, y así los demás.
//
// La interfaz de cada uno (entradas con nombre visible y valor por defecto, salidas) es contrato para las rebanadas LG-01 a
// LG-10: está en el INFORME de WP-17 (sección 3; el Integrador la pasa a Docs/DSL_GRAFOS.md). No renombrar entradas ni salidas.
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Shared;
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.F2
{
    public static partial class F2SubGraphs
    {
        public const string Polar = "SGS_Polar";
        public const string FormaPorDistancia = "SGS_FormaPorDistancia";
        public const string SieteSegmentos = "SGS_SieteSegmentos";
        public const string BandaBarrido = "SGS_BandaBarrido";
        public const string LineasEscaneo = "SGS_LineasEscaneo";
        public const string AbsorberHaciaPunto = "SGS_AbsorberHaciaPunto";
        public const string OndaBandera = "SGS_OndaBandera";

        /// <summary>Los siete nombres, en el orden en que se generan.</summary>
        public static readonly string[] All =
        {
            Polar, FormaPorDistancia, SieteSegmentos, BandaBarrido, LineasEscaneo, AbsorberHaciaPunto, OndaBandera,
        };

        /// <summary>Ruta del asset (misma carpeta que los SGS_* de Fase 1: Shaders/SubGraphs/).</summary>
        public static string PathOf(string name)
        {
            return SharedSubGraphs.PathOf(name);
        }

        /// <summary>Genera (o sobrescribe conservando el GUID) los siete subgrafos. Lanza si alguno falla o importa con errores.</summary>
        public static void BuildAll(ILog log)
        {
            if (log == null)
            {
                throw new ArgumentNullException(nameof(log));
            }

            var builders = new List<KeyValuePair<string, Func<SgGraph, SgReport>>>
            {
                Entry(Polar, BuildPolar),
                Entry(FormaPorDistancia, BuildFormaPorDistancia),
                Entry(SieteSegmentos, BuildSieteSegmentos),
                Entry(BandaBarrido, BuildBandaBarrido),
                Entry(LineasEscaneo, BuildLineasEscaneo),
                Entry(AbsorberHaciaPunto, BuildAbsorberHaciaPunto),
                Entry(OndaBandera, BuildOndaBandera),
            };

            var failures = new List<string>();
            foreach (KeyValuePair<string, Func<SgGraph, SgReport>> builder in builders)
            {
                try
                {
                    string path = PathOf(builder.Key);
                    byte[] previous = System.IO.File.Exists(path) ? System.IO.File.ReadAllBytes(path) : null;
                    SgReport report = builder.Value(Sg.NewSubGraph(path));
                    Stabilize(path, builder.Key, previous);
                    if (report.Errors > 0)
                    {
                        failures.Add(builder.Key + ": " + string.Join(" | ", report.ErrorMessages));
                        log.Error("[F2SubGraphs] " + builder.Key + " importó con errores: " + string.Join(" | ", report.ErrorMessages));
                    }
                    else
                    {
                        log.Info("[F2SubGraphs] " + report);
                    }
                }
                catch (Exception e)
                {
                    failures.Add(builder.Key + ": " + e.Message);
                    log.Error("[F2SubGraphs] " + builder.Key + ": " + e);
                }
            }

            if (failures.Count > 0)
            {
                throw new InvalidOperationException("F2SubGraphs.BuildAll: " + failures.Count + " subgraph(s) con fallas:\n" + string.Join("\n", failures));
            }
        }

        // G2b (Integrador, PED-G2a-02): GUID de propiedad fijos (F2StableIds) y, si lo regenerado no cambió de verdad,
        // el archivo anterior byte a byte: los grafos LG no pierden conexiones y git no ve cambios.
        private static void Stabilize(string path, string name, byte[] previous)
        {
            byte[] written = System.IO.File.ReadAllBytes(path);
            var utf8 = new System.Text.UTF8Encoding(false);
            string stable = F2StableIds.WithStableGuids(utf8.GetString(written), name);
            byte[] result = previous != null && F2StableIds.SameStructure(utf8.GetString(previous), stable)
                ? previous
                : utf8.GetBytes(stable);
            if (!System.Linq.Enumerable.SequenceEqual(result, written))
            {
                System.IO.File.WriteAllBytes(path, result);
                UnityEditor.AssetDatabase.ImportAsset(path, UnityEditor.ImportAssetOptions.ForceUpdate);
            }
        }

        private static KeyValuePair<string, Func<SgGraph, SgReport>> Entry(string name, Func<SgGraph, SgReport> build)
        {
            return new KeyValuePair<string, Func<SgGraph, SgReport>>(name, build);
        }

        private const float Tau = 6.2831853f;
    }
}
