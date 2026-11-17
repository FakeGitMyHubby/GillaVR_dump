namespace UnityEngine.Rendering.Universal;

internal class ProbeVolumeDebugPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<UpdateCameraResolutionPassData, UnsafeGraphContext> <>9__7_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <UpdateCameraResolution>b__7_0(UpdateCameraResolutionPassData data, UnsafeGraphContext ctx) { }

	}

	private class WriteApvData
	{
		public ComputeShader computeShader; //Field offset: 0x10
		public BufferHandle resultBuffer; //Field offset: 0x18
		public Vector2 clickCoordinates; //Field offset: 0x24
		public TextureHandle depthBuffer; //Field offset: 0x2C
		public TextureHandle normalBuffer; //Field offset: 0x3C

		public WriteApvData() { }

	}

	private ComputeShader m_ComputeShader; //Field offset: 0x60

	public ProbeVolumeDebugPass(RenderPassEvent evt, ComputeShader computeShader) { }

	internal void Render(RenderGraph renderGraph, ContextContainer frameData, in TextureHandle depthPyramidBuffer, in TextureHandle normalBuffer) { }

}

