Shader "Hidden/URP/RadialTunnelBlur"
{
    Properties
    {
        _MainTex       ("Texture", 2D) = "white" {}
        _BlurStrength  ("Blur Strength", Range(0, 5)) = 1.0
        _InnerRadius   ("Inner Radius", Range(0, 1)) = 0.2
        _OuterRadius   ("Outer Radius", Range(0, 1)) = 0.6
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Overlay" }
        ZTest Always Cull Off ZWrite Off

        Pass
        {
            Name "RadialTunnelBlur"

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            float4 _MainTex_TexelSize;
            float _BlurStrength;
            float _InnerRadius;
            float _OuterRadius;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv          : TEXCOORD0;
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = IN.uv;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float2 uv = IN.uv;
                float2 center = float2(0.5, 0.5);
                float dist = distance(uv, center);
                float vignette = saturate((dist - _InnerRadius) / (_OuterRadius - _InnerRadius));

                // Sharp (unblurred) color
                float4 sharpColor = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv);

                // Blurred color (9-tap blur)
                float2 texelOffset = _MainTex_TexelSize.xy * _BlurStrength;
                float4 blurColor = float4(0,0,0,0);
                float weight = 1.0 / 9.0;

                blurColor += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv) * weight;
                blurColor += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + texelOffset) * weight;
                blurColor += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv - texelOffset) * weight;
                blurColor += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + float2(texelOffset.x, -texelOffset.y)) * weight;
                blurColor += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + float2(-texelOffset.x, texelOffset.y)) * weight;
                blurColor += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + texelOffset * 2.0) * weight;
                blurColor += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv - texelOffset * 2.0) * weight;
                blurColor += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + float2(texelOffset.x * 2.0, -texelOffset.y * 2.0)) * weight;
                blurColor += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + float2(-texelOffset.x * 2.0, texelOffset.y * 2.0)) * weight;

                // Blend: sharp in center, blurred in outer
                return lerp(sharpColor, blurColor, vignette);
            }

            ENDHLSL
        }
    }
}
