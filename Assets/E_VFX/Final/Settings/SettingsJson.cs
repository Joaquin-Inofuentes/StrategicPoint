// VFXFinal · WP-14 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Settings
{
    /// <summary>
    /// Formato del archivo: texto JSON legible, enumeraciones por nombre (no se rompen si se reordenan). La lectura es
    /// tolerante: un campo ausente o de tipo equivocado se ignora y queda el valor de fábrica; sólo un documento que
    /// no es JSON, o cuya raíz no es un objeto, falla.
    /// </summary>
    public static class SettingsJson
    {
        /// <summary>Escribe los ajustes. Un valor no finito sale como 0 (el validador ya lo habría corregido).</summary>
        public static string Write(SettingsData d)
        {
            var sb = new StringBuilder(4096);
            sb.Append("{\n");
            Int(sb, 1, "version", d.version, true);
            Bool(sb, 1, "integrationEnabled", d.integrationEnabled, true);
            Str(sb, 1, "quality", d.quality.ToString(), true);
            Num(sb, 1, "renderScale", d.renderScale, true);
            Num(sb, 1, "masterVolume", d.masterVolume, true);
            Int(sb, 1, "unlockedMask", d.unlockedMask, true);
            Int(sb, 1, "cursadaOffMask", d.cursadaOffMask, true);
            Int(sb, 1, "campoOffMask", d.campoOffMask, true);
            Num(sb, 1, "campoIntensity", d.campoIntensity, true);

            sb.Append("  \"accessibility\": { \"reduceFlashes\": ").Append(d.accessibility.reduceFlashes ? "true" : "false")
                .Append(", \"shakeScale\": ");
            MiniJson.WriteNumber(sb, d.accessibility.shakeScale);
            sb.Append(" },\n");

            sb.Append("  \"performance\": { \"particleBudget\": ");
            MiniJson.WriteNumber(sb, d.performance.particleBudget);
            sb.Append(", \"maxDecals\": ").Append(d.performance.maxDecals.ToString(CultureInfo.InvariantCulture));
            sb.Append(", \"precipitationDensity\": ");
            MiniJson.WriteNumber(sb, d.performance.precipitationDensity);
            sb.Append(", \"outlineBudget\": ").Append(d.performance.outlineBudget.ToString(CultureInfo.InvariantCulture));
            sb.Append(" },\n");

            sb.Append("  \"outline\": {\n");
            Bool(sb, 2, "enabled", d.outline.enabled, true);
            Num(sb, 2, "width", d.outline.width, true);
            Bool(sb, 2, "throughWalls", d.outline.throughWalls, true);
            Num(sb, 2, "maxDistance", d.outline.maxDistance, true);
            Str(sb, 2, "palette", d.outline.palette.ToString(), true);
            sb.Append("    \"categories\": [\n");
            for (int i = 0; i < d.outline.categories.Count; i++)
            {
                OutlineCategorySettingData c = d.outline.categories[i];
                sb.Append("      { \"category\": ");
                MiniJson.WriteString(sb, c.category.ToString());
                sb.Append(", \"visible\": ").Append(c.visible ? "true" : "false");
                sb.Append(", \"useCustomColor\": ").Append(c.useCustomColor ? "true" : "false");
                sb.Append(", \"color\": [");
                MiniJson.WriteNumber(sb, c.color.r);
                sb.Append(", ");
                MiniJson.WriteNumber(sb, c.color.g);
                sb.Append(", ");
                MiniJson.WriteNumber(sb, c.color.b);
                sb.Append(", ");
                MiniJson.WriteNumber(sb, c.color.a);
                sb.Append("] }").Append(i + 1 < d.outline.categories.Count ? ",\n" : "\n");
            }

            sb.Append("    ]\n  },\n");

            sb.Append("  \"effects\": [\n");
            for (int i = 0; i < d.effects.Count; i++)
            {
                EffectSettingData e = d.effects[i];
                sb.Append("    { \"code\": ");
                MiniJson.WriteString(sb, e.code);
                sb.Append(", \"enabled\": ").Append(e.enabled ? "true" : "false");
                sb.Append(", \"intensity\": ");
                MiniJson.WriteNumber(sb, e.intensity);
                sb.Append(" }").Append(i + 1 < d.effects.Count ? ",\n" : "\n");
            }

            sb.Append("  ]\n}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Lee el texto. false si no es JSON o la raíz no es un objeto. <paramref name="ignoredFields"/> cuenta los
        /// campos presentes pero ilegibles (tipo equivocado, enumeración desconocida): quedan con el valor de fábrica.
        /// </summary>
        public static bool TryRead(string text, out SettingsData data, out int ignoredFields, out string error)
        {
            data = null;
            ignoredFields = 0;
            if (!MiniJson.TryParse(text, out object root, out error))
            {
                return false;
            }

            var obj = root as Dictionary<string, object>;
            if (obj == null)
            {
                error = "la raíz no es un objeto";
                return false;
            }

            var d = new SettingsData { version = 0 };
            int ignored = 0;

            if (obj.TryGetValue("version", out object v))
            {
                if (v is double dv && dv >= 0 && dv <= int.MaxValue)
                {
                    d.version = (int)Math.Floor(dv);
                }
                else
                {
                    ignored++;
                }
            }

            ReadBool(obj, "integrationEnabled", ref d.integrationEnabled, ref ignored);
            ReadEnum(obj, "quality", ref d.quality, ref ignored);
            ReadFloat(obj, "renderScale", ref d.renderScale, ref ignored);
            ReadFloat(obj, "masterVolume", ref d.masterVolume, ref ignored);
            if (obj.TryGetValue("unlockedMask", out object m))
            {
                if (m is double md && md >= int.MinValue && md <= int.MaxValue)
                {
                    d.unlockedMask = (int)md;
                }
                else
                {
                    ignored++;
                }
            }

            if (obj.TryGetValue("cursadaOffMask", out object cm))
            {
                if (cm is double cd && cd >= 0 && cd <= int.MaxValue)
                {
                    d.cursadaOffMask = (int)cd;
                }
                else
                {
                    ignored++;
                }
            }

            ReadInt(obj, "campoOffMask", ref d.campoOffMask, ref ignored);
            ReadFloat(obj, "campoIntensity", ref d.campoIntensity, ref ignored);

            if (obj.TryGetValue("accessibility", out object acc))
            {
                if (acc is Dictionary<string, object> a)
                {
                    ReadBool(a, "reduceFlashes", ref d.accessibility.reduceFlashes, ref ignored);
                    ReadFloat(a, "shakeScale", ref d.accessibility.shakeScale, ref ignored);
                }
                else
                {
                    ignored++;
                }
            }

            if (obj.TryGetValue("performance", out object perf))
            {
                if (perf is Dictionary<string, object> p)
                {
                    ReadFloat(p, "particleBudget", ref d.performance.particleBudget, ref ignored);
                    ReadInt(p, "maxDecals", ref d.performance.maxDecals, ref ignored);
                    ReadFloat(p, "precipitationDensity", ref d.performance.precipitationDensity, ref ignored);
                    ReadInt(p, "outlineBudget", ref d.performance.outlineBudget, ref ignored);
                }
                else
                {
                    ignored++;
                }
            }

            if (obj.TryGetValue("outline", out object ol))
            {
                if (ol is Dictionary<string, object> o)
                {
                    ReadOutline(o, d.outline, ref ignored);
                }
                else
                {
                    ignored++;
                }
            }

            if (obj.TryGetValue("effects", out object fx))
            {
                if (fx is List<object> list)
                {
                    for (int i = 0; i < list.Count; i++)
                    {
                        var e = list[i] as Dictionary<string, object>;
                        if (e == null || !(e.TryGetValue("code", out object code) && code is string cs))
                        {
                            ignored++;
                            continue;
                        }

                        var s = new EffectSettingData { code = cs };
                        ReadBool(e, "enabled", ref s.enabled, ref ignored);
                        ReadFloat(e, "intensity", ref s.intensity, ref ignored);
                        d.effects.Add(s);
                    }
                }
                else
                {
                    ignored++;
                }
            }

            data = d;
            ignoredFields = ignored;
            return true;
        }

        private static void ReadOutline(Dictionary<string, object> o, OutlineSettingsData target, ref int ignored)
        {
            ReadBool(o, "enabled", ref target.enabled, ref ignored);
            ReadFloat(o, "width", ref target.width, ref ignored);
            ReadBool(o, "throughWalls", ref target.throughWalls, ref ignored);
            ReadFloat(o, "maxDistance", ref target.maxDistance, ref ignored);
            ReadEnum(o, "palette", ref target.palette, ref ignored);
            if (!o.TryGetValue("categories", out object cats))
            {
                return;
            }

            var list = cats as List<object>;
            if (list == null)
            {
                ignored++;
                return;
            }

            for (int i = 0; i < list.Count; i++)
            {
                var c = list[i] as Dictionary<string, object>;
                var s = new OutlineCategorySettingData();
                if (c == null || !c.TryGetValue("category", out object name) || !(name is string ns)
                    || !Enum.TryParse(ns, false, out s.category))
                {
                    ignored++;
                    continue;
                }

                ReadBool(c, "visible", ref s.visible, ref ignored);
                ReadBool(c, "useCustomColor", ref s.useCustomColor, ref ignored);
                if (c.TryGetValue("color", out object col))
                {
                    var arr = col as List<object>;
                    if (arr != null && arr.Count == 4 && arr[0] is double r && arr[1] is double g && arr[2] is double b && arr[3] is double a)
                    {
                        s.color = new Color((float)r, (float)g, (float)b, (float)a);
                    }
                    else
                    {
                        ignored++;
                    }
                }

                target.categories.Add(s);
            }
        }

        private static void ReadBool(Dictionary<string, object> o, string key, ref bool field, ref int ignored)
        {
            if (!o.TryGetValue(key, out object v))
            {
                return;
            }

            if (v is bool b)
            {
                field = b;
            }
            else
            {
                ignored++;
            }
        }

        private static void ReadFloat(Dictionary<string, object> o, string key, ref float field, ref int ignored)
        {
            if (!o.TryGetValue(key, out object v))
            {
                return;
            }

            if (v is double d)
            {
                field = (float)d;
            }
            else
            {
                ignored++;
            }
        }

        private static void ReadInt(Dictionary<string, object> o, string key, ref int field, ref int ignored)
        {
            if (!o.TryGetValue(key, out object v))
            {
                return;
            }

            if (v is double d && d >= int.MinValue && d <= int.MaxValue)
            {
                field = (int)Math.Round(d);
            }
            else
            {
                ignored++;
            }
        }

        private static void ReadEnum<T>(Dictionary<string, object> o, string key, ref T field, ref int ignored) where T : struct
        {
            if (!o.TryGetValue(key, out object v))
            {
                return;
            }

            if (v is string s && Enum.TryParse(s, false, out T parsed) && Enum.IsDefined(typeof(T), parsed))
            {
                field = parsed;
            }
            else
            {
                ignored++;
            }
        }

        private static void Int(StringBuilder sb, int level, string key, int v, bool comma)
        {
            Key(sb, level, key);
            sb.Append(v.ToString(CultureInfo.InvariantCulture));
            sb.Append(comma ? ",\n" : "\n");
        }

        private static void Bool(StringBuilder sb, int level, string key, bool v, bool comma)
        {
            Key(sb, level, key);
            sb.Append(v ? "true" : "false");
            sb.Append(comma ? ",\n" : "\n");
        }

        private static void Num(StringBuilder sb, int level, string key, float v, bool comma)
        {
            Key(sb, level, key);
            MiniJson.WriteNumber(sb, v);
            sb.Append(comma ? ",\n" : "\n");
        }

        private static void Str(StringBuilder sb, int level, string key, string v, bool comma)
        {
            Key(sb, level, key);
            MiniJson.WriteString(sb, v);
            sb.Append(comma ? ",\n" : "\n");
        }

        private static void Key(StringBuilder sb, int level, string key)
        {
            sb.Append(' ', level * 2);
            MiniJson.WriteString(sb, key);
            sb.Append(": ");
        }
    }
}
