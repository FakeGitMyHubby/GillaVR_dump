namespace UnityEngine.Rendering.Universal;

internal static class RenderGraphUtils
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<CopyToDebugTexturePassData, RasterGraphContext> <>9__129_0; //Field offset: 0x8
		public static Predicate<ScriptableRenderPass> <>9__187_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <BlitEmptyTexture>b__129_0(CopyToDebugTexturePassData data, RasterGraphContext context) { }

		internal bool <OnAfterRendering>b__187_0(ScriptableRenderPass x) { }

	}

	private class PassData
	{
		internal TextureHandle texture; //Field offset: 0x10
		internal int nameID; //Field offset: 0x20

		public PassData() { }

	}

	private static ProfilingSampler s_SetGlobalTextureProfilingSampler; //Field offset: 0x0
	internal const int GBufferSize = null; //Field offset: 0x0
	internal const int DBufferSize = null; //Field offset: 0x0
	internal const int LightTextureSize = null; //Field offset: 0x0

	private static RenderGraphUtils() { }

	public static void SetGlobalTexture(RenderGraph graph, int nameId, TextureHandle handle, string passName = null, string file = null, int line = null) { }

	internal static void UseDBufferIfValid(IRasterRenderGraphBuilder builder, UniversalResourceData resourceData) { }

}

