namespace Fusion.Statistics;

public class FusionStatisticsNetworkObjectPage : FusionStatisticsPage
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_0
	{
		public FusionStatisticsForecastObjectPage objectPage; //Field offset: 0x10
		public FusionStatisticsForecastObjectStats <>4__this; //Field offset: 0x18

		public <>c__DisplayClass24_0() { }

		internal void <Setup>b__0() { }

	}

	[Header("References")]
	[SerializeField]
	private FusionStatisticsNetworkObjectStats _prefabNOStats; //Field offset: 0x38
	[SerializeField]
	private MultipleOptionsPanel _multipleOptionsPrefab; //Field offset: 0x40
	[SerializeField]
	private Transform _content; //Field offset: 0x48
	private MultipleOptionsPanel _NoOptionsInstance; //Field offset: 0x50
	private List<FusionStatisticsNetworkObjectStats> _networkObjectStats; //Field offset: 0x58

	public override string PageName
	{
		 get { } //Length: 64
	}

	public FusionStatisticsNetworkObjectPage() { }

	[CompilerGenerated]
	private void <SearchAllNetworkObjects>b__9_1(NetworkObject no) { }

	public override void AfterFusionUpdate() { }

	public override string get_PageName() { }

	public override void Init() { }

	public void MonitorObject(NetworkId networkId) { }

	public void RemoveMonitoredNetworkObject(FusionStatisticsNetworkObjectStats stats) { }

	public override void Render() { }

	public void SearchAllNetworkObjects() { }

}

