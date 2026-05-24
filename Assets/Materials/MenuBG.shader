Shader "MindArena/MenuBackground"
{
    Properties
    {
        [HideInInspector] _MainTex ("Texture", 2D) = "white" {}
        _Speed ("Speed", Float) = 0.06
        _Scale ("Scale", Float) = 1.8
        _ColorA ("Color Deep", Color) = (0.02, 0.01, 0.005, 1)
        _ColorB ("Color Mid", Color) = (0.08, 0.04, 0.015, 1)
        _ColorC ("Color Accent", Color) = (0.55, 0.35, 0.1, 1)
        _GlowStr ("Glow Strength", Float) = 0.3
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float _Speed;
                float _Scale;
                float4 _ColorA;
                float4 _ColorB;
                float4 _ColorC;
                float _GlowStr;
            CBUFFER_END

            // Simplex-style noise helpers
            float2 hash22(float2 p)
            {
                float3 p3 = frac(float3(p.xyx) * float3(0.1031, 0.1030, 0.0973));
                p3 += dot(p3, p3.yzx + 33.33);
                return frac((p3.xx + p3.yz) * p3.zy);
            }

            float noise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                float2 u = f * f * (3.0 - 2.0 * f);

                float a = dot(hash22(i + float2(0, 0)) - 0.5, f - float2(0, 0));
                float b = dot(hash22(i + float2(1, 0)) - 0.5, f - float2(1, 0));
                float c = dot(hash22(i + float2(0, 1)) - 0.5, f - float2(0, 1));
                float d = dot(hash22(i + float2(1, 1)) - 0.5, f - float2(1, 1));

                return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y) + 0.5;
            }

            float fbm(float2 p)
            {
                float v = 0.0;
                float a = 0.5;
                float2 shift = float2(100.0, 100.0);
                for (int i = 0; i < 5; i++)
                {
                    v += a * noise(p);
                    p = p * 2.0 + shift;
                    a *= 0.5;
                }
                return v;
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = IN.uv;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float2 uv = IN.uv * _Scale;
                float t = _Time.y * _Speed;

                // Layered warped noise for organic abstract flow
                float2 q = float2(
                    fbm(uv + float2(0.0, 0.0) + t * 0.4),
                    fbm(uv + float2(5.2, 1.3) + t * 0.3)
                );

                float2 r = float2(
                    fbm(uv + 4.0 * q + float2(1.7, 9.2) + t * 0.15),
                    fbm(uv + 4.0 * q + float2(8.3, 2.8) + t * 0.12)
                );

                float f = fbm(uv + 3.5 * r);

                // Color mixing based on noise
                float3 col = lerp(_ColorA.rgb, _ColorB.rgb, saturate(f * f * 2.0));
                col = lerp(col, _ColorC.rgb, saturate(pow(length(q), 2.0) * _GlowStr));
                col = lerp(col, _ColorC.rgb * 1.3, saturate(pow(r.x, 3.0) * 0.6));

                // Soft bright streaks
                float streak = saturate(pow(f * 1.2, 4.0)) * 0.15;
                col += _ColorC.rgb * streak;

                // Strong vignette — dark edges for atmospheric focus
                float2 vc = IN.uv - 0.5;
                float vignette = 1.0 - dot(vc, vc) * 1.6;
                col *= saturate(vignette * vignette);

                return half4(col, 1.0);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
