// VFXFinal · WP-25 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Bridge;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Effects
{
    /// <summary>
    /// La tabla de superficies como dato (<c>Data/Game/Bridge/VFXF_SurfaceRules_SP.asset</c>; PED-W12-05): palabra →
    /// superficie y nivel. Es una <b>capa sobre</b> la tabla de código de WP-12 (<c>SurfaceRuleTable.CreateStrategicPoint</c>,
    /// armada con los prefabs de los tres sectores): cada fila agrega una palabra o reemplaza la que ya estaba, así el asset
    /// sólo guarda lo que cambia y no copia los datos de WP-12. Con <see cref="IncludeStrategicPointBase"/> apagado, la
    /// tabla es sólo la del asset. <see cref="CreateClassifier"/> la pasa a
    /// <c>new SurfaceClassifier(tabla, SurfaceClassifierSettings.Standard())</c> (los mismos ajustes que usa WP-12); la
    /// llama el armado por medio de <see cref="ISpBridgeExtension.CreateSurfaceClassifier"/>.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Juego/Tabla de superficies", fileName = "VFXF_SurfaceRules_SP")]
    public sealed class SurfaceRuleSet : ScriptableObject
    {
        [Tooltip("Parte de la tabla de StrategicPoint de WP-12; las filas agregan o reemplazan palabras.")]
        [SerializeField] private bool includeStrategicPointBase = true;

        [SerializeField] private List<SurfaceRuleRow> rows = new List<SurfaceRuleRow>();

        public bool IncludeStrategicPointBase => includeStrategicPointBase;

        public IReadOnlyList<SurfaceRuleRow> Rows => rows;

        public int Count => rows.Count;

        /// <summary>Reemplaza las filas (herramienta del editor).</summary>
        public void SetRows(IEnumerable<SurfaceRuleRow> source, bool startFromStrategicPoint)
        {
            includeStrategicPointBase = startFromStrategicPoint;
            rows.Clear();
            if (source != null)
            {
                rows.AddRange(source);
            }
        }

        /// <summary>La tabla de WP-12 (si corresponde) con estas filas encima; puede quedar vacía.</summary>
        public SurfaceRuleTable ToTable()
        {
            SurfaceRuleTable table = includeStrategicPointBase ? SurfaceRuleTable.CreateStrategicPoint() : new SurfaceRuleTable();
            for (int i = 0; i < rows.Count; i++)
            {
                SurfaceRuleRow row = rows[i];
                if (row != null && !string.IsNullOrEmpty(row.Token))
                {
                    table.Add(row.Token, row.Kind, row.Tier);
                }
            }

            return table;
        }

        /// <summary>El clasificador con esta tabla, o null si quedó vacía (el armado usa entonces la de código).</summary>
        public SurfaceClassifier CreateClassifier()
        {
            SurfaceRuleTable table = ToTable();
            return table.Count > 0 ? new SurfaceClassifier(table, SurfaceClassifierSettings.Standard()) : null;
        }
    }
}
