Shader "Winter/PSX"
{
    Properties
    {
        _Height ("Vertical resolution", Range(144,540)) = 270
        _Levels ("Levels per channel", Range(8,64)) = 32
        _Dither ("Dithering", Range(0,1.5)) = 0.85
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            ZWrite Off ZTest Always Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.5
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Height, _Levels, _Dither;
            CBUFFER_END

            float4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float h = min(round(_Height), _ScaledScreenParams.y);
                float2 grid = float2(round(h * _ScaledScreenParams.x / _ScaledScreenParams.y), h);
                float2 pixel = floor(input.texcoord * grid);
                float2 uv = (pixel + 0.5) / grid;
                float4 col = SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_PointClamp, uv, 0);
                static const float dither[16] =
                {
                    -4, 0,-3, 1,
                     2,-2, 3,-1,
                    -3, 1,-4, 0,
                     3,-1, 2,-2
                };
                int index = (int(pixel.x) & 3) + 4 * (int(pixel.y) & 3);
                float levels = round(_Levels) - 1;
                float bias = (dither[index] + 0.5) * _Dither / 8;
                float3 rgb = saturate(col.rgb);
                #ifndef UNITY_COLORSPACE_GAMMA
                    rgb = LinearToSRGB(rgb);
                #endif
                rgb = saturate(floor(rgb * levels + 0.5 + bias) / levels);
                #ifndef UNITY_COLORSPACE_GAMMA
                    rgb = SRGBToLinear(rgb);
                #endif
                return float4(rgb, col.a);
            }
            ENDHLSL
        }
    }
}
