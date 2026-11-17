namespace UnityEngine.Rendering.RenderGraphModule;

[DebuggerDisplay("Resource ({GetType().Name}:{GetName()})")]
internal abstract class RenderGraphResource`2 : IRenderGraphResource
{
	public DescType desc; //Field offset: 0x0
	public bool validDesc; //Field offset: 0x0
	public ResType graphicsResource; //Field offset: 0x0
	protected RenderGraphResourcePool<ResType> m_Pool; //Field offset: 0x0

	protected RenderGraphResource`2() { }

	public override void CreatePooledGraphicsResource(int frameIndex, int executionCount) { }

	public override bool IsCreated() { }

	public override void ReleaseGraphicsResource() { }

	public override void ReleasePooledGraphicsResource(int frameIndex, int executionCount) { }

	public override void Reset(IRenderGraphResourcePool pool = null) { }

}

