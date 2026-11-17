namespace UnityEngine.Rendering.Universal;

public class XROcclusionMeshPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_0
	{
		public XRDepthMotionPass <>4__this; //Field offset: 0x10
		public PassData passData; //Field offset: 0x18

		public <>c__DisplayClass24_0() { }

		internal void <Render>b__0(PassData data, RasterGraphContext context) { }

	}

	private class PassData
	{
		internal XRPass xr; //Field offset: 0x10
		internal bool isActiveTargetBackBuffer; //Field offset: 0x18
		internal bool shouldYFlip; //Field offset: 0x19
		internal TextureHandle cameraColorAttachment; //Field offset: 0x1C

		public PassData() { }

	}


	public XROcclusionMeshPass(RenderPassEvent evt) { }

	private static void ExecutePass(RasterCommandBuffer cmd, PassData data) { }

	internal void Render(RenderGraph renderGraph, ContextContainer frameData, in TextureHandle cameraColorAttachment, in TextureHandle cameraDepthAttachment) { }

}

