namespace UnityEngine.Rendering;

internal struct InstanceCullerSplitDebugArray : List<DropdownItem>
{
	private enum CrossFadeType : int
	{
		kDisabled = null,
		kCrossFadeOut = null,
		kCrossFadeIn = null,
		kVisible = null,
	}

	private const int MaxSplitCount = null; //Field offset: 0x0
	private NativeList<Info> m_Info; //Field offset: 0x0
	private NativeArray<int> m_Counters; //Field offset: 0x8
	private NativeQueue<JobHandle> m_CounterSync; //Field offset: 0x18

	public NativeArray<int> Counters
	{
		 get { } //Length: 12
	}

	public void AddSync(int baseIndex, JobHandle jobHandle) { }

	public void Dispose() { }

	public NativeArray<int> get_Counters() { }

	public void Init() { }

	public void MoveToDebugStatsAndClear(DebugRendererBatcherStats debugStats) { }

	public int TryAddSplits(BatchCullingViewType viewType, EntityId viewID, int splitCount) { }

}

