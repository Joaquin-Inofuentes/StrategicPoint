// Suma (máximo) la máscara del cuadro a la acumulada: las huellas quedan en la nieve en vez de seguir al que camina.
Shader "Hidden/VFXF/CursadaHuellas"
{
    Properties { _MainTex ("Máscara del cuadro", 2D) = "black" {} }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            Blend One One
            BlendOp Max
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            fixed4 frag(v2f_img i) : SV_Target { return tex2D(_MainTex, i.uv); }
            ENDCG
        }
    }
}
