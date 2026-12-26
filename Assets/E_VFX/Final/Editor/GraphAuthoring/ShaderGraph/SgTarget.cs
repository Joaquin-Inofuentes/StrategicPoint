// VFXFinal · WP-16 · contrato v1
using System;

namespace DaVinci.VFXFinal.GraphAuthoring
{
    /// <summary>Target de URP de un Shader Graph. Se crea con las fábricas estáticas y se pasa a <c>Sg.NewGraph</c>.</summary>
    public sealed class SgTarget
    {
        internal SgTargetKind Kind;
        internal SgSurface Surface = new SgSurface();
        internal SgFullscreenBlend Fullscreen = SgFullscreenBlend.None;
        internal bool DecalBaseColor = true;
        internal bool DecalNormal = true;
        internal bool DecalMaos = true;
        internal bool DecalEmission;

        SgTarget(SgTargetKind kind) { Kind = kind; }

        /// <summary>URP Lit (metallic). <paramref name="options"/> puede ser null (opaco por defecto).</summary>
        public static SgTarget UrpLit(Action<SgSurface> options)
        {
            var t = new SgTarget(SgTargetKind.Lit);
            options?.Invoke(t.Surface);
            return t;
        }

        /// <summary>URP Unlit. <paramref name="options"/> puede ser null (opaco por defecto).</summary>
        public static SgTarget UrpUnlit(Action<SgSurface> options)
        {
            var t = new SgTarget(SgTargetKind.Unlit);
            options?.Invoke(t.Surface);
            return t;
        }

        /// <summary>URP Decal que afecta color base, normal y MAOS (metálico, oclusión y suavidad).</summary>
        public static SgTarget UrpDecal()
        {
            return UrpDecal(true, true, true, false);
        }

        /// <summary>URP Decal eligiendo qué afecta. MAOS = metálico + oclusión + suavidad.</summary>
        public static SgTarget UrpDecal(bool affectsBaseColor, bool affectsNormal, bool affectsMaos, bool affectsEmission)
        {
            var t = new SgTarget(SgTargetKind.Decal);
            t.DecalBaseColor = affectsBaseColor;
            t.DecalNormal = affectsNormal;
            t.DecalMaos = affectsMaos;
            t.DecalEmission = affectsEmission;
            return t;
        }

        /// <summary>URP Fullscreen (para FullScreenPassRendererFeature) con la mezcla indicada.</summary>
        public static SgTarget UrpFullscreen(SgFullscreenBlend blend)
        {
            var t = new SgTarget(SgTargetKind.Fullscreen);
            t.Fullscreen = blend;
            return t;
        }

        internal static SgTarget SubGraphMarker()
        {
            return new SgTarget(SgTargetKind.SubGraph);
        }

        /// <summary>Descripción legible (para reportes).</summary>
        public string Describe()
        {
            switch (Kind)
            {
                case SgTargetKind.Lit: return "UrpLit(" + Surface.Describe() + ")";
                case SgTargetKind.Unlit: return "UrpUnlit(" + Surface.Describe() + ")";
                case SgTargetKind.Decal:
                    return "UrpDecal(" + (DecalBaseColor ? "BaseColor " : "") + (DecalNormal ? "Normal " : "")
                        + (DecalMaos ? "MAOS " : "") + (DecalEmission ? "Emission" : "") + ")";
                case SgTargetKind.Fullscreen: return "UrpFullscreen(" + Fullscreen + ")";
                default: return "SubGraph";
            }
        }

        public override string ToString() { return Describe(); }
    }
}
