// Huellas de oruga y rodadas (CB-01/CB-02). Suelo removido que recibe la misma luz que el terreno (ambiente, luna y focos):
// el surco queda hundido, el filo de cada eslabon y la tierra levantada agarran la luz y lo humedo brilla. Un piso minimo de
// claridad hace que se lean de noche sin brillar como pintura. El desvanecido sale de la hora de nacimiento de cada tramo.
// Vive en Resources/ para que entre en la build (se crea en runtime: SP.Efectos.MallaDeHuellas).
Shader "SP/CintaDeSuelo"
{
    Properties
    {
        _MainTex ("Atlas (R relieve, A forma)", 2D) = "white" {}
        _Hora ("Hora de la cinta", Float) = 0
        _VidaPlena ("Segundos a pleno", Float) = 90
        _Desvanecido ("Segundos de desvanecido", Float) = 30
        _Fuerza ("Intensidad del panel", Range(0, 1)) = 1
        _Minimo ("Claridad minima de noche", Range(0, 1)) = 0.22
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-60" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Huella"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            Offset -1, -1

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float _Hora;
                float _VidaPlena;
                float _Desvanecido;
                half _Fuerza;
                half _Minimo;
            CBUFFER_END

            struct Attributes { float4 posOS : POSITION; float3 nOS : NORMAL; half4 color : COLOR; float2 uv : TEXCOORD0; float2 dato : TEXCOORD1; };
            struct Varyings
            {
                float4 posCS : SV_POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
                float2 dato : TEXCOORD1;
                float3 posWS : TEXCOORD2;
                float3 nWS : TEXCOORD3;
                float niebla : TEXCOORD4;
            };

            Varyings vert(Attributes v)
            {
                Varyings o;
                o.posWS = TransformObjectToWorld(v.posOS.xyz);
                o.posCS = TransformWorldToHClip(o.posWS);
                o.nWS = TransformObjectToWorldNormal(v.nOS);
                o.color = v.color;
            #ifndef UNITY_COLORSPACE_GAMMA
                o.color.rgb = SRGBToLinear(o.color.rgb);
            #endif
                o.uv = v.uv;
                o.dato = v.dato;
                o.niebla = ComputeFogFactor(o.posCS.z);
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                half4 t = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv);
                float edad = _Hora - i.dato.x;
                half vida = saturate((_VidaPlena + _Desvanecido - edad) / max(_Desvanecido, 0.01));
                half alfa = t.a * i.color.a * vida * _Fuerza;
                clip(alfa - 0.01);

                half relieve = t.r;
                half humedad = i.dato.y;
                // Surco: el mismo suelo, mas oscuro. Filo y borde levantado: mas claro que el suelo.
                half3 albedo = i.color.rgb * lerp(0.12, 2.3, relieve * relieve);

                float3 n = normalize(i.nWS);
                Light sol = GetMainLight();
                half3 luz = SampleSH(n) + sol.color * (saturate(dot(n, sol.direction)) * 0.9 + 0.1);
                float3 v = normalize(GetCameraPositionWS() - i.posWS);
                half3 brillo = sol.color * pow(saturate(dot(n, normalize(sol.direction + v))), 24.0);

            #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData = (InputData)0;
                inputData.positionWS = i.posWS;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.posCS);
                uint cuantas = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(cuantas)
                    Light foco = GetAdditionalLight(lightIndex, i.posWS);
                    half3 llega = foco.color * (foco.distanceAttenuation * foco.shadowAttenuation);
                    luz += llega * saturate(dot(n, foco.direction));
                    brillo += llega * pow(saturate(dot(n, normalize(foco.direction + v))), 24.0);
                LIGHT_LOOP_END
            #endif

                half3 col = albedo * (luz + _Minimo);
                // Lo humedo refleja: brillo de la luz y un velo de cielo en el fondo del surco, mas fuerte mirando rasante.
                half rasante = pow(1.0 - saturate(dot(n, v)), 3.0);
                col += humedad * (1.0 - relieve) * (brillo * 0.35 + half3(0.012, 0.017, 0.026) * (0.4 + rasante * 3.0));
                col = MixFog(col, i.niebla);
                return half4(col, saturate(alfa));
            }
            ENDHLSL
        }
    }
    Fallback Off
}
