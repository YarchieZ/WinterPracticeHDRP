Shader "Winter/Drifting Fog"
{
    Properties
    {
        _Clouds ("Noise", 2D) = "gray" {}
        _Visibility ("Visibility (metres)", Range(6,40)) = 17
        _ClearDistance ("Clear foreground (metres)", Range(0,5)) = 2
        _Drift ("Drift speed", Range(0,1)) = 0.26
        _FogTint ("Fog colour", Color) = (0.32,0.425,0.51,1)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            ZWrite Off ZTest Always Cull Off
            Blend SrcAlpha OneMinusSrcAlpha
            ColorMask RGB
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.5
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            TEXTURE2D(_Clouds);
            SAMPLER(sampler_Clouds);
            CBUFFER_START(UnityPerMaterial)
                float4 _FogTint;
                float _Visibility, _ClearDistance, _Drift;
            CBUFFER_END

            float Bank(float3 p, float drift)
            {
                float2 wind = drift * float2(2.9, 0.85);
                float2 gust = drift * float2(3.8, -1.35);
                float2 uv = (p.xz - wind + p.y * float2(0.52, 1.9)) * 0.042;
                float2 detailUV = (p.zx - gust.yx + p.y * float2(-2.2, 0.65)) * 0.073;
                float banks = SAMPLE_TEXTURE2D_LOD(_Clouds, sampler_Clouds, uv, 1).r;
                float wisps = SAMPLE_TEXTURE2D_LOD(_Clouds, sampler_Clouds, detailUV, 2).r;
                return smoothstep(0.32, 0.66, lerp(banks, wisps, 0.4));
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 uv = input.positionCS.xy / _ScaledScreenParams.xy;
                float depth = SampleSceneDepth(uv);
                #if !UNITY_REVERSED_Z
                    depth = lerp(UNITY_NEAR_CLIP_VALUE, 1.0, depth);
                #endif
                float3 origin = GetCameraPositionWS();
                float3 delta = ComputeWorldSpacePosition(uv,depth,UNITY_MATRIX_I_VP) - origin;
                float distanceToSurface = max(length(delta),0.001);
                float3 ray = delta / distanceToSurface;
                float path = min(distanceToSurface, _Visibility * 1.25);
                float drift = _Time.y * _Drift;
                float mist = 0;
                [unroll]
                for (int i = 0; i < 5; i++)
                {
                    float3 p = origin + ray * (path * (i + 0.5) * 0.2);
                    float ground = 1 - smoothstep(-0.2, 4.5, p.y);
                    mist += Bank(p, drift) * (0.08 + 0.12 * ground);
                }

                float d = max(0, path - _ClearDistance) / max(1, _Visibility - _ClearDistance);
                float extinction = d * d * (2.6 + 3.4 * mist);
                float haze = 1 - smoothstep(0.035,0.52,ray.y);
                float highSky = smoothstep(0.34,0.61,ray.y);
                float opacity = (1 - exp(-extinction)) * (1 - 0.84 * highSky);
                float moon = saturate(dot(ray, _MainLightPosition.xyz));
                float glow = pow(moon, 14) * 0.32 + pow(moon, 72) * 0.65;
                float3 colour = _FogTint.rgb * ((0.68 + mist * 0.65) * (0.07 + 0.93 * haze) + glow);
                return half4(colour, opacity);
            }
            ENDHLSL
        }
    }
}
