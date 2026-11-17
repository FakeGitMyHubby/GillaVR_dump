namespace PlayFab.MultiplayerModels;

public class CreateBuildAliasRequest : PlayFabRequestCommon
{
	public string AliasName; //Field offset: 0x18
	public List<BuildSelectionCriterion> BuildSelectionCriteria; //Field offset: 0x20
	public Dictionary<string, string> CustomTags; //Field offset: 0x28

	public CreateBuildAliasRequest() { }

}

