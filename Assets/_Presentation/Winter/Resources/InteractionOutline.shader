Shader "Hidden/Winter/InteractionOutline"
{
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        ZWrite Off
        Cull Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

        CBUFFER_START(UnityPerMaterial)
            float4 _OutlineColor;
            float _OutlineWidth;
        CBUFFER_END

        float SampleMask(float2 uv)
        {
            return SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_PointClamp, uv, 0).r;
        }
        ENDHLSL

        Pass
        {
            Name "Visible silhouette"
            ZTest LEqual
            Offset -0.05, -2

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex MaskVertex
            #pragma fragment MaskFragment

            float4 MaskVertex(float3 positionOS : POSITION) : SV_POSITION
            {
                return GetVertexPositionInputs(positionOS).positionCS;
            }

            float MaskFragment() : SV_Target
            {
                return 1;
            }
            ENDHLSL
        }

        Pass
        {
            Name "Horizontal distance"
            ZTest Always

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Horizontal

            float Horizontal(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 uv = input.texcoord;
                if (SampleMask(uv) > 0.5)
                    return 0;

                for (int x = 1; x <= _OutlineWidth; x++)
                {
                    float2 offset = float2(x * _BlitTexture_TexelSize.x, 0);
                    float left = SampleMask(uv - offset);
                    float right = SampleMask(uv + offset);
                    if (x == 1 && min(left, right) > 0.5)
                        return 0;
                    if (max(left, right) > 0.5)
                        return x / (_OutlineWidth + 1);
                }
                return 1;
            }
            ENDHLSL
        }

        Pass
        {
            Name "Outer contour"
            ZTest Always
            Blend SrcAlpha OneMinusSrcAlpha
            ColorMask RGB

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Outline

            float4 Outline(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 uv = input.texcoord;
                float center = SampleMask(uv);
                if (center == 0)
                    return 0;

                float dx = center * (_OutlineWidth + 1);
                float distanceSquared = dx * dx;
                for (int y = 1; y <= _OutlineWidth; y++)
                {
                    float2 offset = float2(0, y * _BlitTexture_TexelSize.y);
                    float above = SampleMask(uv + offset);
                    float below = SampleMask(uv - offset);
                    if (y == 1 && max(above, below) == 0)
                        return 0;
                    dx = min(above, below) * (_OutlineWidth + 1);
                    distanceSquared = min(distanceSquared, dx * dx + y * y);
                }
                float coverage = saturate(_OutlineWidth + 1 - sqrt(distanceSquared));
                return float4(_OutlineColor.rgb, _OutlineColor.a * coverage);
            }
            ENDHLSL
        }
    }
}
