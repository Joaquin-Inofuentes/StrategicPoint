// CB-08: charco (URP, sin luz, translucido). Ondas en anillo por parametros (_Onda0..3 = uv, edad, fuerza), reflejo de
// fogonazos (_Destello) y orilla suave por el alfa del vertice. Sin compute. Vive en Resources/ para entrar en la build.
Shader "SP/Charco"
{
    Properties
    {
        _BaseColor ("Color", Color) = (0.2, 0.27, 0.32, 0.72)
        _ColorReflejo ("Reflejo del cielo", Color) = (0.34, 0.4, 0.5, 1)
        _ColorDestello ("Destello", Color) = (0.95, 0.68, 0.2, 1)
        _Destello ("Fuerza del destello", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-60" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "Charco"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Offset -1, -1
            Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _ColorReflejo;
                half4 _ColorDestello;
                half _Destello;
                float4 _Onda0;
                float4 _Onda1;
                float4 _Onda2;
                float4 _Onda3;
            CBUFFER_END

            struct Attributes { float4 posOS : POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; };
            struct Varyings { float4 posCS : SV_POSITION; float2 uv : TEXCOORD0; float3 posWS : TEXCOORD1; half4 color : COLOR; float fog : TEXCOORD2; };

            Varyings vert(Attributes v)
            {
                Varyings o;
                o.posWS = TransformObjectToWorld(v.posOS.xyz);
                o.posCS = TransformWorldToHClip(o.posWS);
                o.uv = v.uv;
                o.color = v.color;
                o.fog = ComputeFogFactor(o.posCS.z);
                return o;
            }

            // Anillo que se abre desde el punto pisado y se apaga en ~1 s.
            float Onda(float2 uv, float4 o)
            {
                float d = distance(uv, o.xy);
                float frente = o.z * 0.55;
                float banda = saturate(1.0 - abs(d - frente) / 0.07);
                return banda * sin((d - frente) * 90.0) * o.w * saturate(1.0 - o.z / 1.1);
            }

            half4 frag(Varyings i) : SV_Target
            {
                float ondas = Onda(i.uv, _Onda0) + Onda(i.uv, _Onda1) + Onda(i.uv, _Onda2) + Onda(i.uv, _Onda3);
                float3 vista = normalize(GetCameraPositionWS() - i.posWS);
                float fres = pow(1.0 - saturate(vista.y), 3.0);
                float manchas = sin(i.posWS.x * 2.1 + _Time.y * 0.6) * sin(i.posWS.z * 2.7 - _Time.y * 0.45) * 0.5 + 0.5;
                half3 col = lerp(_BaseColor.rgb, _ColorReflejo.rgb, saturate(fres * 0.8 + manchas * 0.18));
                col += ondas * _ColorReflejo.rgb * 0.9;
                col += _ColorDestello.rgb * _Destello * (0.25 + 0.55 * manchas + abs(ondas));
                col = MixFog(col, i.fog);
                half a = saturate(_BaseColor.a + abs(ondas) * 0.3 + _Destello * 0.1) * i.color.a;
                return half4(col, a);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
