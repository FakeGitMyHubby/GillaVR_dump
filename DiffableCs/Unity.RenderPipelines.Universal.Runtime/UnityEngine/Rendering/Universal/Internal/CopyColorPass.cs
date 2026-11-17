namespace UnityEngine.Rendering.Universal.Internal;

public class CopyColorPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__12_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Render>b__12_0(PassData data, RasterGraphContext context) { }

	}

	private class PassData
	{
		internal TextureHandle source; //Field offset: 0x10
		internal TextureHandle destination; //Field offset: 0x20
		internal bool useProceduralBlit; //Field offset: 0x30
		internal Material samplingMaterial; //Field offset: 0x38
		internal Material copyColorMaterial; //Field offset: 0x40
		internal Downsampling downsamplingMethod; //Field offset: 0x48
		internal int sampleOffsetShaderHandle; //Field offset: 0x4C

		public PassData() { }

	}

	private static readonly string k_CopyColorPassName; //Field offset: 0x0
	private static readonly string k_DownsampleAndCopyPassName; //Field offset: 0x8
	private int m_SampleOffsetShaderHandle; //Field offset: 0x5C
	private Material m_SamplingMaterial; //Field offset: 0x60
	private Downsampling m_DownsamplingMethod; //Field offset: 0x68
	private Material m_CopyColorMaterial; //Field offset: 0x70

	private static CopyColorPass() { }

	public CopyColorPass(RenderPassEvent evt, Material samplingMaterial, Material copyColorMaterial = null, string customPassName = null) { }

	private void AddDownsampleAndCopyColorRenderPass(RenderGraph renderGraph, in TextureHandle destination, in TextureHandle source, bool useProceduralBlit, string passName) { }

	public static void ConfigureDescriptor(Downsampling downsamplingMethod, ref RenderTextureDescriptor descriptor, out FilterMode filterMode) { }

	internal static void ConfigureDescriptor(Downsampling downsamplingMethod, ref TextureDesc descriptor, out FilterMode filterMode) { }

	private static void ExecutePass(RasterCommandBuffer cmd, PassData passData, RTHandle source, bool useDrawProceduralBlit) { }

	internal TextureHandle Render(RenderGraph renderGraph, ContextContainer frameData, out TextureHandle destination, in TextureHandle source, Downsampling downsampling) { }

	private void RenderInternal(RenderGraph renderGraph, in TextureHandle destination, in TextureHandle source, bool useProceduralBlit) { }

	internal void RenderToExistingTexture(RenderGraph renderGraph, ContextContainer frameData, in TextureHandle destination, in TextureHandle source, Downsampling downsampling = null) { }

	[Obsolete("Use RTHandles for source and destination #from(2022.1) #breakingFrom(2023.1).", True)]
	public void Setup(RenderTargetIdentifier source, RenderTargetHandle destination, Downsampling downsampling) { }

	public void Setup(RTHandle source, RTHandle destination, Downsampling downsampling) { }

}

