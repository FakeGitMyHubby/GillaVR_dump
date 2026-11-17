namespace UnityEngine.Rendering;

internal struct InstanceOcclusionEventDebugArray : IEnumerable<T>
{
	internal struct Info
	{
		public BatchCullingViewType viewType; //Field offset: 0x0
		public EntityId viewID; //Field offset: 0x8
		public int splitIndex; //Field offset: 0x10

	}

	internal struct Info
	{
		public EntityId viewID; //Field offset: 0x0
		public InstanceOcclusionEventType eventType; //Field offset: 0x8
		public int occluderVersion; //Field offset: 0xC
		public int subviewMask; //Field offset: 0x10
		public OcclusionTest occlusionTest; //Field offset: 0x14

		public bool HasVersion() { }

	}

	private const int InitialPassCount = null; //Field offset: 0x0
	private const int MaxPassCount = null; //Field offset: 0x0
	private GraphicsBuffer m_CounterBuffer; //Field offset: 0x0
	private UnsafeList<Info> m_PendingInfo; //Field offset: 0x8
	private NativeQueue<Request> m_Requests; //Field offset: 0x20
	private UnsafeList<Info> m_LatestInfo; //Field offset: 0x28
	private NativeArray<int> m_LatestCounters; //Field offset: 0x40
	private bool m_HasLatest; //Field offset: 0x50

	public GraphicsBuffer CounterBuffer
	{
		 get { } //Length: 8
	}

	public void Dispose() { }

	public GraphicsBuffer get_CounterBuffer() { }

	public void Init() { }

	public void MoveToDebugStatsAndClear(DebugRendererBatcherStats debugStats) { }

	public int TryAdd(EntityId viewID, InstanceOcclusionEventType eventType, int occluderVersion, int subviewMask, OcclusionTest occlusionTest) { }

}

