// Flat, saturated colour without lights or shadows. The top of a block shows exactly its colour;
// only the edges are tinted, so that studs and rounded corners stay readable.
Shader "Block Jam/Vivid"
{
    Properties
    {
        [MainColor] _BaseColor ("Color", Color) = (1, 1, 1, 1)
        _ClipPlane ("Clip Plane (normal, distance)", Vector) = (0, 0, 0, 1)

        [Toggle] _Ice ("Cracks of Ice", Float) = 0

        // Only the outline of the held block changes these, see BoardView.
        [Toggle] _Flat ("One Color on All Sides", Float) = 0
        [Enum(UnityEngine.Rendering.CompareFunction)] _ZTest ("Depth Test", Float) = 4
        [Toggle] _ZWrite ("Depth Write", Float) = 1
        [Enum(UnityEngine.Rendering.ColorWriteMask)] _ColorMask ("Color Mask", Float) = 15
        [Enum(UnityEngine.Rendering.CompareFunction)] _StencilTest ("Stencil Test", Float) = 8
        [Enum(UnityEngine.Rendering.StencilOp)] _StencilWrite ("Stencil Write", Float) = 0
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            ZTest [_ZTest]
            ZWrite [_ZWrite]
            ColorMask [_ColorMask]
            Stencil
            {
                Ref 1
                Comp [_StencilTest]
                Pass [_StencilWrite]
            }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float4 _ClipPlane;
                half _Flat;
                half _Ice;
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

            float2 RandomPoint(float2 cell)
            {
                return frac(sin(float2(dot(cell, float2(127.1, 311.7)), dot(cell, float2(269.5, 183.3)))) * 43758.5);
            }

            // Splits the surface into random pieces. The piece that a point is in decides how bright it
            // is, and the lines between the pieces are the cracks.
            half3 AddCracks(half3 color, float2 position)
            {
                float2 cell = floor(position);
                float2 nearest = 0;
                float first = 8.0;
                float second = 8.0;
                for (int x = -1; x <= 1; x++)
                {
                    for (int y = -1; y <= 1; y++)
                    {
                        float2 neighbour = cell + float2(x, y);
                        float distance = length(neighbour + RandomPoint(neighbour) - position);
                        if (distance < first)
                        {
                            second = first;
                            first = distance;
                            nearest = neighbour;
                        }
                        else
                        {
                            second = min(second, distance);
                        }
                    }
                }

                half crack = 1.0 - smoothstep(0.02, 0.06, second - first);
                color *= 0.92 + 0.16 * RandomPoint(nearest).x;
                return lerp(color, half3(1, 1, 1), 0.55 * crack);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                // Hides the part of a block that has already gone through its gate.
                clip(_ClipPlane.w - dot(input.positionWS, _ClipPlane.xyz));

                // 1 on flat tops, more on edges facing the top of the screen, less on the front.
                const half3 lightDirection = half3(-0.15, 0.75, 0.55);
                half tone = lerp(dot(normalize(input.normalWS), lightDirection) / lightDirection.y, 1.0, _Flat);
                half3 surface = _BaseColor.rgb;
                if (_Ice > 0.5)
                {
                    // Every object has its own cracks, so that two frozen neighbours do not look like one.
                    float3 origin = TransformObjectToWorld(float3(0, 0, 0));
                    surface = AddCracks(surface, input.positionWS.xz * 1.1 + origin.xz * 5.3);

                    // Light blue hides the edges, so they get darker than on other colours.
                    surface *= lerp(0.65, 1.0, saturate(normalize(input.normalWS).y));
                }

                half3 color = surface * lerp(half3(0.42, 0.40, 0.50), 1.0, saturate(tone));

                // Lit edges turn into a brighter shade of the same colour. White ones would look chalky.
                color = lerp(color, saturate(color * 1.7 + 0.1), saturate((tone - 1.0) * 2.5));
                return half4(color, 1.0);
            }
            ENDHLSL
        }
    }
}
