// VFXFinal · WP-P3 · contrato v2-SP
namespace DaVinci.VFXFinal.GraphAuthoring
{
    /// <summary>
    /// Opciones de superficie de un target Lit o Unlit de URP. Se usa dentro de <c>SgTarget.UrpLit(s =&gt; ...)</c>.
    /// Valores por defecto: opaco, una cara, sin alpha clip, ZTest LEqual, ZWrite Auto, proyecta sombras, sin VFX.
    /// </summary>
    public sealed class SgSurface
    {
        internal bool IsTransparent;
        internal SgBlend BlendMode = SgBlend.Alpha;
        internal bool IsAlphaClip;
        internal bool IsTwoSided;
        internal SgZTest DepthTest = SgZTest.LEqual;
        internal SgZWrite DepthWrite = SgZWrite.Auto;
        internal bool IsCastShadows = true;
        internal bool IsReceiveShadows = true;
        internal bool IsSupportVfx;
        internal bool IsAllowMaterialOverride;   // PED-W25-01 (WP-25b)
        internal bool? UnlitDecalBlending;   // null: el valor del paquete
        internal bool? UnlitSsao;            // null: el valor del paquete

        public SgSurface Opaque() { IsTransparent = false; return this; }

        public SgSurface Transparent(SgBlend blend) { IsTransparent = true; BlendMode = blend; return this; }

        public SgSurface AlphaClip(bool on) { IsAlphaClip = on; return this; }

        public SgSurface TwoSided(bool on) { IsTwoSided = on; return this; }

        public SgSurface ZTest(SgZTest test) { DepthTest = test; return this; }

        public SgSurface ZWrite(SgZWrite write) { DepthWrite = write; return this; }

        public SgSurface CastShadows(bool on) { IsCastShadows = on; return this; }

        public SgSurface ReceiveShadows(bool on) { IsReceiveShadows = on; return this; }

        /// <summary>Activa "Support VFX Graph" (UniversalTarget.m_SupportVFX): el grafo se puede usar como salida de un VFX.</summary>
        public SgSurface SupportVfxGraph(bool on) { IsSupportVfx = on; return this; }

        /// <summary>
        /// PED-W25-01 (WP-25b): activa "Allow Material Override" (UniversalTarget.m_AllowMaterialOverride, URP 14 y 17). El
        /// shader generado expone en el material <c>_Surface</c>, <c>_Blend</c>, <c>_AlphaClip</c>, <c>_Cull</c>,
        /// <c>_ZWrite</c>, <c>_SrcBlend</c>/<c>_DstBlend</c> y los keywords <c>_SURFACE_TYPE_TRANSPARENT</c>/<c>_ALPHATEST_ON</c>:
        /// el material puede pasar de opaco a transparente sin cambiar de shader (lo que hace
        /// <c>TransparenciaDeOclusores</c> del juego). Con la opción, URP activa siempre los bloques Alpha y
        /// AlphaClipThreshold; lo que el target diga (Opaque, AlphaClip, TwoSided) queda como valor por defecto del material.
        /// </summary>
        public SgSurface AllowMaterialOverride(bool on) { IsAllowMaterialOverride = on; return this; }

        /// <summary>
        /// Sólo Unlit, URP 17 (Unity 6): opción "Default Decal Blending" del subtarget. Encendida (el valor del paquete), el
        /// color recibe las calcomanías DBuffer. Sin llamar, queda el valor del paquete. En URP 14 (Unity 2022) la opción no
        /// existe: el Unlit siempre las aplica y esto no hace nada (<see cref="SgCompat.ApplyUnlitOptions"/>).
        /// </summary>
        public SgSurface DefaultDecalBlending(bool on) { UnlitDecalBlending = on; return this; }

        /// <summary>
        /// Sólo Unlit, URP 17 (Unity 6): opción "Default SSAO" del subtarget. Encendida (el valor del paquete), el color de lo
        /// opaco se multiplica por el SSAO. Sin llamar, queda el valor del paquete. En URP 14 (Unity 2022) la opción no
        /// existe: el Unlit opaco siempre lo aplica y esto no hace nada (<see cref="SgCompat.ApplyUnlitOptions"/>).
        /// </summary>
        public SgSurface DefaultSsao(bool on) { UnlitSsao = on; return this; }

        internal string Describe()
        {
            return (IsTransparent ? "Transparente " + BlendMode : "Opaco")
                + (IsAlphaClip ? ", AlphaClip" : "")
                + (IsTwoSided ? ", DosCaras" : "")
                + ", ZTest " + DepthTest + ", ZWrite " + DepthWrite
                + (IsCastShadows ? "" : ", SinSombras")
                + (IsSupportVfx ? ", VFX" : "")
                + (IsAllowMaterialOverride ? ", OverrideMaterial" : "");
        }
    }
}
