
Shader "Custom/Screen Space Outline"
{
    Properties
    {
        [HDR] _OutlineColor ("Outline Color", Color) = (0, 0, 0, 1)
        _OutlineThickness ("Outline Thickness", Range(0.5, 5)) = 1.5

        [Header(Depth Detection)]
        [Toggle] _UseDepth ("Use Depth", Float) = 1
        _DepthThreshold ("Depth Threshold", Range(0.001, 0.1)) = 0.01
        _DepthStrength ("Depth Strength", Range(1, 100)) = 50
        _DepthWeight ("Depth Weight", Range(0, 1)) = 1

        [Header(Normal Detection)]
        [Toggle] _UseNormals ("Use Normals", Float) = 1
        _NormalThreshold ("Normal Threshold", Range(0.001, 2)) = 0.2
        _NormalWeight ("Normal Weight", Range(0, 1)) = 1

        [Header(Color Detection)]
        [Toggle] _UseColor ("Use Color", Float) = 1
        _ColorThreshold ("Color Threshold", Range(0.001, 2)) = 0.2
        _ColorWeight ("Color Weight", Range(0, 1)) = 0

        [Header(Output)]
        [Toggle] _Overlay ("Overlay Original Image", Float) = 1
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
        }

        Pass
        {
            Name "CombinedOutline"

            ZWrite Off
            ZTest Always
            Cull Off
            Blend Off

            HLSLPROGRAM

            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareNormalsTexture.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _OutlineColor;
                float _OutlineThickness;

                float _UseDepth;
                float _DepthThreshold;
                float _DepthStrength;
                float _DepthWeight;

                float _UseNormals;
                float _NormalThreshold;
                float _NormalWeight;

                float _UseColor;
                float _ColorThreshold;
                float _ColorWeight;

                float _Overlay;
            CBUFFER_END

            // Screen-space sampling offset.
            float2 GetOffset()
            {
                return _BlitTexture_TexelSize.xy * _OutlineThickness;
            }

            float2 ClampUV(float2 uv)
            {
                return clamp(
                    uv,
                    _BlitTexture_TexelSize.xy * 0.5,
                    1.0 - _BlitTexture_TexelSize.xy * 0.5
                );
            }

            half3 SampleColor(float2 uv)
            {
                uv = ClampUV(uv);

                return SAMPLE_TEXTURE2D_X_LOD(
                    _BlitTexture,
                    sampler_LinearClamp,
                    UnityStereoTransformScreenSpaceTex(uv),
                    0
                ).rgb;
            }

            float SampleDepthAt(float2 uv)
            {
                uv = ClampUV(uv);

                float rawDepth = SampleSceneDepth(uv);

                return Linear01Depth(rawDepth, _ZBufferParams);
            }

            half3 SampleNormal(float2 uv)
            {
                uv = ClampUV(uv);

                return SampleSceneNormals(uv);
            }

            // 1. DEPTH EDGE: Sobel operator
            float GetDepthEdge(float2 uv, float2 offset)
            {
                float d00 = SampleDepthAt(uv + offset * float2(-1, -1));
                float d10 = SampleDepthAt(uv + offset * float2( 0, -1));
                float d20 = SampleDepthAt(uv + offset * float2( 1, -1));

                float d01 = SampleDepthAt(uv + offset * float2(-1,  0));
                float d21 = SampleDepthAt(uv + offset * float2( 1,  0));

                float d02 = SampleDepthAt(uv + offset * float2(-1,  1));
                float d12 = SampleDepthAt(uv + offset * float2( 0,  1));
                float d22 = SampleDepthAt(uv + offset * float2( 1,  1));

                float gx =
                    -d00 + d20
                    - 2.0 * d01 + 2.0 * d21
                    - d02 + d22;

                float gy =
                    -d00 - 2.0 * d10 - d20
                    + d02 + 2.0 * d12 + d22;

                return sqrt(gx * gx + gy * gy);
            }

            // 2. NORMAL EDGE: surface direction differences
            half GetNormalEdge(float2 uv, float2 offset)
            {
                half3 leftN  = SampleNormal(
                    uv - float2(offset.x, 0));

                half3 rightN = SampleNormal(
                    uv + float2(offset.x, 0));

                half3 downN  = SampleNormal(
                    uv - float2(0, offset.y));

                half3 upN    = SampleNormal(
                    uv + float2(0, offset.y));

                half diffX = length(rightN - leftN);
                half diffY = length(upN - downN);

                return step(
                    _NormalThreshold,
                    diffX + diffY
                );
            }

            // 3. COLOR EDGE: RGB differences
            half GetColorEdge(float2 uv, float2 offset)
            {
                half3 leftC  = SampleColor(
                    uv - float2(offset.x, 0));

                half3 rightC = SampleColor(
                    uv + float2(offset.x, 0));

                half3 downC  = SampleColor(
                    uv - float2(0, offset.y));

                half3 upC    = SampleColor(
                    uv + float2(0, offset.y));

                half diffX = length(rightC - leftC);
                half diffY = length(upC - downC);

                return step(
                    _ColorThreshold,
                    diffX + diffY
                );
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float2 uv = input.texcoord;
                float2 offset = GetOffset();

                half3 sceneColor = SampleColor(uv);

                // Each detector can be enabled independently.
                float depthEdge = 0.0;
                half normalEdge = 0.0;
                half colorEdge = 0.0;

                if (_UseDepth > 0.5)
                {
                    depthEdge = GetDepthEdge(uv, offset);

                    depthEdge = saturate(
                        (depthEdge - _DepthThreshold)
                        * _DepthStrength
                    );

                    depthEdge *= _DepthWeight;
                }

                if (_UseNormals > 0.5)
                {
                    normalEdge = GetNormalEdge(uv, offset);
                    normalEdge *= _NormalWeight;
                }

                if (_UseColor > 0.5)
                {
                    colorEdge = GetColorEdge(uv, offset);
                    colorEdge *= _ColorWeight;
                }

                // Merge all three edge masks.
                half edge = saturate(
                    depthEdge + normalEdge + colorEdge
                );

                half3 result;

                if (_Overlay > 0.5)
                {
                    result = lerp(
                        sceneColor,
                        _OutlineColor.rgb,
                        edge * _OutlineColor.a
                    );
                }
                else
                {
                    // Output outline mask on a black background.
                    result = _OutlineColor.rgb
                           * edge
                           * _OutlineColor.a;
                }

                return half4(result, 1.0);
            }

            ENDHLSL
        }
    }

    FallBack Off
}