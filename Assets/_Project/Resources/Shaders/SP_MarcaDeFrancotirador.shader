// RTS: anillo del francotirador. En el piso, marca que late (_Carga = 1); sobre el apuntado, circulo que se va llenando.
// Vive en Resources/ para que entre en la build (se crea en runtime: SP.Rts.VistaDeFrancotirador).
Shader "SP/MarcaDeFrancotirador"
{
    Properties
    {
        _Color ("Color", Color) = (0.35, 0.9, 1, 0.85)
        _Carga ("Llenado", Range(0, 1)) = 1
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+20" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half _Carga;
            CBUFFER_END

            struct Attributes { float4 posOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 posCS : SV_POSITION; float2 uv : TEXCOORD0; };

            Varyings vert(Attributes v)
            {
                Varyings o;
                o.posCS = TransformObjectToHClip(v.posOS.xyz);
                o.uv = v.uv * 2.0 - 1.0;
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                float r = length(i.uv);
                // Anillo exterior, mira de cuatro marcas y latido suave.
                float anillo = smoothstep(0.62, 0.68, r) * (1.0 - smoothstep(0.92, 0.98, r));
                float mira = step(min(abs(i.uv.x), abs(i.uv.y)), 0.05) * step(0.4, r) * (1.0 - step(0.98, r));
                float angulo = atan2(i.uv.x, i.uv.y) / 6.2831853 + 0.5;
                float lleno = step(angulo, _Carga);
                float latido = 0.85 + 0.15 * sin(_Time.y * 4.0);
                half alfa = _Color.a * saturate(anillo * lerp(0.2, 1.0, lleno) + mira * 0.7) * latido;
                clip(alfa - 0.01);
                return half4(_Color.rgb, alfa);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
