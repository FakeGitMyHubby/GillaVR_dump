namespace PlayFab.ExperimentationModels;

public class UpdateExclusionGroupRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string Description; //Field offset: 0x20
	public string ExclusionGroupId; //Field offset: 0x28
	public string Name; //Field offset: 0x30

	public UpdateExclusionGroupRequest() { }

}

