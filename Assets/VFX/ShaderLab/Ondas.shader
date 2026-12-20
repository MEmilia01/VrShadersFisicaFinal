Shader "Custom/prueba"
{
    Properties
    {
        _Amplitud("Amplitud local onda", float) = 0.5
        _Velocidad("Velocidad local onda", float) = 1
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Cull Off
            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _Amplitud;
                float _Velocidad;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float pulse: TEXCOORD0;
                float intensidad : TEXCOORD1;
            };


            Varyings vert(Attributes IN)
            {
                UNITY_SETUP_INSTANCE_ID(IN);
                Varyings OUT;
                float3 posicionOS = IN.positionOS.xyz;

                float2 desdeCentro = abs(IN.uv * 2 - 1);
                float intensidad = 1.0 - smoothstep(0.0, 1.0,max(desdeCentro.x, desdeCentro.y));
                float pulso = sin(posicionOS.x * 400 + posicionOS.y * 400 + _Time.y * _Velocidad);
                posicionOS.z += pulso * intensidad * _Amplitud;

                OUT.positionHCS = TransformObjectToHClip(posicionOS);
                OUT.pulse = (pulso*0.5 + 0.5);
                OUT.intensidad = intensidad;
                return OUT;
            }

            float4 frag(Varyings IN) : SV_Target
            {
                return float4(IN.pulse, 0, 1, 1)* IN.intensidad;
            }
            ENDHLSL
        }
    }
}
