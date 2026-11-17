namespace UnityEngine.Rendering.Universal;

internal sealed class ScalingSetupPostProcessPass : PostProcessPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PaniniProjectionPassData, RasterGraphContext> <>9__6_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <RecordRenderGraph>b__6_0(PaniniProjectionPassData data, RasterGraphContext context) { }

	}

	private class PostProcessingFinalSetupPassData
	{
		internal TextureHandle destinationTexture; //Field offset: 0x10
		internal TextureHandle sourceTexture; //Field offset: 0x20
		internal Material material; //Field offset: 0x30
		internal UniversalCameraData cameraData; //Field offset: 0x38
		internal Tonemapping tonemapping; //Field offset: 0x40
		internal Operation hdrOperations; //Field offset: 0x48

		public PostProcessingFinalSetupPassData() { }

	}

	public static class ShaderConstants
	{
		public static readonly int _SourceSize; //Field offset: 0x0

		private static ShaderConstants() { }

	}

	public const string k_TargetName = null; //Field offset: 0x0
	private Material m_Material; //Field offset: 0x68
	private bool m_IsValid; //Field offset: 0x70
	private Operation m_HdrOperations; //Field offset: 0x74

	public ScalingSetupPostProcessPass(Shader shader) { }

	public override void Dispose() { }

	public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

	public void Setup(Operation hdrOperations) { }

}

