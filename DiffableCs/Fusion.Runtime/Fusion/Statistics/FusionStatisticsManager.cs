namespace Fusion.Statistics;

public class FusionStatisticsManager
{
	private readonly FusionMemoryStatisticsSnapshot _memorySnapshot; //Field offset: 0x10
	private HashSet<NetworkId> _monitoredIds; //Field offset: 0x18
	private FusionStatisticsSnapshot _currentSimulationSnapshot; //Field offset: 0x20
	private FusionStatisticsSnapshot _previousSimulationSnapshot; //Field offset: 0x28
	private NetworkObjectStatisticsSnapshot _previousObjectSnapshot; //Field offset: 0x30
	private NetworkObjectStatisticsSnapshot _currentObjectSnapshot; //Field offset: 0x38
	private Simulation _simulation; //Field offset: 0x40

	public LagCompensationStatisticsSnapshot LagCompensationSnapshot
	{
		 get { } //Length: 60
	}

	public FusionMemoryStatisticsSnapshot MemorySnapshot
	{
		 get { } //Length: 40
	}

	public NetworkObjectStatisticsSnapshot ObjectSnapshot
	{
		 get { } //Length: 8
	}

	public FusionStatisticsSnapshot SimulationSnapshot
	{
		 get { } //Length: 8
	}

	internal FusionStatisticsManager(Simulation simulation) { }

	[Conditional("DEBUG")]
	internal void AddObjectStat(NetworkId id, FusionObjectStatType statType, float value) { }

	[Conditional("DEBUG")]
	internal void AddStat(FusionStatType statType, float value) { }

	[Conditional("DEBUG")]
	private void CollectAllocatorBucketsMemorySnapshot() { }

	public LagCompensationStatisticsSnapshot get_LagCompensationSnapshot() { }

	public FusionMemoryStatisticsSnapshot get_MemorySnapshot() { }

	public NetworkObjectStatisticsSnapshot get_ObjectSnapshot() { }

	public FusionStatisticsSnapshot get_SimulationSnapshot() { }

	public bool IsObjectMonitored(NetworkId id) { }

	[Conditional("DEBUG")]
	public void MonitorNetworkObject(NetworkId id) { }

	[Conditional("DEBUG")]
	internal void SetObjectStat(NetworkId id, FusionObjectStatType statType, float value) { }

	[Conditional("DEBUG")]
	internal void SetStat(FusionStatType statType, float value) { }

	[Conditional("DEBUG")]
	public void StopMonitorNetworkObject(NetworkId id) { }

	[Conditional("DEBUG")]
	internal void SwapSnapshots() { }

}

