namespace Fusion.Statistics;

[CreateAssetMenu(menuName = "Fusion/Config/Statistics Config", fileName = "FusionStatisticsConfig")]
public class FusionStatisticsConfig : ScriptableObject
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		public Type type; //Field offset: 0x10

		public <>c__DisplayClass14_0() { }

		internal bool <AddBehaviourStat>b__0(FusionBehaviourStats b) { }

	}

	[Range(0, 1)]
	public float BackgroundOpacity; //Field offset: 0x18
	public int PageRefreshRate; //Field offset: 0x1C
	[SerializeField]
	public Gradient DefaultGradient; //Field offset: 0x20
	[SerializeField]
	public Gradient ThresholdGradient; //Field offset: 0x28
	public bool RenderZeroAsTransparent; //Field offset: 0x30
	public bool DontDisplayZeroOnLastValue; //Field offset: 0x31
	public List<FusionStatisticsPage> StatisticsPages; //Field offset: 0x38

	public FusionStatisticsConfig() { }

}

