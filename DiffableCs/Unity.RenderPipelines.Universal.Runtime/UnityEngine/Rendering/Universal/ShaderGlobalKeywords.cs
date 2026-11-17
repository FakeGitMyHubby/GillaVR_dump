namespace UnityEngine.Rendering.Universal;

internal static class ShaderGlobalKeywords
{
	public static GlobalKeyword MainLightShadows; //Field offset: 0x0
	public static GlobalKeyword MainLightShadowCascades; //Field offset: 0x4
	public static GlobalKeyword MainLightShadowScreen; //Field offset: 0x8
	public static GlobalKeyword CastingPunctualLightShadow; //Field offset: 0xC
	public static GlobalKeyword AdditionalLightsVertex; //Field offset: 0x10
	public static GlobalKeyword AdditionalLightsPixel; //Field offset: 0x14
	public static GlobalKeyword ClusterLightLoop; //Field offset: 0x18
	public static GlobalKeyword AdditionalLightShadows; //Field offset: 0x1C
	public static GlobalKeyword ReflectionProbeBoxProjection; //Field offset: 0x20
	public static GlobalKeyword ReflectionProbeBlending; //Field offset: 0x24
	public static GlobalKeyword ReflectionProbeAtlas; //Field offset: 0x28
	public static GlobalKeyword ReflectionProbeRotation; //Field offset: 0x2C
	public static GlobalKeyword SoftShadows; //Field offset: 0x30
	public static GlobalKeyword SoftShadowsLow; //Field offset: 0x34
	public static GlobalKeyword SoftShadowsMedium; //Field offset: 0x38
	public static GlobalKeyword SoftShadowsHigh; //Field offset: 0x3C
	public static GlobalKeyword MixedLightingSubtractive; //Field offset: 0x40
	public static GlobalKeyword LightmapShadowMixing; //Field offset: 0x44
	public static GlobalKeyword ShadowsShadowMask; //Field offset: 0x48
	public static GlobalKeyword LightLayers; //Field offset: 0x4C
	public static GlobalKeyword RenderPassEnabled; //Field offset: 0x50
	public static GlobalKeyword BillboardFaceCameraPos; //Field offset: 0x54
	public static GlobalKeyword LightCookies; //Field offset: 0x58
	public static GlobalKeyword DepthNoMsaa; //Field offset: 0x5C
	public static GlobalKeyword DepthMsaa2; //Field offset: 0x60
	public static GlobalKeyword DepthMsaa4; //Field offset: 0x64
	public static GlobalKeyword DepthMsaa8; //Field offset: 0x68
	public static GlobalKeyword DBufferMRT1; //Field offset: 0x6C
	public static GlobalKeyword DBufferMRT2; //Field offset: 0x70
	public static GlobalKeyword DBufferMRT3; //Field offset: 0x74
	public static GlobalKeyword DecalNormalBlendLow; //Field offset: 0x78
	public static GlobalKeyword DecalNormalBlendMedium; //Field offset: 0x7C
	public static GlobalKeyword DecalNormalBlendHigh; //Field offset: 0x80
	public static GlobalKeyword DecalLayers; //Field offset: 0x84
	public static GlobalKeyword WriteRenderingLayers; //Field offset: 0x88
	public static GlobalKeyword ScreenSpaceOcclusion; //Field offset: 0x8C
	public static GlobalKeyword ScreenSpaceIrradiance; //Field offset: 0x90
	public static GlobalKeyword _SPOT; //Field offset: 0x94
	public static GlobalKeyword _DIRECTIONAL; //Field offset: 0x98
	public static GlobalKeyword _POINT; //Field offset: 0x9C
	public static GlobalKeyword _DEFERRED_STENCIL; //Field offset: 0xA0
	public static GlobalKeyword _DEFERRED_FIRST_LIGHT; //Field offset: 0xA4
	public static GlobalKeyword _DEFERRED_MAIN_LIGHT; //Field offset: 0xA8
	public static GlobalKeyword _GBUFFER_NORMALS_OCT; //Field offset: 0xAC
	public static GlobalKeyword _DEFERRED_MIXED_LIGHTING; //Field offset: 0xB0
	public static GlobalKeyword LIGHTMAP_ON; //Field offset: 0xB4
	public static GlobalKeyword DYNAMICLIGHTMAP_ON; //Field offset: 0xB8
	public static GlobalKeyword _ALPHATEST_ON; //Field offset: 0xBC
	public static GlobalKeyword DIRLIGHTMAP_COMBINED; //Field offset: 0xC0
	public static GlobalKeyword _DETAIL_MULX2; //Field offset: 0xC4
	public static GlobalKeyword _DETAIL_SCALED; //Field offset: 0xC8
	public static GlobalKeyword _CLEARCOAT; //Field offset: 0xCC
	public static GlobalKeyword _CLEARCOATMAP; //Field offset: 0xD0
	public static GlobalKeyword DEBUG_DISPLAY; //Field offset: 0xD4
	public static GlobalKeyword LOD_FADE_CROSSFADE; //Field offset: 0xD8
	public static GlobalKeyword USE_UNITY_CROSSFADE; //Field offset: 0xDC
	public static GlobalKeyword _EMISSION; //Field offset: 0xE0
	public static GlobalKeyword _RECEIVE_SHADOWS_OFF; //Field offset: 0xE4
	public static GlobalKeyword _SURFACE_TYPE_TRANSPARENT; //Field offset: 0xE8
	public static GlobalKeyword _ALPHAPREMULTIPLY_ON; //Field offset: 0xEC
	public static GlobalKeyword _ALPHAMODULATE_ON; //Field offset: 0xF0
	public static GlobalKeyword _NORMALMAP; //Field offset: 0xF4
	public static GlobalKeyword _ADD_PRECOMPUTED_VELOCITY; //Field offset: 0xF8
	public static GlobalKeyword EDITOR_VISUALIZATION; //Field offset: 0xFC
	public static GlobalKeyword FoveatedRenderingNonUniformRaster; //Field offset: 0x100
	public static GlobalKeyword DisableTexture2DXArray; //Field offset: 0x104
	public static GlobalKeyword BlitSingleSlice; //Field offset: 0x108
	public static GlobalKeyword XROcclusionMeshCombined; //Field offset: 0x10C
	public static GlobalKeyword SCREEN_COORD_OVERRIDE; //Field offset: 0x110
	public static GlobalKeyword DOWNSAMPLING_SIZE_2; //Field offset: 0x114
	public static GlobalKeyword DOWNSAMPLING_SIZE_4; //Field offset: 0x118
	public static GlobalKeyword DOWNSAMPLING_SIZE_8; //Field offset: 0x11C
	public static GlobalKeyword DOWNSAMPLING_SIZE_16; //Field offset: 0x120
	public static GlobalKeyword EVALUATE_SH_MIXED; //Field offset: 0x124
	public static GlobalKeyword EVALUATE_SH_VERTEX; //Field offset: 0x128
	public static GlobalKeyword ProbeVolumeL1; //Field offset: 0x12C
	public static GlobalKeyword ProbeVolumeL2; //Field offset: 0x130
	public static GlobalKeyword LIGHTMAP_BICUBIC_SAMPLING; //Field offset: 0x134
	public static GlobalKeyword _OUTPUT_DEPTH; //Field offset: 0x138
	public static GlobalKeyword LinearToSRGBConversion; //Field offset: 0x13C
	public static GlobalKeyword _ENABLE_ALPHA_OUTPUT; //Field offset: 0x140
	public static GlobalKeyword ForwardPlus; //Field offset: 0x144
	public static GlobalKeyword APPLICATION_SPACE_WARP_MOTION_TRANSPARENT; //Field offset: 0x148

	public static void InitializeShaderGlobalKeywords() { }

}

