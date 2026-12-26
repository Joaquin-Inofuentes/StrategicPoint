// VFXFinal · WP-12 · contrato v2-SP
using System.Collections.Generic;
using System.Text;
using DaVinci.VFXFinal.Bridge;
using DaVinci.VFXFinal.Core;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.Game.EditMode
{
    /// <summary>
    /// Aceptación de WP-12, reformulada por S01 (N-3): al menos el 90 % de los materiales de
    /// <c>materiales_por_sector.csv</c> quedan fuera del valor por defecto, clasificados <b>por su prefab principal</b>
    /// (el nombre del material no se mira). Las filas sin prefab (renderers sueltos de la escena) cuentan como fallas.
    /// </summary>
    [Category("Bridge")]
    public sealed class SurfaceClassifierCoverageTests
    {
        [Test]
        public void Fixture_HasTheRowsOfS01()
        {
            Assert.That(S01MaterialRows.All.Length, Is.EqualTo(322));
        }

        [Test]
        public void AtLeast90PercentOfMaterialRows_AreClassifiedByPrefab()
        {
            var c = SurfaceClassifier.CreateStrategicPoint();
            int ok = 0;
            var misses = new StringBuilder();
            foreach (MaterialRow row in S01MaterialRows.All)
            {
                if (c.Classify(SurfaceQuery.ForPrefab(row.MainPrefab)).IsRule)
                {
                    ok++;
                }
                else
                {
                    misses.Append(row.Sector).Append('/').Append(row.Material).Append(" <- '").Append(row.MainPrefab).Append("'\n");
                }
            }

            float ratio = (float)ok / S01MaterialRows.All.Length;
            Assert.That(ratio, Is.GreaterThanOrEqualTo(0.90f),
                "Clasificadas por prefab: " + ok + "/" + S01MaterialRows.All.Length + ". Sin regla:\n" + misses);
            Assert.That(ok, Is.GreaterThanOrEqualTo(312), "cobertura medida por WP-12 (312/322 = 96,9 %): la tabla retrocedió");
        }

        [Test]
        public void AtLeast95PercentOfUses_AreClassifiedByPrefab()
        {
            var c = SurfaceClassifier.CreateStrategicPoint();
            int ok = 0;
            int total = 0;
            foreach (MaterialRow row in S01MaterialRows.All)
            {
                total += row.Uses;
                if (c.Classify(SurfaceQuery.ForPrefab(row.MainPrefab)).IsRule)
                {
                    ok += row.Uses;
                }
            }

            Assert.That((float)ok / total, Is.GreaterThanOrEqualTo(0.95f), ok + "/" + total);
        }

        [Test]
        public void TrimsheetMaterials_SpanSeveralSurfaces()
        {
            // Si se clasificara por material, todas las filas de MAT_Trimsheet* darían lo mismo.
            var c = SurfaceClassifier.CreateStrategicPoint();
            var kinds = new HashSet<SurfaceKind>();
            int rows = 0;
            foreach (MaterialRow row in S01MaterialRows.All)
            {
                if (row.Material.StartsWith("MAT_Trimsheet", System.StringComparison.Ordinal) && row.MainPrefab.Length > 0)
                {
                    rows++;
                    kinds.Add(c.Classify(SurfaceQuery.ForPrefab(row.MainPrefab)).Kind);
                }
            }

            Assert.That(rows, Is.GreaterThan(3));
            Assert.That(kinds.Count, Is.GreaterThanOrEqualTo(2), "Las filas de MAT_Trimsheet* dieron una sola superficie");
        }

        [Test]
        public void DistinctPrefabsWithoutRule_AreOnlyTheKnownSkyDecor()
        {
            var c = SurfaceClassifier.CreateStrategicPoint();
            var unknown = new SortedSet<string>();
            foreach (MaterialRow row in S01MaterialRows.All)
            {
                if (row.MainPrefab.Length > 0 && !c.Classify(SurfaceQuery.ForPrefab(row.MainPrefab)).IsRule)
                {
                    unknown.Add(row.MainPrefab);
                }
            }

            // P_Op_Pres_Ambiente: luna, halo y nubes de la Ciudad (no se les puede pegar).
            Assert.That(unknown, Is.SubsetOf(new[] { "P_Op_Pres_Ambiente" }), string.Join(", ", unknown));
        }
    }
}
