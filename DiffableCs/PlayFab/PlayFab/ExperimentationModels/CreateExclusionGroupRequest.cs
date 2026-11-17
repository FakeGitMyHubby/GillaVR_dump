namespace PlayFab.ExperimentationModels;

public class CreateExclusionGroupRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string Description; //Field offset: 0x20
	public string Name; //Field offset: 0x28

	public CreateExclusionGroupRequest() { }

}

