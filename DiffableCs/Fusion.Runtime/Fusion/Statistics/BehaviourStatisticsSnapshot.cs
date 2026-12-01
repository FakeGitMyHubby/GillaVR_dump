namespace Fusion.Statistics;

public class BehaviourStatisticsSnapshot
{
	private int <FixedUpdateNetworkExecutionCount>k__BackingField; //Field offset: 0x10
	private int <RenderExecutionCount>k__BackingField; //Field offset: 0x14
	private double <FixedUpdateNetworkExecutionTime>k__BackingField; //Field offset: 0x18
	private double <RenderExecutionTime>k__BackingField; //Field offset: 0x20

	public int FixedUpdateNetworkExecutionCount
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public double FixedUpdateNetworkExecutionTime
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public int RenderExecutionCount
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public double RenderExecutionTime
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public BehaviourStatisticsSnapshot() { }

	internal void AccumulateFixedUpdateNetworkExecutionCount(int count) { }

	internal void AccumulateFixedUpdateNetworkExecutionTime(double time) { }

	internal void AccumulateRenderExecutionCount(int count) { }

	internal void AccumulateRenderExecutionTime(double time) { }

	internal void ClearSnapshot() { }

	internal void CopyFromSnapshot(BehaviourStatisticsSnapshot snapshot) { }

	public int get_FixedUpdateNetworkExecutionCount() { }

	public double get_FixedUpdateNetworkExecutionTime() { }

	public int get_RenderExecutionCount() { }

	public double get_RenderExecutionTime() { }

	private void set_FixedUpdateNetworkExecutionCount(int value) { }

	private void set_FixedUpdateNetworkExecutionTime(double value) { }

	private void set_RenderExecutionCount(int value) { }

	private void set_RenderExecutionTime(double value) { }

}

