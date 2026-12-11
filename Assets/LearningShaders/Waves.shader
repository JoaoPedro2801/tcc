//#5

Shader "CustomShaders/Waves"
{
    Properties
    {
        _BaseColor("Base Color", Color) = (1, 1, 1, 1)
        _BaseTexture("Base Texture", 2D) = "White" {}
        [Enum(UnityEngine.Rendering.BlendMode)] _SrcBlend("Source Blend Mode", Integer) = 5
        [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend("Destination Blend Mode", Integer) = 10

        _Amplitude("Amplitude", Range(0.0, 1.0)) = 0.25
        _WaveSpeed("Wave Speed", Range(0.0, 10.0)) = 1.0
        _WaveFrequency("Wave Frequency", float) = 0.0
        _Direction("Direction", Vector) = (0, 0, 0)
    }
    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
        }

        Pass
        {
            Blend [_SrcBlend] [_DstBlend]

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial) // Otimization - less draw calls
            float4 _BaseColor;
            float4 _BaseTexture_ST;
            float _Amplitude;
            float _WaveSpeed;
            float _WaveFrequency;
            float4 _Direction;
            CBUFFER_END

            TEXTURE2D(  _BaseTexture);
            SAMPLER(sampler_BaseTexture);

            struct appdata
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            v2f vert(appdata v)
            {
                v2f o = (v2f)0;
                
                // Get the vertex position in world space
                float3 positionWS = TransformObjectToWorld(v.positionOS.xyz);

                float waveHeight = sin(_WaveFrequency * dot(positionWS, _Direction) + _WaveSpeed * _Time.y) * _Amplitude;
                float3 newPositionWS = float3(positionWS.x, positionWS.y + waveHeight, positionWS.z);
                o.positionCS = TransformWorldToHClip(newPositionWS);

                o.uv = TRANSFORM_TEX(v.uv, _BaseTexture);
                return o;
            }

            float4 frag(v2f i) : SV_TARGET
            {
                float4 textureColor = SAMPLE_TEXTURE2D(_BaseTexture, sampler_BaseTexture, i.uv);
                return textureColor * _BaseColor;
            }

            ENDHLSL
        }
    }
}