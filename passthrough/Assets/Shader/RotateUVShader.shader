Shader "Custom/RotateUVShader"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Rotation ("Rotation", Float) = 0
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
            float _Rotation;

            v2f vert (appdata v)
            {
                v2f o;
                float cosR = cos(_Rotation);
                float sinR = sin(_Rotation);
                float2 uvCentered = v.uv - 0.5;

                float2 rotatedUV = float2(
                    uvCentered.x * cosR - uvCentered.y * sinR,
                    uvCentered.x * sinR + uvCentered.y * cosR
                );

                o.uv = rotatedUV + 0.5;
                o.vertex = UnityObjectToClipPos(v.vertex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                return tex2D(_MainTex, i.uv);
            }
            ENDCG
        }
    }
}
