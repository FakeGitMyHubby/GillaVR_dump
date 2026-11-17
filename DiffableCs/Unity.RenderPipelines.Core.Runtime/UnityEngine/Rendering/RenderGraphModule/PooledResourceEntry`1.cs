namespace UnityEngine.Rendering.RenderGraphModule;

[IsReadOnly]
internal struct PooledResourceEntry`1
{
	public readonly Type resource; //Field offset: 0x0
	public readonly int frameIndex; //Field offset: 0x0
	public readonly int executionCount; //Field offset: 0x0

	public PooledResourceEntry`1(Type resource, int frameIndex, int executionCount) { }

}

