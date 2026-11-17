namespace UnityEngine.Rendering.Universal;

internal sealed class StopNanPostProcessPass : PostProcessPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<SMAASetupPassData, RasterGraphContext> <>9__14_0; //Field offset: 0x8
		public static BaseRenderFunc<SMAAPassData, RasterGraphContext> <>9__14_1; //Field offset: 0x10
		public static BaseRenderFunc<SMAAPassData, RasterGraphContext> <>9__14_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal void <RecordRenderGraph>b__14_0(SMAASetupPassData data, RasterGraphContext context) { }

		internal void <RecordRenderGraph>b__14_1(SMAAPassData data, RasterGraphContext context) { }

		internal void <RecordRenderGraph>b__14_2(SMAAPassData data, RasterGraphContext context) { }

	}

	public static class ShaderConstants
	{

	}

	private class StopNaNsPassData
	{
		internal TextureHandle sourceTexture; //Field offset: 0x10
		internal Material stopNaN; //Field offset: 0x20

		public StopNaNsPassData() { }

	}

	public const string k_TargetName = null; //Field offset: 0x0
	private Material m_Material; //Field offset: 0x68
	private bool m_IsValid; //Field offset: 0x70

	public StopNanPostProcessPass(Shader shader) { }

	public override void Dispose() { }

	public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

}

