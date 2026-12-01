namespace UnityEngine.Rendering.RenderGraphModule;

internal abstract class BaseRenderGraphPass`2 : RenderGraphPass
{
	internal T data; //Field offset: 0x0
	internal BaseRenderFunc<T, T> renderFunc; //Field offset: 0x0

	protected BaseRenderGraphPass`2() { }

	public override int GetRenderFuncHash() { }

	public override bool HasRenderFunc() { }

	public void Initialize(int passIndex, T passData, string passName, RenderGraphPassType passType, ProfilingSampler sampler) { }

	public override void Release(RenderGraphObjectPool pool) { }

}

