namespace UnityEngine.Rendering.RenderGraphModule;

[DebuggerDisplay("RenderPass: {name} (Index:{index} Async:{enableAsyncCompute})")]
internal abstract class BaseRenderGraphPass`2 : RenderGraphPass
{
	internal PassData data; //Field offset: 0x0
	internal BaseRenderFunc<PassData, TRenderGraphContext> renderFunc; //Field offset: 0x0

	protected BaseRenderGraphPass`2() { }

	public override int GetRenderFuncHash() { }

	public override bool HasRenderFunc() { }

	public void Initialize(int passIndex, PassData passData, string passName, RenderGraphPassType passType, ProfilingSampler sampler) { }

	public override void Release(RenderGraphObjectPool pool) { }

}

