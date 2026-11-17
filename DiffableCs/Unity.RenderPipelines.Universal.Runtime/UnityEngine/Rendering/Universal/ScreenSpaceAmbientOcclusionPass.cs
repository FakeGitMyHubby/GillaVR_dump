namespace UnityEngine.Rendering.Universal;

internal class ScreenSpaceAmbientOcclusionPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__32_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <RecordRenderGraph>b__32_0(PassData data, RasterGraphContext rgContext) { }

	}

	private enum BlurTypes : int
	{
		Bilateral = null,
		Gaussian = null,
		Kawase = null,
	}

	private enum ShaderPasses : int
	{
		AmbientOcclusion = null,
		BilateralBlurHorizontal = null,
		BilateralBlurVertical = null,
		BilateralBlurFinal = null,
		BilateralAfterOpaque = null,
		GaussianBlurHorizontal = null,
		GaussianBlurVertical = null,
		GaussianAfterOpaque = null,
		KawaseBlur = null,
		KawaseAfterOpaque = null,
	}

	private class SSAOBlurPassData
	{
		internal TextureHandle srcTexture; //Field offset: 0x10
		internal TextureHandle dstTexture; //Field offset: 0x20
		internal MaterialPropertyBlock materialPropertyBlock; //Field offset: 0x30
		internal Material material; //Field offset: 0x38
		internal UniversalCameraData cameraData; //Field offset: 0x40
		internal int pass; //Field offset: 0x48
		internal BlurQualityOptions BlurQuality; //Field offset: 0x4C
		internal bool afterOpaque; //Field offset: 0x50

		public SSAOBlurPassData() { }

	}

	private class SSAOFinalPassData
	{
		internal float directLightingStrength; //Field offset: 0x10

		public SSAOFinalPassData() { }

	}

	[IsReadOnly]
	private struct SSAOMaterialParams
	{
		internal readonly bool orthographicCamera; //Field offset: 0x0
		internal readonly bool aoBlueNoise; //Field offset: 0x1
		internal readonly bool aoInterleavedGradient; //Field offset: 0x2
		internal readonly bool sampleCountHigh; //Field offset: 0x3
		internal readonly bool sampleCountMedium; //Field offset: 0x4
		internal readonly bool sampleCountLow; //Field offset: 0x5
		internal readonly bool sourceDepthNormals; //Field offset: 0x6
		internal readonly bool sourceDepthHigh; //Field offset: 0x7
		internal readonly bool sourceDepthMedium; //Field offset: 0x8
		internal readonly bool sourceDepthLow; //Field offset: 0x9
		internal readonly Vector4 ssaoParams; //Field offset: 0xC

		internal SSAOMaterialParams(ScreenSpaceAmbientOcclusionSettings settings, bool isOrthographic) { }

		internal bool Equals(in SSAOMaterialParams other) { }

	}

	private class SSAOPassData
	{
		internal bool afterOpaque; //Field offset: 0x10
		internal BlurQualityOptions BlurQuality; //Field offset: 0x14
		internal MaterialPropertyBlock materialPropertyBlock; //Field offset: 0x18
		internal Material material; //Field offset: 0x20
		internal float directLightingStrength; //Field offset: 0x28
		internal TextureHandle AOTexture; //Field offset: 0x2C
		internal TextureHandle finalTexture; //Field offset: 0x3C
		internal TextureHandle blurTexture; //Field offset: 0x4C
		internal TextureHandle cameraNormalsTexture; //Field offset: 0x5C
		internal UniversalCameraData cameraData; //Field offset: 0x70

		public SSAOPassData() { }

	}

	private const string k_AmbientOcclusionParamName = null; //Field offset: 0x0
	internal static readonly int s_AmbientOcclusionParamID; //Field offset: 0x0
	private const string k_SSAOTextureName = null; //Field offset: 0x0
	private static readonly int s_SSAOParamsID; //Field offset: 0x4
	private static readonly int s_SSAOBlueNoiseParamsID; //Field offset: 0x8
	private static readonly int s_BlueNoiseTextureID; //Field offset: 0xC
	private static readonly int s_SSAOFinalTextureID; //Field offset: 0x10
	private static readonly int s_CameraViewXExtentID; //Field offset: 0x14
	private static readonly int s_CameraViewYExtentID; //Field offset: 0x18
	private static readonly int s_CameraViewZExtentID; //Field offset: 0x1C
	private static readonly int s_ProjectionParams2ID; //Field offset: 0x20
	private static readonly int s_CameraViewProjectionsID; //Field offset: 0x24
	private static readonly int s_CameraViewTopLeftCornerID; //Field offset: 0x28
	private static readonly int s_CameraNormalsTextureID; //Field offset: 0x2C
	private static readonly int _BlitScaleBias; //Field offset: 0x30
	private static readonly int _BlitTexture; //Field offset: 0x34
	private readonly bool m_SupportsR8RenderTextureFormat; //Field offset: 0x5C
	private int m_BlueNoiseTextureIndex; //Field offset: 0x60
	private Material m_Material; //Field offset: 0x68
	private Texture2D[] m_BlueNoiseTextures; //Field offset: 0x70
	private Vector4[] m_CameraTopLeftCorner; //Field offset: 0x78
	private Vector4[] m_CameraXExtent; //Field offset: 0x80
	private Vector4[] m_CameraYExtent; //Field offset: 0x88
	private Vector4[] m_CameraZExtent; //Field offset: 0x90
	private BlurTypes m_BlurType; //Field offset: 0x98
	private Matrix4x4[] m_CameraViewProjections; //Field offset: 0xA0
	private ProfilingSampler m_ProfilingSampler; //Field offset: 0xA8
	private RenderTextureDescriptor m_AOPassDescriptor; //Field offset: 0xB0
	private ScreenSpaceAmbientOcclusionSettings m_CurrentSettings; //Field offset: 0xE8
	private SSAOMaterialParams m_SSAOParamsPrev; //Field offset: 0xF0

	private static ScreenSpaceAmbientOcclusionPass() { }

	internal ScreenSpaceAmbientOcclusionPass() { }

	private static Vector4 ComputeScaleBias(in TextureHandle source, bool yFlip) { }

	private void CreateRenderTextureHandles(RenderGraph renderGraph, UniversalResourceData resourceData, UniversalCameraData cameraData, out TextureHandle aoTexture, out TextureHandle blurTexture, out TextureHandle finalTexture) { }

	public void Dispose() { }

	private void InitSSAOBlurPassData(SSAOBlurPassData data) { }

	private void InitSSAOPassData(SSAOPassData data) { }

	public override void OnCameraCleanup(CommandBuffer cmd) { }

	private void RecordBlurStep(RenderGraph renderGraph, UniversalCameraData cameraData, string blurPassName, in TextureHandle src, in TextureHandle dst, int pass, bool isLastPass) { }

	public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

	internal bool Setup(ScreenSpaceAmbientOcclusionSettings featureSettings, DepthSource depthSource, Material material, Texture2D[] blueNoiseTextures) { }

	private void SetupKeywordsAndParameters(ref ScreenSpaceAmbientOcclusionSettings settings, ref UniversalCameraData cameraData) { }

}

