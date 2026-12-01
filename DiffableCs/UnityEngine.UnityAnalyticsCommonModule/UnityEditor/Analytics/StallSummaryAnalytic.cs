namespace UnityEditor.Analytics;

public class StallSummaryAnalytic : AnalyticsEventBase
{
	public double Duration; //Field offset: 0x30

	public StallSummaryAnalytic() { }

	internal static StallSummaryAnalytic CreateStallSummaryAnalytic() { }

}

