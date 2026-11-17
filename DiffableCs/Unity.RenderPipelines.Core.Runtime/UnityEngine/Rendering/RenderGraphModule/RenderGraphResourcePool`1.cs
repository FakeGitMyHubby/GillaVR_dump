namespace UnityEngine.Rendering.RenderGraphModule;

internal abstract class RenderGraphResourcePool`1 : IRenderGraphResourcePool
{
	private const int kStaleResourceLifetime = null; //Field offset: 0x0
	private static List<ulong> s_ToRemoveList; //Field offset: 0x0
	protected Dictionary<int, SortedList<ulong, PooledResourceEntry<Type>>> m_ResourcePool; //Field offset: 0x0
	private List<ValueTuple<int, Type>> m_FrameAllocatedResources; //Field offset: 0x0

	private static RenderGraphResourcePool`1() { }

	protected RenderGraphResourcePool`1() { }

	public override void CheckFrameAllocation(bool onException, int frameIndex) { }

	public override void Cleanup() { }

	public float GetMemorySizeInMB() { }

	public int GetNumResourcesAvailable() { }

	protected abstract string GetResourceName(in Type res) { }

	protected abstract long GetResourceSize(in Type res) { }

	protected abstract string GetResourceTypeName() { }

	protected abstract ulong GetSortIndex(Type res) { }

	public override void PurgeUnusedResources(int currentFrameIndex) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public void RegisterFrameAllocation(int hash, Type value) { }

	protected abstract void ReleaseInternalResource(Type res) { }

	public void ReleaseResource(int hash, Type resource, int currentFrameIndex, int currentExecutionCount) { }

	public bool TryGetResource(int hashCode, out Type resource, int currentFrameIndex, int currentExecutionCount) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public void UnregisterFrameAllocation(int hash, Type value) { }

}

