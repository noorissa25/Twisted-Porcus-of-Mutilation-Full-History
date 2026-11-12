Shader "Custom/PuzzlerBlur"
{
    Properties
    {
       [PerRendererData] _MainTex ("Background Texture", 2D) = "white" {}
       _BlurStrength ("Blur Strength", Range(0, 0.02)) = 0.004
    }
    SubShader
    {
        Tags 
        { 
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Transparent"
            "RenderType"="Transparent" 
        }
        

        Pass
        {
            ZWrite Off
            ZTest [unity_GUIZTestMode]
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            // make fog work
            

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };
            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            float _BlurStrength;

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionHCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                output.color = input.color;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 uv = input.uv;
                float b = _BlurStrength;

                half4 col = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv) * 4;
                col += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + float2(b, 0)) * 2;
                col += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv - float2(b, 0)) * 2;
                col += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + float2(0, b)) * 2;
                col += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv - float2(0, b)) * 2;
                col += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + float2(b, b));
                col += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + float2(-b, b));
                col += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + float2(b, -b));
                col += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + float2(-b, -b));
                col /= 16;
                col *= input.color;
                return col;
            }

            
            ENDHLSL
        }
    }
}
