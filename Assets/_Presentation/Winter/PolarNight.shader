Shader "Winter/Polar Night"
{
    Properties
    {
        _Clouds ("Cloud noise", 2D) = "gray" {}
        _Horizon ("Fog layers", 2D) = "black" {}
        _MoonSize ("Moon radius", Range(0.01,0.12)) = 0.051
        _Wind ("Cloud speed", Range(0,0.01)) = 0.001
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            TEXTURE2D(_Clouds);
            SAMPLER(sampler_Clouds);
            TEXTURE2D(_Horizon);
            SAMPLER(sampler_Horizon);
            CBUFFER_START(UnityPerMaterial)
                float _MoonSize, _Wind;
            CBUFFER_END
            struct Sky
            {
                float4 pos : SV_POSITION;
                float3 ray : TEXCOORD0;
            };

            Sky Vert(float3 vertex : POSITION)
            {
                Sky o;
                o.pos = TransformObjectToHClip(vertex);
                o.ray = vertex;
                return o;
            }

            float Noise(float2 p)
            {
                return SAMPLE_TEXTURE2D(_Clouds, sampler_Clouds, p).r;
            }

            float4 Frag(Sky i) : SV_Target
            {
                float3 ray = normalize(i.ray);
                float3 moon = GetMainLight().direction;
                float radius = length(ray - moon);
                float y = max(ray.y, 0);
                float2 uv = ray.xz * 0.31 / (y + 0.18);
                float2 wind = float2(_Time.y * _Wind, 0);
                float clouds = Noise(uv - wind) * 0.72 + Noise(uv * 2.4 - wind * 1.65) * 0.28;
                float cover = smoothstep(0.34, 0.65, clouds);
                float halo = exp(-radius*4.8);
                float3 sky = lerp(float3(0.033,0.054,0.115),float3(0.34,0.47,0.60), exp(-y*6));
                sky += float3(0.43,0.58,0.63) * halo;
                sky += (clouds - 0.5) * float3(0.25,0.32,0.38);
                sky = lerp(sky, float3(0.08,0.115,0.19) + halo*0.26, cover * 0.72);
                sky += float3(0.21,0.24,0.25) * exp(-abs(radius-_MoonSize)*24) * (1-cover);
                float disk = 1 - smoothstep(_MoonSize-0.001, _MoonSize+0.001, radius);
                float maria = Noise((ray.xy-moon.xy) * 4.5);
                sky = lerp(sky, float3(1.09,1.17,1.18) * (0.84 + 0.38*maria), disk * (1-0.58*cover));
                float a = atan2(ray.x,ray.z) / TWO_PI + 0.5;
                float3 layers = SAMPLE_TEXTURE2D_LOD(_Horizon, sampler_Horizon, float2(a, saturate(y*2.7)), 0).rgb;
                float mist = Noise(ray.xz*1.1 + float2(y*2,y*4) - wind);
                sky = lerp(sky, float3(0.18,0.26,0.38) + halo*0.28 + mist*0.07, layers.r);
                sky = lerp(sky, float3(0.093,0.16,0.245) + halo*0.25 + mist*0.085, layers.g);
                sky = lerp(sky, float3(0.034,0.066,0.13) + mist*0.06 + halo*0.095, layers.b);
                float bank = Noise(ray.xz * 1.7 + float2(y*1.6,y*6) - wind*3); 
                float haze = exp(-y*(9 + 29*mist)) + smoothstep(0.39,0.69,bank)*0.43*exp(-y*10);
                haze = saturate(haze);
                float3 color = pow(max(sky, 0.0), 2.2);
                return float4(lerp(color, unity_FogColor.rgb + float3(0.072,0.105,0.126)*halo*4*y*exp(-y*10)*13, haze),1);
            }
            ENDHLSL
        }
    }
}

