namespace PlayFab.ProgressionModels;

public class GetStatisticsForEntitiesRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public List<EntityKey> Entities; //Field offset: 0x20
	public List<string> StatisticNames; //Field offset: 0x28

	public GetStatisticsForEntitiesRequest() { }

}

