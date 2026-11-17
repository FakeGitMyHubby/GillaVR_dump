namespace Fusion.Statistics;

public class FusionMemoryStatisticsSnapshot
{
	public const int BUCKET_COUNT = null; //Field offset: 0x0
	public FusionAllocatorMemorySnapshot ObjectAllocatorMemorySnapshot; //Field offset: 0x10
	public FusionAllocatorMemorySnapshot GeneralAllocatorMemorySnapshot; //Field offset: 0x48

	public FusionMemoryStatisticsSnapshot() { }

	internal void CollectData(Simulation simulation) { }

}

