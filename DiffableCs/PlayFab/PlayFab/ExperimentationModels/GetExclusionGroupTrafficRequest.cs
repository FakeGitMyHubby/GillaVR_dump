namespace PlayFab.ExperimentationModels;

public class GetExclusionGroupTrafficRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string ExclusionGroupId; //Field offset: 0x20

	public GetExclusionGroupTrafficRequest() { }

}

