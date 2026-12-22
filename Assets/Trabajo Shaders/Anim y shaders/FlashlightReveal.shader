Shader "VRPractica/FlashlightReveal"
{
    Properties
    {
        _HiddenTex ("Texto oculto (usa el canal alfa)", 2D) = "white" {}
        [HDR] _HiddenColor ("Color del texto", Color) = (0.4, 1, 0.8, 1)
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
            CBUFFER_END

            // Globales enviadas por FlashlightController
            float4 _FlashlightPos;   // xyz = posición, w = alcance
            float4 _FlashlightDir;   // xyz = dirección, w = encendida (0/1)
            float4 _FlashlightCone;  // x = cos(ángulo exterior), y = cos(ángulo interior)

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
                float3 toPixel = i.positionWS - _FlashlightPos.xyz;
                float dist = length(toPixel);
                float3 dir = toPixel / max(dist, 0.0001);

                // Máscara del cono con borde suave
                float cosAngle = dot(dir, _FlashlightDir.xyz);
                float cone = smoothstep(_FlashlightCone.x, _FlashlightCone.y, cosAngle);

                // Caída con la distancia
                float falloff = 1.0 - saturate(dist / max(_FlashlightPos.w, 0.001));
                falloff *= falloff;

                float reveal = cone * falloff * _FlashlightDir.w;

                half textMask = SAMPLE_TEXTURE2D(_HiddenTex, sampler_HiddenTex, i.uv).a;

                return half4(_HiddenColor.rgb, textMask * reveal * _HiddenColor.a);
            }
            ENDHLSL
        }
    }
}