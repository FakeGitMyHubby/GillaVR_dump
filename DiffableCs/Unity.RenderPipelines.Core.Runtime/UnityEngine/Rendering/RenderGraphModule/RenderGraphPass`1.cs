namespace UnityEngine.Rendering.RenderGraphModule;

[DebuggerDisplay("RenderPass: {name} (Index:{index} Async:{enableAsyncCompute})")]
[Obsolete("RenderGraphPass is deprecated, use RasterRenderGraphPass/ComputeRenderGraphPass/UnsafeRenderGraphPass instead.")]
internal sealed class RenderGraphPass`1
{
	internal static RenderGraphContext c; //Field offset: 0x0

	private static RenderGraphPass`1() { }

	public RenderGraphPass`1() { }

	public override void Execute(InternalRenderGraphContext renderGraphContext) { }

	public override void Release(RenderGraphObjectPool pool) { }

}

