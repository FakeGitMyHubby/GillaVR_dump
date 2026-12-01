namespace UnityEngine.Rendering.RenderGraphModule;

internal abstract class RenderGraphResourcePool`1 : IRenderGraphResourcePool
{
	private const int kStaleResourceLifetime = null; //Field offset: 0x0
	private static List<ulong> s_ToRemoveList; //Field offset: 0x0
	protected Dictionary<int, SortedList<ulong, PooledResourceEntry<PassData>>> m_ResourcePool; //Field offset: 0x0
	private List<ValueTuple<int, PassData>> m_FrameAllocatedResources; //Field offset: 0x0

	private static RenderGraphResourcePool`1() { }

	protected RenderGraphResourcePool`1() { }

	public override void CheckFrameAllocation(bool onException, int frameIndex) { }

	public override void Cleanup() { }

	public float GetMemorySizeInMB() { }

	public int GetNumResourcesAvailable() { }

	protected abstract string GetResourceName(in PassData res) { }

	protected abstract long GetResourceSize(in PassData res) { }

	protected abstract string GetResourceTypeName() { }

	protected abstract ulong GetSortIndex(PassData res) { }

	public override void PurgeUnusedResources(int currentFrameIndex) { }

	public void RegisterFrameAllocation(int hash, PassData value) { }

	protected abstract void ReleaseInternalResource(PassData res) { }

	public void ReleaseResource(int hash, PassData resource, int currentFrameIndex, int currentExecutionCount) { }

	public bool TryGetResource(int hashCode, out PassData resource, int currentFrameIndex, int currentExecutionCount) { }

	public void UnregisterFrameAllocation(int hash, PassData value) { }

}

