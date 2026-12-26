// CB-29: frente lejano (URP, sin luz y SIN niebla: esta en el horizonte). _Modo 0 = resplandor redondo (tambien las
// trazadoras, con color de particula); 1 = columna de humo que se ensancha y sube. Sin compute ni texturas.
Shader "SP/Horizonte"
{
    Properties
    {
        _BaseColor ("Color", Color) = (1, 0.5, 0.15, 0.4)
        _Modo ("Modo", Float) = 0
        _Semilla ("Semilla", Float) = 0
        [HideInInspector] _DstBlend ("Mezcla", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-90" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "Horizonte"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha [_DstBlend]
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float _Modo;
                float _Semilla;
                float _DstBlend;
            CBUFFER_END

            struct Attributes { float4 posOS : POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; };
            struct Varyings { float4 posCS : SV_POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; };

            Varyings vert(Attributes v)
            {
                Varyings o;
                o.posCS = TransformObjectToHClip(v.posOS.xyz);
                o.uv = v.uv;
                o.color = v.color;
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                half a;
                if (_Modo < 0.5)
                {
                    float2 d = (i.uv - 0.5) * 2.0;
                    a = pow(saturate(1.0 - length(d)), 1.6);
                }
                else
                {
                    float v = i.uv.y;
                    float t = _Time.y * 0.12;
                    float onda = sin(v * 9.0 - t * 7.0 + _Semilla) * 0.06 + sin(v * 23.0 - t * 13.0) * 0.03;
                    float x = i.uv.x - 0.5 - onda - v * v * 0.18;
                    float ancho = 0.07 + v * 0.22 + sin(v * 31.0 - t * 17.0 + _Semilla) * 0.025;
                    a = saturate(1.0 - abs(x) / ancho) * saturate(v * 8.0) * saturate((1.0 - v) * 1.8);
                    a = saturate(a * 1.6);
                }
                half4 c = _BaseColor * i.color;
                c.a *= a;
                return c;
            }
            ENDHLSL
        }
    }
    Fallback Off
}
