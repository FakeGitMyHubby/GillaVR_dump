namespace UnityEngine.Rendering.Universal;

internal sealed class StencilCrossFadeRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<SSAOBlurPassData, RasterGraphContext> <>9__42_0; //Field offset: 0x8
		public static BaseRenderFunc<SSAOPassData, RasterGraphContext> <>9__43_0; //Field offset: 0x10
		public static BaseRenderFunc<SSAOFinalPassData, RasterGraphContext> <>9__43_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal void <RecordBlurStep>b__42_0(SSAOBlurPassData data, RasterGraphContext ctx) { }

		internal void <RecordRenderGraph>b__43_0(SSAOPassData data, RasterGraphContext ctx) { }

		internal void <RecordRenderGraph>b__43_1(SSAOFinalPassData data, RasterGraphContext ctx) { }

	}

	private class PassData
	{
		public TextureHandle depthTarget; //Field offset: 0x10
		public Material[] stencilDitherMaskSeedMaterials; //Field offset: 0x20

		public PassData() { }

	}

	private Material[] m_StencilDitherMaskSeedMaterials; //Field offset: 0x10
	private readonly int _StencilDitherPattern; //Field offset: 0x18
	private readonly int _StencilRefDitherMask; //Field offset: 0x1C
	private readonly int _StencilWriteDitherMask; //Field offset: 0x20
	private readonly ProfilingSampler m_ProfilingSampler; //Field offset: 0x28

	internal StencilCrossFadeRenderPass(Shader shader) { }

	public void Dispose() { }

	private static void ExecutePass(RasterCommandBuffer cmd, RTHandle depthTarget, Material[] stencilDitherMaskSeedMaterials) { }

	public void Render(RenderGraph renderGraph, ScriptableRenderContext context, in TextureHandle depthTarget) { }

}

