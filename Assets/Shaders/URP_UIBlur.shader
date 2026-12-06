Shader "Custom/URP_UIBlur"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint Color", Color) = (1, 1, 1, 0.25)
        _BlurSize ("Blur Size", Range(0, 15)) = 4.0
    }

    SubShader
    {
        Tags 
        { 
            "Queue"="Transparent" 
            "IgnoreProjector"="True" 
            "RenderType"="Transparent" 
            "RenderPipeline"="UniversalPipeline"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 screenPos : TEXCOORD1;
                float4 color : COLOR;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            TEXTURE2D(_CameraOpaqueTexture);
            SAMPLER(sampler_CameraOpaqueTexture);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float4 _Color;
                float _BlurSize;
            CBUFFER_END

            float4 _CameraOpaqueTexture_TexelSize;

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                output.screenPos = ComputeScreenPos(output.positionCS);
                output.color = input.color * _Color;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                // Получаем экранные UV для Screen Space - Overlay
                float2 screenUV = input.screenPos.xy / input.screenPos.w;
                float2 offset = _CameraOpaqueTexture_TexelSize.xy * _BlurSize;

                // 9-точечное размытие по Гауссу
                half3 blur = half3(0, 0, 0);
                blur += SAMPLE_TEXTURE2D(_CameraOpaqueTexture, sampler_CameraOpaqueTexture, screenUV + float2(-offset.x, -offset.y)).rgb * 1.0;
                blur += SAMPLE_TEXTURE2D(_CameraOpaqueTexture, sampler_CameraOpaqueTexture, screenUV + float2(0, -offset.y)).rgb * 2.0;
                blur += SAMPLE_TEXTURE2D(_CameraOpaqueTexture, sampler_CameraOpaqueTexture, screenUV + float2(offset.x, -offset.y)).rgb * 1.0;
                blur += SAMPLE_TEXTURE2D(_CameraOpaqueTexture, sampler_CameraOpaqueTexture, screenUV + float2(-offset.x, 0)).rgb * 2.0;
                blur += SAMPLE_TEXTURE2D(_CameraOpaqueTexture, sampler_CameraOpaqueTexture, screenUV).rgb * 4.0;
                blur += SAMPLE_TEXTURE2D(_CameraOpaqueTexture, sampler_CameraOpaqueTexture, screenUV + float2(offset.x, 0)).rgb * 2.0;
                blur += SAMPLE_TEXTURE2D(_CameraOpaqueTexture, sampler_CameraOpaqueTexture, screenUV + float2(-offset.x, offset.y)).rgb * 1.0;
                blur += SAMPLE_TEXTURE2D(_CameraOpaqueTexture, sampler_CameraOpaqueTexture, screenUV + float2(0, offset.y)).rgb * 2.0;
                blur += SAMPLE_TEXTURE2D(_CameraOpaqueTexture, sampler_CameraOpaqueTexture, screenUV + float2(offset.x, offset.y)).rgb * 1.0;
                blur /= 16.0;

                // Учитываем форму спрайта панели (например, скруглённые углы)
                half spriteAlpha = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv).a;

                // Смешиваем размытый фон с цветом тинта панели
                half3 finalRGB = lerp(blur, input.color.rgb, input.color.a);
                return half4(finalRGB, spriteAlpha);
            }
            ENDHLSL
        }
    }
}
