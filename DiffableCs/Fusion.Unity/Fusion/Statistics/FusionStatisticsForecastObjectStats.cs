namespace Fusion.Statistics;

public class FusionStatisticsForecastObjectStats : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<NetworkTransform, bool> <>9__9_0; //Field offset: 0x8
		public static Func<NetworkTransform, string> <>9__9_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <SearchAllNetworkObjects>b__9_0(NetworkTransform obj) { }

		internal string <SearchAllNetworkObjects>b__9_1(NetworkTransform nt) { }

	}

	[SerializeField]
	private MultilineGraph _velocityCorrection; //Field offset: 0x20
	[SerializeField]
	private MultilineGraph _stallHeuristic; //Field offset: 0x28
	[SerializeField]
	private MultilineGraph _collisionEnterHeuristic; //Field offset: 0x30
	[SerializeField]
	private Text _title; //Field offset: 0x38
	[SerializeField]
	private Button _closeButton; //Field offset: 0x40
	public NetworkId ID; //Field offset: 0x48
	private BufferedDataReader<CollisionEnterData> _collisionEnterReader; //Field offset: 0x50
	private BufferedDataReader<ForecastData> _forecastReader; //Field offset: 0x60
	private BufferedDataReader<StallHeuristicData> _stallHeuristicReader; //Field offset: 0x70
	private BufferedDataReader<StallData> _stallReader; //Field offset: 0x80
	private NetworkRunner _runner; //Field offset: 0x90
	private int _impactSpeedLine; //Field offset: 0x98
	private int _totalSpeedLine; //Field offset: 0x9C
	private int _minImpactThreshold; //Field offset: 0xA0
	private int _currentVelocityLine; //Field offset: 0xA4
	private int _desiredVelocityLine; //Field offset: 0xA8
	private int _lerpedVelocityLine; //Field offset: 0xAC
	private int _lerpAlphaLine; //Field offset: 0xB0
	private int _errorSimilarityLine; //Field offset: 0xB4
	private int _correctionProgressLine; //Field offset: 0xB8
	private int _accruedScoreLine; //Field offset: 0xBC
	private int _errorSimilarityThreshold; //Field offset: 0xC0
	private int _correctionProgressThreshold; //Field offset: 0xC4
	private int _accruedScoreThreshold; //Field offset: 0xC8

	public FusionStatisticsForecastObjectStats() { }

	public void RefreshView() { }

	public void SetData(FusionStatisticsManager statisticsManager) { }

	public void Setup(FusionStatisticsForecastObjectPage objectPage, string title, NetworkId id) { }

}

