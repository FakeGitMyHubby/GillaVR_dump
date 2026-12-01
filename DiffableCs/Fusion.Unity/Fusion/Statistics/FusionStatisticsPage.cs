namespace Fusion.Statistics;

public abstract class FusionStatisticsPage : MonoBehaviour
{
	private FusionStatisticsManager <StatisticsManager>k__BackingField; //Field offset: 0x20
	private FusionStatistics <Statistics>k__BackingField; //Field offset: 0x28
	private NetworkRunner <Runner>k__BackingField; //Field offset: 0x30

	public abstract string PageName
	{
		 get { } //Length: 0
	}

	public NetworkRunner Runner
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public FusionStatistics Statistics
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public FusionStatisticsManager StatisticsManager
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	protected FusionStatisticsPage() { }

	public abstract void AfterFusionUpdate() { }

	public virtual void Close() { }

	public abstract string get_PageName() { }

	public NetworkRunner get_Runner() { }

	public FusionStatistics get_Statistics() { }

	public FusionStatisticsManager get_StatisticsManager() { }

	public abstract void Init() { }

	public virtual void Open() { }

	public abstract void Render() { }

	private void set_Runner(NetworkRunner value) { }

	private void set_Statistics(FusionStatistics value) { }

	private void set_StatisticsManager(FusionStatisticsManager value) { }

	internal void SetupPage(NetworkRunner runner, FusionStatisticsManager statisticsManager, FusionStatistics statistics) { }

}

