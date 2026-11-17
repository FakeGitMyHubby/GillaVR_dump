namespace UnityEngine.Rendering.Universal.Internal;

public class ForwardLights
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__57_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Render>b__57_0(PassData data, RasterGraphContext context) { }

	}

	internal struct InitParams
	{
		public LightCookieManager lightCookieManager; //Field offset: 0x0
		public bool forwardPlus; //Field offset: 0x8

		internal static InitParams Create() { }

	}

	private static class LightConstantBuffer
	{
		public static int _MainLightPosition; //Field offset: 0x0
		public static int _MainLightColor; //Field offset: 0x4
		public static int _MainLightOcclusionProbesChannel; //Field offset: 0x8
		public static int _MainLightLayerMask; //Field offset: 0xC
		public static int _AdditionalLightsCount; //Field offset: 0x10
		public static int _AdditionalLightsPosition; //Field offset: 0x14
		public static int _AdditionalLightsColor; //Field offset: 0x18
		public static int _AdditionalLightsAttenuation; //Field offset: 0x1C
		public static int _AdditionalLightsSpotDir; //Field offset: 0x20
		public static int _AdditionalLightOcclusionProbeChannel; //Field offset: 0x24
		public static int _AdditionalLightsLayerMasks; //Field offset: 0x28

	}

	private class SetupLightPassData
	{
		internal UniversalRenderingData renderingData; //Field offset: 0x10
		internal UniversalCameraData cameraData; //Field offset: 0x18
		internal UniversalLightData lightData; //Field offset: 0x20
		internal ForwardLights forwardLights; //Field offset: 0x28

		public SetupLightPassData() { }

	}

	private const string k_SetupLightConstants = null; //Field offset: 0x0
	private static readonly ProfilingSampler m_ProfilingSampler; //Field offset: 0x0
	private static readonly ProfilingSampler m_ProfilingSamplerFPSetup; //Field offset: 0x8
	private static readonly ProfilingSampler m_ProfilingSamplerFPComplete; //Field offset: 0x10
	private static readonly ProfilingSampler m_ProfilingSamplerFPUpload; //Field offset: 0x18
	private static ProfilingSampler s_SetupForwardLights; //Field offset: 0x20
	private int m_AdditionalLightsBufferId; //Field offset: 0x10
	private int m_AdditionalLightsIndicesId; //Field offset: 0x14
	private MixedLightingSetup m_MixedLightingSetup; //Field offset: 0x18
	private Vector4[] m_AdditionalLightPositions; //Field offset: 0x20
	private Vector4[] m_AdditionalLightColors; //Field offset: 0x28
	private Vector4[] m_AdditionalLightAttenuations; //Field offset: 0x30
	private Vector4[] m_AdditionalLightSpotDirections; //Field offset: 0x38
	private Vector4[] m_AdditionalLightOcclusionProbeChannels; //Field offset: 0x40
	private float[] m_AdditionalLightsLayerMasks; //Field offset: 0x48
	private bool m_UseStructuredBuffer; //Field offset: 0x50
	private bool m_UseForwardPlus; //Field offset: 0x51
	private int m_DirectionalLightCount; //Field offset: 0x54
	private int m_ActualTileWidth; //Field offset: 0x58
	private int2 m_TileResolution; //Field offset: 0x5C
	private JobHandle m_CullingHandle; //Field offset: 0x68
	private NativeArray<uint> m_ZBins; //Field offset: 0x78
	private GraphicsBuffer m_ZBinsBuffer; //Field offset: 0x88
	private NativeArray<uint> m_TileMasks; //Field offset: 0x90
	private GraphicsBuffer m_TileMasksBuffer; //Field offset: 0xA0
	private LightCookieManager m_LightCookieManager; //Field offset: 0xA8
	private ReflectionProbeManager m_ReflectionProbeManager; //Field offset: 0xB0
	private int m_WordsPerTile; //Field offset: 0x140
	private float m_ZBinScale; //Field offset: 0x144
	private float m_ZBinOffset; //Field offset: 0x148
	private int m_LightCount; //Field offset: 0x14C
	private int m_BinCount; //Field offset: 0x150

	internal ReflectionProbeManager reflectionProbeManager
	{
		 get { } //Length: 16
	}

	private static ForwardLights() { }

	internal ForwardLights(InitParams initParams) { }

	public ForwardLights() { }

	[CompilerGenerated]
	internal static bool <ScheduleClusteringJobs>g__IsProbeGreater|40_0(VisibleReflectionProbe probe, VisibleReflectionProbe otherProbe) { }

	private static int AlignByteCount(int count, int align) { }

	internal void Cleanup() { }

	private void CreateForwardPlusBuffers() { }

	internal ReflectionProbeManager get_reflectionProbeManager() { }

	private static void GetViewParams(bool isOrthographic, float4x4 viewToClip, out float viewPlaneBot, out float viewPlaneTop, out float4 viewToViewportScaleBias) { }

	private void InitializeLightConstants(NativeArray<VisibleLight> lights, int lightIndex, bool supportsLightLayers, out Vector4 lightPos, out Vector4 lightColor, out Vector4 lightAttenuation, out Vector4 lightSpotDir, out Vector4 lightOcclusionProbeChannel, out uint lightLayerMask, out bool isSubtractive) { }

	internal void PreSetup(UniversalRenderingData renderingData, UniversalCameraData cameraData, UniversalLightData lightData) { }

	internal static JobHandle ScheduleClusteringJobs(bool hasMainLight, bool supportsAdditionalLights, NativeArray<VisibleLight> lights, NativeArray<VisibleReflectionProbe> probes, NativeArray<uint> zBins, NativeArray<uint> tileMasks, Fixed2<float4x4> worldToViews, Fixed2<float4x4> viewToClips, int viewCount, int2 screenResolution, float nearClipPlane, float farClipPlane, bool isOrthographic, out int localLightCount, out int directionalLightCount, out int binCount, out float zBinScale, out float zBinOffset, out int2 tileResolution, out int actualTileWidth, out int wordsPerTile) { }

	private void SetupAdditionalLightConstants(UnsafeCommandBuffer cmd, ref CullingResults cullResults, UniversalLightData lightData) { }

	internal void SetupLights(UnsafeCommandBuffer cmd, UniversalRenderingData renderingData, UniversalCameraData cameraData, UniversalLightData lightData) { }

	private void SetupMainLightConstants(UnsafeCommandBuffer cmd, UniversalLightData lightData) { }

	private int SetupPerObjectLightIndices(CullingResults cullResults, UniversalLightData lightData) { }

	internal void SetupRenderGraphLights(RenderGraph renderGraph, UniversalRenderingData renderingData, UniversalCameraData cameraData, UniversalLightData lightData) { }

	private void SetupShaderLightConstants(UnsafeCommandBuffer cmd, ref CullingResults cullResults, UniversalLightData lightData) { }

}

