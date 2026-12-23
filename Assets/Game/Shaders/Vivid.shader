// Flat, saturated colour without lights or shadows. The top of a block shows exactly its colour;
// only the edges are tinted, so that studs and rounded corners stay readable.
Shader "Block Jam/Vivid"
{
    Properties
    {
        [MainColor] _BaseColor ("Color", Color) = (1, 1, 1, 1)
        _ClipPlane ("Clip Plane (normal, distance)", Vector) = (0, 0, 0, 1)
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float4 _ClipPlane;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half3 normalWS : TEXCOORD1;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                // Hides the part of a block that has already gone through its gate.
                clip(_ClipPlane.w - dot(input.positionWS, _ClipPlane.xyz));

                // 1 on flat tops, more on edges facing the top of the screen, less on the front.
                const half3 lightDirection = half3(-0.15, 0.75, 0.55);
                half tone = dot(normalize(input.normalWS), lightDirection) / lightDirection.y;
                half3 color = _BaseColor.rgb * lerp(half3(0.42, 0.40, 0.50), 1.0, saturate(tone));
                color = lerp(color, 1.0, saturate(tone - 1.0) * 1.2);
                return half4(color, 1.0);
            }
            ENDHLSL
        }
    }
}
