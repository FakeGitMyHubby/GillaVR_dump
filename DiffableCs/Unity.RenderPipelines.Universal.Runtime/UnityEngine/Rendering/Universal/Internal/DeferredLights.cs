namespace UnityEngine.Rendering.Universal.Internal;

internal class DeferredLights
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__3_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Render>b__3_0(PassData data, RasterGraphContext context) { }

	}

	internal enum ClusterDeferredPasses : int
	{
		ClusteredLightsLit = null,
		ClusteredLightsSimpleLit = null,
		Fog = null,
	}

	internal struct InitParams
	{
		public Material stencilDeferredMaterial; //Field offset: 0x0
		public Material clusterDeferredMaterial; //Field offset: 0x8
		public LightCookieManager lightCookieManager; //Field offset: 0x10
		public bool deferredPlus; //Field offset: 0x18

	}

	private class SetupLightPassData
	{
		internal UniversalCameraData cameraData; //Field offset: 0x10
		internal UniversalLightData lightData; //Field offset: 0x18
		internal DeferredLights deferredLights; //Field offset: 0x20
		internal Vector2Int cameraTargetSizeCopy; //Field offset: 0x28

		public SetupLightPassData() { }

	}

	internal static class ShaderConstants
	{
		public static readonly int _LitStencilRef; //Field offset: 0x0
		public static readonly int _LitStencilReadMask; //Field offset: 0x4
		public static readonly int _LitStencilWriteMask; //Field offset: 0x8
		public static readonly int _SimpleLitStencilRef; //Field offset: 0xC
		public static readonly int _SimpleLitStencilReadMask; //Field offset: 0x10
		public static readonly int _SimpleLitStencilWriteMask; //Field offset: 0x14
		public static readonly int _StencilRef; //Field offset: 0x18
		public static readonly int _StencilReadMask; //Field offset: 0x1C
		public static readonly int _StencilWriteMask; //Field offset: 0x20
		public static readonly int _LitPunctualStencilRef; //Field offset: 0x24
		public static readonly int _LitPunctualStencilReadMask; //Field offset: 0x28
		public static readonly int _LitPunctualStencilWriteMask; //Field offset: 0x2C
		public static readonly int _SimpleLitPunctualStencilRef; //Field offset: 0x30
		public static readonly int _SimpleLitPunctualStencilReadMask; //Field offset: 0x34
		public static readonly int _SimpleLitPunctualStencilWriteMask; //Field offset: 0x38
		public static readonly int _LitDirStencilRef; //Field offset: 0x3C
		public static readonly int _LitDirStencilReadMask; //Field offset: 0x40
		public static readonly int _LitDirStencilWriteMask; //Field offset: 0x44
		public static readonly int _SimpleLitDirStencilRef; //Field offset: 0x48
		public static readonly int _SimpleLitDirStencilReadMask; //Field offset: 0x4C
		public static readonly int _SimpleLitDirStencilWriteMask; //Field offset: 0x50
		public static readonly int _ScreenToWorld; //Field offset: 0x54
		public static int _MainLightPosition; //Field offset: 0x58
		public static int _MainLightColor; //Field offset: 0x5C
		public static int _MainLightLayerMask; //Field offset: 0x60
		public static int _SpotLightScale; //Field offset: 0x64
		public static int _SpotLightBias; //Field offset: 0x68
		public static int _SpotLightGuard; //Field offset: 0x6C
		public static int _LightPosWS; //Field offset: 0x70
		public static int _LightColor; //Field offset: 0x74
		public static int _LightAttenuation; //Field offset: 0x78
		public static int _LightOcclusionProbInfo; //Field offset: 0x7C
		public static int _LightDirection; //Field offset: 0x80
		public static int _LightFlags; //Field offset: 0x84
		public static int _ShadowLightIndex; //Field offset: 0x88
		public static int _LightLayerMask; //Field offset: 0x8C
		public static int _CookieLightIndex; //Field offset: 0x90

		private static ShaderConstants() { }

	}

	internal enum StencilDeferredPasses : int
	{
		StencilVolume = null,
		PunctualLit = null,
		PunctualSimpleLit = null,
		DirectionalLit = null,
		DirectionalSimpleLit = null,
		Fog = null,
		SSAOOnly = null,
	}

	internal static readonly string[] k_GBufferNames; //Field offset: 0x0
	internal static readonly int[] k_GBufferShaderPropertyIDs; //Field offset: 0x8
	private static readonly string[] k_StencilDeferredPassNames; //Field offset: 0x10
	private static readonly string[] k_ClusterDeferredPassNames; //Field offset: 0x18
	private static readonly ushort k_InvalidLightOffset; //Field offset: 0x20
	private static readonly string k_SetupLights; //Field offset: 0x28
	private static readonly string k_DeferredPass; //Field offset: 0x30
	private static readonly string k_DeferredShadingPass; //Field offset: 0x38
	private static readonly string k_DeferredStencilPass; //Field offset: 0x40
	private static readonly string k_DeferredFogPass; //Field offset: 0x48
	private static readonly string k_SetupLightConstants; //Field offset: 0x50
	private static readonly float kStencilShapeGuard; //Field offset: 0x58
	private static readonly ProfilingSampler m_ProfilingSetupLights; //Field offset: 0x60
	private static readonly ProfilingSampler m_ProfilingDeferredPass; //Field offset: 0x68
	private static readonly ProfilingSampler m_ProfilingSetupLightConstants; //Field offset: 0x70
	private static ProfilingSampler s_SetupDeferredLights; //Field offset: 0x78
	[CompilerGenerated]
	private MaskSize <RenderingLayerMaskSize>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <UseDecalLayers>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private bool <HasRenderingLayerPrepass>k__BackingField; //Field offset: 0x15
	[CompilerGenerated]
	private bool <AccurateGbufferNormals>k__BackingField; //Field offset: 0x16
	[CompilerGenerated]
	private MixedLightingSetup <MixedLightingSetup>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <UseJobSystem>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private int <RenderWidth>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <RenderHeight>k__BackingField; //Field offset: 0x24
	private NativeArray<ushort> m_stencilVisLights; //Field offset: 0x28
	private NativeArray<ushort> m_stencilVisLightOffsets; //Field offset: 0x38
	private AdditionalLightsShadowCasterPass m_AdditionalLightsShadowCasterPass; //Field offset: 0x48
	private Mesh m_SphereMesh; //Field offset: 0x50
	private Mesh m_HemisphereMesh; //Field offset: 0x58
	private Mesh m_FullscreenMesh; //Field offset: 0x60
	private Material m_StencilDeferredMaterial; //Field offset: 0x68
	private Material m_ClusterDeferredMaterial; //Field offset: 0x70
	private int[] m_StencilDeferredPasses; //Field offset: 0x78
	private int[] m_ClusterDeferredPasses; //Field offset: 0x80
	private Matrix4x4[] m_ScreenToWorld; //Field offset: 0x88
	private ProfilingSampler m_ProfilingSamplerDeferredShadingPass; //Field offset: 0x90
	private ProfilingSampler m_ProfilingSamplerDeferredStencilPass; //Field offset: 0x98
	private ProfilingSampler m_ProfilingSamplerDeferredFogPass; //Field offset: 0xA0
	private LightCookieManager m_LightCookieManager; //Field offset: 0xA8
	private bool m_UseDeferredPlus; //Field offset: 0xB0
	internal TextureHandle[] m_GbufferTextureHandles; //Field offset: 0xB8

	internal bool AccurateGbufferNormals
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal int GBufferAlbedoIndex
	{
		 get { } //Length: 8
	}

	internal int GBufferDepthIndex
	{
		 get { } //Length: 8
	}

	internal int GBufferInputAttachmentCount
	{
		 get { } //Length: 20
	}

	internal int GBufferLightingIndex
	{
		 get { } //Length: 8
	}

	internal int GBufferNormalSmoothnessIndex
	{
		 get { } //Length: 8
	}

	internal int GBufferRenderingLayersIndex
	{
		 get { } //Length: 44
	}

	internal int GBufferShadowMaskIndex
	{
		 get { } //Length: 56
	}

	internal int GBufferSliceCount
	{
		 get { } //Length: 64
	}

	internal int GBufferSpecularMetallicIndex
	{
		 get { } //Length: 8
	}

	internal bool HasRenderingLayerPrepass
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal MixedLightingSetup MixedLightingSetup
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal int RenderHeight
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal MaskSize RenderingLayerMaskSize
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal int RenderWidth
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal bool UseDecalLayers
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal bool UseJobSystem
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal bool UseLightLayers
	{
		 get { } //Length: 96
	}

	internal bool UseRenderingLayers
	{
		 get { } //Length: 44
	}

	internal bool UseShadowMask
	{
		 get { } //Length: 16
	}

	private static DeferredLights() { }

	internal DeferredLights(InitParams initParams) { }

	private static Mesh CreateFullscreenMesh() { }

	internal void CreateGbufferTextures(RenderGraph renderGraph, UniversalResourceData resourceData, bool hasNormalPrepass) { }

	private static Mesh CreateHemisphereMesh() { }

	private static Mesh CreateSphereMesh() { }

	internal void ExecuteDeferredPass(RasterCommandBuffer cmd, UniversalCameraData cameraData, UniversalLightData lightData, UniversalShadowData shadowData, TextureHandle[] gbuffer) { }

	[CompilerGenerated]
	internal bool get_AccurateGbufferNormals() { }

	internal int get_GBufferAlbedoIndex() { }

	internal int get_GBufferDepthIndex() { }

	internal int get_GBufferInputAttachmentCount() { }

	internal int get_GBufferLightingIndex() { }

	internal int get_GBufferNormalSmoothnessIndex() { }

	internal int get_GBufferRenderingLayersIndex() { }

	internal int get_GBufferShadowMaskIndex() { }

	internal int get_GBufferSliceCount() { }

	internal int get_GBufferSpecularMetallicIndex() { }

	[CompilerGenerated]
	internal bool get_HasRenderingLayerPrepass() { }

	[CompilerGenerated]
	internal MixedLightingSetup get_MixedLightingSetup() { }

	[CompilerGenerated]
	internal int get_RenderHeight() { }

	[CompilerGenerated]
	internal MaskSize get_RenderingLayerMaskSize() { }

	[CompilerGenerated]
	internal int get_RenderWidth() { }

	[CompilerGenerated]
	internal bool get_UseDecalLayers() { }

	[CompilerGenerated]
	internal bool get_UseJobSystem() { }

	internal bool get_UseLightLayers() { }

	internal bool get_UseRenderingLayers() { }

	internal bool get_UseShadowMask() { }

	internal GraphicsFormat GetGBufferFormat(int index) { }

	internal Matrix4x4[] GetScreenToWorldMatrix(UniversalCameraData cameraData) { }

	private bool HasStencilLightsOfType(LightType type) { }

	private void InitClusterDeferredMaterial() { }

	private void InitStencilDeferredMaterial() { }

	internal bool IsRuntimeSupportedThisFrame() { }

	public void OnCameraCleanup(CommandBuffer cmd) { }

	internal static StencilState OverwriteStencil(StencilState s, int stencilWriteMask) { }

	internal static RenderStateBlock OverwriteStencil(RenderStateBlock block, int stencilWriteMask, int stencilRef) { }

	private void PrecomputeLights(out NativeArray<ushort> stencilVisLights, out NativeArray<ushort> stencilVisLightOffsets, ref NativeArray<VisibleLight> visibleLights, bool hasAdditionalLights) { }

	private void RenderClusterLights(RasterCommandBuffer cmd, UniversalShadowData shadowData) { }

	private void RenderFog(RasterCommandBuffer cmd, bool isOrthographic) { }

	private void RenderSSAOBeforeShading(RasterCommandBuffer cmd) { }

	private void RenderStencilDirectionalLights(RasterCommandBuffer cmd, bool stripShadowsOffVariants, UniversalLightData lightData, UniversalShadowData shadowData, NativeArray<VisibleLight> visibleLights, bool hasAdditionalLightPass, bool hasLightCookieManager, int mainLightIndex) { }

	private void RenderStencilLights(RasterCommandBuffer cmd, UniversalLightData lightData, UniversalShadowData shadowData, bool stripShadowsOffVariants) { }

	private void RenderStencilPointLights(RasterCommandBuffer cmd, bool stripShadowsOffVariants, UniversalLightData lightData, UniversalShadowData shadowData, NativeArray<VisibleLight> visibleLights, bool hasAdditionalLightPass, bool hasLightCookieManager) { }

	private void RenderStencilSpotLights(RasterCommandBuffer cmd, bool stripShadowsOffVariants, UniversalLightData lightData, UniversalShadowData shadowData, NativeArray<VisibleLight> visibleLights, bool hasAdditionalLightPass, bool hasLightCookieManager) { }

	internal void ResolveMixedLightingMode(UniversalLightData lightData) { }

	[CompilerGenerated]
	internal void set_AccurateGbufferNormals(bool value) { }

	[CompilerGenerated]
	internal void set_HasRenderingLayerPrepass(bool value) { }

	[CompilerGenerated]
	internal void set_MixedLightingSetup(MixedLightingSetup value) { }

	[CompilerGenerated]
	internal void set_RenderHeight(int value) { }

	[CompilerGenerated]
	internal void set_RenderingLayerMaskSize(MaskSize value) { }

	[CompilerGenerated]
	internal void set_RenderWidth(int value) { }

	[CompilerGenerated]
	internal void set_UseDecalLayers(bool value) { }

	[CompilerGenerated]
	internal void set_UseJobSystem(bool value) { }

	private void SetAdditionalLightsShadowsKeyword(ref RasterCommandBuffer cmd, bool stripShadowsOffVariants, bool additionalLightShadowsEnabled, bool hasDeferredShadows, bool shouldOverride, ref bool lastShadowsKeyword) { }

	private void SetLightCookiesKeyword(RasterCommandBuffer cmd, int visLightIndex, bool hasLightCookieManager, bool shouldOverride, ref bool lastLightCookieState, ref int lastCookieLightIndex) { }

	private void SetRenderingLayersMask(RasterCommandBuffer cmd, Light light, int shaderPropertyID) { }

	private void SetSoftShadowsKeyword(RasterCommandBuffer cmd, UniversalShadowData shadowData, Light light, bool hasDeferredShadows, bool shouldOverride, ref bool lastHasSoftShadow) { }

	internal void Setup(AdditionalLightsShadowCasterPass additionalLightsShadowCasterPass) { }

	private void SetupLights(CommandBuffer cmd, UniversalCameraData cameraData, Vector2Int cameraTargetSizeCopy, UniversalLightData lightData) { }

	private void SetupMainLightConstants(CommandBuffer cmd, UniversalLightData lightData) { }

	private void SetupMatrixConstants(RasterCommandBuffer cmd, UniversalCameraData cameraData) { }

	internal void SetupRenderGraphLights(RenderGraph renderGraph, UniversalCameraData cameraData, UniversalLightData lightData) { }

	private void SetupShaderLightConstants(CommandBuffer cmd, UniversalLightData lightData) { }

}

