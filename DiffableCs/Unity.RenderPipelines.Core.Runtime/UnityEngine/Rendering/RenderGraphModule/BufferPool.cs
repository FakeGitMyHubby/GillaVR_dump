namespace UnityEngine.Rendering.RenderGraphModule;

internal class BufferPool
{

	public BufferPool() { }

	protected override string GetResourceName(in GraphicsBuffer res) { }

	protected override long GetResourceSize(in GraphicsBuffer res) { }

	protected override string GetResourceTypeName() { }

	protected override ulong GetSortIndex(GraphicsBuffer res) { }

	protected override void ReleaseInternalResource(GraphicsBuffer res) { }

}

