namespace UnityEngine.Rendering.Universal.Internal;

public class AdditionalLightsShadowCasterPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<SetupLightPassData, UnsafeGraphContext> <>9__95_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <SetupRenderGraphLights>b__95_0(SetupLightPassData data, UnsafeGraphContext rgContext) { }

	}

	private static class AdditionalShadowsConstantBuffer
	{
		public static readonly int _AdditionalLightsWorldToShadow; //Field offset: 0x0
		public static readonly int _AdditionalShadowParams; //Field offset: 0x4
		public static readonly int _AdditionalShadowOffset0; //Field offset: 0x8
		public static readonly int _AdditionalShadowOffset1; //Field offset: 0xC
		public static readonly int _AdditionalShadowFadeParams; //Field offset: 0x10
		public static readonly int _AdditionalShadowmapSize; //Field offset: 0x14
		public static readonly int _AdditionalLightsShadowmapID; //Field offset: 0x18
		public static readonly int _AdditionalLightsWorldToShadow_SSBO; //Field offset: 0x1C
		public static readonly int _AdditionalShadowParams_SSBO; //Field offset: 0x20

		private static AdditionalShadowsConstantBuffer() { }

	}

	private class PassData
	{
		internal int shadowmapID; //Field offset: 0x10
		internal bool emptyShadowmap; //Field offset: 0x14
		internal bool setKeywordForEmptyShadowmap; //Field offset: 0x15
		internal bool useStructuredBuffer; //Field offset: 0x16
		internal bool stripShadowsOffVariants; //Field offset: 0x17
		internal Vector2Int allocatedShadowAtlasSize; //Field offset: 0x18
		internal TextureHandle shadowmapTexture; //Field offset: 0x20
		internal UniversalLightData lightData; //Field offset: 0x30
		internal UniversalShadowData shadowData; //Field offset: 0x38
		internal AdditionalLightsShadowCasterPass pass; //Field offset: 0x40
		internal readonly RendererListHandle[] shadowRendererListsHdl; //Field offset: 0x48

		public PassData() { }

	}

	[Obsolete("AdditionalLightsShadowCasterPass.m_AdditionalShadowsBufferId was deprecated. Shadow slice matrix is now passed to the GPU using an entry in buffer m_AdditionalLightsWorldToShadow_SSBO #from(2021.1) #breakingFrom(2023.1)", True)]
	public static int m_AdditionalShadowsBufferId; //Field offset: 0x0
	private const string k_AdditionalLightShadowMapTextureName = null; //Field offset: 0x0
	private const float k_LightTypeIdentifierInShadowParams_Point = null; //Field offset: 0x0
	private const float k_LightTypeIdentifierInShadowParams_Spot = null; //Field offset: 0x0
	private const int k_ShadowmapBufferBits = null; //Field offset: 0x0
	[Obsolete("AdditionalLightsShadowCasterPass.m_AdditionalShadowsIndicesId was deprecated. Shadow slice index is now passed to the GPU using last member of an entry in buffer m_AdditionalShadowParams_SSBO #from(2021.1) #breakingFrom(2023.1)", True)]
	public static int m_AdditionalShadowsIndicesId; //Field offset: 0x4
	private static bool m_IssuedMessageAboutPointLightHardShadowResolutionTooSmall; //Field offset: 0x8
	private static bool m_IssuedMessageAboutPointLightSoftShadowResolutionTooSmall; //Field offset: 0x9
	private static readonly Vector4 c_DefaultShadowParams; //Field offset: 0xC
	private static Vector4 s_EmptyAdditionalShadowFadeParams; //Field offset: 0x1C
	private static Vector4[] s_EmptyAdditionalLightIndexToShadowParams; //Field offset: 0x30
	private static bool isAdditionalShadowParamsDirty; //Field offset: 0x38
	internal RTHandle m_AdditionalLightsShadowmapHandle; //Field offset: 0x60
	private int renderTargetWidth; //Field offset: 0x68
	private int renderTargetHeight; //Field offset: 0x6C
	private bool m_CreateEmptyShadowmap; //Field offset: 0x70
	private bool m_SetKeywordForEmptyShadowmap; //Field offset: 0x71
	private bool m_IssuedMessageAboutShadowSlicesTooMany; //Field offset: 0x72
	private bool m_IssuedMessageAboutShadowMapsRescale; //Field offset: 0x73
	private bool m_IssuedMessageAboutShadowMapsTooBig; //Field offset: 0x74
	private bool m_IssuedMessageAboutRemovedShadowSlices; //Field offset: 0x75
	private readonly bool m_UseStructuredBuffer; //Field offset: 0x76
	private float m_MaxShadowDistanceSq; //Field offset: 0x78
	private float m_CascadeBorder; //Field offset: 0x7C
	private bool[] m_VisibleLightIndexToIsCastingShadows; //Field offset: 0x80
	private short[] m_VisibleLightIndexToAdditionalLightIndex; //Field offset: 0x88
	private short[] m_AdditionalLightIndexToVisibleLightIndex; //Field offset: 0x90
	private Vector4[] m_AdditionalLightIndexToShadowParams; //Field offset: 0x98
	private Matrix4x4[] m_AdditionalLightShadowSliceIndexTo_WorldShadowMatrix; //Field offset: 0xA0
	private ShadowSliceData[] m_AdditionalLightsShadowSlices; //Field offset: 0xA8
	private readonly List<byte> m_GlobalShadowSliceIndexToPerLightShadowSliceIndex; //Field offset: 0xB0
	private readonly List<short> m_ShadowSliceToAdditionalLightIndex; //Field offset: 0xB8
	private readonly Dictionary<int, ulong> m_ShadowRequestsHashes; //Field offset: 0xC0
	private readonly ProfilingSampler m_ProfilingSetupSampler; //Field offset: 0xC8
	private RenderTextureDescriptor m_AdditionalLightShadowDescriptor; //Field offset: 0xD0

	private static AdditionalLightsShadowCasterPass() { }

	public AdditionalLightsShadowCasterPass(RenderPassEvent evt) { }

	private bool AnyAdditionalLightHasMixedShadows(UniversalLightData lightData) { }

	internal static float CalcGuardAngle(float frustumAngleInDegrees, float guardBandSizeInTexels, float sliceResolutionInTexels) { }

	private void Clear() { }

	private ulong ComputeShadowRequestHash(UniversalLightData lightData, UniversalShadowData shadowData) { }

	public void Dispose() { }

	private float GetLightTypeIdentifierForShadowParams(LightType lightType) { }

	internal static float GetPointLightShadowFrustumFovBiasInDegrees(int shadowSliceResolution, bool shadowFiltering) { }

	public int GetShadowLightIndexFromLightIndex(int visibleLightIndex) { }

	private void InitPassData(ref PassData passData, UniversalCameraData cameraData, UniversalLightData lightData, UniversalShadowData shadowData) { }

	private void InitRendererLists(ref CullingResults cullResults, ref PassData passData, RenderGraph renderGraph) { }

	internal TextureHandle Render(RenderGraph graph, ContextContainer frameData) { }

	private void RenderAdditionalShadowmapAtlas(RasterCommandBuffer cmd, ref PassData data) { }

	private ulong ResolutionLog2ForHash(int resolution) { }

	internal static void SetShadowParamsForEmptyShadowmap(RasterCommandBuffer rasterCommandBuffer) { }

	public bool Setup(ref RenderingData renderingData) { }

	public bool Setup(UniversalRenderingData renderingData, UniversalCameraData cameraData, UniversalLightData lightData, UniversalShadowData shadowData) { }

	private void SetupAdditionalLightsShadowReceiverConstants(RasterCommandBuffer cmd, Vector2Int allocatedShadowAtlasSize, bool useStructuredBuffer, bool softShadows) { }

	private bool SetupForEmptyRendering(bool stripShadowsOffVariants, bool shadowsEnabled, UniversalLightData lightData, UniversalShadowData shadowData) { }

	private void UpdateTextureDescriptorIfNeeded() { }

	private bool UsesBakedShadows(Light light) { }

}

