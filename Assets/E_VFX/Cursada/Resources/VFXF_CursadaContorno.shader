// VFXFinal · cursada (CU-05) · borde de la máscara del contorno sobre la pantalla (port de VFX_PP_OutLine_Camera_PostProcesado)
Shader "VFXF/Cursada/Contorno"
{
    Properties
    {
        _MaskTex ("Mascara", 2D) = "black" {}
        _Thickness ("Grosor (fraccion del alto)", Float) = 0.004
        _PulseHz ("Pulso (Hz)", Float) = 2
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent+100" "RenderType" = "Transparent" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest Always
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MaskTex);
            SAMPLER(sampler_MaskTex);
            float _Thickness;
            float _PulseHz;

            float4 Vert(uint id : SV_VertexID) : SV_POSITION
            {
                return GetFullScreenTriangleVertexPosition(id);
            }

            float4 Frag(float4 positionCS : SV_POSITION) : SV_Target
            {
                float2 uv = GetNormalizedScreenSpaceUV(positionCS);
                float pulse = 1.0 + 0.5 * sin(_Time.y * _PulseHz * 6.2831853);
                float2 reach = float2(_ScreenParams.y / _ScreenParams.x, 1.0) * _Thickness * pulse;
                float3 center = SAMPLE_TEXTURE2D(_MaskTex, sampler_MaskTex, uv).rgb;
                float3 around = 0;
                for (int i = 0; i < 8; i++)
                {
                    float a = i * 0.78539816;
                    float2 offset = float2(cos(a), sin(a)) * reach;
                    around = max(around, SAMPLE_TEXTURE2D(_MaskTex, sampler_MaskTex, uv + offset).rgb);
                }

                float inside = saturate(max(center.r, max(center.g, center.b)) * 4.0);
                float outside = saturate(max(around.r, max(around.g, around.b)) * 4.0);
                float edge = outside * (1.0 - inside);
                return float4(edge > 0.01 ? around : center, saturate(edge + inside * 0.12));
            }
            ENDHLSL
        }
    }
}
