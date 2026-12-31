// Fase 4 (desgaste): manchas de hollin sobre la MISMA malla de la pieza dañada (se dibuja una segunda vez), asi quedan pegadas a la
// superficie sin leer la malla. Ruido en espacio del objeto: no se corren al moverse. _Cantidad sube con el daño. Vive en Resources/
// para entrar en la build.
Shader "SP/Hollin"
{
    Properties
    {
        _BaseColor ("Color", Color) = (0.13, 0.085, 0.055, 0.9)
        _Cantidad ("Cantidad", Range(0, 1)) = 0.5
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-80" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "Hollin"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest LEqual
            Offset -1, -2

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half _Cantidad;
            CBUFFER_END

            struct Attributes { float4 posOS : POSITION; };
            struct Varyings { float4 posCS : SV_POSITION; float3 p : TEXCOORD0; float fog : TEXCOORD1; };

            Varyings vert(Attributes v)
            {
                Varyings o;
                o.posCS = TransformObjectToHClip(v.posOS.xyz);
                float4x4 m = GetObjectToWorldMatrix();
                float3 escala = float3(length(float3(m._m00, m._m10, m._m20)), length(float3(m._m01, m._m11, m._m21)), length(float3(m._m02, m._m12, m._m22)));
                o.p = v.posOS.xyz * escala;
                o.fog = ComputeFogFactor(o.posCS.z);
                return o;
            }

            float Azar(float3 p)
            {
                p = frac(p * 0.3183099 + 0.1) * 17.0;
                return frac(p.x * p.y * p.z * (p.x + p.y + p.z));
            }

            float Ruido(float3 x)
            {
                float3 i = floor(x), f = frac(x);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(lerp(Azar(i), Azar(i + float3(1, 0, 0)), f.x), lerp(Azar(i + float3(0, 1, 0)), Azar(i + float3(1, 1, 0)), f.x), f.y),
                            lerp(lerp(Azar(i + float3(0, 0, 1)), Azar(i + float3(1, 0, 1)), f.x), lerp(Azar(i + float3(0, 1, 1)), Azar(i + float3(1, 1, 1)), f.x), f.y), f.z);
            }

            half4 frag(Varyings i) : SV_Target
            {
                float n = Ruido(i.p * 2.3 + 7.3) * 0.68 + Ruido(i.p * 6.5) * 0.32;
                float borde = lerp(0.74, 0.40, _Cantidad);
                half a = smoothstep(borde, borde + 0.07, n) * _BaseColor.a;
                clip(a - 0.02);
                return half4(MixFog(_BaseColor.rgb, i.fog), a);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
