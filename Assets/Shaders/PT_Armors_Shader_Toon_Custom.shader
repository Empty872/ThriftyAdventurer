// Made with Amplify Shader Editor v1.9.8
// Available at the Unity Asset Store - http://u3d.as/y3X 
Shader "PT_Medieval Armors Shader Toon Custom"
{
	Properties
	{
//		[HideInInspector] _EmissionColor("Emission Color", Color) = (1,1,1,1)
//		[HideInInspector] _AlphaCutoff("Alpha Cutoff ", Range(0, 1)) = 0.5
		[HDR]_SKINCOLOR("SKIN COLOR", Color) = (0.6792453,0.4017712,0.3300107,1)
		[HDR]_EYESCOLOR("EYES COLOR", Color) = (0.02723388,0.1132075,0.02941043,0)
		[HDR]_HAIRCOLOR("HAIR COLOR", Color) = (0.2924528,0.152883,0.03448736,0)
		[HDR]_SCLERACOLOR("SCLERA COLOR", Color) = (0.9056604,0.8159487,0.8159487,0)
		[HDR]_LIPSCOLOR("LIPS COLOR", Color) = (0.8301887,0.3185886,0.2780349,0)
		[HDR]_SCARSCOLOR("SCARS COLOR", Color) = (0.8490566,0.5037117,0.3884835,0)
		[HDR]_METAL1COLOR("METAL 1 COLOR", Color) = (0.8117647,0.3651657,0,0)
		[HDR]_METAL2COLOR("METAL 2 COLOR", Color) = (0.2768779,0.3082185,0.3207547,0)
		[HDR]_METAL3COLOR("METAL 3 COLOR", Color) = (0.04565683,0.04565683,0.05660379,0)
		[HDR]_LEATHER1COLOR("LEATHER 1 COLOR", Color) = (0.5,0.3367247,0.1438679,0)
		[HDR]_LEATHER2COLOR("LEATHER 2 COLOR", Color) = (0.2264151,0.1746179,0.1591314,0)
		[HDR]_LEATHER3COLOR("LEATHER 3 COLOR", Color) = (0.3207547,0.196269,0.1376825,0)
		[HDR]_CLOTH1COLOR("CLOTH 1 COLOR", Color) = (0.1465379,0.282117,0.3490566,0)
		[HDR]_CLOTH2COLOR("CLOTH 2 COLOR", Color) = (0.6226415,0,0,0)
		[HDR]_CLOTH3COLOR("CLOTH 3 COLOR", Color) = (0.4339623,0.3827875,0.3827875,0)
		[HDR]_GEMS1COLOR("GEMS 1 COLOR", Color) = (0.3773585,0,0.06650025,0)
		[HDR]_GEMS2COLOR("GEMS 2 COLOR", Color) = (0.2023368,0,0.4339623,0)
		[HDR]_GEMS3COLOR("GEMS 3 COLOR", Color) = (0,0.1132075,0.01206957,0)
		[HDR]_FEATHERS1COLOR("FEATHERS 1 COLOR", Color) = (0.7735849,0.492613,0.492613,0)
		[HDR]_FEATHERS2COLOR("FEATHERS 2 COLOR", Color) = (0.6792453,0,0,0)
		[HDR]_FEATHERS3COLOR("FEATHERS 3 COLOR", Color) = (0,0.1793142,0.7264151,0)
		[HideInInspector]_Texture0("Texture 0", 2D) = "white" {}
		[HideInInspector]_Texture1("Texture 1", 2D) = "white" {}
		[HideInInspector]_Texture6("Texture 6", 2D) = "white" {}
		[HideInInspector]_Texture3("Texture 3", 2D) = "white" {}
		[HideInInspector]_Texture5("Texture 5", 2D) = "white" {}
		[HideInInspector]_Texture2("Texture 2", 2D) = "white" {}
		[HideInInspector]_Texture4("Texture 4", 2D) = "white" {}
		[HideInInspector]_Texture7("Texture 7", 2D) = "white" {}
		[HDR]_COATOFARMSCOLOR("COAT OF ARMS COLOR", Color) = (1,0,0,0)
		[NoScaleOffset]_COATOFARMSMASK("COAT OF ARMS MASK", 2D) = "black" {}
		_LIGHT1SIZE("LIGHT 1 SIZE", Range( 0 , 1)) = 0.1
		_LIGHT2SIZE("LIGHT 2 SIZE", Range( 0 , 1)) = 0.4
		_LIGHT3SIZE("LIGHT 3 SIZE", Range( 0 , 1)) = 0.8
		_LIGHT1POWER("LIGHT 1 POWER", Range( 0 , 1)) = 0.15
		_LIGHT2POWER("LIGHT 2 POWER", Range( 0 , 1)) = 0.15
		_LIGHT3POWER("LIGHT 3 POWER", Range( 0 , 1)) = 0.15
		[HDR]_LIGHT1COLOR("LIGHT 1 COLOR", Color) = (1,1,1,0)
		[HDR]_LIGHT2COLOR("LIGHT 2 COLOR", Color) = (1,1,1,0)
		[HDR]_LIGHT3COLOR("LIGHT 3 COLOR", Color) = (1,1,1,0)
		[HideInInspector] _texcoord( "", 2D ) = "white" {}
		[HideInInspector] _texcoord2( "", 2D ) = "white" {}


		//_TessPhongStrength( "Tess Phong Strength", Range( 0, 1 ) ) = 0.5
		//_TessValue( "Tess Max Tessellation", Range( 1, 32 ) ) = 16
		//_TessMin( "Tess Min Distance", Float ) = 10
		//_TessMax( "Tess Max Distance", Float ) = 25
		//_TessEdgeLength ( "Tess Edge length", Range( 2, 50 ) ) = 16
		//_TessMaxDisp( "Tess Max Displacement", Float ) = 25

		[HideInInspector] _QueueOffset("_QueueOffset", Float) = 0
        [HideInInspector] _QueueControl("_QueueControl", Float) = -1

        [HideInInspector][NoScaleOffset] unity_Lightmaps("unity_Lightmaps", 2DArray) = "" {}
        [HideInInspector][NoScaleOffset] unity_LightmapsInd("unity_LightmapsInd", 2DArray) = "" {}
        [HideInInspector][NoScaleOffset] unity_ShadowMasks("unity_ShadowMasks", 2DArray) = "" {}

//		[HideInInspector][ToggleUI] _AddPrecomputedVelocity("Add Precomputed Velocity", Float) = 1
		[HideInInspector][ToggleOff] _ReceiveShadows("Receive Shadows", Float) = 1.0
	}

	SubShader
	{
		LOD 0

		

		Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" "UniversalMaterialType"="Unlit" }

		Cull Back
		AlphaToMask Off

		

		HLSLINCLUDE
		// #pragma target 4.5
		#pragma prefer_hlslcc gles
		// ensure rendering platforms toggle list is visible

		#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
		#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Filtering.hlsl"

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
			
//			Name "Forward"
//			Tags { "LightMode"="UniversalForwardOnly" }
//
//			Blend One Zero, One Zero
//			ZWrite On
//			ZTest LEqual
//			Offset 0 , 0
//			ColorMask RGBA
////
//			
//
			HLSLPROGRAM
//
//			#pragma multi_compile_fragment _ALPHATEST_ON
//			#pragma shader_feature_local _RECEIVE_SHADOWS_OFF
//			#pragma multi_compile_instancing
//			#pragma instancing_options renderinglayer
//			#define ASE_VERSION 19800
//			#define ASE_SRP_VERSION 170003
//
//
//			#pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
//			#pragma multi_compile_fragment _ _DBUFFER_MRT1 _DBUFFER_MRT2 _DBUFFER_MRT3
//			#pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT
//
//			#pragma multi_compile _ DIRLIGHTMAP_COMBINED
//            #pragma multi_compile _ LIGHTMAP_ON
//            #pragma multi_compile _ DYNAMICLIGHTMAP_ON
//			#pragma multi_compile_fragment _ DEBUG_DISPLAY
//
			#pragma vertex vert
			#pragma fragment frag
			
			// #define SHADERPASS SHADERPASS_UNLIT

			#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"
			#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RenderingLayers.hlsl"
			// #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Texture.hlsl"
			// #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
			// #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Input.hlsl"
			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/TextureStack.hlsl"
			#include_with_pragmas "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRenderingKeywords.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRendering.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ShaderGraphFunctions.hlsl"
			// #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DBuffer.hlsl"
			// #include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/ShaderPass.hlsl"

			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Debug/Debugging3D.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/SurfaceData.hlsl"

			#if defined(LOD_FADE_CROSSFADE)
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/LODCrossFade.hlsl"
            #endif

			#define ASE_NEEDS_FRAG_WORLD_VIEW_DIR
			#define ASE_NEEDS_VERT_NORMAL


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
				float4 ase_texcoord : TEXCOORD0;
				float4 ase_texcoord1 : TEXCOORD1;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct PackedVaryings
			{
				ASE_SV_POSITION_QUALIFIERS float4 positionCS : SV_POSITION;
				float4 clipPosV : TEXCOORD0;
				float3 positionWS : TEXCOORD1;
				#if defined(ASE_FOG) || defined(_ADDITIONAL_LIGHTS_VERTEX)
					half4 fogFactorAndVertexLight : TEXCOORD2;
				#endif
				#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR) && defined(ASE_NEEDS_FRAG_SHADOWCOORDS)
					float4 shadowCoord : TEXCOORD3;
				#endif
				float4 ase_texcoord4 : TEXCOORD4;
				float4 ase_texcoord5 : TEXCOORD5;
				UNITY_VERTEX_INPUT_INSTANCE_ID
				UNITY_VERTEX_OUTPUT_STEREO
			};

			CBUFFER_START(UnityPerMaterial)
			float4 _Texture2_ST;
			float4 _LIGHT2COLOR;
			float4 _LIGHT1COLOR;
			float4 _COATOFARMSCOLOR;
			float4 _SKINCOLOR;
			float4 _HAIRCOLOR;
			float4 _Texture0_ST;
			float4 _EYESCOLOR;
			float4 _SCLERACOLOR;
			float4 _LIPSCOLOR;
			float4 _Texture1_ST;
			float4 _SCARSCOLOR;
			float4 _METAL1COLOR;
			float4 _LIGHT3COLOR;
			float4 _Texture6_ST;
			float4 _METAL3COLOR;
			float4 _METAL2COLOR;
			float4 _LEATHER2COLOR;
			float4 _GEMS3COLOR;
			float4 _Texture7_ST;
			float4 _GEMS2COLOR;
			float4 _GEMS1COLOR;
			float4 _LEATHER1COLOR;
			float4 _Texture4_ST;
			float4 _FEATHERS2COLOR;
			float4 _FEATHERS3COLOR;
			float4 _CLOTH3COLOR;
			float4 _Texture5_ST;
			float4 _CLOTH2COLOR;
			float4 _CLOTH1COLOR;
			float4 _LEATHER3COLOR;
			float4 _Texture3_ST;
			float4 _FEATHERS1COLOR;
			float _LIGHT1SIZE;
			float _LIGHT1POWER;
			float _LIGHT2SIZE;
			float _LIGHT2POWER;
			float _LIGHT3SIZE;
			float _LIGHT3POWER;
			#ifdef ASE_TESSELLATION
				float _TessPhongStrength;
				float _TessValue;
				float _TessMin;
				float _TessMax;
				float _TessEdgeLength;
				float _TessMaxDisp;
			#endif
			CBUFFER_END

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

				float3 ase_normalWS = TransformObjectToWorldNormal(input.normalOS);
				output.ase_texcoord5.xyz = ase_normalWS;
				
				output.ase_texcoord4.xy = input.ase_texcoord.xy;
				output.ase_texcoord4.zw = input.ase_texcoord1.xy;
				
				//setting value to unused interpolator channels and avoid initialization warnings
				output.ase_texcoord5.w = 0;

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

				VertexPositionInputs vertexInput = GetVertexPositionInputs( input.positionOS.xyz );
				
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

				#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR) && defined(ASE_NEEDS_FRAG_SHADOWCOORDS)
					output.shadowCoord = GetShadowCoord( vertexInput );
				#endif

				output.positionCS = vertexInput.positionCS;
				output.clipPosV = vertexInput.positionCS;
				output.positionWS = vertexInput.positionWS;
				return output;
			}

			#if defined(ASE_TESSELLATION)
			struct VertexControl
			{
				float4 positionOS : INTERNALTESSPOS;
				float3 normalOS : NORMAL;
				float4 ase_texcoord : TEXCOORD0;
				float4 ase_texcoord1 : TEXCOORD1;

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
				output.ase_texcoord = input.ase_texcoord;
				output.ase_texcoord1 = input.ase_texcoord1;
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
				output.ase_texcoord = patch[0].ase_texcoord * bary.x + patch[1].ase_texcoord * bary.y + patch[2].ase_texcoord * bary.z;
				output.ase_texcoord1 = patch[0].ase_texcoord1 * bary.x + patch[1].ase_texcoord1 * bary.y + patch[2].ase_texcoord1 * bary.z;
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

				float3 WorldPosition = input.positionWS;
				float3 WorldViewDirection = _WorldSpaceCameraPos.xyz  - WorldPosition;
				float4 ShadowCoords = float4( 0, 0, 0, 0 );
				float4 ClipPos = input.clipPosV;
				float4 ScreenPos = ComputeScreenPos( input.clipPosV );

				float2 NormalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);

				#if defined(ASE_NEEDS_FRAG_SHADOWCOORDS)
					#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
						ShadowCoords = input.shadowCoord;
					#elif defined(MAIN_LIGHT_CALCULATE_SHADOWS)
						ShadowCoords = TransformWorldToShadowCoord( WorldPosition );
					#endif
				#endif

				WorldViewDirection = SafeNormalize( WorldViewDirection );

				float2 uv_Texture2 = input.ase_texcoord4.xy * _Texture2_ST.xy + _Texture2_ST.zw;
				float4 tex2DNode199 = tex2D( _Texture2, uv_Texture2 );
				float2 uv_Texture7 = input.ase_texcoord4.xy * _Texture7_ST.xy + _Texture7_ST.zw;
				float4 tex2DNode222 = tex2D( _Texture7, uv_Texture7 );
				float3 temp_cast_0 = (tex2DNode222.b).xxx;
				float4 lerpResult219 = lerp( float4( 0,0,0,0 ) , ( tex2DNode199 * _GEMS3COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_0 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
				float3 temp_cast_1 = (tex2DNode222.g).xxx;
				float4 lerpResult214 = lerp( lerpResult219 , ( tex2DNode199 * _GEMS2COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_1 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
				float3 temp_cast_2 = (tex2DNode222.r).xxx;
				float4 lerpResult217 = lerp( lerpResult214 , ( tex2DNode199 * _GEMS1COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_2 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
				float2 uv_Texture4 = input.ase_texcoord4.xy * _Texture4_ST.xy + _Texture4_ST.zw;
				float4 tex2DNode181 = tex2D( _Texture4, uv_Texture4 );
				float3 temp_cast_3 = (tex2DNode181.b).xxx;
				float4 lerpResult182 = lerp( lerpResult217 , ( tex2DNode199 * _FEATHERS3COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_3 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
				float3 temp_cast_4 = (tex2DNode181.g).xxx;
				float4 lerpResult189 = lerp( lerpResult182 , ( tex2DNode199 * _FEATHERS2COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_4 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
				float3 temp_cast_5 = (tex2DNode181.r).xxx;
				float4 lerpResult184 = lerp( lerpResult189 , ( tex2DNode199 * _FEATHERS1COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_5 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
				float2 uv_Texture5 = input.ase_texcoord4.xy * _Texture5_ST.xy + _Texture5_ST.zw;
				float4 tex2DNode170 = tex2D( _Texture5, uv_Texture5 );
				float3 temp_cast_6 = (tex2DNode170.b).xxx;
				float4 lerpResult171 = lerp( lerpResult184 , ( tex2DNode199 * _CLOTH3COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_6 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
				float3 temp_cast_7 = (tex2DNode170.g).xxx;
				float4 lerpResult178 = lerp( lerpResult171 , ( tex2DNode199 * _CLOTH2COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_7 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
				float3 temp_cast_8 = (tex2DNode170.r).xxx;
				float4 lerpResult173 = lerp( lerpResult178 , ( tex2DNode199 * _CLOTH1COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_8 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
				float2 uv_Texture3 = input.ase_texcoord4.xy * _Texture3_ST.xy + _Texture3_ST.zw;
				float4 tex2DNode159 = tex2D( _Texture3, uv_Texture3 );
				float3 temp_cast_9 = (tex2DNode159.b).xxx;
				float4 lerpResult160 = lerp( lerpResult173 , ( tex2DNode199 * _LEATHER3COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_9 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
				float3 temp_cast_10 = (tex2DNode159.g).xxx;
				float4 lerpResult167 = lerp( lerpResult160 , ( tex2DNode199 * _LEATHER2COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_10 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
				float3 temp_cast_11 = (tex2DNode159.r).xxx;
				float4 lerpResult162 = lerp( lerpResult167 , ( tex2DNode199 * _LEATHER1COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_11 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
				float2 uv_Texture6 = input.ase_texcoord4.xy * _Texture6_ST.xy + _Texture6_ST.zw;
				float4 tex2DNode121 = tex2D( _Texture6, uv_Texture6 );
				float3 temp_cast_12 = (tex2DNode121.b).xxx;
				float4 lerpResult118 = lerp( lerpResult162 , ( tex2DNode199 * _METAL3COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_12 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
				float3 temp_cast_13 = (tex2DNode121.g).xxx;
				float4 lerpResult128 = lerp( lerpResult118 , ( tex2DNode199 * _METAL2COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_13 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
				float3 temp_cast_14 = (tex2DNode121.r).xxx;
				float4 lerpResult122 = lerp( lerpResult128 , ( tex2DNode199 * _METAL1COLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_14 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
				float2 uv_Texture1 = input.ase_texcoord4.xy * _Texture1_ST.xy + _Texture1_ST.zw;
				float4 tex2DNode144 = tex2D( _Texture1, uv_Texture1 );
				float3 temp_cast_15 = (tex2DNode144.b).xxx;
				float4 lerpResult148 = lerp( lerpResult122 , ( tex2DNode199 * _SCARSCOLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_15 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
				float3 temp_cast_16 = (tex2DNode144.g).xxx;
				float4 lerpResult151 = lerp( lerpResult148 , ( tex2DNode199 * _LIPSCOLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_16 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
				float3 temp_cast_17 = (tex2DNode144.r).xxx;
				float4 lerpResult153 = lerp( lerpResult151 , ( tex2DNode199 * _SCLERACOLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_17 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
				float2 uv_Texture0 = input.ase_texcoord4.xy * _Texture0_ST.xy + _Texture0_ST.zw;
				float4 tex2DNode37 = tex2D( _Texture0, uv_Texture0 );
				float3 temp_cast_18 = (tex2DNode37.b).xxx;
				float4 lerpResult73 = lerp( lerpResult153 , ( tex2DNode199 * _EYESCOLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_18 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
				float3 temp_cast_19 = (tex2DNode37.g).xxx;
				float4 lerpResult69 = lerp( lerpResult73 , ( tex2DNode199 * _HAIRCOLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_19 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
				float3 temp_cast_20 = (tex2DNode37.r).xxx;
				float4 lerpResult62 = lerp( lerpResult69 , ( tex2DNode199 * _SKINCOLOR ) , saturate( ( 1.0 - ( ( distance( temp_cast_20 , float3( 0,0,0 ) ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
				float2 uv1_COATOFARMSMASK10 = input.ase_texcoord4.zw;
				float temp_output_9_0 = ( 1.0 - tex2D( _COATOFARMSMASK, uv1_COATOFARMSMASK10 ).a );
				float4 temp_cast_21 = (temp_output_9_0).xxxx;
				float4 temp_output_1_0_g168 = temp_cast_21;
				float4 color25 = IsGammaSpace() ? float4(0,0,0,0) : float4(0,0,0,0);
				float4 temp_output_2_0_g168 = color25;
				float temp_output_11_0_g168 = distance( temp_output_1_0_g168 , temp_output_2_0_g168 );
				float2 _Vector0 = float2(1.6,1);
				float4 lerpResult21_g168 = lerp( _COATOFARMSCOLOR , temp_output_1_0_g168 , saturate( ( ( temp_output_11_0_g168 - _Vector0.x ) / max( _Vector0.y , 1E-05 ) ) ));
				float4 lerpResult64 = lerp( lerpResult62 , lerpResult21_g168 , ( 1.0 - temp_output_9_0 ));
				float3 ase_viewDirWS = normalize( WorldViewDirection );
				float3 ase_normalWS = input.ase_texcoord5.xyz;
				float fresnelNdotV369 = dot( ase_normalWS, ase_viewDirWS );
				float fresnelNode369 = ( 0.0 + 1.0 * pow( max( 1.0 - fresnelNdotV369 , 0.0001 ), 1.0 ) );
				float4 temp_cast_22 = (step( fresnelNode369 , _LIGHT1SIZE )).xxxx;
				float4 blendOpSrc689 = temp_cast_22;
				float4 blendOpDest689 = _LIGHT1COLOR;
				float4 temp_cast_23 = ((0.0 + (_LIGHT1POWER - 0.0) * (3.0 - 0.0) / (1.0 - 0.0))).xxxx;
				float4 blendOpSrc683 = ( saturate( ( blendOpSrc689 * blendOpDest689 ) ));
				float4 blendOpDest683 = temp_cast_23;
				float4 blendOpSrc661 = ( blendOpSrc683 * blendOpDest683 );
				float4 blendOpDest661 = lerpResult64;
				float fresnelNdotV365 = dot( ase_normalWS, ase_viewDirWS );
				float fresnelNode365 = ( 0.0 + 1.0 * pow( 1.0 - fresnelNdotV365, 1.0 ) );
				float4 temp_cast_24 = (step( fresnelNode365 , _LIGHT2SIZE )).xxxx;
				float4 blendOpSrc696 = temp_cast_24;
				float4 blendOpDest696 = _LIGHT2COLOR;
				float4 temp_cast_25 = ((0.0 + (_LIGHT2POWER - 0.0) * (3.0 - 0.0) / (1.0 - 0.0))).xxxx;
				float4 blendOpSrc686 = ( saturate( ( blendOpSrc696 * blendOpDest696 ) ));
				float4 blendOpDest686 = temp_cast_25;
				float4 blendOpSrc662 = ( blendOpSrc686 * blendOpDest686 );
				float4 blendOpDest662 = lerpResult64;
				float fresnelNdotV368 = dot( ase_normalWS, ase_viewDirWS );
				float fresnelNode368 = ( 0.0 + 1.0 * pow( 1.0 - fresnelNdotV368, 1.0 ) );
				float4 temp_cast_26 = (step( fresnelNode368 , _LIGHT3SIZE )).xxxx;
				float4 blendOpSrc698 = temp_cast_26;
				float4 blendOpDest698 = _LIGHT3COLOR;
				float4 temp_cast_27 = ((0.0 + (_LIGHT3POWER - 0.0) * (3.0 - 0.0) / (1.0 - 0.0))).xxxx;
				float4 blendOpSrc687 = ( saturate( ( blendOpSrc698 * blendOpDest698 ) ));
				float4 blendOpDest687 = temp_cast_27;
				float4 blendOpSrc663 = ( blendOpSrc687 * blendOpDest687 );
				float4 blendOpDest663 = lerpResult64;
				
				float3 BakedAlbedo = 0;
				float3 BakedEmission = 0;
				float3 Color = ( lerpResult64 + ( ( blendOpSrc661 * blendOpDest661 ) + ( saturate( ( blendOpSrc662 * blendOpDest662 ) )) + ( saturate( ( blendOpSrc663 * blendOpDest663 ) )) ) ).rgb;
				float Alpha = 1;
				float AlphaClipThreshold = 0.5;
				float AlphaClipThresholdShadow = 0.5;

				#ifdef ASE_DEPTH_WRITE_ON
					float DepthValue = input.positionCS.z;
				#endif

				#ifdef _ALPHATEST_ON
					clip(Alpha - AlphaClipThreshold);
				#endif

				InputData inputData = (InputData)0;
				inputData.positionWS = WorldPosition;
				inputData.viewDirectionWS = WorldViewDirection;

				#ifdef ASE_FOG
					inputData.fogCoord = InitializeInputDataFog(float4(inputData.positionWS, 1.0), input.fogFactorAndVertexLight.x);
				#endif
				#ifdef _ADDITIONAL_LIGHTS_VERTEX
					inputData.vertexLighting = input.fogFactorAndVertexLight.yzw;
				#endif

				inputData.normalizedScreenSpaceUV = NormalizedScreenSpaceUV;

				#if defined(_DBUFFER)
					ApplyDecalToBaseColor(input.positionCS, Color);
				#endif

				#ifdef ASE_FOG
					#ifdef TERRAIN_SPLAT_ADDPASS
						Color.rgb = MixFogColor(Color.rgb, half3(0,0,0), inputData.fogCoord);
					#else
						Color.rgb = MixFog(Color.rgb, inputData.fogCoord);
					#endif
				#endif

				#ifdef ASE_DEPTH_WRITE_ON
					outputDepth = DepthValue;
				#endif

				#ifdef _WRITE_RENDERING_LAYERS
					uint renderingLayers = GetMeshRenderingLayer();
					outRenderingLayers = float4( EncodeMeshRenderingLayer( renderingLayers ), 0, 0, 0 );
				#endif

				return half4( Color, Alpha );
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
//			#pragma multi_compile_instancing
//			#define ASE_VERSION 19800
//			#define ASE_SRP_VERSION 170003
//
//
//			#pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
//
//			#pragma vertex vert
//			#pragma fragment frag
//
//			#define SHADERPASS SHADERPASS_SHADOWCASTER
//
//			#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ShaderGraphFunctions.hlsl"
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
//				#if defined(ASE_NEEDS_FRAG_WORLD_POSITION)
//					float3 positionWS : TEXCOORD1;
//				#endif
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
//			float4 _LIGHT2COLOR;
//			float4 _LIGHT1COLOR;
//			float4 _COATOFARMSCOLOR;
//			float4 _SKINCOLOR;
//			float4 _HAIRCOLOR;
//			float4 _Texture0_ST;
//			float4 _EYESCOLOR;
//			float4 _SCLERACOLOR;
//			float4 _LIPSCOLOR;
//			float4 _Texture1_ST;
//			float4 _SCARSCOLOR;
//			float4 _METAL1COLOR;
//			float4 _LIGHT3COLOR;
//			float4 _Texture6_ST;
//			float4 _METAL3COLOR;
//			float4 _METAL2COLOR;
//			float4 _LEATHER2COLOR;
//			float4 _GEMS3COLOR;
//			float4 _Texture7_ST;
//			float4 _GEMS2COLOR;
//			float4 _GEMS1COLOR;
//			float4 _LEATHER1COLOR;
//			float4 _Texture4_ST;
//			float4 _FEATHERS2COLOR;
//			float4 _FEATHERS3COLOR;
//			float4 _CLOTH3COLOR;
//			float4 _Texture5_ST;
//			float4 _CLOTH2COLOR;
//			float4 _CLOTH1COLOR;
//			float4 _LEATHER3COLOR;
//			float4 _Texture3_ST;
//			float4 _FEATHERS1COLOR;
//			float _LIGHT1SIZE;
//			float _LIGHT1POWER;
//			float _LIGHT2SIZE;
//			float _LIGHT2POWER;
//			float _LIGHT3SIZE;
//			float _LIGHT3POWER;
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
//
//				#if defined(ASE_NEEDS_FRAG_WORLD_POSITION)
//					output.positionWS = positionWS;
//				#endif
//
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
//			half4 frag(PackedVaryings input
//						#ifdef ASE_DEPTH_WRITE_ON
//						,out float outputDepth : ASE_SV_DEPTH
//						#endif
//						 ) : SV_Target
//			{
//				UNITY_SETUP_INSTANCE_ID( input );
//				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX( input );
//
//				#if defined(ASE_NEEDS_FRAG_WORLD_POSITION)
//					float3 WorldPosition = input.positionWS;
//				#endif
//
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
//			#pragma multi_compile_instancing
//			#define ASE_VERSION 19800
//			#define ASE_SRP_VERSION 170003
//
//
//			#pragma vertex vert
//			#pragma fragment frag
//
//			#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ShaderGraphFunctions.hlsl"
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
//				#if defined(ASE_NEEDS_FRAG_WORLD_POSITION)
//					float3 positionWS : TEXCOORD1;
//				#endif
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
//			float4 _LIGHT2COLOR;
//			float4 _LIGHT1COLOR;
//			float4 _COATOFARMSCOLOR;
//			float4 _SKINCOLOR;
//			float4 _HAIRCOLOR;
//			float4 _Texture0_ST;
//			float4 _EYESCOLOR;
//			float4 _SCLERACOLOR;
//			float4 _LIPSCOLOR;
//			float4 _Texture1_ST;
//			float4 _SCARSCOLOR;
//			float4 _METAL1COLOR;
//			float4 _LIGHT3COLOR;
//			float4 _Texture6_ST;
//			float4 _METAL3COLOR;
//			float4 _METAL2COLOR;
//			float4 _LEATHER2COLOR;
//			float4 _GEMS3COLOR;
//			float4 _Texture7_ST;
//			float4 _GEMS2COLOR;
//			float4 _GEMS1COLOR;
//			float4 _LEATHER1COLOR;
//			float4 _Texture4_ST;
//			float4 _FEATHERS2COLOR;
//			float4 _FEATHERS3COLOR;
//			float4 _CLOTH3COLOR;
//			float4 _Texture5_ST;
//			float4 _CLOTH2COLOR;
//			float4 _CLOTH1COLOR;
//			float4 _LEATHER3COLOR;
//			float4 _Texture3_ST;
//			float4 _FEATHERS1COLOR;
//			float _LIGHT1SIZE;
//			float _LIGHT1POWER;
//			float _LIGHT2SIZE;
//			float _LIGHT2POWER;
//			float _LIGHT3SIZE;
//			float _LIGHT3POWER;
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
//				#if defined(ASE_NEEDS_FRAG_WORLD_POSITION)
//					output.positionWS = vertexInput.positionWS;
//				#endif
//
//				#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR) && defined(ASE_NEEDS_FRAG_SHADOWCOORDS)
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
//			half4 frag(PackedVaryings input
//						#ifdef ASE_DEPTH_WRITE_ON
//						,out float outputDepth : ASE_SV_DEPTH
//						#endif
//						 ) : SV_Target
//			{
//				UNITY_SETUP_INSTANCE_ID(input);
//				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX( input );
//
//				#if defined(ASE_NEEDS_FRAG_WORLD_POSITION)
//				float3 WorldPosition = input.positionWS;
//				#endif
//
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
//			#define ASE_VERSION 19800
//			#define ASE_SRP_VERSION 170003
//
//
//			#pragma vertex vert
//			#pragma fragment frag
//
//			#define ATTRIBUTES_NEED_NORMAL
//			#define ATTRIBUTES_NEED_TANGENT
//			#define SHADERPASS SHADERPASS_DEPTHONLY
//
//			#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"
//			#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RenderingLayers.hlsl"
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Texture.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/TextureStack.hlsl"
//			#include_with_pragmas "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRenderingKeywords.hlsl"
//            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRendering.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ShaderGraphFunctions.hlsl"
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
//			float4 _LIGHT2COLOR;
//			float4 _LIGHT1COLOR;
//			float4 _COATOFARMSCOLOR;
//			float4 _SKINCOLOR;
//			float4 _HAIRCOLOR;
//			float4 _Texture0_ST;
//			float4 _EYESCOLOR;
//			float4 _SCLERACOLOR;
//			float4 _LIPSCOLOR;
//			float4 _Texture1_ST;
//			float4 _SCARSCOLOR;
//			float4 _METAL1COLOR;
//			float4 _LIGHT3COLOR;
//			float4 _Texture6_ST;
//			float4 _METAL3COLOR;
//			float4 _METAL2COLOR;
//			float4 _LEATHER2COLOR;
//			float4 _GEMS3COLOR;
//			float4 _Texture7_ST;
//			float4 _GEMS2COLOR;
//			float4 _GEMS1COLOR;
//			float4 _LEATHER1COLOR;
//			float4 _Texture4_ST;
//			float4 _FEATHERS2COLOR;
//			float4 _FEATHERS3COLOR;
//			float4 _CLOTH3COLOR;
//			float4 _Texture5_ST;
//			float4 _CLOTH2COLOR;
//			float4 _CLOTH1COLOR;
//			float4 _LEATHER3COLOR;
//			float4 _Texture3_ST;
//			float4 _FEATHERS1COLOR;
//			float _LIGHT1SIZE;
//			float _LIGHT1POWER;
//			float _LIGHT2SIZE;
//			float _LIGHT2POWER;
//			float _LIGHT3SIZE;
//			float _LIGHT3POWER;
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
//			
//
//			
//			int _ObjectId;
//			int _PassValue;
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
//				half4 outColor = half4(_ObjectId, _PassValue, 1.0, 1.0);
//				return outColor;
//			}
//			ENDHLSL
//		}

		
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
//			#define ASE_VERSION 19800
//			#define ASE_SRP_VERSION 170003
//
//
//			#pragma vertex vert
//			#pragma fragment frag
//
//			#define ATTRIBUTES_NEED_NORMAL
//			#define ATTRIBUTES_NEED_TANGENT
//
//			#define SHADERPASS SHADERPASS_DEPTHONLY
//
//			#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"
//			#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RenderingLayers.hlsl"
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Texture.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/TextureStack.hlsl"
//			#include_with_pragmas "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRenderingKeywords.hlsl"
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
//			float4 _LIGHT2COLOR;
//			float4 _LIGHT1COLOR;
//			float4 _COATOFARMSCOLOR;
//			float4 _SKINCOLOR;
//			float4 _HAIRCOLOR;
//			float4 _Texture0_ST;
//			float4 _EYESCOLOR;
//			float4 _SCLERACOLOR;
//			float4 _LIPSCOLOR;
//			float4 _Texture1_ST;
//			float4 _SCARSCOLOR;
//			float4 _METAL1COLOR;
//			float4 _LIGHT3COLOR;
//			float4 _Texture6_ST;
//			float4 _METAL3COLOR;
//			float4 _METAL2COLOR;
//			float4 _LEATHER2COLOR;
//			float4 _GEMS3COLOR;
//			float4 _Texture7_ST;
//			float4 _GEMS2COLOR;
//			float4 _GEMS1COLOR;
//			float4 _LEATHER1COLOR;
//			float4 _Texture4_ST;
//			float4 _FEATHERS2COLOR;
//			float4 _FEATHERS3COLOR;
//			float4 _CLOTH3COLOR;
//			float4 _Texture5_ST;
//			float4 _CLOTH2COLOR;
//			float4 _CLOTH1COLOR;
//			float4 _LEATHER3COLOR;
//			float4 _Texture3_ST;
//			float4 _FEATHERS1COLOR;
//			float _LIGHT1SIZE;
//			float _LIGHT1POWER;
//			float _LIGHT2SIZE;
//			float _LIGHT2POWER;
//			float _LIGHT3SIZE;
//			float _LIGHT3POWER;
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
//			
//
//			
//			float4 _SelectionID;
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
//				outColor = _SelectionID;
//
//				return outColor;
//			}
//
//			ENDHLSL
//		}

		
//		Pass
//		{
//			
//			Name "DepthNormals"
//			Tags { "LightMode"="DepthNormalsOnly" }
//
//			ZTest LEqual
//			ZWrite On
//
//			HLSLPROGRAM
//
//        	#pragma multi_compile _ALPHATEST_ON
//        	#pragma multi_compile_instancing
//        	#define ASE_VERSION 19800
//        	#define ASE_SRP_VERSION 170003
//
//
//        	#pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT
//
//			#pragma vertex vert
//			#pragma fragment frag
//
//			#define ATTRIBUTES_NEED_NORMAL
//			#define ATTRIBUTES_NEED_TANGENT
//			#define VARYINGS_NEED_NORMAL_WS
//
//			#define SHADERPASS SHADERPASS_DEPTHNORMALSONLY
//
//			#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"
//			#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RenderingLayers.hlsl"
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Texture.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
//			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/TextureStack.hlsl"
//			#include_with_pragmas "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRenderingKeywords.hlsl"
//            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRendering.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ShaderGraphFunctions.hlsl"
//			#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/ShaderPass.hlsl"
//
//            #if defined(LOD_FADE_CROSSFADE)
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
//				float3 normalWS : TEXCOORD2;
//				
//				UNITY_VERTEX_INPUT_INSTANCE_ID
//				UNITY_VERTEX_OUTPUT_STEREO
//			};
//
//			CBUFFER_START(UnityPerMaterial)
//			float4 _Texture2_ST;
//			float4 _LIGHT2COLOR;
//			float4 _LIGHT1COLOR;
//			float4 _COATOFARMSCOLOR;
//			float4 _SKINCOLOR;
//			float4 _HAIRCOLOR;
//			float4 _Texture0_ST;
//			float4 _EYESCOLOR;
//			float4 _SCLERACOLOR;
//			float4 _LIPSCOLOR;
//			float4 _Texture1_ST;
//			float4 _SCARSCOLOR;
//			float4 _METAL1COLOR;
//			float4 _LIGHT3COLOR;
//			float4 _Texture6_ST;
//			float4 _METAL3COLOR;
//			float4 _METAL2COLOR;
//			float4 _LEATHER2COLOR;
//			float4 _GEMS3COLOR;
//			float4 _Texture7_ST;
//			float4 _GEMS2COLOR;
//			float4 _GEMS1COLOR;
//			float4 _LEATHER1COLOR;
//			float4 _Texture4_ST;
//			float4 _FEATHERS2COLOR;
//			float4 _FEATHERS3COLOR;
//			float4 _CLOTH3COLOR;
//			float4 _Texture5_ST;
//			float4 _CLOTH2COLOR;
//			float4 _CLOTH1COLOR;
//			float4 _LEATHER3COLOR;
//			float4 _Texture3_ST;
//			float4 _FEATHERS1COLOR;
//			float _LIGHT1SIZE;
//			float _LIGHT1POWER;
//			float _LIGHT2SIZE;
//			float _LIGHT2POWER;
//			float _LIGHT3SIZE;
//			float _LIGHT3POWER;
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
//			
//
//			
//			struct SurfaceDescription
//			{
//				float Alpha;
//				float AlphaClipThreshold;
//			};
//
//			PackedVaryings VertexFunction( Attributes input  )
//			{
//				PackedVaryings output;
//				ZERO_INITIALIZE(PackedVaryings, output);
//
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
//
//				VertexPositionInputs vertexInput = GetVertexPositionInputs( input.positionOS.xyz );
//
//				output.positionCS = vertexInput.positionCS;
//				output.clipPosV = vertexInput.positionCS;
//				output.positionWS = vertexInput.positionWS;
//				output.normalWS = TransformObjectToWorldNormal( input.normalOS );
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
//			void frag(PackedVaryings input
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
//				float3 WorldPosition = input.positionWS;
//				float3 WorldNormal = input.normalWS;
//				float4 ClipPos = input.clipPosV;
//				float4 ScreenPos = ComputeScreenPos( input.clipPosV );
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
//				#if defined(_GBUFFER_NORMALS_OCT)
//					float3 normalWS = normalize(input.normalWS);
//					float2 octNormalWS = PackNormalOctQuadEncode(normalWS);
//					float2 remappedOctNormalWS = saturate(octNormalWS * 0.5 + 0.5);
//					half3 packedNormalWS = PackFloat2To888(remappedOctNormalWS);
//					outNormalWS = half4(packedNormalWS, 0.0);
//				#else
//					float3 normalWS = input.normalWS;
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
//			#pragma multi_compile_instancing
//			#define ASE_VERSION 19800
//			#define ASE_SRP_VERSION 170003
//
//
//			#pragma vertex vert
//			#pragma fragment frag
//
//			#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"
//		    #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RenderingLayers.hlsl"
//		    #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
//		    #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Texture.hlsl"
//		    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
//		    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
//		    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Input.hlsl"
//		    #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/TextureStack.hlsl"
//			#include_with_pragmas "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRenderingKeywords.hlsl"
//            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRendering.hlsl"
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
//			float4 _LIGHT2COLOR;
//			float4 _LIGHT1COLOR;
//			float4 _COATOFARMSCOLOR;
//			float4 _SKINCOLOR;
//			float4 _HAIRCOLOR;
//			float4 _Texture0_ST;
//			float4 _EYESCOLOR;
//			float4 _SCLERACOLOR;
//			float4 _LIPSCOLOR;
//			float4 _Texture1_ST;
//			float4 _SCARSCOLOR;
//			float4 _METAL1COLOR;
//			float4 _LIGHT3COLOR;
//			float4 _Texture6_ST;
//			float4 _METAL3COLOR;
//			float4 _METAL2COLOR;
//			float4 _LEATHER2COLOR;
//			float4 _GEMS3COLOR;
//			float4 _Texture7_ST;
//			float4 _GEMS2COLOR;
//			float4 _GEMS1COLOR;
//			float4 _LEATHER1COLOR;
//			float4 _Texture4_ST;
//			float4 _FEATHERS2COLOR;
//			float4 _FEATHERS3COLOR;
//			float4 _CLOTH3COLOR;
//			float4 _Texture5_ST;
//			float4 _CLOTH2COLOR;
//			float4 _CLOTH1COLOR;
//			float4 _LEATHER3COLOR;
//			float4 _Texture3_ST;
//			float4 _FEATHERS1COLOR;
//			float _LIGHT1SIZE;
//			float _LIGHT1POWER;
//			float _LIGHT2SIZE;
//			float _LIGHT2POWER;
//			float _LIGHT3SIZE;
//			float _LIGHT3POWER;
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
//				// Jittered. Match the frame.
//				output.positionCS = vertexInput.positionCS;
//				output.positionCSNoJitter = mul( _NonJitteredViewProjMatrix, mul( UNITY_MATRIX_M, input.positionOS ) );
//
//				float4 prevPos = ( unity_MotionVectorsParams.x == 1 ) ? float4( input.positionOld, 1 ) : input.positionOS;
//
//				#if _ADD_PRECOMPUTED_VELOCITY
//					prevPos = prevPos - float4(input.alembicMotionVector, 0);
//				#endif
//
//				output.previousPositionCSNoJitter = mul( _PrevViewProjMatrix, mul( UNITY_PREV_MATRIX_M, prevPos ) );
//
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
//				#ifdef LOD_FADE_CROSSFADE
//					LODFadeCrossFade( input.positionCS );
//				#endif
//
//				return float4( CalcNdcMotionVectorFromCsPositions( input.positionCSNoJitter, input.previousPositionCSNoJitter ), 0, 0 );
//			}
//			ENDHLSL
//		}
		
	}
	
	CustomEditor "UnityEditor.ShaderGraphUnlitGUI"
//	FallBack "Hidden/Shader Graph/FallbackError"
//	
//	Fallback "Hidden/InternalErrorShader"
}