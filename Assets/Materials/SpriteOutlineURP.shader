
Shader "Custom/URP/SpriteOutline"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)

        [HDR] _OutlineColor ("Outline Color", Color) = (0,0,0,1)
        _OutlineSize ("Outline Size (Pixels)", Range(0,10)) = 1
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "CanUseSpriteAtlas" = "True"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            Name "SpriteOutline"

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                half4 _Color;
                half4 _OutlineColor;
                float _OutlineSize;
            CBUFFER_END

            float4 _MainTex_TexelSize;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;

                // Expand mesh geometry
                float2 center = float2(0, 0);

                float2 direction = normalize(input.positionOS.xy - center);

                float2 expansion =
                    direction *
                    _OutlineSize *
                    _MainTex_TexelSize.xy *
                    float2(
                        1.0 / _MainTex_ST.x,
                        1.0 / _MainTex_ST.y
                    );

                input.positionOS.xy += expansion;

                output.positionHCS =
                    TransformObjectToHClip(input.positionOS.xyz);

                output.uv = TRANSFORM_TEX(input.uv, _MainTex);

                output.color = input.color * _Color;

                return output;
            }

            half SampleAlpha(float2 uv)
            {
                return SAMPLE_TEXTURE2D(
                    _MainTex,
                    sampler_MainTex,
                    uv
                ).a;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half4 sprite = SAMPLE_TEXTURE2D(
                    _MainTex,
                    sampler_MainTex,
                    input.uv
                );

                sprite *= input.color;

                float2 offset =
                    _MainTex_TexelSize.xy * _OutlineSize;

                half surroundingAlpha = 0;

                surroundingAlpha = max(surroundingAlpha,
                    SampleAlpha(input.uv + float2(offset.x, 0)));

                surroundingAlpha = max(surroundingAlpha,
                    SampleAlpha(input.uv + float2(-offset.x, 0)));

                surroundingAlpha = max(surroundingAlpha,
                    SampleAlpha(input.uv + float2(0, offset.y)));

                surroundingAlpha = max(surroundingAlpha,
                    SampleAlpha(input.uv + float2(0, -offset.y)));

                surroundingAlpha = max(surroundingAlpha,
                    SampleAlpha(input.uv + float2(offset.x, offset.y)));

                surroundingAlpha = max(surroundingAlpha,
                    SampleAlpha(input.uv + float2(-offset.x, offset.y)));

                surroundingAlpha = max(surroundingAlpha,
                    SampleAlpha(input.uv + float2(offset.x, -offset.y)));

                surroundingAlpha = max(surroundingAlpha,
                    SampleAlpha(input.uv + float2(-offset.x, -offset.y)));

                half outlineAlpha =
                    surroundingAlpha *
                    _OutlineColor.a *
                    (1.0 - sprite.a);

                half finalAlpha = sprite.a + outlineAlpha;

                half3 finalColor = 0;

                if (finalAlpha > 0.0001)
                {
                    finalColor =
                        (sprite.rgb * sprite.a +
                        _OutlineColor.rgb * outlineAlpha)
                        / finalAlpha;
                }

                return half4(finalColor, finalAlpha);
            }

            ENDHLSL
        }
    }
}
