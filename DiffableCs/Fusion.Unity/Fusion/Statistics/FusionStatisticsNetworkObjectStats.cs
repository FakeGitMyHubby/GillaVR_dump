namespace Fusion.Statistics;

public class FusionStatisticsNetworkObjectStats : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<NetworkObject, string> <>9__9_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <SearchAllNetworkObjects>b__9_0(NetworkObject no) { }

	}

	[SerializeField]
	private LineChart _inB; //Field offset: 0x20
	[SerializeField]
	private LineChart _outB; //Field offset: 0x28
	[SerializeField]
	private Text _title; //Field offset: 0x30
	[SerializeField]
	private Button _closeButton; //Field offset: 0x38
	public NetworkId ID; //Field offset: 0x40
	private float _timer; //Field offset: 0x44

	public FusionStatisticsNetworkObjectStats() { }

	public void RefreshView() { }

	public void SetData(FusionStatisticsManager statisticsManager) { }

	public void Setup(FusionStatisticsNetworkObjectPage objectPage, string title, NetworkId id) { }

	private void Update() { }

}

