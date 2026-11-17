namespace PlayFab.ExperimentationModels;

public class DeleteExclusionGroupRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string ExclusionGroupId; //Field offset: 0x20

	public DeleteExclusionGroupRequest() { }

}

