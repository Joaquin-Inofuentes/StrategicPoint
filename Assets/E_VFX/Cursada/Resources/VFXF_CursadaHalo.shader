// VFXFinal · cursada (CU-04) · halo aditivo de las luces del patrullero (nunca negro: suma luz)
Shader "VFXF/Cursada/Halo"
{
    Properties
    {
        [HDR] _Color ("Color", Color) = (1, 0.05, 0.05, 1)
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent+10" "RenderType" = "Transparent" }
        Pass
        {
            Blend One One
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            float4 _Color;

            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }

            float4 Frag(Varyings input) : SV_Target
            {
                float d = saturate(1.0 - length(input.uv - 0.5) * 2.0);
                float glow = d * d + pow(d, 8.0) * 2.0;
                return float4(_Color.rgb * glow, 1.0);
            }
            ENDHLSL
        }
    }
}
