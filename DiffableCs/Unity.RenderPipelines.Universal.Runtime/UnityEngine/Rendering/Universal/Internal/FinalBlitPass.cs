namespace UnityEngine.Rendering.Universal.Internal;

public class FinalBlitPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<RenderingLayersPassData, RasterGraphContext> <>9__2_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Render>b__2_0(RenderingLayersPassData data, RasterGraphContext context) { }

	}

	private struct BlitMaterialData
	{
		public Material material; //Field offset: 0x0
		public int nearestSamplerPass; //Field offset: 0x8
		public int bilinearSamplerPass; //Field offset: 0xC

	}

	private static class BlitPassNames
	{
		public const string NearestSampler = null; //Field offset: 0x0
		public const string BilinearSampler = null; //Field offset: 0x0

	}

	private enum BlitType : int
	{
		Core = null,
		HDR = null,
		Count = null,
	}

	private class PassData
	{
		internal TextureHandle source; //Field offset: 0x10
		internal TextureHandle destination; //Field offset: 0x20
		internal int sourceID; //Field offset: 0x30
		internal Vector4 hdrOutputLuminanceParams; //Field offset: 0x34
		internal bool requireSrgbConversion; //Field offset: 0x44
		internal bool enableAlphaOutput; //Field offset: 0x45
		internal BlitMaterialData blitMaterialData; //Field offset: 0x48
		internal UniversalCameraData cameraData; //Field offset: 0x58
		internal bool useFullScreenViewport; //Field offset: 0x60

		public PassData() { }

	}

	private BlitMaterialData[] m_BlitMaterialData; //Field offset: 0x60

	public FinalBlitPass(RenderPassEvent evt, Material blitMaterial, Material blitHDRMaterial) { }

	public void Dispose() { }

	private static void ExecutePass(RasterCommandBuffer cmd, PassData data, RTHandle source, RTHandle destination, UniversalCameraData cameraData, Vector4 scaleBias) { }

	private void InitPassData(UniversalCameraData cameraData, ref PassData passData, BlitType blitType, bool enableAlphaOutput, bool useFullScreenViewport) { }

	public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

	internal void Render(RenderGraph renderGraph, UniversalCameraData cameraData, UniversalResourceData resourceData, TextureHandle sourceTexture, bool useFullScreenViewport = null) { }

	[Obsolete("Use RTHandles for colorHandle. #from(2022.1) #breakingFrom(2023.1)", True)]
	public void Setup(RenderTextureDescriptor baseDescriptor, RenderTargetHandle colorHandle) { }

	public void Setup(RenderTextureDescriptor baseDescriptor, RTHandle colorHandle) { }

	private static void SetupHDROutput(ColorGamut hdrDisplayColorGamut, Material material, Operation hdrOperation, Vector4 hdrOutputParameters, bool rendersOverlayUI) { }

}

