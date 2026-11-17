namespace UnityEngine.ProBuilder;

internal class URPSelectionPickerPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Face, int> <>9__3_0; //Field offset: 0x8
		public static Func<Face, int> <>9__7_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal int <ApplySmoothingGroups>b__7_0(Face x) { }

		internal int <GetUnusedSmoothingGroup>b__3_0(Face x) { }

	}

	private class PassData
	{
		public RendererListHandle rendererListHandle; //Field offset: 0x10

		public PassData() { }

	}

	private List<ShaderTagId> m_ShaderTagIdList; //Field offset: 0x60

	public URPSelectionPickerPass(LayerMask layerMask) { }

	private static void ExecutePass(PassData data, RasterGraphContext context) { }

	private void InitRendererLists(ContextContainer frameData, ref PassData passData, RenderGraph renderGraph) { }

	public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

}

