namespace UnityEngine.Rendering.Universal;

internal class InvokeOnRenderObjectCallbackPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassDataCIExy, UnsafeGraphContext> <>9__12_0; //Field offset: 0x8
		public static BaseRenderFunc<PassDataDebugView, RasterGraphContext> <>9__12_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <RenderHDRDebug>b__12_0(PassDataCIExy data, UnsafeGraphContext context) { }

		internal void <RenderHDRDebug>b__12_1(PassDataDebugView data, RasterGraphContext context) { }

	}

	private class PassData
	{
		internal TextureHandle colorTarget; //Field offset: 0x10
		internal TextureHandle depthTarget; //Field offset: 0x20

		public PassData() { }

	}


	public InvokeOnRenderObjectCallbackPass(RenderPassEvent evt) { }

	internal void Render(RenderGraph renderGraph, in TextureHandle colorTarget, in TextureHandle depthTarget) { }

}

