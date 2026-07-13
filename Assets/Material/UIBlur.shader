Shader "Custom/UIBlur"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint Color", Color) = (0, 0, 0, 0.7)
        _BlurSize ("Blur Size", Range(0, 10)) = 2.0
    }
    SubShader
    {
        Tags
        { 
            "Queue"="Transparent" 
            "IgnoreProjector"="True" 
            "RenderType"="Transparent" 
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        GrabPass { "_BackgroundTexture" }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex   : POSITION;
                float4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex   : SV_POSITION;
                fixed4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
                float4 grabPos  : TEXCOORD1;
            };

            sampler2D _MainTex;
            fixed4 _Color;
            sampler2D _BackgroundTexture;
            float _BlurSize;

            v2f vert(appdata_t IN)
            {
                v2f OUT;
                OUT.vertex = UnityObjectToClipPos(IN.vertex);
                OUT.texcoord = IN.texcoord;
                OUT.color = IN.color * _Color;
                OUT.grabPos = ComputeGrabScreenPos(OUT.vertex);
                return OUT;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                float2 uv = IN.grabPos.xy / IN.grabPos.w;
                // Memperbesar jarak multiplier agar blur lebih menyebar luas
                float d = _BlurSize * 0.008; 
                
                // Box Blur dengan bobot
                fixed4 sum = tex2D(_BackgroundTexture, uv) * 4.0;
                
                sum += tex2D(_BackgroundTexture, uv + float2(d, d));
                sum += tex2D(_BackgroundTexture, uv + float2(d, -d));
                sum += tex2D(_BackgroundTexture, uv + float2(-d, d));
                sum += tex2D(_BackgroundTexture, uv + float2(-d, -d));
                
                sum += tex2D(_BackgroundTexture, uv + float2(d * 2.0, 0));
                sum += tex2D(_BackgroundTexture, uv + float2(-d * 2.0, 0));
                sum += tex2D(_BackgroundTexture, uv + float2(0, d * 2.0));
                sum += tex2D(_BackgroundTexture, uv + float2(0, -d * 2.0));
                
                sum /= 12.0;

                // Terapkan warna gelap (Tint) menggunakan lerp berdasarkan nilai Alpha (A)
                // Jika Alpha 150/255 (0.5), maka warna akan 50% blur asli dan 50% warna Tint
                sum.rgb = lerp(sum.rgb, IN.color.rgb, IN.color.a);
                
                // Kembalikan alpha 1.0 agar solid menutupi background di belakangnya
                return fixed4(sum.rgb, 1.0);
            }
            ENDCG
        }
    }
}
