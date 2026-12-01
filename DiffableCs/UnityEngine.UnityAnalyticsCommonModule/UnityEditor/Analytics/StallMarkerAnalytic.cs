namespace UnityEditor.Analytics;

internal class StallMarkerAnalytic : AnalyticsEventBase
{
	public string Name; //Field offset: 0x30
	public bool HasProgressMarkup; //Field offset: 0x38
	public double Duration; //Field offset: 0x40

	public StallMarkerAnalytic() { }

	internal static StallMarkerAnalytic CreateStallMarkerAnalytic() { }

}

