// Triplanar PBR for Sculta palette materials (the GLBs have no UVs). The palette colour stays the average colour; the texture
// adds luminance detail around it, and baked AO (vertex colour) multiplies on top. Applied by ShopSceneBuilder.ApplySurfaces.
// ponytail: no DepthNormals/Meta pass (no SSAO feature, no baked GI); add them if either is turned on.
Shader "Shop/SurfaceTriplanar"
{
    Properties
    {
        _BaseColor ("Palette colour", Color) = (1, 1, 1, 1)
        _Metallic ("Metallic", Range(0, 1)) = 0
        _Smoothness ("Smoothness", Range(0, 1)) = 0.5
        [NoScaleOffset] _BaseMap ("Detail albedo", 2D) = "white" {}
        [NoScaleOffset][Normal] _BumpMap ("Normal", 2D) = "bump" {}
        _TileSize ("Tile size (m)", Float) = 1
        _Detail ("Detail strength", Range(0, 1)) = 1
        _NormalScale ("Normal strength", Range(0, 2)) = 1
        [NoScaleOffset] _RoughMap ("Roughness detail", 2D) = "grey" {}
        _RoughDetail ("Roughness detail strength", Range(0, 1)) = 0
        [Toggle(_OBJECT_SPACE)] _ObjectSpace ("Object-space projection (moving objects)", Float) = 0
        [Toggle(_VERTEX_COLOR)] _VertexColor ("Multiply vertex colour (baked AO)", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            half4 _BaseColor;
            half _Metallic;
            half _Smoothness;
            float _TileSize;
            half _Detail;
            half _NormalScale;
            half _RoughDetail;
        CBUFFER_END
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma shader_feature_local _OBJECT_SPACE
            #pragma shader_feature_local _VERTEX_COLOR
            // From Lit.shader ForwardLit (lights, shadows, probes, fog); lightmap/debug/XR/decal variants dropped.
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _LIGHT_FALLOFF_QUADRATIC
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BLENDING
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BOX_PROJECTION
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_ATLAS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile _ _LIGHT_LAYERS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile _ _EXPOSURE
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/SurfaceData.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);
            TEXTURE2D(_RoughMap); SAMPLER(sampler_RoughMap);
            static const half3 Lum = half3(0.2126, 0.7152, 0.0722);

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                half4  color      : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 projPos    : TEXCOORD1;   // world (static) or object (moving) position
                float3 projNormal : TEXCOORD2;
                half4  color      : TEXCOORD3;   // rgb: vertex colour, a: texture mean luminance
                half   roughMean  : TEXCOORD4;   // roughness map mean (smallest mip)
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            Varyings vert(Attributes v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_TRANSFER_INSTANCE_ID(v, o);
                VertexPositionInputs p = GetVertexPositionInputs(v.positionOS.xyz);
                o.positionCS = p.positionCS;
                o.positionWS = p.positionWS;
            #if defined(_OBJECT_SPACE)
                o.projPos = v.positionOS.xyz;
                o.projNormal = v.normalOS;
            #else
                o.projPos = p.positionWS;
                o.projNormal = TransformObjectToWorldNormal(v.normalOS);
            #endif
            #if defined(_VERTEX_COLOR)
                o.color.rgb = v.color.rgb;
            #else
                o.color.rgb = 1;
            #endif
                // smallest mip = texture mean, so detail averages to 1 and the palette colour stays the average
                o.color.a = dot(SAMPLE_TEXTURE2D_LOD(_BaseMap, sampler_BaseMap, float2(0.5, 0.5), 16).rgb, Lum);
                o.roughMean = SAMPLE_TEXTURE2D_LOD(_RoughMap, sampler_RoughMap, float2(0.5, 0.5), 16).r;
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                // triplanar weights + UVs, U flipped on negative faces so normals don't mirror (Golus whiteout blend)
                float3 n = normalize(i.projNormal);
                half3 w = pow(abs(n), 4);
                w /= w.x + w.y + w.z;
                half3 s = step(0, n) * 2 - 1;
                float3 p = i.projPos / _TileSize;
                float2 uvX = p.zy, uvY = p.xz, uvZ = p.xy;
                uvX.x *= s.x; uvY.x *= s.y; uvZ.x *= -s.z;

                half3 col = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uvX).rgb * w.x
                          + SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uvY).rgb * w.y
                          + SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uvZ).rgb * w.z;
                half detail = lerp(1, dot(col, Lum) / max(i.color.a, 0.01), _Detail);

                half3 tX = UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, uvX), _NormalScale);
                half3 tY = UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, uvY), _NormalScale);
                half3 tZ = UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, uvZ), _NormalScale);
                tX.x *= s.x; tY.x *= s.y; tZ.x *= -s.z;
                half3 an = abs(n);
                tX = half3(tX.xy + n.zy, abs(tX.z) * an.x);
                tY = half3(tY.xy + n.xz, abs(tY.z) * an.y);
                tZ = half3(tZ.xy + n.xy, abs(tZ.z) * an.z);
                tX.z *= s.x; tY.z *= s.y; tZ.z *= s.z;
                float3 nP = normalize(tX.zyx * w.x + tY.xzy * w.y + tZ.xyz * w.z);
            #if defined(_OBJECT_SPACE)
                float3 nWS = TransformObjectToWorldNormal(nP);
            #else
                float3 nWS = nP;
            #endif

                InputData d = (InputData)0;
                d.positionWS = i.positionWS;
                d.normalWS = nWS;
                d.viewDirectionWS = GetWorldSpaceNormalizeViewDir(i.positionWS);
                d.shadowCoord = TransformWorldToShadowCoord(i.positionWS, false);
                d.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.positionCS);
                d.preExposureMultiplier = GetPreExposureMultiplier();
                GIParams gi = (GIParams)0;
                gi.positionWS = d.positionWS;
                gi.normalWS = d.normalWS;
                gi.viewDirWS = d.viewDirectionWS;
                gi.positionSS = i.positionCS.xy;
                InitializeBakedGI(gi, d.bakedGI, d.shadowMask);

                SurfaceData sd = (SurfaceData)0;
                sd.albedo = _BaseColor.rgb * detail * i.color.rgb;
                sd.metallic = _Metallic;
                // roughness detail varies around the palette smoothness, so the average stays the palette value
                half rough = SAMPLE_TEXTURE2D(_RoughMap, sampler_RoughMap, uvX).r * w.x
                           + SAMPLE_TEXTURE2D(_RoughMap, sampler_RoughMap, uvY).r * w.y
                           + SAMPLE_TEXTURE2D(_RoughMap, sampler_RoughMap, uvZ).r * w.z;
                sd.smoothness = saturate(_Smoothness - (rough - i.roughMean) * _RoughDetail);
                sd.normalTS = half3(0, 0, 1);
                sd.occlusion = 1;
                sd.alpha = 1;
                // specularSetup, highlights, premultiply, clearCoat, receiveShadows, transparent, envReflections
                URP_LIGHT_ACCUM4 c = UniversalFragmentPBR(d, sd, false, true, false, false, true, false, true);
                c.rgb = ClampExposed(d.preExposureMultiplier * BlendDistanceFog(c.rgb, i.positionCS));
                return half4(c.rgb, 1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ZWrite On
            ZTest LEqual
            ColorMask 0
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            float3 _LightPosition;
            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; UNITY_VERTEX_INPUT_INSTANCE_ID };
            float4 vert(Attributes v) : SV_POSITION
            {
                UNITY_SETUP_INSTANCE_ID(v);
                float3 p = TransformObjectToWorld(v.positionOS.xyz);
                float3 n = TransformObjectToWorldNormal(v.normalOS);
            #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                float3 l = normalize(_LightPosition - p);
            #else
                float3 l = _LightDirection;
            #endif
                return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(p, n, l)));
            }
            half4 frag() : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            struct Attributes { float4 positionOS : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
            float4 vert(Attributes v) : SV_POSITION { UNITY_SETUP_INSTANCE_ID(v); return TransformObjectToHClip(v.positionOS.xyz); }
            half frag() : SV_Target { return 0; }
            ENDHLSL
        }
    }
}
