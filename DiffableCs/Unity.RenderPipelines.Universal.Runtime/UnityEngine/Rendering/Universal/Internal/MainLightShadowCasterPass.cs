namespace UnityEngine.Rendering.Universal.Internal;

public class MainLightShadowCasterPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__18_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Render>b__18_0(PassData data, RasterGraphContext context) { }

	}

	private static class MainLightShadowConstantBuffer
	{
		public static readonly int _WorldToShadow; //Field offset: 0x0
		public static readonly int _ShadowParams; //Field offset: 0x4
		public static readonly int _CascadeShadowSplitSpheres0; //Field offset: 0x8
		public static readonly int _CascadeShadowSplitSpheres1; //Field offset: 0xC
		public static readonly int _CascadeShadowSplitSpheres2; //Field offset: 0x10
		public static readonly int _CascadeShadowSplitSpheres3; //Field offset: 0x14
		public static readonly int _CascadeShadowSplitSphereRadii; //Field offset: 0x18
		public static readonly int _ShadowOffset0; //Field offset: 0x1C
		public static readonly int _ShadowOffset1; //Field offset: 0x20
		public static readonly int _ShadowmapSize; //Field offset: 0x24
		public static readonly int _MainLightShadowmapID; //Field offset: 0x28

		private static MainLightShadowConstantBuffer() { }

	}

	private class PassData
	{
		internal bool emptyShadowmap; //Field offset: 0x10
		internal bool setKeywordForEmptyShadowmap; //Field offset: 0x11
		internal UniversalRenderingData renderingData; //Field offset: 0x18
		internal UniversalCameraData cameraData; //Field offset: 0x20
		internal UniversalLightData lightData; //Field offset: 0x28
		internal UniversalShadowData shadowData; //Field offset: 0x30
		internal MainLightShadowCasterPass pass; //Field offset: 0x38
		internal TextureHandle shadowmapTexture; //Field offset: 0x40
		internal readonly RendererListHandle[] shadowRendererListsHandle; //Field offset: 0x50

		public PassData() { }

	}

	private const string k_MainLightShadowMapTextureName = null; //Field offset: 0x0
	private const int k_ShadowmapBufferBits = null; //Field offset: 0x0
	private const int k_MaxCascades = null; //Field offset: 0x0
	private const int k_EmptyShadowMapDimensions = null; //Field offset: 0x0
	private static Vector4 s_EmptyShadowParams; //Field offset: 0x0
	private static readonly Vector4 s_EmptyShadowmapSize; //Field offset: 0x10
	internal RTHandle m_MainLightShadowmapTexture; //Field offset: 0x60
	private int m_RenderTargetWidth; //Field offset: 0x68
	private int m_RenderTargetHeight; //Field offset: 0x6C
	private int m_ShadowCasterCascadesCount; //Field offset: 0x70
	private bool m_CreateEmptyShadowmap; //Field offset: 0x74
	private bool m_SetKeywordForEmptyShadowmap; //Field offset: 0x75
	private float m_CascadeBorder; //Field offset: 0x78
	private float m_MaxShadowDistanceSq; //Field offset: 0x7C
	private RenderTextureDescriptor m_MainLightShadowDescriptor; //Field offset: 0x80
	private readonly Vector4[] m_CascadeSplitDistances; //Field offset: 0xB8
	private readonly Matrix4x4[] m_MainLightShadowMatrices; //Field offset: 0xC0
	private readonly ProfilingSampler m_ProfilingSetupSampler; //Field offset: 0xC8
	private readonly ShadowSliceData[] m_CascadeSlices; //Field offset: 0xD0

	private static MainLightShadowCasterPass() { }

	public MainLightShadowCasterPass(RenderPassEvent evt) { }

	private void Clear() { }

	public void Dispose() { }

	private void InitPassData(ref PassData passData, UniversalRenderingData renderingData, UniversalCameraData cameraData, UniversalLightData lightData, UniversalShadowData shadowData) { }

	private void InitRendererLists(ref PassData passData, RenderGraph renderGraph) { }

	internal TextureHandle Render(RenderGraph graph, ContextContainer frameData) { }

	private void RenderMainLightCascadeShadowmap(RasterCommandBuffer cmd, ref PassData data) { }

	internal static void SetShadowParamsForEmptyShadowmap(RasterCommandBuffer rasterCommandBuffer) { }

	public bool Setup(ref RenderingData renderingData) { }

	public bool Setup(UniversalRenderingData renderingData, UniversalCameraData cameraData, UniversalLightData lightData, UniversalShadowData shadowData) { }

	private bool SetupForEmptyRendering(bool stripShadowsOffVariants, bool shadowsEnabled, Light light, UniversalCameraData cameraData, UniversalShadowData shadowData) { }

	private void SetupMainLightShadowReceiverConstants(RasterCommandBuffer cmd, ref VisibleLight shadowLight, UniversalShadowData shadowData) { }

	private void UpdateTextureDescriptorIfNeeded() { }

}

