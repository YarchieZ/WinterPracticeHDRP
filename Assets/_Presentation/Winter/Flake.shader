Shader "Winter/Flake"
{
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off Cull Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Flake
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };
            Flake Vert(float3 vertex : POSITION, float2 uv : TEXCOORD0, half4 color : COLOR)
            {
                Flake o;
                o.pos = TransformObjectToHClip(vertex);
                o.uv = uv*2-1;
                o.color = color;
                o.color.a *= smoothstep(0.45,1.7,o.pos.w) * (1-smoothstep(4,17,o.pos.w));
                return o;
            }
            half4 Frag(Flake i) : SV_Target
            {
                half alpha = 1-smoothstep(0.16,1.0,dot(i.uv,i.uv));
                return half4(i.color.rgb, alpha*i.color.a);
            }
            ENDHLSL
        }
    }
}
