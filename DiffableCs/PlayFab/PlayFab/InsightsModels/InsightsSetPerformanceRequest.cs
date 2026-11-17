namespace PlayFab.InsightsModels;

public class InsightsSetPerformanceRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public int PerformanceLevel; //Field offset: 0x20

	public InsightsSetPerformanceRequest() { }

}

