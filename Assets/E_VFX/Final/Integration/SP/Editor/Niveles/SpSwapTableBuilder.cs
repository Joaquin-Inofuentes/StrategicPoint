// VFXFinal · WP-25 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Bridge.Levels;
using DaVinci.VFXFinal.Integration.SP.Effects;
using global::SP.Operacion;
using global::SP.Presentation;
using UnityEditor;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Niveles
{
    /// <summary>
    /// Arma <c>Data/Game/Bridge/VFXF_PrefabSwap_SP.asset</c> recorriendo los prefabs del juego
    /// (<c>Assets/_Project/Prefabs</c>, sólo lectura): a cada prefab le aplica <see cref="PrefabSwapRules"/> en los tres
    /// tramos y junta los materiales de sus renderers por efecto. Destruible se supone verdadero (lo decide el
    /// <c>ObstacleMarker</c> de cada instancia en el juego): la tabla puede tener pares de más, nunca de menos. Los pares
    /// salen ordenados (efecto, material) para que la tabla no cambie entre corridas iguales.
    /// </summary>
    public static class SpSwapTableBuilder
    {
        private const string VariantsFolder = "Assets/_Project/Materials/Variantes";
        private const string TowerMaterialsFolder = "Assets/_Project/Materials/Operacion";

        private static readonly string[] TowerMaterials =
        {
            "M_Op_Ocre", "M_Op_AzulAcero", "M_Op_OlivaClaro", "M_Op_Hormigon", "M_Op_Techo", "M_Op_MetalOsc", "M_Op_Rojo",
        };

        private static readonly SegmentMask[] Sectors = { SegmentMask.Bosque, SegmentMask.Ruta, SegmentMask.Ciudad };

        public static PrefabSwapRuleSet Build(bool fase1Fallback, SpNivelesReport report)
        {
            var originals = new SortedDictionary<string, SortedDictionary<string, Material>>(StringComparer.Ordinal);
            var renderers = new List<Renderer>(16);
            foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { SpNivelesAssets.GamePrefabsFolder }))
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
                if (prefab == null)
                {
                    continue;
                }

                HashSet<string> codes = CodesFor(prefab);
                report.CountPrefab(codes.Count > 0);
                foreach (string code in codes)
                {
                    Collect(prefab, Bucket(originals, code), renderers);
                }
            }

            AddTowers(Bucket(originals, "SH-OP-01"), report);
            foreach (SortedDictionary<string, Material> bucket in originals.Values)
            {
                AddVariants(bucket);
            }

            var pairs = new List<PrefabSwapPair>();
            foreach (KeyValuePair<string, SortedDictionary<string, Material>> byCode in originals)
            {
                int before = pairs.Count;
                foreach (Material original in byCode.Value.Values)
                {
                    Material replacement = SpSwapMaterialFactory.GetOrCreate(original, byCode.Key, fase1Fallback, report);
                    if (replacement != null)
                    {
                        pairs.Add(new PrefabSwapPair { Original = original, EffectCode = byCode.Key, Replacement = replacement });
                    }
                }

                report.Line(byCode.Key + ": " + byCode.Value.Count + " materiales del juego, " + (pairs.Count - before) + " pares");
            }

            PrefabSwapRuleSet table = SpNivelesAssets.LoadOrCreate<PrefabSwapRuleSet>(SpNivelesAssets.SwapTablePath, out _);
            table.SetPairs(pairs);
            EditorUtility.SetDirty(table);
            report.PairsWritten = pairs.Count;
            if (pairs.Count == 0)
            {
                report.Miss("la tabla de intercambio quedó sin pares: SH-OP-01, SH-OP-03 y SH-TR-01 se disparan pero no se ven "
                    + "en el juego hasta que existan las variantes SP (PED-W25-01)");
            }

            return table;
        }

        /// <summary>Las torres se arman en la escena (sin prefab): sus materiales van por nombre.</summary>
        private static void AddTowers(SortedDictionary<string, Material> bucket, SpNivelesReport report)
        {
            foreach (string name in TowerMaterials)
            {
                string path = TowerMaterialsFolder + "/" + name + ".mat";
                var material = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (material == null)
                {
                    report.Miss("material de torre " + path);
                    continue;
                }

                bucket[path + "|" + material.name] = material;
            }
        }

        /// <summary>El juego reparte variantes de color (<c>Variantes/&lt;material&gt;_v0..n</c>) al armar los sectores.</summary>
        private static void AddVariants(SortedDictionary<string, Material> bucket)
        {
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (Material original in bucket.Values)
            {
                names.Add(original.name);
            }

            foreach (string guid in AssetDatabase.FindAssets("t:Material", new[] { VariantsFolder }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var variant = AssetDatabase.LoadAssetAtPath<Material>(path);
                int cut = variant != null ? variant.name.LastIndexOf("_v", StringComparison.Ordinal) : -1;
                if (cut > 0 && names.Contains(variant.name.Substring(0, cut)))
                {
                    bucket[path + "|" + variant.name] = variant;
                }
            }
        }

        /// <summary>Códigos que el prefab podría usar en algún tramo.</summary>
        private static HashSet<string> CodesFor(GameObject prefab)
        {
            var codes = new HashSet<string>(StringComparer.Ordinal);
            var marker = prefab.GetComponentInChildren<ObstacleMarker>(true);
            bool plant = prefab.GetComponentInChildren<ArbolDeTerreno>(true) != null
                || prefab.GetComponentInChildren<MatorralDeTerreno>(true) != null;
            bool tower = prefab.GetComponentInChildren<TorreDestruible>(true) != null;
            var facts = new PrefabFacts(plant, true, marker != null && marker.EsExplosivo, tower);
            foreach (SegmentMask sector in Sectors)
            {
                if (PrefabSwapRules.TryMatch(prefab.name, in facts, sector, out PrefabSwapRule rule))
                {
                    codes.Add(rule.EffectCode);
                }
            }

            return codes;
        }

        private static SortedDictionary<string, Material> Bucket(
            SortedDictionary<string, SortedDictionary<string, Material>> originals, string code)
        {
            if (!originals.TryGetValue(code, out SortedDictionary<string, Material> bucket))
            {
                bucket = new SortedDictionary<string, Material>(StringComparer.Ordinal);
                originals.Add(code, bucket);
            }

            return bucket;
        }

        private static void Collect(GameObject prefab, SortedDictionary<string, Material> into, List<Renderer> renderers)
        {
            renderers.Clear();
            prefab.GetComponentsInChildren(true, renderers);
            foreach (Renderer renderer in renderers)
            {
                if (renderer is ParticleSystemRenderer)
                {
                    continue;
                }

                foreach (Material material in renderer.sharedMaterials)
                {
                    if (material == null || material.name.StartsWith("VFXF_", StringComparison.Ordinal))
                    {
                        continue;
                    }

                    string key = AssetDatabase.GetAssetPath(material) + "|" + material.name;
                    if (!into.ContainsKey(key))
                    {
                        into.Add(key, material);
                    }
                }
            }

            renderers.Clear();
        }
    }
}
