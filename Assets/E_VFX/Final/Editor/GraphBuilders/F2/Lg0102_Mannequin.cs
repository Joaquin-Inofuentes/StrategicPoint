// VFXFinal · WP-20 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Showcase;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.F2
{
    /// <summary>
    /// Maniquí de las estaciones de LG-01 y LG-02: el mismo soldado de la forja que usa PS-04 (FORJAS.md, "Maniquí del
    /// soldado"), de pie sobre la tarima mirando a la cámara, con un ancla en el pecho y otra en la cabeza. La entidad del
    /// escenario se enlaza al torso.
    /// </summary>
    public static class Lg0102_Mannequin
    {
        /// <summary>Pies del maniquí (local de la estación, sobre la tarima).</summary>
        public static readonly Vector3 Feet = new Vector3(0f, StationBuilder.TarimaHeight, 0.2f);

        /// <summary>Frente del pecho (local de la estación).</summary>
        public static readonly Vector3 ChestLocal = new Vector3(0f, StationBuilder.TarimaHeight + 1.25f, 0.09f);

        /// <summary>Frente de la cabeza (local de la estación).</summary>
        public static readonly Vector3 HeadLocal = new Vector3(0f, StationBuilder.TarimaHeight + 1.6f, 0.08f);

        public static void Build(IAssetBuildContext context, StationBuilder station, string code, string chestAnchor, string headAnchor)
        {
            ILog log = context.Log;
            station.Anchor(chestAnchor, ChestLocal);
            station.Anchor(headAnchor, HeadLocal);

            Material skin = ShowcaseBuildUtil.Lit("VFXF_MAT_" + code + "_Maniqui", new Color(0.40f, 0.42f, 0.34f), log);
            Transform mannequin = ShowcaseBuildUtil.Child(station.Props, "VFXF_Maniqui");
            mannequin.localPosition = Feet;
            mannequin.localRotation = Quaternion.Euler(0f, 180f, 0f);
            Vector3 one = Vector3.one;
            station.Prop("Pelvis", context.Mesh("M_Soldado_Maniqui_Pelvis"), skin, new Vector3(0f, 0.92f, 0f), Vector3.zero, one, mannequin);
            GameObject torso = station.Prop("Torso", context.Mesh("M_Soldado_Maniqui_Torso"), skin, new Vector3(0f, 1.02f, 0f), Vector3.zero, one, mannequin);
            station.Prop("Cabeza", context.Mesh("M_Soldado_Maniqui_Cabeza"), skin, new Vector3(0f, 1.45f, 0f), Vector3.zero, one, mannequin);
            station.Prop("Casco", context.Mesh("M_Soldado_Maniqui_Casco"), skin, new Vector3(0f, 1.45f, 0f), Vector3.zero, one, mannequin);
            for (int side = -1; side <= 1; side += 2)
            {
                string tag = side < 0 ? "Der" : "Izq";
                station.Prop("Brazo" + tag, context.Mesh("M_Soldado_Maniqui_Brazo"), skin, new Vector3(0.215f * side, 1.40f, 0f), Vector3.zero, one, mannequin);
                station.Prop("Antebrazo" + tag, context.Mesh("M_Soldado_Maniqui_Antebrazo"), skin, new Vector3(0.215f * side, 1.10f, 0f), Vector3.zero, one, mannequin);
                station.Prop("Muslo" + tag, context.Mesh("M_Soldado_Maniqui_Muslo"), skin, new Vector3(0.095f * side, 0.90f, 0f), Vector3.zero, one, mannequin);
                station.Prop("Pierna" + tag, context.Mesh("M_Soldado_Maniqui_Pierna"), skin, new Vector3(0.095f * side, 0.48f, 0f), Vector3.zero, one, mannequin);
            }

            station.Entity(torso, chestAnchor);
        }
    }
}
