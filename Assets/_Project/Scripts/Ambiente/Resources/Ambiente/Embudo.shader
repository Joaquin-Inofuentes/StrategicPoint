// Embudo de tornado y cortinas de viento: ruido que gira y sube, con bordes deshechos. Transparente, sin luces.
Shader "StrategicPoint/Ambiente/Embudo"
{
    Properties { _Color ("Color", Color) = (0.45,0.42,0.38,0.8) _Giro ("Giro", Float) = 0.9 _Ondeo ("Ondeo", Float) = 0.8 }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "UnityCG.cginc"
            float4 _Color; float _Giro, _Ondeo;
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; UNITY_FOG_COORDS(1) };
            v2f vert (appdata_base v)
            {
                v2f o;
                float h = v.texcoord.y;
                v.vertex.x += sin(_Time.y * 2.1 + h * 5.0) * _Ondeo * h;
                v.vertex.z += cos(_Time.y * 1.7 + h * 4.0) * _Ondeo * h;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy;
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }
            float azar (float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
            float ruido (float2 p, float ancho)
            {
                float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f);
                float x0 = fmod(i.x + ancho * 16, ancho), x1 = fmod(i.x + 1 + ancho * 16, ancho);
                return lerp(lerp(azar(float2(x0, i.y)), azar(float2(x1, i.y)), f.x), lerp(azar(float2(x0, i.y + 1)), azar(float2(x1, i.y + 1)), f.x), f.y);
            }
            fixed4 frag (v2f i) : SV_Target
            {
                float u = i.uv.x + i.uv.y * 1.3 - _Time.y * _Giro;
                float n = ruido(float2(u * 8, i.uv.y * 9 - _Time.y * 1.5), 8) * 0.65 + ruido(float2(u * 24, i.uv.y * 26 - _Time.y * 3), 24) * 0.35;
                fixed4 c = _Color;
                c.rgb *= 0.65 + n * 0.75;
                c.a *= smoothstep(0.22, 0.62, n) * smoothstep(0.0, 0.04, i.uv.y) * (1 - smoothstep(0.72, 1.0, i.uv.y));
                UNITY_APPLY_FOG(i.fogCoord, c);
                return c;
            }
            ENDCG
        }
    }
}
