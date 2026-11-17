namespace UnityEngine.Rendering.RenderGraphModule;

internal class TexturePool
{

	public TexturePool() { }

	protected override string GetResourceName(in RTHandle res) { }

	protected override long GetResourceSize(in RTHandle res) { }

	protected override string GetResourceTypeName() { }

	protected override ulong GetSortIndex(RTHandle res) { }

	protected override void ReleaseInternalResource(RTHandle res) { }

}

