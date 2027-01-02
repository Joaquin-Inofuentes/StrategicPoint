// Material de obra del RTS: franjas de peligro, rejilla calada (se ve por dentro) y una linea de luz que sube. Opaco con recorte:
// anda igual en WebGL2. Vive en Resources/ para que entre en la build.
Shader "SP/Obra"
{
    Properties
    {
        _Base ("Color", Color) = (0.95, 0.62, 0.12, 1)
        _Franja ("Franja", Color) = (0.16, 0.14, 0.12, 1)
        _Luz ("Linea de luz", Color) = (1, 0.92, 0.5, 1)
    }
    SubShader
    {
        Tags { "RenderType" = "TransparentCutout" "Queue" = "AlphaTest" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "Obra"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Base;
                half4 _Franja;
                half4 _Luz;
            CBUFFER_END

            struct Attributes { float4 posOS : POSITION; float3 nOS : NORMAL; };
            struct Varyings { float4 posCS : SV_POSITION; float3 posWS : TEXCOORD0; float3 nWS : TEXCOORD1; };

            Varyings vert(Attributes v)
            {
                Varyings o;
                o.posWS = TransformObjectToWorld(v.posOS.xyz);
                o.posCS = TransformWorldToHClip(o.posWS);
                o.nWS = TransformObjectToWorldNormal(v.nOS);
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                float3 p = i.posWS;
                float franja = step(0.5, frac((p.x + p.y + p.z) * 0.9));
                float3 celda = abs(frac(p * 1.6) - 0.5);
                // Dentro de la celda (lejos de las vigas) las franjas oscuras quedan huecas.
                float viga = step(0.36, max(celda.y, max(celda.x, celda.z)));
                clip(viga + (1.0 - franja) - 0.5);
                half3 col = lerp(_Base.rgb, _Franja.rgb, franja);
                Light sol = GetMainLight();
                col *= 0.45 + 0.55 * abs(dot(normalize(i.nWS), sol.direction));
                float linea = 1.0 - saturate(abs(frac(p.y * 0.45 - _Time.y * 0.6) - 0.5) * 14.0);
                col += _Luz.rgb * linea;
                return half4(col, 1);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
