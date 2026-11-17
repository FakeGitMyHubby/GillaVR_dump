namespace UnityEngine.Rendering.Universal;

internal class CapturePass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ShadowResolutionRequest, ShadowResolutionRequest, int> <>9__24_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <CreateCompareShadowResolutionRequesPredicate>b__24_0(ShadowResolutionRequest curr, ShadowResolutionRequest other) { }

	}

	private class UnsafePassData
	{
		internal TextureHandle source; //Field offset: 0x10
		public IEnumerator<Action<RenderTargetIdentifier, CommandBuffer>> captureActions; //Field offset: 0x20

		public UnsafePassData() { }

	}


	public CapturePass(RenderPassEvent evt) { }

	public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

}

