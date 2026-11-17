namespace UnityEngine.Rendering.Universal;

internal sealed class LensFlareDataDrivenPostProcessPass : PostProcessPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PostProcessingFinalFSRScalePassData, RasterGraphContext> <>9__8_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <RecordRenderGraph>b__8_0(PostProcessingFinalFSRScalePassData data, RasterGraphContext context) { }

	}

	private class LensFlarePassData
	{
		internal TextureHandle destinationTexture; //Field offset: 0x10
		internal UniversalCameraData cameraData; //Field offset: 0x20
		internal Material material; //Field offset: 0x28
		internal Rect viewport; //Field offset: 0x30
		internal float paniniDistance; //Field offset: 0x40
		internal float paniniCropToFit; //Field offset: 0x44
		internal float width; //Field offset: 0x48
		internal float height; //Field offset: 0x4C
		internal bool usePanini; //Field offset: 0x50

		public LensFlarePassData() { }

	}

	private const string k_passNameOcclusion = null; //Field offset: 0x0
	private Material m_Material; //Field offset: 0x68
	private bool m_IsValid; //Field offset: 0x70
	private ProfilingSampler m_ProfilingSamplerOcclusion; //Field offset: 0x78

	public LensFlareDataDrivenPostProcessPass(Shader shader) { }

	public override void Dispose() { }

	public static float GetLensFlareLightAttenuation(Light light, Camera cam, Vector3 wo) { }

	private void LensFlareDataDrivenComputeOcclusion(RenderGraph renderGraph, UniversalResourceData resourceData, UniversalCameraData cameraData, in TextureDesc dstDesc, PaniniProjection paniniProjection) { }

	public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

	private void RenderLensFlareDataDriven(RenderGraph renderGraph, UniversalResourceData resourceData, UniversalCameraData cameraData, in TextureHandle destination, in TextureDesc srcDesc, PaniniProjection paniniProjection) { }

}

