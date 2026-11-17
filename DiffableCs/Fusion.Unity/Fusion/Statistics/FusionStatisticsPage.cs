namespace Fusion.Statistics;

public abstract class FusionStatisticsPage : MonoBehaviour
{
	[CompilerGenerated]
	private FusionStatisticsManager <StatisticsManager>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private FusionStatistics <Statistics>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private NetworkRunner <Runner>k__BackingField; //Field offset: 0x30

	public abstract string PageName
	{
		 get { } //Length: 0
	}

	public NetworkRunner Runner
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public FusionStatistics Statistics
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public FusionStatisticsManager StatisticsManager
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	protected FusionStatisticsPage() { }

	public abstract void AfterFusionUpdate() { }

	public virtual void Close() { }

	public abstract string get_PageName() { }

	[CompilerGenerated]
	public NetworkRunner get_Runner() { }

	[CompilerGenerated]
	public FusionStatistics get_Statistics() { }

	[CompilerGenerated]
	public FusionStatisticsManager get_StatisticsManager() { }

	public abstract void Init() { }

	public virtual void Open() { }

	public abstract void Render() { }

	[CompilerGenerated]
	private void set_Runner(NetworkRunner value) { }

	[CompilerGenerated]
	private void set_Statistics(FusionStatistics value) { }

	[CompilerGenerated]
	private void set_StatisticsManager(FusionStatisticsManager value) { }

	internal void SetupPage(NetworkRunner runner, FusionStatisticsManager statisticsManager, FusionStatistics statistics) { }

}

