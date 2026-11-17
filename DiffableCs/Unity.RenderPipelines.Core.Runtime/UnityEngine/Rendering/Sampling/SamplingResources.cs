namespace UnityEngine.Rendering.Sampling;

internal sealed class SamplingResources : T9
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<ConversionPassData, ComputeGraphContext> <>9__9_0; //Field offset: 0x8
		public static BaseRenderFunc<VisualizationPassData, RasterGraphContext> <>9__10_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <ColorMaskTextureToShadingRateImage>b__9_0(ConversionPassData innerPassData, ComputeGraphContext context) { }

		internal void <ShadingRateImageToColorMaskTexture>b__10_0(VisualizationPassData innerPassData, RasterGraphContext context) { }

	}

	internal static readonly uint[] sobolMatrices; //Field offset: 0x0
	private Texture2D m_SobolScramblingTile; //Field offset: 0x10
	private Texture2D m_SobolRankingTile; //Field offset: 0x18
	private Texture2D m_SobolOwenScrambled256Samples; //Field offset: 0x20
	private GraphicsBuffer m_SobolBuffer; //Field offset: 0x28

	private static SamplingResources() { }

	public SamplingResources() { }

	public static void Bind(CommandBuffer cmd, SamplingResources resources) { }

	public void Dispose() { }

}

