namespace UnityEngine.Rendering.Universal.Internal;

internal class DeferredPass : ScriptableRenderPass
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
		internal UniversalCameraData cameraData; //Field offset: 0x10
		internal UniversalLightData lightData; //Field offset: 0x18
		internal UniversalShadowData shadowData; //Field offset: 0x20
		internal TextureHandle[] gbuffer; //Field offset: 0x28
		internal DeferredLights deferredLights; //Field offset: 0x30

		public PassData() { }

	}

	private DeferredLights m_DeferredLights; //Field offset: 0x60

	public DeferredPass(RenderPassEvent evt, DeferredLights deferredLights) { }

	public override void OnCameraCleanup(CommandBuffer cmd) { }

	public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

}

