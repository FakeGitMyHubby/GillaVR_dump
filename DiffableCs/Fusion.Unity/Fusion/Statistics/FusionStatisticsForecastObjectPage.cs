namespace Fusion.Statistics;

public class FusionStatisticsForecastObjectPage : FusionStatisticsPage
{
	public enum Side : int
	{
		Right = null,
		Left = null,
	}

	[Header("References")]
	[SerializeField]
	private FusionStatisticsForecastObjectStats _prefabNOStats; //Field offset: 0x38
	[SerializeField]
	private MultipleOptionsPanel _multipleOptionsPrefab; //Field offset: 0x40
	[SerializeField]
	private Transform _content; //Field offset: 0x48
	private MultipleOptionsPanel _NoOptionsInstance; //Field offset: 0x50
	private List<FusionStatisticsForecastObjectStats> _forecastedObjectStats; //Field offset: 0x58

	public override string PageName
	{
		 get { } //Length: 64
	}

	public FusionStatisticsForecastObjectPage() { }

	[CompilerGenerated]
	private void <SearchAllNetworkObjects>b__9_2(NetworkTransform nt) { }

	public override void AfterFusionUpdate() { }

	public override string get_PageName() { }

	public override void Init() { }

	public void MonitorObject(NetworkTransform nt) { }

	public void RemoveMonitoredNetworkObject(FusionStatisticsForecastObjectStats stats) { }

	public override void Render() { }

	public void SearchAllNetworkObjects() { }

}

