// VFXFinal · INT-5 · ola 5
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Showcase;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Showcase
{
    /// <summary>Una fila de <c>Seeds/Shared/ubicacion_fichas.json</c> (JsonUtility: las claves que faltan quedan con el valor de siempre).</summary>
    [Serializable]
    public sealed class FichaPlacementRow
    {
        public string code = string.Empty;
        public float distance = FichaLayout.DistanceFromCamera;
        public float bearing = FichaLayout.BearingDegrees;
        public float lift = 0f;
        public string motivo = string.Empty;
    }

    [Serializable]
    public sealed class FichaPlacementFile
    {
        public int schema = 0;
        public string descripcion = string.Empty;
        public FichaPlacementRow[] fichas = new FichaPlacementRow[0];
    }

    /// <summary>
    /// INT-5: ajuste por estación de la ubicación de la ficha (REV-A/REV-B: la ficha tapaba utilería del efecto o salía
    /// cortada en PS-02, EC-01, EC-03, EX-03, SH-EL-01, SH-EL-03 y SH-TR-04). Dirigido por datos: la tabla vive en
    /// <c>Seeds/Shared/ubicacion_fichas.json</c> y una estación sin fila usa <see cref="FichaPlacement.Standard"/>. No toca
    /// los seeds (esquema cerrado) ni el código de los efectos.
    /// </summary>
    public sealed class FichaPlacementTable
    {
        public const string AssetPath = "Assets/E_VFX/Final/Seeds/Shared/ubicacion_fichas.json";
        public const int Schema = 1;

        private readonly Dictionary<string, FichaPlacement> _byCode = new Dictionary<string, FichaPlacement>(StringComparer.Ordinal);
        private readonly List<string> _problems = new List<string>();

        /// <summary>Filas leídas (código, ajuste ya acotado).</summary>
        public IReadOnlyDictionary<string, FichaPlacement> Rows => _byCode;

        /// <summary>Lo que no se pudo leer o se tuvo que acotar (el constructor de la escena lo avisa en el log).</summary>
        public IReadOnlyList<string> Problems => _problems;

        /// <summary>El ajuste de la estación <paramref name="code"/>, o el de siempre si no tiene fila.</summary>
        public FichaPlacement For(string code)
        {
            return !string.IsNullOrEmpty(code) && _byCode.TryGetValue(code, out FichaPlacement placement) ? placement : FichaPlacement.Standard;
        }

        /// <summary>Lee la tabla del proyecto; si no existe, una tabla vacía (todas las fichas en su lugar de siempre).</summary>
        public static FichaPlacementTable Load(ILog log)
        {
            string path = Path.Combine(Path.GetDirectoryName(Application.dataPath) ?? string.Empty, AssetPath);
            if (!File.Exists(path))
            {
                (log ?? new NullLog()).Warn("FichaPlacementTable: no está " + AssetPath + "; todas las fichas van a 4,5 m y 28°.");
                return new FichaPlacementTable();
            }

            FichaPlacementTable table = Parse(File.ReadAllText(path, Encoding.UTF8));
            for (int i = 0; i < table.Problems.Count; i++)
            {
                (log ?? new NullLog()).Warn("FichaPlacementTable: " + table.Problems[i]);
            }

            return table;
        }

        /// <summary>Parsea el JSON de la tabla (puro: lo usan los tests).</summary>
        public static FichaPlacementTable Parse(string json)
        {
            var table = new FichaPlacementTable();
            FichaPlacementFile file;
            try
            {
                file = string.IsNullOrWhiteSpace(json) ? null : JsonUtility.FromJson<FichaPlacementFile>(json);
            }
            catch (ArgumentException exception)
            {
                table._problems.Add("JSON inválido (" + exception.Message + ").");
                return table;
            }

            if (file == null)
            {
                table._problems.Add("JSON vacío.");
                return table;
            }

            if (file.schema != Schema)
            {
                table._problems.Add("schema = " + file.schema + " (se espera " + Schema + ").");
            }

            FichaPlacementRow[] rows = file.fichas ?? new FichaPlacementRow[0];
            for (int i = 0; i < rows.Length; i++)
            {
                FichaPlacementRow row = rows[i];
                if (row == null || string.IsNullOrWhiteSpace(row.code))
                {
                    table._problems.Add("la fila " + i + " no tiene código.");
                    continue;
                }

                string code = row.code.Trim();
                if (table._byCode.ContainsKey(code))
                {
                    table._problems.Add("código " + code + " repetido (vale la primera fila).");
                    continue;
                }

                var raw = new FichaPlacement(row.distance, row.bearing, row.lift);
                FichaPlacement clamped = raw.Clamped();
                if (Mathf.Abs(clamped.Distance - raw.Distance) > 1e-4f || Mathf.Abs(clamped.BearingDegrees - raw.BearingDegrees) > 1e-4f
                    || Mathf.Abs(clamped.Lift - raw.Lift) > 1e-4f)
                {
                    table._problems.Add(code + ": fuera de los límites (distancia " + FichaLayout.MinDistanceFromCamera + "-" + FichaLayout.MaxDistanceFromCamera
                        + " m, ángulo ±" + FichaLayout.MaxBearingDegrees + "°, altura " + FichaLayout.MinLift + " a +" + FichaLayout.MaxLift + " m): se acota.");
                }

                table._byCode.Add(code, clamped);
            }

            return table;
        }
    }
}
