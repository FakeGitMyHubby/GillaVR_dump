namespace Fusion.Statistics;

[Extension]
public static class StatisticsExtensions
{

	[Extension]
	public static void RemoveStatistics(NetworkRunner runner) { }

	[Extension]
	public static void SetStatisticsWorldAnchor(NetworkRunner runner, Transform anchor) { }

	[Extension]
	public static FusionStatistics SetupStatistics(NetworkRunner runner, FusionStatisticsConfig customConfig = null) { }

}

