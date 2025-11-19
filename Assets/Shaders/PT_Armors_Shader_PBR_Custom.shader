// Made with Amplify Shader Editor v1.9.8
// Available at the Unity Asset Store - http://u3d.as/y3X 
Shader "PT_Medieval Armors Shader URP PBR Custom"
{
	Properties
	{
		[HideInInspector] _EmissionColor("Emission Color", Color) = (1,1,1,1)
		[HideInInspector] _AlphaCutoff("Alpha Cutoff ", Range(0, 1)) = 0.5
		[HDR]_SKINCOLOR("SKIN COLOR", Color) = (2.02193,1.0081,0.6199315,0)
		_SKINSMOOTHNESS("SKIN SMOOTHNESS", Range( 0 , 1)) = 0.3
		[HDR]_EYESCOLOR("EYES COLOR", Color) = (0.0734529,0.1320755,0.05046281,1)
		_EYESSMOOTHNESS("EYES SMOOTHNESS", Range( 0 , 1)) = 0.7
		[HDR]_HAIRCOLOR("HAIR COLOR", Color) = (0.5943396,0.3518379,0.1093361,0)
		_HAIRSMOOTHNESS("HAIR SMOOTHNESS", Range( 0 , 1)) = 0.1
		[HDR]_SCLERACOLOR("SCLERA COLOR", Color) = (0.9056604,0.8159487,0.8159487,0)
		_SCLERASMOOTHNESS("SCLERA SMOOTHNESS", Range( 0 , 1)) = 0.5
		[HDR]_LIPSCOLOR("LIPS COLOR", Color) = (0.8301887,0.3185886,0.2780349,0)
		_LIPSSMOOTHNESS("LIPS SMOOTHNESS", Range( 0 , 1)) = 0.4
		[HDR]_SCARSCOLOR("SCARS COLOR", Color) = (0.8490566,0.5037117,0.3884835,0)
		_SCARSSMOOTHNESS("SCARS SMOOTHNESS", Range( 0 , 1)) = 0.3
		[HDR]_METAL1COLOR("METAL 1 COLOR", Color) = (2,0.682353,0.1960784,0)
		_METAL1METALLIC("METAL 1 METALLIC", Range( 0 , 1)) = 0.65
		_METAL1SMOOTHNESS("METAL 1 SMOOTHNESS", Range( 0 , 1)) = 0.7
		[HDR]_METAL2COLOR("METAL 2 COLOR", Color) = (0.4674706,0.4677705,0.5188679,0)
		_METAL2METALLIC("METAL 2 METALLIC", Range( 0 , 1)) = 0.65
		_METAL2SMOOTHNESS("METAL 2 SMOOTHNESS", Range( 0 , 1)) = 0.7
		[HDR]_METAL3COLOR("METAL 3 COLOR", Color) = (0.4383232,0.4383232,0.4716981,0)
		_METAL3METALLIC("METAL 3 METALLIC", Range( 0 , 1)) = 0.65
		_METAL3SMOOTHNESS("METAL 3 SMOOTHNESS", Range( 0 , 1)) = 0.7
		[HDR]_LEATHER1COLOR("LEATHER 1 COLOR", Color) = (0.4811321,0.2041155,0.08851016,1)
		_LEATHER1SMOOTHNESS("LEATHER 1 SMOOTHNESS", Range( 0 , 1)) = 0.3
		[HDR]_LEATHER2COLOR("LEATHER 2 COLOR", Color) = (0.4245283,0.190437,0.09011215,1)
		_LEATHER2SMOOTHNESS("LEATHER 2 SMOOTHNESS", Range( 0 , 1)) = 0.3
		[HDR]_LEATHER3COLOR("LEATHER 3 COLOR", Color) = (0.1698113,0.04637412,0.02963688,1)
		_LEATHER3SMOOTHNESS("LEATHER 3 SMOOTHNESS", Range( 0 , 1)) = 0.3
		[HDR]_CLOTH1COLOR("CLOTH 1 COLOR", Color) = (0.1465379,0.282117,0.3490566,0)
		[HDR]_CLOTH2COLOR("CLOTH 2 COLOR", Color) = (1,0,0,0)
		[HDR]_CLOTH3COLOR("CLOTH 3 COLOR", Color) = (0.8773585,0.6337318,0.3434941,0)
		[HDR]_GEMS1COLOR("GEMS 1 COLOR", Color) = (0.3773585,0,0.06650025,0)
		_GEMS1SMOOTHNESS("GEMS 1 SMOOTHNESS", Range( 0 , 1)) = 1
		[HDR]_GEMS2COLOR("GEMS 2 COLOR", Color) = (0.2023368,0,0.4339623,0)
		_GEMS2SMOOTHNESS("GEMS 2 SMOOTHNESS", Range( 0 , 1)) = 0
		[HDR]_GEMS3COLOR("GEMS 3 COLOR", Color) = (0,0.1132075,0.01206957,0)
		_GEMS3SMOOTHNESS("GEMS 3 SMOOTHNESS", Range( 0 , 1)) = 0
		[HDR]_FEATHERS1COLOR("FEATHERS 1 COLOR", Color) = (0.7735849,0.492613,0.492613,0)
		[HDR]_FEATHERS2COLOR("FEATHERS 2 COLOR", Color) = (0.6792453,0,0,0)
		[HDR]_FEATHERS3COLOR("FEATHERS 3 COLOR", Color) = (0,0.1793142,0.7264151,0)
		[HideInInspector]_Texture0("Texture 0", 2D) = "white" {}
		[HideInInspector]_Texture1("Texture 1", 2D) = "white" {}
		[HideInInspector]_Texture6("Texture 6", 2D) = "white" {}
		[HideInInspector]_Texture3("Texture 3", 2D) = "white" {}
		[HideInInspector]_Texture5("Texture 5", 2D) = "white" {}
		[HideInInspector][HDR]_Texture2("Texture 2", 2D) = "white" {}
		[HideInInspector]_Texture4("Texture 4", 2D) = "white" {}
		[HideInInspector]_Texture7("Texture 7", 2D) = "white" {}
		[HDR]_COATOFARMSCOLOR("COAT OF ARMS COLOR", Color) = (1,0,0,0)
		[NoScaleOffset]_COATOFARMSMASK("COAT OF ARMS MASK", 2D) = "black" {}
		_OCCLUSION("OCCLUSION", Range( 0 , 1)) = 0.5
		[Toggle]_MetalicOn("Metalic On", Float) = 1
		[Toggle]_SmoothnessOn("Smoothness On", Float) = 1
		[HideInInspector] _texcoord2( "", 2D ) = "white" {}
		[HideInInspector] _texcoord( "", 2D ) = "white" {}
		

		[HideInInspector][ToggleOff] _SpecularHighlights("Specular Highlights", Float) = 1
		[HideInInspector][ToggleOff] _EnvironmentReflections("Environment Reflections", Float) = 1
		[HideInInspector][ToggleOff] _ReceiveShadows("Receive Shadows", Float) = 1.0

		[HideInInspector] _QueueOffset("_QueueOffset", Float) = 0
        [HideInInspector] _QueueControl("_QueueControl", Float) = -1

        [HideInInspector][NoScaleOffset] unity_Lightmaps("unity_Lightmaps", 2DArray) = "" {}
        [HideInInspector][NoScaleOffset] unity_LightmapsInd("unity_LightmapsInd", 2DArray) = "" {}
        [HideInInspector][NoScaleOffset] unity_ShadowMasks("unity_ShadowMasks", 2DArray) = "" {}

	}

	SubShader
	{
		LOD 0

		

		Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" "UniversalMaterialType"="Lit" }

		Cull Back
		ZWrite On
		ZTest LEqual
		Offset 0 , 0
		AlphaToMask Off

		

		HLSLINCLUDE
		//#pragma target 4.5
		#pragma prefer_hlslcc gles
		// ensure rendering platforms toggle list is visible

		#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
		// #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Filtering.hlsl"

		#ifndef ASE_TESS_FUNCS
		#define ASE_TESS_FUNCS
		float4 FixedTess( float tessValue )
		{
			return tessValue;
		}
		
		float CalcDistanceTessFactor (float4 vertex, float minDist, float maxDist, float tess, float4x4 o2w, float3 cameraPos )
		{
			float3 wpos = mul(o2w,vertex).xyz;
			float dist = distance (wpos, cameraPos);
			float f = clamp(1.0 - (dist - minDist) / (maxDist - minDist), 0.01, 1.0) * tess;
			return f;
		}
		
		float4 CalcTriEdgeTessFactors (float3 triVertexFactors)
		{
			float4 tess;
			tess.x = 0.5 * (triVertexFactors.y + triVertexFactors.z);
			tess.y = 0.5 * (triVertexFactors.x + triVertexFactors.z);
			tess.z = 0.5 * (triVertexFactors.x + triVertexFactors.y);
			tess.w = (triVertexFactors.x + triVertexFactors.y + triVertexFactors.z) / 3.0f;
			return tess;
		}
		
		float CalcEdgeTessFactor (float3 wpos0, float3 wpos1, float edgeLen, float3 cameraPos, float4 scParams )
		{
			float dist = distance (0.5 * (wpos0+wpos1), cameraPos);
			float len = distance(wpos0, wpos1);
			float f = max(len * scParams.y / (edgeLen * dist), 1.0);
			return f;
		}
		
		float DistanceFromPlane (float3 pos, float4 plane)
		{
			float d = dot (float4(pos,1.0f), plane);
			return d;
		}
		
		bool WorldViewFrustumCull (float3 wpos0, float3 wpos1, float3 wpos2, float cullEps, float4 planes[6] )
		{
			float4 planeTest;
			planeTest.x = (( DistanceFromPlane(wpos0, planes[0]) > -cullEps) ? 1.0f : 0.0f ) +
							(( DistanceFromPlane(wpos1, planes[0]) > -cullEps) ? 1.0f : 0.0f ) +
							(( DistanceFromPlane(wpos2, planes[0]) > -cullEps) ? 1.0f : 0.0f );
			planeTest.y = (( DistanceFromPlane(wpos0, planes[1]) > -cullEps) ? 1.0f : 0.0f ) +
							(( DistanceFromPlane(wpos1, planes[1]) > -cullEps) ? 1.0f : 0.0f ) +
							(( DistanceFromPlane(wpos2, planes[1]) > -cullEps) ? 1.0f : 0.0f );
			planeTest.z = (( DistanceFromPlane(wpos0, planes[2]) > -cullEps) ? 1.0f : 0.0f ) +
							(( DistanceFromPlane(wpos1, planes[2]) > -cullEps) ? 1.0f : 0.0f ) +
							(( DistanceFromPlane(wpos2, planes[2]) > -cullEps) ? 1.0f : 0.0f );
			planeTest.w = (( DistanceFromPlane(wpos0, planes[3]) > -cullEps) ? 1.0f : 0.0f ) +
							(( DistanceFromPlane(wpos1, planes[3]) > -cullEps) ? 1.0f : 0.0f ) +
							(( DistanceFromPlane(wpos2, planes[3]) > -cullEps) ? 1.0f : 0.0f );
			return !all (planeTest);
		}
		
		float4 DistanceBasedTess( float4 v0, float4 v1, float4 v2, float tess, float minDist, float maxDist, float4x4 o2w, float3 cameraPos )
		{
			float3 f;
			f.x = CalcDistanceTessFactor (v0,minDist,maxDist,tess,o2w,cameraPos);
			f.y = CalcDistanceTessFactor (v1,minDist,maxDist,tess,o2w,cameraPos);
			f.z = CalcDistanceTessFactor (v2,minDist,maxDist,tess,o2w,cameraPos);
		
			return CalcTriEdgeTessFactors (f);
		}
		
		float4 EdgeLengthBasedTess( float4 v0, float4 v1, float4 v2, float edgeLength, float4x4 o2w, float3 cameraPos, float4 scParams )
		{
			float3 pos0 = mul(o2w,v0).xyz;
			float3 pos1 = mul(o2w,v1).xyz;
			float3 pos2 = mul(o2w,v2).xyz;
			float4 tess;
			tess.x = CalcEdgeTessFactor (pos1, pos2, edgeLength, cameraPos, scParams);
			tess.y = CalcEdgeTessFactor (pos2, pos0, edgeLength, cameraPos, scParams);
			tess.z = CalcEdgeTessFactor (pos0, pos1, edgeLength, cameraPos, scParams);
			tess.w = (tess.x + tess.y + tess.z) / 3.0f;
			return tess;
		}
		
		float4 EdgeLengthBasedTessCull( float4 v0, float4 v1, float4 v2, float edgeLength, float maxDisplacement, float4x4 o2w, float3 cameraPos, float4 scParams, float4 planes[6] )
		{
			float3 pos0 = mul(o2w,v0).xyz;
			float3 pos1 = mul(o2w,v1).xyz;
			float3 pos2 = mul(o2w,v2).xyz;
			float4 tess;
		
			if (WorldViewFrustumCull(pos0, pos1, pos2, maxDisplacement, planes))
			{
				tess = 0.0f;
			}
			else
			{
				tess.x = CalcEdgeTessFactor (pos1, pos2, edgeLength, cameraPos, scParams);
				tess.y = CalcEdgeTessFactor (pos2, pos0, edgeLength, cameraPos, scParams);
				tess.z = CalcEdgeTessFactor (pos0, pos1, edgeLength, cameraPos, scParams);
				tess.w = (tess.x + tess.y + tess.z) / 3.0f;
			}
			return tess;
		}
		#endif //ASE_TESS_FUNCS
		ENDHLSL

		
		Pass
		{
			
			Name "Forward"
			Tags { "LightMode"="UniversalForwardOnly" }

			Blend One Zero, One Zero
			ZWrite On
			ZTest LEqual
			Offset 0 , 0
			ColorMask RGBA

			

			HLSLPROGRAM

			#pragma multi_compile_fragment _ALPHATEST_ON
			#define _NORMAL_DROPOFF_TS 1
			#pragma shader_feature_local _RECEIVE_SHADOWS_OFF
			#pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
			#pragma multi_compile_instancing
			#pragma instancing_options renderinglayer
			#pragma multi_compile _ LOD_FADE_CROSSFADE
			#pragma multi_compile_fog
			#define ASE_FOG 1
			#define ASE_VERSION 19800
			#define ASE_SRP_VERSION 170003


			#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
			#pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile _ EVALUATE_SH_MIXED EVALUATE_SH_VERTEX
			#pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
			#pragma multi_compile_fragment _ _REFLECTION_PROBE_BLENDING
			#pragma multi_compile_fragment _ _REFLECTION_PROBE_BOX_PROJECTION
			#pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
			#pragma multi_compile_fragment _ _DBUFFER_MRT1 _DBUFFER_MRT2 _DBUFFER_MRT3
			#pragma multi_compile _ _LIGHT_LAYERS
			#pragma multi_compile_fragment _ _LIGHT_COOKIES
			#pragma multi_compile _ _FORWARD_PLUS
   
			#pragma multi_compile _ LIGHTMAP_SHADOW_MIXING
			#pragma multi_compile _ SHADOWS_SHADOWMASK
			#pragma multi_compile _ DIRLIGHTMAP_COMBINED
			#pragma multi_compile _ LIGHTMAP_ON
			#pragma multi_compile _ DYNAMICLIGHTMAP_ON
			#pragma multi_compile _ USE_LEGACY_LIGHTMAPS

			#pragma vertex vert
			#pragma fragment frag

			#if defined(_SPECULAR_SETUP) && defined(_ASE_LIGHTING_SIMPLE)
				#define _SPECULAR_COLOR 1
			#endif
			
			#define SHADERPASS SHADERPASS_FORWARD

			#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"
			#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RenderingLayers.hlsl"
			#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ProbeVolumeVariants.hlsl"
			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Texture.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Input.hlsl"
			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/TextureStack.hlsl"
            #include_with_pragmas "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRenderingKeywords.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRendering.hlsl"
			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/DebugMipmapStreamingMacros.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ShaderGraphFunctions.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DBuffer.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/ShaderPass.hlsl"

			#if defined(LOD_FADE_CROSSFADE)
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/LODCrossFade.hlsl"
            #endif

			#if defined(UNITY_INSTANCING_ENABLED) && defined(_TERRAIN_INSTANCED_PERPIXEL_NORMAL)
				#define ENABLE_TERRAIN_PERPIXEL_NORMAL
			#endif

			

			#if defined(ASE_EARLY_Z_DEPTH_OPTIMIZE) && (SHADER_TARGET >= 45)
				#define ASE_SV_DEPTH SV_DepthLessEqual
				#define ASE_SV_POSITION_QUALIFIERS linear noperspective centroid
			#else
				#define ASE_SV_DEPTH SV_Depth
				#define ASE_SV_POSITION_QUALIFIERS
			#endif

			struct Attributes
			{
				float4 positionOS : POSITION;
				float3 normalOS : NORMAL;
				float4 tangentOS : TANGENT;
				float4 texcoord : TEXCOORD0;
				float4 texcoord1 : TEXCOORD1;
				float4 texcoord2 : TEXCOORD2;
				
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct PackedVaryings
			{
				ASE_SV_POSITION_QUALIFIERS float4 positionCS : SV_POSITION;
				float4 clipPosV : TEXCOORD0;
				float4 lightmapUVOrVertexSH : TEXCOORD1;
				#if defined(ASE_FOG) || defined(_ADDITIONAL_LIGHTS_VERTEX)
					half4 fogFactorAndVertexLight : TEXCOORD2;
				#endif
				float4 tSpace0 : TEXCOORD3;
				float4 tSpace1 : TEXCOORD4;
				float4 tSpace2 : TEXCOORD5;
				#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
					float4 shadowCoord : TEXCOORD6;
				#endif
				#if defined(DYNAMICLIGHTMAP_ON)
					float2 dynamicLightmapUV : TEXCOORD7;
				#endif	
				#if defined(USE_APV_PROBE_OCCLUSION)
					float4 probeOcclusion : TEXCOORD8;
				#endif
				float4 ase_texcoord9 : TEXCOORD9;
				UNITY_VERTEX_INPUT_INSTANCE_ID
				UNITY_VERTEX_OUTPUT_STEREO
			};

			CBUFFER_START(UnityPerMaterial)
			float4 _Texture2_ST;
			float4 _COATOFARMSCOLOR;
			float4 _SKINCOLOR;
			float4 _HAIRCOLOR;
			float4 _Texture0_ST;
			float4 _SCLERACOLOR;
			float4 _LIPSCOLOR;
			float4 _Texture1_ST;
			float4 _SCARSCOLOR;
			float4 _METAL1COLOR;
			float4 _METAL2COLOR;
			float4 _Texture6_ST;
			float4 _METAL3COLOR;
			float4 _LEATHER1COLOR;
			float4 _LEATHER2COLOR;
			float4 _EYESCOLOR;
			float4 _LEATHER3COLOR;
			float4 _Texture3_ST;
			float4 _GEMS3COLOR;
			float4 _Texture7_ST;
			float4 _GEMS1COLOR;
			float4 _FEATHERS3COLOR;
			float4 _Texture4_ST;
			float4 _GEMS2COLOR;
			float4 _FEATHERS1COLOR;
			float4 _CLOTH3COLOR;
			float4 _Texture5_ST;
			float4 _CLOTH2COLOR;
			float4 _CLOTH1COLOR;
			float4 _FEATHERS2COLOR;
			float _HAIRSMOOTHNESS;
			float _METAL3SMOOTHNESS;
			float _EYESSMOOTHNESS;
			float _SCLERASMOOTHNESS;
			float _LIPSSMOOTHNESS;
			float _SCARSSMOOTHNESS;
			float _METAL1SMOOTHNESS;
			float _METAL2SMOOTHNESS;
			float _LEATHER1SMOOTHNESS;
			float _METAL1METALLIC;
			float _LEATHER3SMOOTHNESS;
			float _GEMS1SMOOTHNESS;
			float _GEMS2SMOOTHNESS;
			float _GEMS3SMOOTHNESS;
			float _SmoothnessOn;
			float _METAL2METALLIC;
			float _METAL3METALLIC;
			float _MetalicOn;
			float _SKINSMOOTHNESS;
			float _LEATHER2SMOOTHNESS;
			float _OCCLUSION;
			#ifdef ASE_TRANSMISSION
				float _TransmissionShadow;
			#endif
			#ifdef ASE_TRANSLUCENCY
				float _TransStrength;
				float _TransNormal;
				float _TransScattering;
				float _TransDirect;
				float _TransAmbient;
				float _TransShadow;
			#endif
			#ifdef ASE_TESSELLATION
				float _TessPhongStrength;
				float _TessValue;
				float _TessMin;
				float _TessMax;
				float _TessEdgeLength;
				float _TessMaxDisp;
			#endif
			CBUFFER_END

			#ifdef SCENEPICKINGPASS
				float4 _SelectionID;
			#endif

			#ifdef SCENESELECTIONPASS
				int _ObjectId;
				int _PassValue;
			#endif

			sampler2D _Texture2;
			sampler2D _Texture7;
			sampler2D _Texture4;
			sampler2D _Texture5;
			sampler2D _Texture3;
			sampler2D _Texture6;
			sampler2D _Texture1;
			sampler2D _Texture0;
			sampler2D _COATOFARMSMASK;


			
			PackedVaryings VertexFunction( Attributes input  )
			{
				PackedVaryings output = (PackedVaryings)0;
				UNITY_SETUP_INSTANCE_ID(input);
				UNITY_TRANSFER_INSTANCE_ID(input, output);
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

				output.ase_texcoord9.xy = input.texcoord.xy;
				output.ase_texcoord9.zw = input.texcoord1.xy;

				#ifdef ASE_ABSOLUTE_VERTEX_POS
					float3 defaultVertexValue = input.positionOS.xyz;
				#else
					float3 defaultVertexValue = float3(0, 0, 0);
				#endif

				float3 vertexValue = defaultVertexValue;

				#ifdef ASE_ABSOLUTE_VERTEX_POS
					input.positionOS.xyz = vertexValue;
				#else
					input.positionOS.xyz += vertexValue;
				#endif
				input.normalOS = input.normalOS;
				input.tangentOS = input.tangentOS;

				VertexPositionInputs vertexInput = GetVertexPositionInputs( input.positionOS.xyz );
				VertexNormalInputs normalInput = GetVertexNormalInputs( input.normalOS, input.tangentOS );

				output.tSpace0 = float4( normalInput.normalWS, vertexInput.positionWS.x );
				output.tSpace1 = float4( normalInput.tangentWS, vertexInput.positionWS.y );
				output.tSpace2 = float4( normalInput.bitangentWS, vertexInput.positionWS.z );

				#if defined(LIGHTMAP_ON)
					OUTPUT_LIGHTMAP_UV( input.texcoord1, unity_LightmapST, output.lightmapUVOrVertexSH.xy );
				#endif

				#if defined(DYNAMICLIGHTMAP_ON)
					output.dynamicLightmapUV.xy = input.texcoord2.xy * unity_DynamicLightmapST.xy + unity_DynamicLightmapST.zw;
				#endif

				OUTPUT_SH4( vertexInput.positionWS, normalInput.normalWS.xyz, GetWorldSpaceNormalizeViewDir( vertexInput.positionWS ), output.lightmapUVOrVertexSH.xyz, output.probeOcclusion );

				#if defined(ENABLE_TERRAIN_PERPIXEL_NORMAL)
					output.lightmapUVOrVertexSH.zw = input.texcoord.xy;
					output.lightmapUVOrVertexSH.xy = input.texcoord.xy * unity_LightmapST.xy + unity_LightmapST.zw;
				#endif

				#if defined(ASE_FOG) || defined(_ADDITIONAL_LIGHTS_VERTEX)
					output.fogFactorAndVertexLight = 0;
					#if defined(ASE_FOG) && !defined(_FOG_FRAGMENT)
						output.fogFactorAndVertexLight.x = ComputeFogFactor(vertexInput.positionCS.z);
					#endif
					#ifdef _ADDITIONAL_LIGHTS_VERTEX
						half3 vertexLight = VertexLighting( vertexInput.positionWS, normalInput.normalWS );
						output.fogFactorAndVertexLight.yzw = vertexLight;
					#endif
				#endif

				#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
					output.shadowCoord = GetShadowCoord( vertexInput );
				#endif

				output.positionCS = vertexInput.positionCS;
				output.clipPosV = vertexInput.positionCS;
				return output;
			}

			#if defined(ASE_TESSELLATION)
			struct VertexControl
			{
				float4 positionOS : INTERNALTESSPOS;
				float3 normalOS : NORMAL;
				float4 tangentOS : TANGENT;
				float4 texcoord : TEXCOORD0;
				float4 texcoord1 : TEXCOORD1;
				float4 texcoord2 : TEXCOORD2;
				
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct TessellationFactors
			{
				float edge[3] : SV_TessFactor;
				float inside : SV_InsideTessFactor;
			};

			VertexControl vert ( Attributes input )
			{
				VertexControl output;
				UNITY_SETUP_INSTANCE_ID(input);
				UNITY_TRANSFER_INSTANCE_ID(input, output);
				output.positionOS = input.positionOS;
				output.normalOS = input.normalOS;
				output.tangentOS = input.tangentOS;
				output.texcoord = input.texcoord;
				output.texcoord1 = input.texcoord1;
				output.texcoord2 = input.texcoord2;
				
				return output;
			}

			TessellationFactors TessellationFunction (InputPatch<VertexControl,3> input)
			{
				TessellationFactors output;
				float4 tf = 1;
				float tessValue = _TessValue; float tessMin = _TessMin; float tessMax = _TessMax;
				float edgeLength = _TessEdgeLength; float tessMaxDisp = _TessMaxDisp;
				#if defined(ASE_FIXED_TESSELLATION)
				tf = FixedTess( tessValue );
				#elif defined(ASE_DISTANCE_TESSELLATION)
				tf = DistanceBasedTess(input[0].positionOS, input[1].positionOS, input[2].positionOS, tessValue, tessMin, tessMax, GetObjectToWorldMatrix(), _WorldSpaceCameraPos );
				#elif defined(ASE_LENGTH_TESSELLATION)
				tf = EdgeLengthBasedTess(input[0].positionOS, input[1].positionOS, input[2].positionOS, edgeLength, GetObjectToWorldMatrix(), _WorldSpaceCameraPos, _ScreenParams );
				#elif defined(ASE_LENGTH_CULL_TESSELLATION)
				tf = EdgeLengthBasedTessCull(input[0].positionOS, input[1].positionOS, input[2].positionOS, edgeLength, tessMaxDisp, GetObjectToWorldMatrix(), _WorldSpaceCameraPos, _ScreenParams, unity_CameraWorldClipPlanes );
				#endif
				output.edge[0] = tf.x; output.edge[1] = tf.y; output.edge[2] = tf.z; output.inside = tf.w;
				return output;
			}

			[domain("tri")]
			[partitioning("fractional_odd")]
			[outputtopology("triangle_cw")]
			[patchconstantfunc("TessellationFunction")]
			[outputcontrolpoints(3)]
			VertexControl HullFunction(InputPatch<VertexControl, 3> patch, uint id : SV_OutputControlPointID)
			{
				return patch[id];
			}

			[domain("tri")]
			PackedVaryings DomainFunction(TessellationFactors factors, OutputPatch<VertexControl, 3> patch, float3 bary : SV_DomainLocation)
			{
				Attributes output = (Attributes) 0;
				output.positionOS = patch[0].positionOS * bary.x + patch[1].positionOS * bary.y + patch[2].positionOS * bary.z;
				output.normalOS = patch[0].normalOS * bary.x + patch[1].normalOS * bary.y + patch[2].normalOS * bary.z;
				output.tangentOS = patch[0].tangentOS * bary.x + patch[1].tangentOS * bary.y + patch[2].tangentOS * bary.z;
				output.texcoord = patch[0].texcoord * bary.x + patch[1].texcoord * bary.y + patch[2].texcoord * bary.z;
				output.texcoord1 = patch[0].texcoord1 * bary.x + patch[1].texcoord1 * bary.y + patch[2].texcoord1 * bary.z;
				output.texcoord2 = patch[0].texcoord2 * bary.x + patch[1].texcoord2 * bary.y + patch[2].texcoord2 * bary.z;
				
				#if defined(ASE_PHONG_TESSELLATION)
				float3 pp[3];
				for (int i = 0; i < 3; ++i)
					pp[i] = output.positionOS.xyz - patch[i].normalOS * (dot(output.positionOS.xyz, patch[i].normalOS) - dot(patch[i].positionOS.xyz, patch[i].normalOS));
				float phongStrength = _TessPhongStrength;
				output.positionOS.xyz = phongStrength * (pp[0]*bary.x + pp[1]*bary.y + pp[2]*bary.z) + (1.0f-phongStrength) * output.positionOS.xyz;
				#endif
				UNITY_TRANSFER_INSTANCE_ID(patch[0], output);
				return VertexFunction(output);
			}
			#else
			PackedVaryings vert ( Attributes input )
			{
				return VertexFunction( input );
			}
			#endif

			half4 frag ( PackedVaryings input
						#ifdef ASE_DEPTH_WRITE_ON
						,out float outputDepth : ASE_SV_DEPTH
						#endif
						#ifdef _WRITE_RENDERING_LAYERS
						, out float4 outRenderingLayers : SV_Target1
						#endif
						 ) : SV_Target
			{
				UNITY_SETUP_INSTANCE_ID(input);
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

				#if defined(LOD_FADE_CROSSFADE)
					LODFadeCrossFade( input.positionCS );
				#endif

				#if defined(ENABLE_TERRAIN_PERPIXEL_NORMAL)
					float2 sampleCoords = (input.lightmapUVOrVertexSH.zw / _TerrainHeightmapRecipSize.zw + 0.5f) * _TerrainHeightmapRecipSize.xy;
					float3 WorldNormal = TransformObjectToWorldNormal(normalize(SAMPLE_TEXTURE2D(_TerrainNormalmapTexture, sampler_TerrainNormalmapTexture, sampleCoords).rgb * 2 - 1));
					float3 WorldTangent = -cross(GetObjectToWorldMatrix()._13_23_33, WorldNormal);
					float3 WorldBiTangent = cross(WorldNormal, -WorldTangent);
				#else
					float3 WorldNormal = normalize( input.tSpace0.xyz );
					float3 WorldTangent = input.tSpace1.xyz;
					float3 WorldBiTangent = input.tSpace2.xyz;
				#endif

				float3 WorldPosition = float3(input.tSpace0.w,input.tSpace1.w,input.tSpace2.w);
				float3 WorldViewDirection = _WorldSpaceCameraPos.xyz  - WorldPosition;
				float4 ShadowCoords = float4( 0, 0, 0, 0 );

				float4 ClipPos = input.clipPosV;
				float4 ScreenPos = ComputeScreenPos( input.clipPosV );

				float2 NormalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);

				#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
					ShadowCoords = input.shadowCoord;
				#elif defined(MAIN_LIGHT_CALCULATE_SHADOWS)
					ShadowCoords = TransformWorldToShadowCoord( WorldPosition );
				#endif

				WorldViewDirection = SafeNormalize( WorldViewDirection );

				float2 uv_Texture2 = input.ase_texcoord9.xy * _Texture2_ST.xy + _Texture2_ST.zw;
				float4 tex2DNode199 = tex2D( _Texture2, uv_Texture2 );
				float2 uv_Texture7 = input.ase_texcoord9.xy * _Texture7_ST.xy + _Texture7_ST.zw;
				float4 tex2DNode222 = tex2D( _Texture7, uv_Texture7 );
				float3 temp_cast_0 = (tex2DNode222.b).xxx;
				float temp_output_215_0 = saturate( ( 1.0 - ( ( distance( temp_cast_0 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
				float4 lerpResult219 = lerp( float4( 0,0,0,0 ) , ( tex2DNode199 * _GEMS3COLOR ) , temp_output_215_0);
				float3 temp_cast_1 = (tex2DNode222.g).xxx;
				float temp_output_216_0 = saturate( ( 1.0 - ( ( distance( temp_cast_1 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
				float4 lerpResult214 = lerp( lerpResult219 , ( tex2DNode199 * _GEMS2COLOR ) , temp_output_216_0);
				float3 temp_cast_2 = (tex2DNode222.r).xxx;
				float temp_output_213_0 = saturate( ( 1.0 - ( ( distance( temp_cast_2 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
				float4 lerpResult217 = lerp( lerpResult214 , ( tex2DNode199 * _GEMS1COLOR ) , temp_output_213_0);
				float2 uv_Texture4 = input.ase_texcoord9.xy * _Texture4_ST.xy + _Texture4_ST.zw;
				float4 tex2DNode181 = tex2D( _Texture4, uv_Texture4 );
				float3 temp_cast_3 = (tex2DNode181.b).xxx;
				float4 lerpResult182 = lerp( lerpResult217 , ( tex2DNode199 * _FEATHERS3COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_3 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
				float3 temp_cast_4 = (tex2DNode181.g).xxx;
				float4 lerpResult189 = lerp( lerpResult182 , ( tex2DNode199 * _FEATHERS2COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_4 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
				float3 temp_cast_5 = (tex2DNode181.r).xxx;
				float4 lerpResult184 = lerp( lerpResult189 , ( tex2DNode199 * _FEATHERS1COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_5 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
				float2 uv_Texture5 = input.ase_texcoord9.xy * _Texture5_ST.xy + _Texture5_ST.zw;
				float4 tex2DNode170 = tex2D( _Texture5, uv_Texture5 );
				float3 temp_cast_6 = (tex2DNode170.b).xxx;
				float4 lerpResult171 = lerp( lerpResult184 , ( tex2DNode199 * _CLOTH3COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_6 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
				float3 temp_cast_7 = (tex2DNode170.g).xxx;
				float4 lerpResult178 = lerp( lerpResult171 , ( tex2DNode199 * _CLOTH2COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_7 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
				float3 temp_cast_8 = (tex2DNode170.r).xxx;
				float4 lerpResult173 = lerp( lerpResult178 , ( tex2DNode199 * _CLOTH1COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_8 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
				float2 uv_Texture3 = input.ase_texcoord9.xy * _Texture3_ST.xy + _Texture3_ST.zw;
				float4 tex2DNode159 = tex2D( _Texture3, uv_Texture3 );
				float3 temp_cast_9 = (tex2DNode159.b).xxx;
				float temp_output_165_0 = saturate( ( 1.0 - ( ( distance( temp_cast_9 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
				float4 lerpResult160 = lerp( lerpResult173 , ( tex2DNode199 * _LEATHER3COLOR ) , temp_output_165_0);
				float3 temp_cast_10 = (tex2DNode159.g).xxx;
				float temp_output_158_0 = saturate( ( 1.0 - ( ( distance( temp_cast_10 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
				float4 lerpResult167 = lerp( lerpResult160 , ( tex2DNode199 * _LEATHER2COLOR ) , temp_output_158_0);
				float3 temp_cast_11 = (tex2DNode159.r).xxx;
				float temp_output_157_0 = saturate( ( 1.0 - ( ( distance( temp_cast_11 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
				float4 lerpResult162 = lerp( lerpResult167 , ( tex2DNode199 * _LEATHER1COLOR ) , temp_output_157_0);
				float2 uv_Texture6 = input.ase_texcoord9.xy * _Texture6_ST.xy + _Texture6_ST.zw;
				float4 tex2DNode121 = tex2D( _Texture6, uv_Texture6 );
				float3 temp_cast_12 = (tex2DNode121.b).xxx;
				float temp_output_117_0 = saturate( ( 1.0 - ( ( distance( temp_cast_12 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
				float4 lerpResult118 = lerp( lerpResult162 , ( tex2DNode199 * _METAL3COLOR ) , temp_output_117_0);
				float3 temp_cast_13 = (tex2DNode121.g).xxx;
				float temp_output_127_0 = saturate( ( 1.0 - ( ( distance( temp_cast_13 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
				float4 lerpResult128 = lerp( lerpResult118 , ( tex2DNode199 * _METAL2COLOR ) , temp_output_127_0);
				float3 temp_cast_14 = (tex2DNode121.r).xxx;
				float temp_output_123_0 = saturate( ( 1.0 - ( ( distance( temp_cast_14 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
				float4 lerpResult122 = lerp( lerpResult128 , ( tex2DNode199 * _METAL1COLOR ) , temp_output_123_0);
				float2 uv_Texture1 = input.ase_texcoord9.xy * _Texture1_ST.xy + _Texture1_ST.zw;
				float4 tex2DNode144 = tex2D( _Texture1, uv_Texture1 );
				float3 temp_cast_15 = (tex2DNode144.b).xxx;
				float temp_output_145_0 = saturate( ( 1.0 - ( ( distance( temp_cast_15 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
				float4 lerpResult148 = lerp( lerpResult122 , ( tex2DNode199 * _SCARSCOLOR ) , temp_output_145_0);
				float3 temp_cast_16 = (tex2DNode144.g).xxx;
				float temp_output_149_0 = saturate( ( 1.0 - ( ( distance( temp_cast_16 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
				float4 lerpResult151 = lerp( lerpResult148 , ( tex2DNode199 * _LIPSCOLOR ) , temp_output_149_0);
				float3 temp_cast_17 = (tex2DNode144.r).xxx;
				float temp_output_150_0 = saturate( ( 1.0 - ( ( distance( temp_cast_17 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
				float4 lerpResult153 = lerp( lerpResult151 , ( tex2DNode199 * _SCLERACOLOR ) , temp_output_150_0);
				float2 uv_Texture0 = input.ase_texcoord9.xy * _Texture0_ST.xy + _Texture0_ST.zw;
				float4 tex2DNode37 = tex2D( _Texture0, uv_Texture0 );
				float3 temp_cast_18 = (tex2DNode37.b).xxx;
				float temp_output_71_0 = saturate( ( 1.0 - ( ( distance( temp_cast_18 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
				float4 lerpResult73 = lerp( lerpResult153 , ( tex2DNode199 * _EYESCOLOR ) , temp_output_71_0);
				float3 temp_cast_19 = (tex2DNode37.g).xxx;
				float temp_output_67_0 = saturate( ( 1.0 - ( ( distance( temp_cast_19 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
				float4 lerpResult69 = lerp( lerpResult73 , ( tex2DNode199 * _HAIRCOLOR ) , temp_output_67_0);
				float3 temp_cast_20 = (tex2DNode37.r).xxx;
				float temp_output_63_0 = saturate( ( 1.0 - ( ( distance( temp_cast_20 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
				float4 lerpResult62 = lerp( lerpResult69 , ( tex2DNode199 * _SKINCOLOR ) , temp_output_63_0);
				float2 uv1_COATOFARMSMASK10 = input.ase_texcoord9.zw;
				float temp_output_9_0 = ( 1.0 - tex2D( _COATOFARMSMASK, uv1_COATOFARMSMASK10 ).a );
				float4 temp_cast_21 = (temp_output_9_0).xxxx;
				float4 temp_output_1_0_g93 = temp_cast_21;
				float4 color25 = IsGammaSpace() ? float4(0,0,0,0) : float4(0,0,0,0);
				float4 temp_output_2_0_g93 = color25;
				float temp_output_11_0_g93 = distance( temp_output_1_0_g93 , temp_output_2_0_g93 );
				float2 _Vector0 = float2(1.6,1);
				float4 lerpResult21_g93 = lerp( _COATOFARMSCOLOR , temp_output_1_0_g93 , saturate( ( ( temp_output_11_0_g93 - _Vector0.x ) / max( _Vector0.y , 1E-05 ) ) ));
				float4 lerpResult64 = lerp( lerpResult62 , lerpResult21_g93 , ( 1.0 - temp_output_9_0 ));
				
				float lerpResult315 = lerp( 0.0 , _METAL3METALLIC , temp_output_117_0);
				float lerpResult319 = lerp( lerpResult315 , _METAL2METALLIC , temp_output_127_0);
				float lerpResult316 = lerp( lerpResult319 , _METAL1METALLIC , temp_output_123_0);
				
				float lerpResult342 = lerp( 0.0 , _GEMS3SMOOTHNESS , temp_output_215_0);
				float lerpResult338 = lerp( lerpResult342 , _GEMS2SMOOTHNESS , temp_output_216_0);
				float lerpResult340 = lerp( lerpResult338 , _GEMS1SMOOTHNESS , temp_output_213_0);
				float lerpResult336 = lerp( lerpResult340 , _LEATHER3SMOOTHNESS , temp_output_165_0);
				float lerpResult332 = lerp( lerpResult336 , _LEATHER2SMOOTHNESS , temp_output_158_0);
				float lerpResult334 = lerp( lerpResult332 , _LEATHER1SMOOTHNESS , temp_output_157_0);
				float lerpResult327 = lerp( lerpResult334 , _METAL3SMOOTHNESS , temp_output_117_0);
				float lerpResult331 = lerp( lerpResult327 , _METAL2SMOOTHNESS , temp_output_127_0);
				float lerpResult328 = lerp( lerpResult331 , _METAL1SMOOTHNESS , temp_output_123_0);
				float lerpResult321 = lerp( lerpResult328 , _SCARSSMOOTHNESS , temp_output_145_0);
				float lerpResult325 = lerp( lerpResult321 , _LIPSSMOOTHNESS , temp_output_149_0);
				float lerpResult322 = lerp( lerpResult325 , _SCLERASMOOTHNESS , temp_output_150_0);
				float lerpResult306 = lerp( lerpResult322 , _EYESSMOOTHNESS , temp_output_71_0);
				float lerpResult304 = lerp( lerpResult306 , _HAIRSMOOTHNESS , temp_output_67_0);
				float lerpResult302 = lerp( lerpResult304 , _SKINSMOOTHNESS , temp_output_63_0);
				

				float3 BaseColor = lerpResult64.rgb;
				float3 Normal = float3(0, 0, 1);
				float3 Emission = 0;
				float3 Specular = 0.5;
				float Metallic = (( _MetalicOn )?( lerpResult316 ):( 0.0 ));
				float Smoothness = (( _SmoothnessOn )?( lerpResult302 ):( 0.0 ));
				float Occlusion = (1.0 + (_OCCLUSION - 0.0) * (0.5 - 1.0) / (1.0 - 0.0));
				float Alpha = 1;
				float AlphaClipThreshold = 0.5;
				float AlphaClipThresholdShadow = 0.5;
				float3 BakedGI = 0;
				float3 RefractionColor = 1;
				float RefractionIndex = 1;
				float3 Transmission = 1;
				float3 Translucency = 1;

				#ifdef ASE_DEPTH_WRITE_ON
					float DepthValue = input.positionCS.z;
				#endif

				#ifdef _CLEARCOAT
					float CoatMask = 0;
					float CoatSmoothness = 0;
				#endif

				#ifdef _ALPHATEST_ON
					clip(Alpha - AlphaClipThreshold);
				#endif

				InputData inputData = (InputData)0;
				inputData.positionWS = WorldPosition;
				inputData.positionCS = input.positionCS;
				inputData.viewDirectionWS = WorldViewDirection;

				#ifdef _NORMALMAP
						#if _NORMAL_DROPOFF_TS
							inputData.normalWS = TransformTangentToWorld(Normal, half3x3(WorldTangent, WorldBiTangent, WorldNormal));
						#elif _NORMAL_DROPOFF_OS
							inputData.normalWS = TransformObjectToWorldNormal(Normal);
						#elif _NORMAL_DROPOFF_WS
							inputData.normalWS = Normal;
						#endif
					inputData.normalWS = NormalizeNormalPerPixel(inputData.normalWS);
				#else
					inputData.normalWS = WorldNormal;
				#endif

				#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
					inputData.shadowCoord = ShadowCoords;
				#elif defined(MAIN_LIGHT_CALCULATE_SHADOWS)
					inputData.shadowCoord = TransformWorldToShadowCoord(inputData.positionWS);
				#else
					inputData.shadowCoord = float4(0, 0, 0, 0);
				#endif

				#ifdef ASE_FOG
					inputData.fogCoord = InitializeInputDataFog(float4(inputData.positionWS, 1.0), input.fogFactorAndVertexLight.x);
				#endif
				#ifdef _ADDITIONAL_LIGHTS_VERTEX
					inputData.vertexLighting = input.fogFactorAndVertexLight.yzw;
				#endif

				#if defined(ENABLE_TERRAIN_PERPIXEL_NORMAL)
					float3 SH = SampleSH(inputData.normalWS.xyz);
				#else
					float3 SH = input.lightmapUVOrVertexSH.xyz;
				#endif

				#if defined(DYNAMICLIGHTMAP_ON)
					inputData.bakedGI = SAMPLE_GI(input.lightmapUVOrVertexSH.xy, input.dynamicLightmapUV.xy, SH, inputData.normalWS);
					inputData.shadowMask = SAMPLE_SHADOWMASK(input.lightmapUVOrVertexSH.xy);
				#elif !defined(LIGHTMAP_ON) && (defined(PROBE_VOLUMES_L1) || defined(PROBE_VOLUMES_L2))
					inputData.bakedGI = SAMPLE_GI( SH, GetAbsolutePositionWS(inputData.positionWS),
						inputData.normalWS,
						inputData.viewDirectionWS,
						input.positionCS.xy,
						input.probeOcclusion,
						inputData.shadowMask );
				#else
					inputData.bakedGI = SAMPLE_GI(input.lightmapUVOrVertexSH.xy, SH, inputData.normalWS);
					inputData.shadowMask = SAMPLE_SHADOWMASK(input.lightmapUVOrVertexSH.xy);
				#endif

				#ifdef ASE_BAKEDGI
					inputData.bakedGI = BakedGI;
				#endif

				inputData.normalizedScreenSpaceUV = NormalizedScreenSpaceUV;

				#if defined(DEBUG_DISPLAY)
					#if defined(DYNAMICLIGHTMAP_ON)
						inputData.dynamicLightmapUV = input.dynamicLightmapUV.xy;
					#endif
					#if defined(LIGHTMAP_ON)
						inputData.staticLightmapUV = input.lightmapUVOrVertexSH.xy;
					#else
						inputData.vertexSH = SH;
					#endif
					#if defined(USE_APV_PROBE_OCCLUSION)
						inputData.probeOcclusion = input.probeOcclusion;
					#endif
				#endif

				SurfaceData surfaceData;
				surfaceData.albedo              = BaseColor;
				surfaceData.metallic            = saturate(Metallic);
				surfaceData.specular            = Specular;
				surfaceData.smoothness          = saturate(Smoothness),
				surfaceData.occlusion           = Occlusion,
				surfaceData.emission            = Emission,
				surfaceData.alpha               = saturate(Alpha);
				surfaceData.normalTS            = Normal;
				surfaceData.clearCoatMask       = 0;
				surfaceData.clearCoatSmoothness = 1;

				#ifdef _CLEARCOAT
					surfaceData.clearCoatMask       = saturate(CoatMask);
					surfaceData.clearCoatSmoothness = saturate(CoatSmoothness);
				#endif

				#ifdef _DBUFFER
					ApplyDecalToSurfaceData(input.positionCS, surfaceData, inputData);
				#endif

				#ifdef _ASE_LIGHTING_SIMPLE
					half4 color = UniversalFragmentBlinnPhong( inputData, surfaceData);
				#else
					half4 color = UniversalFragmentPBR( inputData, surfaceData);
				#endif

				#ifdef ASE_TRANSMISSION
				{
					float shadow = _TransmissionShadow;

					#define SUM_LIGHT_TRANSMISSION(Light)\
						float3 atten = Light.color * Light.distanceAttenuation;\
						atten = lerp( atten, atten * Light.shadowAttenuation, shadow );\
						half3 transmission = max( 0, -dot( inputData.normalWS, Light.direction ) ) * atten * Transmission;\
						color.rgb += BaseColor * transmission;

					SUM_LIGHT_TRANSMISSION( GetMainLight( inputData.shadowCoord ) );

					#if defined(_ADDITIONAL_LIGHTS)
						uint meshRenderingLayers = GetMeshRenderingLayer();
						uint pixelLightCount = GetAdditionalLightsCount();
						#if USE_FORWARD_PLUS
							[loop] for (uint lightIndex = 0; lightIndex < min(URP_FP_DIRECTIONAL_LIGHTS_COUNT, MAX_VISIBLE_LIGHTS); lightIndex++)
							{
								FORWARD_PLUS_SUBTRACTIVE_LIGHT_CHECK

								Light light = GetAdditionalLight(lightIndex, inputData.positionWS, inputData.shadowMask);
								#ifdef _LIGHT_LAYERS
								if (IsMatchingLightLayer(light.layerMask, meshRenderingLayers))
								#endif
								{
									SUM_LIGHT_TRANSMISSION( light );
								}
							}
						#endif
						LIGHT_LOOP_BEGIN( pixelLightCount )
							Light light = GetAdditionalLight(lightIndex, inputData.positionWS, inputData.shadowMask);
							#ifdef _LIGHT_LAYERS
							if (IsMatchingLightLayer(light.layerMask, meshRenderingLayers))
							#endif
							{
								SUM_LIGHT_TRANSMISSION( light );
							}
						LIGHT_LOOP_END
					#endif
				}
				#endif

				#ifdef ASE_TRANSLUCENCY
				{
					float shadow = _TransShadow;
					float normal = _TransNormal;
					float scattering = _TransScattering;
					float direct = _TransDirect;
					float ambient = _TransAmbient;
					float strength = _TransStrength;

					#define SUM_LIGHT_TRANSLUCENCY(Light)\
						float3 atten = Light.color * Light.distanceAttenuation;\
						atten = lerp( atten, atten * Light.shadowAttenuation, shadow );\
						half3 lightDir = Light.direction + inputData.normalWS * normal;\
						half VdotL = pow( saturate( dot( inputData.viewDirectionWS, -lightDir ) ), scattering );\
						half3 translucency = atten * ( VdotL * direct + inputData.bakedGI * ambient ) * Translucency;\
						color.rgb += BaseColor * translucency * strength;

					SUM_LIGHT_TRANSLUCENCY( GetMainLight( inputData.shadowCoord ) );

					#if defined(_ADDITIONAL_LIGHTS)
						uint meshRenderingLayers = GetMeshRenderingLayer();
						uint pixelLightCount = GetAdditionalLightsCount();
						#if USE_FORWARD_PLUS
							[loop] for (uint lightIndex = 0; lightIndex < min(URP_FP_DIRECTIONAL_LIGHTS_COUNT, MAX_VISIBLE_LIGHTS); lightIndex++)
							{
								FORWARD_PLUS_SUBTRACTIVE_LIGHT_CHECK

								Light light = GetAdditionalLight(lightIndex, inputData.positionWS, inputData.shadowMask);
								#ifdef _LIGHT_LAYERS
								if (IsMatchingLightLayer(light.layerMask, meshRenderingLayers))
								#endif
								{
									SUM_LIGHT_TRANSLUCENCY( light );
								}
							}
						#endif
						LIGHT_LOOP_BEGIN( pixelLightCount )
							Light light = GetAdditionalLight(lightIndex, inputData.positionWS, inputData.shadowMask);
							#ifdef _LIGHT_LAYERS
							if (IsMatchingLightLayer(light.layerMask, meshRenderingLayers))
							#endif
							{
								SUM_LIGHT_TRANSLUCENCY( light );
							}
						LIGHT_LOOP_END
					#endif
				}
				#endif

				#ifdef ASE_REFRACTION
					float4 projScreenPos = ScreenPos / ScreenPos.w;
					float3 refractionOffset = ( RefractionIndex - 1.0 ) * mul( UNITY_MATRIX_V, float4( WorldNormal,0 ) ).xyz * ( 1.0 - dot( WorldNormal, WorldViewDirection ) );
					projScreenPos.xy += refractionOffset.xy;
					float3 refraction = SHADERGRAPH_SAMPLE_SCENE_COLOR( projScreenPos.xy ) * RefractionColor;
					color.rgb = lerp( refraction, color.rgb, color.a );
					color.a = 1;
				#endif

				#ifdef ASE_FINAL_COLOR_ALPHA_MULTIPLY
					color.rgb *= color.a;
				#endif

				#ifdef ASE_FOG
					#ifdef TERRAIN_SPLAT_ADDPASS
						color.rgb = MixFogColor(color.rgb, half3(0,0,0), inputData.fogCoord);
					#else
						color.rgb = MixFog(color.rgb, inputData.fogCoord);
					#endif
				#endif

				#ifdef ASE_DEPTH_WRITE_ON
					outputDepth = DepthValue;
				#endif

				#ifdef _WRITE_RENDERING_LAYERS
					uint renderingLayers = GetMeshRenderingLayer();
					outRenderingLayers = float4( EncodeMeshRenderingLayer( renderingLayers ), 0, 0, 0 );
				#endif

				return color;
			}
			ENDHLSL
		}

		
//		Pass
//		{
//			
//			Name "ShadowCaster"
//			Tags { "LightMode"="ShadowCaster" }
//
//			ZWrite On
//			ZTest LEqual
//			AlphaToMask Off
//			ColorMask 0
//
//			HLSLPROGRAM
//
//			#pragma multi_compile _ALPHATEST_ON
//			#define _NORMAL_DROPOFF_TS 1
//			#pragma multi_compile_instancing
//			#pragma multi_compile _ LOD_FADE_CROSSFADE
//			#define ASE_FOG 1
//			#define ASE_VERSION 19800
//			#define ASE_SRP_VERSION 170003
//
//
//			#pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
//
//			#pragma vertex vert
//			#pragma fragment frag
//
//			#if defined(_SPECULAR_SETUP) && defined(_ASE_LIGHTING_SIMPLE)
//				#define _SPECULAR_COLOR 1
//			#endif
//
//			#define SHADERPASS SHADERPASS_SHADOWCASTER
//
//			#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Texture.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Input.hlsl"
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/TextureStack.hlsl"
//            #include_with_pragmas "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRenderingKeywords.hlsl"
//            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRendering.hlsl"
//            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/DebugMipmapStreamingMacros.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ShaderGraphFunctions.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/ShaderPass.hlsl"
//
//			#if defined(LOD_FADE_CROSSFADE)
//            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/LODCrossFade.hlsl"
//            #endif
//
//			
//
//			#if defined(ASE_EARLY_Z_DEPTH_OPTIMIZE) && (SHADER_TARGET >= 45)
//				#define ASE_SV_DEPTH SV_DepthLessEqual
//				#define ASE_SV_POSITION_QUALIFIERS linear noperspective centroid
//			#else
//				#define ASE_SV_DEPTH SV_Depth
//				#define ASE_SV_POSITION_QUALIFIERS
//			#endif
//
//			struct Attributes
//			{
//				float4 positionOS : POSITION;
//				float3 normalOS : NORMAL;
//				
//				UNITY_VERTEX_INPUT_INSTANCE_ID
//			};
//
//			struct PackedVaryings
//			{
//				ASE_SV_POSITION_QUALIFIERS float4 positionCS : SV_POSITION;
//				float4 clipPosV : TEXCOORD0;
//				float3 positionWS : TEXCOORD1;
//				#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR) && defined(ASE_NEEDS_FRAG_SHADOWCOORDS)
//					float4 shadowCoord : TEXCOORD2;
//				#endif
//				
//				UNITY_VERTEX_INPUT_INSTANCE_ID
//				UNITY_VERTEX_OUTPUT_STEREO
//			};
//
//			CBUFFER_START(UnityPerMaterial)
//			float4 _Texture2_ST;
//			float4 _COATOFARMSCOLOR;
//			float4 _SKINCOLOR;
//			float4 _HAIRCOLOR;
//			float4 _Texture0_ST;
//			float4 _SCLERACOLOR;
//			float4 _LIPSCOLOR;
//			float4 _Texture1_ST;
//			float4 _SCARSCOLOR;
//			float4 _METAL1COLOR;
//			float4 _METAL2COLOR;
//			float4 _Texture6_ST;
//			float4 _METAL3COLOR;
//			float4 _LEATHER1COLOR;
//			float4 _LEATHER2COLOR;
//			float4 _EYESCOLOR;
//			float4 _LEATHER3COLOR;
//			float4 _Texture3_ST;
//			float4 _GEMS3COLOR;
//			float4 _Texture7_ST;
//			float4 _GEMS1COLOR;
//			float4 _FEATHERS3COLOR;
//			float4 _Texture4_ST;
//			float4 _GEMS2COLOR;
//			float4 _FEATHERS1COLOR;
//			float4 _CLOTH3COLOR;
//			float4 _Texture5_ST;
//			float4 _CLOTH2COLOR;
//			float4 _CLOTH1COLOR;
//			float4 _FEATHERS2COLOR;
//			float _HAIRSMOOTHNESS;
//			float _METAL3SMOOTHNESS;
//			float _EYESSMOOTHNESS;
//			float _SCLERASMOOTHNESS;
//			float _LIPSSMOOTHNESS;
//			float _SCARSSMOOTHNESS;
//			float _METAL1SMOOTHNESS;
//			float _METAL2SMOOTHNESS;
//			float _LEATHER1SMOOTHNESS;
//			float _METAL1METALLIC;
//			float _LEATHER3SMOOTHNESS;
//			float _GEMS1SMOOTHNESS;
//			float _GEMS2SMOOTHNESS;
//			float _GEMS3SMOOTHNESS;
//			float _SmoothnessOn;
//			float _METAL2METALLIC;
//			float _METAL3METALLIC;
//			float _MetalicOn;
//			float _SKINSMOOTHNESS;
//			float _LEATHER2SMOOTHNESS;
//			float _OCCLUSION;
//			#ifdef ASE_TRANSMISSION
//				float _TransmissionShadow;
//			#endif
//			#ifdef ASE_TRANSLUCENCY
//				float _TransStrength;
//				float _TransNormal;
//				float _TransScattering;
//				float _TransDirect;
//				float _TransAmbient;
//				float _TransShadow;
//			#endif
//			#ifdef ASE_TESSELLATION
//				float _TessPhongStrength;
//				float _TessValue;
//				float _TessMin;
//				float _TessMax;
//				float _TessEdgeLength;
//				float _TessMaxDisp;
//			#endif
//			CBUFFER_END
//
//			#ifdef SCENEPICKINGPASS
//				float4 _SelectionID;
//			#endif
//
//			#ifdef SCENESELECTIONPASS
//				int _ObjectId;
//				int _PassValue;
//			#endif
//
//			
//
//			
//			float3 _LightDirection;
//			float3 _LightPosition;
//
//			PackedVaryings VertexFunction( Attributes input )
//			{
//				PackedVaryings output;
//				UNITY_SETUP_INSTANCE_ID(input);
//				UNITY_TRANSFER_INSTANCE_ID(input, output);
//				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO( output );
//
//				
//
//				#ifdef ASE_ABSOLUTE_VERTEX_POS
//					float3 defaultVertexValue = input.positionOS.xyz;
//				#else
//					float3 defaultVertexValue = float3(0, 0, 0);
//				#endif
//
//				float3 vertexValue = defaultVertexValue;
//				#ifdef ASE_ABSOLUTE_VERTEX_POS
//					input.positionOS.xyz = vertexValue;
//				#else
//					input.positionOS.xyz += vertexValue;
//				#endif
//
//				input.normalOS = input.normalOS;
//
//				float3 positionWS = TransformObjectToWorld( input.positionOS.xyz );
//				float3 normalWS = TransformObjectToWorldDir(input.normalOS);
//
//				#if _CASTING_PUNCTUAL_LIGHT_SHADOW
//					float3 lightDirectionWS = normalize(_LightPosition - positionWS);
//				#else
//					float3 lightDirectionWS = _LightDirection;
//				#endif
//
//				float4 positionCS = TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, lightDirectionWS));
//
//				//code for UNITY_REVERSED_Z is moved into Shadows.hlsl from 6000.0.22 and or higher
//				positionCS = ApplyShadowClamping(positionCS);
//
//				#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR) && defined(ASE_NEEDS_FRAG_SHADOWCOORDS)
//					VertexPositionInputs vertexInput = (VertexPositionInputs)0;
//					vertexInput.positionWS = positionWS;
//					vertexInput.positionCS = positionCS;
//					output.shadowCoord = GetShadowCoord( vertexInput );
//				#endif
//
//				output.positionCS = positionCS;
//				output.clipPosV = positionCS;
//				output.positionWS = positionWS;
//				return output;
//			}
//
//			#if defined(ASE_TESSELLATION)
//			struct VertexControl
//			{
//				float4 positionOS : INTERNALTESSPOS;
//				float3 normalOS : NORMAL;
//				
//				UNITY_VERTEX_INPUT_INSTANCE_ID
//			};
//
//			struct TessellationFactors
//			{
//				float edge[3] : SV_TessFactor;
//				float inside : SV_InsideTessFactor;
//			};
//
//			VertexControl vert ( Attributes input )
//			{
//				VertexControl output;
//				UNITY_SETUP_INSTANCE_ID(input);
//				UNITY_TRANSFER_INSTANCE_ID(input, output);
//				output.positionOS = input.positionOS;
//				output.normalOS = input.normalOS;
//				
//				return output;
//			}
//
//			TessellationFactors TessellationFunction (InputPatch<VertexControl,3> input)
//			{
//				TessellationFactors output;
//				float4 tf = 1;
//				float tessValue = _TessValue; float tessMin = _TessMin; float tessMax = _TessMax;
//				float edgeLength = _TessEdgeLength; float tessMaxDisp = _TessMaxDisp;
//				#if defined(ASE_FIXED_TESSELLATION)
//				tf = FixedTess( tessValue );
//				#elif defined(ASE_DISTANCE_TESSELLATION)
//				tf = DistanceBasedTess(input[0].positionOS, input[1].positionOS, input[2].positionOS, tessValue, tessMin, tessMax, GetObjectToWorldMatrix(), _WorldSpaceCameraPos );
//				#elif defined(ASE_LENGTH_TESSELLATION)
//				tf = EdgeLengthBasedTess(input[0].positionOS, input[1].positionOS, input[2].positionOS, edgeLength, GetObjectToWorldMatrix(), _WorldSpaceCameraPos, _ScreenParams );
//				#elif defined(ASE_LENGTH_CULL_TESSELLATION)
//				tf = EdgeLengthBasedTessCull(input[0].positionOS, input[1].positionOS, input[2].positionOS, edgeLength, tessMaxDisp, GetObjectToWorldMatrix(), _WorldSpaceCameraPos, _ScreenParams, unity_CameraWorldClipPlanes );
//				#endif
//				output.edge[0] = tf.x; output.edge[1] = tf.y; output.edge[2] = tf.z; output.inside = tf.w;
//				return output;
//			}
//
//			[domain("tri")]
//			[partitioning("fractional_odd")]
//			[outputtopology("triangle_cw")]
//			[patchconstantfunc("TessellationFunction")]
//			[outputcontrolpoints(3)]
//			VertexControl HullFunction(InputPatch<VertexControl, 3> patch, uint id : SV_OutputControlPointID)
//			{
//				return patch[id];
//			}
//
//			[domain("tri")]
//			PackedVaryings DomainFunction(TessellationFactors factors, OutputPatch<VertexControl, 3> patch, float3 bary : SV_DomainLocation)
//			{
//				Attributes output = (Attributes) 0;
//				output.positionOS = patch[0].positionOS * bary.x + patch[1].positionOS * bary.y + patch[2].positionOS * bary.z;
//				output.normalOS = patch[0].normalOS * bary.x + patch[1].normalOS * bary.y + patch[2].normalOS * bary.z;
//				
//				#if defined(ASE_PHONG_TESSELLATION)
//				float3 pp[3];
//				for (int i = 0; i < 3; ++i)
//					pp[i] = output.positionOS.xyz - patch[i].normalOS * (dot(output.positionOS.xyz, patch[i].normalOS) - dot(patch[i].positionOS.xyz, patch[i].normalOS));
//				float phongStrength = _TessPhongStrength;
//				output.positionOS.xyz = phongStrength * (pp[0]*bary.x + pp[1]*bary.y + pp[2]*bary.z) + (1.0f-phongStrength) * output.positionOS.xyz;
//				#endif
//				UNITY_TRANSFER_INSTANCE_ID(patch[0], output);
//				return VertexFunction(output);
//			}
//			#else
//			PackedVaryings vert ( Attributes input )
//			{
//				return VertexFunction( input );
//			}
//			#endif
//
//			half4 frag(	PackedVaryings input
//						#ifdef ASE_DEPTH_WRITE_ON
//						,out float outputDepth : ASE_SV_DEPTH
//						#endif
//						 ) : SV_Target
//			{
//				UNITY_SETUP_INSTANCE_ID( input );
//				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX( input );
//
//				float3 WorldPosition = input.positionWS;
//				float4 ShadowCoords = float4( 0, 0, 0, 0 );
//				float4 ClipPos = input.clipPosV;
//				float4 ScreenPos = ComputeScreenPos( input.clipPosV );
//
//				#if defined(ASE_NEEDS_FRAG_SHADOWCOORDS)
//					#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
//						ShadowCoords = input.shadowCoord;
//					#elif defined(MAIN_LIGHT_CALCULATE_SHADOWS)
//						ShadowCoords = TransformWorldToShadowCoord( WorldPosition );
//					#endif
//				#endif
//
//				
//
//				float Alpha = 1;
//				float AlphaClipThreshold = 0.5;
//				float AlphaClipThresholdShadow = 0.5;
//
//				#ifdef ASE_DEPTH_WRITE_ON
//					float DepthValue = input.positionCS.z;
//				#endif
//
//				#ifdef _ALPHATEST_ON
//					#ifdef _ALPHATEST_SHADOW_ON
//						clip(Alpha - AlphaClipThresholdShadow);
//					#else
//						clip(Alpha - AlphaClipThreshold);
//					#endif
//				#endif
//
//				#if defined(LOD_FADE_CROSSFADE)
//					LODFadeCrossFade( input.positionCS );
//				#endif
//
//				#ifdef ASE_DEPTH_WRITE_ON
//					outputDepth = DepthValue;
//				#endif
//
//				return 0;
//			}
//			ENDHLSL
//		}

		
//		Pass
//		{
//			
//			Name "DepthOnly"
//			Tags { "LightMode"="DepthOnly" }
//
//			ZWrite On
//			ColorMask 0
//			AlphaToMask Off
//
//			HLSLPROGRAM
//
//			#pragma multi_compile _ALPHATEST_ON
//			#define _NORMAL_DROPOFF_TS 1
//			#pragma multi_compile_instancing
//			#pragma multi_compile _ LOD_FADE_CROSSFADE
//			#define ASE_FOG 1
//			#define ASE_VERSION 19800
//			#define ASE_SRP_VERSION 170003
//
//
//			#pragma vertex vert
//			#pragma fragment frag
//
//			#if defined(_SPECULAR_SETUP) && defined(_ASE_LIGHTING_SIMPLE)
//				#define _SPECULAR_COLOR 1
//			#endif
//
//			#define SHADERPASS SHADERPASS_DEPTHONLY
//
//			#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Texture.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Input.hlsl"
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/TextureStack.hlsl"
//            #include_with_pragmas "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRenderingKeywords.hlsl"
//            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRendering.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ShaderGraphFunctions.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/ShaderPass.hlsl"
//
//			#if defined(LOD_FADE_CROSSFADE)
//            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/LODCrossFade.hlsl"
//            #endif
//
//			
//
//			#if defined(ASE_EARLY_Z_DEPTH_OPTIMIZE) && (SHADER_TARGET >= 45)
//				#define ASE_SV_DEPTH SV_DepthLessEqual
//				#define ASE_SV_POSITION_QUALIFIERS linear noperspective centroid
//			#else
//				#define ASE_SV_DEPTH SV_Depth
//				#define ASE_SV_POSITION_QUALIFIERS
//			#endif
//
//			struct Attributes
//			{
//				float4 positionOS : POSITION;
//				float3 normalOS : NORMAL;
//				
//				UNITY_VERTEX_INPUT_INSTANCE_ID
//			};
//
//			struct PackedVaryings
//			{
//				ASE_SV_POSITION_QUALIFIERS float4 positionCS : SV_POSITION;
//				float4 clipPosV : TEXCOORD0;
//				float3 positionWS : TEXCOORD1;
//				#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR) && defined(ASE_NEEDS_FRAG_SHADOWCOORDS)
//					float4 shadowCoord : TEXCOORD2;
//				#endif
//				
//				UNITY_VERTEX_INPUT_INSTANCE_ID
//				UNITY_VERTEX_OUTPUT_STEREO
//			};
//
//			CBUFFER_START(UnityPerMaterial)
//			float4 _Texture2_ST;
//			float4 _COATOFARMSCOLOR;
//			float4 _SKINCOLOR;
//			float4 _HAIRCOLOR;
//			float4 _Texture0_ST;
//			float4 _SCLERACOLOR;
//			float4 _LIPSCOLOR;
//			float4 _Texture1_ST;
//			float4 _SCARSCOLOR;
//			float4 _METAL1COLOR;
//			float4 _METAL2COLOR;
//			float4 _Texture6_ST;
//			float4 _METAL3COLOR;
//			float4 _LEATHER1COLOR;
//			float4 _LEATHER2COLOR;
//			float4 _EYESCOLOR;
//			float4 _LEATHER3COLOR;
//			float4 _Texture3_ST;
//			float4 _GEMS3COLOR;
//			float4 _Texture7_ST;
//			float4 _GEMS1COLOR;
//			float4 _FEATHERS3COLOR;
//			float4 _Texture4_ST;
//			float4 _GEMS2COLOR;
//			float4 _FEATHERS1COLOR;
//			float4 _CLOTH3COLOR;
//			float4 _Texture5_ST;
//			float4 _CLOTH2COLOR;
//			float4 _CLOTH1COLOR;
//			float4 _FEATHERS2COLOR;
//			float _HAIRSMOOTHNESS;
//			float _METAL3SMOOTHNESS;
//			float _EYESSMOOTHNESS;
//			float _SCLERASMOOTHNESS;
//			float _LIPSSMOOTHNESS;
//			float _SCARSSMOOTHNESS;
//			float _METAL1SMOOTHNESS;
//			float _METAL2SMOOTHNESS;
//			float _LEATHER1SMOOTHNESS;
//			float _METAL1METALLIC;
//			float _LEATHER3SMOOTHNESS;
//			float _GEMS1SMOOTHNESS;
//			float _GEMS2SMOOTHNESS;
//			float _GEMS3SMOOTHNESS;
//			float _SmoothnessOn;
//			float _METAL2METALLIC;
//			float _METAL3METALLIC;
//			float _MetalicOn;
//			float _SKINSMOOTHNESS;
//			float _LEATHER2SMOOTHNESS;
//			float _OCCLUSION;
//			#ifdef ASE_TRANSMISSION
//				float _TransmissionShadow;
//			#endif
//			#ifdef ASE_TRANSLUCENCY
//				float _TransStrength;
//				float _TransNormal;
//				float _TransScattering;
//				float _TransDirect;
//				float _TransAmbient;
//				float _TransShadow;
//			#endif
//			#ifdef ASE_TESSELLATION
//				float _TessPhongStrength;
//				float _TessValue;
//				float _TessMin;
//				float _TessMax;
//				float _TessEdgeLength;
//				float _TessMaxDisp;
//			#endif
//			CBUFFER_END
//
//			#ifdef SCENEPICKINGPASS
//				float4 _SelectionID;
//			#endif
//
//			#ifdef SCENESELECTIONPASS
//				int _ObjectId;
//				int _PassValue;
//			#endif
//
//			
//
//			
//			PackedVaryings VertexFunction( Attributes input  )
//			{
//				PackedVaryings output = (PackedVaryings)0;
//				UNITY_SETUP_INSTANCE_ID(input);
//				UNITY_TRANSFER_INSTANCE_ID(input, output);
//				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
//
//				
//
//				#ifdef ASE_ABSOLUTE_VERTEX_POS
//					float3 defaultVertexValue = input.positionOS.xyz;
//				#else
//					float3 defaultVertexValue = float3(0, 0, 0);
//				#endif
//
//				float3 vertexValue = defaultVertexValue;
//
//				#ifdef ASE_ABSOLUTE_VERTEX_POS
//					input.positionOS.xyz = vertexValue;
//				#else
//					input.positionOS.xyz += vertexValue;
//				#endif
//
//				input.normalOS = input.normalOS;
//
//				VertexPositionInputs vertexInput = GetVertexPositionInputs( input.positionOS.xyz );
//
//				#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR) && defined(ASE_NEEDS_FRAG_SHADOWCOORDS)
//					output.shadowCoord = GetShadowCoord( vertexInput );
//				#endif
//
//				output.positionCS = vertexInput.positionCS;
//				output.clipPosV = vertexInput.positionCS;
//				output.positionWS = vertexInput.positionWS;
//				return output;
//			}
//
//			#if defined(ASE_TESSELLATION)
//			struct VertexControl
//			{
//				float4 positionOS : INTERNALTESSPOS;
//				float3 normalOS : NORMAL;
//				
//				UNITY_VERTEX_INPUT_INSTANCE_ID
//			};
//
//			struct TessellationFactors
//			{
//				float edge[3] : SV_TessFactor;
//				float inside : SV_InsideTessFactor;
//			};
//
//			VertexControl vert ( Attributes input )
//			{
//				VertexControl output;
//				UNITY_SETUP_INSTANCE_ID(input);
//				UNITY_TRANSFER_INSTANCE_ID(input, output);
//				output.positionOS = input.positionOS;
//				output.normalOS = input.normalOS;
//				
//				return output;
//			}
//
//			TessellationFactors TessellationFunction (InputPatch<VertexControl,3> input)
//			{
//				TessellationFactors output;
//				float4 tf = 1;
//				float tessValue = _TessValue; float tessMin = _TessMin; float tessMax = _TessMax;
//				float edgeLength = _TessEdgeLength; float tessMaxDisp = _TessMaxDisp;
//				#if defined(ASE_FIXED_TESSELLATION)
//				tf = FixedTess( tessValue );
//				#elif defined(ASE_DISTANCE_TESSELLATION)
//				tf = DistanceBasedTess(input[0].positionOS, input[1].positionOS, input[2].positionOS, tessValue, tessMin, tessMax, GetObjectToWorldMatrix(), _WorldSpaceCameraPos );
//				#elif defined(ASE_LENGTH_TESSELLATION)
//				tf = EdgeLengthBasedTess(input[0].positionOS, input[1].positionOS, input[2].positionOS, edgeLength, GetObjectToWorldMatrix(), _WorldSpaceCameraPos, _ScreenParams );
//				#elif defined(ASE_LENGTH_CULL_TESSELLATION)
//				tf = EdgeLengthBasedTessCull(input[0].positionOS, input[1].positionOS, input[2].positionOS, edgeLength, tessMaxDisp, GetObjectToWorldMatrix(), _WorldSpaceCameraPos, _ScreenParams, unity_CameraWorldClipPlanes );
//				#endif
//				output.edge[0] = tf.x; output.edge[1] = tf.y; output.edge[2] = tf.z; output.inside = tf.w;
//				return output;
//			}
//
//			[domain("tri")]
//			[partitioning("fractional_odd")]
//			[outputtopology("triangle_cw")]
//			[patchconstantfunc("TessellationFunction")]
//			[outputcontrolpoints(3)]
//			VertexControl HullFunction(InputPatch<VertexControl, 3> patch, uint id : SV_OutputControlPointID)
//			{
//				return patch[id];
//			}
//
//			[domain("tri")]
//			PackedVaryings DomainFunction(TessellationFactors factors, OutputPatch<VertexControl, 3> patch, float3 bary : SV_DomainLocation)
//			{
//				Attributes output = (Attributes) 0;
//				output.positionOS = patch[0].positionOS * bary.x + patch[1].positionOS * bary.y + patch[2].positionOS * bary.z;
//				output.normalOS = patch[0].normalOS * bary.x + patch[1].normalOS * bary.y + patch[2].normalOS * bary.z;
//				
//				#if defined(ASE_PHONG_TESSELLATION)
//				float3 pp[3];
//				for (int i = 0; i < 3; ++i)
//					pp[i] = output.positionOS.xyz - patch[i].normalOS * (dot(output.positionOS.xyz, patch[i].normalOS) - dot(patch[i].positionOS.xyz, patch[i].normalOS));
//				float phongStrength = _TessPhongStrength;
//				output.positionOS.xyz = phongStrength * (pp[0]*bary.x + pp[1]*bary.y + pp[2]*bary.z) + (1.0f-phongStrength) * output.positionOS.xyz;
//				#endif
//				UNITY_TRANSFER_INSTANCE_ID(patch[0], output);
//				return VertexFunction(output);
//			}
//			#else
//			PackedVaryings vert ( Attributes input )
//			{
//				return VertexFunction( input );
//			}
//			#endif
//
//			half4 frag(	PackedVaryings input
//						#ifdef ASE_DEPTH_WRITE_ON
//						,out float outputDepth : ASE_SV_DEPTH
//						#endif
//						 ) : SV_Target
//			{
//				UNITY_SETUP_INSTANCE_ID(input);
//				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX( input );
//
//				float3 WorldPosition = input.positionWS;
//				float4 ShadowCoords = float4( 0, 0, 0, 0 );
//				float4 ClipPos = input.clipPosV;
//				float4 ScreenPos = ComputeScreenPos( input.clipPosV );
//
//				#if defined(ASE_NEEDS_FRAG_SHADOWCOORDS)
//					#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
//						ShadowCoords = input.shadowCoord;
//					#elif defined(MAIN_LIGHT_CALCULATE_SHADOWS)
//						ShadowCoords = TransformWorldToShadowCoord( WorldPosition );
//					#endif
//				#endif
//
//				
//
//				float Alpha = 1;
//				float AlphaClipThreshold = 0.5;
//
//				#ifdef ASE_DEPTH_WRITE_ON
//					float DepthValue = input.positionCS.z;
//				#endif
//
//				#ifdef _ALPHATEST_ON
//					clip(Alpha - AlphaClipThreshold);
//				#endif
//
//				#if defined(LOD_FADE_CROSSFADE)
//					LODFadeCrossFade( input.positionCS );
//				#endif
//
//				#ifdef ASE_DEPTH_WRITE_ON
//					outputDepth = DepthValue;
//				#endif
//
//				return 0;
//			}
//			ENDHLSL
//		}
//
//		
//		Pass
//		{
//			
//			Name "Meta"
//			Tags { "LightMode"="Meta" }
//
//			Cull Off
//
//			HLSLPROGRAM
//			#pragma multi_compile_fragment _ALPHATEST_ON
//			#define _NORMAL_DROPOFF_TS 1
//			#define ASE_FOG 1
//			#define ASE_VERSION 19800
//			#define ASE_SRP_VERSION 170003
//
//			#pragma shader_feature EDITOR_VISUALIZATION
//
//			#pragma vertex vert
//			#pragma fragment frag
//
//			#if defined(_SPECULAR_SETUP) && defined(_ASE_LIGHTING_SIMPLE)
//				#define _SPECULAR_COLOR 1
//			#endif
//
//			#define SHADERPASS SHADERPASS_META
//
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Texture.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Input.hlsl"
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/TextureStack.hlsl"
//            #include_with_pragmas "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRenderingKeywords.hlsl"
//            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRendering.hlsl"
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/DebugMipmapStreamingMacros.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ShaderGraphFunctions.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/MetaInput.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/ShaderPass.hlsl"
//
//			
//
//			struct Attributes
//			{
//				float4 positionOS : POSITION;
//				float3 normalOS : NORMAL;
//				float4 texcoord0 : TEXCOORD0;
//				float4 texcoord1 : TEXCOORD1;
//				float4 texcoord2 : TEXCOORD2;
//				
//				UNITY_VERTEX_INPUT_INSTANCE_ID
//			};
//
//			struct PackedVaryings
//			{
//				float4 positionCS : SV_POSITION;
//				#if defined(ASE_NEEDS_FRAG_WORLD_POSITION)
//					float3 positionWS : TEXCOORD0;
//				#endif
//				#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR) && defined(ASE_NEEDS_FRAG_SHADOWCOORDS)
//					float4 shadowCoord : TEXCOORD1;
//				#endif
//				#ifdef EDITOR_VISUALIZATION
//					float4 VizUV : TEXCOORD2;
//					float4 LightCoord : TEXCOORD3;
//				#endif
//				float4 ase_texcoord4 : TEXCOORD4;
//				UNITY_VERTEX_INPUT_INSTANCE_ID
//				UNITY_VERTEX_OUTPUT_STEREO
//			};
//
//			CBUFFER_START(UnityPerMaterial)
//			float4 _Texture2_ST;
//			float4 _COATOFARMSCOLOR;
//			float4 _SKINCOLOR;
//			float4 _HAIRCOLOR;
//			float4 _Texture0_ST;
//			float4 _SCLERACOLOR;
//			float4 _LIPSCOLOR;
//			float4 _Texture1_ST;
//			float4 _SCARSCOLOR;
//			float4 _METAL1COLOR;
//			float4 _METAL2COLOR;
//			float4 _Texture6_ST;
//			float4 _METAL3COLOR;
//			float4 _LEATHER1COLOR;
//			float4 _LEATHER2COLOR;
//			float4 _EYESCOLOR;
//			float4 _LEATHER3COLOR;
//			float4 _Texture3_ST;
//			float4 _GEMS3COLOR;
//			float4 _Texture7_ST;
//			float4 _GEMS1COLOR;
//			float4 _FEATHERS3COLOR;
//			float4 _Texture4_ST;
//			float4 _GEMS2COLOR;
//			float4 _FEATHERS1COLOR;
//			float4 _CLOTH3COLOR;
//			float4 _Texture5_ST;
//			float4 _CLOTH2COLOR;
//			float4 _CLOTH1COLOR;
//			float4 _FEATHERS2COLOR;
//			float _HAIRSMOOTHNESS;
//			float _METAL3SMOOTHNESS;
//			float _EYESSMOOTHNESS;
//			float _SCLERASMOOTHNESS;
//			float _LIPSSMOOTHNESS;
//			float _SCARSSMOOTHNESS;
//			float _METAL1SMOOTHNESS;
//			float _METAL2SMOOTHNESS;
//			float _LEATHER1SMOOTHNESS;
//			float _METAL1METALLIC;
//			float _LEATHER3SMOOTHNESS;
//			float _GEMS1SMOOTHNESS;
//			float _GEMS2SMOOTHNESS;
//			float _GEMS3SMOOTHNESS;
//			float _SmoothnessOn;
//			float _METAL2METALLIC;
//			float _METAL3METALLIC;
//			float _MetalicOn;
//			float _SKINSMOOTHNESS;
//			float _LEATHER2SMOOTHNESS;
//			float _OCCLUSION;
//			#ifdef ASE_TRANSMISSION
//				float _TransmissionShadow;
//			#endif
//			#ifdef ASE_TRANSLUCENCY
//				float _TransStrength;
//				float _TransNormal;
//				float _TransScattering;
//				float _TransDirect;
//				float _TransAmbient;
//				float _TransShadow;
//			#endif
//			#ifdef ASE_TESSELLATION
//				float _TessPhongStrength;
//				float _TessValue;
//				float _TessMin;
//				float _TessMax;
//				float _TessEdgeLength;
//				float _TessMaxDisp;
//			#endif
//			CBUFFER_END
//
//			#ifdef SCENEPICKINGPASS
//				float4 _SelectionID;
//			#endif
//
//			#ifdef SCENESELECTIONPASS
//				int _ObjectId;
//				int _PassValue;
//			#endif
//
//			sampler2D _Texture2;
//			sampler2D _Texture7;
//			sampler2D _Texture4;
//			sampler2D _Texture5;
//			sampler2D _Texture3;
//			sampler2D _Texture6;
//			sampler2D _Texture1;
//			sampler2D _Texture0;
//			sampler2D _COATOFARMSMASK;
//
//
//			
//			PackedVaryings VertexFunction( Attributes input  )
//			{
//				PackedVaryings output = (PackedVaryings)0;
//				UNITY_SETUP_INSTANCE_ID(input);
//				UNITY_TRANSFER_INSTANCE_ID(input, output);
//				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
//
//				output.ase_texcoord4.xy = input.texcoord0.xy;
//				output.ase_texcoord4.zw = input.texcoord1.xy;
//
//				#ifdef ASE_ABSOLUTE_VERTEX_POS
//					float3 defaultVertexValue = input.positionOS.xyz;
//				#else
//					float3 defaultVertexValue = float3(0, 0, 0);
//				#endif
//
//				float3 vertexValue = defaultVertexValue;
//
//				#ifdef ASE_ABSOLUTE_VERTEX_POS
//					input.positionOS.xyz = vertexValue;
//				#else
//					input.positionOS.xyz += vertexValue;
//				#endif
//
//				input.normalOS = input.normalOS;
//
//				float3 positionWS = TransformObjectToWorld( input.positionOS.xyz );
//
//				#if defined(ASE_NEEDS_FRAG_WORLD_POSITION)
//					output.positionWS = positionWS;
//				#endif
//
//				output.positionCS = MetaVertexPosition( input.positionOS, input.texcoord1.xy, input.texcoord1.xy, unity_LightmapST, unity_DynamicLightmapST );
//
//				#ifdef EDITOR_VISUALIZATION
//					float2 VizUV = 0;
//					float4 LightCoord = 0;
//					UnityEditorVizData(input.positionOS.xyz, input.texcoord0.xy, input.texcoord1.xy, input.texcoord2.xy, VizUV, LightCoord);
//					output.VizUV = float4(VizUV, 0, 0);
//					output.LightCoord = LightCoord;
//				#endif
//
//				#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR) && defined(ASE_NEEDS_FRAG_SHADOWCOORDS)
//					VertexPositionInputs vertexInput = (VertexPositionInputs)0;
//					vertexInput.positionWS = positionWS;
//					vertexInput.positionCS = output.positionCS;
//					output.shadowCoord = GetShadowCoord( vertexInput );
//				#endif
//
//				return output;
//			}
//
//			#if defined(ASE_TESSELLATION)
//			struct VertexControl
//			{
//				float4 positionOS : INTERNALTESSPOS;
//				float3 normalOS : NORMAL;
//				float4 texcoord0 : TEXCOORD0;
//				float4 texcoord1 : TEXCOORD1;
//				float4 texcoord2 : TEXCOORD2;
//				
//				UNITY_VERTEX_INPUT_INSTANCE_ID
//			};
//
//			struct TessellationFactors
//			{
//				float edge[3] : SV_TessFactor;
//				float inside : SV_InsideTessFactor;
//			};
//
//			VertexControl vert ( Attributes input )
//			{
//				VertexControl output;
//				UNITY_SETUP_INSTANCE_ID(input);
//				UNITY_TRANSFER_INSTANCE_ID(input, output);
//				output.positionOS = input.positionOS;
//				output.normalOS = input.normalOS;
//				output.texcoord0 = input.texcoord0;
//				output.texcoord1 = input.texcoord1;
//				output.texcoord2 = input.texcoord2;
//				
//				return output;
//			}
//
//			TessellationFactors TessellationFunction (InputPatch<VertexControl,3> input)
//			{
//				TessellationFactors output;
//				float4 tf = 1;
//				float tessValue = _TessValue; float tessMin = _TessMin; float tessMax = _TessMax;
//				float edgeLength = _TessEdgeLength; float tessMaxDisp = _TessMaxDisp;
//				#if defined(ASE_FIXED_TESSELLATION)
//				tf = FixedTess( tessValue );
//				#elif defined(ASE_DISTANCE_TESSELLATION)
//				tf = DistanceBasedTess(input[0].positionOS, input[1].positionOS, input[2].positionOS, tessValue, tessMin, tessMax, GetObjectToWorldMatrix(), _WorldSpaceCameraPos );
//				#elif defined(ASE_LENGTH_TESSELLATION)
//				tf = EdgeLengthBasedTess(input[0].positionOS, input[1].positionOS, input[2].positionOS, edgeLength, GetObjectToWorldMatrix(), _WorldSpaceCameraPos, _ScreenParams );
//				#elif defined(ASE_LENGTH_CULL_TESSELLATION)
//				tf = EdgeLengthBasedTessCull(input[0].positionOS, input[1].positionOS, input[2].positionOS, edgeLength, tessMaxDisp, GetObjectToWorldMatrix(), _WorldSpaceCameraPos, _ScreenParams, unity_CameraWorldClipPlanes );
//				#endif
//				output.edge[0] = tf.x; output.edge[1] = tf.y; output.edge[2] = tf.z; output.inside = tf.w;
//				return output;
//			}
//
//			[domain("tri")]
//			[partitioning("fractional_odd")]
//			[outputtopology("triangle_cw")]
//			[patchconstantfunc("TessellationFunction")]
//			[outputcontrolpoints(3)]
//			VertexControl HullFunction(InputPatch<VertexControl, 3> patch, uint id : SV_OutputControlPointID)
//			{
//				return patch[id];
//			}
//
//			[domain("tri")]
//			PackedVaryings DomainFunction(TessellationFactors factors, OutputPatch<VertexControl, 3> patch, float3 bary : SV_DomainLocation)
//			{
//				Attributes output = (Attributes) 0;
//				output.positionOS = patch[0].positionOS * bary.x + patch[1].positionOS * bary.y + patch[2].positionOS * bary.z;
//				output.normalOS = patch[0].normalOS * bary.x + patch[1].normalOS * bary.y + patch[2].normalOS * bary.z;
//				output.texcoord0 = patch[0].texcoord0 * bary.x + patch[1].texcoord0 * bary.y + patch[2].texcoord0 * bary.z;
//				output.texcoord1 = patch[0].texcoord1 * bary.x + patch[1].texcoord1 * bary.y + patch[2].texcoord1 * bary.z;
//				output.texcoord2 = patch[0].texcoord2 * bary.x + patch[1].texcoord2 * bary.y + patch[2].texcoord2 * bary.z;
//				
//				#if defined(ASE_PHONG_TESSELLATION)
//				float3 pp[3];
//				for (int i = 0; i < 3; ++i)
//					pp[i] = output.positionOS.xyz - patch[i].normalOS * (dot(output.positionOS.xyz, patch[i].normalOS) - dot(patch[i].positionOS.xyz, patch[i].normalOS));
//				float phongStrength = _TessPhongStrength;
//				output.positionOS.xyz = phongStrength * (pp[0]*bary.x + pp[1]*bary.y + pp[2]*bary.z) + (1.0f-phongStrength) * output.positionOS.xyz;
//				#endif
//				UNITY_TRANSFER_INSTANCE_ID(patch[0], output);
//				return VertexFunction(output);
//			}
//			#else
//			PackedVaryings vert ( Attributes input )
//			{
//				return VertexFunction( input );
//			}
//			#endif
//
//			half4 frag(PackedVaryings input  ) : SV_Target
//			{
//				UNITY_SETUP_INSTANCE_ID(input);
//				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX( input );
//
//				#if defined(ASE_NEEDS_FRAG_WORLD_POSITION)
//					float3 WorldPosition = input.positionWS;
//				#endif
//
//				float4 ShadowCoords = float4( 0, 0, 0, 0 );
//
//				#if defined(ASE_NEEDS_FRAG_SHADOWCOORDS)
//					#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
//						ShadowCoords = input.shadowCoord;
//					#elif defined(MAIN_LIGHT_CALCULATE_SHADOWS)
//						ShadowCoords = TransformWorldToShadowCoord( WorldPosition );
//					#endif
//				#endif
//
//				float2 uv_Texture2 = input.ase_texcoord4.xy * _Texture2_ST.xy + _Texture2_ST.zw;
//				float4 tex2DNode199 = tex2D( _Texture2, uv_Texture2 );
//				float2 uv_Texture7 = input.ase_texcoord4.xy * _Texture7_ST.xy + _Texture7_ST.zw;
//				float4 tex2DNode222 = tex2D( _Texture7, uv_Texture7 );
//				float3 temp_cast_0 = (tex2DNode222.b).xxx;
//				float temp_output_215_0 = saturate( ( 1.0 - ( ( distance( temp_cast_0 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult219 = lerp( float4( 0,0,0,0 ) , ( tex2DNode199 * _GEMS3COLOR ) , temp_output_215_0);
//				float3 temp_cast_1 = (tex2DNode222.g).xxx;
//				float temp_output_216_0 = saturate( ( 1.0 - ( ( distance( temp_cast_1 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult214 = lerp( lerpResult219 , ( tex2DNode199 * _GEMS2COLOR ) , temp_output_216_0);
//				float3 temp_cast_2 = (tex2DNode222.r).xxx;
//				float temp_output_213_0 = saturate( ( 1.0 - ( ( distance( temp_cast_2 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult217 = lerp( lerpResult214 , ( tex2DNode199 * _GEMS1COLOR ) , temp_output_213_0);
//				float2 uv_Texture4 = input.ase_texcoord4.xy * _Texture4_ST.xy + _Texture4_ST.zw;
//				float4 tex2DNode181 = tex2D( _Texture4, uv_Texture4 );
//				float3 temp_cast_3 = (tex2DNode181.b).xxx;
//				float4 lerpResult182 = lerp( lerpResult217 , ( tex2DNode199 * _FEATHERS3COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_3 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
//				float3 temp_cast_4 = (tex2DNode181.g).xxx;
//				float4 lerpResult189 = lerp( lerpResult182 , ( tex2DNode199 * _FEATHERS2COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_4 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
//				float3 temp_cast_5 = (tex2DNode181.r).xxx;
//				float4 lerpResult184 = lerp( lerpResult189 , ( tex2DNode199 * _FEATHERS1COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_5 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
//				float2 uv_Texture5 = input.ase_texcoord4.xy * _Texture5_ST.xy + _Texture5_ST.zw;
//				float4 tex2DNode170 = tex2D( _Texture5, uv_Texture5 );
//				float3 temp_cast_6 = (tex2DNode170.b).xxx;
//				float4 lerpResult171 = lerp( lerpResult184 , ( tex2DNode199 * _CLOTH3COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_6 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
//				float3 temp_cast_7 = (tex2DNode170.g).xxx;
//				float4 lerpResult178 = lerp( lerpResult171 , ( tex2DNode199 * _CLOTH2COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_7 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
//				float3 temp_cast_8 = (tex2DNode170.r).xxx;
//				float4 lerpResult173 = lerp( lerpResult178 , ( tex2DNode199 * _CLOTH1COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_8 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
//				float2 uv_Texture3 = input.ase_texcoord4.xy * _Texture3_ST.xy + _Texture3_ST.zw;
//				float4 tex2DNode159 = tex2D( _Texture3, uv_Texture3 );
//				float3 temp_cast_9 = (tex2DNode159.b).xxx;
//				float temp_output_165_0 = saturate( ( 1.0 - ( ( distance( temp_cast_9 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult160 = lerp( lerpResult173 , ( tex2DNode199 * _LEATHER3COLOR ) , temp_output_165_0);
//				float3 temp_cast_10 = (tex2DNode159.g).xxx;
//				float temp_output_158_0 = saturate( ( 1.0 - ( ( distance( temp_cast_10 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult167 = lerp( lerpResult160 , ( tex2DNode199 * _LEATHER2COLOR ) , temp_output_158_0);
//				float3 temp_cast_11 = (tex2DNode159.r).xxx;
//				float temp_output_157_0 = saturate( ( 1.0 - ( ( distance( temp_cast_11 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult162 = lerp( lerpResult167 , ( tex2DNode199 * _LEATHER1COLOR ) , temp_output_157_0);
//				float2 uv_Texture6 = input.ase_texcoord4.xy * _Texture6_ST.xy + _Texture6_ST.zw;
//				float4 tex2DNode121 = tex2D( _Texture6, uv_Texture6 );
//				float3 temp_cast_12 = (tex2DNode121.b).xxx;
//				float temp_output_117_0 = saturate( ( 1.0 - ( ( distance( temp_cast_12 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult118 = lerp( lerpResult162 , ( tex2DNode199 * _METAL3COLOR ) , temp_output_117_0);
//				float3 temp_cast_13 = (tex2DNode121.g).xxx;
//				float temp_output_127_0 = saturate( ( 1.0 - ( ( distance( temp_cast_13 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult128 = lerp( lerpResult118 , ( tex2DNode199 * _METAL2COLOR ) , temp_output_127_0);
//				float3 temp_cast_14 = (tex2DNode121.r).xxx;
//				float temp_output_123_0 = saturate( ( 1.0 - ( ( distance( temp_cast_14 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult122 = lerp( lerpResult128 , ( tex2DNode199 * _METAL1COLOR ) , temp_output_123_0);
//				float2 uv_Texture1 = input.ase_texcoord4.xy * _Texture1_ST.xy + _Texture1_ST.zw;
//				float4 tex2DNode144 = tex2D( _Texture1, uv_Texture1 );
//				float3 temp_cast_15 = (tex2DNode144.b).xxx;
//				float temp_output_145_0 = saturate( ( 1.0 - ( ( distance( temp_cast_15 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult148 = lerp( lerpResult122 , ( tex2DNode199 * _SCARSCOLOR ) , temp_output_145_0);
//				float3 temp_cast_16 = (tex2DNode144.g).xxx;
//				float temp_output_149_0 = saturate( ( 1.0 - ( ( distance( temp_cast_16 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult151 = lerp( lerpResult148 , ( tex2DNode199 * _LIPSCOLOR ) , temp_output_149_0);
//				float3 temp_cast_17 = (tex2DNode144.r).xxx;
//				float temp_output_150_0 = saturate( ( 1.0 - ( ( distance( temp_cast_17 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult153 = lerp( lerpResult151 , ( tex2DNode199 * _SCLERACOLOR ) , temp_output_150_0);
//				float2 uv_Texture0 = input.ase_texcoord4.xy * _Texture0_ST.xy + _Texture0_ST.zw;
//				float4 tex2DNode37 = tex2D( _Texture0, uv_Texture0 );
//				float3 temp_cast_18 = (tex2DNode37.b).xxx;
//				float temp_output_71_0 = saturate( ( 1.0 - ( ( distance( temp_cast_18 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult73 = lerp( lerpResult153 , ( tex2DNode199 * _EYESCOLOR ) , temp_output_71_0);
//				float3 temp_cast_19 = (tex2DNode37.g).xxx;
//				float temp_output_67_0 = saturate( ( 1.0 - ( ( distance( temp_cast_19 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult69 = lerp( lerpResult73 , ( tex2DNode199 * _HAIRCOLOR ) , temp_output_67_0);
//				float3 temp_cast_20 = (tex2DNode37.r).xxx;
//				float temp_output_63_0 = saturate( ( 1.0 - ( ( distance( temp_cast_20 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult62 = lerp( lerpResult69 , ( tex2DNode199 * _SKINCOLOR ) , temp_output_63_0);
//				float2 uv1_COATOFARMSMASK10 = input.ase_texcoord4.zw;
//				float temp_output_9_0 = ( 1.0 - tex2D( _COATOFARMSMASK, uv1_COATOFARMSMASK10 ).a );
//				float4 temp_cast_21 = (temp_output_9_0).xxxx;
//				float4 temp_output_1_0_g93 = temp_cast_21;
//				float4 color25 = IsGammaSpace() ? float4(0,0,0,0) : float4(0,0,0,0);
//				float4 temp_output_2_0_g93 = color25;
//				float temp_output_11_0_g93 = distance( temp_output_1_0_g93 , temp_output_2_0_g93 );
//				float2 _Vector0 = float2(1.6,1);
//				float4 lerpResult21_g93 = lerp( _COATOFARMSCOLOR , temp_output_1_0_g93 , saturate( ( ( temp_output_11_0_g93 - _Vector0.x ) / max( _Vector0.y , 1E-05 ) ) ));
//				float4 lerpResult64 = lerp( lerpResult62 , lerpResult21_g93 , ( 1.0 - temp_output_9_0 ));
//				
//
//				float3 BaseColor = lerpResult64.rgb;
//				float3 Emission = 0;
//				float Alpha = 1;
//				float AlphaClipThreshold = 0.5;
//
//				#ifdef _ALPHATEST_ON
//					clip(Alpha - AlphaClipThreshold);
//				#endif
//
//				MetaInput metaInput = (MetaInput)0;
//				metaInput.Albedo = BaseColor;
//				metaInput.Emission = Emission;
//				#ifdef EDITOR_VISUALIZATION
//					metaInput.VizUV = input.VizUV.xy;
//					metaInput.LightCoord = input.LightCoord;
//				#endif
//
//				return UnityMetaFragment(metaInput);
//			}
//			ENDHLSL
//		}
//
//		
//		Pass
//		{
//			
//			Name "Universal2D"
//			Tags { "LightMode"="Universal2D" }
//
//			Blend One Zero, One Zero
//			ZWrite On
//			ZTest LEqual
//			Offset 0 , 0
//			ColorMask RGBA
//
//			HLSLPROGRAM
//
//			#pragma multi_compile_fragment _ALPHATEST_ON
//			#define _NORMAL_DROPOFF_TS 1
//			#define ASE_FOG 1
//			#define ASE_VERSION 19800
//			#define ASE_SRP_VERSION 170003
//
//
//			#pragma vertex vert
//			#pragma fragment frag
//
//			#if defined(_SPECULAR_SETUP) && defined(_ASE_LIGHTING_SIMPLE)
//				#define _SPECULAR_COLOR 1
//			#endif
//
//			#define SHADERPASS SHADERPASS_2D
//
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Texture.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Input.hlsl"
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/TextureStack.hlsl"
//            #include_with_pragmas "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRenderingKeywords.hlsl"
//            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRendering.hlsl"
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/DebugMipmapStreamingMacros.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ShaderGraphFunctions.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/ShaderPass.hlsl"
//
//			
//
//			struct Attributes
//			{
//				float4 positionOS : POSITION;
//				float3 normalOS : NORMAL;
//				float4 ase_texcoord : TEXCOORD0;
//				float4 ase_texcoord1 : TEXCOORD1;
//				UNITY_VERTEX_INPUT_INSTANCE_ID
//			};
//
//			struct PackedVaryings
//			{
//				float4 positionCS : SV_POSITION;
//				#if defined(ASE_NEEDS_FRAG_WORLD_POSITION)
//					float3 positionWS : TEXCOORD0;
//				#endif
//				#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR) && defined(ASE_NEEDS_FRAG_SHADOWCOORDS)
//					float4 shadowCoord : TEXCOORD1;
//				#endif
//				float4 ase_texcoord2 : TEXCOORD2;
//				UNITY_VERTEX_INPUT_INSTANCE_ID
//				UNITY_VERTEX_OUTPUT_STEREO
//			};
//
//			CBUFFER_START(UnityPerMaterial)
//			float4 _Texture2_ST;
//			float4 _COATOFARMSCOLOR;
//			float4 _SKINCOLOR;
//			float4 _HAIRCOLOR;
//			float4 _Texture0_ST;
//			float4 _SCLERACOLOR;
//			float4 _LIPSCOLOR;
//			float4 _Texture1_ST;
//			float4 _SCARSCOLOR;
//			float4 _METAL1COLOR;
//			float4 _METAL2COLOR;
//			float4 _Texture6_ST;
//			float4 _METAL3COLOR;
//			float4 _LEATHER1COLOR;
//			float4 _LEATHER2COLOR;
//			float4 _EYESCOLOR;
//			float4 _LEATHER3COLOR;
//			float4 _Texture3_ST;
//			float4 _GEMS3COLOR;
//			float4 _Texture7_ST;
//			float4 _GEMS1COLOR;
//			float4 _FEATHERS3COLOR;
//			float4 _Texture4_ST;
//			float4 _GEMS2COLOR;
//			float4 _FEATHERS1COLOR;
//			float4 _CLOTH3COLOR;
//			float4 _Texture5_ST;
//			float4 _CLOTH2COLOR;
//			float4 _CLOTH1COLOR;
//			float4 _FEATHERS2COLOR;
//			float _HAIRSMOOTHNESS;
//			float _METAL3SMOOTHNESS;
//			float _EYESSMOOTHNESS;
//			float _SCLERASMOOTHNESS;
//			float _LIPSSMOOTHNESS;
//			float _SCARSSMOOTHNESS;
//			float _METAL1SMOOTHNESS;
//			float _METAL2SMOOTHNESS;
//			float _LEATHER1SMOOTHNESS;
//			float _METAL1METALLIC;
//			float _LEATHER3SMOOTHNESS;
//			float _GEMS1SMOOTHNESS;
//			float _GEMS2SMOOTHNESS;
//			float _GEMS3SMOOTHNESS;
//			float _SmoothnessOn;
//			float _METAL2METALLIC;
//			float _METAL3METALLIC;
//			float _MetalicOn;
//			float _SKINSMOOTHNESS;
//			float _LEATHER2SMOOTHNESS;
//			float _OCCLUSION;
//			#ifdef ASE_TRANSMISSION
//				float _TransmissionShadow;
//			#endif
//			#ifdef ASE_TRANSLUCENCY
//				float _TransStrength;
//				float _TransNormal;
//				float _TransScattering;
//				float _TransDirect;
//				float _TransAmbient;
//				float _TransShadow;
//			#endif
//			#ifdef ASE_TESSELLATION
//				float _TessPhongStrength;
//				float _TessValue;
//				float _TessMin;
//				float _TessMax;
//				float _TessEdgeLength;
//				float _TessMaxDisp;
//			#endif
//			CBUFFER_END
//
//			#ifdef SCENEPICKINGPASS
//				float4 _SelectionID;
//			#endif
//
//			#ifdef SCENESELECTIONPASS
//				int _ObjectId;
//				int _PassValue;
//			#endif
//
//			sampler2D _Texture2;
//			sampler2D _Texture7;
//			sampler2D _Texture4;
//			sampler2D _Texture5;
//			sampler2D _Texture3;
//			sampler2D _Texture6;
//			sampler2D _Texture1;
//			sampler2D _Texture0;
//			sampler2D _COATOFARMSMASK;
//
//
//			
//			PackedVaryings VertexFunction( Attributes input  )
//			{
//				PackedVaryings output = (PackedVaryings)0;
//				UNITY_SETUP_INSTANCE_ID( input );
//				UNITY_TRANSFER_INSTANCE_ID( input, output );
//				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO( output );
//
//				output.ase_texcoord2.xy = input.ase_texcoord.xy;
//				output.ase_texcoord2.zw = input.ase_texcoord1.xy;
//
//				#ifdef ASE_ABSOLUTE_VERTEX_POS
//					float3 defaultVertexValue = input.positionOS.xyz;
//				#else
//					float3 defaultVertexValue = float3(0, 0, 0);
//				#endif
//
//				float3 vertexValue = defaultVertexValue;
//
//				#ifdef ASE_ABSOLUTE_VERTEX_POS
//					input.positionOS.xyz = vertexValue;
//				#else
//					input.positionOS.xyz += vertexValue;
//				#endif
//
//				input.normalOS = input.normalOS;
//
//				VertexPositionInputs vertexInput = GetVertexPositionInputs( input.positionOS.xyz );
//
//				#if defined(ASE_NEEDS_FRAG_WORLD_POSITION)
//					output.positionWS = vertexInput.positionWS;
//				#endif
//
//				#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR) && defined(ASE_NEEDS_FRAG_SHADOWCOORDS)
//					output.shadowCoord = GetShadowCoord( vertexInput );
//				#endif
//
//				output.positionCS = vertexInput.positionCS;
//				return output;
//			}
//
//			#if defined(ASE_TESSELLATION)
//			struct VertexControl
//			{
//				float4 positionOS : INTERNALTESSPOS;
//				float3 normalOS : NORMAL;
//				float4 ase_texcoord : TEXCOORD0;
//				float4 ase_texcoord1 : TEXCOORD1;
//
//				UNITY_VERTEX_INPUT_INSTANCE_ID
//			};
//
//			struct TessellationFactors
//			{
//				float edge[3] : SV_TessFactor;
//				float inside : SV_InsideTessFactor;
//			};
//
//			VertexControl vert ( Attributes input )
//			{
//				VertexControl output;
//				UNITY_SETUP_INSTANCE_ID(input);
//				UNITY_TRANSFER_INSTANCE_ID(input, output);
//				output.positionOS = input.positionOS;
//				output.normalOS = input.normalOS;
//				output.ase_texcoord = input.ase_texcoord;
//				output.ase_texcoord1 = input.ase_texcoord1;
//				return output;
//			}
//
//			TessellationFactors TessellationFunction (InputPatch<VertexControl,3> input)
//			{
//				TessellationFactors output;
//				float4 tf = 1;
//				float tessValue = _TessValue; float tessMin = _TessMin; float tessMax = _TessMax;
//				float edgeLength = _TessEdgeLength; float tessMaxDisp = _TessMaxDisp;
//				#if defined(ASE_FIXED_TESSELLATION)
//				tf = FixedTess( tessValue );
//				#elif defined(ASE_DISTANCE_TESSELLATION)
//				tf = DistanceBasedTess(input[0].positionOS, input[1].positionOS, input[2].positionOS, tessValue, tessMin, tessMax, GetObjectToWorldMatrix(), _WorldSpaceCameraPos );
//				#elif defined(ASE_LENGTH_TESSELLATION)
//				tf = EdgeLengthBasedTess(input[0].positionOS, input[1].positionOS, input[2].positionOS, edgeLength, GetObjectToWorldMatrix(), _WorldSpaceCameraPos, _ScreenParams );
//				#elif defined(ASE_LENGTH_CULL_TESSELLATION)
//				tf = EdgeLengthBasedTessCull(input[0].positionOS, input[1].positionOS, input[2].positionOS, edgeLength, tessMaxDisp, GetObjectToWorldMatrix(), _WorldSpaceCameraPos, _ScreenParams, unity_CameraWorldClipPlanes );
//				#endif
//				output.edge[0] = tf.x; output.edge[1] = tf.y; output.edge[2] = tf.z; output.inside = tf.w;
//				return output;
//			}
//
//			[domain("tri")]
//			[partitioning("fractional_odd")]
//			[outputtopology("triangle_cw")]
//			[patchconstantfunc("TessellationFunction")]
//			[outputcontrolpoints(3)]
//			VertexControl HullFunction(InputPatch<VertexControl, 3> patch, uint id : SV_OutputControlPointID)
//			{
//				return patch[id];
//			}
//
//			[domain("tri")]
//			PackedVaryings DomainFunction(TessellationFactors factors, OutputPatch<VertexControl, 3> patch, float3 bary : SV_DomainLocation)
//			{
//				Attributes output = (Attributes) 0;
//				output.positionOS = patch[0].positionOS * bary.x + patch[1].positionOS * bary.y + patch[2].positionOS * bary.z;
//				output.normalOS = patch[0].normalOS * bary.x + patch[1].normalOS * bary.y + patch[2].normalOS * bary.z;
//				output.ase_texcoord = patch[0].ase_texcoord * bary.x + patch[1].ase_texcoord * bary.y + patch[2].ase_texcoord * bary.z;
//				output.ase_texcoord1 = patch[0].ase_texcoord1 * bary.x + patch[1].ase_texcoord1 * bary.y + patch[2].ase_texcoord1 * bary.z;
//				#if defined(ASE_PHONG_TESSELLATION)
//				float3 pp[3];
//				for (int i = 0; i < 3; ++i)
//					pp[i] = output.positionOS.xyz - patch[i].normalOS * (dot(output.positionOS.xyz, patch[i].normalOS) - dot(patch[i].positionOS.xyz, patch[i].normalOS));
//				float phongStrength = _TessPhongStrength;
//				output.positionOS.xyz = phongStrength * (pp[0]*bary.x + pp[1]*bary.y + pp[2]*bary.z) + (1.0f-phongStrength) * output.positionOS.xyz;
//				#endif
//				UNITY_TRANSFER_INSTANCE_ID(patch[0], output);
//				return VertexFunction(output);
//			}
//			#else
//			PackedVaryings vert ( Attributes input )
//			{
//				return VertexFunction( input );
//			}
//			#endif
//
//			half4 frag(PackedVaryings input  ) : SV_Target
//			{
//				UNITY_SETUP_INSTANCE_ID( input );
//				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX( input );
//
//				#if defined(ASE_NEEDS_FRAG_WORLD_POSITION)
//					float3 WorldPosition = input.positionWS;
//				#endif
//
//				float4 ShadowCoords = float4( 0, 0, 0, 0 );
//
//				#if defined(ASE_NEEDS_FRAG_SHADOWCOORDS)
//					#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
//						ShadowCoords = input.shadowCoord;
//					#elif defined(MAIN_LIGHT_CALCULATE_SHADOWS)
//						ShadowCoords = TransformWorldToShadowCoord( WorldPosition );
//					#endif
//				#endif
//
//				float2 uv_Texture2 = input.ase_texcoord2.xy * _Texture2_ST.xy + _Texture2_ST.zw;
//				float4 tex2DNode199 = tex2D( _Texture2, uv_Texture2 );
//				float2 uv_Texture7 = input.ase_texcoord2.xy * _Texture7_ST.xy + _Texture7_ST.zw;
//				float4 tex2DNode222 = tex2D( _Texture7, uv_Texture7 );
//				float3 temp_cast_0 = (tex2DNode222.b).xxx;
//				float temp_output_215_0 = saturate( ( 1.0 - ( ( distance( temp_cast_0 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult219 = lerp( float4( 0,0,0,0 ) , ( tex2DNode199 * _GEMS3COLOR ) , temp_output_215_0);
//				float3 temp_cast_1 = (tex2DNode222.g).xxx;
//				float temp_output_216_0 = saturate( ( 1.0 - ( ( distance( temp_cast_1 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult214 = lerp( lerpResult219 , ( tex2DNode199 * _GEMS2COLOR ) , temp_output_216_0);
//				float3 temp_cast_2 = (tex2DNode222.r).xxx;
//				float temp_output_213_0 = saturate( ( 1.0 - ( ( distance( temp_cast_2 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult217 = lerp( lerpResult214 , ( tex2DNode199 * _GEMS1COLOR ) , temp_output_213_0);
//				float2 uv_Texture4 = input.ase_texcoord2.xy * _Texture4_ST.xy + _Texture4_ST.zw;
//				float4 tex2DNode181 = tex2D( _Texture4, uv_Texture4 );
//				float3 temp_cast_3 = (tex2DNode181.b).xxx;
//				float4 lerpResult182 = lerp( lerpResult217 , ( tex2DNode199 * _FEATHERS3COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_3 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
//				float3 temp_cast_4 = (tex2DNode181.g).xxx;
//				float4 lerpResult189 = lerp( lerpResult182 , ( tex2DNode199 * _FEATHERS2COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_4 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
//				float3 temp_cast_5 = (tex2DNode181.r).xxx;
//				float4 lerpResult184 = lerp( lerpResult189 , ( tex2DNode199 * _FEATHERS1COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_5 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
//				float2 uv_Texture5 = input.ase_texcoord2.xy * _Texture5_ST.xy + _Texture5_ST.zw;
//				float4 tex2DNode170 = tex2D( _Texture5, uv_Texture5 );
//				float3 temp_cast_6 = (tex2DNode170.b).xxx;
//				float4 lerpResult171 = lerp( lerpResult184 , ( tex2DNode199 * _CLOTH3COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_6 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
//				float3 temp_cast_7 = (tex2DNode170.g).xxx;
//				float4 lerpResult178 = lerp( lerpResult171 , ( tex2DNode199 * _CLOTH2COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_7 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
//				float3 temp_cast_8 = (tex2DNode170.r).xxx;
//				float4 lerpResult173 = lerp( lerpResult178 , ( tex2DNode199 * _CLOTH1COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_8 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
//				float2 uv_Texture3 = input.ase_texcoord2.xy * _Texture3_ST.xy + _Texture3_ST.zw;
//				float4 tex2DNode159 = tex2D( _Texture3, uv_Texture3 );
//				float3 temp_cast_9 = (tex2DNode159.b).xxx;
//				float temp_output_165_0 = saturate( ( 1.0 - ( ( distance( temp_cast_9 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult160 = lerp( lerpResult173 , ( tex2DNode199 * _LEATHER3COLOR ) , temp_output_165_0);
//				float3 temp_cast_10 = (tex2DNode159.g).xxx;
//				float temp_output_158_0 = saturate( ( 1.0 - ( ( distance( temp_cast_10 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult167 = lerp( lerpResult160 , ( tex2DNode199 * _LEATHER2COLOR ) , temp_output_158_0);
//				float3 temp_cast_11 = (tex2DNode159.r).xxx;
//				float temp_output_157_0 = saturate( ( 1.0 - ( ( distance( temp_cast_11 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult162 = lerp( lerpResult167 , ( tex2DNode199 * _LEATHER1COLOR ) , temp_output_157_0);
//				float2 uv_Texture6 = input.ase_texcoord2.xy * _Texture6_ST.xy + _Texture6_ST.zw;
//				float4 tex2DNode121 = tex2D( _Texture6, uv_Texture6 );
//				float3 temp_cast_12 = (tex2DNode121.b).xxx;
//				float temp_output_117_0 = saturate( ( 1.0 - ( ( distance( temp_cast_12 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult118 = lerp( lerpResult162 , ( tex2DNode199 * _METAL3COLOR ) , temp_output_117_0);
//				float3 temp_cast_13 = (tex2DNode121.g).xxx;
//				float temp_output_127_0 = saturate( ( 1.0 - ( ( distance( temp_cast_13 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult128 = lerp( lerpResult118 , ( tex2DNode199 * _METAL2COLOR ) , temp_output_127_0);
//				float3 temp_cast_14 = (tex2DNode121.r).xxx;
//				float temp_output_123_0 = saturate( ( 1.0 - ( ( distance( temp_cast_14 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult122 = lerp( lerpResult128 , ( tex2DNode199 * _METAL1COLOR ) , temp_output_123_0);
//				float2 uv_Texture1 = input.ase_texcoord2.xy * _Texture1_ST.xy + _Texture1_ST.zw;
//				float4 tex2DNode144 = tex2D( _Texture1, uv_Texture1 );
//				float3 temp_cast_15 = (tex2DNode144.b).xxx;
//				float temp_output_145_0 = saturate( ( 1.0 - ( ( distance( temp_cast_15 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult148 = lerp( lerpResult122 , ( tex2DNode199 * _SCARSCOLOR ) , temp_output_145_0);
//				float3 temp_cast_16 = (tex2DNode144.g).xxx;
//				float temp_output_149_0 = saturate( ( 1.0 - ( ( distance( temp_cast_16 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult151 = lerp( lerpResult148 , ( tex2DNode199 * _LIPSCOLOR ) , temp_output_149_0);
//				float3 temp_cast_17 = (tex2DNode144.r).xxx;
//				float temp_output_150_0 = saturate( ( 1.0 - ( ( distance( temp_cast_17 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult153 = lerp( lerpResult151 , ( tex2DNode199 * _SCLERACOLOR ) , temp_output_150_0);
//				float2 uv_Texture0 = input.ase_texcoord2.xy * _Texture0_ST.xy + _Texture0_ST.zw;
//				float4 tex2DNode37 = tex2D( _Texture0, uv_Texture0 );
//				float3 temp_cast_18 = (tex2DNode37.b).xxx;
//				float temp_output_71_0 = saturate( ( 1.0 - ( ( distance( temp_cast_18 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult73 = lerp( lerpResult153 , ( tex2DNode199 * _EYESCOLOR ) , temp_output_71_0);
//				float3 temp_cast_19 = (tex2DNode37.g).xxx;
//				float temp_output_67_0 = saturate( ( 1.0 - ( ( distance( temp_cast_19 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult69 = lerp( lerpResult73 , ( tex2DNode199 * _HAIRCOLOR ) , temp_output_67_0);
//				float3 temp_cast_20 = (tex2DNode37.r).xxx;
//				float temp_output_63_0 = saturate( ( 1.0 - ( ( distance( temp_cast_20 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult62 = lerp( lerpResult69 , ( tex2DNode199 * _SKINCOLOR ) , temp_output_63_0);
//				float2 uv1_COATOFARMSMASK10 = input.ase_texcoord2.zw;
//				float temp_output_9_0 = ( 1.0 - tex2D( _COATOFARMSMASK, uv1_COATOFARMSMASK10 ).a );
//				float4 temp_cast_21 = (temp_output_9_0).xxxx;
//				float4 temp_output_1_0_g93 = temp_cast_21;
//				float4 color25 = IsGammaSpace() ? float4(0,0,0,0) : float4(0,0,0,0);
//				float4 temp_output_2_0_g93 = color25;
//				float temp_output_11_0_g93 = distance( temp_output_1_0_g93 , temp_output_2_0_g93 );
//				float2 _Vector0 = float2(1.6,1);
//				float4 lerpResult21_g93 = lerp( _COATOFARMSCOLOR , temp_output_1_0_g93 , saturate( ( ( temp_output_11_0_g93 - _Vector0.x ) / max( _Vector0.y , 1E-05 ) ) ));
//				float4 lerpResult64 = lerp( lerpResult62 , lerpResult21_g93 , ( 1.0 - temp_output_9_0 ));
//				
//
//				float3 BaseColor = lerpResult64.rgb;
//				float Alpha = 1;
//				float AlphaClipThreshold = 0.5;
//
//				half4 color = half4(BaseColor, Alpha );
//
//				#ifdef _ALPHATEST_ON
//					clip(Alpha - AlphaClipThreshold);
//				#endif
//
//				return color;
//			}
//			ENDHLSL
//		}
//
//		
//		Pass
//		{
//			
//			Name "DepthNormals"
//			Tags { "LightMode"="DepthNormalsOnly" }
//
//			ZWrite On
//			Blend One Zero
//			ZTest LEqual
//			ZWrite On
//
//			HLSLPROGRAM
//
//			#pragma multi_compile _ALPHATEST_ON
//			#define _NORMAL_DROPOFF_TS 1
//			#pragma multi_compile_instancing
//			#pragma multi_compile _ LOD_FADE_CROSSFADE
//			#define ASE_FOG 1
//			#define ASE_VERSION 19800
//			#define ASE_SRP_VERSION 170003
//
//
//			#pragma vertex vert
//			#pragma fragment frag
//
//			#if defined(_SPECULAR_SETUP) && defined(_ASE_LIGHTING_SIMPLE)
//				#define _SPECULAR_COLOR 1
//			#endif
//
//			#define SHADERPASS SHADERPASS_DEPTHNORMALSONLY
//			//#define SHADERPASS SHADERPASS_DEPTHNORMALS
//
//			#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"
//			#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RenderingLayers.hlsl"
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Texture.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Input.hlsl"
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/TextureStack.hlsl"
//            #include_with_pragmas "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRenderingKeywords.hlsl"
//            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRendering.hlsl"
//            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/DebugMipmapStreamingMacros.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ShaderGraphFunctions.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/ShaderPass.hlsl"
//
//			#if defined(LOD_FADE_CROSSFADE)
//            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/LODCrossFade.hlsl"
//            #endif
//
//			
//
//			#if defined(ASE_EARLY_Z_DEPTH_OPTIMIZE) && (SHADER_TARGET >= 45)
//				#define ASE_SV_DEPTH SV_DepthLessEqual
//				#define ASE_SV_POSITION_QUALIFIERS linear noperspective centroid
//			#else
//				#define ASE_SV_DEPTH SV_Depth
//				#define ASE_SV_POSITION_QUALIFIERS
//			#endif
//
//			struct Attributes
//			{
//				float4 positionOS : POSITION;
//				float3 normalOS : NORMAL;
//				float4 tangentOS : TANGENT;
//				
//				UNITY_VERTEX_INPUT_INSTANCE_ID
//			};
//
//			struct PackedVaryings
//			{
//				ASE_SV_POSITION_QUALIFIERS float4 positionCS : SV_POSITION;
//				float4 clipPosV : TEXCOORD0;
//				float3 positionWS : TEXCOORD1;
//				float3 normalWS : TEXCOORD2;
//				float4 tangentWS : TEXCOORD3;
//				#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR) && defined(ASE_NEEDS_FRAG_SHADOWCOORDS)
//					float4 shadowCoord : TEXCOORD4;
//				#endif
//				
//				UNITY_VERTEX_INPUT_INSTANCE_ID
//				UNITY_VERTEX_OUTPUT_STEREO
//			};
//
//			CBUFFER_START(UnityPerMaterial)
//			float4 _Texture2_ST;
//			float4 _COATOFARMSCOLOR;
//			float4 _SKINCOLOR;
//			float4 _HAIRCOLOR;
//			float4 _Texture0_ST;
//			float4 _SCLERACOLOR;
//			float4 _LIPSCOLOR;
//			float4 _Texture1_ST;
//			float4 _SCARSCOLOR;
//			float4 _METAL1COLOR;
//			float4 _METAL2COLOR;
//			float4 _Texture6_ST;
//			float4 _METAL3COLOR;
//			float4 _LEATHER1COLOR;
//			float4 _LEATHER2COLOR;
//			float4 _EYESCOLOR;
//			float4 _LEATHER3COLOR;
//			float4 _Texture3_ST;
//			float4 _GEMS3COLOR;
//			float4 _Texture7_ST;
//			float4 _GEMS1COLOR;
//			float4 _FEATHERS3COLOR;
//			float4 _Texture4_ST;
//			float4 _GEMS2COLOR;
//			float4 _FEATHERS1COLOR;
//			float4 _CLOTH3COLOR;
//			float4 _Texture5_ST;
//			float4 _CLOTH2COLOR;
//			float4 _CLOTH1COLOR;
//			float4 _FEATHERS2COLOR;
//			float _HAIRSMOOTHNESS;
//			float _METAL3SMOOTHNESS;
//			float _EYESSMOOTHNESS;
//			float _SCLERASMOOTHNESS;
//			float _LIPSSMOOTHNESS;
//			float _SCARSSMOOTHNESS;
//			float _METAL1SMOOTHNESS;
//			float _METAL2SMOOTHNESS;
//			float _LEATHER1SMOOTHNESS;
//			float _METAL1METALLIC;
//			float _LEATHER3SMOOTHNESS;
//			float _GEMS1SMOOTHNESS;
//			float _GEMS2SMOOTHNESS;
//			float _GEMS3SMOOTHNESS;
//			float _SmoothnessOn;
//			float _METAL2METALLIC;
//			float _METAL3METALLIC;
//			float _MetalicOn;
//			float _SKINSMOOTHNESS;
//			float _LEATHER2SMOOTHNESS;
//			float _OCCLUSION;
//			#ifdef ASE_TRANSMISSION
//				float _TransmissionShadow;
//			#endif
//			#ifdef ASE_TRANSLUCENCY
//				float _TransStrength;
//				float _TransNormal;
//				float _TransScattering;
//				float _TransDirect;
//				float _TransAmbient;
//				float _TransShadow;
//			#endif
//			#ifdef ASE_TESSELLATION
//				float _TessPhongStrength;
//				float _TessValue;
//				float _TessMin;
//				float _TessMax;
//				float _TessEdgeLength;
//				float _TessMaxDisp;
//			#endif
//			CBUFFER_END
//
//			#ifdef SCENEPICKINGPASS
//				float4 _SelectionID;
//			#endif
//
//			#ifdef SCENESELECTIONPASS
//				int _ObjectId;
//				int _PassValue;
//			#endif
//
//			
//
//			
//			PackedVaryings VertexFunction( Attributes input  )
//			{
//				PackedVaryings output = (PackedVaryings)0;
//				UNITY_SETUP_INSTANCE_ID(input);
//				UNITY_TRANSFER_INSTANCE_ID(input, output);
//				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
//
//				
//				#ifdef ASE_ABSOLUTE_VERTEX_POS
//					float3 defaultVertexValue = input.positionOS.xyz;
//				#else
//					float3 defaultVertexValue = float3(0, 0, 0);
//				#endif
//
//				float3 vertexValue = defaultVertexValue;
//
//				#ifdef ASE_ABSOLUTE_VERTEX_POS
//					input.positionOS.xyz = vertexValue;
//				#else
//					input.positionOS.xyz += vertexValue;
//				#endif
//
//				input.normalOS = input.normalOS;
//				input.tangentOS = input.tangentOS;
//
//				VertexPositionInputs vertexInput = GetVertexPositionInputs( input.positionOS.xyz );
//
//				float3 normalWS = TransformObjectToWorldNormal( input.normalOS );
//				float4 tangentWS = float4( TransformObjectToWorldDir( input.tangentOS.xyz ), input.tangentOS.w );
//
//				#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR) && defined(ASE_NEEDS_FRAG_SHADOWCOORDS)
//					output.shadowCoord = GetShadowCoord( vertexInput );
//				#endif
//
//				output.positionCS = vertexInput.positionCS;
//				output.clipPosV = vertexInput.positionCS;
//				output.positionWS = vertexInput.positionWS;
//				output.normalWS = normalWS;
//				output.tangentWS = tangentWS;
//				return output;
//			}
//
//			#if defined(ASE_TESSELLATION)
//			struct VertexControl
//			{
//				float4 positionOS : INTERNALTESSPOS;
//				float3 normalOS : NORMAL;
//				float4 tangentOS : TANGENT;
//				
//				UNITY_VERTEX_INPUT_INSTANCE_ID
//			};
//
//			struct TessellationFactors
//			{
//				float edge[3] : SV_TessFactor;
//				float inside : SV_InsideTessFactor;
//			};
//
//			VertexControl vert ( Attributes input )
//			{
//				VertexControl output;
//				UNITY_SETUP_INSTANCE_ID(input);
//				UNITY_TRANSFER_INSTANCE_ID(input, output);
//				output.positionOS = input.positionOS;
//				output.normalOS = input.normalOS;
//				output.tangentOS = input.tangentOS;
//				
//				return output;
//			}
//
//			TessellationFactors TessellationFunction (InputPatch<VertexControl,3> input)
//			{
//				TessellationFactors output;
//				float4 tf = 1;
//				float tessValue = _TessValue; float tessMin = _TessMin; float tessMax = _TessMax;
//				float edgeLength = _TessEdgeLength; float tessMaxDisp = _TessMaxDisp;
//				#if defined(ASE_FIXED_TESSELLATION)
//				tf = FixedTess( tessValue );
//				#elif defined(ASE_DISTANCE_TESSELLATION)
//				tf = DistanceBasedTess(input[0].positionOS, input[1].positionOS, input[2].positionOS, tessValue, tessMin, tessMax, GetObjectToWorldMatrix(), _WorldSpaceCameraPos );
//				#elif defined(ASE_LENGTH_TESSELLATION)
//				tf = EdgeLengthBasedTess(input[0].positionOS, input[1].positionOS, input[2].positionOS, edgeLength, GetObjectToWorldMatrix(), _WorldSpaceCameraPos, _ScreenParams );
//				#elif defined(ASE_LENGTH_CULL_TESSELLATION)
//				tf = EdgeLengthBasedTessCull(input[0].positionOS, input[1].positionOS, input[2].positionOS, edgeLength, tessMaxDisp, GetObjectToWorldMatrix(), _WorldSpaceCameraPos, _ScreenParams, unity_CameraWorldClipPlanes );
//				#endif
//				output.edge[0] = tf.x; output.edge[1] = tf.y; output.edge[2] = tf.z; output.inside = tf.w;
//				return output;
//			}
//
//			[domain("tri")]
//			[partitioning("fractional_odd")]
//			[outputtopology("triangle_cw")]
//			[patchconstantfunc("TessellationFunction")]
//			[outputcontrolpoints(3)]
//			VertexControl HullFunction(InputPatch<VertexControl, 3> patch, uint id : SV_OutputControlPointID)
//			{
//				return patch[id];
//			}
//
//			[domain("tri")]
//			PackedVaryings DomainFunction(TessellationFactors factors, OutputPatch<VertexControl, 3> patch, float3 bary : SV_DomainLocation)
//			{
//				Attributes output = (Attributes) 0;
//				output.positionOS = patch[0].positionOS * bary.x + patch[1].positionOS * bary.y + patch[2].positionOS * bary.z;
//				output.normalOS = patch[0].normalOS * bary.x + patch[1].normalOS * bary.y + patch[2].normalOS * bary.z;
//				output.tangentOS = patch[0].tangentOS * bary.x + patch[1].tangentOS * bary.y + patch[2].tangentOS * bary.z;
//				
//				#if defined(ASE_PHONG_TESSELLATION)
//				float3 pp[3];
//				for (int i = 0; i < 3; ++i)
//					pp[i] = output.positionOS.xyz - patch[i].normalOS * (dot(output.positionOS.xyz, patch[i].normalOS) - dot(patch[i].positionOS.xyz, patch[i].normalOS));
//				float phongStrength = _TessPhongStrength;
//				output.positionOS.xyz = phongStrength * (pp[0]*bary.x + pp[1]*bary.y + pp[2]*bary.z) + (1.0f-phongStrength) * output.positionOS.xyz;
//				#endif
//				UNITY_TRANSFER_INSTANCE_ID(patch[0], output);
//				return VertexFunction(output);
//			}
//			#else
//			PackedVaryings vert ( Attributes input )
//			{
//				return VertexFunction( input );
//			}
//			#endif
//
//			void frag(	PackedVaryings input
//						, out half4 outNormalWS : SV_Target0
//						#ifdef ASE_DEPTH_WRITE_ON
//						,out float outputDepth : ASE_SV_DEPTH
//						#endif
//						#ifdef _WRITE_RENDERING_LAYERS
//						, out float4 outRenderingLayers : SV_Target1
//						#endif
//						 )
//			{
//				UNITY_SETUP_INSTANCE_ID(input);
//				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX( input );
//
//				float4 ShadowCoords = float4( 0, 0, 0, 0 );
//				float3 WorldNormal = input.normalWS;
//				float4 WorldTangent = input.tangentWS;
//				float3 WorldPosition = input.positionWS;
//				float4 ClipPos = input.clipPosV;
//				float4 ScreenPos = ComputeScreenPos( input.clipPosV );
//
//				#if defined(ASE_NEEDS_FRAG_SHADOWCOORDS)
//					#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
//						ShadowCoords = input.shadowCoord;
//					#elif defined(MAIN_LIGHT_CALCULATE_SHADOWS)
//						ShadowCoords = TransformWorldToShadowCoord( WorldPosition );
//					#endif
//				#endif
//
//				
//
//				float3 Normal = float3(0, 0, 1);
//				float Alpha = 1;
//				float AlphaClipThreshold = 0.5;
//
//				#ifdef ASE_DEPTH_WRITE_ON
//					float DepthValue = input.positionCS.z;
//				#endif
//
//				#ifdef _ALPHATEST_ON
//					clip(Alpha - AlphaClipThreshold);
//				#endif
//
//				#if defined(LOD_FADE_CROSSFADE)
//					LODFadeCrossFade( input.positionCS );
//				#endif
//
//				#ifdef ASE_DEPTH_WRITE_ON
//					outputDepth = DepthValue;
//				#endif
//
//				#if defined(_GBUFFER_NORMALS_OCT)
//					float2 octNormalWS = PackNormalOctQuadEncode(WorldNormal);
//					float2 remappedOctNormalWS = saturate(octNormalWS * 0.5 + 0.5);
//					half3 packedNormalWS = PackFloat2To888(remappedOctNormalWS);
//					outNormalWS = half4(packedNormalWS, 0.0);
//				#else
//					#if defined(_NORMALMAP)
//						#if _NORMAL_DROPOFF_TS
//							float crossSign = (WorldTangent.w > 0.0 ? 1.0 : -1.0) * GetOddNegativeScale();
//							float3 bitangent = crossSign * cross(WorldNormal.xyz, WorldTangent.xyz);
//							float3 normalWS = TransformTangentToWorld(Normal, half3x3(WorldTangent.xyz, bitangent, WorldNormal.xyz));
//						#elif _NORMAL_DROPOFF_OS
//							float3 normalWS = TransformObjectToWorldNormal(Normal);
//						#elif _NORMAL_DROPOFF_WS
//							float3 normalWS = Normal;
//						#endif
//					#else
//						float3 normalWS = WorldNormal;
//					#endif
//					outNormalWS = half4(NormalizeNormalPerPixel(normalWS), 0.0);
//				#endif
//
//				#ifdef _WRITE_RENDERING_LAYERS
//					uint renderingLayers = GetMeshRenderingLayer();
//					outRenderingLayers = float4(EncodeMeshRenderingLayer(renderingLayers), 0, 0, 0);
//				#endif
//			}
//			ENDHLSL
//		}
//
//		
//		Pass
//		{
//			
//			Name "GBuffer"
//			Tags { "LightMode"="UniversalGBuffer" }
//
//			Blend One Zero, One Zero
//			ZWrite On
//			ZTest LEqual
//			Offset 0 , 0
//			ColorMask RGBA
//			
//
//			HLSLPROGRAM
//
//			#pragma multi_compile_fragment _ALPHATEST_ON
//			#define _NORMAL_DROPOFF_TS 1
//			#pragma shader_feature_local _RECEIVE_SHADOWS_OFF
//			#pragma multi_compile_instancing
//			#pragma instancing_options renderinglayer
//			#pragma multi_compile _ LOD_FADE_CROSSFADE
//			#pragma multi_compile_fog
//			#define ASE_FOG 1
//			#define ASE_VERSION 19800
//			#define ASE_SRP_VERSION 170003
//
//
//			#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
//			#pragma multi_compile_fragment _ _REFLECTION_PROBE_BLENDING
//			#pragma multi_compile_fragment _ _REFLECTION_PROBE_BOX_PROJECTION
//			#pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
//			#pragma multi_compile_fragment _ _DBUFFER_MRT1 _DBUFFER_MRT2 _DBUFFER_MRT3
//			#pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT
//			#pragma multi_compile_fragment _ _RENDER_PASS_ENABLED
//
//			#pragma multi_compile _ LIGHTMAP_SHADOW_MIXING
//			#pragma multi_compile _ _MIXED_LIGHTING_SUBTRACTIVE
//			#pragma multi_compile _ SHADOWS_SHADOWMASK
//			#pragma multi_compile _ DIRLIGHTMAP_COMBINED
//			#pragma multi_compile _ USE_LEGACY_LIGHTMAPS
//			#pragma multi_compile _ LIGHTMAP_ON
//			#pragma multi_compile _ DYNAMICLIGHTMAP_ON
//
//			#pragma vertex vert
//			#pragma fragment frag
//
//			#if defined(_SPECULAR_SETUP) && defined(_ASE_LIGHTING_SIMPLE)
//				#define _SPECULAR_COLOR 1
//			#endif
//
//			#define SHADERPASS SHADERPASS_GBUFFER
//
//			#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"
//			#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RenderingLayers.hlsl"
//			#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ProbeVolumeVariants.hlsl"
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Texture.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Input.hlsl"
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/TextureStack.hlsl"
//            #include_with_pragmas "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRenderingKeywords.hlsl"
//            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRendering.hlsl"
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/DebugMipmapStreamingMacros.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ShaderGraphFunctions.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DBuffer.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/ShaderPass.hlsl"
//
//			#if defined(LOD_FADE_CROSSFADE)
//            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/LODCrossFade.hlsl"
//            #endif
//			
//			#if defined(UNITY_INSTANCING_ENABLED) && defined(_TERRAIN_INSTANCED_PERPIXEL_NORMAL)
//				#define ENABLE_TERRAIN_PERPIXEL_NORMAL
//			#endif
//
//			
//
//			#if defined(ASE_EARLY_Z_DEPTH_OPTIMIZE) && (SHADER_TARGET >= 45)
//				#define ASE_SV_DEPTH SV_DepthLessEqual
//				#define ASE_SV_POSITION_QUALIFIERS linear noperspective centroid
//			#else
//				#define ASE_SV_DEPTH SV_Depth
//				#define ASE_SV_POSITION_QUALIFIERS
//			#endif
//
//			struct Attributes
//			{
//				float4 positionOS : POSITION;
//				float3 normalOS : NORMAL;
//				float4 tangentOS : TANGENT;
//				float4 texcoord : TEXCOORD0;
//				float4 texcoord1 : TEXCOORD1;
//				float4 texcoord2 : TEXCOORD2;
//				
//				UNITY_VERTEX_INPUT_INSTANCE_ID
//			};
//
//			struct PackedVaryings
//			{
//				ASE_SV_POSITION_QUALIFIERS float4 positionCS : SV_POSITION;
//				float4 clipPosV : TEXCOORD0;
//				float4 lightmapUVOrVertexSH : TEXCOORD1;
//				#if defined(ASE_FOG) || defined(_ADDITIONAL_LIGHTS_VERTEX)
//					half4 fogFactorAndVertexLight : TEXCOORD2;
//				#endif
//				float4 tSpace0 : TEXCOORD3;
//				float4 tSpace1 : TEXCOORD4;
//				float4 tSpace2 : TEXCOORD5;
//				#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
//				float4 shadowCoord : TEXCOORD6;
//				#endif
//				#if defined(DYNAMICLIGHTMAP_ON)
//				float2 dynamicLightmapUV : TEXCOORD7;
//				#endif
//				#if defined(USE_APV_PROBE_OCCLUSION)
//					float4 probeOcclusion : TEXCOORD8;
//				#endif
//				float4 ase_texcoord9 : TEXCOORD9;
//				UNITY_VERTEX_INPUT_INSTANCE_ID
//				UNITY_VERTEX_OUTPUT_STEREO
//			};
//
//			CBUFFER_START(UnityPerMaterial)
//			float4 _Texture2_ST;
//			float4 _COATOFARMSCOLOR;
//			float4 _SKINCOLOR;
//			float4 _HAIRCOLOR;
//			float4 _Texture0_ST;
//			float4 _SCLERACOLOR;
//			float4 _LIPSCOLOR;
//			float4 _Texture1_ST;
//			float4 _SCARSCOLOR;
//			float4 _METAL1COLOR;
//			float4 _METAL2COLOR;
//			float4 _Texture6_ST;
//			float4 _METAL3COLOR;
//			float4 _LEATHER1COLOR;
//			float4 _LEATHER2COLOR;
//			float4 _EYESCOLOR;
//			float4 _LEATHER3COLOR;
//			float4 _Texture3_ST;
//			float4 _GEMS3COLOR;
//			float4 _Texture7_ST;
//			float4 _GEMS1COLOR;
//			float4 _FEATHERS3COLOR;
//			float4 _Texture4_ST;
//			float4 _GEMS2COLOR;
//			float4 _FEATHERS1COLOR;
//			float4 _CLOTH3COLOR;
//			float4 _Texture5_ST;
//			float4 _CLOTH2COLOR;
//			float4 _CLOTH1COLOR;
//			float4 _FEATHERS2COLOR;
//			float _HAIRSMOOTHNESS;
//			float _METAL3SMOOTHNESS;
//			float _EYESSMOOTHNESS;
//			float _SCLERASMOOTHNESS;
//			float _LIPSSMOOTHNESS;
//			float _SCARSSMOOTHNESS;
//			float _METAL1SMOOTHNESS;
//			float _METAL2SMOOTHNESS;
//			float _LEATHER1SMOOTHNESS;
//			float _METAL1METALLIC;
//			float _LEATHER3SMOOTHNESS;
//			float _GEMS1SMOOTHNESS;
//			float _GEMS2SMOOTHNESS;
//			float _GEMS3SMOOTHNESS;
//			float _SmoothnessOn;
//			float _METAL2METALLIC;
//			float _METAL3METALLIC;
//			float _MetalicOn;
//			float _SKINSMOOTHNESS;
//			float _LEATHER2SMOOTHNESS;
//			float _OCCLUSION;
//			#ifdef ASE_TRANSMISSION
//				float _TransmissionShadow;
//			#endif
//			#ifdef ASE_TRANSLUCENCY
//				float _TransStrength;
//				float _TransNormal;
//				float _TransScattering;
//				float _TransDirect;
//				float _TransAmbient;
//				float _TransShadow;
//			#endif
//			#ifdef ASE_TESSELLATION
//				float _TessPhongStrength;
//				float _TessValue;
//				float _TessMin;
//				float _TessMax;
//				float _TessEdgeLength;
//				float _TessMaxDisp;
//			#endif
//			CBUFFER_END
//
//			#ifdef SCENEPICKINGPASS
//				float4 _SelectionID;
//			#endif
//
//			#ifdef SCENESELECTIONPASS
//				int _ObjectId;
//				int _PassValue;
//			#endif
//
//			sampler2D _Texture2;
//			sampler2D _Texture7;
//			sampler2D _Texture4;
//			sampler2D _Texture5;
//			sampler2D _Texture3;
//			sampler2D _Texture6;
//			sampler2D _Texture1;
//			sampler2D _Texture0;
//			sampler2D _COATOFARMSMASK;
//
//
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/UnityGBuffer.hlsl"
//
//			
//			PackedVaryings VertexFunction( Attributes input  )
//			{
//				PackedVaryings output = (PackedVaryings)0;
//				UNITY_SETUP_INSTANCE_ID(input);
//				UNITY_TRANSFER_INSTANCE_ID(input, output);
//				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
//
//				output.ase_texcoord9.xy = input.texcoord.xy;
//				output.ase_texcoord9.zw = input.texcoord1.xy;
//				#ifdef ASE_ABSOLUTE_VERTEX_POS
//					float3 defaultVertexValue = input.positionOS.xyz;
//				#else
//					float3 defaultVertexValue = float3(0, 0, 0);
//				#endif
//
//				float3 vertexValue = defaultVertexValue;
//
//				#ifdef ASE_ABSOLUTE_VERTEX_POS
//					input.positionOS.xyz = vertexValue;
//				#else
//					input.positionOS.xyz += vertexValue;
//				#endif
//
//				input.normalOS = input.normalOS;
//				input.tangentOS = input.tangentOS;
//
//				VertexPositionInputs vertexInput = GetVertexPositionInputs( input.positionOS.xyz );
//				VertexNormalInputs normalInput = GetVertexNormalInputs( input.normalOS, input.tangentOS );
//
//				output.tSpace0 = float4( normalInput.normalWS, vertexInput.positionWS.x);
//				output.tSpace1 = float4( normalInput.tangentWS, vertexInput.positionWS.y);
//				output.tSpace2 = float4( normalInput.bitangentWS, vertexInput.positionWS.z);
//
//				#if defined(LIGHTMAP_ON)
//					OUTPUT_LIGHTMAP_UV(input.texcoord1, unity_LightmapST, output.lightmapUVOrVertexSH.xy);
//				#endif
//
//				#if defined(DYNAMICLIGHTMAP_ON)
//					output.dynamicLightmapUV.xy = input.texcoord2.xy * unity_DynamicLightmapST.xy + unity_DynamicLightmapST.zw;
//				#endif
//
//				OUTPUT_SH4( vertexInput.positionWS, normalInput.normalWS.xyz, GetWorldSpaceNormalizeViewDir( vertexInput.positionWS ), output.lightmapUVOrVertexSH.xyz, output.probeOcclusion );
//
//				#if defined(ENABLE_TERRAIN_PERPIXEL_NORMAL)
//					output.lightmapUVOrVertexSH.zw = input.texcoord.xy;
//					output.lightmapUVOrVertexSH.xy = input.texcoord.xy * unity_LightmapST.xy + unity_LightmapST.zw;
//				#endif
//
//				#if defined(ASE_FOG) || defined(_ADDITIONAL_LIGHTS_VERTEX)
//					output.fogFactorAndVertexLight = 0;
//					#if defined(ASE_FOG) && !defined(_FOG_FRAGMENT)
//						// @diogo: no fog applied in GBuffer
//					#endif
//					#ifdef _ADDITIONAL_LIGHTS_VERTEX
//						half3 vertexLight = VertexLighting( vertexInput.positionWS, normalInput.normalWS );
//						output.fogFactorAndVertexLight.yzw = vertexLight;
//					#endif
//				#endif
//
//				#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
//					output.shadowCoord = GetShadowCoord( vertexInput );
//				#endif
//
//				output.positionCS = vertexInput.positionCS;
//				output.clipPosV = vertexInput.positionCS;
//				return output;
//			}
//
//			#if defined(ASE_TESSELLATION)
//			struct VertexControl
//			{
//				float4 positionOS : INTERNALTESSPOS;
//				float3 normalOS : NORMAL;
//				float4 tangentOS : TANGENT;
//				float4 texcoord : TEXCOORD0;
//				float4 texcoord1 : TEXCOORD1;
//				float4 texcoord2 : TEXCOORD2;
//				
//				UNITY_VERTEX_INPUT_INSTANCE_ID
//			};
//
//			struct TessellationFactors
//			{
//				float edge[3] : SV_TessFactor;
//				float inside : SV_InsideTessFactor;
//			};
//
//			VertexControl vert ( Attributes input )
//			{
//				VertexControl output;
//				UNITY_SETUP_INSTANCE_ID(input);
//				UNITY_TRANSFER_INSTANCE_ID(input, output);
//				output.positionOS = input.positionOS;
//				output.normalOS = input.normalOS;
//				output.tangentOS = input.tangentOS;
//				output.texcoord = input.texcoord;
//				output.texcoord1 = input.texcoord1;
//				output.texcoord2 = input.texcoord2;
//				
//				return output;
//			}
//
//			TessellationFactors TessellationFunction (InputPatch<VertexControl,3> input)
//			{
//				TessellationFactors output;
//				float4 tf = 1;
//				float tessValue = _TessValue; float tessMin = _TessMin; float tessMax = _TessMax;
//				float edgeLength = _TessEdgeLength; float tessMaxDisp = _TessMaxDisp;
//				#if defined(ASE_FIXED_TESSELLATION)
//				tf = FixedTess( tessValue );
//				#elif defined(ASE_DISTANCE_TESSELLATION)
//				tf = DistanceBasedTess(input[0].positionOS, input[1].positionOS, input[2].positionOS, tessValue, tessMin, tessMax, GetObjectToWorldMatrix(), _WorldSpaceCameraPos );
//				#elif defined(ASE_LENGTH_TESSELLATION)
//				tf = EdgeLengthBasedTess(input[0].positionOS, input[1].positionOS, input[2].positionOS, edgeLength, GetObjectToWorldMatrix(), _WorldSpaceCameraPos, _ScreenParams );
//				#elif defined(ASE_LENGTH_CULL_TESSELLATION)
//				tf = EdgeLengthBasedTessCull(input[0].positionOS, input[1].positionOS, input[2].positionOS, edgeLength, tessMaxDisp, GetObjectToWorldMatrix(), _WorldSpaceCameraPos, _ScreenParams, unity_CameraWorldClipPlanes );
//				#endif
//				output.edge[0] = tf.x; output.edge[1] = tf.y; output.edge[2] = tf.z; output.inside = tf.w;
//				return output;
//			}
//
//			[domain("tri")]
//			[partitioning("fractional_odd")]
//			[outputtopology("triangle_cw")]
//			[patchconstantfunc("TessellationFunction")]
//			[outputcontrolpoints(3)]
//			VertexControl HullFunction(InputPatch<VertexControl, 3> patch, uint id : SV_OutputControlPointID)
//			{
//				return patch[id];
//			}
//
//			[domain("tri")]
//			PackedVaryings DomainFunction(TessellationFactors factors, OutputPatch<VertexControl, 3> patch, float3 bary : SV_DomainLocation)
//			{
//				Attributes output = (Attributes) 0;
//				output.positionOS = patch[0].positionOS * bary.x + patch[1].positionOS * bary.y + patch[2].positionOS * bary.z;
//				output.normalOS = patch[0].normalOS * bary.x + patch[1].normalOS * bary.y + patch[2].normalOS * bary.z;
//				output.tangentOS = patch[0].tangentOS * bary.x + patch[1].tangentOS * bary.y + patch[2].tangentOS * bary.z;
//				output.texcoord = patch[0].texcoord * bary.x + patch[1].texcoord * bary.y + patch[2].texcoord * bary.z;
//				output.texcoord1 = patch[0].texcoord1 * bary.x + patch[1].texcoord1 * bary.y + patch[2].texcoord1 * bary.z;
//				output.texcoord2 = patch[0].texcoord2 * bary.x + patch[1].texcoord2 * bary.y + patch[2].texcoord2 * bary.z;
//				
//				#if defined(ASE_PHONG_TESSELLATION)
//				float3 pp[3];
//				for (int i = 0; i < 3; ++i)
//					pp[i] = output.positionOS.xyz - patch[i].normalOS * (dot(output.positionOS.xyz, patch[i].normalOS) - dot(patch[i].positionOS.xyz, patch[i].normalOS));
//				float phongStrength = _TessPhongStrength;
//				output.positionOS.xyz = phongStrength * (pp[0]*bary.x + pp[1]*bary.y + pp[2]*bary.z) + (1.0f-phongStrength) * output.positionOS.xyz;
//				#endif
//				UNITY_TRANSFER_INSTANCE_ID(patch[0], output);
//				return VertexFunction(output);
//			}
//			#else
//			PackedVaryings vert ( Attributes input )
//			{
//				return VertexFunction( input );
//			}
//			#endif
//
//			FragmentOutput frag ( PackedVaryings input
//								#ifdef ASE_DEPTH_WRITE_ON
//								,out float outputDepth : ASE_SV_DEPTH
//								#endif
//								 )
//			{
//				UNITY_SETUP_INSTANCE_ID(input);
//				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
//
//				#if defined(LOD_FADE_CROSSFADE)
//					LODFadeCrossFade( input.positionCS );
//				#endif
//
//				#if defined(ENABLE_TERRAIN_PERPIXEL_NORMAL)
//					float2 sampleCoords = (input.lightmapUVOrVertexSH.zw / _TerrainHeightmapRecipSize.zw + 0.5f) * _TerrainHeightmapRecipSize.xy;
//					float3 WorldNormal = TransformObjectToWorldNormal(normalize(SAMPLE_TEXTURE2D(_TerrainNormalmapTexture, sampler_TerrainNormalmapTexture, sampleCoords).rgb * 2 - 1));
//					float3 WorldTangent = -cross(GetObjectToWorldMatrix()._13_23_33, WorldNormal);
//					float3 WorldBiTangent = cross(WorldNormal, -WorldTangent);
//				#else
//					float3 WorldNormal = normalize( input.tSpace0.xyz );
//					float3 WorldTangent = input.tSpace1.xyz;
//					float3 WorldBiTangent = input.tSpace2.xyz;
//				#endif
//
//				float3 WorldPosition = float3(input.tSpace0.w,input.tSpace1.w,input.tSpace2.w);
//				float3 WorldViewDirection = _WorldSpaceCameraPos.xyz  - WorldPosition;
//				float4 ShadowCoords = float4( 0, 0, 0, 0 );
//				float4 ClipPos = input.clipPosV;
//				float4 ScreenPos = ComputeScreenPos( input.clipPosV );
//
//				float2 NormalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);
//
//				#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
//					ShadowCoords = input.shadowCoord;
//				#elif defined(MAIN_LIGHT_CALCULATE_SHADOWS)
//					ShadowCoords = TransformWorldToShadowCoord( WorldPosition );
//				#else
//					ShadowCoords = float4(0, 0, 0, 0);
//				#endif
//
//				WorldViewDirection = SafeNormalize( WorldViewDirection );
//
//				float2 uv_Texture2 = input.ase_texcoord9.xy * _Texture2_ST.xy + _Texture2_ST.zw;
//				float4 tex2DNode199 = tex2D( _Texture2, uv_Texture2 );
//				float2 uv_Texture7 = input.ase_texcoord9.xy * _Texture7_ST.xy + _Texture7_ST.zw;
//				float4 tex2DNode222 = tex2D( _Texture7, uv_Texture7 );
//				float3 temp_cast_0 = (tex2DNode222.b).xxx;
//				float temp_output_215_0 = saturate( ( 1.0 - ( ( distance( temp_cast_0 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult219 = lerp( float4( 0,0,0,0 ) , ( tex2DNode199 * _GEMS3COLOR ) , temp_output_215_0);
//				float3 temp_cast_1 = (tex2DNode222.g).xxx;
//				float temp_output_216_0 = saturate( ( 1.0 - ( ( distance( temp_cast_1 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult214 = lerp( lerpResult219 , ( tex2DNode199 * _GEMS2COLOR ) , temp_output_216_0);
//				float3 temp_cast_2 = (tex2DNode222.r).xxx;
//				float temp_output_213_0 = saturate( ( 1.0 - ( ( distance( temp_cast_2 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult217 = lerp( lerpResult214 , ( tex2DNode199 * _GEMS1COLOR ) , temp_output_213_0);
//				float2 uv_Texture4 = input.ase_texcoord9.xy * _Texture4_ST.xy + _Texture4_ST.zw;
//				float4 tex2DNode181 = tex2D( _Texture4, uv_Texture4 );
//				float3 temp_cast_3 = (tex2DNode181.b).xxx;
//				float4 lerpResult182 = lerp( lerpResult217 , ( tex2DNode199 * _FEATHERS3COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_3 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
//				float3 temp_cast_4 = (tex2DNode181.g).xxx;
//				float4 lerpResult189 = lerp( lerpResult182 , ( tex2DNode199 * _FEATHERS2COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_4 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
//				float3 temp_cast_5 = (tex2DNode181.r).xxx;
//				float4 lerpResult184 = lerp( lerpResult189 , ( tex2DNode199 * _FEATHERS1COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_5 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
//				float2 uv_Texture5 = input.ase_texcoord9.xy * _Texture5_ST.xy + _Texture5_ST.zw;
//				float4 tex2DNode170 = tex2D( _Texture5, uv_Texture5 );
//				float3 temp_cast_6 = (tex2DNode170.b).xxx;
//				float4 lerpResult171 = lerp( lerpResult184 , ( tex2DNode199 * _CLOTH3COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_6 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
//				float3 temp_cast_7 = (tex2DNode170.g).xxx;
//				float4 lerpResult178 = lerp( lerpResult171 , ( tex2DNode199 * _CLOTH2COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_7 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
//				float3 temp_cast_8 = (tex2DNode170.r).xxx;
//				float4 lerpResult173 = lerp( lerpResult178 , ( tex2DNode199 * _CLOTH1COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_8 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
//				float2 uv_Texture3 = input.ase_texcoord9.xy * _Texture3_ST.xy + _Texture3_ST.zw;
//				float4 tex2DNode159 = tex2D( _Texture3, uv_Texture3 );
//				float3 temp_cast_9 = (tex2DNode159.b).xxx;
//				float temp_output_165_0 = saturate( ( 1.0 - ( ( distance( temp_cast_9 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult160 = lerp( lerpResult173 , ( tex2DNode199 * _LEATHER3COLOR ) , temp_output_165_0);
//				float3 temp_cast_10 = (tex2DNode159.g).xxx;
//				float temp_output_158_0 = saturate( ( 1.0 - ( ( distance( temp_cast_10 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult167 = lerp( lerpResult160 , ( tex2DNode199 * _LEATHER2COLOR ) , temp_output_158_0);
//				float3 temp_cast_11 = (tex2DNode159.r).xxx;
//				float temp_output_157_0 = saturate( ( 1.0 - ( ( distance( temp_cast_11 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult162 = lerp( lerpResult167 , ( tex2DNode199 * _LEATHER1COLOR ) , temp_output_157_0);
//				float2 uv_Texture6 = input.ase_texcoord9.xy * _Texture6_ST.xy + _Texture6_ST.zw;
//				float4 tex2DNode121 = tex2D( _Texture6, uv_Texture6 );
//				float3 temp_cast_12 = (tex2DNode121.b).xxx;
//				float temp_output_117_0 = saturate( ( 1.0 - ( ( distance( temp_cast_12 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult118 = lerp( lerpResult162 , ( tex2DNode199 * _METAL3COLOR ) , temp_output_117_0);
//				float3 temp_cast_13 = (tex2DNode121.g).xxx;
//				float temp_output_127_0 = saturate( ( 1.0 - ( ( distance( temp_cast_13 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult128 = lerp( lerpResult118 , ( tex2DNode199 * _METAL2COLOR ) , temp_output_127_0);
//				float3 temp_cast_14 = (tex2DNode121.r).xxx;
//				float temp_output_123_0 = saturate( ( 1.0 - ( ( distance( temp_cast_14 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult122 = lerp( lerpResult128 , ( tex2DNode199 * _METAL1COLOR ) , temp_output_123_0);
//				float2 uv_Texture1 = input.ase_texcoord9.xy * _Texture1_ST.xy + _Texture1_ST.zw;
//				float4 tex2DNode144 = tex2D( _Texture1, uv_Texture1 );
//				float3 temp_cast_15 = (tex2DNode144.b).xxx;
//				float temp_output_145_0 = saturate( ( 1.0 - ( ( distance( temp_cast_15 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult148 = lerp( lerpResult122 , ( tex2DNode199 * _SCARSCOLOR ) , temp_output_145_0);
//				float3 temp_cast_16 = (tex2DNode144.g).xxx;
//				float temp_output_149_0 = saturate( ( 1.0 - ( ( distance( temp_cast_16 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult151 = lerp( lerpResult148 , ( tex2DNode199 * _LIPSCOLOR ) , temp_output_149_0);
//				float3 temp_cast_17 = (tex2DNode144.r).xxx;
//				float temp_output_150_0 = saturate( ( 1.0 - ( ( distance( temp_cast_17 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult153 = lerp( lerpResult151 , ( tex2DNode199 * _SCLERACOLOR ) , temp_output_150_0);
//				float2 uv_Texture0 = input.ase_texcoord9.xy * _Texture0_ST.xy + _Texture0_ST.zw;
//				float4 tex2DNode37 = tex2D( _Texture0, uv_Texture0 );
//				float3 temp_cast_18 = (tex2DNode37.b).xxx;
//				float temp_output_71_0 = saturate( ( 1.0 - ( ( distance( temp_cast_18 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult73 = lerp( lerpResult153 , ( tex2DNode199 * _EYESCOLOR ) , temp_output_71_0);
//				float3 temp_cast_19 = (tex2DNode37.g).xxx;
//				float temp_output_67_0 = saturate( ( 1.0 - ( ( distance( temp_cast_19 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult69 = lerp( lerpResult73 , ( tex2DNode199 * _HAIRCOLOR ) , temp_output_67_0);
//				float3 temp_cast_20 = (tex2DNode37.r).xxx;
//				float temp_output_63_0 = saturate( ( 1.0 - ( ( distance( temp_cast_20 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) );
//				float4 lerpResult62 = lerp( lerpResult69 , ( tex2DNode199 * _SKINCOLOR ) , temp_output_63_0);
//				float2 uv1_COATOFARMSMASK10 = input.ase_texcoord9.zw;
//				float temp_output_9_0 = ( 1.0 - tex2D( _COATOFARMSMASK, uv1_COATOFARMSMASK10 ).a );
//				float4 temp_cast_21 = (temp_output_9_0).xxxx;
//				float4 temp_output_1_0_g93 = temp_cast_21;
//				float4 color25 = IsGammaSpace() ? float4(0,0,0,0) : float4(0,0,0,0);
//				float4 temp_output_2_0_g93 = color25;
//				float temp_output_11_0_g93 = distance( temp_output_1_0_g93 , temp_output_2_0_g93 );
//				float2 _Vector0 = float2(1.6,1);
//				float4 lerpResult21_g93 = lerp( _COATOFARMSCOLOR , temp_output_1_0_g93 , saturate( ( ( temp_output_11_0_g93 - _Vector0.x ) / max( _Vector0.y , 1E-05 ) ) ));
//				float4 lerpResult64 = lerp( lerpResult62 , lerpResult21_g93 , ( 1.0 - temp_output_9_0 ));
//				
//				float lerpResult315 = lerp( 0.0 , _METAL3METALLIC , temp_output_117_0);
//				float lerpResult319 = lerp( lerpResult315 , _METAL2METALLIC , temp_output_127_0);
//				float lerpResult316 = lerp( lerpResult319 , _METAL1METALLIC , temp_output_123_0);
//				
//				float lerpResult342 = lerp( 0.0 , _GEMS3SMOOTHNESS , temp_output_215_0);
//				float lerpResult338 = lerp( lerpResult342 , _GEMS2SMOOTHNESS , temp_output_216_0);
//				float lerpResult340 = lerp( lerpResult338 , _GEMS1SMOOTHNESS , temp_output_213_0);
//				float lerpResult336 = lerp( lerpResult340 , _LEATHER3SMOOTHNESS , temp_output_165_0);
//				float lerpResult332 = lerp( lerpResult336 , _LEATHER2SMOOTHNESS , temp_output_158_0);
//				float lerpResult334 = lerp( lerpResult332 , _LEATHER1SMOOTHNESS , temp_output_157_0);
//				float lerpResult327 = lerp( lerpResult334 , _METAL3SMOOTHNESS , temp_output_117_0);
//				float lerpResult331 = lerp( lerpResult327 , _METAL2SMOOTHNESS , temp_output_127_0);
//				float lerpResult328 = lerp( lerpResult331 , _METAL1SMOOTHNESS , temp_output_123_0);
//				float lerpResult321 = lerp( lerpResult328 , _SCARSSMOOTHNESS , temp_output_145_0);
//				float lerpResult325 = lerp( lerpResult321 , _LIPSSMOOTHNESS , temp_output_149_0);
//				float lerpResult322 = lerp( lerpResult325 , _SCLERASMOOTHNESS , temp_output_150_0);
//				float lerpResult306 = lerp( lerpResult322 , _EYESSMOOTHNESS , temp_output_71_0);
//				float lerpResult304 = lerp( lerpResult306 , _HAIRSMOOTHNESS , temp_output_67_0);
//				float lerpResult302 = lerp( lerpResult304 , _SKINSMOOTHNESS , temp_output_63_0);
//				
//
//				float3 BaseColor = lerpResult64.rgb;
//				float3 Normal = float3(0, 0, 1);
//				float3 Emission = 0;
//				float3 Specular = 0.5;
//				float Metallic = (( _MetalicOn )?( lerpResult316 ):( 0.0 ));
//				float Smoothness = (( _SmoothnessOn )?( lerpResult302 ):( 0.0 ));
//				float Occlusion = (1.0 + (_OCCLUSION - 0.0) * (0.5 - 1.0) / (1.0 - 0.0));
//				float Alpha = 1;
//				float AlphaClipThreshold = 0.5;
//				float AlphaClipThresholdShadow = 0.5;
//				float3 BakedGI = 0;
//				float3 RefractionColor = 1;
//				float RefractionIndex = 1;
//				float3 Transmission = 1;
//				float3 Translucency = 1;
//
//				#ifdef ASE_DEPTH_WRITE_ON
//					float DepthValue = input.positionCS.z;
//				#endif
//
//				#ifdef _ALPHATEST_ON
//					clip(Alpha - AlphaClipThreshold);
//				#endif
//
//				InputData inputData = (InputData)0;
//				inputData.positionWS = WorldPosition;
//				inputData.positionCS = input.positionCS;
//				inputData.shadowCoord = ShadowCoords;
//
//				#ifdef _NORMALMAP
//					#if _NORMAL_DROPOFF_TS
//						inputData.normalWS = TransformTangentToWorld(Normal, half3x3( WorldTangent, WorldBiTangent, WorldNormal ));
//					#elif _NORMAL_DROPOFF_OS
//						inputData.normalWS = TransformObjectToWorldNormal(Normal);
//					#elif _NORMAL_DROPOFF_WS
//						inputData.normalWS = Normal;
//					#endif
//				#else
//					inputData.normalWS = WorldNormal;
//				#endif
//
//				inputData.normalWS = NormalizeNormalPerPixel(inputData.normalWS);
//				inputData.viewDirectionWS = SafeNormalize( WorldViewDirection );
//
//				#ifdef ASE_FOG
//					// @diogo: no fog applied in GBuffer
//				#endif
//				#ifdef _ADDITIONAL_LIGHTS_VERTEX
//					inputData.vertexLighting = input.fogFactorAndVertexLight.yzw;
//				#endif
//
//				#if defined(ENABLE_TERRAIN_PERPIXEL_NORMAL)
//					float3 SH = SampleSH(inputData.normalWS.xyz);
//				#else
//					float3 SH = input.lightmapUVOrVertexSH.xyz;
//				#endif
//
//				#if defined(DYNAMICLIGHTMAP_ON)
//					inputData.bakedGI = SAMPLE_GI(input.lightmapUVOrVertexSH.xy, input.dynamicLightmapUV.xy, SH, inputData.normalWS);
//					inputData.shadowMask = SAMPLE_SHADOWMASK(input.lightmapUVOrVertexSH.xy);
//				#elif !defined(LIGHTMAP_ON) && (defined(PROBE_VOLUMES_L1) || defined(PROBE_VOLUMES_L2))
//					inputData.bakedGI = SAMPLE_GI( SH, GetAbsolutePositionWS(inputData.positionWS),
//						inputData.normalWS,
//						inputData.viewDirectionWS,
//						input.positionCS.xy,
//						input.probeOcclusion,
//						inputData.shadowMask );
//				#else
//					inputData.bakedGI = SAMPLE_GI(input.lightmapUVOrVertexSH.xy, SH, inputData.normalWS);
//					inputData.shadowMask = SAMPLE_SHADOWMASK(input.lightmapUVOrVertexSH.xy);
//				#endif
//
//				#ifdef ASE_BAKEDGI
//					inputData.bakedGI = BakedGI;
//				#endif
//
//				inputData.normalizedScreenSpaceUV = NormalizedScreenSpaceUV;
//
//				#if defined(DEBUG_DISPLAY)
//					#if defined(DYNAMICLIGHTMAP_ON)
//						inputData.dynamicLightmapUV = input.dynamicLightmapUV.xy;
//						#endif
//					#if defined(LIGHTMAP_ON)
//						inputData.staticLightmapUV = input.lightmapUVOrVertexSH.xy;
//					#else
//						inputData.vertexSH = SH;
//					#endif
//					#if defined(USE_APV_PROBE_OCCLUSION)
//						inputData.probeOcclusion = input.probeOcclusion;
//					#endif
//				#endif
//
//				#ifdef _DBUFFER
//					ApplyDecal(input.positionCS,
//						BaseColor,
//						Specular,
//						inputData.normalWS,
//						Metallic,
//						Occlusion,
//						Smoothness);
//				#endif
//
//				BRDFData brdfData;
//				InitializeBRDFData
//				(BaseColor, Metallic, Specular, Smoothness, Alpha, brdfData);
//
//				Light mainLight = GetMainLight(inputData.shadowCoord, inputData.positionWS, inputData.shadowMask);
//				half4 color;
//				MixRealtimeAndBakedGI(mainLight, inputData.normalWS, inputData.bakedGI, inputData.shadowMask);
//				color.rgb = GlobalIllumination(brdfData, inputData.bakedGI, Occlusion, inputData.positionWS, inputData.normalWS, inputData.viewDirectionWS);
//				color.a = Alpha;
//
//				#ifdef ASE_FINAL_COLOR_ALPHA_MULTIPLY
//					color.rgb *= color.a;
//				#endif
//
//				#ifdef ASE_DEPTH_WRITE_ON
//					outputDepth = DepthValue;
//				#endif
//
//				return BRDFDataToGbuffer(brdfData, inputData, Smoothness, Emission + color.rgb, Occlusion);
//			}
//
//			ENDHLSL
//		}
//
//		
//		Pass
//		{
//			
//			Name "SceneSelectionPass"
//			Tags { "LightMode"="SceneSelectionPass" }
//
//			Cull Off
//			AlphaToMask Off
//
//			HLSLPROGRAM
//
//			#define _NORMAL_DROPOFF_TS 1
//			#define ASE_FOG 1
//			#define ASE_VERSION 19800
//			#define ASE_SRP_VERSION 170003
//
//
//			#pragma vertex vert
//			#pragma fragment frag
//
//			#if defined(_SPECULAR_SETUP) && defined(_ASE_LIGHTING_SIMPLE)
//				#define _SPECULAR_COLOR 1
//			#endif
//
//			#define SCENESELECTIONPASS 1
//
//			#define ATTRIBUTES_NEED_NORMAL
//			#define ATTRIBUTES_NEED_TANGENT
//			#define SHADERPASS SHADERPASS_DEPTHONLY
//
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Texture.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Input.hlsl"
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/TextureStack.hlsl"
//            #include_with_pragmas "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRenderingKeywords.hlsl"
//            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRendering.hlsl"
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/DebugMipmapStreamingMacros.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ShaderGraphFunctions.hlsl"
//			#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/ShaderPass.hlsl"
//
//			
//
//			struct Attributes
//			{
//				float4 positionOS : POSITION;
//				float3 normalOS : NORMAL;
//				
//				UNITY_VERTEX_INPUT_INSTANCE_ID
//			};
//
//			struct PackedVaryings
//			{
//				float4 positionCS : SV_POSITION;
//				
//				UNITY_VERTEX_INPUT_INSTANCE_ID
//				UNITY_VERTEX_OUTPUT_STEREO
//			};
//
//			CBUFFER_START(UnityPerMaterial)
//			float4 _Texture2_ST;
//			float4 _COATOFARMSCOLOR;
//			float4 _SKINCOLOR;
//			float4 _HAIRCOLOR;
//			float4 _Texture0_ST;
//			float4 _SCLERACOLOR;
//			float4 _LIPSCOLOR;
//			float4 _Texture1_ST;
//			float4 _SCARSCOLOR;
//			float4 _METAL1COLOR;
//			float4 _METAL2COLOR;
//			float4 _Texture6_ST;
//			float4 _METAL3COLOR;
//			float4 _LEATHER1COLOR;
//			float4 _LEATHER2COLOR;
//			float4 _EYESCOLOR;
//			float4 _LEATHER3COLOR;
//			float4 _Texture3_ST;
//			float4 _GEMS3COLOR;
//			float4 _Texture7_ST;
//			float4 _GEMS1COLOR;
//			float4 _FEATHERS3COLOR;
//			float4 _Texture4_ST;
//			float4 _GEMS2COLOR;
//			float4 _FEATHERS1COLOR;
//			float4 _CLOTH3COLOR;
//			float4 _Texture5_ST;
//			float4 _CLOTH2COLOR;
//			float4 _CLOTH1COLOR;
//			float4 _FEATHERS2COLOR;
//			float _HAIRSMOOTHNESS;
//			float _METAL3SMOOTHNESS;
//			float _EYESSMOOTHNESS;
//			float _SCLERASMOOTHNESS;
//			float _LIPSSMOOTHNESS;
//			float _SCARSSMOOTHNESS;
//			float _METAL1SMOOTHNESS;
//			float _METAL2SMOOTHNESS;
//			float _LEATHER1SMOOTHNESS;
//			float _METAL1METALLIC;
//			float _LEATHER3SMOOTHNESS;
//			float _GEMS1SMOOTHNESS;
//			float _GEMS2SMOOTHNESS;
//			float _GEMS3SMOOTHNESS;
//			float _SmoothnessOn;
//			float _METAL2METALLIC;
//			float _METAL3METALLIC;
//			float _MetalicOn;
//			float _SKINSMOOTHNESS;
//			float _LEATHER2SMOOTHNESS;
//			float _OCCLUSION;
//			#ifdef ASE_TRANSMISSION
//				float _TransmissionShadow;
//			#endif
//			#ifdef ASE_TRANSLUCENCY
//				float _TransStrength;
//				float _TransNormal;
//				float _TransScattering;
//				float _TransDirect;
//				float _TransAmbient;
//				float _TransShadow;
//			#endif
//			#ifdef ASE_TESSELLATION
//				float _TessPhongStrength;
//				float _TessValue;
//				float _TessMin;
//				float _TessMax;
//				float _TessEdgeLength;
//				float _TessMaxDisp;
//			#endif
//			CBUFFER_END
//
//			#ifdef SCENEPICKINGPASS
//				float4 _SelectionID;
//			#endif
//
//			#ifdef SCENESELECTIONPASS
//				int _ObjectId;
//				int _PassValue;
//			#endif
//
//			
//
//			
//			struct SurfaceDescription
//			{
//				float Alpha;
//				float AlphaClipThreshold;
//			};
//
//			PackedVaryings VertexFunction(Attributes input  )
//			{
//				PackedVaryings output;
//				ZERO_INITIALIZE(PackedVaryings, output);
//
//				UNITY_SETUP_INSTANCE_ID(input);
//				UNITY_TRANSFER_INSTANCE_ID(input, output);
//				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
//
//				
//
//				#ifdef ASE_ABSOLUTE_VERTEX_POS
//					float3 defaultVertexValue = input.positionOS.xyz;
//				#else
//					float3 defaultVertexValue = float3(0, 0, 0);
//				#endif
//
//				float3 vertexValue = defaultVertexValue;
//
//				#ifdef ASE_ABSOLUTE_VERTEX_POS
//					input.positionOS.xyz = vertexValue;
//				#else
//					input.positionOS.xyz += vertexValue;
//				#endif
//
//				input.normalOS = input.normalOS;
//
//				float3 positionWS = TransformObjectToWorld( input.positionOS.xyz );
//
//				output.positionCS = TransformWorldToHClip(positionWS);
//
//				return output;
//			}
//
//			#if defined(ASE_TESSELLATION)
//			struct VertexControl
//			{
//				float4 positionOS : INTERNALTESSPOS;
//				float3 normalOS : NORMAL;
//				
//				UNITY_VERTEX_INPUT_INSTANCE_ID
//			};
//
//			struct TessellationFactors
//			{
//				float edge[3] : SV_TessFactor;
//				float inside : SV_InsideTessFactor;
//			};
//
//			VertexControl vert ( Attributes input )
//			{
//				VertexControl output;
//				UNITY_SETUP_INSTANCE_ID(input);
//				UNITY_TRANSFER_INSTANCE_ID(input, output);
//				output.positionOS = input.positionOS;
//				output.normalOS = input.normalOS;
//				
//				return output;
//			}
//
//			TessellationFactors TessellationFunction (InputPatch<VertexControl,3> input)
//			{
//				TessellationFactors output;
//				float4 tf = 1;
//				float tessValue = _TessValue; float tessMin = _TessMin; float tessMax = _TessMax;
//				float edgeLength = _TessEdgeLength; float tessMaxDisp = _TessMaxDisp;
//				#if defined(ASE_FIXED_TESSELLATION)
//				tf = FixedTess( tessValue );
//				#elif defined(ASE_DISTANCE_TESSELLATION)
//				tf = DistanceBasedTess(input[0].positionOS, input[1].positionOS, input[2].positionOS, tessValue, tessMin, tessMax, GetObjectToWorldMatrix(), _WorldSpaceCameraPos );
//				#elif defined(ASE_LENGTH_TESSELLATION)
//				tf = EdgeLengthBasedTess(input[0].positionOS, input[1].positionOS, input[2].positionOS, edgeLength, GetObjectToWorldMatrix(), _WorldSpaceCameraPos, _ScreenParams );
//				#elif defined(ASE_LENGTH_CULL_TESSELLATION)
//				tf = EdgeLengthBasedTessCull(input[0].positionOS, input[1].positionOS, input[2].positionOS, edgeLength, tessMaxDisp, GetObjectToWorldMatrix(), _WorldSpaceCameraPos, _ScreenParams, unity_CameraWorldClipPlanes );
//				#endif
//				output.edge[0] = tf.x; output.edge[1] = tf.y; output.edge[2] = tf.z; output.inside = tf.w;
//				return output;
//			}
//
//			[domain("tri")]
//			[partitioning("fractional_odd")]
//			[outputtopology("triangle_cw")]
//			[patchconstantfunc("TessellationFunction")]
//			[outputcontrolpoints(3)]
//			VertexControl HullFunction(InputPatch<VertexControl, 3> patch, uint id : SV_OutputControlPointID)
//			{
//				return patch[id];
//			}
//
//			[domain("tri")]
//			PackedVaryings DomainFunction(TessellationFactors factors, OutputPatch<VertexControl, 3> patch, float3 bary : SV_DomainLocation)
//			{
//				Attributes output = (Attributes) 0;
//				output.positionOS = patch[0].positionOS * bary.x + patch[1].positionOS * bary.y + patch[2].positionOS * bary.z;
//				output.normalOS = patch[0].normalOS * bary.x + patch[1].normalOS * bary.y + patch[2].normalOS * bary.z;
//				
//				#if defined(ASE_PHONG_TESSELLATION)
//				float3 pp[3];
//				for (int i = 0; i < 3; ++i)
//					pp[i] = output.positionOS.xyz - patch[i].normalOS * (dot(output.positionOS.xyz, patch[i].normalOS) - dot(patch[i].positionOS.xyz, patch[i].normalOS));
//				float phongStrength = _TessPhongStrength;
//				output.positionOS.xyz = phongStrength * (pp[0]*bary.x + pp[1]*bary.y + pp[2]*bary.z) + (1.0f-phongStrength) * output.positionOS.xyz;
//				#endif
//				UNITY_TRANSFER_INSTANCE_ID(patch[0], output);
//				return VertexFunction(output);
//			}
//			#else
//			PackedVaryings vert ( Attributes input )
//			{
//				return VertexFunction( input );
//			}
//			#endif
//
//			half4 frag(PackedVaryings input ) : SV_Target
//			{
//				SurfaceDescription surfaceDescription = (SurfaceDescription)0;
//
//				
//
//				surfaceDescription.Alpha = 1;
//				surfaceDescription.AlphaClipThreshold = 0.5;
//
//				#if _ALPHATEST_ON
//					float alphaClipThreshold = 0.01f;
//					#if ALPHA_CLIP_THRESHOLD
//						alphaClipThreshold = surfaceDescription.AlphaClipThreshold;
//					#endif
//					clip(surfaceDescription.Alpha - alphaClipThreshold);
//				#endif
//
//				half4 outColor = 0;
//
//				#ifdef SCENESELECTIONPASS
//					outColor = half4(_ObjectId, _PassValue, 1.0, 1.0);
//				#elif defined(SCENEPICKINGPASS)
//					outColor = _SelectionID;
//				#endif
//
//				return outColor;
//			}
//
//			ENDHLSL
//		}
//
//		
//		Pass
//		{
//			
//			Name "ScenePickingPass"
//			Tags { "LightMode"="Picking" }
//
//			AlphaToMask Off
//
//			HLSLPROGRAM
//
//			#define _NORMAL_DROPOFF_TS 1
//			#define ASE_FOG 1
//			#define ASE_VERSION 19800
//			#define ASE_SRP_VERSION 170003
//
//
//			#pragma vertex vert
//			#pragma fragment frag
//
//			#if defined(_SPECULAR_SETUP) && defined(_ASE_LIGHTING_SIMPLE)
//				#define _SPECULAR_COLOR 1
//			#endif
//
//		    #define SCENEPICKINGPASS 1
//
//			#define ATTRIBUTES_NEED_NORMAL
//			#define ATTRIBUTES_NEED_TANGENT
//			#define SHADERPASS SHADERPASS_DEPTHONLY
//
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Texture.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Input.hlsl"
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/TextureStack.hlsl"
//            #include_with_pragmas "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRenderingKeywords.hlsl"
//            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRendering.hlsl"
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/DebugMipmapStreamingMacros.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ShaderGraphFunctions.hlsl"
//			#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/ShaderPass.hlsl"
//
//			
//
//			struct Attributes
//			{
//				float4 positionOS : POSITION;
//				float3 normalOS : NORMAL;
//				
//				UNITY_VERTEX_INPUT_INSTANCE_ID
//			};
//
//			struct PackedVaryings
//			{
//				float4 positionCS : SV_POSITION;
//				
//				UNITY_VERTEX_INPUT_INSTANCE_ID
//				UNITY_VERTEX_OUTPUT_STEREO
//			};
//
//			CBUFFER_START(UnityPerMaterial)
//			float4 _Texture2_ST;
//			float4 _COATOFARMSCOLOR;
//			float4 _SKINCOLOR;
//			float4 _HAIRCOLOR;
//			float4 _Texture0_ST;
//			float4 _SCLERACOLOR;
//			float4 _LIPSCOLOR;
//			float4 _Texture1_ST;
//			float4 _SCARSCOLOR;
//			float4 _METAL1COLOR;
//			float4 _METAL2COLOR;
//			float4 _Texture6_ST;
//			float4 _METAL3COLOR;
//			float4 _LEATHER1COLOR;
//			float4 _LEATHER2COLOR;
//			float4 _EYESCOLOR;
//			float4 _LEATHER3COLOR;
//			float4 _Texture3_ST;
//			float4 _GEMS3COLOR;
//			float4 _Texture7_ST;
//			float4 _GEMS1COLOR;
//			float4 _FEATHERS3COLOR;
//			float4 _Texture4_ST;
//			float4 _GEMS2COLOR;
//			float4 _FEATHERS1COLOR;
//			float4 _CLOTH3COLOR;
//			float4 _Texture5_ST;
//			float4 _CLOTH2COLOR;
//			float4 _CLOTH1COLOR;
//			float4 _FEATHERS2COLOR;
//			float _HAIRSMOOTHNESS;
//			float _METAL3SMOOTHNESS;
//			float _EYESSMOOTHNESS;
//			float _SCLERASMOOTHNESS;
//			float _LIPSSMOOTHNESS;
//			float _SCARSSMOOTHNESS;
//			float _METAL1SMOOTHNESS;
//			float _METAL2SMOOTHNESS;
//			float _LEATHER1SMOOTHNESS;
//			float _METAL1METALLIC;
//			float _LEATHER3SMOOTHNESS;
//			float _GEMS1SMOOTHNESS;
//			float _GEMS2SMOOTHNESS;
//			float _GEMS3SMOOTHNESS;
//			float _SmoothnessOn;
//			float _METAL2METALLIC;
//			float _METAL3METALLIC;
//			float _MetalicOn;
//			float _SKINSMOOTHNESS;
//			float _LEATHER2SMOOTHNESS;
//			float _OCCLUSION;
//			#ifdef ASE_TRANSMISSION
//				float _TransmissionShadow;
//			#endif
//			#ifdef ASE_TRANSLUCENCY
//				float _TransStrength;
//				float _TransNormal;
//				float _TransScattering;
//				float _TransDirect;
//				float _TransAmbient;
//				float _TransShadow;
//			#endif
//			#ifdef ASE_TESSELLATION
//				float _TessPhongStrength;
//				float _TessValue;
//				float _TessMin;
//				float _TessMax;
//				float _TessEdgeLength;
//				float _TessMaxDisp;
//			#endif
//			CBUFFER_END
//
//			#ifdef SCENEPICKINGPASS
//				float4 _SelectionID;
//			#endif
//
//			#ifdef SCENESELECTIONPASS
//				int _ObjectId;
//				int _PassValue;
//			#endif
//
//			
//
//			
//			struct SurfaceDescription
//			{
//				float Alpha;
//				float AlphaClipThreshold;
//			};
//
//			PackedVaryings VertexFunction(Attributes input  )
//			{
//				PackedVaryings output;
//				ZERO_INITIALIZE(PackedVaryings, output);
//
//				UNITY_SETUP_INSTANCE_ID(input);
//				UNITY_TRANSFER_INSTANCE_ID(input, output);
//				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
//
//				
//
//				#ifdef ASE_ABSOLUTE_VERTEX_POS
//					float3 defaultVertexValue = input.positionOS.xyz;
//				#else
//					float3 defaultVertexValue = float3(0, 0, 0);
//				#endif
//
//				float3 vertexValue = defaultVertexValue;
//
//				#ifdef ASE_ABSOLUTE_VERTEX_POS
//					input.positionOS.xyz = vertexValue;
//				#else
//					input.positionOS.xyz += vertexValue;
//				#endif
//
//				input.normalOS = input.normalOS;
//
//				float3 positionWS = TransformObjectToWorld( input.positionOS.xyz );
//				output.positionCS = TransformWorldToHClip(positionWS);
//
//				return output;
//			}
//
//			#if defined(ASE_TESSELLATION)
//			struct VertexControl
//			{
//				float4 positionOS : INTERNALTESSPOS;
//				float3 normalOS : NORMAL;
//				
//				UNITY_VERTEX_INPUT_INSTANCE_ID
//			};
//
//			struct TessellationFactors
//			{
//				float edge[3] : SV_TessFactor;
//				float inside : SV_InsideTessFactor;
//			};
//
//			VertexControl vert ( Attributes input )
//			{
//				VertexControl output;
//				UNITY_SETUP_INSTANCE_ID(input);
//				UNITY_TRANSFER_INSTANCE_ID(input, output);
//				output.positionOS = input.positionOS;
//				output.normalOS = input.normalOS;
//				
//				return output;
//			}
//
//			TessellationFactors TessellationFunction (InputPatch<VertexControl,3> input)
//			{
//				TessellationFactors output;
//				float4 tf = 1;
//				float tessValue = _TessValue; float tessMin = _TessMin; float tessMax = _TessMax;
//				float edgeLength = _TessEdgeLength; float tessMaxDisp = _TessMaxDisp;
//				#if defined(ASE_FIXED_TESSELLATION)
//				tf = FixedTess( tessValue );
//				#elif defined(ASE_DISTANCE_TESSELLATION)
//				tf = DistanceBasedTess(input[0].positionOS, input[1].positionOS, input[2].positionOS, tessValue, tessMin, tessMax, GetObjectToWorldMatrix(), _WorldSpaceCameraPos );
//				#elif defined(ASE_LENGTH_TESSELLATION)
//				tf = EdgeLengthBasedTess(input[0].positionOS, input[1].positionOS, input[2].positionOS, edgeLength, GetObjectToWorldMatrix(), _WorldSpaceCameraPos, _ScreenParams );
//				#elif defined(ASE_LENGTH_CULL_TESSELLATION)
//				tf = EdgeLengthBasedTessCull(input[0].positionOS, input[1].positionOS, input[2].positionOS, edgeLength, tessMaxDisp, GetObjectToWorldMatrix(), _WorldSpaceCameraPos, _ScreenParams, unity_CameraWorldClipPlanes );
//				#endif
//				output.edge[0] = tf.x; output.edge[1] = tf.y; output.edge[2] = tf.z; output.inside = tf.w;
//				return output;
//			}
//
//			[domain("tri")]
//			[partitioning("fractional_odd")]
//			[outputtopology("triangle_cw")]
//			[patchconstantfunc("TessellationFunction")]
//			[outputcontrolpoints(3)]
//			VertexControl HullFunction(InputPatch<VertexControl, 3> patch, uint id : SV_OutputControlPointID)
//			{
//				return patch[id];
//			}
//
//			[domain("tri")]
//			PackedVaryings DomainFunction(TessellationFactors factors, OutputPatch<VertexControl, 3> patch, float3 bary : SV_DomainLocation)
//			{
//				Attributes output = (Attributes) 0;
//				output.positionOS = patch[0].positionOS * bary.x + patch[1].positionOS * bary.y + patch[2].positionOS * bary.z;
//				output.normalOS = patch[0].normalOS * bary.x + patch[1].normalOS * bary.y + patch[2].normalOS * bary.z;
//				
//				#if defined(ASE_PHONG_TESSELLATION)
//				float3 pp[3];
//				for (int i = 0; i < 3; ++i)
//					pp[i] = output.positionOS.xyz - patch[i].normalOS * (dot(output.positionOS.xyz, patch[i].normalOS) - dot(patch[i].positionOS.xyz, patch[i].normalOS));
//				float phongStrength = _TessPhongStrength;
//				output.positionOS.xyz = phongStrength * (pp[0]*bary.x + pp[1]*bary.y + pp[2]*bary.z) + (1.0f-phongStrength) * output.positionOS.xyz;
//				#endif
//				UNITY_TRANSFER_INSTANCE_ID(patch[0], output);
//				return VertexFunction(output);
//			}
//			#else
//			PackedVaryings vert ( Attributes input )
//			{
//				return VertexFunction( input );
//			}
//			#endif
//
//			half4 frag(PackedVaryings input ) : SV_Target
//			{
//				SurfaceDescription surfaceDescription = (SurfaceDescription)0;
//
//				
//
//				surfaceDescription.Alpha = 1;
//				surfaceDescription.AlphaClipThreshold = 0.5;
//
//				#if _ALPHATEST_ON
//					float alphaClipThreshold = 0.01f;
//					#if ALPHA_CLIP_THRESHOLD
//						alphaClipThreshold = surfaceDescription.AlphaClipThreshold;
//					#endif
//						clip(surfaceDescription.Alpha - alphaClipThreshold);
//				#endif
//
//				half4 outColor = 0;
//
//				#ifdef SCENESELECTIONPASS
//					outColor = half4(_ObjectId, _PassValue, 1.0, 1.0);
//				#elif defined(SCENEPICKINGPASS)
//					outColor = _SelectionID;
//				#endif
//
//				return outColor;
//			}
//
//			ENDHLSL
//		}
//
//		
//		Pass
//		{
//			
//			Name "MotionVectors"
//			Tags { "LightMode"="MotionVectors" }
//
//			ColorMask RG
//
//			HLSLPROGRAM
//
//			#pragma multi_compile _ALPHATEST_ON
//			#define _NORMAL_DROPOFF_TS 1
//			#pragma multi_compile_instancing
//			#pragma multi_compile _ LOD_FADE_CROSSFADE
//			#define ASE_FOG 1
//			#define ASE_VERSION 19800
//			#define ASE_SRP_VERSION 170003
//
//
//			#pragma vertex vert
//			#pragma fragment frag
//
//			#if defined(_SPECULAR_SETUP) && defined(_ASE_LIGHTING_SIMPLE)
//				#define _SPECULAR_COLOR 1
//			#endif
//	
//            #define SHADERPASS SHADERPASS_MOTION_VECTORS
//
//            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"
//			#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RenderingLayers.hlsl"
//		    #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
//		    #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Texture.hlsl"
//		    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
//		    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
//		    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Input.hlsl"
//		    #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/TextureStack.hlsl"
//            #include_with_pragmas "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRenderingKeywords.hlsl"
//            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRendering.hlsl"
//            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/DebugMipmapStreamingMacros.hlsl"
//		    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ShaderGraphFunctions.hlsl"
//		    #include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/ShaderPass.hlsl"
//
//			#if defined(LOD_FADE_CROSSFADE)
//				#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/LODCrossFade.hlsl"
//			#endif
//
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/MotionVectorsCommon.hlsl"
//
//			
//
//			struct Attributes
//			{
//				float4 positionOS : POSITION;
//				float3 positionOld : TEXCOORD4;
//				#if _ADD_PRECOMPUTED_VELOCITY
//					float3 alembicMotionVector : TEXCOORD5;
//				#endif
//				
//				UNITY_VERTEX_INPUT_INSTANCE_ID
//			};
//
//			struct PackedVaryings
//			{
//				float4 positionCS : SV_POSITION;
//				float4 positionCSNoJitter : TEXCOORD0;
//				float4 previousPositionCSNoJitter : TEXCOORD1;
//				
//				UNITY_VERTEX_INPUT_INSTANCE_ID
//				UNITY_VERTEX_OUTPUT_STEREO
//			};
//
//			CBUFFER_START(UnityPerMaterial)
//			float4 _Texture2_ST;
//			float4 _COATOFARMSCOLOR;
//			float4 _SKINCOLOR;
//			float4 _HAIRCOLOR;
//			float4 _Texture0_ST;
//			float4 _SCLERACOLOR;
//			float4 _LIPSCOLOR;
//			float4 _Texture1_ST;
//			float4 _SCARSCOLOR;
//			float4 _METAL1COLOR;
//			float4 _METAL2COLOR;
//			float4 _Texture6_ST;
//			float4 _METAL3COLOR;
//			float4 _LEATHER1COLOR;
//			float4 _LEATHER2COLOR;
//			float4 _EYESCOLOR;
//			float4 _LEATHER3COLOR;
//			float4 _Texture3_ST;
//			float4 _GEMS3COLOR;
//			float4 _Texture7_ST;
//			float4 _GEMS1COLOR;
//			float4 _FEATHERS3COLOR;
//			float4 _Texture4_ST;
//			float4 _GEMS2COLOR;
//			float4 _FEATHERS1COLOR;
//			float4 _CLOTH3COLOR;
//			float4 _Texture5_ST;
//			float4 _CLOTH2COLOR;
//			float4 _CLOTH1COLOR;
//			float4 _FEATHERS2COLOR;
//			float _HAIRSMOOTHNESS;
//			float _METAL3SMOOTHNESS;
//			float _EYESSMOOTHNESS;
//			float _SCLERASMOOTHNESS;
//			float _LIPSSMOOTHNESS;
//			float _SCARSSMOOTHNESS;
//			float _METAL1SMOOTHNESS;
//			float _METAL2SMOOTHNESS;
//			float _LEATHER1SMOOTHNESS;
//			float _METAL1METALLIC;
//			float _LEATHER3SMOOTHNESS;
//			float _GEMS1SMOOTHNESS;
//			float _GEMS2SMOOTHNESS;
//			float _GEMS3SMOOTHNESS;
//			float _SmoothnessOn;
//			float _METAL2METALLIC;
//			float _METAL3METALLIC;
//			float _MetalicOn;
//			float _SKINSMOOTHNESS;
//			float _LEATHER2SMOOTHNESS;
//			float _OCCLUSION;
//			#ifdef ASE_TRANSMISSION
//				float _TransmissionShadow;
//			#endif
//			#ifdef ASE_TRANSLUCENCY
//				float _TransStrength;
//				float _TransNormal;
//				float _TransScattering;
//				float _TransDirect;
//				float _TransAmbient;
//				float _TransShadow;
//			#endif
//			#ifdef ASE_TESSELLATION
//				float _TessPhongStrength;
//				float _TessValue;
//				float _TessMin;
//				float _TessMax;
//				float _TessEdgeLength;
//				float _TessMaxDisp;
//			#endif
//			CBUFFER_END
//
//			#ifdef SCENEPICKINGPASS
//				float4 _SelectionID;
//			#endif
//
//			#ifdef SCENESELECTIONPASS
//				int _ObjectId;
//				int _PassValue;
//			#endif
//
//			
//
//			
//			PackedVaryings VertexFunction( Attributes input  )
//			{
//				PackedVaryings output = (PackedVaryings)0;
//				UNITY_SETUP_INSTANCE_ID(input);
//				UNITY_TRANSFER_INSTANCE_ID(input, output);
//				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
//
//				
//
//				#ifdef ASE_ABSOLUTE_VERTEX_POS
//					float3 defaultVertexValue = input.positionOS.xyz;
//				#else
//					float3 defaultVertexValue = float3(0, 0, 0);
//				#endif
//
//				float3 vertexValue = defaultVertexValue;
//
//				#ifdef ASE_ABSOLUTE_VERTEX_POS
//					input.positionOS.xyz = vertexValue;
//				#else
//					input.positionOS.xyz += vertexValue;
//				#endif
//
//				VertexPositionInputs vertexInput = GetVertexPositionInputs( input.positionOS.xyz );
//
//				#if defined(APLICATION_SPACE_WARP_MOTION)
//					// We do not need jittered position in ASW
//					output.positionCSNoJitter = mul(_NonJitteredViewProjMatrix, mul(UNITY_MATRIX_M, input.positionOS));;
//					output.positionCS = output.positionCSNoJitter;
//				#else
//					// Jittered. Match the frame.
//					output.positionCS = vertexInput.positionCS;
//					output.positionCSNoJitter = mul( _NonJitteredViewProjMatrix, mul( UNITY_MATRIX_M, input.positionOS));
//				#endif
//
//				float4 prevPos = ( unity_MotionVectorsParams.x == 1 ) ? float4( input.positionOld, 1 ) : input.positionOS;
//
//				#if _ADD_PRECOMPUTED_VELOCITY
//					prevPos = prevPos - float4(input.alembicMotionVector, 0);
//				#endif
//
//				output.previousPositionCSNoJitter = mul( _PrevViewProjMatrix, mul( UNITY_PREV_MATRIX_M, prevPos ) );
//				// removed in ObjectMotionVectors.hlsl found in unity 6000.0.23 and higher
//				//ApplyMotionVectorZBias( output.positionCS );
//				return output;
//			}
//
//			PackedVaryings vert ( Attributes input )
//			{
//				return VertexFunction( input );
//			}
//
//			half4 frag(	PackedVaryings input  ) : SV_Target
//			{
//				UNITY_SETUP_INSTANCE_ID(input);
//				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX( input );
//
//				
//
//				float Alpha = 1;
//				float AlphaClipThreshold = 0.5;
//
//				#ifdef _ALPHATEST_ON
//					clip(Alpha - AlphaClipThreshold);
//				#endif
//
//				#if defined(LOD_FADE_CROSSFADE)
//					LODFadeCrossFade( input.positionCS );
//				#endif
//
//				#if defined(APLICATION_SPACE_WARP_MOTION)
//					return float4( CalcAswNdcMotionVectorFromCsPositions( input.positionCSNoJitter, input.previousPositionCSNoJitter ), 1 );
//				#else
//					return float4( CalcNdcMotionVectorFromCsPositions( input.positionCSNoJitter, input.previousPositionCSNoJitter ), 0, 0 );
//				#endif
//			}		
//			ENDHLSL
//		}
		
	}
	
	CustomEditor "UnityEditor.ShaderGraphLitGUI"
//	FallBack "Hidden/Shader Graph/FallbackError"
//	
//	Fallback "Hidden/InternalErrorShader"
}
