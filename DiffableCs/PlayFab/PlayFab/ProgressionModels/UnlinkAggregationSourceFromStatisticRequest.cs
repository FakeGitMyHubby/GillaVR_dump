namespace PlayFab.ProgressionModels;

public class UnlinkAggregationSourceFromStatisticRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string Name; //Field offset: 0x20
	public string SourceStatisticName; //Field offset: 0x28

	public UnlinkAggregationSourceFromStatisticRequest() { }

}

