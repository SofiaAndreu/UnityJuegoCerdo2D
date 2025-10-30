Shader "Custom/TunnelVision"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Radius ("Radius", Range(0, 1)) = 0.5
        _Softness ("Softness", Range(0, 1)) = 0.1
        _Center ("Center", Vector) = (0.5, 0.5, 0, 0)
    }
    
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float _Radius;
            float _Softness;
            float2 _Center;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // Calcular distancia desde el centro
                float2 uv = i.uv - _Center;
                float distance = length(uv);
                
                // Aplicar efecto de túnel
                float alpha = smoothstep(_Radius, _Radius - _Softness, distance);
                
                // Obtener color original
                fixed4 col = tex2D(_MainTex, i.uv);
                
                // Mezclar con negro según el alpha
                return lerp(fixed4(0,0,0,1), col, alpha);
            }
            ENDCG
        }
    }
}