Shader "Unlit/MaskedShader"
{
    Properties {
        _MainTex ("Base (RGB)", 2D) = "white" {}
        _AlphaTex ("Alpha (Mask)", 2D) = "white" {}
    }
    SubShader {
        Tags {"Queue"="Transparent"}
        Blend SrcAlpha OneMinusSrcAlpha
        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            sampler2D _MainTex;
            sampler2D _AlphaTex;

            struct appdata_t {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };
            struct v2f {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            v2f vert (appdata_t v) {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target {
                float4 color = tex2D(_MainTex, i.uv);
                float mask = tex2D(_AlphaTex, i.uv).r;
                color.a = mask;
                return color;
            }
            ENDCG
        }
    }
}