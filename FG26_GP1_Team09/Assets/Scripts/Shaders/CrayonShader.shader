Shader "Custom/CrayonShader"
{
    //TODO add coverage,frequency,
    Properties
    {
        //texture
        [MainTexture] _BaseMap ("Crayon Texture", 2D) = "white" {}
        //noise texture
        _NoiseTex ("Noise Texture", 2D) = "gray" {}
        
        //Color
        _Color ("Color",Color) = (1,1,1,1)
        //transparency
        _Transparency ("Transparency",Range(0,1)) = 1
        //How strong the noise is
        _Roughness ("Roughness",Range(0,1)) = 1
        //frequency of noise
        _Noise ("Frequency", Range(1,100)) = 75
        //Length of the trail
        _Length ("Length",Range(0,1)) = 1
        
    }

    SubShader
    {
        //change from opaque to transparent
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "CrayonShader"
            Cull Off
            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionClipSpace : SV_POSITION;
                float3 postionWorldSpace : TEXCOORD1;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            //adds the main texture and sample it
            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);
            //adds the noise texture and sample it
            TEXTURE2D(_NoiseTex);
            SAMPLER(sampler_NoiseTex);

            CBUFFER_START(UnityPerMaterial)
                //half4 = 4 input, half = 1 input
                half4 _Color;
                half _Transparency;
                half _Roughness;
                half _Noise;
                half _Length;
                float4 _BaseMap_ST;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                //setup for the vertices
                Varyings OUT;
                //gets the position inputs
                VertexPositionInputs POSITIONINPUT = GetVertexPositionInputs(IN.positionOS.xyz);
                //gets the pos in clip space for camera
                OUT.positionClipSpace = POSITIONINPUT.positionCS;
                //gets the pos in world space for transform
                OUT.postionWorldSpace = POSITIONINPUT.positionWS;
                //sets the uv & color
                OUT.uv = IN.uv;
                OUT.color = IN.color;
                //returns it
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                //sets the texture
                TRANSFORM_TEX(IN.uv, _BaseMap);
                
                //gets the position + some randomness
                float2 WorldPosition = IN.postionWorldSpace.xz + IN.postionWorldSpace.y * float2(0.50, 0.50);
                
                //store the texture as 2D
                half noise = SAMPLE_TEXTURE2D(_NoiseTex, sampler_NoiseTex, WorldPosition * _Noise).r;
                
                //sets the color
                half4 color = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv) * _Color;
                
                //lerps the rgb for smoother transition
                color.rgb *= lerp(1.0, 0.6 + noise * 0.4, _Roughness);
                
                return color;
            }
            ENDHLSL
        }
    }
}
