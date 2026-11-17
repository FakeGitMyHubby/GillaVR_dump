namespace PlayFab.MultiplayerModels;

public class BuildAliasDetailsResponse : PlayFabResultCommon
{
	public string AliasId; //Field offset: 0x20
	public string AliasName; //Field offset: 0x28
	public List<BuildSelectionCriterion> BuildSelectionCriteria; //Field offset: 0x30

	public BuildAliasDetailsResponse() { }

}

