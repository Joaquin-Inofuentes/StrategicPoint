// VFXFinal · WP-25 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Bridge.Levels;
using DaVinci.VFXFinal.Integration.SP.Effects;
using UnityEditor;

namespace DaVinci.VFXFinal.Integration.SP.Niveles
{
    /// <summary>
    /// Perfiles de tramo (<c>Data/Game/Profiles/LevelEffectProfile_*.asset</c>, desde <see cref="TramoProfiles"/>) y la tabla
    /// de superficies (<c>Data/Game/Bridge/VFXF_SurfaceRules_SP.asset</c>: capa sobre la de WP-12, nace sin filas).
    /// </summary>
    public static class SpLevelDataAssets
    {
        /// <summary>Crea o actualiza los seis perfiles con los valores de código (pisa ediciones a mano: la fuente es el código).</summary>
        public static LevelEffectProfile[] WriteProfiles(SpNivelesReport report)
        {
            var written = new List<LevelEffectProfile>(TramoProfiles.All.Count);
            foreach (TramoProfile tramo in TramoProfiles.All)
            {
                string path = SpNivelesAssets.ProfilesFolder + "/" + SpNivelesAssets.ProfilePrefix + tramo.Name + ".asset";
                LevelEffectProfile asset = SpNivelesAssets.LoadOrCreate<LevelEffectProfile>(path, out bool created);
                asset.CopyFrom(in tramo);
                EditorUtility.SetDirty(asset);
                written.Add(asset);
                report.CountProfile();
                report.Line((created ? "creado " : "actualizado ") + path);
            }

            return written.ToArray();
        }

        /// <summary>Los perfiles que ya existen, en el orden de <see cref="TramoProfiles.All"/> (sin los que falten).</summary>
        public static LevelEffectProfile[] LoadProfiles(SpNivelesReport report)
        {
            var found = new List<LevelEffectProfile>(TramoProfiles.All.Count);
            foreach (TramoProfile tramo in TramoProfiles.All)
            {
                string path = SpNivelesAssets.ProfilesFolder + "/" + SpNivelesAssets.ProfilePrefix + tramo.Name + ".asset";
                var asset = AssetDatabase.LoadAssetAtPath<LevelEffectProfile>(path);
                if (asset != null)
                {
                    found.Add(asset);
                }
                else
                {
                    report.Miss("perfil " + path + " (correr primero \"Armar perfiles de nivel\"; sin él vale el de código)");
                }
            }

            return found.ToArray();
        }

        /// <summary>La tabla de superficies; si no existe la crea vacía sobre la base de WP-12 (no pisa filas ya cargadas).</summary>
        public static SurfaceRuleSet EnsureSurfaceRules(SpNivelesReport report)
        {
            SurfaceRuleSet rules = SpNivelesAssets.LoadOrCreate<SurfaceRuleSet>(SpNivelesAssets.SurfaceRulesPath, out bool created);
            if (created)
            {
                rules.SetRows(null, true);
                EditorUtility.SetDirty(rules);
            }

            report.Line((created ? "creada " : "conservada ") + SpNivelesAssets.SurfaceRulesPath + " (base WP-12 "
                + (rules.IncludeStrategicPointBase ? "sí" : "no") + ", " + rules.Count + " filas propias, "
                + rules.ToTable().Count + " palabras en total)");
            return rules;
        }
    }
}
