Shader "VRPractica/FlashlightReveal"
{
    Properties
    {
        _HiddenTex ("Texto oculto (usa el canal alfa)", 2D) = "white" {}
        [HDR] _HiddenColor ("Color de las letras", Color) = (1, 1, 1, 1)
        [HDR] _GlowColor ("Color del brillo (detrás)", Color) = (0.3, 1, 0.8, 0.8)
        _GlowSize ("Tamaño del brillo (UV)", Range(0.0, 0.05)) = 0.015
        _GlowStrength ("Fuerza del brillo", Range(0, 5)) = 2.5
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
        }

        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }

            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            Offset -1, -1

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_HiddenTex);
            SAMPLER(sampler_HiddenTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _HiddenTex_ST;
                half4 _HiddenColor;
                half4 _GlowColor;
                float _GlowSize;
                float _GlowStrength;
            CBUFFER_END

            // Globales enviadas por FlashlightController
            float4 _FlashlightPos;   // xyz = posición, w = alcance
            float4 _FlashlightDir;   // xyz = dirección, w = encendida (0/1)
            float4 _FlashlightCone;  // x = cos(ángulo exterior), y = cos(ángulo interior)

            static const float2 kDirs[8] =
            {
                float2(1, 0), float2(-1, 0), float2(0, 1), float2(0, -1),
                float2(0.7, 0.7), float2(-0.7, 0.7), float2(0.7, -0.7), float2(-0.7, -0.7)
            };

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
            };

            Varyings vert(Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.uv = TRANSFORM_TEX(v.uv, _HiddenTex);
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                // Máscara del cono de la linterna
                float3 toPixel = i.positionWS - _FlashlightPos.xyz;
                float dist = length(toPixel);
                float3 dir = toPixel / max(dist, 0.0001);

                float cone = smoothstep(_FlashlightCone.x, _FlashlightCone.y, dot(dir, _FlashlightDir.xyz));
                float falloff = 1.0 - saturate(dist / max(_FlashlightPos.w, 0.001));
                falloff *= falloff;

                float reveal = cone * falloff * _FlashlightDir.w;

                // Letras
                half letters = SAMPLE_TEXTURE2D(_HiddenTex, sampler_HiddenTex, i.uv).a;

                // Brillo: media del alfa en dos anillos alrededor del píxel
                half halo = 0;
                [unroll]
                for (int k = 0; k < 8; k++)
                {
                    halo += SAMPLE_TEXTURE2D(_HiddenTex, sampler_HiddenTex, i.uv + kDirs[k] * _GlowSize).a;
                    halo += SAMPLE_TEXTURE2D(_HiddenTex, sampler_HiddenTex, i.uv + kDirs[k] * _GlowSize * 2.0).a;
                }
                halo = saturate(halo / 16.0 * _GlowStrength);

                // Capas: brillo al fondo, letras encima
                half3 color = lerp(_GlowColor.rgb, _HiddenColor.rgb, letters);
                half alpha = saturate(letters * _HiddenColor.a + halo * _GlowColor.a * (1.0 - letters));

                return half4(color, alpha * reveal);
            }
            ENDHLSL
        }
    }
}