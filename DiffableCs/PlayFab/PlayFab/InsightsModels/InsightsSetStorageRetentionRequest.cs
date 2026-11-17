namespace PlayFab.InsightsModels;

public class InsightsSetStorageRetentionRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public int RetentionDays; //Field offset: 0x20

	public InsightsSetStorageRetentionRequest() { }

}

