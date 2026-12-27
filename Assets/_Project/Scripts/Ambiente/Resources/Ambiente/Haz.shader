// Haz del reflector y marcas de aviso: aditivo, se apaga hacia la punta (uv.y = 1) y en los bordes.
Shader "StrategicPoint/Ambiente/Haz"
{
    Properties { _Color ("Color", Color) = (1,0.95,0.7,0.25) }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Blend SrcAlpha One ZWrite Off Cull Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float4 _Color;
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            v2f vert (appdata_base v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.texcoord.xy; return o; }
            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 c = _Color;
                c.a *= (1 - i.uv.y * 0.85) * (0.85 + 0.15 * sin(i.uv.x * 75 + _Time.y * 6));
                return c;
            }
            ENDCG
        }
    }
}
